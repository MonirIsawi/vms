using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace iSpyApplication
{
    public partial class advanceLensContol : Form
    {

        public advanceLensContol()

        {
            InitializeComponent();
            if (ObjectWrite.selectCamera.Camobject.lenstype.Equals("HopeWish"))
            {
                trkBNThermal.Maximum = 255;
                trkDDEThermal.Visible = lblDDEThermal.Visible = cmbDDEThermal.Visible = label28.Visible 
                    = label48.Visible= false;
          
            }
            else
            if (ObjectWrite.selectCamera.Camobject.lenstype.Equals("IRay"))

            {
                trkBNThermal.Maximum = 511;
                trkDDEThermal.Visible = lblDDEThermal.Visible = cmbDDEThermal.Visible = label28.Visible
                 = label48.Visible = true;
            
         

            } 
            else
            if (ObjectWrite.selectCamera.Camobject.lenstype.Equals("plug617"))

            {
                trkBNThermal.Maximum = 125;
                trkConThermal.Maximum = 125;
                trkDDEThermal.Visible = lblDDEThermal.Visible = cmbDDEThermal.Visible = label28.Visible
                 = label48.Visible = false;
            
         

            }
            btnDefaultThermal_Click(this, null);
            btnDefualt_Click(this, null);
            if (ObjectWrite.selectCamera.Camobject.name == "Day / Night")
            {
                Day_Night.SelectedIndex = 0;
                Day_Night.TabPages.Remove(tabThermal);
            }
            else
            {

                Day_Night.SelectedIndex = 1;
                Day_Night.TabPages.Remove(tabDay);



            }
            var lensSetting = Properties.Settings.Default.lensSetting;
            if (lensSetting != null)
            {
                var list = lensSetting.Cast<string>().ToList();
                foreach (var item in list)
                {

                    var deserialized = Newtonsoft.Json.JsonConvert.DeserializeObject<Item1>(item);
                    trckBrightness.Value = deserialized.brightness;
                    trkBNThermal.Value = deserialized.brightness_Thermal;
                    trkContrast.Value = deserialized.contrast;
                    trkConThermal.Value = deserialized.contrast_Thermal;

                    trkDDEThermal.Value = deserialized.DDE_Thermal;
                    trkColorTemp.Value = deserialized.ColorTemp;
                    trckDHH.Value = deserialized.DDH;
                    trkDefogging.Value = deserialized.Defogging;
                    trkNR.Value = deserialized.NR;
                    trkSaturation.Value = deserialized.Saturation;
                    trkSharpness.Value = deserialized.sharpness;
                    trkWideDR.Value = deserialized.WideDR;
                    cmbWhiteBal.SelectedIndex = deserialized.WhiteBal;
                    cmbDayNightMode.SelectedIndex = deserialized.DayNightMode;
                    cmbZoomDigital.SelectedIndex = deserialized.ZoomDigital;
                    cmbAGC.SelectedIndex = deserialized.AGC;
                    cmbISO.SelectedIndex = deserialized.ISO;
                    cmbOIS.SelectedIndex = deserialized.OIS;
                    cmbFilterNight.SelectedIndex = deserialized.nightFilter;
                    cmbFilterDay.SelectedIndex = deserialized.dayFilter;
                    cmbZDThermal.SelectedIndex = deserialized.Digital_Zoom_Thermal;
                    cmbPolarityThermal.SelectedIndex = deserialized.Polarity_Thermal;
                    cmbAlgoThermal.SelectedIndex = deserialized.Algo_Thermal;
                    cmbDDEThermal.SelectedIndex = deserialized.DDE_State_Thermal;
                }
            }

            if (ObjectWrite.whitebal == 5) trkColorTemp.Enabled = true; else trkColorTemp.Enabled = false;
            if (ObjectWrite.Algothim == 0) trkConThermal.Enabled = true; else trkConThermal.Enabled = false;

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }






        private void cmbWhiteBal_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjectWrite.whitebal = ((ComboBox)sender).SelectedIndex;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            if (ObjectWrite.whitebal == 5) trkColorTemp.Enabled = true; else trkColorTemp.Enabled = false;
            PTZ.SendPTZCommand(Enums.PtzCommand.WhiteBal);
        }

        private void cmbDayNightMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjectWrite.DayNightMode = ((ComboBox)sender).SelectedIndex;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);

            PTZ.SendPTZCommand(Enums.PtzCommand.DayNightMode);
        }

        private void btnZoomOn_Click(object sender, EventArgs e)
        {
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);

            PTZ.SendPTZCommand(Enums.PtzCommand.ZoomDigitalOn);
        }

        private void btnZoomOff_Click(object sender, EventArgs e)
        {
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);

            PTZ.SendPTZCommand(Enums.PtzCommand.ZoomDigitalOff);
        }




        private void btnWiperON_Click(object sender, EventArgs e)
        {
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);

            PTZ.SendPTZCommand(Enums.PtzCommand.PowerON);
        }

        private void btnWiperOFF_Click(object sender, EventArgs e)
        {
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);

            PTZ.SendPTZCommand(Enums.PtzCommand.PowerOFF);
        }

        private void btnDefualt_Click(object sender, EventArgs e)
        {
            trkContrast.Value = 50;
            trckBrightness.Value = 50;
            trkSharpness.Value = 50;
            trkSaturation.Value = 3;
            trkColorTemp.Value = 2;
            trkNR.Value = 2;
            trkWideDR.Value = 0;
            trckDHH.Value = 0;
            trkDefogging.Value = 0;
            lblContrast.Text = trkContrast.Value.ToString();
            lblContrast.Text = trkContrast.Value.ToString();
            lblBrightNess.Text = trckBrightness.Value.ToString();
            lblSaturation.Text = trkSaturation.Value.ToString();
            lblSharpness.Text = trkSharpness.Value.ToString();
            lblColorTemp.Text = trkColorTemp.Value.ToString();
            lblNR.Text = trkNR.Value.ToString();
            lblWideDR.Text = trkWideDR.Value.ToString();
            lblDHH.Text = trckDHH.Value.ToString();
            lblDefogging.Text = trkDefogging.Value.ToString();

            cmbDayNightMode.SelectedIndex = 0;
            cmbWhiteBal.SelectedIndex = 0;
            cmbZoomDigital.SelectedIndex = 0;
            cmbAGC.SelectedIndex = 0;
            cmbISO.SelectedIndex = 0;
            cmbOIS.SelectedIndex = 2;
            cmbFilterDay.SelectedIndex = 0;
            cmbFilterNight.SelectedIndex = 0;

            //Save();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void Save()
        {
            Item1 ob = new Item1();
            ob.contrast = trkContrast.Value;
            ob.contrast_Thermal = trkConThermal.Value;
            ob.brightness_Thermal = trkBNThermal.Value;
            ob.DDE_Thermal = trkDDEThermal.Value;

            ob.brightness = trckBrightness.Value;
            ob.Saturation = trkSaturation.Value;
            ob.sharpness = trkSharpness.Value;
            ob.ColorTemp = trkColorTemp.Value;
            ob.NR = trkNR.Value;
            ob.WideDR = trkWideDR.Value;
            ob.Defogging = trkDefogging.Value;
            ob.DDH = trckDHH.Value;
            ob.DayNightMode = cmbDayNightMode.SelectedIndex;
            ob.WhiteBal = cmbWhiteBal.SelectedIndex;
            ob.ZoomDigital = cmbZoomDigital.SelectedIndex;
            ob.Digital_Zoom_Thermal = cmbZDThermal.SelectedIndex;
            ob.Polarity_Thermal = cmbPolarityThermal.SelectedIndex;
            ob.Algo_Thermal = cmbAlgoThermal.SelectedIndex;
            ob.DDE_State_Thermal = cmbDDEThermal.SelectedIndex;
            ob.AGC = cmbAGC.SelectedIndex;
            ob.OIS = cmbOIS.SelectedIndex;
            ob.ISO = cmbISO.SelectedIndex;
            ob.dayFilter = cmbFilterDay.SelectedIndex;
            ob.nightFilter = cmbFilterNight.SelectedIndex;
            var serialized = Newtonsoft.Json.JsonConvert.SerializeObject(ob);
            var lensSetting = Properties.Settings.Default.lensSetting;
            if (lensSetting == null)
                lensSetting = new System.Collections.Specialized.StringCollection();

            lensSetting.Clear();
            lensSetting.Add(serialized);
            Properties.Settings.Default.Save();

        }

        private void closeForm(object sender, FormClosedEventArgs e)
        {
            Save();
        }

        private void trkContrast_Test(object sender, EventArgs e)
        {
            lblContrast.Text = ((TrackBar)sender).Value.ToString();
            ObjectWrite.contrast = ((TrackBar)sender).Value;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.Contrast);
        }



        private void trckBrightness_ValueChanged(object sender, EventArgs e)
        {
            lblBrightNess.Text = ((TrackBar)sender).Value.ToString();
            ObjectWrite.brightness = ((TrackBar)sender).Value;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.Brightness);
        }

        private void trkSaturation_ValueChanged(object sender, EventArgs e)
        {
            lblSaturation.Text = ((TrackBar)sender).Value.ToString();
            ObjectWrite.Saturation = ((TrackBar)sender).Value;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.Saturation);
        }

        private void trkSharpness_ValueChanged(object sender, EventArgs e)
        {
            lblSharpness.Text = ((TrackBar)sender).Value.ToString();
            ObjectWrite.Sharpness = ((TrackBar)sender).Value;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.Sharpness);
        }

        private void trkColorTemp_ValueChanged(object sender, EventArgs e)
        {
            lblColorTemp.Text = ((TrackBar)sender).Value.ToString();
            ObjectWrite.ColorTemp = ((TrackBar)sender).Value;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.ColorTemp);
        }

        private void trkNR_ValueChanged(object sender, EventArgs e)
        {
            lblNR.Text = ((TrackBar)sender).Value.ToString();
            ObjectWrite.NR = ((TrackBar)sender).Value;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.NR);
        }

        private void trkWideDR_ValueChanged(object sender, EventArgs e)
        {
            lblWideDR.Text = ((TrackBar)sender).Value.ToString();
            ObjectWrite.WideDR = ((TrackBar)sender).Value;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.WideDR);
        }

        private void trckDHH_ValueChanged(object sender, EventArgs e)
        {
            lblDHH.Text = ((TrackBar)sender).Value.ToString();
            ObjectWrite.DHH = ((TrackBar)sender).Value;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.DHH);
        }

        private void trkDefogging_ValueChanged(object sender, EventArgs e)
        {
            lblDefogging.Text = ((TrackBar)sender).Value.ToString();
            ObjectWrite.Defogging = ((TrackBar)sender).Value;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.Defogging);
        }

        private void cmbZoomDigital_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjectWrite.ZoomDigital = ((ComboBox)sender).SelectedIndex;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);

            PTZ.SendPTZCommand(Enums.PtzCommand.ZoomDigital);
        }

        private void cmbISO_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjectWrite.ISO = ((ComboBox)sender).SelectedIndex;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);

            PTZ.SendPTZCommand(Enums.PtzCommand.ISO);
        }

        private void cmbOIS_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjectWrite.OIS = ((ComboBox)sender).SelectedIndex;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);

            PTZ.SendPTZCommand(Enums.PtzCommand.OIS);
        }

        private void cmbAGC_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjectWrite.AGC = ((ComboBox)sender).SelectedIndex;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);

            PTZ.SendPTZCommand(Enums.PtzCommand.AGC);
        }

        private void cmbFilterDay_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjectWrite.FilterDay = ((ComboBox)sender).SelectedIndex;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);

            PTZ.SendPTZCommand(Enums.PtzCommand.FilterDay);
        }

        private void cmbFilterNight_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjectWrite.FilterNight = ((ComboBox)sender).SelectedIndex;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);

            PTZ.SendPTZCommand(Enums.PtzCommand.FilterNight);
        }

        private void trkConThermal_ValueChanged(object sender, EventArgs e)
        {
            lblConThermal.Text = ((TrackBar)sender).Value.ToString();
            ObjectWrite.contrast = ((TrackBar)sender).Value;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.Contrast);
        }

        private void trkBNThermal_ValueChanged(object sender, EventArgs e)
        {
            lblBNThermal.Text = ((TrackBar)sender).Value.ToString();
            ObjectWrite.brightness = ((TrackBar)sender).Value;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.Brightness);
        }

        private void trkDDEThermal_ValueChanged(object sender, EventArgs e)
        {
            lblDDEThermal.Text = ((TrackBar)sender).Value.ToString();
            ObjectWrite.DDE = ((TrackBar)sender).Value;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.DDE);
        }



        private void cmbZDThermal_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjectWrite.ZoomDigital = ((ComboBox)sender).SelectedIndex;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.ZoomDigital);
        }

        private void btnONThermal_Click(object sender, EventArgs e)
        {

            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.FilterON);
        }

        private void btnOFFThermal_Click(object sender, EventArgs e)
        {

            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.FilterOFF);
        }

        private void cmbPolarityThermal_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjectWrite.color = ((ComboBox)sender).SelectedIndex;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.Color);
        }

        private void cmbAlgoThermal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (((ComboBox)sender).SelectedIndex == 0) trkConThermal.Enabled = true; else trkConThermal.Enabled = false;

            ObjectWrite.Algothim = ((ComboBox)sender).SelectedIndex;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.Algothim);
        }

        private void cmbDDEThermal_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjectWrite.DDE_Status = ((ComboBox)sender).SelectedIndex;
            PTZController PTZ = new PTZController(ObjectWrite.selectCamera);
            PTZ.SendPTZCommand(Enums.PtzCommand.DDE_Status);
        }

        private void btnDefaultThermal_Click(object sender, EventArgs e)
        {
            trkConThermal.Value = 125;
            if (ObjectWrite.selectCamera.Camobject.lenstype.Equals("HopeWish") )
                trkBNThermal.Value = 125;
else if (ObjectWrite.selectCamera.Camobject.lenstype.Equals("plug617"))
            {

                trkBNThermal.Value = 50;
                trkConThermal.Value = 50;
            }

            else
                trkBNThermal.Value = 255;
            trkDDEThermal.Value = 0;
            lblBrightNess.Text = trkDefogging.Value.ToString();
            lblBNThermal.Text = trkBNThermal.Value.ToString();
            lblConThermal.Text = trkConThermal.Value.ToString();

            lblDDEThermal.Text = trkDDEThermal.Value.ToString();
            cmbZDThermal.SelectedIndex = 0;
            cmbPolarityThermal.SelectedIndex = 0;
            cmbDDEThermal.SelectedIndex = 0;
            cmbAlgoThermal.SelectedIndex = 1;
        }

        private void advanceLensContol_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Handled)
                return;
    
        }

        private void Day_Night_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    break;
            }

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }
    }

}
public class Item1
{

    public int contrast = 50;
    public int brightness = 50;
    public int contrast_Thermal = 125;
    public int brightness_Thermal = 256;
    public int DDE_Thermal = 0;
    public int gamma_Thermal = 0;
    public int Algo_Thermal = 0;
    public int DDE_State_Thermal = 0;
    public int Filter_Thermal = 0;
    public int Polarity_Thermal = 0;
    public int Digital_Zoom_Thermal = 0;
    public int Saturation = 3;
    public int sharpness = 50;
    public int WideDR = 0;
    public int ColorTemp = 2;
    public int NR = 2;
    public int Defogging = 0;
    public int DDH = 0;
    public int DayNightMode = 0;

    public int ZoomDigital = 0;


    public int WhiteBal = 0;
    public int AGC = 0;
    public int OIS = 3;
    public int ISO = 0;
    public int dayFilter = 0;
    public int nightFilter = 0;



}
