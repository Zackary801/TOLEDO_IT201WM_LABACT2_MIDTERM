using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TOLEDO_IT201WM_LABACT2_MIDTERM
{
    public partial class DoctorForm : Form
    {
        public DoctorForm()
        {
            InitializeComponent();
        }

        private void submit_btn_Click(object sender, EventArgs e)
        {
            string doctorName = txtDoctorName.Text;
            string specialization = comboSpecialization.Text;

            dataGridView1.Rows.Add(doctorName, specialization);

            foreach (TextBox textBox in groupBox1.Controls.OfType<TextBox>())
            {
                textBox.Clear();
            }
        }
    }
}
