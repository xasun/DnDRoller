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
            lblCharacter = new Label();
            txtCharacterName = new TextBox();
            lblClass = new Label();
            txtClass = new TextBox();
            lblLevel = new Label();
            nudLevel = new NumericUpDown();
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
            ((System.ComponentModel.ISupportInitialize)nudLevel).BeginInit();
            SuspendLayout();
            //
            // msMenu
            //
            msMenu.Items.AddRange(new ToolStripItem[] { mnuFile, mnuView });
            msMenu.Location = new Point(0, 0);
            msMenu.Name = "msMenu";
            msMenu.Size = new Size(1160, 24);
            msMenu.TabIndex = 17;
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
            mnuView.DropDownItems.AddRange(new ToolStripItem[] { mnuWebcamOptions, mnuWebcamWindow });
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
            // lblCharacter
            //
            lblCharacter.AutoSize = true;
            lblCharacter.Location = new Point(33, 39);
            lblCharacter.Name = "lblCharacter";
            lblCharacter.Size = new Size(73, 15);
            lblCharacter.TabIndex = 0;
            lblCharacter.Text = "Character:";
            //
            // txtCharacterName
            //
            txtCharacterName.Location = new Point(115, 36);
            txtCharacterName.Name = "txtCharacterName";
            txtCharacterName.Size = new Size(300, 23);
            txtCharacterName.TabIndex = 1;
            txtCharacterName.TextChanged += TxtCharacterName_TextChanged;
            //
            // lblClass
            //
            lblClass.AutoSize = true;
            lblClass.Location = new Point(435, 39);
            lblClass.Name = "lblClass";
            lblClass.Size = new Size(37, 15);
            lblClass.TabIndex = 2;
            lblClass.Text = "Class:";
            //
            // txtClass
            //
            txtClass.Location = new Point(480, 36);
            txtClass.Name = "txtClass";
            txtClass.Size = new Size(180, 23);
            txtClass.TabIndex = 3;
            txtClass.TextChanged += TxtClass_TextChanged;
            //
            // lblLevel
            //
            lblLevel.AutoSize = true;
            lblLevel.Location = new Point(680, 39);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(37, 15);
            lblLevel.TabIndex = 4;
            lblLevel.Text = "Level:";
            //
            // nudLevel
            //
            nudLevel.Location = new Point(725, 36);
            nudLevel.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            nudLevel.Name = "nudLevel";
            nudLevel.Size = new Size(60, 23);
            nudLevel.TabIndex = 5;
            nudLevel.ValueChanged += NudLevel_ValueChanged;
            //
            // rtbFormula
            //
            rtbFormula.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            rtbFormula.Location = new Point(33, 74);
            rtbFormula.Name = "rtbFormula";
            rtbFormula.Size = new Size(997, 67);
            rtbFormula.TabIndex = 6;
            rtbFormula.Text = "";
            //
            // btnRoll
            //
            btnRoll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRoll.Location = new Point(1036, 74);
            btnRoll.Name = "btnRoll";
            btnRoll.Size = new Size(112, 90);
            btnRoll.TabIndex = 9;
            btnRoll.Text = "Roll";
            btnRoll.UseVisualStyleBackColor = true;
            btnRoll.Click += BtnRoll_Click;
            //
            // cbCrit
            //
            cbCrit.AutoSize = true;
            cbCrit.Location = new Point(33, 145);
            cbCrit.Name = "cbCrit";
            cbCrit.Size = new Size(80, 19);
            cbCrit.TabIndex = 7;
            cbCrit.Text = "Critical hit";
            cbCrit.UseVisualStyleBackColor = true;
            //
            // cbx2
            //
            cbx2.AutoSize = true;
            cbx2.Location = new Point(119, 145);
            cbx2.Name = "cbx2";
            cbx2.Size = new Size(37, 19);
            cbx2.TabIndex = 8;
            cbx2.Text = "x2";
            cbx2.UseVisualStyleBackColor = true;
            //
            // cbAdvantage
            //
            cbAdvantage.AutoSize = true;
            cbAdvantage.Location = new Point(162, 145);
            cbAdvantage.Name = "cbAdvantage";
            cbAdvantage.Size = new Size(80, 19);
            cbAdvantage.TabIndex = 33;
            cbAdvantage.Text = "Advantage";
            cbAdvantage.UseVisualStyleBackColor = true;
            cbAdvantage.CheckedChanged += CbAdvantage_CheckedChanged;
            //
            // cbDisadvantage
            //
            cbDisadvantage.AutoSize = true;
            cbDisadvantage.Location = new Point(248, 145);
            cbDisadvantage.Name = "cbDisadvantage";
            cbDisadvantage.Size = new Size(96, 19);
            cbDisadvantage.TabIndex = 34;
            cbDisadvantage.Text = "Disadvantage";
            cbDisadvantage.UseVisualStyleBackColor = true;
            cbDisadvantage.CheckedChanged += CbDisadvantage_CheckedChanged;
            //
            // cbDice3D
            //
            cbDice3D.AutoSize = true;
            cbDice3D.Location = new Point(360, 145);
            cbDice3D.Name = "cbDice3D";
            cbDice3D.Size = new Size(66, 19);
            cbDice3D.TabIndex = 20;
            cbDice3D.Text = "3D dice";
            cbDice3D.UseVisualStyleBackColor = true;
            cbDice3D.CheckedChanged += CbDice3D_CheckedChanged;
            //
            // cmbBackground
            //
            cmbBackground.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBackground.FormattingEnabled = true;
            cmbBackground.Location = new Point(440, 142);
            cmbBackground.Name = "cmbBackground";
            cmbBackground.Size = new Size(240, 23);
            cmbBackground.TabIndex = 22;
            cmbBackground.Format += CmbBackground_Format;
            cmbBackground.SelectedIndexChanged += CmbBackground_SelectedIndexChanged;
            //
            // btnClearOverlay
            //
            btnClearOverlay.Location = new Point(686, 141);
            btnClearOverlay.Name = "btnClearOverlay";
            btnClearOverlay.Size = new Size(130, 25);
            btnClearOverlay.TabIndex = 24;
            btnClearOverlay.Text = "Clear webcam text";
            btnClearOverlay.UseVisualStyleBackColor = true;
            btnClearOverlay.Click += BtnClearOverlay_Click;
            //
            // btnWebcamMessage
            //
            btnWebcamMessage.Location = new Point(822, 141);
            btnWebcamMessage.Name = "btnWebcamMessage";
            btnWebcamMessage.Size = new Size(110, 25);
            btnWebcamMessage.TabIndex = 32;
            btnWebcamMessage.Text = "Message…";
            btnWebcamMessage.UseVisualStyleBackColor = true;
            btnWebcamMessage.Click += BtnWebcamMessage_Click;
            //
            // lblTrayAway
            //
            lblTrayAway.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblTrayAway.BorderStyle = BorderStyle.FixedSingle;
            lblTrayAway.ForeColor = SystemColors.GrayText;
            lblTrayAway.Location = new Point(708, 181);
            lblTrayAway.Name = "lblTrayAway";
            lblTrayAway.Size = new Size(440, 230);
            lblTrayAway.TabIndex = 26;
            lblTrayAway.Text = "The dice are shown in the webcam window.";
            lblTrayAway.TextAlign = ContentAlignment.MiddleCenter;
            lblTrayAway.Visible = false;
            //
            // rtbResult
            //
            rtbResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbResult.Location = new Point(33, 181);
            rtbResult.BackColor = SystemColors.Window;
            rtbResult.Name = "rtbResult";
            rtbResult.ReadOnly = true;
            rtbResult.Size = new Size(1115, 230);
            rtbResult.TabIndex = 10;
            rtbResult.Text = "";
            rtbResult.MouseLeave += RtbResult_MouseLeave;
            rtbResult.MouseMove += RtbResult_MouseMove;
            //
            // diceTray
            //
            diceTray.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            diceTray.Location = new Point(708, 181);
            diceTray.Name = "diceTray";
            diceTray.Size = new Size(440, 230);
            diceTray.TabIndex = 21;
            diceTray.TabStop = false;
            diceTray.Visible = false;
            //
            // btnClear
            //
            btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClear.Location = new Point(1089, 383);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(59, 28);
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += BtnClear_Click;
            //
            // lblBookmarks
            //
            lblBookmarks.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblBookmarks.AutoSize = true;
            lblBookmarks.Location = new Point(33, 426);
            lblBookmarks.Name = "lblBookmarks";
            lblBookmarks.Size = new Size(68, 15);
            lblBookmarks.TabIndex = 12;
            lblBookmarks.Text = "Bookmarks";
            //
            // btnMoveBookmarkUp
            //
            btnMoveBookmarkUp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnMoveBookmarkUp.Location = new Point(334, 420);
            btnMoveBookmarkUp.Name = "btnMoveBookmarkUp";
            btnMoveBookmarkUp.Size = new Size(35, 25);
            btnMoveBookmarkUp.TabIndex = 18;
            btnMoveBookmarkUp.Text = "▲";
            btnMoveBookmarkUp.UseVisualStyleBackColor = true;
            btnMoveBookmarkUp.Click += BtnMoveBookmarkUp_Click;
            //
            // btnMoveBookmarkDown
            //
            btnMoveBookmarkDown.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnMoveBookmarkDown.Location = new Point(375, 420);
            btnMoveBookmarkDown.Name = "btnMoveBookmarkDown";
            btnMoveBookmarkDown.Size = new Size(35, 25);
            btnMoveBookmarkDown.TabIndex = 19;
            btnMoveBookmarkDown.Text = "▼";
            btnMoveBookmarkDown.UseVisualStyleBackColor = true;
            btnMoveBookmarkDown.Click += BtnMoveBookmarkDown_Click;
            //
            // btnAddBookmark
            //
            btnAddBookmark.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAddBookmark.Location = new Point(416, 420);
            btnAddBookmark.Name = "btnAddBookmark";
            btnAddBookmark.Size = new Size(112, 25);
            btnAddBookmark.TabIndex = 13;
            btnAddBookmark.Text = "Add bookmark";
            btnAddBookmark.UseVisualStyleBackColor = true;
            btnAddBookmark.Click += BtnAddBookmark_Click;
            //
            // btnEditBookmark
            //
            btnEditBookmark.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnEditBookmark.Location = new Point(534, 420);
            btnEditBookmark.Name = "btnEditBookmark";
            btnEditBookmark.Size = new Size(80, 25);
            btnEditBookmark.TabIndex = 14;
            btnEditBookmark.Text = "Edit";
            btnEditBookmark.UseVisualStyleBackColor = true;
            btnEditBookmark.Click += BtnEditBookmark_Click;
            //
            // btnDeleteBookmark
            //
            btnDeleteBookmark.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDeleteBookmark.Location = new Point(620, 420);
            btnDeleteBookmark.Name = "btnDeleteBookmark";
            btnDeleteBookmark.Size = new Size(80, 25);
            btnDeleteBookmark.TabIndex = 15;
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
            lbBookmarks.Location = new Point(33, 451);
            lbBookmarks.Name = "lbBookmarks";
            lbBookmarks.Size = new Size(667, 199);
            lbBookmarks.TabIndex = 16;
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
            lblBonuses.Location = new Point(708, 426);
            lblBonuses.Name = "lblBonuses";
            lblBonuses.Size = new Size(50, 15);
            lblBonuses.TabIndex = 27;
            lblBonuses.Text = "Bonuses";
            //
            // btnMoveBonusUp
            //
            btnMoveBonusUp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnMoveBonusUp.Location = new Point(814, 420);
            btnMoveBonusUp.Name = "btnMoveBonusUp";
            btnMoveBonusUp.Size = new Size(35, 25);
            btnMoveBonusUp.TabIndex = 35;
            btnMoveBonusUp.Text = "▲";
            btnMoveBonusUp.UseVisualStyleBackColor = true;
            btnMoveBonusUp.Click += BtnMoveBonusUp_Click;
            //
            // btnMoveBonusDown
            //
            btnMoveBonusDown.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnMoveBonusDown.Location = new Point(855, 420);
            btnMoveBonusDown.Name = "btnMoveBonusDown";
            btnMoveBonusDown.Size = new Size(35, 25);
            btnMoveBonusDown.TabIndex = 36;
            btnMoveBonusDown.Text = "▼";
            btnMoveBonusDown.UseVisualStyleBackColor = true;
            btnMoveBonusDown.Click += BtnMoveBonusDown_Click;
            //
            // btnAddBonus
            //
            btnAddBonus.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAddBonus.Location = new Point(896, 420);
            btnAddBonus.Name = "btnAddBonus";
            btnAddBonus.Size = new Size(80, 25);
            btnAddBonus.TabIndex = 28;
            btnAddBonus.Text = "Add bonus";
            btnAddBonus.UseVisualStyleBackColor = true;
            btnAddBonus.Click += BtnAddBonus_Click;
            //
            // btnEditBonus
            //
            btnEditBonus.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnEditBonus.Location = new Point(982, 420);
            btnEditBonus.Name = "btnEditBonus";
            btnEditBonus.Size = new Size(80, 25);
            btnEditBonus.TabIndex = 29;
            btnEditBonus.Text = "Edit";
            btnEditBonus.UseVisualStyleBackColor = true;
            btnEditBonus.Click += BtnEditBonus_Click;
            //
            // btnDeleteBonus
            //
            btnDeleteBonus.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDeleteBonus.Location = new Point(1068, 420);
            btnDeleteBonus.Name = "btnDeleteBonus";
            btnDeleteBonus.Size = new Size(80, 25);
            btnDeleteBonus.TabIndex = 30;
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
            clbBonuses.Location = new Point(708, 451);
            clbBonuses.Name = "clbBonuses";
            clbBonuses.Size = new Size(440, 199);
            clbBonuses.TabIndex = 31;
            clbBonuses.Format += ClbBonuses_Format;
            clbBonuses.ItemCheck += ClbBonuses_ItemCheck;
            clbBonuses.SelectedIndexChanged += ClbBonuses_SelectedIndexChanged;
            clbBonuses.KeyDown += ClbBonuses_KeyDown;
            //
            // resultToolTip
            //
            resultToolTip.ShowAlways = true;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1160, 669);
            Controls.Add(clbBonuses);
            Controls.Add(btnDeleteBonus);
            Controls.Add(btnEditBonus);
            Controls.Add(btnAddBonus);
            Controls.Add(btnMoveBonusDown);
            Controls.Add(btnMoveBonusUp);
            Controls.Add(lblBonuses);
            Controls.Add(lbBookmarks);
            Controls.Add(btnDeleteBookmark);
            Controls.Add(btnEditBookmark);
            Controls.Add(btnAddBookmark);
            Controls.Add(btnMoveBookmarkDown);
            Controls.Add(btnMoveBookmarkUp);
            Controls.Add(lblBookmarks);
            Controls.Add(btnClear);
            Controls.Add(rtbResult);
            Controls.Add(diceTray);
            Controls.Add(btnWebcamMessage);
            Controls.Add(lblTrayAway);
            Controls.Add(btnClearOverlay);
            Controls.Add(cmbBackground);
            Controls.Add(cbDice3D);
            Controls.Add(cbDisadvantage);
            Controls.Add(cbAdvantage);
            Controls.Add(cbx2);
            Controls.Add(cbCrit);
            Controls.Add(btnRoll);
            Controls.Add(rtbFormula);
            Controls.Add(nudLevel);
            Controls.Add(lblLevel);
            Controls.Add(txtClass);
            Controls.Add(lblClass);
            Controls.Add(txtCharacterName);
            Controls.Add(lblCharacter);
            Controls.Add(msMenu);
            MainMenuStrip = msMenu;
            Name = "MainForm";
            Text = "DnDRoller";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            msMenu.ResumeLayout(false);
            msMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudLevel).EndInit();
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
        private Label lblCharacter;
        private TextBox txtCharacterName;
        private Label lblClass;
        private TextBox txtClass;
        private Label lblLevel;
        private NumericUpDown nudLevel;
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
    }
}
