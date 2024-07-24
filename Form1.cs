using System.Collections.Generic;
using System.Drawing.Drawing2D;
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


        // entry point
        public MainForm()
        {
            InitializeComponent();
            Log("MJT - Pinga Application");
        }


        private void MainForm_Load(object sender, EventArgs e)
        {
            Log("main form load");

            // do some init stuff
            InitTargets();
            InitGraph();

            // start looping

            // at least call it once
            OnLoop();
        }

        private void InitTargets()
        {
            Log("Initialising target IP's");
            // load from file
            // otherwise populate with example
            // set colours in ui list
            SetListColours();
        }

        private void SetListColours()
        {
            for (int i = 0; i < listView1.Items.Count; i++)
            {
                listView1.Items[i].ForeColor = ColorTranslator.FromHtml("#" + listView1.Items[i].SubItems[2].Text);
            }
        }

        private void InitGraph()
        {
            Log("Initialising graph area");

            //Setup the graphics area
            bmpDrawingArea = new Bitmap(800, 600);
            graphDrawingArea = Graphics.FromImage(bmpDrawingArea);

            // For Pretty mode
            graphDrawingArea.SmoothingMode = SmoothingMode.AntiAlias;
            graphDrawingArea.Clear(Color.Black);
        }


        private void OnLoop()
        {
            // draw graph
            DrawGraphs();
            this.Invalidate();
        }

        private void DrawGraphs()
        {
            Log("inside DrawGraphs");

            graphDrawingArea.Clear(Color.Black);


            currCol = ColorTranslator.FromHtml("#FF0000");

            currPen = new Pen(currCol, 1.5f);
            currBrush = new SolidBrush(currCol);

            graphDrawingArea.DrawLine(currPen, 0, 0, 100, 100);
        }





        // form buttons
        private void button1_Click(object sender, EventArgs e)
        {
            panel1.Visible = !panel1.Visible;
        }





        // handlers
        #region context menu handlers

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        #endregion

        #region icon handlers
        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Show();
            this.WindowState = FormWindowState.Normal;
        }

        private void notifyIcon1_MouseClick(object sender, MouseEventArgs e)
        {
            //Show();
            //this.WindowState = FormWindowState.Normal;
            //notifyIcon1.Visible = false;
        }
        #endregion

        #region resize handlers

        private void MainForm_ResizeBegin(object sender, EventArgs e)
        {
            Log("ResizeBegin");
        }

        private void MainForm_ResizeEnd(object sender, EventArgs e)
        {
            Log("ResizeEnd");
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            Log("Resize");
        }

        #endregion

        #region form handlers
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                notifyIcon1.Visible = true;
                Hide();
                e.Cancel = true;
            }
        }

        #endregion

        // utility
        #region logging

        private void Log(string msg)
        {
            // can write logs to a file here

            // else log to screen textfield
            txtLog.AppendText(msg + "\r\n");
        }

        #endregion


        private void MainForm_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawImage(bmpDrawingArea, 5, 5);
        }


        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectid = -1;

            if (listView1.SelectedItems.Count > 0)
            {
                selectid = listView1.Items.IndexOf(listView1.SelectedItems[0]);

                txtColour.Text = listView1.Items[selectid].SubItems[2].Text;
                btnColour.BackColor = ColorTranslator.FromHtml("#" + listView1.Items[selectid].SubItems[2].Text);
                txtName.Text = listView1.Items[selectid].Text;
                txtHost.Text = listView1.Items[selectid].SubItems[1].Text;
                lblSelectedID.Text = selectid.ToString();

            }
            else
            {
                btnColour.BackColor = ColorTranslator.FromHtml("#000000");
                lblSelectedID.Text = "";
                txtColour.Text = "";
                txtName.Text = "";
                txtHost.Text = "";
            }

            Log(selectid.ToString());
        }

        private void btnColour_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = btnColour.BackColor;

            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                string code = (colorDialog1.Color.ToArgb() & 0x00FFFFFF).ToString("X6");
                txtColour.Text = code;
                btnColour.BackColor = ColorTranslator.FromHtml("#" + code);

                Log("ToArgb().ToString() >> " + colorDialog1.Color.ToArgb().ToString());
                Log("& 0x00FFFFFF        >> " + (colorDialog1.Color.ToArgb() & 0x00FFFFFF).ToString());
                Log(".ToString(\"X6\")     >> " + code);
            }



        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveAll();
        }


        private void LoadAll()
        {
            // Read and show each line from the file.
            string line = "";
            using (StreamReader sr = new StreamReader("config.txt"))
            {
                while ((line = sr.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
        }

        private void SaveAll()
        {
            using (StreamWriter sw = new StreamWriter("config.txt"))
            {

                for (int i = 0; i < listView1.Items.Count; i++)
                {
                    sw.WriteLine(listView1.Items[i].Text + "," + listView1.Items[i].SubItems[1].Text + "," + listView1.Items[i].SubItems[2].Text);
                }
            }


        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int selectid = -1;
            if (listView1.SelectedItems.Count > 0)
            {
                selectid = listView1.Items.IndexOf(listView1.SelectedItems[0]);
            }

            listView1.Items.RemoveAt(selectid);

            // and also save
            SaveAll();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //listView1.Items.Add()
            string[] row = { "aaa","bbb","ccc" };
            var lvi = new ListViewItem(row);
            listView1.Items.Add(lvi);
        }
    }
}
