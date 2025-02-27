using System;
using System.Windows.Forms;

namespace iSpyApplication
{
    internal static class StartUP
    {
        private const double MINIMUM_DISPLAY_VALUE = 0.2;
        private const double AZIMUTH_CONVERSION_RATIO = 174.530556;

        public static void UpdateMonitor(
            ToolStripStatusLabel Vol,
            ToolStripStatusLabel Azmiuth,
            Button btnSync,
            ToolStripStatusLabel lblEle)
        {
            UpdateVoltageLabel(Vol);
            UpdateAzimuthLabel(Azmiuth, btnSync);
            UpdateSyncButton(btnSync);
            UpdateElevationLabel(lblEle, btnSync);
        }

        private static void UpdateVoltageLabel(ToolStripStatusLabel Vol)
        {
            Vol.Text = $"Voltage: {ObjectRead.power:0.00} V ";
        }

        private static void UpdateAzimuthLabel(ToolStripStatusLabel Azmiuth, Button btnSync)
        {
            double azimuthDifference = CalculateAzimuthDifference();
            string displayText = btnSync.Text.Contains("Ok")
                ? $"{azimuthDifference / AZIMUTH_CONVERSION_RATIO:0.00}°"
                : "No Response";
            Azmiuth.Text = "Azimuth: " + displayText;
        }

        private static double CalculateAzimuthDifference()
        {
            double north = ObjectRead.north;
            double azimuth = ObjectRead.azmith;
            return azimuth >= north
                ? (azimuth - north)
                : (azimuth + 62831 - north);  // Consider naming the '62831' value for clarity.
        }

        private static void UpdateSyncButton(Button btnSync)
        {
            btnSync.Invoke((MethodInvoker)delegate
            {
                btnSync.Text = string.IsNullOrEmpty(ObjectRead.agsyn) || !ObjectRead.agsyn.Equals("Ok")
                    ? "Sync(No)"
                    : "Sync(Ok)";
            });
        }

        private static void UpdateElevationLabel(ToolStripStatusLabel lblEle, Button btnSync)
        {
            string displayText = btnSync.Text.Contains("Ok")
                ? $"{(180 - ObjectRead.elevetion * 0.00572956):0.00}°"
                : "No Response";
            lblEle.Text = "Elevation: " + displayText;
        }

        public static void AutoZoom(NumericUpDown txtSpeed, string lensType, bool isChecked)
        {
            if (isChecked && txtSpeed.InvokeRequired)
            {
                double speedValue = CalculateZoomSpeed(lensType);
                SetZoomSpeed(txtSpeed, speedValue);
            }
        }

        private static double CalculateZoomSpeed(string lensType)
        {
            switch (lensType)
            {
                case "Tokina":
                    return ObjectRead.zoom / 6;
                case "plug617":
                    return (11 - ObjectRead.zoom) / 6;
                case "IRay":
                    return (4000 - ObjectRead.zoom) / 2000;
                case "Fujinon":
                    return (11 - ObjectRead.zoom) / 6;
                case "Pelco_D":
                    return (6 - ObjectRead.zoom) / 6;  // Recheck this logic.
                default:
                    return MINIMUM_DISPLAY_VALUE;
            }
        }

        private static void SetZoomSpeed(NumericUpDown txtSpeed, double speedValue)
        {
            double displayValue = Math.Max(speedValue, MINIMUM_DISPLAY_VALUE);
            txtSpeed.BeginInvoke((MethodInvoker)delegate
            {
                txtSpeed.Text = $"{displayValue:0.0}";
            });
        }
    }
}
