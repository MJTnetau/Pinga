namespace Pinga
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            btnTogglePanel = new Button();
            panelSettings = new Panel();
            tabControl = new TabControl();
            tabTarget = new TabPage();
            splitContainer = new SplitContainer();
            lblDateCount = new Label();
            lblDateCurr = new Label();
            lblSaveCount = new Label();
            lblDebug2 = new Label();
            lblDebug1 = new Label();
            label5 = new Label();
            lblSelectedTag = new Label();
            btnAdd = new Button();
            txtColour = new TextBox();
            txtHost = new TextBox();
            txtName = new TextBox();
            label4 = new Label();
            label3 = new Label();
            btnColour = new Button();
            btnSave = new Button();
            btnRemove = new Button();
            label2 = new Label();
            label1 = new Label();
            lblSelectedID = new Label();
            lvTargets = new ListView();
            colTarget = new ColumnHeader();
            colHost = new ColumnHeader();
            colStats = new ColumnHeader();
            tabSettings = new TabPage();
            lblHorizSpacing = new Label();
            label6 = new Label();
            trackHorizSpacing = new TrackBar();
            lblScaleVal = new Label();
            lblTrackScale = new Label();
            trackScale = new TrackBar();
            chkShowAverages = new CheckBox();
            tabLog = new TabPage();
            txtLog = new TextBox();
            notifyIcon = new NotifyIcon(components);
            contextMenuStrip = new ContextMenuStrip(components);
            exitToolStripMenuItem = new ToolStripMenuItem();
            colorDialog = new ColorDialog();
            colColour = new ColumnHeader();
            btnDump = new Button();
            panelSettings.SuspendLayout();
            tabControl.SuspendLayout();
            tabTarget.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            tabSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackHorizSpacing).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackScale).BeginInit();
            tabLog.SuspendLayout();
            contextMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // btnTogglePanel
            // 
            btnTogglePanel.ForeColor = Color.Black;
            btnTogglePanel.Location = new Point(12, 7);
            btnTogglePanel.Name = "btnTogglePanel";
            btnTogglePanel.Size = new Size(32, 23);
            btnTogglePanel.TabIndex = 0;
            btnTogglePanel.Text = ">>";
            btnTogglePanel.UseVisualStyleBackColor = true;
            btnTogglePanel.Click += btnTogglePanel_Click;
            // 
            // panelSettings
            // 
            panelSettings.BackColor = Color.FromArgb(64, 64, 64);
            panelSettings.Controls.Add(tabControl);
            panelSettings.Dock = DockStyle.Right;
            panelSettings.Location = new Point(942, 0);
            panelSettings.Margin = new Padding(0);
            panelSettings.Name = "panelSettings";
            panelSettings.Size = new Size(500, 580);
            panelSettings.TabIndex = 1;
            // 
            // tabControl
            // 
            tabControl.Appearance = TabAppearance.FlatButtons;
            tabControl.Controls.Add(tabTarget);
            tabControl.Controls.Add(tabSettings);
            tabControl.Controls.Add(tabLog);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(0, 0);
            tabControl.Margin = new Padding(0);
            tabControl.Name = "tabControl";
            tabControl.Padding = new Point(0, 0);
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(500, 580);
            tabControl.TabIndex = 20;
            tabControl.Layout += tabControl_Layout;
            // 
            // tabTarget
            // 
            tabTarget.BackColor = Color.FromArgb(64, 64, 64);
            tabTarget.Controls.Add(splitContainer);
            tabTarget.Location = new Point(4, 27);
            tabTarget.Name = "tabTarget";
            tabTarget.Padding = new Padding(3);
            tabTarget.Size = new Size(492, 549);
            tabTarget.TabIndex = 0;
            tabTarget.Text = "Targets";
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.FixedPanel = FixedPanel.Panel1;
            splitContainer.Location = new Point(3, 3);
            splitContainer.Name = "splitContainer";
            splitContainer.Orientation = Orientation.Horizontal;
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.BackColor = Color.FromArgb(64, 64, 64);
            splitContainer.Panel1.Controls.Add(lblDateCount);
            splitContainer.Panel1.Controls.Add(lblDateCurr);
            splitContainer.Panel1.Controls.Add(lblSaveCount);
            splitContainer.Panel1.Controls.Add(lblDebug2);
            splitContainer.Panel1.Controls.Add(lblDebug1);
            splitContainer.Panel1.Controls.Add(label5);
            splitContainer.Panel1.Controls.Add(lblSelectedTag);
            splitContainer.Panel1.Controls.Add(btnAdd);
            splitContainer.Panel1.Controls.Add(txtColour);
            splitContainer.Panel1.Controls.Add(txtHost);
            splitContainer.Panel1.Controls.Add(txtName);
            splitContainer.Panel1.Controls.Add(label4);
            splitContainer.Panel1.Controls.Add(label3);
            splitContainer.Panel1.Controls.Add(btnColour);
            splitContainer.Panel1.Controls.Add(btnSave);
            splitContainer.Panel1.Controls.Add(btnRemove);
            splitContainer.Panel1.Controls.Add(label2);
            splitContainer.Panel1.Controls.Add(label1);
            splitContainer.Panel1.Controls.Add(lblSelectedID);
            splitContainer.Panel1MinSize = 100;
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.BackColor = Color.Teal;
            splitContainer.Panel2.Controls.Add(lvTargets);
            splitContainer.Panel2MinSize = 100;
            splitContainer.Size = new Size(486, 543);
            splitContainer.SplitterDistance = 142;
            splitContainer.TabIndex = 20;
            // 
            // lblDateCount
            // 
            lblDateCount.AutoSize = true;
            lblDateCount.Location = new Point(243, 127);
            lblDateCount.Name = "lblDateCount";
            lblDateCount.Size = new Size(17, 15);
            lblDateCount.TabIndex = 36;
            lblDateCount.Text = "--";
            // 
            // lblDateCurr
            // 
            lblDateCurr.AutoSize = true;
            lblDateCurr.Location = new Point(242, 103);
            lblDateCurr.Name = "lblDateCurr";
            lblDateCurr.Size = new Size(17, 15);
            lblDateCurr.TabIndex = 35;
            lblDateCurr.Text = "--";
            // 
            // lblSaveCount
            // 
            lblSaveCount.AutoSize = true;
            lblSaveCount.Location = new Point(270, 81);
            lblSaveCount.Name = "lblSaveCount";
            lblSaveCount.Size = new Size(17, 15);
            lblSaveCount.TabIndex = 34;
            lblSaveCount.Text = "--";
            // 
            // lblDebug2
            // 
            lblDebug2.AutoSize = true;
            lblDebug2.Location = new Point(8, 127);
            lblDebug2.Name = "lblDebug2";
            lblDebug2.Size = new Size(17, 15);
            lblDebug2.TabIndex = 33;
            lblDebug2.Text = "--";
            // 
            // lblDebug1
            // 
            lblDebug1.AutoSize = true;
            lblDebug1.Location = new Point(8, 103);
            lblDebug1.Name = "lblDebug1";
            lblDebug1.Size = new Size(17, 15);
            lblDebug1.TabIndex = 32;
            lblDebug1.Text = "--";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(310, 10);
            label5.Name = "label5";
            label5.Size = new Size(25, 15);
            label5.TabIndex = 31;
            label5.Text = "Tag";
            // 
            // lblSelectedTag
            // 
            lblSelectedTag.AutoSize = true;
            lblSelectedTag.Location = new Point(334, 10);
            lblSelectedTag.Name = "lblSelectedTag";
            lblSelectedTag.Size = new Size(17, 15);
            lblSelectedTag.TabIndex = 30;
            lblSelectedTag.Text = "--";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Silver;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.Black;
            btnAdd.Location = new Point(54, 77);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(63, 26);
            btnAdd.TabIndex = 29;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtColour
            // 
            txtColour.BackColor = Color.FromArgb(48, 48, 48);
            txtColour.BorderStyle = BorderStyle.None;
            txtColour.CharacterCasing = CharacterCasing.Upper;
            txtColour.ForeColor = Color.White;
            txtColour.Location = new Point(81, 10);
            txtColour.MaxLength = 6;
            txtColour.Name = "txtColour";
            txtColour.Size = new Size(131, 16);
            txtColour.TabIndex = 28;
            txtColour.Click += txtColour_TextChanged;
            txtColour.TextChanged += txtColour_TextChanged;
            // 
            // txtHost
            // 
            txtHost.BackColor = Color.FromArgb(48, 48, 48);
            txtHost.BorderStyle = BorderStyle.None;
            txtHost.ForeColor = Color.White;
            txtHost.Location = new Point(57, 54);
            txtHost.Margin = new Padding(5);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(303, 16);
            txtHost.TabIndex = 27;
            txtHost.TextChanged += txtHost_TextChanged;
            // 
            // txtName
            // 
            txtName.BackColor = Color.FromArgb(48, 48, 48);
            txtName.BorderStyle = BorderStyle.None;
            txtName.ForeColor = Color.White;
            txtName.Location = new Point(57, 32);
            txtName.Name = "txtName";
            txtName.Size = new Size(303, 16);
            txtName.TabIndex = 26;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 54);
            label4.Name = "label4";
            label4.Size = new Size(32, 15);
            label4.TabIndex = 25;
            label4.Text = "Host";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 32);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 24;
            label3.Text = "Name";
            // 
            // btnColour
            // 
            btnColour.BackColor = Color.FromArgb(0, 192, 0);
            btnColour.FlatStyle = FlatStyle.Flat;
            btnColour.ForeColor = Color.Black;
            btnColour.Location = new Point(57, 9);
            btnColour.Name = "btnColour";
            btnColour.Size = new Size(18, 17);
            btnColour.TabIndex = 23;
            btnColour.UseVisualStyleBackColor = false;
            btnColour.Click += btnColour_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Silver;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.Black;
            btnSave.Location = new Point(294, 77);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(63, 26);
            btnSave.TabIndex = 22;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.Silver;
            btnRemove.Enabled = false;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.ForeColor = Color.Black;
            btnRemove.Location = new Point(134, 77);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(63, 26);
            btnRemove.TabIndex = 21;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(242, 9);
            label2.Name = "label2";
            label2.Size = new Size(18, 15);
            label2.TabIndex = 20;
            label2.Text = "ID";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 11);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 19;
            label1.Text = "Colour";
            // 
            // lblSelectedID
            // 
            lblSelectedID.AutoSize = true;
            lblSelectedID.Location = new Point(266, 9);
            lblSelectedID.Name = "lblSelectedID";
            lblSelectedID.Size = new Size(17, 15);
            lblSelectedID.TabIndex = 18;
            lblSelectedID.Text = "--";
            // 
            // lvTargets
            // 
            lvTargets.BackColor = Color.FromArgb(64, 64, 64);
            lvTargets.BorderStyle = BorderStyle.None;
            lvTargets.Columns.AddRange(new ColumnHeader[] { colTarget, colHost, colStats });
            lvTargets.Dock = DockStyle.Fill;
            lvTargets.ForeColor = Color.White;
            lvTargets.FullRowSelect = true;
            lvTargets.Location = new Point(0, 0);
            lvTargets.MultiSelect = false;
            lvTargets.Name = "lvTargets";
            lvTargets.ShowGroups = false;
            lvTargets.Size = new Size(486, 397);
            lvTargets.Sorting = SortOrder.Ascending;
            lvTargets.TabIndex = 3;
            lvTargets.UseCompatibleStateImageBehavior = false;
            lvTargets.View = View.Details;
            lvTargets.ColumnClick += lvTargets_ColumnClick;
            lvTargets.SelectedIndexChanged += listViewTargets_SelectedIndexChanged;
            // 
            // colTarget
            // 
            colTarget.Text = "Target  ▼";
            colTarget.Width = 100;
            // 
            // colHost
            // 
            colHost.Text = "Host / IP";
            colHost.Width = 170;
            // 
            // colStats
            // 
            colStats.Text = "Min / Avg / Max";
            // 
            // tabSettings
            // 
            tabSettings.BackColor = Color.FromArgb(64, 64, 64);
            tabSettings.BorderStyle = BorderStyle.FixedSingle;
            tabSettings.Controls.Add(lblHorizSpacing);
            tabSettings.Controls.Add(label6);
            tabSettings.Controls.Add(trackHorizSpacing);
            tabSettings.Controls.Add(lblScaleVal);
            tabSettings.Controls.Add(lblTrackScale);
            tabSettings.Controls.Add(trackScale);
            tabSettings.Controls.Add(chkShowAverages);
            tabSettings.Location = new Point(4, 27);
            tabSettings.Name = "tabSettings";
            tabSettings.Padding = new Padding(3);
            tabSettings.Size = new Size(492, 549);
            tabSettings.TabIndex = 2;
            tabSettings.Text = "Settings";
            // 
            // lblHorizSpacing
            // 
            lblHorizSpacing.AutoSize = true;
            lblHorizSpacing.Location = new Point(322, 140);
            lblHorizSpacing.Name = "lblHorizSpacing";
            lblHorizSpacing.Size = new Size(17, 15);
            lblHorizSpacing.TabIndex = 9;
            lblHorizSpacing.Text = "--";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(18, 140);
            label6.Name = "label6";
            label6.Size = new Size(107, 15);
            label6.TabIndex = 8;
            label6.Text = "Horizontal Spacing";
            // 
            // trackHorizSpacing
            // 
            trackHorizSpacing.Location = new Point(18, 158);
            trackHorizSpacing.Maximum = 25;
            trackHorizSpacing.Minimum = 1;
            trackHorizSpacing.Name = "trackHorizSpacing";
            trackHorizSpacing.Size = new Size(420, 45);
            trackHorizSpacing.TabIndex = 7;
            trackHorizSpacing.Value = 15;
            trackHorizSpacing.ValueChanged += trackHorizSpacing_ValueChanged;
            // 
            // lblScaleVal
            // 
            lblScaleVal.AutoSize = true;
            lblScaleVal.Location = new Point(322, 59);
            lblScaleVal.Name = "lblScaleVal";
            lblScaleVal.Size = new Size(17, 15);
            lblScaleVal.TabIndex = 6;
            lblScaleVal.Text = "--";
            // 
            // lblTrackScale
            // 
            lblTrackScale.AutoSize = true;
            lblTrackScale.Location = new Point(18, 59);
            lblTrackScale.Name = "lblTrackScale";
            lblTrackScale.Size = new Size(75, 15);
            lblTrackScale.TabIndex = 5;
            lblTrackScale.Text = "Vertical Scale";
            // 
            // trackScale
            // 
            trackScale.LargeChange = 10;
            trackScale.Location = new Point(18, 77);
            trackScale.Maximum = 90;
            trackScale.Minimum = -9;
            trackScale.Name = "trackScale";
            trackScale.Size = new Size(420, 45);
            trackScale.SmallChange = 5;
            trackScale.TabIndex = 4;
            trackScale.Value = 10;
            trackScale.ValueChanged += trackScale_ValueChanged;
            // 
            // chkShowAverages
            // 
            chkShowAverages.AutoSize = true;
            chkShowAverages.Location = new Point(141, 19);
            chkShowAverages.Name = "chkShowAverages";
            chkShowAverages.Size = new Size(106, 19);
            chkShowAverages.TabIndex = 0;
            chkShowAverages.Text = "Show Averages";
            chkShowAverages.UseVisualStyleBackColor = true;
            // 
            // tabLog
            // 
            tabLog.BackColor = Color.FromArgb(64, 64, 64);
            tabLog.Controls.Add(txtLog);
            tabLog.Location = new Point(4, 27);
            tabLog.Name = "tabLog";
            tabLog.Padding = new Padding(3);
            tabLog.Size = new Size(492, 549);
            tabLog.TabIndex = 1;
            tabLog.Text = "Logs";
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.FromArgb(48, 48, 48);
            txtLog.BorderStyle = BorderStyle.None;
            txtLog.Dock = DockStyle.Fill;
            txtLog.Font = new Font("Cascadia Mono", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLog.ForeColor = Color.White;
            txtLog.Location = new Point(3, 3);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(486, 543);
            txtLog.TabIndex = 2;
            txtLog.TextChanged += txtLog_TextChanged;
            // 
            // notifyIcon
            // 
            notifyIcon.BalloonTipIcon = ToolTipIcon.Info;
            notifyIcon.ContextMenuStrip = contextMenuStrip;
            notifyIcon.Icon = (Icon)resources.GetObject("notifyIcon.Icon");
            notifyIcon.Text = "Pinga";
            notifyIcon.Visible = true;
            notifyIcon.MouseClick += notifyIcon_MouseClick;
            notifyIcon.MouseDoubleClick += notifyIco1_MouseDoubleClick;
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            contextMenuStrip.Name = "contextMenuStrip1";
            contextMenuStrip.RenderMode = ToolStripRenderMode.Professional;
            contextMenuStrip.ShowImageMargin = false;
            contextMenuStrip.Size = new Size(69, 26);
            contextMenuStrip.Text = "test";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(68, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // colorDialog
            // 
            colorDialog.AnyColor = true;
            colorDialog.FullOpen = true;
            // 
            // colColour
            // 
            colColour.Text = "";
            colColour.Width = 100;
            // 
            // btnDump
            // 
            btnDump.ForeColor = Color.Black;
            btnDump.Location = new Point(64, 7);
            btnDump.Name = "btnDump";
            btnDump.Size = new Size(75, 23);
            btnDump.TabIndex = 21;
            btnDump.Text = "Dump";
            btnDump.UseVisualStyleBackColor = true;
            btnDump.Click += btnDump_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 48, 64);
            ClientSize = new Size(1442, 580);
            Controls.Add(btnDump);
            Controls.Add(panelSettings);
            Controls.Add(btnTogglePanel);
            ForeColor = Color.White;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainForm";
            Text = "Pinga";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            ResizeBegin += MainForm_ResizeBegin;
            ResizeEnd += MainForm_ResizeEnd;
            Paint += MainForm_Paint;
            Resize += MainForm_Resize;
            panelSettings.ResumeLayout(false);
            tabControl.ResumeLayout(false);
            tabTarget.ResumeLayout(false);
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel1.PerformLayout();
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            tabSettings.ResumeLayout(false);
            tabSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackHorizSpacing).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackScale).EndInit();
            tabLog.ResumeLayout(false);
            tabLog.PerformLayout();
            contextMenuStrip.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnTogglePanel;
        private Panel panelSettings;
        private NotifyIcon notifyIcon;
        private ContextMenuStrip contextMenuStrip;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ColorDialog colorDialog;
        private ColumnHeader colColour;
        private TabControl tabControl;
        private TabPage tabTarget;
        private TabPage tabLog;
        private SplitContainer splitContainer;
        private TextBox txtLog;
        private Button btnAdd;
        private TextBox txtColour;
        private TextBox txtHost;
        private TextBox txtName;
        private Label label4;
        private Label label3;
        private Button btnColour;
        private Button btnSave;
        private Button btnRemove;
        private Label label2;
        private Label label1;
        private Label lblSelectedID;
        private ListView lvTargets;
        private ColumnHeader colTarget;
        private ColumnHeader colHost;
        private TabPage tabSettings;
        private CheckBox chkShowAverages;
        private Label label5;
        private Label lblSelectedTag;
        private Button btnDump;
        private Label lblDebug1;
        private Label lblDebug2;
        private Label lblSaveCount;
        private ColumnHeader colStats;
        private Label lblTrackScale;
        private TrackBar trackScale;
        private Label lblScaleVal;
        private Label lblDateCount;
        private Label lblDateCurr;
        private Label label6;
        private TrackBar trackHorizSpacing;
        private Label lblHorizSpacing;
    }
}
