using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net.NetworkInformation;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Pinga
{
    public partial class MainForm : Form
    {

        private int formWidth = 1000;
        private int formHeight = 800;

        private int marginX = 0; //10          // offset the draw area from top left of the window
        private int marginY = 0; //10
        private int offsetX = 70; //10          // offset the graphics lines etc
        private int offsetY = 70; //10

        private double scaleY = 1;

        private bool rightToLeft = false;

        private int numGridsHor = 8;        // horizontal gridlines
        private int gridSpacing = 50;
        private int gridWidth = 1000;

        //private int numGridsVer = 20;       // vert time lines
        //private int vertSpacing = 50;

        private int timerDraw = 20;       // length of timer between draw updates

        private int maxPings = 100;          // number of pings to hold in the set
        private int pixelsPerHoriz = 15;    // horizontal width between pings

        // Graphics
        private Graphics? graphDrawingArea;
        private Bitmap? bmpDrawingArea;

        Color colBackground = ColorTranslator.FromHtml("#000000");
        Color colGridlines = ColorTranslator.FromHtml("#333333");

        Font fontVerdana = new("Verdana", 7.0f);
        Color colCurrent = ColorTranslator.FromHtml("#FFFFFF");

        Pen penCurrent;
        Pen penWhite = new Pen(Color.White, 1.0f);
        Pen penGrey = new Pen(Color.Gray, 1.0f);

        SolidBrush brushCurrent;

        private Stopwatch swAsyncLoop;
        private Stopwatch swAll;
        private int saveCount = 0;

        private static int idList = 1;
        private static int idPing = 1;


        private PeriodicTimer timer;



        private int selectedId = -1;



        private static PingManager pingManager;


        // entry point
        public MainForm()
        {
            InitializeComponent();

            this.Width = formWidth;
            this.Height = formHeight;

            // this sets the double buffer properly and stops flickering
            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
            UpdateStyles();

            Log("MJT - Pinga Application");
        }


        private void MainForm_Load(object sender, EventArgs e)
        {
            Log("main form load");
            
            InitPingManager();

            InitGraphArea();
            //_ = new BufferedGraphicsContext();

            InitTargets();
            

            StartTimer(timerDraw);

        }

        private async Task InitPingManager()
        {
            Log("Inside InitPingManager");
            
            pingManager = new PingManager();
            
            // Start pinging
            var managerTask = pingManager.StartAsync();

        }






        private void InitTargets()
        {
            Log("Initialising target IP's");

            LoadAll();

            SetListColours();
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

        private void SetListColours()
        {
            for (int i = 0; i < lvTargets.Items.Count; i++)
            {
                lvTargets.Items[i].ForeColor = ColorTranslator.FromHtml("#" + lvTargets.Items[i].SubItems[2].Text);
            }
        }


        private async void StartTimer(int time)
        {
            TimeSpan timeSpan = TimeSpan.FromMilliseconds(time);

            timer = new PeriodicTimer(timeSpan);

            while (await timer.WaitForNextTickAsync())
            {

                swAsyncLoop = new Stopwatch();
                swAsyncLoop.Start();
                OnTimer();
                swAsyncLoop.Stop();
                lblDebug1.Text = "swAsyncLoop: " + swAsyncLoop.Elapsed.TotalMilliseconds + "ms";
                swAsyncLoop.Reset();
            }
        }

        private async Task OnTimer()
        {

            DrawGrid();
            DrawAverages();
            DrawGraphs();

            this.Invalidate();
        }




        private void DrawGrid()
        {
            graphDrawingArea.Clear(colBackground);

            colCurrent = colGridlines;
            penCurrent = new Pen(colCurrent, 1.0f);
            brushCurrent = new SolidBrush(colCurrent);



            //horizontal
            for (int i = 0; i < numGridsHor; i++)
            {
                string ms = (i * gridSpacing).ToString();
                graphDrawingArea.DrawLine(penCurrent, 0, (int)(i * gridSpacing * scaleY)+offsetY, gridWidth, (int)(i * gridSpacing * scaleY) + offsetY);
                graphDrawingArea.DrawString(ms + " ms", fontVerdana, brushCurrent, gridWidth - 40, (float)(i * gridSpacing * scaleY) + offsetY);
                graphDrawingArea.DrawString(ms + " ms", fontVerdana, brushCurrent, 10, (float)(i * gridSpacing * scaleY) + offsetY);
            }

            graphDrawingArea.DrawLine(penCurrent, 0, (int)(-5 * scaleY) + offsetY, gridWidth, (int)(-5 * scaleY) + offsetY);
            graphDrawingArea.DrawString(" -5", fontVerdana, brushCurrent, gridWidth - 40, (float)(-5 * scaleY) + offsetY);

            graphDrawingArea.DrawLine(penCurrent, 0, (int)(-10 * scaleY) + offsetY, gridWidth, (int)(-10 * scaleY) + offsetY);
            graphDrawingArea.DrawString(" -10", fontVerdana, brushCurrent, gridWidth - 40, (float)(-10 * scaleY) + offsetY);


        }


        private void DrawGraphs()
        {
            foreach (Target t in pingManager.GetTargets())
            {
                var listResults = t.GetPingResults();

                int prevX = 0, prevY = 0, lastY = 0;
                int currX = 0, currY = 0, lastX = 0;
                int rawCurrY = 0;
                int lastGoodX = 0, lastGoodY = 0;

                colCurrent = ColorTranslator.FromHtml("#AA" + t.Colour);
                penCurrent = new Pen(colCurrent, 2.0f);
                brushCurrent = new SolidBrush(colCurrent);
                // setting pen thickness and alpha
                // choose a different pen if the selected target is highlighted
                if (selectedId == t.Id)
                {
                    colCurrent = ColorTranslator.FromHtml("#AA" + t.Colour);
                    penCurrent = new Pen(colCurrent, 3.5f);
                }
                else
                {
                    colCurrent = ColorTranslator.FromHtml("#33" + t.Colour);
                    penCurrent = new Pen(colCurrent, 1.5f);
                }

                if (selectedId == -1)
                {
                    colCurrent = ColorTranslator.FromHtml("#AA" + t.Colour);
                    penCurrent = new Pen(colCurrent, 1.5f);
                }
                

                // iterate over the ping results set
                for (int i = 0; i < listResults.Length; i++)
                {                    
                    rawCurrY = (int)listResults[i].PingTime;
                    currY = (int)(rawCurrY * scaleY);
                    currX += pixelsPerHoriz;

                    // setting colour and line style of each part of the line
                    // if a ping has not yet replied, or has failed
                    if ((int)listResults[i].PingTime < 0)
                    {
                        // it could be in one of several error states
                        // or successful, set to targets colour
                        switch (rawCurrY)
                        {

                            case -10: // sent but not received
                                penCurrent.DashStyle = DashStyle.Dot;
                                break;
                            case -8: // TIMED OUT
                                penCurrent.Color = Color.Orange;
                                penCurrent.DashStyle = DashStyle.Dash;
                                break;
                            case -7: // DESTINATION
                                penCurrent.Color = Color.Magenta;
                                penCurrent.DashStyle = DashStyle.DashDotDot;
                                break;
                            case -6: // UNKNOWN
                                penCurrent.Color = Color.Magenta;
                                penCurrent.DashStyle = DashStyle.DashDotDot;
                                break;
                            case -5: // DEFAULT
                                penCurrent.Color = Color.Magenta;
                                penCurrent.DashStyle = DashStyle.DashDotDot;
                                break;
                            case -4: // Ping Exception
                                penCurrent.Color = Color.Magenta;
                                penCurrent.DashStyle = DashStyle.DashDotDot;
                                break;
                            case -3: // Exception
                                penCurrent.Color = Color.Magenta;
                                penCurrent.DashStyle = DashStyle.DashDotDot;
                                break;
                            default:
                                penCurrent.Color = Color.Red;
                                penCurrent.DashStyle = DashStyle.DashDotDot;
                                break;
                        }
                    }
                    else
                    {
                        // Otherwise the ping is succesful and can be drawn normally
                        penCurrent.Color = colCurrent;
                        penCurrent.DashStyle = DashStyle.Solid;
                        lastGoodX = currX;
                        lastGoodY = currY;
                    }

                    // the start of the line
                    if (i == 0) { prevY = currY; }

                    // checking for the last item on the line
                    if (i == listResults.Length-1)
                    {
                        lastX = currX;
                        lastY = currY;
                    }

                    if ((int)listResults[i].PingTime < 0)
                    {
                        //Debug.WriteLine("ping was <0 dont draw");
                    }
                    else
                    {
                        if (prevY < 0)
                        {
                            // draw the actual line
                            //graphDrawingArea.DrawLine(penCurrent, prevX, prevY + offsetY, currX, currY + offsetY);

                            //draw a bit of a line
                            graphDrawingArea.DrawLine(penWhite, currX-1, currY + offsetY, currX+1, currY + offsetY);
                        }
                        else
                        {
                            // draw the actual line
                            graphDrawingArea.DrawLine(penCurrent, prevX, prevY + offsetY, currX, currY + offsetY);
                        }

                    }

                    // set the position for the next frame
                    prevX = currX;
                    prevY = currY;

                }


                //reset the pen colour
                penCurrent = new Pen(colCurrent, 1.0f);

                int avgAll = (int)(t.GetAllTimeAverage() * scaleY);

                // draw a line from the last known good location to the text 
                if (lastY == -8)
                {
                    graphDrawingArea.DrawLine(penWhite, lastGoodX, lastGoodY + offsetY, lastX + 50, lastGoodY + offsetY);
                }
                if (lastY == -10)
                {
                    graphDrawingArea.DrawLine(penCurrent, lastGoodX, lastGoodY + offsetY, lastX + 50, lastGoodY + offsetY);
                }
                else
                {
                    //graphDrawingArea.DrawLine(penGrey, lastGoodX, lastGoodY + offsetY, lastX + 50, lastGoodY + offsetY);
                    graphDrawingArea.DrawLine(penCurrent, lastGoodX, lastGoodY + offsetY, lastX + 50, lastGoodY + offsetY);
                }


                // draw a text label for the line
                drawNameTag(graphDrawingArea, penCurrent, brushCurrent, lastX + 50, lastGoodY + offsetY, t.Name);
                
                // draw the text label on the average line
                //drawNameTag(graphDrawingArea, penCurrent, brushCurrent, lastX + 50, avgAll + offsetY, t.Name);

            }

        }

        private void drawNameTag(Graphics g, Pen p, Brush b, int x, int y, String n)
        {
            int tagX = 8;
            int tagWidth = 130;
            Point[] points =
            {
                new(x, y),
                new(x+tagX, y-tagX),    
                new(x+tagWidth, y-tagX),
                new(x+tagWidth, y+tagX),
                new(x+tagX, y+tagX),
                new(x, y)
            };
            g.DrawLines(p, points);
            g.DrawString(n, fontVerdana, b, x+7,y-7);
        }

        
        private void DrawAverages()
        {
            //Log(chkShowAverages.Checked.ToString());
            if (chkShowAverages.Checked)
            {
                foreach (Target t in pingManager.GetTargets())
                {

                    int avgAll = (int)(t.GetAllTimeAverage() * scaleY);
                    int avgRecent = (int)(t.GetRollingAverage() * scaleY);

                    //colCurrent = ColorTranslator.FromHtml("#" + target.colour);
                    colCurrent = ColorTranslator.FromHtml("#66" + t.Colour);
                    penCurrent = new Pen(colCurrent, 0.75f);
                    brushCurrent = new SolidBrush(colCurrent);

                    graphDrawingArea.DrawLine(penCurrent, 0, avgAll + offsetY, 1000, avgAll + offsetY);
                    graphDrawingArea.DrawLine(penCurrent, 0, avgRecent + offsetY, 1000, avgRecent + offsetY);
                }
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
            formWidth = this.Width;
            formHeight = this.Height;
            bmpDrawingArea = new Bitmap(formWidth, formHeight);
            graphDrawingArea = Graphics.FromImage(bmpDrawingArea);
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            //Log("Resize");
            formWidth = this.Width;
            formHeight = this.Height;
            //bmpDrawingArea = new Bitmap(formWidth, formHeight);
            //graphDrawingArea = Graphics.FromImage(bmpDrawingArea);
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

        private void MainForm_Paint(object sender, PaintEventArgs e)
        {
            //e.Graphics.ScaleTransform(1.0F, -1.0F);
            //e.Graphics.TranslateTransform(0.0F, -(float)600);

            //e.Graphics.TranslateTransform(50, 50);
            e.Graphics.DrawImage(bmpDrawingArea, marginX, marginY);
        }

        #endregion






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
                selectedId = int.Parse(lvTargets.Items[id].Tag.ToString());
                lblSelectedTag.Text = lvTargets.Items[id].Tag.ToString();
                btnRemove.Enabled = true;
            }
            else
            {
                btnColour.BackColor = ColorTranslator.FromHtml("#000000");
                lblSelectedID.Text = "";
                selectedId = -1;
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

                    Log(line);

                    string[] parts = line.Split(',');
                    string[] row = { parts[0], parts[1], parts[2] };

                    int id = getListId();

                    var lvi = new ListViewItem(row);
                    lvi.Tag = id;
                    lvTargets.Items.Add(lvi);

                    Target t = new(id, parts[0], parts[1], parts[2]);

                    pingManager.AddTarget(t);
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

            saveCount++;
            lblSaveCount.Text = saveCount.ToString();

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
                int id = getListId();
                string[] row = { "1111", "1.1.1.1", "FFFDDF" };

                var lvi = new ListViewItem(row);
                lvi.Tag = id;
                lvTargets.Items.Add(lvi);

                Target t = new(id, "1111", "1.1.1.1", "FFDDFF");
                pingManager.AddTarget(t);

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

                var listTargets = pingManager.GetTargets().ToList();

                // track target with .tag as the link to the list<> id
                for (int i = 0; i < listTargets.Count(); i++)
                {
                    if (tag == listTargets[i].Id)
                    {
                        listTargets.RemoveAt(i);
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
                    var listTargets = pingManager.GetTargets().ToList();

                    btnColour.BackColor = newColour;

                    id = lvTargets.Items.IndexOf(lvTargets.SelectedItems[0]);
                    lvTargets.Items[id].SubItems[2].Text = code;
                    lvTargets.Items[id].ForeColor = newColour;

                    listTargets[id].Colour = code;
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
                    var listTargets = pingManager.GetTargets().ToList();

                    id = lvTargets.Items.IndexOf(lvTargets.SelectedItems[0]);
                    lvTargets.Items[id].SubItems[2].Text = code;
                    lvTargets.Items[id].ForeColor = ColorTranslator.FromHtml("#" + code);

                    listTargets[id].Colour = code;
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
                SaveAll();
            }


        }

        private void txtHost_TextChanged(object sender, EventArgs e)
        {
            int id = -1;
            if (lvTargets.SelectedItems.Count > 0)
            {
                id = lvTargets.Items.IndexOf(lvTargets.SelectedItems[0]);
                lvTargets.Items[id].SubItems[1].Text = txtHost.Text;
                SaveAll();

            }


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

        private void lvTargets_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            Log("Column Clicked " + e.Column.ToString());
        }

        private void trackScale_ValueChanged(object sender, EventArgs e)
        {

            scaleY = 1.00 + (trackScale.Value * .1);
            lblScaleVal.Text = trackScale.Value + " _ " + scaleY.ToString();
            //Log("scaleY:"+scaleY.ToString());
        }

        private void trackHorizSpacing_ValueChanged(object sender, EventArgs e)
        {
            pixelsPerHoriz = trackHorizSpacing.Value;
            lblHorizSpacing.Text = pixelsPerHoriz.ToString();
        }

        private void btnDump_Click(object sender, EventArgs e)
        {

            Log("-- Targets -------------------");
            foreach (Target t in pingManager.GetTargets())
            {
                PrintPingSummary(t);
            }
            /*
            foreach (Target tt in targets.ToList())
            {
                //Log(tt.ToString());
                //Log(tt.Dump());
            }

            foreach (Target tt in targets.ToList())
            {
                Log(tt.CountAsString());
            }
            */
        }

        private void btnDump2_Click(object sender, EventArgs e)
        {
            Log("-- Pings -------------------");

        }


        // Helper function to print host ping summaries, including rolling and all-time averages
        private void PrintPingSummary(Target t)
        {
            if (t != null)
            {
                // Print out ping summary for this host
                Log($"--- Host: {t.Hostname} ---");
                Log($"Total Pings: {t.TotalPings}");
                Log($"Successful Pings: {t.SuccessfulPings}");
                Log($"Success Rate: {t.GetSuccessRate():F2}%");
                Log($"Rolling Average (Last 50 pings): {t.GetRollingAverage():F2}ms");
                Log($"All-Time Average: {t.GetAllTimeAverage():F2}ms");
                Log($"Max Ping: {t.MaxPing}ms, Min Ping: {t.MinPing}ms");

                // Print the raw ping data (5 rows of 10 pings)
                PrintPingData(t);
                Log("");
            }
        }

        // This method is to print ping data (5 rows of 10 pings)
        private void PrintPingData(Target t)
        {
            //foreach (var tt in t.GetPingResults())
            //{
            //    Log(tt.PingId + " " + tt.PingTime + " " + tt.Timestamp);
            //}
            
            var pingResults = t.GetPingResults();
            //int rowCount = 5;
            //int columnCount = 10;
            int rowCount = 50;
            int columnCount = 1;

            var resultsArray = pingResults.ToArray();
            int count = Math.Min(resultsArray.Length, rowCount * columnCount);

            Log("Recent Ping Data (Time in UTC, Ping in ms):");
            for (int row = 0; row < rowCount; row++)
            {
                string pingresult = "";
                for (int col = 0; col < columnCount; col++)
                {
                    int index = row * columnCount + col;
                    if (index < count)
                    {
                        var (Timestamp, PingTime, PingId) = resultsArray[index];
 
                        //Console.Write($"{pingResult.Timestamp:HH:mm:ss.fff} - {pingDisplay} ");
                        pingresult += ($"[{PingId,4}] {PingTime,5}ms  {Timestamp:HH:mm:ss.fffff}");
                    }
                }
                Log(pingresult);
            }
        }







        ///////////////////////////////////////////////////////////////
        /// utility
        #region logging

        public void Log(string msg)
        {
            // can write logs to a file here

            // else log to screen textfield
            txtLog.AppendText(msg + "\r\n");
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.ScrollToCaret();
        }

        #endregion


        /// Generate a unique id for life of the application
        static int getListId()
        {
            return Interlocked.Increment(ref idList); //threadsafe version of id++
        }

        static int getPingId()
        {
            return Interlocked.Increment(ref idPing); //threadsafe version of id++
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


        public string DateToString(DateTime dt)
        {
            string h = "00";
            string m = "00";
            string s = "00";

            if (dt.Hour < 10)
            {
                h = "0" + dt.Hour.ToString();
            }
            else
            {
                h = dt.Hour.ToString();
            }

            if (dt.Minute < 10)
            {
                m = "0" + dt.Minute.ToString();
            }
            else
            {
                m = dt.Minute.ToString();
            }

            if (dt.Second < 10)
            {
                s = "0" + dt.Second.ToString();
            }
            else
            {
                s = dt.Second.ToString();
            }

            return h + ":" + m + ":" + s;

        }


    }
}
