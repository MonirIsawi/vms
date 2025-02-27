using System;
using System.Windows.Forms;

namespace iSpyApplication
{
    public partial class SetCurrentLocationDialog : Form
    {
        public double latitude;
        public double longitude;
        public SetCurrentLocationDialog()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtLat.Text.Trim() != "" && txtLng.Text.Trim() != "")
            {
                try
                {
                    latitude = double.Parse(txtLat.Text.Trim());
                    longitude = double.Parse(txtLng.Text.Trim());
                    DialogResult = DialogResult.OK;
                    this.Close();

                }
                catch (Exception)
                {
                    MessageBox.Show("Please enter both latitude and longitude correctly.");
                }
            }
            else
            {
                MessageBox.Show("Please enter both latitude and longitude.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void SetCurrentLoctionDialog_Load(object sender, EventArgs e)
        {

        }
    }
}
