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
            ListViewItem listViewItem1 = new ListViewItem(new string[] { "Google", "google.com", "FF0000", "yyyyyyyy" }, -1, Color.FromArgb(192, 0, 0), Color.Empty, null);
            ListViewItem listViewItem2 = new ListViewItem(new string[] { "Router", "10.1.1.1", "F0F0F0" }, -1, Color.FromArgb(123, 64, 125), Color.Empty, null);
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            button1 = new Button();
            panel1 = new Panel();
            lblSelectedColour = new Label();
            lblSelectedID = new Label();
            button2 = new Button();
            listView1 = new ListView();
            colTarget = new ColumnHeader();
            colHost = new ColumnHeader();
            colColour = new ColumnHeader();
            txtLog = new TextBox();
            notifyIcon1 = new NotifyIcon(components);
            contextMenuStrip1 = new ContextMenuStrip(components);
            exitToolStripMenuItem = new ToolStripMenuItem();
            colorDialog1 = new ColorDialog();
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
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(lblSelectedColour);
            panel1.Controls.Add(lblSelectedID);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(listView1);
            panel1.Controls.Add(txtLog);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(785, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(293, 532);
            panel1.TabIndex = 1;
            // 
            // lblSelectedColour
            // 
            lblSelectedColour.AutoSize = true;
            lblSelectedColour.Location = new Point(15, 254);
            lblSelectedColour.Name = "lblSelectedColour";
            lblSelectedColour.Size = new Size(37, 15);
            lblSelectedColour.TabIndex = 5;
            lblSelectedColour.Text = "------";
            // 
            // lblSelectedID
            // 
            lblSelectedID.AutoSize = true;
            lblSelectedID.Location = new Point(14, 227);
            lblSelectedID.Name = "lblSelectedID";
            lblSelectedID.Size = new Size(12, 15);
            lblSelectedID.TabIndex = 4;
            lblSelectedID.Text = "-";
            // 
            // button2
            // 
            button2.ForeColor = Color.Black;
            button2.Location = new Point(15, 295);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 3;
            button2.Text = "colours";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // listView1
            // 
            listView1.BorderStyle = BorderStyle.None;
            listView1.Columns.AddRange(new ColumnHeader[] { colTarget, colHost, colColour });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Items.AddRange(new ListViewItem[] { listViewItem1, listViewItem2 });
            listView1.Location = new Point(12, 10);
            listView1.MultiSelect = false;
            listView1.Name = "listView1";
            listView1.Size = new Size(267, 200);
            listView1.TabIndex = 2;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // colTarget
            // 
            colTarget.Text = "Target";
            colTarget.Width = 80;
            // 
            // colHost
            // 
            colHost.Text = "Host / IP";
            colHost.Width = 120;
            // 
            // colColour
            // 
            colColour.Text = "Colour";
            colColour.Width = 50;
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.FromArgb(48, 48, 48);
            txtLog.BorderStyle = BorderStyle.None;
            txtLog.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLog.ForeColor = Color.White;
            txtLog.Location = new Point(12, 339);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.Size = new Size(267, 181);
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
        private ColumnHeader colColour;
        private ColumnHeader colTarget;
        private Button button2;
        private ColorDialog colorDialog1;
        private Label lblSelectedID;
        private Label lblSelectedColour;
    }
}
