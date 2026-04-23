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
    public partial class BillingForm : Form
    {
        public BillingForm()
        {
            InitializeComponent();
        }

        private void submit_btn_Click(object sender, EventArgs e)
        {
            string patientName = txtPatientName.Text;
            string amount = txtAmount.Text;
            string paymentStatus = comboPaymentStatus.Text;

            dataGridView1.Rows.Add(patientName, amount,paymentStatus);

            foreach (TextBox textBox in groupBox1.Controls.OfType<TextBox>())
            {
                textBox.Clear();
            }
        }
    }
}
