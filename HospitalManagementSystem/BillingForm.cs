using System;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public partial class BillingForm : Form
    {
        public BillingForm()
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
                $"Patient Name   : {txtPatientName.Text}\n" +
                $"Amount         : {numAmount.Value:N2}\n" +
                $"Payment Status : {cmbPaymentStatus.Text}";

            MessageBox.Show(summary, "Billing Record Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPatientName.Clear();
            numAmount.Value = 0;
            cmbPaymentStatus.SelectedIndex = -1;
            txtPatientName.Focus();
        }
    }
}
