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
    public partial class PatientForm : Form
    {
        public PatientForm()
        {
            InitializeComponent();
        }

        private void submit_btn_Click(object sender, EventArgs e)
        {
            string patientName = txtPatientName.Text;
            int.TryParse(txtAge.Text, out int age);
            string address = txtAddress.Text;
            string diagnosis = txtDiagnosis.Text;

            dataGridView1.Rows.Add(patientName, age, address, diagnosis);

            foreach (TextBox textBox in groupBox1.Controls.OfType<TextBox>())
            {
                textBox.Clear();
            }
        }
    }
}
