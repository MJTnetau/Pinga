using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Pinga
{
    public partial class MainForm : Form
    {

        // Graphics
        private Graphics? graphDrawingArea;
        private Bitmap? bmpDrawingArea;

        Font fontVerdana = new("Verdana", 7.0f);
        Color currCol = ColorTranslator.FromHtml("#FFFFFF");
        Pen currPen;
        SolidBrush currBrush;

        private int offsetX = 10;
        private int offsetY = 10;

        // ping stuff
        //private List<Task> pingTasks = new();

        private static int id = 1;

        // a manager of all the pings and their data
        private List<Target> targets = [];

        private PeriodicTimer timer;



        // entry point
        public MainForm()
        {
            InitializeComponent();

            // this sets the double buffer properly and stops flickering
            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
            UpdateStyles();

            Log("MJT - Pinga Application");
        }


        private void MainForm_Load(object sender, EventArgs e)
        {
            Log("main form load");

            BufferedGraphicsContext myCon = new BufferedGraphicsContext();

            // do some init stuff
            InitTargets();
            InitGraphArea();

            StartTimer(100);

        }

        private async void StartTimer(int time)
        {
            TimeSpan timeSpan = TimeSpan.FromMilliseconds(time);

            timer = new PeriodicTimer(timeSpan);

            while (await timer.WaitForNextTickAsync())
            {
                await OnTimer();
            }
        }

        private void InitTargets()
        {
            Log("Initialising target IP's");

            LoadAll();

            SetListColours();
        }

        private void SetListColours()
        {
            for (int i = 0; i < lvTargets.Items.Count; i++)
            {
                lvTargets.Items[i].ForeColor = ColorTranslator.FromHtml("#" + lvTargets.Items[i].SubItems[2].Text);
            }
        }

        private void InitGraphArea()
        {
            Log("Initialising graph area");

            //Setup the graphics area
            bmpDrawingArea = new Bitmap(800, 600);
            graphDrawingArea = Graphics.FromImage(bmpDrawingArea);

            // For Pretty mode
            graphDrawingArea.SmoothingMode = SmoothingMode.AntiAlias;
            graphDrawingArea.CompositingQuality = CompositingQuality.HighQuality;
            graphDrawingArea.Clear(Color.Black);
        }




        private async Task OnTimer()
        {

            foreach (Target target in targets.ToList())
            {
                using Ping p = new Ping();
                var reply = await p.SendPingAsync(target.hostname);
                await target.AddResult((int)reply.RoundtripTime);
                //Log("pinging " + target.hostname + "  " + reply.Status.ToString() + " " + reply.RoundtripTime);
            }

            // draw graph
            DrawGraphs();
            this.Invalidate();
        }

        private void DrawGraphs()
        {
            //Log("inside DrawGraphs");

            graphDrawingArea.Clear(Color.Black);

            foreach (Target target in targets)
            {

                int lastX = 0, lastY = 0;
                int currX = 0, currY = 0;

                currCol = ColorTranslator.FromHtml("#"+target.colour);
                currPen = new Pen(currCol, 1.5f);
                currBrush = new SolidBrush(currCol);

                for (int i = 0; i < target.results.Count; i++)
                {
                    currX += 2;
                    currY = (int)target.results[i];
                    graphDrawingArea.DrawLine(currPen, lastX,lastY,currX, currY);
                    lastX = currX;
                    lastY = currY;
                }



                //graphDrawingArea.DrawLine(currPen, offsetX, (int)target.average + offsetY, 800+offsetX, (int)target.average+offsetY);
            }



        }





        // form buttons
        private void btnTogglePanel_Click(object sender, EventArgs e)
        {
            panelSettings.Visible = !panelSettings.Visible;
        }





        // app / form handlers
        #region context menu handlers

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        #endregion

        #region icon handlers
        private void notifyIco1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Show();
            this.WindowState = FormWindowState.Normal;
        }

        private void notifyIcon_MouseClick(object sender, MouseEventArgs e)
        {
            //Show();
            //this.WindowState = FormWindowState.Normal;
            //notifyIcon1.Visible = false;
        }
        #endregion

        #region resize handlers

        private void MainForm_ResizeBegin(object sender, EventArgs e)
        {
            //Log("ResizeBegin");
        }

        private void MainForm_ResizeEnd(object sender, EventArgs e)
        {
            //Log("ResizeEnd");
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            //Log("Resize");
        }

        #endregion

        #region form handlers
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                notifyIcon.Visible = true;
                Hide();
                e.Cancel = true;
            }
        }

        #endregion



        private void MainForm_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawImage(bmpDrawingArea, 5, 5);
        }


        private void listViewTargets_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = -1;

            if (lvTargets.SelectedItems.Count > 0)
            {
                id = lvTargets.Items.IndexOf(lvTargets.SelectedItems[0]);

                txtColour.Text = lvTargets.Items[id].SubItems[2].Text;
                btnColour.BackColor = ColorTranslator.FromHtml("#" + lvTargets.Items[id].SubItems[2].Text);
                txtName.Text = lvTargets.Items[id].Text;
                txtHost.Text = lvTargets.Items[id].SubItems[1].Text;
                lblSelectedID.Text = id.ToString();
                lblSelectedTag.Text = lvTargets.Items[id].Tag.ToString();
                btnRemove.Enabled = true;
            }
            else
            {
                btnColour.BackColor = ColorTranslator.FromHtml("#000000");
                lblSelectedID.Text = "";
                txtColour.Text = "";
                txtName.Text = "";
                txtHost.Text = "";
                lblSelectedTag.Text = "";
                btnRemove.Enabled = false;
            }

            //Log(id.ToString());
        }







        ///////////////////////////////////////////////////////////////
        /// Load / Save 
        private void LoadAll()
        {
            try
            {
                // Read and show each line from the file.
                string line = "";
                using StreamReader sr = new("config.txt");
                while ((line = sr.ReadLine()) != null)
                {
                    string[] parts = line.Split(',');
                    string[] row = { parts[0], parts[1], parts[2] };

                    int id = getId();

                    var lvi = new ListViewItem(row);
                    lvi.Tag = id;
                    lvTargets.Items.Add(lvi);

                    Target t = new(id, parts[0], parts[1], parts[2]);
                    targets.Add(t);
                }
            }
            catch (FileNotFoundException fileNotFoundException)
            {
                Log(fileNotFoundException.Message);
            }
            catch (Exception e)
            {
                Log(e.ToString());
            }


        }

        private void SaveAll()
        {
            using (StreamWriter sw = new StreamWriter("config.txt"))
            {
                for (int i = 0; i < lvTargets.Items.Count; i++)
                {
                    sw.WriteLine(lvTargets.Items[i].Text + "," + lvTargets.Items[i].SubItems[1].Text + "," + lvTargets.Items[i].SubItems[2].Text);
                }
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveAll();
        }


        ///////////////////////////////////////////////////////////////
        /// Add Remove Items
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int id = getId();
                string[] row = { "New Entry", "127.0.0.1", "FFFFFF" };

                var lvi = new ListViewItem(row);
                lvi.Tag = id;
                lvTargets.Items.Add(lvi);

                Target t = new(id, "New Entry", "127.0.0.1", "FFFFFF");
                targets.Add(t);

                SaveAll();
            }
            catch (Exception ex)
            {
                Log(ex.ToString());
            }

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int id = -1;
            int tag = -1;

            if (lvTargets.SelectedItems.Count > 0)
            {
                id = lvTargets.Items.IndexOf(lvTargets.SelectedItems[0]);
                tag = (int)lvTargets.SelectedItems[0].Tag;

                // track target with .tag as the link to the list<> id
                for (int i = 0; i < targets.Count; i++)
                {
                    if (tag == targets[i].id)
                    {
                        targets.RemoveAt(i);
                    }
                    else
                    {
                        Log("Unable to find target with the correct Tag");
                    }
                }

                lvTargets.Items.RemoveAt(id);

                SaveAll();
            }

        }


        ///////////////////////////////////////////////////////////////
        /// Text / host / colour changed events
        private void txtColour_TextChanged(object sender, EventArgs e)
        {
            if (txtColour.Text == null || txtColour.Text == "")
            {
                //Log("Textbox is null");
                return;
            }

            if (IsHexString(txtColour.Text))
            {
                string code = txtColour.Text;
                int id = -1;

                Color newColour = ColorTranslator.FromHtml("#" + code);

                if (lvTargets.SelectedItems.Count > 0)
                {
                    btnColour.BackColor = newColour;

                    id = lvTargets.Items.IndexOf(lvTargets.SelectedItems[0]);
                    lvTargets.Items[id].SubItems[2].Text = code;
                    lvTargets.Items[id].ForeColor = newColour;

                    targets[id].colour = code;
                }

                SaveAll();
            }
            else
            {
                Log("Enter a correct Hex colour code");
                txtColour.Text = "";
            }
            return;
        }

        private void btnColour_Click(object sender, EventArgs e)
        {

            colorDialog.Color = btnColour.BackColor;

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                string code = (colorDialog.Color.ToArgb() & 0x00FFFFFF).ToString("X6");
                txtColour.Text = code;
                btnColour.BackColor = ColorTranslator.FromHtml("#" + code);

                int id = -1;
                if (lvTargets.SelectedItems.Count > 0)
                {
                    id = lvTargets.Items.IndexOf(lvTargets.SelectedItems[0]);
                    lvTargets.Items[id].SubItems[2].Text = code;
                    lvTargets.Items[id].ForeColor = ColorTranslator.FromHtml("#" + code);

                    targets[id].colour = code;
                }
            }


            // call save on the data
            SaveAll();

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            int id = -1;
            if (lvTargets.SelectedItems.Count > 0)
            {
                id = lvTargets.Items.IndexOf(lvTargets.SelectedItems[0]);
                lvTargets.Items[id].Text = txtName.Text;
            }

            SaveAll();
        }

        private void txtHost_TextChanged(object sender, EventArgs e)
        {
            int id = -1;
            if (lvTargets.SelectedItems.Count > 0)
            {
                id = lvTargets.Items.IndexOf(lvTargets.SelectedItems[0]);
                lvTargets.Items[id].SubItems[1].Text = txtHost.Text;


            }
            SaveAll();

        }

        private void txtLog_TextChanged(object sender, EventArgs e)
        {
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.ScrollToCaret();
        }

        // this event needs to be fired to get the txtLog scrolling started
        private void tabControl_Layout(object sender, LayoutEventArgs e)
        {
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.ScrollToCaret();
        }



        ///////////////////////////////////////////////////////////////
        /// utility
        #region logging

        private void Log(string msg)
        {
            // can write logs to a file here

            // else log to screen textfield
            txtLog.AppendText(msg + "\r\n");
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.ScrollToCaret();
        }

        #endregion


        /// Generate a unique id for life of the application
        static int getId()
        {
            return Interlocked.Increment(ref id); //threadsafe version of id++
        }

        /// Hex and Regex helpers
        [GeneratedRegex("^[0-9a-fA-F]*$")]
        private static partial Regex rgxHexString();

        public static bool IsHexString(string value)
        {
            if (!rgxHexString().IsMatch(value))
            {
                return false;
            }

            return true;
        }

        private void btnDump_Click(object sender, EventArgs e)
        {
            Log("-- Targets -------------------");
            foreach (Target tt in targets.ToList())
            {
                Log(tt.ToString());
            }
        }



    }
}
