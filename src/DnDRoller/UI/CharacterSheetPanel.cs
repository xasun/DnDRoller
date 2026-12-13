using System.ComponentModel;
using DnDRoller.Models;
using DnDRoller.UI.Dialogs;

namespace DnDRoller.UI;

/// <summary>
///  Main numbers of the character sheet: ability scores and modifiers, proficiency bonus, initiative, resources
///  (current / maximum, any name), saving throws and skills. Each section can be hidden (View menu). Clicking an ability, the initiative, a saving throw or a skill
///  asks to roll it (<see cref="RollRequested"/>).
/// </summary>
/// <remarks>
///  The sections are auto-sized group boxes in a top-down flow that wraps into a new column when the height runs out,
///  so the panel follows the font and DPI scaling; its width (<c>AutoSize</c>) is that of the visible columns.
///  Only the inputs are saved in the <see cref="Character"/>; the bonuses are calculated when shown.
/// </remarks>
public sealed class CharacterSheetPanel : FlowLayoutPanel
{
    /// <summary>Tooltip of the proficiency boxes: the box has three states.</summary>
    private const string ProficiencyHint = "Click to change: not proficient → proficient (✓) → expertise (■)";

    private Character character = new();

    // True while code fills the controls: their events must not change the character.
    private bool isPopulating;

    private readonly GroupBox grpAbilities;
    private readonly GroupBox grpSaves;
    private readonly GroupBox grpSkills;
    private readonly GroupBox grpResources;
    private readonly ToolTip toolTip = new();

    private readonly Dictionary<Ability, NumericUpDown> scoreBoxes = [];
    private readonly Dictionary<Ability, Label> modifierLabels = [];
    private readonly NumericUpDown nudProficiency;
    private readonly CheckBox cbProficiencyAuto;
    private readonly NumericUpDown nudInitiativeBonus;
    private readonly Label lblInitiative;
    private readonly Dictionary<Ability, (CheckBox Box, Label Bonus)> saveRows = [];
    private readonly Dictionary<Skill, (CheckBox Box, Label Bonus)> skillRows = [];

    // Resources: one row per resource (name, current / max), rebuilt when the list changes.
    private readonly TableLayoutPanel resourcesTable;
    private readonly List<Label> resourceNames = [];
    private readonly Button btnAddResource;
    private readonly Button btnDeleteResource;
    private readonly Button btnMoveResourceUp;
    private readonly Button btnMoveResourceDown;

    /// <summary>Index of the selected resource (delete, move), -1 for none.</summary>
    private int selectedResource = -1;

    /// <summary>An ability score, a proficiency, the proficiency bonus, the initiative bonus or a resource was changed by the user.</summary>
    public event EventHandler? SheetChanged;

    /// <summary>An ability (ability check), the initiative, a saving throw or a skill was clicked.</summary>
    public event EventHandler<SheetRollEventArgs>? RollRequested;

    public CharacterSheetPanel()
    {
        FlowDirection = FlowDirection.TopDown;
        WrapContents = true;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(6, 4, 0, 4);

        // Abilities: name (click for an ability check), score, modifier (click too); then the proficiency bonus.
        TableLayoutPanel abilities = NewTable(3);
        foreach (Ability ability in Enum.GetValues<Ability>())
        {
            var score = new NumericUpDown
            {
                Minimum = 1,
                // No real maximum (homebrew, epic boons): only the box's own limit, as for the hit points.
                Maximum = 9999,
                Value = 10,
                Width = 48,
                TextAlign = HorizontalAlignment.Right,
                Tag = ability,
            };
            score.ValueChanged += Score_ValueChanged;
            var modifier = new Label { AutoSize = true, Anchor = AnchorStyles.Left, MinimumSize = new Size(28, 0), Font = new Font(Font, FontStyle.Bold), Cursor = Cursors.Hand };
            var name = new LinkLabel { Text = ability.ToString(), AutoSize = true, Anchor = AnchorStyles.Left, LinkBehavior = LinkBehavior.HoverUnderline };
            string rollName = $"{ability} check";
            void RollAbility() => RollRequested?.Invoke(this, new SheetRollEventArgs(rollName, character.AbilityModifier(ability)));
            name.LinkClicked += (_, _) => RollAbility();
            modifier.Click += (_, _) => RollAbility();
            toolTip.SetToolTip(name, $"Roll {rollName}: d20 + modifier (Advantage and Disadvantage apply)");
            toolTip.SetToolTip(modifier, $"Roll {rollName}");
            scoreBoxes[ability] = score;
            modifierLabels[ability] = modifier;
            abilities.Controls.AddRange([name, score, modifier]);
        }

        nudProficiency = new NumericUpDown { Minimum = 0, Maximum = 20, Width = 48, TextAlign = HorizontalAlignment.Right };
        nudProficiency.ValueChanged += NudProficiency_ValueChanged;
        cbProficiencyAuto = new CheckBox { Text = "Auto", AutoSize = true, Anchor = AnchorStyles.Left };
        cbProficiencyAuto.CheckedChanged += CbProficiencyAuto_CheckedChanged;
        toolTip.SetToolTip(cbProficiencyAuto, "Calculated from the level: 2 + (level − 1) / 4");
        abilities.Controls.AddRange([NewLabel("Proficiency"), nudProficiency, cbProficiencyAuto]);

        // Initiative: name (click to roll), extra bonus added to the Dexterity modifier, total (click to roll).
        var initiativeName = new LinkLabel
        {
            Text = "Initiative",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            LinkBehavior = LinkBehavior.HoverUnderline,
        };
        nudInitiativeBonus = new NumericUpDown { Minimum = -99, Maximum = 99, Width = 48, TextAlign = HorizontalAlignment.Right };
        nudInitiativeBonus.ValueChanged += NudInitiativeBonus_ValueChanged;
        lblInitiative = new Label { AutoSize = true, Anchor = AnchorStyles.Left, MinimumSize = new Size(28, 0), Font = new Font(Font, FontStyle.Bold), Cursor = Cursors.Hand };
        void RollInitiative() => RollRequested?.Invoke(this, new SheetRollEventArgs("Initiative", character.Initiative));
        initiativeName.LinkClicked += (_, _) => RollInitiative();
        lblInitiative.Click += (_, _) => RollInitiative();
        toolTip.SetToolTip(initiativeName, "Roll Initiative: d20 + Dexterity modifier + bonus (Advantage and Disadvantage apply)");
        toolTip.SetToolTip(nudInitiativeBonus, "Added to the Dexterity modifier: Alert, Jack of All Trades…");
        toolTip.SetToolTip(lblInitiative, "Roll Initiative");
        abilities.Controls.AddRange([initiativeName, nudInitiativeBonus, lblInitiative]);
        grpAbilities = NewGroup("Abilities", abilities);

        // Saving throws and skills: proficiency box, name (click to roll), bonus.
        TableLayoutPanel saves = NewTable(3);
        foreach (Ability ability in Enum.GetValues<Ability>())
        {
            saveRows[ability] = AddRollRow(saves, ability.ToString(), $"{ability} save", ability);
        }
        grpSaves = NewGroup("Saving throws", saves);

        TableLayoutPanel skills = NewTable(3);
        foreach (Skill skill in Skill.All)
        {
            skillRows[skill] = AddRollRow(skills, $"{skill.Name} ({skill.Ability.ToString()[..3]})", skill.Name, skill);
        }
        grpSkills = NewGroup("Skills", skills);

        // Resources: rows, then the buttons to add, delete and reorder.
        resourcesTable = NewTable(4);
        btnAddResource = NewResourceButton("+", "Add a resource (Ki points, Rage, spell slots…)", AddResource);
        btnDeleteResource = NewResourceButton("✕", "Delete the selected resource", DeleteResource);
        btnMoveResourceUp = NewResourceButton("▲", "Move the selected resource up", () => MoveResource(-1));
        btnMoveResourceDown = NewResourceButton("▼", "Move the selected resource down", () => MoveResource(1));
        var resourceButtons = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = Padding.Empty };
        resourceButtons.Controls.AddRange([btnAddResource, btnDeleteResource, btnMoveResourceUp, btnMoveResourceDown]);
        TableLayoutPanel resources = NewTable(1);
        resources.Controls.AddRange([resourcesTable, resourceButtons]);
        grpResources = NewGroup("Resources", resources);

        Controls.AddRange([grpAbilities, grpSaves, grpResources, grpSkills]);
        ShowValues();
        ShowResourceRows();
    }

    // Own flags: a control's Visible reads false until its window is shown.
    private bool showAbilities = true;
    private bool showSaves = true;
    private bool showSkills = true;

    /// <summary>Abilities section (with the proficiency bonus) shown.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowAbilities { get => showAbilities; set => grpAbilities.Visible = showAbilities = value; }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowSaves { get => showSaves; set => grpSaves.Visible = showSaves = value; }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowSkills { get => showSkills; set => grpSkills.Visible = showSkills = value; }

    private bool showResourceSection = true;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowResources { get => showResourceSection; set => grpResources.Visible = showResourceSection = value; }

    /// <summary>True if at least one section is shown.</summary>
    [Browsable(false)]
    public bool HasVisibleSection => ShowAbilities || ShowSaves || ShowSkills || ShowResources;

    /// <summary>Shows the character's values; later changes are written into it.</summary>
    public void ShowCharacter(Character value)
    {
        character = value;
        selectedResource = -1;
        ShowValues();
        ShowResourceRows();
    }

    /// <summary>Calculates the bonuses again, e.g. after a level change (calculated proficiency bonus).</summary>
    public void RefreshBonuses() => ShowValues();

    private void ShowValues()
    {
        isPopulating = true;
        try
        {
            foreach (Ability ability in Enum.GetValues<Ability>())
            {
                NumericUpDown score = scoreBoxes[ability];
                score.Value = Math.Clamp(character.AbilityScore(ability), (int)score.Minimum, (int)score.Maximum);
                modifierLabels[ability].Text = Signed(character.AbilityModifier(ability));
                ShowRow(saveRows[ability], character.SaveProficiency(ability), character.SaveBonus(ability));
            }
            foreach (Skill skill in Skill.All)
            {
                ShowRow(skillRows[skill], character.SkillProficiency(skill), character.SkillBonus(skill));
            }

            cbProficiencyAuto.Checked = character.ProficiencyBonus is null;
            nudProficiency.Enabled = character.ProficiencyBonus is not null;
            nudProficiency.Value = Math.Clamp(character.ProficiencyBonusValue, (int)nudProficiency.Minimum, (int)nudProficiency.Maximum);
            nudInitiativeBonus.Value = Math.Clamp(character.InitiativeBonus ?? 0, (int)nudInitiativeBonus.Minimum, (int)nudInitiativeBonus.Maximum);
            lblInitiative.Text = Signed(character.Initiative);
        }
        finally
        {
            isPopulating = false;
        }
    }

    private static void ShowRow((CheckBox Box, Label Bonus) row, Proficiency proficiency, int bonus)
    {
        row.Box.CheckState = proficiency switch
        {
            Proficiency.Proficient => CheckState.Checked,
            Proficiency.Expertise => CheckState.Indeterminate,
            _ => CheckState.Unchecked,
        };
        row.Bonus.Text = Signed(bonus);
    }

    private static string Signed(int value) => value >= 0 ? $"+{value}" : $"{value}";

    private void Changed()
    {
        ShowValues();
        SheetChanged?.Invoke(this, EventArgs.Empty);
    }

    private void Score_ValueChanged(object? sender, EventArgs e)
    {
        if (isPopulating || sender is not NumericUpDown { Tag: Ability ability } score)
        {
            return;
        }

        character.Abilities ??= new();
        character.Abilities[ability] = (int)score.Value;
        Changed();
    }

    private void NudProficiency_ValueChanged(object? sender, EventArgs e)
    {
        if (isPopulating)
        {
            return;
        }

        character.ProficiencyBonus = (int)nudProficiency.Value;
        Changed();
    }

    /// <summary>0 = no bonus (not written to the file).</summary>
    private void NudInitiativeBonus_ValueChanged(object? sender, EventArgs e)
    {
        if (isPopulating)
        {
            return;
        }

        character.InitiativeBonus = nudInitiativeBonus.Value == 0 ? null : (int)nudInitiativeBonus.Value;
        Changed();
    }

    /// <summary>Checked: calculated from the level (nothing saved). Unchecked: the current value can be changed by hand.</summary>
    private void CbProficiencyAuto_CheckedChanged(object? sender, EventArgs e)
    {
        if (isPopulating)
        {
            return;
        }

        character.ProficiencyBonus = cbProficiencyAuto.Checked ? null : character.ProficiencyBonusValue;
        Changed();
    }

    private void ProficiencyBox_CheckStateChanged(object? sender, EventArgs e)
    {
        if (isPopulating || sender is not CheckBox box)
        {
            return;
        }

        Proficiency proficiency = box.CheckState switch
        {
            CheckState.Checked => Proficiency.Proficient,
            CheckState.Indeterminate => Proficiency.Expertise,
            _ => Proficiency.None,
        };
        switch (box.Tag)
        {
            case Ability ability:
                character.SetSaveProficiency(ability, proficiency);
                break;
            case Skill skill:
                character.SetSkillProficiency(skill, proficiency);
                break;
        }
        Changed();
    }

    #region Resources

    /// <summary>Rebuilds the resource rows: name (click to select, double-click to rename), current / max.</summary>
    private void ShowResourceRows()
    {
        List<Resource> list = character.Resources ?? [];
        if (selectedResource >= list.Count)
        {
            selectedResource = list.Count - 1;
        }

        isPopulating = true;
        resourcesTable.SuspendLayout();
        try
        {
            foreach (Control old in resourcesTable.Controls.Cast<Control>().ToList())
            {
                old.Dispose();
            }
            resourceNames.Clear();

            for (int i = 0; i < list.Count; i++)
            {
                AddResourceRow(list[i], i);
            }
            UpdateResourceSelection();
        }
        finally
        {
            resourcesTable.ResumeLayout();
            isPopulating = false;
        }
    }

    private void AddResourceRow(Resource resource, int index)
    {
        var name = new Label
        {
            Text = resource.Name,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Padding = new Padding(2),
            Margin = new Padding(0, 3, 3, 3),
        };
        name.Click += (_, _) => SelectResource(index);
        name.DoubleClick += (_, _) => RenameResource(index);
        toolTip.SetToolTip(name, "Click to select, double-click to rename");

        var current = new NumericUpDown { Maximum = 9999, Width = 48, TextAlign = HorizontalAlignment.Right, Value = Math.Min(resource.Value, 9999) };
        var max = new NumericUpDown { Maximum = 9999, Width = 48, TextAlign = HorizontalAlignment.Right, Value = Math.Min(resource.Max ?? 0, 9999) };
        toolTip.SetToolTip(max, "Maximum (0 = not entered)");
        current.Enter += (_, _) => SelectResource(index);
        max.Enter += (_, _) => SelectResource(index);

        // Same rules as the hit points: entering the maximum for the first time fills the current value.
        void ValueChanged(object? sender, EventArgs e)
        {
            if (isPopulating)
            {
                return;
            }

            int? maxValue = max.Value == 0 ? null : (int)max.Value;
            int currentValue = (int)current.Value;
            if (sender == max && resource.Max is null && maxValue is not null && currentValue == 0)
            {
                currentValue = maxValue.Value;
                isPopulating = true;
                current.Value = Math.Min(currentValue, 9999);
                isPopulating = false;
            }
            resource.Max = maxValue;
            resource.Current = maxValue is null && currentValue == 0 ? null : currentValue;
            SheetChanged?.Invoke(this, EventArgs.Empty);
        }
        current.ValueChanged += ValueChanged;
        max.ValueChanged += ValueChanged;

        resourceNames.Add(name);
        resourcesTable.Controls.AddRange([name, current, new Label { Text = "/", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 3, 0, 3) }, max]);
    }

    /// <summary>No resource selected: a click on an empty part of the window (see MainForm).</summary>
    public void ClearResourceSelection() => SelectResource(-1);

    private void SelectResource(int index)
    {
        selectedResource = index;
        UpdateResourceSelection();
    }

    /// <summary>Highlights the selected name and enables the buttons that need a selection.</summary>
    private void UpdateResourceSelection()
    {
        for (int i = 0; i < resourceNames.Count; i++)
        {
            bool selected = i == selectedResource;
            resourceNames[i].BackColor = selected ? SystemColors.Highlight : Color.Transparent;
            resourceNames[i].ForeColor = selected ? SystemColors.HighlightText : SystemColors.ControlText;
        }
        int count = resourceNames.Count;
        btnDeleteResource.Enabled = selectedResource >= 0;
        btnMoveResourceUp.Enabled = selectedResource > 0;
        btnMoveResourceDown.Enabled = selectedResource >= 0 && selectedResource < count - 1;
    }

    private void AddResource()
    {
        string? name = InputDialog.Ask(FindForm()!, "Add resource", "Name of the resource (Ki points, Rage, spell slots…):");
        if (string.IsNullOrWhiteSpace(name))
        {
            return;
        }

        character.Resources ??= [];
        character.Resources.Add(new Resource { Name = name.Trim() });
        selectedResource = character.Resources.Count - 1;
        ResourcesChanged();
    }

    private void RenameResource(int index)
    {
        Resource resource = character.Resources![index];
        string? name = InputDialog.Ask(FindForm()!, "Rename resource", "Name of the resource:", resource.Name);
        if (string.IsNullOrWhiteSpace(name) || name.Trim() == resource.Name)
        {
            return;
        }

        resource.Name = name.Trim();
        ResourcesChanged();
    }

    private void DeleteResource()
    {
        if (character.Resources is not { } list || selectedResource < 0)
        {
            return;
        }
        if (MessageBox.Show(FindForm(), $"Delete the resource \"{list[selectedResource].Name}\"?", "Delete resource",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        list.RemoveAt(selectedResource);
        if (list.Count == 0)
        {
            // Nothing written to the file.
            character.Resources = null;
        }
        ResourcesChanged();
    }

    /// <param name="direction">-1 up, 1 down.</param>
    private void MoveResource(int direction)
    {
        int target = selectedResource + direction;
        if (character.Resources is not { } list || selectedResource < 0 || target < 0 || target >= list.Count)
        {
            return;
        }

        (list[selectedResource], list[target]) = (list[target], list[selectedResource]);
        selectedResource = target;
        ResourcesChanged();
    }

    private void ResourcesChanged()
    {
        ShowResourceRows();
        SheetChanged?.Invoke(this, EventArgs.Empty);
    }

    private Button NewResourceButton(string text, string hint, Action click)
    {
        var button = new Button { Text = text, Size = new Size(30, 25), Margin = new Padding(0, 3, 4, 0), UseVisualStyleBackColor = true };
        button.Click += (_, _) => click();
        toolTip.SetToolTip(button, hint);
        return button;
    }

    #endregion

    /// <summary>Adds a row: three-state proficiency box, name to click for a roll, calculated bonus.</summary>
    /// <param name="rollName">Name of the roll in the result ("Strength save", "Athletics").</param>
    /// <param name="tag">The <see cref="Ability"/> (saving throw) or <see cref="Skill"/> of the row.</param>
    private (CheckBox Box, Label Bonus) AddRollRow(TableLayoutPanel table, string text, string rollName, object tag)
    {
        var box = new CheckBox { ThreeState = true, AutoSize = true, Anchor = AnchorStyles.Left, Tag = tag, Margin = new Padding(3, 2, 0, 2) };
        box.CheckStateChanged += ProficiencyBox_CheckStateChanged;
        toolTip.SetToolTip(box, ProficiencyHint);

        var name = new LinkLabel
        {
            Text = text,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            LinkBehavior = LinkBehavior.HoverUnderline,
            Margin = new Padding(0, 2, 3, 2),
        };
        var bonus = new Label { AutoSize = true, Anchor = AnchorStyles.Right, Font = new Font(Font, FontStyle.Bold), Margin = new Padding(3, 2, 3, 2) };
        void Roll()
        {
            int value = tag is Ability ability ? character.SaveBonus(ability) : character.SkillBonus((Skill)tag);
            RollRequested?.Invoke(this, new SheetRollEventArgs(rollName, value));
        }
        name.LinkClicked += (_, _) => Roll();
        bonus.Click += (_, _) => Roll();
        bonus.Cursor = Cursors.Hand;
        toolTip.SetToolTip(name, $"Roll {rollName}: d20 + bonus (Advantage and Disadvantage apply)");
        toolTip.SetToolTip(bonus, $"Roll {rollName}");

        table.Controls.AddRange([box, name, bonus]);
        return (box, bonus);
    }

    private static TableLayoutPanel NewTable(int columns) => new()
    {
        ColumnCount = columns,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        GrowStyle = TableLayoutPanelGrowStyle.AddRows,
        Location = new Point(6, 20),
        Margin = Padding.Empty,
    };

    private static Label NewLabel(string text) => new() { Text = text, AutoSize = true, Anchor = AnchorStyles.Left };

    private static GroupBox NewGroup(string text, TableLayoutPanel content)
    {
        var group = new GroupBox
        {
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(6, 3, 6, 6),
            Margin = new Padding(0, 0, 6, 6),
        };
        content.Dock = DockStyle.Fill;
        group.Controls.Add(content);
        return group;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            toolTip.Dispose();
        }
        base.Dispose(disposing);
    }
}
