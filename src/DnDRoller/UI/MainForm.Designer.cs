namespace DnDRoller.UI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlMain = new Panel();
            characterSheet = new CharacterSheetPanel();
            msMenu = new MenuStrip();
            mnuFile = new ToolStripMenuItem();
            mnuNew = new ToolStripMenuItem();
            mnuOpen = new ToolStripMenuItem();
            mnuSave = new ToolStripMenuItem();
            mnuSaveAs = new ToolStripMenuItem();
            mnuExitSeparator = new ToolStripSeparator();
            mnuExit = new ToolStripMenuItem();
            mnuView = new ToolStripMenuItem();
            mnuWebcamOptions = new ToolStripMenuItem();
            mnuWebcamWindow = new ToolStripMenuItem();
            mnuShowStats = new ToolStripMenuItem();
            mnuSheetSeparator = new ToolStripSeparator();
            mnuShowAbilities = new ToolStripMenuItem();
            mnuShowSaves = new ToolStripMenuItem();
            mnuShowSkills = new ToolStripMenuItem();
            mnuShowResources = new ToolStripMenuItem();
            lblCharacter = new Label();
            txtCharacterName = new TextBox();
            lblClass = new Label();
            txtClass = new TextBox();
            lblLevel = new Label();
            nudLevel = new NumericUpDown();
            lblAc = new Label();
            nudAc = new NumericUpDown();
            lblHp = new Label();
            nudCurrentHp = new NumericUpDown();
            lblMaxHp = new Label();
            nudMaxHp = new NumericUpDown();
            lblTempHp = new Label();
            nudTempHp = new NumericUpDown();
            lblMaxHpBonus = new Label();
            nudMaxHpBonus = new NumericUpDown();
            nudHpAmount = new NumericUpDown();
            btnDamage = new Button();
            btnHeal = new Button();
            btnD20 = new Button();
            lblD20Plus = new Label();
            nudD20Bonus = new NumericUpDown();
            btnD100 = new Button();
            rtbFormula = new RichTextBox();
            btnRoll = new Button();
            cbCrit = new CheckBox();
            cbx2 = new CheckBox();
            cbAdvantage = new CheckBox();
            cbDisadvantage = new CheckBox();
            cbDice3D = new CheckBox();
            cmbBackground = new ComboBox();
            btnClearOverlay = new Button();
            btnWebcamMessage = new Button();
            lblTrayAway = new Label();
            rtbResult = new RichTextBox();
            diceTray = new DiceTray();
            btnClear = new Button();
            lblBookmarks = new Label();
            btnMoveBookmarkUp = new Button();
            btnMoveBookmarkDown = new Button();
            btnAddBookmark = new Button();
            btnEditBookmark = new Button();
            btnDeleteBookmark = new Button();
            lbBookmarks = new ListBox();
            lblBonuses = new Label();
            btnMoveBonusUp = new Button();
            btnMoveBonusDown = new Button();
            btnAddBonus = new Button();
            btnEditBonus = new Button();
            btnDeleteBonus = new Button();
            clbBonuses = new NotesCheckedListBox();
            resultToolTip = new ToolTip(components);
            msMenu.SuspendLayout();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudLevel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCurrentHp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxHp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTempHp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxHpBonus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHpAmount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudD20Bonus).BeginInit();
            SuspendLayout();
            //
            // msMenu
            //
            msMenu.Items.AddRange(new ToolStripItem[] { mnuFile, mnuView });
            msMenu.Location = new Point(0, 0);
            msMenu.Name = "msMenu";
            msMenu.Size = new Size(1160, 24);
            msMenu.TabIndex = 28;
            msMenu.Text = "msMenu";
            //
            // mnuFile
            //
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuNew, mnuOpen, mnuSave, mnuSaveAs, mnuExitSeparator, mnuExit });
            mnuFile.Name = "mnuFile";
            mnuFile.Size = new Size(54, 20);
            mnuFile.Text = "&File";
            //
            // mnuNew
            //
            mnuNew.Name = "mnuNew";
            mnuNew.ShortcutKeys = Keys.Control | Keys.N;
            mnuNew.Size = new Size(240, 22);
            mnuNew.Text = "&New";
            mnuNew.Click += MnuNew_Click;
            //
            // mnuOpen
            //
            mnuOpen.Name = "mnuOpen";
            mnuOpen.ShortcutKeys = Keys.Control | Keys.O;
            mnuOpen.Size = new Size(240, 22);
            mnuOpen.Text = "&Open…";
            mnuOpen.Click += MnuOpen_Click;
            //
            // mnuSave
            //
            mnuSave.Name = "mnuSave";
            mnuSave.ShortcutKeys = Keys.Control | Keys.S;
            mnuSave.Size = new Size(240, 22);
            mnuSave.Text = "&Save";
            mnuSave.Click += MnuSave_Click;
            //
            // mnuSaveAs
            //
            mnuSaveAs.Name = "mnuSaveAs";
            mnuSaveAs.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            mnuSaveAs.Size = new Size(240, 22);
            mnuSaveAs.Text = "Save &As…";
            mnuSaveAs.Click += MnuSaveAs_Click;
            //
            // mnuExitSeparator
            //
            mnuExitSeparator.Name = "mnuExitSeparator";
            mnuExitSeparator.Size = new Size(237, 6);
            //
            // mnuExit
            //
            mnuExit.Name = "mnuExit";
            mnuExit.Size = new Size(240, 22);
            mnuExit.Text = "E&xit";
            mnuExit.Click += MnuExit_Click;
            //
            // mnuView
            //
            mnuView.DropDownItems.AddRange(new ToolStripItem[] { mnuWebcamOptions, mnuWebcamWindow, mnuShowStats, mnuSheetSeparator, mnuShowAbilities, mnuShowSaves, mnuShowResources, mnuShowSkills });
            mnuView.Name = "mnuView";
            mnuView.Size = new Size(44, 20);
            mnuView.Text = "&View";
            //
            // mnuWebcamOptions
            //
            mnuWebcamOptions.Name = "mnuWebcamOptions";
            mnuWebcamOptions.Size = new Size(200, 22);
            mnuWebcamOptions.Text = "&Webcam options…";
            mnuWebcamOptions.Click += MnuWebcamOptions_Click;
            //
            // mnuWebcamWindow
            //
            mnuWebcamWindow.Name = "mnuWebcamWindow";
            mnuWebcamWindow.Size = new Size(200, 22);
            mnuWebcamWindow.Text = "Open webcam &window";
            mnuWebcamWindow.Click += MnuWebcamWindow_Click;
            //
            // mnuShowStats
            //
            mnuShowStats.CheckOnClick = true;
            mnuShowStats.Name = "mnuShowStats";
            mnuShowStats.Size = new Size(240, 22);
            mnuShowStats.Text = "Show &HP and AC on webcam";
            mnuShowStats.CheckedChanged += MnuShowStats_CheckedChanged;
            //
            // mnuSheetSeparator
            //
            mnuSheetSeparator.Name = "mnuSheetSeparator";
            mnuSheetSeparator.Size = new Size(237, 6);
            //
            // mnuShowAbilities
            //
            mnuShowAbilities.CheckOnClick = true;
            mnuShowAbilities.Name = "mnuShowAbilities";
            mnuShowAbilities.Size = new Size(240, 22);
            mnuShowAbilities.Text = "&Abilities";
            mnuShowAbilities.CheckedChanged += MnuSheetSection_CheckedChanged;
            //
            // mnuShowSaves
            //
            mnuShowSaves.CheckOnClick = true;
            mnuShowSaves.Name = "mnuShowSaves";
            mnuShowSaves.Size = new Size(240, 22);
            mnuShowSaves.Text = "Saving &throws";
            mnuShowSaves.CheckedChanged += MnuSheetSection_CheckedChanged;
            //
            // mnuShowSkills
            //
            mnuShowSkills.CheckOnClick = true;
            mnuShowSkills.Name = "mnuShowSkills";
            mnuShowSkills.Size = new Size(240, 22);
            mnuShowSkills.Text = "S&kills";
            mnuShowSkills.CheckedChanged += MnuSheetSection_CheckedChanged;
            //
            // mnuShowResources
            //
            mnuShowResources.CheckOnClick = true;
            mnuShowResources.Name = "mnuShowResources";
            mnuShowResources.Size = new Size(240, 22);
            mnuShowResources.Text = "&Resources";
            mnuShowResources.CheckedChanged += MnuSheetSection_CheckedChanged;
            //
            // lblCharacter
            //
            lblCharacter.AutoSize = true;
            lblCharacter.Location = new Point(33, 15);
            lblCharacter.Name = "lblCharacter";
            lblCharacter.Size = new Size(73, 15);
            lblCharacter.TabIndex = 0;
            lblCharacter.Text = "Character:";
            //
            // txtCharacterName
            //
            txtCharacterName.Location = new Point(115, 12);
            txtCharacterName.Name = "txtCharacterName";
            txtCharacterName.Size = new Size(300, 23);
            txtCharacterName.TabIndex = 1;
            txtCharacterName.TextChanged += TxtCharacterName_TextChanged;
            //
            // lblClass
            //
            lblClass.AutoSize = true;
            lblClass.Location = new Point(435, 15);
            lblClass.Name = "lblClass";
            lblClass.Size = new Size(37, 15);
            lblClass.TabIndex = 2;
            lblClass.Text = "Class:";
            //
            // txtClass
            //
            txtClass.Location = new Point(480, 12);
            txtClass.Name = "txtClass";
            txtClass.Size = new Size(180, 23);
            txtClass.TabIndex = 3;
            txtClass.TextChanged += TxtClass_TextChanged;
            //
            // lblLevel
            //
            lblLevel.AutoSize = true;
            lblLevel.Location = new Point(680, 15);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(37, 15);
            lblLevel.TabIndex = 4;
            lblLevel.Text = "Level:";
            //
            // nudLevel
            //
            nudLevel.Location = new Point(725, 12);
            nudLevel.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            nudLevel.Name = "nudLevel";
            nudLevel.Size = new Size(60, 23);
            nudLevel.TabIndex = 5;
            nudLevel.ValueChanged += NudLevel_ValueChanged;
            //
            // lblAc
            //
            lblAc.AutoSize = true;
            lblAc.Location = new Point(805, 15);
            lblAc.Name = "lblAc";
            lblAc.Size = new Size(26, 15);
            lblAc.TabIndex = 6;
            lblAc.Text = "AC:";
            //
            // nudAc
            //
            nudAc.Location = new Point(835, 12);
            nudAc.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudAc.Name = "nudAc";
            nudAc.Size = new Size(55, 23);
            nudAc.TabIndex = 7;
            nudAc.TextAlign = HorizontalAlignment.Right;
            nudAc.ValueChanged += NudAc_ValueChanged;
            //
            // lblHp
            //
            lblHp.AutoSize = true;
            lblHp.Location = new Point(33, 46);
            lblHp.Name = "lblHp";
            lblHp.Size = new Size(26, 15);
            lblHp.TabIndex = 8;
            lblHp.Text = "HP:";
            //
            // nudCurrentHp
            //
            nudCurrentHp.Location = new Point(115, 43);
            nudCurrentHp.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudCurrentHp.Name = "nudCurrentHp";
            nudCurrentHp.Size = new Size(65, 23);
            nudCurrentHp.TabIndex = 9;
            nudCurrentHp.TextAlign = HorizontalAlignment.Right;
            nudCurrentHp.ValueChanged += NudHp_ValueChanged;
            //
            // lblMaxHp
            //
            lblMaxHp.AutoSize = true;
            lblMaxHp.Location = new Point(184, 46);
            lblMaxHp.Name = "lblMaxHp";
            lblMaxHp.Size = new Size(12, 15);
            lblMaxHp.TabIndex = 10;
            lblMaxHp.Text = "/";
            //
            // nudMaxHp
            //
            nudMaxHp.Location = new Point(200, 43);
            nudMaxHp.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudMaxHp.Name = "nudMaxHp";
            nudMaxHp.Size = new Size(65, 23);
            nudMaxHp.TabIndex = 11;
            nudMaxHp.TextAlign = HorizontalAlignment.Right;
            nudMaxHp.ValueChanged += NudHp_ValueChanged;
            //
            // lblTempHp
            //
            lblTempHp.AutoSize = true;
            lblTempHp.Location = new Point(280, 46);
            lblTempHp.Name = "lblTempHp";
            lblTempHp.Size = new Size(38, 15);
            lblTempHp.TabIndex = 12;
            lblTempHp.Text = "Temp:";
            //
            // nudTempHp
            //
            nudTempHp.Location = new Point(324, 43);
            nudTempHp.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudTempHp.Name = "nudTempHp";
            nudTempHp.Size = new Size(60, 23);
            nudTempHp.TabIndex = 13;
            nudTempHp.TextAlign = HorizontalAlignment.Right;
            nudTempHp.ValueChanged += NudHp_ValueChanged;
            //
            // lblMaxHpBonus
            //
            lblMaxHpBonus.AutoSize = true;
            lblMaxHpBonus.Location = new Point(394, 46);
            lblMaxHpBonus.Name = "lblMaxHpBonus";
            lblMaxHpBonus.Size = new Size(43, 15);
            lblMaxHpBonus.TabIndex = 13;
            lblMaxHpBonus.Text = "Max +:";
            //
            // nudMaxHpBonus
            //
            nudMaxHpBonus.Location = new Point(441, 43);
            nudMaxHpBonus.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudMaxHpBonus.Name = "nudMaxHpBonus";
            nudMaxHpBonus.Size = new Size(60, 23);
            nudMaxHpBonus.TabIndex = 13;
            nudMaxHpBonus.TextAlign = HorizontalAlignment.Right;
            nudMaxHpBonus.ValueChanged += NudMaxHpBonus_ValueChanged;
            //
            // nudHpAmount
            //
            nudHpAmount.Location = new Point(510, 43);
            nudHpAmount.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudHpAmount.Name = "nudHpAmount";
            nudHpAmount.Size = new Size(60, 23);
            nudHpAmount.TabIndex = 14;
            nudHpAmount.TextAlign = HorizontalAlignment.Right;
            //
            // btnDamage
            //
            btnDamage.Location = new Point(576, 42);
            btnDamage.Name = "btnDamage";
            btnDamage.Size = new Size(75, 25);
            btnDamage.TabIndex = 15;
            btnDamage.Text = "Damage";
            btnDamage.UseVisualStyleBackColor = true;
            btnDamage.Click += BtnDamage_Click;
            //
            // btnHeal
            //
            btnHeal.Location = new Point(657, 42);
            btnHeal.Name = "btnHeal";
            btnHeal.Size = new Size(75, 25);
            btnHeal.TabIndex = 16;
            btnHeal.Text = "Heal";
            btnHeal.UseVisualStyleBackColor = true;
            btnHeal.Click += BtnHeal_Click;
            //
            // btnD20
            //
            btnD20.Location = new Point(760, 42);
            btnD20.Name = "btnD20";
            btnD20.Size = new Size(50, 25);
            btnD20.TabIndex = 16;
            btnD20.Text = "d20";
            btnD20.UseVisualStyleBackColor = true;
            btnD20.Click += BtnD20_Click;
            //
            // lblD20Plus
            //
            lblD20Plus.AutoSize = true;
            lblD20Plus.Location = new Point(813, 46);
            lblD20Plus.Name = "lblD20Plus";
            lblD20Plus.Size = new Size(15, 15);
            lblD20Plus.TabIndex = 16;
            lblD20Plus.Text = "+";
            //
            // nudD20Bonus
            //
            nudD20Bonus.Location = new Point(831, 43);
            nudD20Bonus.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudD20Bonus.Minimum = new decimal(new int[] { 99, 0, 0, int.MinValue });
            nudD20Bonus.Name = "nudD20Bonus";
            nudD20Bonus.Size = new Size(50, 23);
            nudD20Bonus.TabIndex = 16;
            nudD20Bonus.TextAlign = HorizontalAlignment.Right;
            //
            // btnD100
            //
            btnD100.Location = new Point(901, 42);
            btnD100.Name = "btnD100";
            btnD100.Size = new Size(55, 25);
            btnD100.TabIndex = 16;
            btnD100.Text = "d100";
            btnD100.UseVisualStyleBackColor = true;
            btnD100.Click += BtnD100_Click;
            //
            // rtbFormula
            //
            rtbFormula.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            rtbFormula.Location = new Point(33, 81);
            rtbFormula.Name = "rtbFormula";
            rtbFormula.Size = new Size(997, 67);
            rtbFormula.TabIndex = 17;
            rtbFormula.Text = "";
            //
            // btnRoll
            //
            btnRoll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRoll.Location = new Point(1036, 81);
            btnRoll.Name = "btnRoll";
            btnRoll.Size = new Size(112, 90);
            btnRoll.TabIndex = 20;
            btnRoll.Text = "Roll";
            btnRoll.UseVisualStyleBackColor = true;
            btnRoll.Click += BtnRoll_Click;
            //
            // cbCrit
            //
            cbCrit.AutoSize = true;
            cbCrit.Location = new Point(33, 152);
            cbCrit.Name = "cbCrit";
            cbCrit.Size = new Size(80, 19);
            cbCrit.TabIndex = 18;
            cbCrit.Text = "Critical hit";
            cbCrit.UseVisualStyleBackColor = true;
            //
            // cbx2
            //
            cbx2.AutoSize = true;
            cbx2.Location = new Point(119, 152);
            cbx2.Name = "cbx2";
            cbx2.Size = new Size(37, 19);
            cbx2.TabIndex = 19;
            cbx2.Text = "x2";
            cbx2.UseVisualStyleBackColor = true;
            //
            // cbAdvantage
            //
            cbAdvantage.AutoSize = true;
            cbAdvantage.Location = new Point(162, 152);
            cbAdvantage.Name = "cbAdvantage";
            cbAdvantage.Size = new Size(80, 19);
            cbAdvantage.TabIndex = 42;
            cbAdvantage.Text = "Advantage";
            cbAdvantage.UseVisualStyleBackColor = true;
            cbAdvantage.CheckedChanged += CbAdvantage_CheckedChanged;
            //
            // cbDisadvantage
            //
            cbDisadvantage.AutoSize = true;
            cbDisadvantage.Location = new Point(248, 152);
            cbDisadvantage.Name = "cbDisadvantage";
            cbDisadvantage.Size = new Size(96, 19);
            cbDisadvantage.TabIndex = 43;
            cbDisadvantage.Text = "Disadvantage";
            cbDisadvantage.UseVisualStyleBackColor = true;
            cbDisadvantage.CheckedChanged += CbDisadvantage_CheckedChanged;
            //
            // cbDice3D
            //
            cbDice3D.AutoSize = true;
            cbDice3D.Location = new Point(360, 152);
            cbDice3D.Name = "cbDice3D";
            cbDice3D.Size = new Size(66, 19);
            cbDice3D.TabIndex = 31;
            cbDice3D.Text = "3D dice";
            cbDice3D.UseVisualStyleBackColor = true;
            cbDice3D.CheckedChanged += CbDice3D_CheckedChanged;
            //
            // cmbBackground
            //
            cmbBackground.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBackground.FormattingEnabled = true;
            cmbBackground.Location = new Point(440, 149);
            cmbBackground.Name = "cmbBackground";
            cmbBackground.Size = new Size(240, 23);
            cmbBackground.TabIndex = 33;
            cmbBackground.Format += CmbBackground_Format;
            cmbBackground.SelectedIndexChanged += CmbBackground_SelectedIndexChanged;
            //
            // btnClearOverlay
            //
            btnClearOverlay.Location = new Point(686, 148);
            btnClearOverlay.Name = "btnClearOverlay";
            btnClearOverlay.Size = new Size(130, 25);
            btnClearOverlay.TabIndex = 34;
            btnClearOverlay.Text = "Clear webcam text";
            btnClearOverlay.UseVisualStyleBackColor = true;
            btnClearOverlay.Click += BtnClearOverlay_Click;
            //
            // btnWebcamMessage
            //
            btnWebcamMessage.Location = new Point(822, 148);
            btnWebcamMessage.Name = "btnWebcamMessage";
            btnWebcamMessage.Size = new Size(110, 25);
            btnWebcamMessage.TabIndex = 41;
            btnWebcamMessage.Text = "Message…";
            btnWebcamMessage.UseVisualStyleBackColor = true;
            btnWebcamMessage.Click += BtnWebcamMessage_Click;
            //
            // lblTrayAway
            //
            lblTrayAway.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblTrayAway.BorderStyle = BorderStyle.FixedSingle;
            lblTrayAway.ForeColor = SystemColors.GrayText;
            lblTrayAway.Location = new Point(708, 188);
            lblTrayAway.Name = "lblTrayAway";
            lblTrayAway.Size = new Size(440, 230);
            lblTrayAway.TabIndex = 35;
            lblTrayAway.Text = "The dice are shown in the webcam window.";
            lblTrayAway.TextAlign = ContentAlignment.MiddleCenter;
            lblTrayAway.Visible = false;
            //
            // rtbResult
            //
            rtbResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbResult.Location = new Point(33, 188);
            rtbResult.BackColor = SystemColors.Window;
            rtbResult.Name = "rtbResult";
            rtbResult.ReadOnly = true;
            rtbResult.Size = new Size(1115, 230);
            rtbResult.TabIndex = 21;
            rtbResult.Text = "";
            rtbResult.MouseLeave += RtbResult_MouseLeave;
            rtbResult.MouseMove += RtbResult_MouseMove;
            //
            // diceTray
            //
            diceTray.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            diceTray.Location = new Point(708, 188);
            diceTray.Name = "diceTray";
            diceTray.Size = new Size(440, 230);
            diceTray.TabIndex = 32;
            diceTray.TabStop = false;
            diceTray.Visible = false;
            //
            // btnClear
            //
            btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClear.Location = new Point(1089, 390);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(59, 28);
            btnClear.TabIndex = 22;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += BtnClear_Click;
            //
            // lblBookmarks
            //
            lblBookmarks.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblBookmarks.AutoSize = true;
            lblBookmarks.Location = new Point(33, 433);
            lblBookmarks.Name = "lblBookmarks";
            lblBookmarks.Size = new Size(68, 15);
            lblBookmarks.TabIndex = 23;
            lblBookmarks.Text = "Bookmarks";
            //
            // btnMoveBookmarkUp
            //
            btnMoveBookmarkUp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnMoveBookmarkUp.Location = new Point(334, 427);
            btnMoveBookmarkUp.Name = "btnMoveBookmarkUp";
            btnMoveBookmarkUp.Size = new Size(35, 25);
            btnMoveBookmarkUp.TabIndex = 29;
            btnMoveBookmarkUp.Text = "▲";
            btnMoveBookmarkUp.UseVisualStyleBackColor = true;
            btnMoveBookmarkUp.Click += BtnMoveBookmarkUp_Click;
            //
            // btnMoveBookmarkDown
            //
            btnMoveBookmarkDown.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnMoveBookmarkDown.Location = new Point(375, 427);
            btnMoveBookmarkDown.Name = "btnMoveBookmarkDown";
            btnMoveBookmarkDown.Size = new Size(35, 25);
            btnMoveBookmarkDown.TabIndex = 30;
            btnMoveBookmarkDown.Text = "▼";
            btnMoveBookmarkDown.UseVisualStyleBackColor = true;
            btnMoveBookmarkDown.Click += BtnMoveBookmarkDown_Click;
            //
            // btnAddBookmark
            //
            btnAddBookmark.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAddBookmark.Location = new Point(416, 427);
            btnAddBookmark.Name = "btnAddBookmark";
            btnAddBookmark.Size = new Size(112, 25);
            btnAddBookmark.TabIndex = 24;
            btnAddBookmark.Text = "Add bookmark";
            btnAddBookmark.UseVisualStyleBackColor = true;
            btnAddBookmark.Click += BtnAddBookmark_Click;
            //
            // btnEditBookmark
            //
            btnEditBookmark.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnEditBookmark.Location = new Point(534, 427);
            btnEditBookmark.Name = "btnEditBookmark";
            btnEditBookmark.Size = new Size(80, 25);
            btnEditBookmark.TabIndex = 25;
            btnEditBookmark.Text = "Edit";
            btnEditBookmark.UseVisualStyleBackColor = true;
            btnEditBookmark.Click += BtnEditBookmark_Click;
            //
            // btnDeleteBookmark
            //
            btnDeleteBookmark.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDeleteBookmark.Location = new Point(620, 427);
            btnDeleteBookmark.Name = "btnDeleteBookmark";
            btnDeleteBookmark.Size = new Size(80, 25);
            btnDeleteBookmark.TabIndex = 26;
            btnDeleteBookmark.Text = "Delete";
            btnDeleteBookmark.UseVisualStyleBackColor = true;
            btnDeleteBookmark.Click += BtnDeleteBookmark_Click;
            //
            // lbBookmarks
            //
            lbBookmarks.AllowDrop = true;
            lbBookmarks.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lbBookmarks.DrawMode = DrawMode.OwnerDrawFixed;
            lbBookmarks.FormattingEnabled = true;
            lbBookmarks.ItemHeight = 15;
            lbBookmarks.Location = new Point(33, 458);
            lbBookmarks.Name = "lbBookmarks";
            lbBookmarks.Size = new Size(667, 199);
            lbBookmarks.TabIndex = 27;
            lbBookmarks.DrawItem += LbBookmarks_DrawItem;
            lbBookmarks.Format += LbBookmarks_Format;
            lbBookmarks.SelectedIndexChanged += LbBookmarks_SelectedIndexChanged;
            lbBookmarks.KeyDown += LbBookmarks_KeyDown;
            lbBookmarks.MouseDoubleClick += LbBookmarks_MouseDoubleClick;
            lbBookmarks.MouseDown += LbBookmarks_MouseDown;
            lbBookmarks.MouseMove += LbBookmarks_MouseMove;
            lbBookmarks.DragOver += LbBookmarks_DragOver;
            lbBookmarks.DragDrop += LbBookmarks_DragDrop;
            //
            // lblBonuses
            //
            lblBonuses.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblBonuses.AutoSize = true;
            lblBonuses.Location = new Point(708, 433);
            lblBonuses.Name = "lblBonuses";
            lblBonuses.Size = new Size(50, 15);
            lblBonuses.TabIndex = 36;
            lblBonuses.Text = "Bonuses";
            //
            // btnMoveBonusUp
            //
            btnMoveBonusUp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnMoveBonusUp.Location = new Point(814, 427);
            btnMoveBonusUp.Name = "btnMoveBonusUp";
            btnMoveBonusUp.Size = new Size(35, 25);
            btnMoveBonusUp.TabIndex = 44;
            btnMoveBonusUp.Text = "▲";
            btnMoveBonusUp.UseVisualStyleBackColor = true;
            btnMoveBonusUp.Click += BtnMoveBonusUp_Click;
            //
            // btnMoveBonusDown
            //
            btnMoveBonusDown.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnMoveBonusDown.Location = new Point(855, 427);
            btnMoveBonusDown.Name = "btnMoveBonusDown";
            btnMoveBonusDown.Size = new Size(35, 25);
            btnMoveBonusDown.TabIndex = 45;
            btnMoveBonusDown.Text = "▼";
            btnMoveBonusDown.UseVisualStyleBackColor = true;
            btnMoveBonusDown.Click += BtnMoveBonusDown_Click;
            //
            // btnAddBonus
            //
            btnAddBonus.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAddBonus.Location = new Point(896, 427);
            btnAddBonus.Name = "btnAddBonus";
            btnAddBonus.Size = new Size(80, 25);
            btnAddBonus.TabIndex = 37;
            btnAddBonus.Text = "Add bonus";
            btnAddBonus.UseVisualStyleBackColor = true;
            btnAddBonus.Click += BtnAddBonus_Click;
            //
            // btnEditBonus
            //
            btnEditBonus.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnEditBonus.Location = new Point(982, 427);
            btnEditBonus.Name = "btnEditBonus";
            btnEditBonus.Size = new Size(80, 25);
            btnEditBonus.TabIndex = 38;
            btnEditBonus.Text = "Edit";
            btnEditBonus.UseVisualStyleBackColor = true;
            btnEditBonus.Click += BtnEditBonus_Click;
            //
            // btnDeleteBonus
            //
            btnDeleteBonus.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDeleteBonus.Location = new Point(1068, 427);
            btnDeleteBonus.Name = "btnDeleteBonus";
            btnDeleteBonus.Size = new Size(80, 25);
            btnDeleteBonus.TabIndex = 39;
            btnDeleteBonus.Text = "Delete";
            btnDeleteBonus.UseVisualStyleBackColor = true;
            btnDeleteBonus.Click += BtnDeleteBonus_Click;
            //
            // clbBonuses
            //
            clbBonuses.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            clbBonuses.CheckOnClick = true;
            clbBonuses.FormattingEnabled = true;
            clbBonuses.IntegralHeight = false;
            clbBonuses.Location = new Point(708, 458);
            clbBonuses.Name = "clbBonuses";
            clbBonuses.Size = new Size(440, 199);
            clbBonuses.TabIndex = 40;
            clbBonuses.Format += ClbBonuses_Format;
            clbBonuses.ItemCheck += ClbBonuses_ItemCheck;
            clbBonuses.SelectedIndexChanged += ClbBonuses_SelectedIndexChanged;
            clbBonuses.KeyDown += ClbBonuses_KeyDown;
            //
            // resultToolTip
            //
            resultToolTip.ShowAlways = true;
            //
            // pnlMain
            //
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 24);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1160, 676);
            pnlMain.TabIndex = 0;
            //
            // characterSheet
            //
            characterSheet.Dock = DockStyle.Left;
            characterSheet.Location = new Point(0, 24);
            characterSheet.Name = "characterSheet";
            characterSheet.TabIndex = 1;
            characterSheet.SheetChanged += CharacterSheet_SheetChanged;
            characterSheet.RollRequested += CharacterSheet_RollRequested;
            characterSheet.SizeChanged += CharacterSheet_SizeChanged;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1160, 700);
            pnlMain.Controls.Add(clbBonuses);
            pnlMain.Controls.Add(btnDeleteBonus);
            pnlMain.Controls.Add(btnEditBonus);
            pnlMain.Controls.Add(btnAddBonus);
            pnlMain.Controls.Add(btnMoveBonusDown);
            pnlMain.Controls.Add(btnMoveBonusUp);
            pnlMain.Controls.Add(lblBonuses);
            pnlMain.Controls.Add(lbBookmarks);
            pnlMain.Controls.Add(btnDeleteBookmark);
            pnlMain.Controls.Add(btnEditBookmark);
            pnlMain.Controls.Add(btnAddBookmark);
            pnlMain.Controls.Add(btnMoveBookmarkDown);
            pnlMain.Controls.Add(btnMoveBookmarkUp);
            pnlMain.Controls.Add(lblBookmarks);
            pnlMain.Controls.Add(btnClear);
            pnlMain.Controls.Add(rtbResult);
            pnlMain.Controls.Add(diceTray);
            pnlMain.Controls.Add(btnWebcamMessage);
            pnlMain.Controls.Add(lblTrayAway);
            pnlMain.Controls.Add(btnClearOverlay);
            pnlMain.Controls.Add(cmbBackground);
            pnlMain.Controls.Add(cbDice3D);
            pnlMain.Controls.Add(cbDisadvantage);
            pnlMain.Controls.Add(cbAdvantage);
            pnlMain.Controls.Add(cbx2);
            pnlMain.Controls.Add(cbCrit);
            pnlMain.Controls.Add(btnRoll);
            pnlMain.Controls.Add(rtbFormula);
            pnlMain.Controls.Add(btnD100);
            pnlMain.Controls.Add(nudD20Bonus);
            pnlMain.Controls.Add(lblD20Plus);
            pnlMain.Controls.Add(btnD20);
            pnlMain.Controls.Add(btnHeal);
            pnlMain.Controls.Add(btnDamage);
            pnlMain.Controls.Add(nudHpAmount);
            pnlMain.Controls.Add(nudMaxHpBonus);
            pnlMain.Controls.Add(lblMaxHpBonus);
            pnlMain.Controls.Add(nudTempHp);
            pnlMain.Controls.Add(lblTempHp);
            pnlMain.Controls.Add(nudMaxHp);
            pnlMain.Controls.Add(lblMaxHp);
            pnlMain.Controls.Add(nudCurrentHp);
            pnlMain.Controls.Add(lblHp);
            pnlMain.Controls.Add(nudAc);
            pnlMain.Controls.Add(lblAc);
            pnlMain.Controls.Add(nudLevel);
            pnlMain.Controls.Add(lblLevel);
            pnlMain.Controls.Add(txtClass);
            pnlMain.Controls.Add(lblClass);
            pnlMain.Controls.Add(txtCharacterName);
            pnlMain.Controls.Add(lblCharacter);
            Controls.Add(pnlMain);
            Controls.Add(characterSheet);
            Controls.Add(msMenu);
            MainMenuStrip = msMenu;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DnDRoller";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            msMenu.ResumeLayout(false);
            msMenu.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudLevel).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAc).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCurrentHp).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxHp).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTempHp).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxHpBonus).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHpAmount).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudD20Bonus).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip msMenu;
        private ToolStripMenuItem mnuFile;
        private ToolStripMenuItem mnuNew;
        private ToolStripMenuItem mnuOpen;
        private ToolStripMenuItem mnuSave;
        private ToolStripMenuItem mnuSaveAs;
        private ToolStripSeparator mnuExitSeparator;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem mnuView;
        private ToolStripMenuItem mnuWebcamOptions;
        private ToolStripMenuItem mnuWebcamWindow;
        private ToolStripMenuItem mnuShowStats;
        private Label lblCharacter;
        private TextBox txtCharacterName;
        private Label lblClass;
        private TextBox txtClass;
        private Label lblLevel;
        private NumericUpDown nudLevel;
        private Label lblAc;
        private NumericUpDown nudAc;
        private Label lblHp;
        private NumericUpDown nudCurrentHp;
        private Label lblMaxHp;
        private NumericUpDown nudMaxHp;
        private Label lblTempHp;
        private NumericUpDown nudTempHp;
        private Label lblMaxHpBonus;
        private NumericUpDown nudMaxHpBonus;
        private NumericUpDown nudHpAmount;
        private Button btnDamage;
        private Button btnHeal;
        private Button btnD20;
        private Label lblD20Plus;
        private NumericUpDown nudD20Bonus;
        private Button btnD100;
        private RichTextBox rtbFormula;
        private Button btnRoll;
        private CheckBox cbCrit;
        private CheckBox cbx2;
        private CheckBox cbAdvantage;
        private CheckBox cbDisadvantage;
        private CheckBox cbDice3D;
        private ComboBox cmbBackground;
        private Button btnClearOverlay;
        private Button btnWebcamMessage;
        private Label lblTrayAway;
        private RichTextBox rtbResult;
        private DiceTray diceTray;
        private Button btnClear;
        private Label lblBookmarks;
        private Button btnMoveBookmarkUp;
        private Button btnMoveBookmarkDown;
        private Button btnAddBookmark;
        private Button btnEditBookmark;
        private Button btnDeleteBookmark;
        private ListBox lbBookmarks;
        private Label lblBonuses;
        private Button btnMoveBonusUp;
        private Button btnMoveBonusDown;
        private Button btnAddBonus;
        private Button btnEditBonus;
        private Button btnDeleteBonus;
        private NotesCheckedListBox clbBonuses;
        private ToolTip resultToolTip;
        private Panel pnlMain;
        private CharacterSheetPanel characterSheet;
        private ToolStripSeparator mnuSheetSeparator;
        private ToolStripMenuItem mnuShowAbilities;
        private ToolStripMenuItem mnuShowSaves;
        private ToolStripMenuItem mnuShowSkills;
        private ToolStripMenuItem mnuShowResources;
    }
}
