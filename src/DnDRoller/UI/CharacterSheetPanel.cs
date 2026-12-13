using System.ComponentModel;
using DnDRoller.Models;

namespace DnDRoller.UI;

/// <summary>
///  Main numbers of the character sheet: ability scores and modifiers, proficiency bonus, saving throws and skills.
///  Each section can be hidden (View menu). Clicking a saving throw or a skill asks to roll it (<see cref="RollRequested"/>).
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
    private readonly ToolTip toolTip = new();

    private readonly Dictionary<Ability, NumericUpDown> scoreBoxes = [];
    private readonly Dictionary<Ability, Label> modifierLabels = [];
    private readonly NumericUpDown nudProficiency;
    private readonly CheckBox cbProficiencyAuto;
    private readonly Dictionary<Ability, (CheckBox Box, Label Bonus)> saveRows = [];
    private readonly Dictionary<Skill, (CheckBox Box, Label Bonus)> skillRows = [];

    /// <summary>An ability score, a proficiency or the proficiency bonus was changed by the user.</summary>
    public event EventHandler? SheetChanged;

    /// <summary>A saving throw or a skill was clicked.</summary>
    public event EventHandler<SheetRollEventArgs>? RollRequested;

    public CharacterSheetPanel()
    {
        FlowDirection = FlowDirection.TopDown;
        WrapContents = true;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(6, 4, 0, 4);

        // Abilities: name, score, modifier; then the proficiency bonus.
        TableLayoutPanel abilities = NewTable(3);
        foreach (Ability ability in Enum.GetValues<Ability>())
        {
            var score = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 30,
                Value = 10,
                Width = 48,
                TextAlign = HorizontalAlignment.Right,
                Tag = ability,
            };
            score.ValueChanged += Score_ValueChanged;
            var modifier = new Label { AutoSize = true, Anchor = AnchorStyles.Left, MinimumSize = new Size(28, 0), Font = new Font(Font, FontStyle.Bold) };
            scoreBoxes[ability] = score;
            modifierLabels[ability] = modifier;
            abilities.Controls.AddRange([NewLabel(ability.ToString()), score, modifier]);
        }

        nudProficiency = new NumericUpDown { Minimum = 0, Maximum = 20, Width = 48, TextAlign = HorizontalAlignment.Right };
        nudProficiency.ValueChanged += NudProficiency_ValueChanged;
        cbProficiencyAuto = new CheckBox { Text = "Auto", AutoSize = true, Anchor = AnchorStyles.Left };
        cbProficiencyAuto.CheckedChanged += CbProficiencyAuto_CheckedChanged;
        toolTip.SetToolTip(cbProficiencyAuto, "Calculated from the level: 2 + (level − 1) / 4");
        abilities.Controls.AddRange([NewLabel("Proficiency"), nudProficiency, cbProficiencyAuto]);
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

        Controls.AddRange([grpAbilities, grpSaves, grpSkills]);
        ShowValues();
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

    /// <summary>True if at least one section is shown.</summary>
    [Browsable(false)]
    public bool HasVisibleSection => ShowAbilities || ShowSaves || ShowSkills;

    /// <summary>Shows the character's values; later changes are written into it.</summary>
    public void ShowCharacter(Character value)
    {
        character = value;
        ShowValues();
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
