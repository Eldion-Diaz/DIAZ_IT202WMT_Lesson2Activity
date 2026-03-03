using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Surname_Section_Lesson2Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbProgram.Items.AddRange(new string[]
        {
            "Bachelor of Science in Architecture",
            "Bachelor of Science in Aeronautical Engineering",
            "Bachelor of Science in Civil Engineering - Construction Engineering & Management",
            "Bachelor of Science in Civil Engineering - Structural Engineering",
            "Bachelor of Science in Computer Engineering",
            "Bachelor of Science in Electrical Engineering",
            "Bachelor of Science in Electronics Engineering",
            "Bachelor of Science in Industrial Engineering",
            "Bachelor of Science in Mechanical Engineering"
        });
        }

        private void label30_Click(object sender, EventArgs e)
        {

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Title = "Select an Image";
            ofd.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picStudent.Image = Image.FromFile(ofd.FileName);
                picStudent.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                {
                    c.Text = "";
                }
            }

            cmbProgram.SelectedIndex = -1;
            picStudent.Image = null;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            dataGridViewCourses.Rows.Add(
                txtCourseCode.Text,
                txtCourseDescription.Text,
                txtUnitLecture.Text,
                txtUnitLaboratory.Text,
                txtCreditUnits.Text,
                txtTime.Text,
                txtDay.Text
            );
        }
    }
}