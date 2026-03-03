namespace Surname_Section_Lesson2Activity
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
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.txtStudentNumber = new System.Windows.Forms.TextBox();
            this.cmbProgram = new System.Windows.Forms.ComboBox();
            this.txtYearLevel = new System.Windows.Forms.TextBox();
            this.dtpDateEnrolled = new System.Windows.Forms.DateTimePicker();
            this.txtScholar = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtCourseNumber = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtCourseCode = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtUnitLecture = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtCourseDescription = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtDay = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtTime = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtUnitLaboratory = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtExamBookletFee = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtCiscoLabFee = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtMiscFee = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtTotalTuitionFee = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.txtLabFee = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtTotalUnits = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txtCreditUnits = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txtTotalTuitionAndFee = new System.Windows.Forms.TextBox();
            this.dataGridViewCourses = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label22 = new System.Windows.Forms.Label();
            this.txtTotalMiscFee = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.txtTotalFee = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.txtGrandTotal = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.txtUnitsTotal = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.txtCiscoFee = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.txtComputerLabFee = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.txtBookletFee = new System.Windows.Forms.TextBox();
            this.label31 = new System.Windows.Forms.Label();
            this.txtOtherFeesTotal = new System.Windows.Forms.TextBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.picStudent = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCourses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStudent)).BeginInit();
            this.SuspendLayout();
            // 
            // txtStudentName
            // 
            this.txtStudentName.Location = new System.Drawing.Point(400, 43);
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new System.Drawing.Size(314, 22);
            this.txtStudentName.TabIndex = 0;
            // 
            // txtStudentNumber
            // 
            this.txtStudentNumber.Location = new System.Drawing.Point(400, 101);
            this.txtStudentNumber.Name = "txtStudentNumber";
            this.txtStudentNumber.Size = new System.Drawing.Size(314, 22);
            this.txtStudentNumber.TabIndex = 2;
            this.txtStudentNumber.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // cmbProgram
            // 
            this.cmbProgram.FormattingEnabled = true;
            this.cmbProgram.Location = new System.Drawing.Point(400, 71);
            this.cmbProgram.Name = "cmbProgram";
            this.cmbProgram.Size = new System.Drawing.Size(314, 24);
            this.cmbProgram.TabIndex = 3;
            this.cmbProgram.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // txtYearLevel
            // 
            this.txtYearLevel.Location = new System.Drawing.Point(400, 129);
            this.txtYearLevel.Name = "txtYearLevel";
            this.txtYearLevel.Size = new System.Drawing.Size(235, 22);
            this.txtYearLevel.TabIndex = 4;
            // 
            // dtpDateEnrolled
            // 
            this.dtpDateEnrolled.Location = new System.Drawing.Point(400, 158);
            this.dtpDateEnrolled.Name = "dtpDateEnrolled";
            this.dtpDateEnrolled.Size = new System.Drawing.Size(314, 22);
            this.dtpDateEnrolled.TabIndex = 5;
            // 
            // txtScholar
            // 
            this.txtScholar.Location = new System.Drawing.Point(400, 186);
            this.txtScholar.Name = "txtScholar";
            this.txtScholar.Size = new System.Drawing.Size(314, 22);
            this.txtScholar.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(276, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Student Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(276, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "Programs:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(276, 101);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 16);
            this.label3.TabIndex = 9;
            this.label3.Text = "Student Number:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(276, 132);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 16);
            this.label4.TabIndex = 10;
            this.label4.Text = "Year Level:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(276, 161);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 16);
            this.label5.TabIndex = 11;
            this.label5.Text = "Date Enrolled:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(276, 189);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 16);
            this.label6.TabIndex = 12;
            this.label6.Text = "Scholar";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 291);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(104, 16);
            this.label7.TabIndex = 14;
            this.label7.Text = "Course Number:";
            // 
            // txtCourseNumber
            // 
            this.txtCourseNumber.Location = new System.Drawing.Point(137, 288);
            this.txtCourseNumber.Name = "txtCourseNumber";
            this.txtCourseNumber.Size = new System.Drawing.Size(314, 22);
            this.txtCourseNumber.TabIndex = 13;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(13, 319);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(89, 16);
            this.label8.TabIndex = 16;
            this.label8.Text = "Course Code:";
            // 
            // txtCourseCode
            // 
            this.txtCourseCode.Location = new System.Drawing.Point(137, 316);
            this.txtCourseCode.Name = "txtCourseCode";
            this.txtCourseCode.Size = new System.Drawing.Size(314, 22);
            this.txtCourseCode.TabIndex = 15;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(13, 378);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(80, 16);
            this.label9.TabIndex = 20;
            this.label9.Text = "Unit Lecture:";
            // 
            // txtUnitLecture
            // 
            this.txtUnitLecture.Location = new System.Drawing.Point(137, 375);
            this.txtUnitLecture.Name = "txtUnitLecture";
            this.txtUnitLecture.Size = new System.Drawing.Size(314, 22);
            this.txtUnitLecture.TabIndex = 19;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(13, 350);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(88, 16);
            this.label10.TabIndex = 18;
            this.label10.Text = "Course Desc:";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // txtCourseDescription
            // 
            this.txtCourseDescription.Location = new System.Drawing.Point(137, 347);
            this.txtCourseDescription.Name = "txtCourseDescription";
            this.txtCourseDescription.Size = new System.Drawing.Size(314, 22);
            this.txtCourseDescription.TabIndex = 17;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(13, 467);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(35, 16);
            this.label12.TabIndex = 26;
            this.label12.Text = "Day:";
            // 
            // txtDay
            // 
            this.txtDay.Location = new System.Drawing.Point(137, 464);
            this.txtDay.Name = "txtDay";
            this.txtDay.Size = new System.Drawing.Size(314, 22);
            this.txtDay.TabIndex = 25;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(13, 436);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(41, 16);
            this.label13.TabIndex = 24;
            this.label13.Text = "Time:";
            // 
            // txtTime
            // 
            this.txtTime.Location = new System.Drawing.Point(137, 433);
            this.txtTime.Name = "txtTime";
            this.txtTime.Size = new System.Drawing.Size(314, 22);
            this.txtTime.TabIndex = 23;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(13, 408);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(101, 16);
            this.label14.TabIndex = 22;
            this.label14.Text = "Unit Laboratory:";
            // 
            // txtUnitLaboratory
            // 
            this.txtUnitLaboratory.Location = new System.Drawing.Point(137, 405);
            this.txtUnitLaboratory.Name = "txtUnitLaboratory";
            this.txtUnitLaboratory.Size = new System.Drawing.Size(314, 22);
            this.txtUnitLaboratory.TabIndex = 21;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(486, 470);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(120, 16);
            this.label11.TabIndex = 40;
            this.label11.Text = "Exam Booklet Fee:";
            // 
            // txtExamBookletFee
            // 
            this.txtExamBookletFee.Location = new System.Drawing.Point(637, 467);
            this.txtExamBookletFee.Name = "txtExamBookletFee";
            this.txtExamBookletFee.Size = new System.Drawing.Size(314, 22);
            this.txtExamBookletFee.TabIndex = 39;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(486, 439);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(97, 16);
            this.label15.TabIndex = 38;
            this.label15.Text = "Cisco Lab Fee:";
            // 
            // txtCiscoLabFee
            // 
            this.txtCiscoLabFee.Location = new System.Drawing.Point(637, 436);
            this.txtCiscoLabFee.Name = "txtCiscoLabFee";
            this.txtCiscoLabFee.Size = new System.Drawing.Size(314, 22);
            this.txtCiscoLabFee.TabIndex = 37;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(486, 411);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(150, 16);
            this.label16.TabIndex = 36;
            this.label16.Text = "Total Miscellanous Fee:";
            // 
            // txtMiscFee
            // 
            this.txtMiscFee.Location = new System.Drawing.Point(637, 408);
            this.txtMiscFee.Name = "txtMiscFee";
            this.txtMiscFee.Size = new System.Drawing.Size(314, 22);
            this.txtMiscFee.TabIndex = 35;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(486, 381);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(111, 16);
            this.label17.TabIndex = 34;
            this.label17.Text = "Total Tuition Fee:";
            // 
            // txtTotalTuitionFee
            // 
            this.txtTotalTuitionFee.Location = new System.Drawing.Point(637, 378);
            this.txtTotalTuitionFee.Name = "txtTotalTuitionFee";
            this.txtTotalTuitionFee.Size = new System.Drawing.Size(314, 22);
            this.txtTotalTuitionFee.TabIndex = 33;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(486, 353);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(102, 16);
            this.label18.TabIndex = 32;
            this.label18.Text = "Laboratory Fee:";
            // 
            // txtLabFee
            // 
            this.txtLabFee.Location = new System.Drawing.Point(637, 350);
            this.txtLabFee.Name = "txtLabFee";
            this.txtLabFee.Size = new System.Drawing.Size(314, 22);
            this.txtLabFee.TabIndex = 31;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(486, 322);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(136, 16);
            this.label19.TabIndex = 30;
            this.label19.Text = "Total Number of Units";
            // 
            // txtTotalUnits
            // 
            this.txtTotalUnits.Location = new System.Drawing.Point(637, 319);
            this.txtTotalUnits.Name = "txtTotalUnits";
            this.txtTotalUnits.Size = new System.Drawing.Size(314, 22);
            this.txtTotalUnits.TabIndex = 29;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(486, 297);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(78, 16);
            this.label20.TabIndex = 28;
            this.label20.Text = "Credit Units:";
            // 
            // txtCreditUnits
            // 
            this.txtCreditUnits.Location = new System.Drawing.Point(637, 291);
            this.txtCreditUnits.Name = "txtCreditUnits";
            this.txtCreditUnits.Size = new System.Drawing.Size(314, 22);
            this.txtCreditUnits.TabIndex = 27;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(486, 498);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(137, 16);
            this.label21.TabIndex = 42;
            this.label21.Text = "Total Tuition and Fee:";
            // 
            // txtTotalTuitionAndFee
            // 
            this.txtTotalTuitionAndFee.Location = new System.Drawing.Point(637, 495);
            this.txtTotalTuitionAndFee.Name = "txtTotalTuitionAndFee";
            this.txtTotalTuitionAndFee.Size = new System.Drawing.Size(314, 22);
            this.txtTotalTuitionAndFee.TabIndex = 41;
            // 
            // dataGridViewCourses
            // 
            this.dataGridViewCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCourses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column7});
            this.dataGridViewCourses.Location = new System.Drawing.Point(16, 538);
            this.dataGridViewCourses.Name = "dataGridViewCourses";
            this.dataGridViewCourses.RowHeadersWidth = 51;
            this.dataGridViewCourses.RowTemplate.Height = 24;
            this.dataGridViewCourses.Size = new System.Drawing.Size(935, 269);
            this.dataGridViewCourses.TabIndex = 43;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Course Code:";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Width = 125;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Course Code:";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.Width = 125;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Unit Lec:";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.Width = 125;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Unit Lab:";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.Width = 125;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Credit Units";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.Width = 125;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Time:";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            this.Column6.Width = 125;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "Day:";
            this.Column7.MinimumWidth = 6;
            this.Column7.Name = "Column7";
            this.Column7.Width = 125;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(13, 856);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(150, 16);
            this.label22.TabIndex = 47;
            this.label22.Text = "Total Miscellanous Fee:";
            // 
            // txtTotalMiscFee
            // 
            this.txtTotalMiscFee.Location = new System.Drawing.Point(169, 853);
            this.txtTotalMiscFee.Name = "txtTotalMiscFee";
            this.txtTotalMiscFee.Size = new System.Drawing.Size(282, 22);
            this.txtTotalMiscFee.TabIndex = 46;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(13, 825);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(111, 16);
            this.label23.TabIndex = 45;
            this.label23.Text = "Total Tuition Fee:";
            // 
            // txtTotalFee
            // 
            this.txtTotalFee.Location = new System.Drawing.Point(137, 822);
            this.txtTotalFee.Name = "txtTotalFee";
            this.txtTotalFee.Size = new System.Drawing.Size(314, 22);
            this.txtTotalFee.TabIndex = 44;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(490, 856);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(137, 16);
            this.label24.TabIndex = 51;
            this.label24.Text = "Total Tuition and Fee:";
            // 
            // txtGrandTotal
            // 
            this.txtGrandTotal.Location = new System.Drawing.Point(646, 853);
            this.txtGrandTotal.Name = "txtGrandTotal";
            this.txtGrandTotal.Size = new System.Drawing.Size(282, 22);
            this.txtGrandTotal.TabIndex = 50;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(490, 825);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(139, 16);
            this.label25.TabIndex = 49;
            this.label25.Text = "Total Number of Units:";
            // 
            // txtUnitsTotal
            // 
            this.txtUnitsTotal.Location = new System.Drawing.Point(635, 822);
            this.txtUnitsTotal.Name = "txtUnitsTotal";
            this.txtUnitsTotal.Size = new System.Drawing.Size(293, 22);
            this.txtUnitsTotal.TabIndex = 48;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(13, 887);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(121, 16);
            this.label26.TabIndex = 52;
            this.label26.Text = "Other School Fees:";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(64, 945);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(103, 16);
            this.label27.TabIndex = 56;
            this.label27.Text = "CISCO Lab Fee:";
            // 
            // txtCiscoFee
            // 
            this.txtCiscoFee.Location = new System.Drawing.Point(220, 942);
            this.txtCiscoFee.Name = "txtCiscoFee";
            this.txtCiscoFee.Size = new System.Drawing.Size(231, 22);
            this.txtCiscoFee.TabIndex = 55;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(64, 914);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(163, 16);
            this.label28.TabIndex = 54;
            this.label28.Text = "Computer Laboratory Fee:";
            // 
            // txtComputerLabFee
            // 
            this.txtComputerLabFee.Location = new System.Drawing.Point(220, 911);
            this.txtComputerLabFee.Name = "txtComputerLabFee";
            this.txtComputerLabFee.Size = new System.Drawing.Size(231, 22);
            this.txtComputerLabFee.TabIndex = 53;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(64, 972);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(93, 16);
            this.label30.TabIndex = 58;
            this.label30.Text = "Exam Booklet:";
            this.label30.Click += new System.EventHandler(this.label30_Click);
            // 
            // txtBookletFee
            // 
            this.txtBookletFee.Location = new System.Drawing.Point(220, 969);
            this.txtBookletFee.Name = "txtBookletFee";
            this.txtBookletFee.Size = new System.Drawing.Size(231, 22);
            this.txtBookletFee.TabIndex = 57;
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(13, 1000);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(155, 16);
            this.label31.TabIndex = 62;
            this.label31.Text = "Total Other School Fees:";
            // 
            // txtOtherFeesTotal
            // 
            this.txtOtherFeesTotal.Location = new System.Drawing.Point(169, 997);
            this.txtOtherFeesTotal.Name = "txtOtherFeesTotal";
            this.txtOtherFeesTotal.Size = new System.Drawing.Size(231, 22);
            this.txtOtherFeesTotal.TabIndex = 61;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(801, 40);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(127, 23);
            this.btnSubmit.TabIndex = 63;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(801, 71);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(127, 23);
            this.btnNew.TabIndex = 64;
            this.btnNew.Text = "New / Cancel";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(77, 240);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(127, 23);
            this.btnBrowse.TabIndex = 65;
            this.btnBrowse.Text = "Browse";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // picStudent
            // 
            this.picStudent.Location = new System.Drawing.Point(45, 45);
            this.picStudent.Name = "picStudent";
            this.picStudent.Size = new System.Drawing.Size(197, 179);
            this.picStudent.TabIndex = 66;
            this.picStudent.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(977, 1055);
            this.Controls.Add(this.picStudent);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.label31);
            this.Controls.Add(this.txtOtherFeesTotal);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.txtBookletFee);
            this.Controls.Add(this.label27);
            this.Controls.Add(this.txtCiscoFee);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.txtComputerLabFee);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.txtGrandTotal);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.txtUnitsTotal);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.txtTotalMiscFee);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.txtTotalFee);
            this.Controls.Add(this.dataGridViewCourses);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.txtTotalTuitionAndFee);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtExamBookletFee);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.txtCiscoLabFee);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.txtMiscFee);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.txtTotalTuitionFee);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.txtLabFee);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.txtTotalUnits);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.txtCreditUnits);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txtDay);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.txtTime);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtUnitLaboratory);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtUnitLecture);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtCourseDescription);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtCourseCode);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtCourseNumber);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtScholar);
            this.Controls.Add(this.dtpDateEnrolled);
            this.Controls.Add(this.txtYearLevel);
            this.Controls.Add(this.cmbProgram);
            this.Controls.Add(this.txtStudentNumber);
            this.Controls.Add(this.txtStudentName);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCourses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStudent)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.TextBox txtStudentNumber;
        private System.Windows.Forms.ComboBox cmbProgram;
        private System.Windows.Forms.TextBox txtYearLevel;
        private System.Windows.Forms.DateTimePicker dtpDateEnrolled;
        private System.Windows.Forms.TextBox txtScholar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtCourseNumber;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtCourseCode;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtUnitLecture;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtCourseDescription;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtDay;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtTime;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtUnitLaboratory;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtExamBookletFee;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtCiscoLabFee;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtMiscFee;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtTotalTuitionFee;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtLabFee;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtTotalUnits;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtCreditUnits;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtTotalTuitionAndFee;
        private System.Windows.Forms.DataGridView dataGridViewCourses;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox txtTotalMiscFee;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtTotalFee;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox txtGrandTotal;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtUnitsTotal;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.TextBox txtCiscoFee;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.TextBox txtComputerLabFee;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.TextBox txtBookletFee;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.TextBox txtOtherFeesTotal;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.PictureBox picStudent;
    }
}

