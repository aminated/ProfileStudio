
namespace ProfileStudio
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Number = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.modeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tPlatesDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UIArea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UIAreaPercent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.numThickness = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.btnPickColor = new System.Windows.Forms.Button();
            this.btnSetName = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.peakNameBox = new System.Windows.Forms.TextBox();
            this.noiseAmp = new System.Windows.Forms.NumericUpDown();
            this.blSlope = new System.Windows.Forms.NumericUpDown();
            this.blStart = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.skewSlider = new System.Windows.Forms.TrackBar();
            this.skewUpDown = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.stDevSlider = new System.Windows.Forms.TrackBar();
            this.stDevUpDown = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.heightSlider = new System.Windows.Forms.TrackBar();
            this.heightUpDown = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.rfSlider = new System.Windows.Forms.TrackBar();
            this.rfUpDown = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.delBtn = new System.Windows.Forms.Button();
            this.addBtn = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.toolStripButton5 = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThickness)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.noiseAmp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.blSlope)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.blStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.skewSlider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.skewUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stDevSlider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stDevUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.heightSlider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.heightUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rfSlider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rfUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton2,
            this.toolStripButton5,
            this.toolStripButton1,
            this.toolStripButton3,
            this.toolStripButton4});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(902, 25);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            this.toolStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.toolStrip1_ItemClicked);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton2.Image")));
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(93, 22);
            this.toolStripButton2.Text = "Load Project";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(109, 22);
            this.toolStripButton1.Text = "Save Peak Table";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click_1);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton3.Image")));
            this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Size = new System.Drawing.Size(118, 22);
            this.toolStripButton3.Text = "Generate Report..";
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton4.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton4.Image")));
            this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton4.Text = "Save Project";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 25);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dataGridView1);
            this.splitContainer1.Panel1.Controls.Add(this.numThickness);
            this.splitContainer1.Panel1.Controls.Add(this.label10);
            this.splitContainer1.Panel1.Controls.Add(this.label9);
            this.splitContainer1.Panel1.Controls.Add(this.btnPickColor);
            this.splitContainer1.Panel1.Controls.Add(this.btnSetName);
            this.splitContainer1.Panel1.Controls.Add(this.label8);
            this.splitContainer1.Panel1.Controls.Add(this.peakNameBox);
            this.splitContainer1.Panel1.Controls.Add(this.noiseAmp);
            this.splitContainer1.Panel1.Controls.Add(this.blSlope);
            this.splitContainer1.Panel1.Controls.Add(this.blStart);
            this.splitContainer1.Panel1.Controls.Add(this.label7);
            this.splitContainer1.Panel1.Controls.Add(this.label6);
            this.splitContainer1.Panel1.Controls.Add(this.label5);
            this.splitContainer1.Panel1.Controls.Add(this.button1);
            this.splitContainer1.Panel1.Controls.Add(this.skewSlider);
            this.splitContainer1.Panel1.Controls.Add(this.skewUpDown);
            this.splitContainer1.Panel1.Controls.Add(this.label4);
            this.splitContainer1.Panel1.Controls.Add(this.stDevSlider);
            this.splitContainer1.Panel1.Controls.Add(this.stDevUpDown);
            this.splitContainer1.Panel1.Controls.Add(this.label3);
            this.splitContainer1.Panel1.Controls.Add(this.heightSlider);
            this.splitContainer1.Panel1.Controls.Add(this.heightUpDown);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.rfSlider);
            this.splitContainer1.Panel1.Controls.Add(this.rfUpDown);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.delBtn);
            this.splitContainer1.Panel1.Controls.Add(this.addBtn);
            this.splitContainer1.Panel1.Controls.Add(this.listBox1);
            this.splitContainer1.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel1_Paint);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.chart1);
            this.splitContainer1.Size = new System.Drawing.Size(902, 758);
            this.splitContainer1.SplitterDistance = 352;
            this.splitContainer1.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Number,
            this.modeDataGridViewTextBoxColumn,
            this.nameDataGridViewTextBoxColumn,
            this.tPlatesDataGridViewTextBoxColumn,
            this.UIArea,
            this.UIAreaPercent});
            this.dataGridView1.DataSource = this.bindingSource1;
            this.dataGridView1.Location = new System.Drawing.Point(3, 134);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(346, 143);
            this.dataGridView1.TabIndex = 30;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_RowEnter);
            // 
            // Number
            // 
            this.Number.DataPropertyName = "Number";
            this.Number.HeaderText = "#";
            this.Number.Name = "Number";
            this.Number.Width = 25;
            // 
            // modeDataGridViewTextBoxColumn
            // 
            this.modeDataGridViewTextBoxColumn.DataPropertyName = "UIRetTime";
            this.modeDataGridViewTextBoxColumn.HeaderText = "Ret. Time";
            this.modeDataGridViewTextBoxColumn.Name = "modeDataGridViewTextBoxColumn";
            this.modeDataGridViewTextBoxColumn.Width = 40;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "Name";
            this.nameDataGridViewTextBoxColumn.MinimumWidth = 20;
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            // 
            // tPlatesDataGridViewTextBoxColumn
            // 
            this.tPlatesDataGridViewTextBoxColumn.DataPropertyName = "TPlates";
            this.tPlatesDataGridViewTextBoxColumn.HeaderText = "T. Plates";
            this.tPlatesDataGridViewTextBoxColumn.MinimumWidth = 15;
            this.tPlatesDataGridViewTextBoxColumn.Name = "tPlatesDataGridViewTextBoxColumn";
            this.tPlatesDataGridViewTextBoxColumn.Width = 40;
            // 
            // UIArea
            // 
            this.UIArea.DataPropertyName = "UIArea";
            this.UIArea.HeaderText = "Area";
            this.UIArea.MinimumWidth = 20;
            this.UIArea.Name = "UIArea";
            this.UIArea.Width = 40;
            // 
            // UIAreaPercent
            // 
            this.UIAreaPercent.DataPropertyName = "UIAreaPercent";
            this.UIAreaPercent.HeaderText = "Area (%)";
            this.UIAreaPercent.Name = "UIAreaPercent";
            this.UIAreaPercent.ReadOnly = true;
            this.UIAreaPercent.Width = 40;
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataSource = typeof(ProfileStudio.PeakList);
            // 
            // numThickness
            // 
            this.numThickness.Location = new System.Drawing.Point(99, 648);
            this.numThickness.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numThickness.Name = "numThickness";
            this.numThickness.Size = new System.Drawing.Size(48, 20);
            this.numThickness.TabIndex = 29;
            this.numThickness.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numThickness.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged_1);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(11, 651);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(82, 13);
            this.label10.TabIndex = 28;
            this.label10.Text = "Line Thickness:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(11, 624);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(103, 13);
            this.label9.TabIndex = 27;
            this.label9.Text = "Change graph color:";
            // 
            // btnPickColor
            // 
            this.btnPickColor.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnPickColor.Location = new System.Drawing.Point(120, 619);
            this.btnPickColor.Name = "btnPickColor";
            this.btnPickColor.Size = new System.Drawing.Size(75, 23);
            this.btnPickColor.TabIndex = 26;
            this.btnPickColor.Text = "Graph Color";
            this.btnPickColor.UseVisualStyleBackColor = false;
            this.btnPickColor.Click += new System.EventHandler(this.btnPickColor_Click);
            // 
            // btnSetName
            // 
            this.btnSetName.Location = new System.Drawing.Point(277, 283);
            this.btnSetName.Name = "btnSetName";
            this.btnSetName.Size = new System.Drawing.Size(32, 23);
            this.btnSetName.TabIndex = 25;
            this.btnSetName.Text = "Set";
            this.btnSetName.UseVisualStyleBackColor = true;
            this.btnSetName.Click += new System.EventHandler(this.btnSetName_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(11, 288);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(66, 13);
            this.label8.TabIndex = 24;
            this.label8.Text = "Peak Name:";
            // 
            // peakNameBox
            // 
            this.peakNameBox.Location = new System.Drawing.Point(83, 285);
            this.peakNameBox.Name = "peakNameBox";
            this.peakNameBox.Size = new System.Drawing.Size(186, 20);
            this.peakNameBox.TabIndex = 23;
            this.peakNameBox.TextChanged += new System.EventHandler(this.peakNameBox_TextChanged);
            this.peakNameBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.peakNameBox_KeyDown);
            this.peakNameBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.peakNameBox_KeyPress);
            // 
            // noiseAmp
            // 
            this.noiseAmp.DecimalPlaces = 2;
            this.noiseAmp.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.noiseAmp.Location = new System.Drawing.Point(103, 593);
            this.noiseAmp.Name = "noiseAmp";
            this.noiseAmp.Size = new System.Drawing.Size(71, 20);
            this.noiseAmp.TabIndex = 22;
            this.noiseAmp.ValueChanged += new System.EventHandler(this.noiseAmp_ValueChanged);
            // 
            // blSlope
            // 
            this.blSlope.DecimalPlaces = 3;
            this.blSlope.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.blSlope.Location = new System.Drawing.Point(244, 564);
            this.blSlope.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.blSlope.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            -2147483648});
            this.blSlope.Name = "blSlope";
            this.blSlope.Size = new System.Drawing.Size(64, 20);
            this.blSlope.TabIndex = 21;
            this.blSlope.ValueChanged += new System.EventHandler(this.blSlope_ValueChanged);
            // 
            // blStart
            // 
            this.blStart.DecimalPlaces = 1;
            this.blStart.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.blStart.Location = new System.Drawing.Point(90, 564);
            this.blStart.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.blStart.Name = "blStart";
            this.blStart.Size = new System.Drawing.Size(71, 20);
            this.blStart.TabIndex = 20;
            this.blStart.ValueChanged += new System.EventHandler(this.blStart_ValueChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(11, 595);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(86, 13);
            this.label7.TabIndex = 19;
            this.label7.Text = "Noise Amplitude:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(167, 566);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 13);
            this.label6.TabIndex = 18;
            this.label6.Text = "Baseline slope:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(11, 566);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 13);
            this.label5.TabIndex = 17;
            this.label5.Text = "Baseline start:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(195, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(103, 23);
            this.button1.TabIndex = 16;
            this.button1.Text = "Duplicate Peak";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // skewSlider
            // 
            this.skewSlider.Enabled = false;
            this.skewSlider.Location = new System.Drawing.Point(12, 518);
            this.skewSlider.Maximum = 10000;
            this.skewSlider.Minimum = -10000;
            this.skewSlider.Name = "skewSlider";
            this.skewSlider.Size = new System.Drawing.Size(296, 45);
            this.skewSlider.TabIndex = 15;
            this.skewSlider.Scroll += new System.EventHandler(this.skewSlider_Scroll);
            // 
            // skewUpDown
            // 
            this.skewUpDown.DecimalPlaces = 2;
            this.skewUpDown.Enabled = false;
            this.skewUpDown.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.skewUpDown.Location = new System.Drawing.Point(170, 492);
            this.skewUpDown.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.skewUpDown.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            -2147483648});
            this.skewUpDown.Name = "skewUpDown";
            this.skewUpDown.Size = new System.Drawing.Size(138, 20);
            this.skewUpDown.TabIndex = 14;
            this.skewUpDown.ValueChanged += new System.EventHandler(this.skewUpDown_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 494);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 13);
            this.label4.TabIndex = 13;
            this.label4.Text = "Skewness";
            // 
            // stDevSlider
            // 
            this.stDevSlider.Location = new System.Drawing.Point(12, 457);
            this.stDevSlider.Maximum = 15000;
            this.stDevSlider.Minimum = 1;
            this.stDevSlider.Name = "stDevSlider";
            this.stDevSlider.Size = new System.Drawing.Size(296, 45);
            this.stDevSlider.TabIndex = 12;
            this.stDevSlider.Value = 100;
            this.stDevSlider.Scroll += new System.EventHandler(this.stDevSlider_Scroll);
            // 
            // stDevUpDown
            // 
            this.stDevUpDown.DecimalPlaces = 1;
            this.stDevUpDown.Location = new System.Drawing.Point(170, 438);
            this.stDevUpDown.Maximum = new decimal(new int[] {
            15000,
            0,
            0,
            0});
            this.stDevUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.stDevUpDown.Name = "stDevUpDown";
            this.stDevUpDown.Size = new System.Drawing.Size(138, 20);
            this.stDevUpDown.TabIndex = 11;
            this.stDevUpDown.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.stDevUpDown.ValueChanged += new System.EventHandler(this.stDevUpDown_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 440);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Theoretical Plates";
            // 
            // heightSlider
            // 
            this.heightSlider.Location = new System.Drawing.Point(12, 401);
            this.heightSlider.Maximum = 10000;
            this.heightSlider.Minimum = 1;
            this.heightSlider.Name = "heightSlider";
            this.heightSlider.Size = new System.Drawing.Size(296, 45);
            this.heightSlider.TabIndex = 9;
            this.heightSlider.Value = 1;
            this.heightSlider.Scroll += new System.EventHandler(this.heightSlider_Scroll);
            // 
            // heightUpDown
            // 
            this.heightUpDown.DecimalPlaces = 2;
            this.heightUpDown.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.heightUpDown.Location = new System.Drawing.Point(170, 382);
            this.heightUpDown.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.heightUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.heightUpDown.Name = "heightUpDown";
            this.heightUpDown.Size = new System.Drawing.Size(138, 20);
            this.heightUpDown.TabIndex = 8;
            this.heightUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.heightUpDown.ValueChanged += new System.EventHandler(this.numericUpDown2_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 384);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Peak area";
            // 
            // rfSlider
            // 
            this.rfSlider.Location = new System.Drawing.Point(12, 342);
            this.rfSlider.Maximum = 1000;
            this.rfSlider.Minimum = 1;
            this.rfSlider.Name = "rfSlider";
            this.rfSlider.Size = new System.Drawing.Size(296, 45);
            this.rfSlider.TabIndex = 6;
            this.rfSlider.Value = 2;
            this.rfSlider.Scroll += new System.EventHandler(this.rfSlider_Scroll);
            // 
            // rfUpDown
            // 
            this.rfUpDown.DecimalPlaces = 2;
            this.rfUpDown.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.rfUpDown.Location = new System.Drawing.Point(170, 323);
            this.rfUpDown.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.rfUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.rfUpDown.Name = "rfUpDown";
            this.rfUpDown.Size = new System.Drawing.Size(138, 20);
            this.rfUpDown.TabIndex = 5;
            this.rfUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.rfUpDown.ValueChanged += new System.EventHandler(this.rfUpDown_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 325);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Retention Time";
            // 
            // delBtn
            // 
            this.delBtn.Location = new System.Drawing.Point(93, 3);
            this.delBtn.Name = "delBtn";
            this.delBtn.Size = new System.Drawing.Size(75, 23);
            this.delBtn.TabIndex = 3;
            this.delBtn.Text = "Delete Peak";
            this.delBtn.UseVisualStyleBackColor = true;
            this.delBtn.Click += new System.EventHandler(this.delBtn_Click);
            // 
            // addBtn
            // 
            this.addBtn.Location = new System.Drawing.Point(12, 3);
            this.addBtn.Name = "addBtn";
            this.addBtn.Size = new System.Drawing.Size(75, 23);
            this.addBtn.TabIndex = 2;
            this.addBtn.Text = "Add Peak";
            this.addBtn.UseVisualStyleBackColor = true;
            this.addBtn.Click += new System.EventHandler(this.addBtn_Click);
            // 
            // listBox1
            // 
            this.listBox1.DataSource = this.bindingSource1;
            this.listBox1.DisplayMember = "name";
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(3, 32);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(309, 95);
            this.listBox1.TabIndex = 1;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // chart1
            // 
            this.chart1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea4.AxisX.LineColor = System.Drawing.Color.Gray;
            chartArea4.AxisX.MajorGrid.LineColor = System.Drawing.Color.Silver;
            chartArea4.AxisX.ScaleBreakStyle.Enabled = true;
            chartArea4.AxisX.ScaleBreakStyle.MaxNumberOfBreaks = 5;
            chartArea4.AxisY.MajorGrid.LineColor = System.Drawing.Color.Silver;
            chartArea4.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chart1.Legends.Add(legend4);
            this.chart1.Location = new System.Drawing.Point(3, 6);
            this.chart1.Name = "chart1";
            series4.ChartArea = "ChartArea1";
            series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.FastLine;
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.chart1.Series.Add(series4);
            this.chart1.Size = new System.Drawing.Size(543, 752);
            this.chart1.TabIndex = 0;
            this.chart1.Text = "chart1";
            // 
            // toolStripButton5
            // 
            this.toolStripButton5.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton5.Image")));
            this.toolStripButton5.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Size = new System.Drawing.Size(86, 22);
            this.toolStripButton5.Text = "Save Graph";
            this.toolStripButton5.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(902, 783);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.toolStrip1);
            this.Name = "Form1";
            this.Text = "Profile Studio";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThickness)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.noiseAmp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.blSlope)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.blStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.skewSlider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.skewUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stDevSlider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stDevUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.heightSlider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.heightUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rfSlider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rfUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button delBtn;
        private System.Windows.Forms.Button addBtn;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.TrackBar skewSlider;
        private System.Windows.Forms.NumericUpDown skewUpDown;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TrackBar stDevSlider;
        private System.Windows.Forms.NumericUpDown stDevUpDown;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TrackBar heightSlider;
        private System.Windows.Forms.NumericUpDown heightUpDown;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TrackBar rfSlider;
        private System.Windows.Forms.NumericUpDown rfUpDown;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.NumericUpDown noiseAmp;
        private System.Windows.Forms.NumericUpDown blSlope;
        private System.Windows.Forms.NumericUpDown blStart;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox peakNameBox;
        private System.Windows.Forms.Button btnSetName;
        private System.Windows.Forms.NumericUpDown numThickness;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnPickColor;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Number;
        private System.Windows.Forms.DataGridViewTextBoxColumn modeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tPlatesDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn UIArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn UIAreaPercent;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripButton toolStripButton3;
        private System.Windows.Forms.ToolStripButton toolStripButton4;
        private System.Windows.Forms.ToolStripButton toolStripButton5;
    }
}