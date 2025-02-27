using iSpyApplication.Utilities;
using System;
using System.Linq;
using System.Windows.Forms;

namespace iSpyApplication
{
    public partial class ChangePasswordDialog : Form
    {
        public double latitude;
        public double longitude;
        public ChangePasswordDialog()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();

        }

        private void ChangePasswordDialog_Shown(object sender, EventArgs e)
        {
            foreach (var g in MainForm.Conf.Permissions)
            {
                ddlAccount.Items.Add(g.name);
            }
            ddlAccount.SelectedItem = MainForm.Group;

            this.Activate();

        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            var g = MainForm.Conf.Permissions.First(p => p.name == ddlAccount.SelectedItem.ToString());
            if (txtPassNew.Text != txtPassRepeat.Text)
            {
                showError("The password confirmation is not correct");
                return;
            }
            if (txtPassOld.Text == EncDec.DecryptData(g.password, MainForm.Conf.EncryptCode))
            {
                if (txtPassOld.Text == txtPassNew.Text)
                {
                    showError("The new password cannot be the same as the old one.");
                    return;
                }
                if (MainForm.Group != g.name)
                    MainForm.NeedsResourceUpdate = true;
                MainForm.Group = g.name;
                Logger.LogMessage("Password changed: " + g.name);
                g.password = EncDec.EncryptData(txtPassNew.Text, MainForm.Conf.EncryptCode);
                MessageBox.Show("The password has been changed", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
                return;
            }

            //DialogResult = DialogResult.Cancel;
            showError("The old password is incorrect!");

            //Close();

        }

        private void showError(string error)
        {
            MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtPassOld.Text = "";
            txtPassNew.Text = "";
            txtPassRepeat.Text = "";
        }
    }
}
