namespace DiceRoller
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.formulasToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.rollHistoryToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.rollHistoryToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.rollHistoryToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.clearToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hardResetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.campaignToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.chkOpenRoll = new System.Windows.Forms.ToolStripMenuItem();
            this.chkHighlight = new System.Windows.Forms.ToolStripMenuItem();
            this.chkHighlightHighLow = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparatorOptions = new System.Windows.Forms.ToolStripSeparator();
            this.chkOneClickPresetsMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.instructionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.checkForUpdatesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.aboutToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripCommonRolls = new System.Windows.Forms.ToolStrip();
            this.lblQuickRoll = new System.Windows.Forms.ToolStripLabel();
            this.btnRollD4 = new System.Windows.Forms.ToolStripButton();
            this.btnRollD6 = new System.Windows.Forms.ToolStripButton();
            this.btnRollD8 = new System.Windows.Forms.ToolStripButton();
            this.btnRollD10 = new System.Windows.Forms.ToolStripButton();
            this.btnRollD12 = new System.Windows.Forms.ToolStripButton();
            this.btnRollD20 = new System.Windows.Forms.ToolStripButton();
            this.btnRollD100 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparatorToolbar = new System.Windows.Forms.ToolStripSeparator();
            this.btnHardReset = new System.Windows.Forms.ToolStripButton();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.rtbHistory = new System.Windows.Forms.RichTextBox();
            this.lblInputHint = new System.Windows.Forms.Label();
            this.lblHistory = new System.Windows.Forms.Label();
            this.gridFormulas = new System.Windows.Forms.DataGridView();
            this.colFormula = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Formula = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chkOneClickPresets = new System.Windows.Forms.CheckBox();
            this.ctxPresets = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctxRollPreset = new System.Windows.Forms.ToolStripMenuItem();
            this.ctxEditPreset = new System.Windows.Forms.ToolStripMenuItem();
            this.ctxDeletePreset = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.toolStripCommonRolls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridFormulas)).BeginInit();
            this.ctxPresets.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Top;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.campaignToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(900, 24);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loadToolStripMenuItem2,
            this.saveToolStripMenuItem2,
            this.clearToolStripMenuItem,
            this.hardResetToolStripMenuItem,
            this.toolStripSeparator1,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // loadToolStripMenuItem2
            // 
            this.loadToolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.formulasToolStripMenuItem1,
            this.rollHistoryToolStripMenuItem3});
            this.loadToolStripMenuItem2.Name = "loadToolStripMenuItem2";
            this.loadToolStripMenuItem2.Size = new System.Drawing.Size(180, 22);
            this.loadToolStripMenuItem2.Text = "Load...";
            // 
            // formulasToolStripMenuItem1
            // 
            this.formulasToolStripMenuItem1.Name = "formulasToolStripMenuItem1";
            this.formulasToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.formulasToolStripMenuItem1.Text = "Formulas";
            this.formulasToolStripMenuItem1.Click += new System.EventHandler(this.formulasToolStripMenuItem1_Click);
            // 
            // rollHistoryToolStripMenuItem3
            // 
            this.rollHistoryToolStripMenuItem3.Name = "rollHistoryToolStripMenuItem3";
            this.rollHistoryToolStripMenuItem3.Size = new System.Drawing.Size(180, 22);
            this.rollHistoryToolStripMenuItem3.Text = "Roll History";
            this.rollHistoryToolStripMenuItem3.Click += new System.EventHandler(this.rollHistoryToolStripMenuItem3_Click);
            // 
            // saveToolStripMenuItem2
            // 
            this.saveToolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.rollHistoryToolStripMenuItem1,
            this.rollHistoryToolStripMenuItem2});
            this.saveToolStripMenuItem2.Name = "saveToolStripMenuItem2";
            this.saveToolStripMenuItem2.Size = new System.Drawing.Size(180, 22);
            this.saveToolStripMenuItem2.Text = "Save...";
            // 
            // rollHistoryToolStripMenuItem1
            // 
            this.rollHistoryToolStripMenuItem1.Name = "rollHistoryToolStripMenuItem1";
            this.rollHistoryToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.rollHistoryToolStripMenuItem1.Text = "Formulas";
            this.rollHistoryToolStripMenuItem1.Click += new System.EventHandler(this.rollHistoryToolStripMenuItem1_Click);
            // 
            // rollHistoryToolStripMenuItem2
            // 
            this.rollHistoryToolStripMenuItem2.Name = "rollHistoryToolStripMenuItem2";
            this.rollHistoryToolStripMenuItem2.Size = new System.Drawing.Size(180, 22);
            this.rollHistoryToolStripMenuItem2.Text = "Roll History";
            this.rollHistoryToolStripMenuItem2.Click += new System.EventHandler(this.rollHistoryToolStripMenuItem2_Click);
            // 
            // clearToolStripMenuItem
            // 
            this.clearToolStripMenuItem.Name = "clearToolStripMenuItem";
            this.clearToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.clearToolStripMenuItem.Text = "Clear History";
            this.clearToolStripMenuItem.Click += new System.EventHandler(this.clearToolStripMenuItem_Click);
            // 
            // hardResetToolStripMenuItem
            // 
            this.hardResetToolStripMenuItem.Name = "hardResetToolStripMenuItem";
            this.hardResetToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.hardResetToolStripMenuItem.Text = "Hard Reset...";
            this.hardResetToolStripMenuItem.Click += new System.EventHandler(this.hardReset_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // campaignToolStripMenuItem
            // 
            this.campaignToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.chkOpenRoll,
            this.chkHighlight,
            this.chkHighlightHighLow,
            this.toolStripSeparatorOptions,
            this.chkOneClickPresetsMenu});
            this.campaignToolStripMenuItem.Name = "campaignToolStripMenuItem";
            this.campaignToolStripMenuItem.Size = new System.Drawing.Size(118, 20);
            this.campaignToolStripMenuItem.Text = "Campaign Options";
            // 
            // chkOpenRoll
            // 
            this.chkOpenRoll.Checked = true;
            this.chkOpenRoll.CheckOnClick = true;
            this.chkOpenRoll.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOpenRoll.Name = "chkOpenRoll";
            this.chkOpenRoll.Size = new System.Drawing.Size(230, 22);
            this.chkOpenRoll.Text = "Open Rolls";
            this.chkOpenRoll.ToolTipText = "Enable Anima-style exploding open rolls on 1d100.";
            // 
            // chkHighlight
            // 
            this.chkHighlight.Checked = true;
            this.chkHighlight.CheckOnClick = true;
            this.chkHighlight.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHighlight.Name = "chkHighlight";
            this.chkHighlight.Size = new System.Drawing.Size(230, 22);
            this.chkHighlight.Text = "Highlight Crit Success/Failure";
            this.chkHighlight.ToolTipText = "Highlight Natural 20s or Open Rolls as well as Natural 1s and Fumbles.";
            // 
            // chkHighlightHighLow
            // 
            this.chkHighlightHighLow.Checked = true;
            this.chkHighlightHighLow.CheckOnClick = true;
            this.chkHighlightHighLow.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHighlightHighLow.Name = "chkHighlightHighLow";
            this.chkHighlightHighLow.Size = new System.Drawing.Size(230, 22);
            this.chkHighlightHighLow.Text = "Highlight High/Low Rolls";
            this.chkHighlightHighLow.ToolTipText = "Highlight the highest and lowest die results when rolling multiple dice at once.";
            // 
            // toolStripSeparatorOptions
            // 
            this.toolStripSeparatorOptions.Name = "toolStripSeparatorOptions";
            this.toolStripSeparatorOptions.Size = new System.Drawing.Size(227, 6);
            // 
            // chkOneClickPresetsMenu
            // 
            this.chkOneClickPresetsMenu.Checked = false;
            this.chkOneClickPresetsMenu.CheckOnClick = true;
            this.chkOneClickPresetsMenu.Name = "chkOneClickPresetsMenu";
            this.chkOneClickPresetsMenu.Size = new System.Drawing.Size(230, 22);
            this.chkOneClickPresetsMenu.Text = "One-Click Presets";
            this.chkOneClickPresetsMenu.ToolTipText = "Roll saved presets immediately with a single click.";
            this.chkOneClickPresetsMenu.CheckedChanged += new System.EventHandler(this.chkOneClickPresetsMenu_CheckedChanged);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.instructionsToolStripMenuItem,
            this.checkForUpdatesToolStripMenuItem,
            this.toolStripSeparator2,
            this.aboutToolStripMenuItem1});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // instructionsToolStripMenuItem
            // 
            this.instructionsToolStripMenuItem.Name = "instructionsToolStripMenuItem";
            this.instructionsToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.instructionsToolStripMenuItem.Text = "Instructions";
            this.instructionsToolStripMenuItem.Click += new System.EventHandler(this.instructionsToolStripMenuItem_Click);
            // 
            // checkForUpdatesToolStripMenuItem
            // 
            this.checkForUpdatesToolStripMenuItem.Name = "checkForUpdatesToolStripMenuItem";
            this.checkForUpdatesToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.checkForUpdatesToolStripMenuItem.Text = "Check for updates...";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(177, 6);
            // 
            // aboutToolStripMenuItem1
            // 
            this.aboutToolStripMenuItem1.Name = "aboutToolStripMenuItem1";
            this.aboutToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.aboutToolStripMenuItem1.Text = "About...";
            this.aboutToolStripMenuItem1.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // toolStripCommonRolls
            // 
            this.toolStripCommonRolls.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolStripCommonRolls.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStripCommonRolls.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblQuickRoll,
            this.btnRollD4,
            this.btnRollD6,
            this.btnRollD8,
            this.btnRollD10,
            this.btnRollD12,
            this.btnRollD20,
            this.btnRollD100,
            this.toolStripSeparatorToolbar,
            this.btnHardReset});
            this.toolStripCommonRolls.Location = new System.Drawing.Point(0, 24);
            this.toolStripCommonRolls.Name = "toolStripCommonRolls";
            this.toolStripCommonRolls.Size = new System.Drawing.Size(900, 25);
            this.toolStripCommonRolls.TabIndex = 3;
            this.toolStripCommonRolls.Text = "Common Rolls";
            // 
            // lblQuickRoll
            // 
            this.lblQuickRoll.Name = "lblQuickRoll";
            this.lblQuickRoll.Size = new System.Drawing.Size(64, 22);
            this.lblQuickRoll.Text = "Quick Roll:";
            // 
            // btnRollD4
            // 
            this.btnRollD4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRollD4.Name = "btnRollD4";
            this.btnRollD4.Size = new System.Drawing.Size(31, 22);
            this.btnRollD4.Tag = "1d4";
            this.btnRollD4.Text = "1d4";
            this.btnRollD4.ToolTipText = "Roll 1d4";
            this.btnRollD4.Click += new System.EventHandler(this.QuickRollButton_Click);
            // 
            // btnRollD6
            // 
            this.btnRollD6.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRollD6.Name = "btnRollD6";
            this.btnRollD6.Size = new System.Drawing.Size(31, 22);
            this.btnRollD6.Tag = "1d6";
            this.btnRollD6.Text = "1d6";
            this.btnRollD6.ToolTipText = "Roll 1d6";
            this.btnRollD6.Click += new System.EventHandler(this.QuickRollButton_Click);
            // 
            // btnRollD8
            // 
            this.btnRollD8.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRollD8.Name = "btnRollD8";
            this.btnRollD8.Size = new System.Drawing.Size(31, 22);
            this.btnRollD8.Tag = "1d8";
            this.btnRollD8.Text = "1d8";
            this.btnRollD8.ToolTipText = "Roll 1d8";
            this.btnRollD8.Click += new System.EventHandler(this.QuickRollButton_Click);
            // 
            // btnRollD10
            // 
            this.btnRollD10.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRollD10.Name = "btnRollD10";
            this.btnRollD10.Size = new System.Drawing.Size(37, 22);
            this.btnRollD10.Tag = "1d10";
            this.btnRollD10.Text = "1d10";
            this.btnRollD10.ToolTipText = "Roll 1d10";
            this.btnRollD10.Click += new System.EventHandler(this.QuickRollButton_Click);
            // 
            // btnRollD12
            // 
            this.btnRollD12.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRollD12.Name = "btnRollD12";
            this.btnRollD12.Size = new System.Drawing.Size(37, 22);
            this.btnRollD12.Tag = "1d12";
            this.btnRollD12.Text = "1d12";
            this.btnRollD12.ToolTipText = "Roll 1d12";
            this.btnRollD12.Click += new System.EventHandler(this.QuickRollButton_Click);
            // 
            // btnRollD20
            // 
            this.btnRollD20.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRollD20.Name = "btnRollD20";
            this.btnRollD20.Size = new System.Drawing.Size(37, 22);
            this.btnRollD20.Tag = "1d20";
            this.btnRollD20.Text = "1d20";
            this.btnRollD20.ToolTipText = "Roll 1d20";
            this.btnRollD20.Click += new System.EventHandler(this.QuickRollButton_Click);
            // 
            // btnRollD100
            // 
            this.btnRollD100.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRollD100.Name = "btnRollD100";
            this.btnRollD100.Size = new System.Drawing.Size(43, 22);
            this.btnRollD100.Tag = "1d100";
            this.btnRollD100.Text = "1d100";
            this.btnRollD100.ToolTipText = "Roll 1d100";
            this.btnRollD100.Click += new System.EventHandler(this.QuickRollButton_Click);
            // 
            // toolStripSeparatorToolbar
            // 
            this.toolStripSeparatorToolbar.Name = "toolStripSeparatorToolbar";
            this.toolStripSeparatorToolbar.Size = new System.Drawing.Size(6, 25);
            // 
            // btnHardReset
            // 
            this.btnHardReset.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnHardReset.Name = "btnHardReset";
            this.btnHardReset.Size = new System.Drawing.Size(70, 22);
            this.btnHardReset.Text = "Hard Reset";
            this.btnHardReset.ToolTipText = "Clear roll history, saved presets, input, and restore default options.";
            this.btnHardReset.Click += new System.EventHandler(this.hardReset_Click);
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 49);
            this.splitMain.Name = "splitMain";
            this.splitMain.Padding = new System.Windows.Forms.Padding(8);
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.rtbHistory);
            this.splitMain.Panel1.Controls.Add(this.lblInputHint);
            this.splitMain.Panel1.Controls.Add(this.txtInput);
            this.splitMain.Panel1.Controls.Add(this.lblHistory);
            this.splitMain.Panel1MinSize = 300;
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.gridFormulas);
            this.splitMain.Panel2.Controls.Add(this.chkOneClickPresets);
            this.splitMain.Panel2MinSize = 180;
            this.splitMain.Size = new System.Drawing.Size(900, 538);
            this.splitMain.SplitterDistance = 560;
            this.splitMain.TabIndex = 4;
            // 
            // lblHistory
            // 
            this.lblHistory.AutoSize = true;
            this.lblHistory.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHistory.Location = new System.Drawing.Point(0, 0);
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.Padding = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.lblHistory.Size = new System.Drawing.Size(290, 21);
            this.lblHistory.TabIndex = 10;
            this.lblHistory.Text = "Roll History (editable — type notes directly below)";
            // 
            // rtbHistory
            // 
            this.rtbHistory.BackColor = System.Drawing.SystemColors.Window;
            this.rtbHistory.DetectUrls = false;
            this.rtbHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbHistory.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbHistory.HideSelection = false;
            this.rtbHistory.Location = new System.Drawing.Point(0, 21);
            this.rtbHistory.Name = "rtbHistory";
            this.rtbHistory.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbHistory.Size = new System.Drawing.Size(560, 460);
            this.rtbHistory.TabIndex = 8;
            this.rtbHistory.Text = "";
            // 
            // lblInputHint
            // 
            this.lblInputHint.AutoSize = true;
            this.lblInputHint.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblInputHint.Location = new System.Drawing.Point(0, 481);
            this.lblInputHint.Name = "lblInputHint";
            this.lblInputHint.Padding = new System.Windows.Forms.Padding(2, 6, 2, 2);
            this.lblInputHint.Size = new System.Drawing.Size(340, 21);
            this.lblInputHint.TabIndex = 11;
            this.lblInputHint.Text = "Formula (e.g. 4d6kh3+2 # Stat roll) — Enter to roll, Up/Down for history:";
            // 
            // txtInput
            // 
            this.txtInput.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtInput.Location = new System.Drawing.Point(0, 502);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(560, 20);
            this.txtInput.TabIndex = 0;
            this.txtInput.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInput_OnEnter);
            this.txtInput.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.txtTest);
            // 
            // chkOneClickPresets
            // 
            this.chkOneClickPresets.AutoSize = true;
            this.chkOneClickPresets.Dock = System.Windows.Forms.DockStyle.Top;
            this.chkOneClickPresets.Location = new System.Drawing.Point(0, 0);
            this.chkOneClickPresets.Name = "chkOneClickPresets";
            this.chkOneClickPresets.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkOneClickPresets.Size = new System.Drawing.Size(316, 25);
            this.chkOneClickPresets.TabIndex = 12;
            this.chkOneClickPresets.Text = "One-click roll presets";
            this.chkOneClickPresets.UseVisualStyleBackColor = true;
            this.chkOneClickPresets.CheckedChanged += new System.EventHandler(this.chkOneClickPresets_CheckedChanged);
            // 
            // gridFormulas
            // 
            this.gridFormulas.AllowUserToAddRows = false;
            this.gridFormulas.AllowUserToResizeColumns = false;
            this.gridFormulas.AllowUserToResizeRows = false;
            this.gridFormulas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridFormulas.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.gridFormulas.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridFormulas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridFormulas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFormula,
            this.Formula});
            this.gridFormulas.ContextMenuStrip = this.ctxPresets;
            this.gridFormulas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridFormulas.Location = new System.Drawing.Point(0, 25);
            this.gridFormulas.MultiSelect = false;
            this.gridFormulas.Name = "gridFormulas";
            this.gridFormulas.ReadOnly = true;
            this.gridFormulas.RowHeadersVisible = false;
            this.gridFormulas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridFormulas.Size = new System.Drawing.Size(316, 497);
            this.gridFormulas.TabIndex = 9;
            this.gridFormulas.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridFormulas_CellClick);
            this.gridFormulas.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridFormulas_CellDoubleClick);
            // 
            // colFormula
            // 
            this.colFormula.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colFormula.DefaultCellStyle = dataGridViewCellStyle3;
            this.colFormula.HeaderText = "Saved Presets (Double-click)";
            this.colFormula.MinimumWidth = 100;
            this.colFormula.Name = "colFormula";
            this.colFormula.ReadOnly = true;
            this.colFormula.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colFormula.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colFormula.ToolTipText = "Formulas you want to be able to run repeatedly. Right-click for Roll/Edit/Delete.";
            // 
            // Formula
            // 
            this.Formula.HeaderText = "Formula";
            this.Formula.MinimumWidth = 10;
            this.Formula.Name = "Formula";
            this.Formula.ReadOnly = true;
            this.Formula.Visible = false;
            // 
            // ctxPresets
            // 
            this.ctxPresets.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctxRollPreset,
            this.ctxEditPreset,
            this.ctxDeletePreset});
            this.ctxPresets.Name = "ctxPresets";
            this.ctxPresets.Size = new System.Drawing.Size(156, 70);
            // 
            // ctxRollPreset
            // 
            this.ctxRollPreset.Name = "ctxRollPreset";
            this.ctxRollPreset.Size = new System.Drawing.Size(155, 22);
            this.ctxRollPreset.Text = "Roll Now";
            this.ctxRollPreset.Click += new System.EventHandler(this.ctxRollPreset_Click);
            // 
            // ctxEditPreset
            // 
            this.ctxEditPreset.Name = "ctxEditPreset";
            this.ctxEditPreset.Size = new System.Drawing.Size(155, 22);
            this.ctxEditPreset.Text = "Load into Input";
            this.ctxEditPreset.Click += new System.EventHandler(this.ctxEditPreset_Click);
            // 
            // ctxDeletePreset
            // 
            this.ctxDeletePreset.Name = "ctxDeletePreset";
            this.ctxDeletePreset.Size = new System.Drawing.Size(155, 22);
            this.ctxDeletePreset.Text = "Delete Preset";
            this.ctxDeletePreset.Click += new System.EventHandler(this.ctxDeletePreset_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 587);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.toolStripCommonRolls);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(640, 420);
            this.Name = "MainForm";
            this.Text = "Sean's RPG Dice Roller";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStripCommonRolls.ResumeLayout(false);
            this.toolStripCommonRolls.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel1.PerformLayout();
            this.splitMain.Panel2.ResumeLayout(false);
            this.splitMain.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridFormulas)).EndInit();
            this.ctxPresets.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hardResetToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.DataGridView gridFormulas;
        private System.Windows.Forms.ToolStripMenuItem instructionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem loadToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem formulasToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem rollHistoryToolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem rollHistoryToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem rollHistoryToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem campaignToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem chkOpenRoll;
        private System.Windows.Forms.ToolStripMenuItem chkHighlight;
        private System.Windows.Forms.ToolStripMenuItem chkHighlightHighLow;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparatorOptions;
        private System.Windows.Forms.ToolStripMenuItem chkOneClickPresetsMenu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFormula;
        private System.Windows.Forms.DataGridViewTextBoxColumn Formula;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.Label lblInputHint;
        private System.Windows.Forms.ToolStripMenuItem checkForUpdatesToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStripCommonRolls;
        private System.Windows.Forms.ToolStripLabel lblQuickRoll;
        private System.Windows.Forms.ToolStripButton btnRollD4;
        private System.Windows.Forms.ToolStripButton btnRollD6;
        private System.Windows.Forms.ToolStripButton btnRollD8;
        private System.Windows.Forms.ToolStripButton btnRollD10;
        private System.Windows.Forms.ToolStripButton btnRollD12;
        private System.Windows.Forms.ToolStripButton btnRollD20;
        private System.Windows.Forms.ToolStripButton btnRollD100;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparatorToolbar;
        private System.Windows.Forms.ToolStripButton btnHardReset;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.RichTextBox rtbHistory;
        private System.Windows.Forms.CheckBox chkOneClickPresets;
        private System.Windows.Forms.ContextMenuStrip ctxPresets;
        private System.Windows.Forms.ToolStripMenuItem ctxRollPreset;
        private System.Windows.Forms.ToolStripMenuItem ctxEditPreset;
        private System.Windows.Forms.ToolStripMenuItem ctxDeletePreset;
    }
}
