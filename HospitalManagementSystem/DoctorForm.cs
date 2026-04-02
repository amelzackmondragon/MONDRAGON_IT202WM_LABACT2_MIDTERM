using System;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public partial class DoctorForm : Form
    {
        public DoctorForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDoctorName.Text))
            {
                MessageBox.Show("Please enter a Doctor Name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDoctorName.Focus();
                return;
            }

            string summary =
                $"Doctor Name    : {txtDoctorName.Text}\n" +
                $"Specialization : {cmbSpecialization.Text}";

            MessageBox.Show(summary, "Doctor Profile Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDoctorName.Clear();
            cmbSpecialization.SelectedIndex = -1;
            txtDoctorName.Focus();
        }
    }
}
