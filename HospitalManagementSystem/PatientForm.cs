using System;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public partial class PatientForm : Form
    {
        public PatientForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPatientName.Text))
            {
                MessageBox.Show("Please enter a Patient Name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPatientName.Focus();
                return;
            }

            string summary =
                $"Patient Name : {txtPatientName.Text}\n" +
                $"Age          : {numAge.Value}\n" +
                $"Address      : {txtAddress.Text}\n" +
                $"Diagnosis    : {txtDiagnosis.Text}";

            MessageBox.Show(summary, "Patient Record Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPatientName.Clear();
            numAge.Value = 0;
            txtAddress.Clear();
            txtDiagnosis.Clear();
            txtPatientName.Focus();
        }

        private void panelBody_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
