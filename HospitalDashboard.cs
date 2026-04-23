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
    public partial class HospitalDashboard : Form
    {
        public HospitalDashboard()
        {
            InitializeComponent();
        }

        private void HospitalDashboard_Load(object sender, EventArgs e)
        {

        }

        private void patientFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PatientForm pf = new PatientForm();
            pf.MdiParent = this;
            pf.Show();
        }

        private void newDoctorToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DoctorForm df = new DoctorForm();
            df.MdiParent = this;
            df.Show();
        }

        private void newBillingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BillingForm bf = new BillingForm();
            bf.MdiParent = this;
            bf.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void openDoctorFormToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void openPatientFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PatientForm pf = new PatientForm();
            pf.MdiParent = this;
            pf.Show();
        }

        private void openDoctorFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DoctorForm df = new DoctorForm();
            df.MdiParent = this;
            df.Show();
        }

        private void closeAllWindowsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }
    }
}
