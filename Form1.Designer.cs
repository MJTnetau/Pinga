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
            ListViewItem listViewItem1 = new ListViewItem(new string[] { "Google", "google.com", "CC00CC" }, -1, Color.Empty, Color.Empty, null);
            ListViewItem listViewItem2 = new ListViewItem(new string[] { "Router", "10.1.1.1", "FF33AA" }, -1, Color.Empty, Color.Empty, null);
            ListViewItem listViewItem3 = new ListViewItem(new string[] { "Cisco", "cisco.com", "44FF22" }, -1);
            ListViewItem listViewItem4 = new ListViewItem(new string[] { "PUBG", "ec2-13-239-35-240.ap-southeast-2.compute.amazonaws.com", "DD6611" }, -1);
            ListViewItem listViewItem5 = new ListViewItem(new string[] { "BBC news", "bbc.co.uk", "C4C4C4" }, -1);
            ListViewItem listViewItem6 = new ListViewItem(new string[] { "Localhost 127", "127.0.0.1", "FFCC11" }, -1);
            ListViewItem listViewItem7 = new ListViewItem(new string[] { "localhost", "localhost", "4532CC" }, -1);
            ListViewItem listViewItem8 = new ListViewItem(new string[] { "sprint ipv6", "2600::", "AAAAAA" }, -1);
            ListViewItem listViewItem9 = new ListViewItem(new string[] { "Google DNS v6", "2001:4860:4860::8844", "FFDDDD" }, -1, Color.Empty, Color.Empty, null);
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            button1 = new Button();
            panel1 = new Panel();
            txtColour = new TextBox();
            txtHost = new TextBox();
            txtName = new TextBox();
            label4 = new Label();
            label3 = new Label();
            btnColour = new Button();
            button4 = new Button();
            button3 = new Button();
            label2 = new Label();
            label1 = new Label();
            lblColourPicked = new Label();
            lblSelectedID = new Label();
            button2 = new Button();
            listView1 = new ListView();
            colTarget = new ColumnHeader();
            colHost = new ColumnHeader();
            txtLog = new TextBox();
            notifyIcon1 = new NotifyIcon(components);
            contextMenuStrip1 = new ContextMenuStrip(components);
            exitToolStripMenuItem = new ToolStripMenuItem();
            colorDialog1 = new ColorDialog();
            colColour = new ColumnHeader();
            panel1.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.ForeColor = Color.Black;
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(32, 23);
            button1.TabIndex = 0;
            button1.Text = ">>";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.Controls.Add(txtColour);
            panel1.Controls.Add(txtHost);
            panel1.Controls.Add(txtName);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnColour);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblColourPicked);
            panel1.Controls.Add(lblSelectedID);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(listView1);
            panel1.Controls.Add(txtLog);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(728, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new Size(350, 532);
            panel1.TabIndex = 1;
            // 
            // txtColour
            // 
            txtColour.BackColor = Color.Gray;
            txtColour.BorderStyle = BorderStyle.None;
            txtColour.Location = new Point(76, 240);
            txtColour.Name = "txtColour";
            txtColour.Size = new Size(131, 16);
            txtColour.TabIndex = 16;
            // 
            // txtHost
            // 
            txtHost.BackColor = Color.Gray;
            txtHost.BorderStyle = BorderStyle.None;
            txtHost.Location = new Point(52, 284);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(285, 16);
            txtHost.TabIndex = 15;
            // 
            // txtName
            // 
            txtName.BackColor = Color.Gray;
            txtName.BorderStyle = BorderStyle.None;
            txtName.Location = new Point(52, 262);
            txtName.Name = "txtName";
            txtName.Size = new Size(285, 16);
            txtName.TabIndex = 14;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 284);
            label4.Name = "label4";
            label4.Size = new Size(32, 15);
            label4.TabIndex = 13;
            label4.Text = "Host";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(7, 262);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 12;
            label3.Text = "Name";
            // 
            // btnColour
            // 
            btnColour.BackColor = Color.FromArgb(0, 192, 0);
            btnColour.FlatStyle = FlatStyle.Flat;
            btnColour.ForeColor = Color.Black;
            btnColour.Location = new Point(52, 239);
            btnColour.Name = "btnColour";
            btnColour.Size = new Size(18, 17);
            btnColour.TabIndex = 11;
            btnColour.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.Silver;
            button4.FlatStyle = FlatStyle.Flat;
            button4.ForeColor = Color.Black;
            button4.Location = new Point(64, 319);
            button4.Name = "button4";
            button4.Size = new Size(63, 26);
            button4.TabIndex = 10;
            button4.Text = "Save";
            button4.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.Silver;
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.Black;
            button3.Location = new Point(156, 319);
            button3.Name = "button3";
            button3.Size = new Size(63, 26);
            button3.TabIndex = 9;
            button3.Text = "Remove";
            button3.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 219);
            label2.Name = "label2";
            label2.Size = new Size(18, 15);
            label2.TabIndex = 8;
            label2.Text = "ID";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 241);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 7;
            label1.Text = "Colour";
            // 
            // lblColourPicked
            // 
            lblColourPicked.AutoSize = true;
            lblColourPicked.Location = new Point(291, 330);
            lblColourPicked.Name = "lblColourPicked";
            lblColourPicked.Size = new Size(37, 15);
            lblColourPicked.TabIndex = 6;
            lblColourPicked.Text = "------";
            // 
            // lblSelectedID
            // 
            lblSelectedID.AutoSize = true;
            lblSelectedID.Location = new Point(52, 219);
            lblSelectedID.Name = "lblSelectedID";
            lblSelectedID.Size = new Size(17, 15);
            lblSelectedID.TabIndex = 4;
            lblSelectedID.Text = "--";
            // 
            // button2
            // 
            button2.ForeColor = Color.Black;
            button2.Location = new Point(253, 348);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 3;
            button2.Text = "colours";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // listView1
            // 
            listView1.BackColor = Color.Gray;
            listView1.BorderStyle = BorderStyle.None;
            listView1.Columns.AddRange(new ColumnHeader[] { colTarget, colHost });
            listView1.ForeColor = Color.White;
            listView1.FullRowSelect = true;
            listView1.HeaderStyle = ColumnHeaderStyle.None;
            listView1.Items.AddRange(new ListViewItem[] { listViewItem1, listViewItem2, listViewItem3, listViewItem4, listViewItem5, listViewItem6, listViewItem7, listViewItem8, listViewItem9 });
            listView1.Location = new Point(0, 0);
            listView1.Margin = new Padding(2);
            listView1.MultiSelect = false;
            listView1.Name = "listView1";
            listView1.ShowGroups = false;
            listView1.Size = new Size(346, 199);
            listView1.TabIndex = 2;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // colTarget
            // 
            colTarget.Text = "Target";
            colTarget.Width = 100;
            // 
            // colHost
            // 
            colHost.Text = "Host / IP";
            colHost.Width = 190;
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.FromArgb(48, 48, 48);
            txtLog.BorderStyle = BorderStyle.None;
            txtLog.Font = new Font("Cascadia Mono", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLog.ForeColor = Color.White;
            txtLog.Location = new Point(3, 390);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.Size = new Size(334, 130);
            txtLog.TabIndex = 0;
            // 
            // notifyIcon1
            // 
            notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
            notifyIcon1.ContextMenuStrip = contextMenuStrip1;
            notifyIcon1.Icon = (Icon)resources.GetObject("notifyIcon1.Icon");
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            notifyIcon1.MouseClick += notifyIcon1_MouseClick;
            notifyIcon1.MouseDoubleClick += notifyIcon1_MouseDoubleClick;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.RenderMode = ToolStripRenderMode.Professional;
            contextMenuStrip1.ShowImageMargin = false;
            contextMenuStrip1.Size = new Size(69, 26);
            contextMenuStrip1.Text = "test";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(68, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // colorDialog1
            // 
            colorDialog1.AnyColor = true;
            colorDialog1.FullOpen = true;
            // 
            // colColour
            // 
            colColour.Text = "";
            colColour.Width = 100;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(1078, 532);
            Controls.Add(panel1);
            Controls.Add(button1);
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
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Panel panel1;
        private TextBox txtLog;
        private NotifyIcon notifyIcon1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ListView listView1;
        private ColumnHeader colHost;
        private ColumnHeader colTarget;
        private Button button2;
        private ColorDialog colorDialog1;
        private Label lblSelectedID;
        private Label lblColourPicked;
        private Label label1;
        private Label label2;
        private Button button3;
        private Button button4;
        private Button btnColour;
        private Label label4;
        private Label label3;
        private TextBox txtName;
        private TextBox txtColour;
        private TextBox txtHost;
        private ColumnHeader colColour;
    }
}
