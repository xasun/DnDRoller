// 3D dice tray of DnDRoller, hosted in a WebView2 by UI/DiceTray.cs.
//
// Messages from C#:  { type: "throw", id, dice: [{ sides, color }] }
//                    { type: "background", source: "tray" | "webcam", deviceId? }
//                    { type: "view", tilt, height }        webcam view: tilt in degrees, height in percent
//                    { type: "result", lines: [{ text, color, bold }], critical }   text over the webcam image
//                    { type: "clearResult" }
//                    { type: "stats", hp, hpTotal, ac, animate } hit points and AC boxes over the webcam image (null hides one)
// Messages to C#:    { type: "ready" }                     page loaded
//                    { type: "rolled", id, values: [...] } values read on the dice, same order as the request
//                    { type: "settled", id }               end of the animation
//                    { type: "cameras", cameras: [{ id, label }] }   at start and when a camera is plugged in or out
//                    { type: "webcam", ok: true }          webcam started
//                    { type: "webcamError", reason, message }        webcam failed (reason: DOMException name, or "Ended")
//                    { type: "error", id?, message }
//
// Webcam mode: the video is drawn by WebGL as the scene background (a video texture), not shown by the
// <video> element itself: the whole image is one canvas, so a window capture (OBS) gets the video, the dice and
// their shadows together. Chromium may show a <video> element as a separate overlay layer, which captures can
// miss or misplace. The scene is drawn again at each new video frame.
//
// The whole throw is simulated first (cannon-es), then played back (three.js). The values are read on the
// final simulated state, which is the last frame shown: the text always matches the visible dice.

import * as THREE from 'three';
import * as CANNON from 'cannon-es';

const webview = window.chrome?.webview;
const post = message => webview?.postMessage(message);

window.addEventListener('error', e => post({ type: 'error', message: String(e.message) }));
window.addEventListener('unhandledrejection', e => post({ type: 'error', message: String(e.reason) }));

const FPS = 60;
const SUBSTEPS = 2;                 // physics steps per recorded frame
const MAX_FRAMES = FPS * 4;         // simulation cap
const MAX_PLAYBACK_SECONDS = 1.0;   // longer throws are played faster: the result is shown when the animation ends
const MAX_TRIES = 8;                // new throw when a die ends up cocked…
const MAX_SIMULATION_MS = 250;      // …as long as the delay before the animation stays short
const FLAT = 0.97;                  // cos of the largest tilt still read as "lying on a face"
// Throw tuning: the dice must stop quickly (the result is shown when they do), while still bouncing and rolling.
const PHYSICS = {
  gravity: 80,
  speed: [10, 15],            // initial horizontal speed (min, max)
  spin: 30,                   // initial angular speed range
  linearDamping: 0.3,
  angularDamping: 0.7,        // high: cannon has no rolling resistance, round dice (d12, d20) would roll for long
  floor: { friction: 0.5, restitution: 0.25 },
  wall: { friction: 0.05, restitution: 0.6 },
  dice: { friction: 0.2, restitution: 0.3 },
};
const STILL_SPEED = 0.08;           // below this speed (and STILL_SPIN), a die is considered stopped
const STILL_SPIN = 0.15;
const STILL_FRAMES = 6;             // frames with every die stopped before ending the simulation
const HALF_MIN = 4;                 // half size of the short side of the tray, in world units
const WALL_MARGIN = 0.35;
const FOV = 35;
const DIE_SIZE = 0.85;              // radius of a d20 (other dice are scaled from it)
const DIE_TOP = 1.2 * DIE_SIZE;     // height of the top of a die lying on the floor (with some room)
const FELT = 0x24513a;
const TEXTURE_SIZE = 256;
const MAX_TILT = 45;                // degrees, webcam view
const DICE_LINGER_MS = 1500;        // webcam mode: the dice disappear this long after stopping
const WEBCAM_RETRY_MS = 500;        // the webcam video stopped by itself: delay before trying again…
const WEBCAM_MAX_RETRIES = 3;       // …at most this many times in a row (it often stops once or twice just after start)
const WEBCAM_STABLE_MS = 5000;      // a video that ran this long resets the count

// ---------------------------------------------------------------- Scene

const canvas = document.getElementById('scene');
const renderer = new THREE.WebGLRenderer({ canvas, antialias: true, alpha: true });
renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
renderer.shadowMap.enabled = true;
renderer.shadowMap.type = THREE.PCFSoftShadowMap;

const scene = new THREE.Scene();
const feltBackground = new THREE.Color(FELT);
scene.background = feltBackground;

// Tray mode: camera straight above the tray, screen "up" is -z. Webcam mode: tilted towards +z (see layout()).
const camera = new THREE.PerspectiveCamera(FOV, 1, 0.1, 200);

scene.add(new THREE.HemisphereLight(0xffffff, 0x334433, 1.6));
const sun = new THREE.DirectionalLight(0xffffff, 2.4);
sun.position.set(-5, 25, -7);
sun.castShadow = true;
sun.shadow.mapSize.set(2048, 2048);
sun.shadow.camera.near = 1;
sun.shadow.camera.far = 60;
sun.shadow.radius = 4;
scene.add(sun, sun.target);

// Felt in tray mode; in webcam mode only the shadows are drawn, so the dice seem to lie on the filmed table.
const feltMaterial = new THREE.MeshStandardMaterial({ color: FELT, roughness: 1 });
const shadowMaterial = new THREE.ShadowMaterial({ opacity: 0.45 });
const floor = new THREE.Mesh(new THREE.PlaneGeometry(400, 400), feltMaterial);
floor.rotation.x = -Math.PI / 2;
floor.receiveShadow = true;
scene.add(floor);

/** Webcam mode and its view settings (tilt in degrees, height as a factor). */
const view = { webcam: false, tilt: 0, height: 1 };

/** Area the dice stay in (inside the walls): x in [-halfX, halfX], z in [minZ, maxZ]. */
const tray = { halfX: HALF_MIN, minZ: -HALF_MIN, maxZ: HALF_MIN };

/** Point at the given height seen at the given screen position (normalized, -1 to 1). */
function pointAtHeight(x, y, height) {
  const direction = V(x, y, 0.5).unproject(camera).sub(camera.position).normalize();
  return camera.position.clone().addScaledVector(direction, (height - camera.position.y) / direction.y);
}

/** Places the camera and fits the walls to the visible part of the floor. */
function layout() {
  const width = Math.max(1, window.innerWidth);
  const height = Math.max(1, window.innerHeight);
  renderer.setSize(width, height, false);
  fitVideo();

  // Straight down, the short side of the visible floor measures 2 * HALF_MIN (times the height setting):
  // the dice keep the same size on screen whatever the size of the area.
  const aspect = width / height;
  const halfShort = HALF_MIN * (view.webcam ? view.height : 1);
  const halfHeight = aspect >= 1 ? halfShort : halfShort / aspect;
  const distance = halfHeight / Math.tan(THREE.MathUtils.degToRad(FOV / 2));
  const tilt = view.webcam ? THREE.MathUtils.degToRad(view.tilt) : 0;

  camera.aspect = aspect;
  camera.position.set(0, distance * Math.cos(tilt), distance * Math.sin(tilt));
  if (tilt > 0.001) {
    camera.up.set(0, 1, 0);
  } else {
    camera.up.set(0, 0, -1);
  }
  camera.lookAt(0, 0, 0);
  camera.updateProjectionMatrix();
  camera.updateMatrixWorld();

  // Tilted, the visible floor is a trapezoid, narrower at the bottom of the screen: the walls fit inside it.
  // Measured at the height of the top of the dice, so that a die against a wall stays whole on screen
  // (seen from the side, its top goes further than its base).
  const near = pointAtHeight(1, -1, DIE_TOP);
  const far = pointAtHeight(1, 1, DIE_TOP);
  tray.halfX = near.x - WALL_MARGIN;
  tray.minZ = far.z + WALL_MARGIN;
  tray.maxZ = near.z - WALL_MARGIN;

  const extent = Math.max(Math.abs(far.x), Math.abs(tray.minZ), Math.abs(tray.maxZ)) + 2;
  Object.assign(sun.shadow.camera, { left: -extent, right: extent, top: extent, bottom: -extent });
  sun.shadow.camera.updateProjectionMatrix();

  render();
}

function render() {
  renderer.render(scene, camera);
}

window.addEventListener('resize', layout);

// ---------------------------------------------------------------- Dice shapes

const V = (x, y, z) => new THREE.Vector3(x, y, z);

/**
 * Face from its corners: outward normal, centroid, corners counterclockwise from the outside starting with points[0].
 * Without a normal, the corners must be given in order around the face.
 */
function makeFace(points, knownNormal) {
  const center = points.reduce((sum, p) => sum.add(p), V(0, 0, 0)).divideScalar(points.length);

  // Newell's method, then turned outward (the solids are convex and centered on the origin).
  const normal = knownNormal ? knownNormal.clone() : V(0, 0, 0);
  if (!knownNormal) {
    points.forEach((p, i) => {
      const q = points[(i + 1) % points.length];
      normal.x += (p.y - q.y) * (p.z + q.z);
      normal.y += (p.z - q.z) * (p.x + q.x);
      normal.z += (p.x - q.x) * (p.y + q.y);
    });
  }
  normal.normalize();
  if (normal.dot(center) < 0) {
    normal.negate();
  }

  const u = points[0].clone().sub(center).normalize();
  const v = V(0, 0, 0).crossVectors(normal, u);
  const angle = p => {
    const d = p.clone().sub(center);
    const a = Math.atan2(d.dot(v), d.dot(u));
    return a < -1e-9 ? a + 2 * Math.PI : a;
  };
  return { points: [...points].sort((a, b) => angle(a) - angle(b)), normal, center };
}

/** Faces of a three.js solid: its triangles grouped by plane. */
function facesFromGeometry(geometry) {
  const g = geometry.index ? geometry.toNonIndexed() : geometry;
  const pos = g.attributes.position;
  const groups = [];
  for (let i = 0; i < pos.count; i += 3) {
    const tri = [0, 1, 2].map(k => V(pos.getX(i + k), pos.getY(i + k), pos.getZ(i + k)));
    const n = V(0, 0, 0).crossVectors(tri[1].clone().sub(tri[0]), tri[2].clone().sub(tri[0])).normalize();
    if (n.dot(tri[0]) < 0) {
      n.negate();
    }
    let group = groups.find(f => f.normal.dot(n) > 0.999);
    if (!group) {
      groups.push(group = { normal: n, points: [] });
    }
    for (const p of tri) {
      if (!group.points.some(q => q.distanceToSquared(p) < 1e-8)) {
        group.points.push(p);
      }
    }
  }
  return groups.map(f => makeFace(f.points, f.normal));
}

/** Pentagonal trapezohedron (d10): 10 kites, each starting with its pole. */
function d10Faces() {
  const h = 1.1;
  const c = Math.cos(Math.PI / 5);
  const a = h * (1 - c) / (1 + c);   // ring height that makes the kites planar
  const top = V(0, h, 0);
  const bottom = V(0, -h, 0);
  const ring = [];
  for (let i = 0; i < 10; i++) {
    const angle = i * Math.PI / 5;
    ring.push(V(Math.cos(angle), i % 2 === 0 ? a : -a, Math.sin(angle)));
  }
  const faces = [];
  for (let k = 0; k < 5; k++) {
    faces.push(makeFace([top, ring[2 * k], ring[2 * k + 1], ring[(2 * k + 2) % 10]]));
    faces.push(makeFace([bottom, ring[2 * k + 1], ring[(2 * k + 2) % 10], ring[(2 * k + 3) % 10]]));
  }
  return faces;
}

const SHAPES = {
  4: { faces: () => facesFromGeometry(new THREE.TetrahedronGeometry(1)), scale: 1.05, font: 46 },
  6: { faces: () => facesFromGeometry(new THREE.BoxGeometry(1, 1, 1)), scale: 1.1, font: 110 },
  8: { faces: () => facesFromGeometry(new THREE.OctahedronGeometry(1)), scale: 1.0, font: 72 },
  10: { faces: d10Faces, scale: 1.0, font: 74 },
  12: { faces: () => facesFromGeometry(new THREE.DodecahedronGeometry(1)), scale: 1.0, font: 84 },
  20: { faces: () => facesFromGeometry(new THREE.IcosahedronGeometry(1)), scale: 1.0, font: 62 },
};

const definitions = new Map();

/** Geometry, physics shape and face values of a die, built once per number of sides. */
function dieDefinition(sides) {
  if (definitions.has(sides)) {
    return definitions.get(sides);
  }

  const shape = SHAPES[sides];
  const faces = shape.faces();

  // Same radius for every solid, then the size of each kind of die.
  const radius = Math.max(...faces.flatMap(f => f.points.map(p => p.length())));
  const scale = DIE_SIZE * shape.scale / radius;
  for (const face of faces) {
    face.points = face.points.map(p => p.clone().multiplyScalar(scale));
    face.center.multiplyScalar(scale);
  }

  const vertices = [];
  const vertexIndex = p => {
    let i = vertices.findIndex(q => q.distanceToSquared(p) < 1e-8);
    if (i < 0) {
      i = vertices.push(p) - 1;
    }
    return i;
  };
  for (const face of faces) {
    face.indices = face.points.map(vertexIndex);
  }

  const definition = { sides, faces, vertices, font: shape.font };
  if (sides === 4) {
    // A d4 is read on the vertex at the top: each vertex has a value.
    definition.vertexValues = vertices.map((_, i) => i + 1);
  } else {
    // Opposite faces add up to sides + 1, like on real dice.
    for (const face of faces) {
      face.value = 0;
    }
    let next = 1;
    for (const face of faces) {
      if (face.value) {
        continue;
      }
      const opposite = faces.reduce((best, f) => f.normal.dot(face.normal) < best.normal.dot(face.normal) ? f : best);
      face.value = next;
      opposite.value = faces.length + 1 - next;
      next++;
    }
  }

  for (const face of faces) {
    face.layout = faceLayout(face, sides);
  }
  definition.geometry = buildGeometry(faces);
  // A cannon shape belongs to one body: each die gets its own.
  definition.createShape = () => new CANNON.ConvexPolyhedron({
    vertices: vertices.map(p => new CANNON.Vec3(p.x, p.y, p.z)),
    faces: faces.map(f => [...f.indices]),
  });

  definitions.set(sides, definition);
  return definition;
}

/**
 * Position of the face's corners in its texture: the face is centered and fills most of the square.
 * The text's "up" points to the first corner (to the middle of the first edge on a square).
 */
function faceLayout(face, sides) {
  const up = sides === 6
    ? face.points[0].clone().add(face.points[1]).multiplyScalar(0.5).sub(face.center)
    : face.points[0].clone().sub(face.center);
  const v = up.normalize();
  const u = V(0, 0, 0).crossVectors(v, face.normal);
  const coords = face.points.map(p => {
    const d = p.clone().sub(face.center);
    return [d.dot(u), d.dot(v)];
  });
  const extent = Math.max(...coords.map(([x, y]) => Math.hypot(x, y)));
  return coords.map(([x, y]) => [0.5 + 0.42 * x / extent, 0.5 + 0.42 * y / extent]);
}

function buildGeometry(faces) {
  const positions = [];
  const normals = [];
  const uvs = [];
  const geometry = new THREE.BufferGeometry();
  let start = 0;
  faces.forEach((face, materialIndex) => {
    for (let k = 1; k < face.points.length - 1; k++) {
      for (const i of [0, k, k + 1]) {
        positions.push(...face.points[i].toArray());
        normals.push(...face.normal.toArray());
        uvs.push(...face.layout[i]);
      }
    }
    const count = (face.points.length - 2) * 3;
    geometry.addGroup(start, count, materialIndex);
    start += count;
  });
  geometry.setAttribute('position', new THREE.Float32BufferAttribute(positions, 3));
  geometry.setAttribute('normal', new THREE.Float32BufferAttribute(normals, 3));
  geometry.setAttribute('uv', new THREE.Float32BufferAttribute(uvs, 2));
  return geometry;
}

// ---------------------------------------------------------------- Textures

const LABELS = {
  plain: value => String(value),
  d10: value => String(value % 10),
  d100Tens: value => String((value % 10) * 10).padStart(2, '0'),
};

const materials = new Map();

function textColor(color) {
  const c = new THREE.Color(color);
  return 0.299 * c.r + 0.587 * c.g + 0.114 * c.b > 0.55 ? '#1b1b1b' : '#ffffff';
}

function drawLabel(ctx, text, x, y, angle, size) {
  // Long labels ("00" on the tens die of a d100) are made smaller to stay on their face.
  if (text.length > 1 && size > 60) {
    size *= 0.8;
  }
  ctx.save();
  ctx.translate(x, y);
  ctx.rotate(angle);
  ctx.font = `bold ${size}px "Segoe UI", Arial, sans-serif`;
  ctx.textAlign = 'center';
  ctx.textBaseline = 'middle';
  ctx.fillText(text, 0, 0);
  // 6 and 9 are underlined so they can be told apart.
  if (text === '6' || text === '9') {
    const width = ctx.measureText(text).width;
    ctx.fillRect(-width / 2, size * 0.42, width, Math.max(3, size * 0.07));
  }
  ctx.restore();
}

function faceMaterial(definition, face, color, label) {
  const canvas = document.createElement('canvas');
  canvas.width = canvas.height = TEXTURE_SIZE;
  const ctx = canvas.getContext('2d');
  ctx.fillStyle = color;
  ctx.fillRect(0, 0, TEXTURE_SIZE, TEXTURE_SIZE);
  ctx.fillStyle = textColor(color);

  const toPixels = ([u, v]) => [u * TEXTURE_SIZE, (1 - v) * TEXTURE_SIZE];
  if (definition.sides === 4) {
    // On each face, the value of every vertex near its corner, its top towards the corner.
    face.layout.forEach((uv, k) => {
      const [dx, dy] = [uv[0] - 0.5, uv[1] - 0.5];
      const [x, y] = toPixels([0.5 + 0.58 * dx, 0.5 + 0.58 * dy]);
      drawLabel(ctx, String(definition.vertexValues[face.indices[k]]), x, y, Math.atan2(dx, dy), definition.font);
    });
  } else {
    drawLabel(ctx, label(face.value), TEXTURE_SIZE / 2, TEXTURE_SIZE / 2, 0, definition.font);
  }

  const texture = new THREE.CanvasTexture(canvas);
  texture.colorSpace = THREE.SRGBColorSpace;
  texture.anisotropy = renderer.capabilities.getMaxAnisotropy();
  return new THREE.MeshStandardMaterial({ map: texture, roughness: 0.4, metalness: 0.05 });
}

function dieMaterials(definition, color, labelKind) {
  const key = `${definition.sides}|${color}|${labelKind}`;
  if (!materials.has(key)) {
    const label = LABELS[labelKind];
    materials.set(key, definition.faces.map(face => faceMaterial(definition, face, color, label)));
  }
  return materials.get(key);
}

// ---------------------------------------------------------------- Physics

function addPlane(world, material, normal, position) {
  const body = new CANNON.Body({ mass: 0, material });
  body.addShape(new CANNON.Plane());
  body.quaternion.setFromVectors(new CANNON.Vec3(0, 0, 1), normal);
  body.position.copy(position);
  world.addBody(body);
}

/** Value shown by a die in the given orientation, and whether it lies flat. */
function readDie(definition, quaternion) {
  const q = new THREE.Quaternion(quaternion.x, quaternion.y, quaternion.z, quaternion.w);
  const height = n => n.clone().applyQuaternion(q).y;

  if (definition.sides === 4) {
    const heights = definition.vertices.map(height);
    const top = heights.indexOf(Math.max(...heights));
    const lowestFace = Math.min(...definition.faces.map(f => height(f.normal)));
    return { value: definition.vertexValues[top], flat: -lowestFace > FLAT };
  }

  let best = definition.faces[0];
  let bestHeight = -2;
  for (const face of definition.faces) {
    const h = height(face.normal);
    if (h > bestHeight) {
      best = face;
      bestHeight = h;
    }
  }
  return { value: best.value, flat: bestHeight > FLAT };
}

/** Simulates one throw until every die is still. Returns the recorded frames and the values. */
function simulate(dice) {
  const world = new CANNON.World({ gravity: new CANNON.Vec3(0, -PHYSICS.gravity, 0) });
  const diceMaterial = new CANNON.Material('dice');
  const floorMaterial = new CANNON.Material('floor');
  const wallMaterial = new CANNON.Material('wall');
  world.addContactMaterial(new CANNON.ContactMaterial(diceMaterial, floorMaterial, PHYSICS.floor));
  world.addContactMaterial(new CANNON.ContactMaterial(diceMaterial, wallMaterial, PHYSICS.wall));
  world.addContactMaterial(new CANNON.ContactMaterial(diceMaterial, diceMaterial, PHYSICS.dice));

  const mx = tray.halfX;
  addPlane(world, floorMaterial, new CANNON.Vec3(0, 1, 0), new CANNON.Vec3(0, 0, 0));
  addPlane(world, wallMaterial, new CANNON.Vec3(1, 0, 0), new CANNON.Vec3(-mx, 0, 0));
  addPlane(world, wallMaterial, new CANNON.Vec3(-1, 0, 0), new CANNON.Vec3(mx, 0, 0));
  addPlane(world, wallMaterial, new CANNON.Vec3(0, 0, 1), new CANNON.Vec3(0, 0, tray.minZ));
  addPlane(world, wallMaterial, new CANNON.Vec3(0, 0, -1), new CANNON.Vec3(0, 0, tray.maxZ));

  // The dice start in a block near the left or right wall, in layers, and are thrown across the tray.
  const direction = Math.random() < 0.5 ? 1 : -1;
  const cell = 2.0;
  const usable = Math.max(0, tray.maxZ - tray.minZ - 2);
  const rows = Math.max(1, Math.floor(usable / cell) + 1);
  const columns = 2;
  const perLayer = rows * columns;
  const rowOffset = (usable - (rows - 1) * cell) / 2;
  const jitter = () => (Math.random() - 0.5) * 0.5;

  const bodies = dice.map((die, i) => {
    const layer = Math.floor(i / perLayer);
    const column = Math.floor((i % perLayer) / rows);
    const row = i % rows;
    const body = new CANNON.Body({
      mass: 1,
      material: diceMaterial,
      shape: die.definition.createShape(),
      linearDamping: PHYSICS.linearDamping,
      angularDamping: PHYSICS.angularDamping,
    });
    body.position.set(
      -direction * (mx - 1 - column * cell) + jitter(),
      1.6 + layer * cell + Math.random() * 0.4,
      tray.minZ + 1 + rowOffset + row * cell + jitter());
    body.quaternion.setFromEuler(Math.random() * 2 * Math.PI, Math.random() * 2 * Math.PI, Math.random() * 2 * Math.PI);
    const [minSpeed, maxSpeed] = PHYSICS.speed;
    const spin = () => (Math.random() - 0.5) * PHYSICS.spin;
    body.velocity.set(direction * (minSpeed + Math.random() * (maxSpeed - minSpeed)), -Math.random() * 3, (Math.random() - 0.5) * 8);
    body.angularVelocity.set(spin(), spin(), spin());
    world.addBody(body);
    return body;
  });

  const frames = [];
  const dt = 1 / (FPS * SUBSTEPS);
  let stillFrames = 0;
  for (let f = 0; f < MAX_FRAMES; f++) {
    for (let s = 0; s < SUBSTEPS; s++) {
      world.step(dt);
    }
    const frame = new Float32Array(bodies.length * 7);
    bodies.forEach((b, i) => {
      frame.set([b.position.x, b.position.y, b.position.z, b.quaternion.x, b.quaternion.y, b.quaternion.z, b.quaternion.w], i * 7);
    });
    frames.push(frame);
    // cannon's sleep detection is too slow (dice keep jittering): stop as soon as every die is still.
    const still = bodies.every(b => b.velocity.length() < STILL_SPEED && b.angularVelocity.length() < STILL_SPIN);
    stillFrames = still ? stillFrames + 1 : 0;
    if (f > 10 && stillFrames >= STILL_FRAMES) {
      break;
    }
  }

  const readings = bodies.map((b, i) => readDie(dice[i].definition, b.quaternion));
  return { frames: trimStillEnd(frames, bodies.length), recorded: frames.length, values: readings.map(r => r.value), flat: readings.every(r => r.flat) };
}

/** True if every die is at the same place in both frames, to the eye. */
function sameLook(a, b, count) {
  for (let k = 0; k < count; k++) {
    const i = k * 7;
    const moved = Math.hypot(a[i] - b[i], a[i + 1] - b[i + 1], a[i + 2] - b[i + 2]);
    const dot = Math.abs(a[i + 3] * b[i + 3] + a[i + 4] * b[i + 4] + a[i + 5] * b[i + 5] + a[i + 6] * b[i + 6]);
    if (moved > 0.02 || dot < 0.99995) {
      return false;
    }
  }
  return true;
}

/**
 * Cuts the end of the recording where nothing moves visibly any more: the physics bodies take a while
 * to fall asleep after the dice look still. The last frame stays the final state, on which the values are read.
 */
function trimStillEnd(frames, count) {
  const last = frames[frames.length - 1];
  let end = frames.length - 1;
  while (end > 0 && sameLook(frames[end - 1], last, count)) {
    end--;
  }
  return [...frames.slice(0, end), last];
}

/** Throws again while a die ends up cocked (on an edge, against a wall or another die). */
function simulateUntilFlat(dice) {
  const start = performance.now();
  let result;
  for (let i = 0; i < MAX_TRIES; i++) {
    result = simulate(dice);
    if (result.flat || performance.now() - start > MAX_SIMULATION_MS) {
      break;
    }
  }
  return result;
}

// ---------------------------------------------------------------- Throw and playback

let meshes = [];
let animation = 0;
let playing = false;
let hideTimer = 0;

function removeDice() {
  for (const mesh of meshes) {
    scene.remove(mesh);
  }
  meshes = [];
}

function throwDice(message) {
  cancelAnimationFrame(animation);
  playing = false;
  clearTimeout(hideTimer);
  removeDice();

  // One physical die per requested die, two for a d100 (tens and units).
  const bodies = [];
  const requests = message.dice.map(({ sides, color }) => {
    const first = bodies.length;
    if (sides === 100) {
      bodies.push({ definition: dieDefinition(10), color, label: 'd100Tens' });
      bodies.push({ definition: dieDefinition(10), color, label: 'd10' });
    } else {
      bodies.push({ definition: dieDefinition(sides), color, label: sides === 10 ? 'd10' : 'plain' });
    }
    return { sides, first };
  });

  const { frames, values } = simulateUntilFlat(bodies);

  const results = requests.map(({ sides, first }) => {
    if (sides === 100) {
      const total = (values[first] % 10) * 10 + (values[first + 1] % 10);
      return total === 0 ? 100 : total;
    }
    return values[first];
  });
  post({ type: 'rolled', id: message.id, values: results });

  meshes = bodies.map(body => {
    const mesh = new THREE.Mesh(body.definition.geometry, dieMaterials(body.definition, body.color, body.label));
    mesh.castShadow = true;
    scene.add(mesh);
    return mesh;
  });

  play(frames, () => {
    post({ type: 'settled', id: message.id });
    // Over the webcam, the dice only stay a moment: the result text stays.
    if (view.webcam) {
      hideTimer = setTimeout(() => {
        removeDice();
        render();
      }, DICE_LINGER_MS);
    }
  });
}

function showFrame(frames, position) {
  const i = Math.min(Math.floor(position), frames.length - 1);
  const next = frames[Math.min(i + 1, frames.length - 1)];
  const t = Math.min(1, position - i);
  const qa = new THREE.Quaternion();
  const qb = new THREE.Quaternion();
  meshes.forEach((mesh, k) => {
    const a = frames[i].subarray(k * 7, k * 7 + 7);
    const b = next.subarray(k * 7, k * 7 + 7);
    mesh.position.set(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t);
    qa.set(a[3], a[4], a[5], a[6]);
    qb.set(b[3], b[4], b[5], b[6]);
    mesh.quaternion.slerpQuaternions(qa, qb, t);
  });
}

function play(frames, onDone) {
  const rate = Math.max(1, frames.length / FPS / MAX_PLAYBACK_SECONDS);
  const start = performance.now();
  const last = frames.length - 1;
  const tick = now => {
    // The frame timestamp can be slightly earlier than the start.
    const position = Math.min(last, Math.max(0, (now - start) / 1000 * FPS * rate));
    showFrame(frames, position);
    render();
    if (position >= last) {
      playing = false;
      onDone();
    } else {
      animation = requestAnimationFrame(tick);
    }
  };
  playing = true;
  animation = requestAnimationFrame(tick);
}

// ---------------------------------------------------------------- Start

// ---------------------------------------------------------------- Webcam

const video = document.getElementById('webcam');
const videoTexture = new THREE.VideoTexture(video);
videoTexture.colorSpace = THREE.SRGBColorSpace;
let stream = null;
let backgroundRequest = 0;

async function listCameras() {
  const devices = await navigator.mediaDevices.enumerateDevices();
  const cameras = devices
    .filter(d => d.kind === 'videoinput')
    .map((d, i) => ({ id: d.deviceId, label: d.label || `Camera ${i + 1}` }));
  post({ type: 'cameras', cameras });
}

function stopWebcam() {
  // Stopping the tracks turns the webcam light off.
  stream?.getTracks().forEach(track => track.stop());
  stream = null;
  video.srcObject = null;
}

/** Crops the video texture to fill the canvas without stretching (like CSS object-fit: cover). */
function fitVideo() {
  const canvasAspect = Math.max(1, window.innerWidth) / Math.max(1, window.innerHeight);
  const videoAspect = video.videoWidth && video.videoHeight ? video.videoWidth / video.videoHeight : canvasAspect;
  if (videoAspect > canvasAspect) {
    videoTexture.repeat.set(canvasAspect / videoAspect, 1);
  } else {
    videoTexture.repeat.set(1, videoAspect / canvasAspect);
  }
  videoTexture.offset.set((1 - videoTexture.repeat.x) / 2, (1 - videoTexture.repeat.y) / 2);
}

/** Draws the scene at each new video frame (the throw animation draws its own frames). */
function followVideo(ownStream) {
  if (!('requestVideoFrameCallback' in video)) {
    return;
  }
  const onFrame = () => {
    if (stream !== ownStream) {
      return;
    }
    if (!playing) {
      render();
    }
    video.requestVideoFrameCallback(onFrame);
  };
  video.requestVideoFrameCallback(onFrame);
}

video.addEventListener('resize', () => {
  fitVideo();
  render();
});

function applyBackground() {
  document.body.classList.toggle('webcam', view.webcam);
  scene.background = view.webcam ? videoTexture : feltBackground;
  floor.material = view.webcam ? shadowMaterial : feltMaterial;
  if (!view.webcam) {
    showResult(null);
  }
  updateStats();
  layout();
}

/**
 * Shows the green tray, or the image of a camera behind the dice.
 * retry: number of the attempt after the video stopped by itself (0 = first start); a failure is then
 * reported as a disconnection.
 */
async function setBackground({ source, deviceId }, retry = 0) {
  const request = ++backgroundRequest;
  stopWebcam();

  if (source !== 'webcam') {
    view.webcam = false;
    applyBackground();
    return;
  }

  try {
    const constraints = { width: { ideal: 1280 }, height: { ideal: 720 } };
    if (deviceId) {
      constraints.deviceId = { exact: deviceId };
    }
    const newStream = await navigator.mediaDevices.getUserMedia({ video: constraints, audio: false });
    if (request !== backgroundRequest) {
      // Another background was chosen meanwhile.
      newStream.getTracks().forEach(track => track.stop());
      return;
    }
    stream = newStream;
    video.srcObject = stream;
    followVideo(newStream);
    const started = performance.now();
    stream.getVideoTracks()[0].addEventListener('ended', () => {
      if (stream !== newStream) {
        return;
      }
      stopWebcam();
      // The video can stop by itself (just after start, camera restarting, driver hiccup): try again a few
      // times before giving up. Unplugged, the camera is not found any more and the retry fails.
      const attempt = performance.now() - started > WEBCAM_STABLE_MS ? 1 : retry + 1;
      if (attempt > WEBCAM_MAX_RETRIES) {
        view.webcam = false;
        applyBackground();
        post({ type: 'webcamError', reason: 'Ended', message: 'The webcam stopped.' });
        return;
      }
      setTimeout(() => {
        if (request === backgroundRequest) {
          setBackground({ source, deviceId }, attempt);
        }
      }, WEBCAM_RETRY_MS);
    });
    view.webcam = true;
    applyBackground();
    post({ type: 'webcam', ok: true });
    // Camera names are only known once access is granted.
    listCameras();
  } catch (error) {
    if (request !== backgroundRequest) {
      return;
    }
    view.webcam = false;
    applyBackground();
    post({
      type: 'webcamError',
      reason: retry > 0 ? 'Ended' : String(error?.name ?? 'Error'),
      message: String(error?.message ?? error),
    });
  }
}

function setView({ tilt, height }) {
  view.tilt = THREE.MathUtils.clamp(Number(tilt) || 0, 0, MAX_TILT);
  view.height = THREE.MathUtils.clamp((Number(height) || 100) / 100, 0.5, 2);
  layout();
}

// ---------------------------------------------------------------- Result text over the webcam

const overlay = document.getElementById('overlay');
const lines = document.getElementById('lines');
const critical = document.getElementById('critical');

/** Shows the result (null clears it). */
function showResult(result) {
  lines.replaceChildren();
  if (!result || !view.webcam) {
    overlay.hidden = true;
    return;
  }
  for (const line of result.lines) {
    const div = document.createElement('div');
    div.textContent = line.text;
    div.style.color = line.color;
    div.classList.toggle('bold', Boolean(line.bold));
    lines.append(div);
  }
  critical.hidden = !result.critical;
  overlay.hidden = false;
}

// ---------------------------------------------------------------- Hit points and AC over the webcam

const hpBox = document.getElementById('hp');
const hpText = document.getElementById('hp-text');
const acBox = document.getElementById('ac');
let stats = { hp: null, ac: null };
let hpTotal = null;

/**
 * Boxes in the bottom corners, "HP 24 / 31 (+5)" on the left and "AC 18" on the right:
 * they stay between rolls, not removed by clearResult.
 * With animate, a change of hpTotal (current + temporary hit points) shows as damage or healing.
 */
function setStats({ hp, hpTotal: total, ac, animate }) {
  stats = { hp: hp || null, ac: ac || null };
  const delta = stats.hp && hpTotal !== null && total !== null ? total - hpTotal : 0;
  hpTotal = stats.hp ? total : null;
  updateStats();
  if (animate && delta !== 0 && !hpBox.hidden) {
    animateHp(delta);
  }
}

function updateStats() {
  hpText.textContent = stats.hp ?? '';
  hpBox.hidden = !stats.hp || !view.webcam;
  acBox.textContent = stats.ac ?? '';
  acBox.hidden = !stats.ac || !view.webcam;
}

function animateHp(delta) {
  const kind = delta < 0 ? 'damage' : 'heal';
  hpBox.classList.remove('damage', 'heal');
  void hpBox.offsetWidth; // Restarts the animation if the same kind follows quickly.
  hpBox.classList.add(kind);

  hpBox.querySelectorAll('.hp-delta').forEach(old => old.remove());
  const label = document.createElement('div');
  label.className = `hp-delta ${kind}`;
  label.textContent = delta < 0 ? `${delta}` : `+${delta}`;
  label.addEventListener('animationend', () => label.remove());
  hpBox.append(label);
}

hpBox.addEventListener('animationend', e => {
  if (e.target === hpBox && e.animationName.startsWith('hp-flash')) {
    hpBox.classList.remove('damage', 'heal');
  }
});

// ---------------------------------------------------------------- Start

const handlers = {
  throw: throwDice,
  background: setBackground,
  view: setView,
  result: showResult,
  clearResult: () => showResult(null),
  stats: setStats,
};

webview?.addEventListener('message', async e => {
  const message = e.data;
  const handler = handlers[message?.type];
  if (!handler) {
    return;
  }
  try {
    await handler(message);
  } catch (error) {
    post({ type: 'error', id: message.id, message: String(error?.stack ?? error) });
  }
});

navigator.mediaDevices?.addEventListener('devicechange', () => listCameras());

layout();
post({ type: 'ready' });
listCameras();
