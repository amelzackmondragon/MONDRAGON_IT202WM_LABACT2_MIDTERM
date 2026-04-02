using System;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public partial class HospitalDashboard : Form
    {
        private int patientCount = 0;
        private int doctorCount  = 0;
        private int billingCount = 0;

        public HospitalDashboard()
        {
            InitializeComponent();
        }

        private void newPatientToolStripMenuItem_Click(object sender, EventArgs e) => OpenPatientForm();
        private void newDoctorToolStripMenuItem_Click(object sender, EventArgs e)  => OpenDoctorForm();
        private void newBillingToolStripMenuItem_Click(object sender, EventArgs e) => OpenBillingForm();

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Exit application?", "Confirm Exit",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
            UpdateStatus("Windows arranged: Cascade");
        }
        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
            UpdateStatus("Windows arranged: Tile Horizontal");
        }
        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
            UpdateStatus("Windows arranged: Tile Vertical");
        }

        private void btnPatient_Click(object sender, EventArgs e) => OpenPatientForm();
        private void btnDoctor_Click(object sender, EventArgs e)  => OpenDoctorForm();
        private void btnBilling_Click(object sender, EventArgs e) => OpenBillingForm();
        private void btnArrange_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
            UpdateStatus("Windows arranged: Cascade");
        }

        private void openPatientFormToolStripMenuItem_Click(object sender, EventArgs e) => OpenPatientForm();
        private void openDoctorFormToolStripMenuItem_Click(object sender, EventArgs e)  => OpenDoctorForm();
        private void closeAllWindowsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
                child.Close();
            UpdateStatus("All child windows closed.");
        }

        //form
        private void OpenPatientForm()
        {
            patientCount++;
            var pf = new PatientForm();
            pf.MdiParent = this;
            pf.Text = $"Patient Record  #{patientCount}";
            pf.Show();
            UpdateStatus($"Opened Patient Record #{patientCount}");
        }

        private void OpenDoctorForm()
        {
            doctorCount++;
            var df = new DoctorForm();
            df.MdiParent = this;
            df.Text = $"Doctor Profile  #{doctorCount}";
            df.Show();
            UpdateStatus($"Opened Doctor Profile #{doctorCount}");
        }

        private void OpenBillingForm()
        {
            billingCount++;
            var bf = new BillingForm();
            bf.MdiParent = this;
            bf.Text =$"Billing Form  #{billingCount}";
            bf.Show();
            UpdateStatus($"Opened Billing Form #{billingCount}");
        }

        private void UpdateStatus(string msg)
        {
            toolStripStatusLabel1.Text ="Mondragon's Hospital Management System   |   {msg}";
        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }
    }
}
