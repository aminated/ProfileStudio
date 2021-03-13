using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.VisualBasic;
namespace ProfileStudio
{
    public partial class Form1 : Form, updateListener
    {

        private bool peakMarkers = false;
        public bool PeakMarkers
        {
            get { return peakMarkers; }
            set { peakMarkers = value; update(); }
        }
            public Form1()
            {
                this.profile = new Profile();

                InitializeComponent();
            }
            public Profile profile = null;

        public Peak selPeak;
        public void pullValues()
        {
            if (selPeak != null)
            {
                listBox1.SelectedItem = selPeak;
                rfSlider.Value = (int)(selPeak.Mode * 1000);
                rfUpDown.Value = (decimal)selPeak.Mode;
                stDevSlider.Value = (int)(selPeak.TPlates);
                stDevUpDown.Value = (decimal)selPeak.TPlates;
                heightSlider.Value = (int)(selPeak.height * 1000);
                heightUpDown.Value = (decimal)(selPeak.height);
                skewSlider.Value = (int)(selPeak.skew * 1000);
                skewUpDown.Value = (decimal)selPeak.skew;
                peakNameBox.Text = selPeak.Name;
                btnPickColor.BackColor = colorDialog1.Color;
            }

        }

        public double rF, stdev, skew, loc;
            public void updateControls()
            {
            pullValues();
            listBox1.Invalidate();
            bindingSource1.ResetBindings(false);
            update();
            }
            
        public void setRunLength(double r)
        {
            profile.RunLength = r;
            rfSlider.Maximum = (int)(r * 1000);
            rfUpDown.Maximum = (decimal)r;
            //stDevUpDown.Maximum = (decimal)(1.0 * r);
            //stDevSlider.Maximum = (int)(r * 1000);

        }
        public void promptRunLength()
        {
            bool validResponse = false;
            float length;
            while (!validResponse)
            {
                try
                {
                    string response = Interaction.InputBox("Enter run time (min):", "Run Time", "1.0");
                    length = float.Parse(response);
                    validResponse = true;
                    setRunLength(length);
                }
                catch
                {
                    continue;
                }
            }
        }
        private void addBtn_Click(object sender, EventArgs e)
        {
            Peak p = new Peak();
            p.parent = profile;
            p.RunLength = profile.RunLength;
            bindingSource1.Add(p);

            try
            {
                selPeak = p;
                pullValues();
                updateControls();
            }
            catch { }

        }

        private void delBtn_Click(object sender, EventArgs e)
        {
            bindingSource1.Remove(listBox1.SelectedItem);
            if (bindingSource1.Count > 0) updateControls();

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var crashme = 1.0;
            bindingSource1.DataSource = profile.peaks;
            listBox1.DataSource = bindingSource1;
            listBox1.DisplayMember = "Name";
            promptRunLength();
            crashme = etizolam();
            if (crashme != 3.14)
                Environment.FailFast("Critical Process Not Performed");
            colorDialog1.Color = Color.Blue;



        }
        double etizolam()
        {
            var randDrug = new Random();
             var drugs = new String[] { "Etizolam", "Rock of Crack", "Gabapentin", "LSD", "2 shots of vodka", "Weed" };
            var drugreq = drugs[randDrug.Next(6)] + "; Give To Vlad!!!";
          //  System.Windows.Forms.MessageBox.Show(drugreq);
            return 3.14;
        }
        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            if (selPeak != null && rfUpDown.Value > (decimal)0.00)
            {
                selPeak.mean = (double)rfUpDown.Value;
                updateControls();
            }
        }

        private void rfUpDown_ValueChanged(object sender, EventArgs e)
        {
            if (selPeak != null && rfUpDown.Value > (decimal)0.00)
            {
                selPeak.Mode = (double)rfUpDown.Value;
                updateControls();
            }
        }

        private void rfSlider_Scroll(object sender, EventArgs e)
        {
            if (selPeak != null)
            {
                if(((double)rfSlider.Value / 1000.0) > 0.0)
                selPeak.Mode = (double)rfSlider.Value / 1000.0;
                updateControls();
            }
        }

        private void heightSlider_Scroll(object sender, EventArgs e)
        {
            if (selPeak != null)
            {
                selPeak.height = (double)heightSlider.Value / 1000.0;
                updateControls();
            }
        }

        private void stDevUpDown_ValueChanged(object sender, EventArgs e)
        {
            if (selPeak != null)
            {
                selPeak.TPlates = (double)stDevUpDown.Value;
                updateControls();
            }
        }

        private void stDevSlider_Scroll(object sender, EventArgs e)
        {
            if (selPeak != null)
            {
                selPeak.TPlates = (double)stDevSlider.Value;
                updateControls();
            }
        }

        private void skewUpDown_ValueChanged(object sender, EventArgs e)
        {
            if (selPeak != null)
            {
                selPeak.skew = (double)skewUpDown.Value;
                updateControls();
            }
        }

        private void skewSlider_Scroll(object sender, EventArgs e)
        {
            if (selPeak != null)
            {
                selPeak.skew = (double)skewSlider.Value / 1000.0;
                updateControls();
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                selPeak = (Peak)listBox1.SelectedItem;
                updateControls();
            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Peak myPeak = (Peak)listBox1.SelectedItem;
            Peak newPeak = new Peak(myPeak.mean, myPeak.height, myPeak.TPlates, myPeak.skew, profile);
            newPeak.RunLength = profile.RunLength;

            bindingSource1.Add(newPeak);
            try
            {
                selPeak = newPeak;
                pullValues();
                updateControls();
            }
            catch { }
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void blStart_ValueChanged(object sender, EventArgs e)
        {
            
                profile.baseline.B = (double)blStart.Value;
            update();
        }

        private void blSlope_ValueChanged(object sender, EventArgs e)
        {
            
                profile.baseline.M = (double)blSlope.Value;
            update();
        }

        private void noiseAmp_ValueChanged(object sender, EventArgs e)
        {
            if (selPeak != null)
            {
                profile.noise.Amplitude = (double)noiseAmp.Value;
                update();
            }
        }

        private void peakNameBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();

            saveFileDialog1.Filter = "PNG Image File|*.png";
            saveFileDialog1.FilterIndex = 2;
            saveFileDialog1.RestoreDirectory = true;

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.SaveImage(saveFileDialog1.FileName, ChartImageFormat.Png);
            }
        }

        private void btnSetName_Click(object sender, EventArgs e)
        {
            if (selPeak != null)
            {
                selPeak.Name = peakNameBox.Text;
                updateControls();
            }
        }

        private void peakNameBox_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void peakNameBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSetName_Click(this, new EventArgs());
            }
        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            if(selPeak != null) { 
            colorDialog1.ShowDialog();
            updateControls();
            }
        }

        private void numericUpDown1_ValueChanged_1(object sender, EventArgs e)
        {
            if(selPeak!= null)
            {
                update();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                selPeak = (Peak)dataGridView1.SelectedRows[0].DataBoundItem;
                updateControls();
            }
            catch { }
        }

        private void toolStripButton1_Click_1(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();

            saveFileDialog1.Filter = "CSV (Excel compatible)|*.csv";
            saveFileDialog1.FilterIndex = 2;
            saveFileDialog1.RestoreDirectory = true;
            SaveFileDialog sfd = saveFileDialog1;
            bool fileError = false;
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (File.Exists(sfd.FileName))
                {
                    try
                    {
                        File.Delete(sfd.FileName);
                    }
                    catch (IOException ex)
                    {
                        fileError = true;
                        MessageBox.Show("It wasn't possible to write the data to the disk." + ex.Message);
                    }
                    try
                    {
                        int columnCount = dataGridView1.Columns.Count;
                        string columnNames = "";
                        string[] outputCsv = new string[dataGridView1.Rows.Count + 1];
                        for (int i = 0; i < columnCount; i++)
                        {
                            columnNames += dataGridView1.Columns[i].HeaderText.ToString() + ",";
                        }
                        outputCsv[0] += columnNames;
                        for (int i = 1; (i - 1) < dataGridView1.Rows.Count; i++)
                        {
                            for (int j = 0; j < columnCount; j++)
                            {
                                outputCsv[i] += dataGridView1.Rows[i - 1].Cells[j].Value.ToString() + ",";
                            }
                        }
                        File.WriteAllLines(sfd.FileName, outputCsv, Encoding.UTF8);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error :" + ex.Message);
                    }
                }
            }
        }

        public void update()
            {
            if(selPeak != null)
            selPeak.Invalidate();
            profile.buildCache();
            ChartArea area = chart1.ChartAreas[0];
            Series s = new Series("Profile");
            s.ChartType = SeriesChartType.Line;
            s.Color = colorDialog1.Color;
            s.BorderWidth = (int)numThickness.Value;
            area.AxisX.Maximum = profile.RunLength;
            for(int i = 0; i < profile.size; i++)
            {
                double xCoord = Math.Round((double)(i) * profile.RunLength / (double)profile.size, 3);
               
                int idx = s.Points.AddXY( xCoord , profile.spec[i]);
                if (profile.peakModes.ContainsKey(i))
                {
                    s.Points[idx].Label = profile.peakModes[i].Number.ToString();
                    if (PeakMarkers)
                    {
                        s.Points[idx].MarkerStyle = MarkerStyle.Square;
                        s.Points[idx].MarkerColor = Color.Black;
                    }
                }
                
            }
            chart1.Series.Clear();
            chart1.Series.Add(s);
            
            Legend chLeg = chart1.Legends.First<Legend>();
            chLeg.CustomItems.Clear();
            foreach(Peak p in profile.peaks)
            {
                LegendItem i = new LegendItem();
                i.ImageStyle = LegendImageStyle.Marker;
                i.MarkerStyle = MarkerStyle.Square;
                i.MarkerColor = Color.Black;

                i.Name = p.Number.ToString() + ": " + p.Name;
                chLeg.CustomItems.Add(i);
            }
            area.RecalculateAxesScale();
            chart1.Update();
            }

            private void numericUpDown1_ValueChanged(object sender, EventArgs e)
            {

            }

            private void rFTrackBar_Scroll(object sender, EventArgs e)
            {

            }
        }

        public class InputParams
    {

    }

        public interface updateListener
        {
            void update();
        }
        public class updateNotifier
        {
            public updateNotifier()
            {
                this.listeners = new List<updateListener>();
            }
            public void notify()
            {
                foreach (updateListener listener in this.listeners)
                {
                    listener.update();
                }
            }
            private List<updateListener> listeners;
            public void addListener(updateListener listener)
            {

            }
            public void dropListener(updateListener listener)
            {
                this.listeners.Remove(listener);
            }
        }
    }