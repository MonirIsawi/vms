using System;
using System.Windows.Forms;

namespace iSpyApplication
{
    internal static class StartUpControls
    {
        private const double MIN_VALUE = 0.2;
        private const int AZIMUTH_ADJUSTMENT = 360;

        public static void UpdateMonitorStatus(
            ToolStripStatusLabel voltageLabel,
            ToolStripStatusLabel azimuthLabel,
            Button syncButton,
            ToolStripStatusLabel elevationLabel)
        {
            double north = ObjectRead.north;
            double azimuth = ObjectRead.azmith;
            double azimuthDifference = CalculateAzimuthDifference(north, azimuth);

            voltageLabel.Text = $"Voltage: {FormatValue(ObjectRead.power)} V";
            azimuthLabel.Text = $"Azimuth: {FormatValue(azimuthDifference)}°";
            SetSyncButtonText(syncButton);
            elevationLabel.Text = $"Elevation: {FormatValue(ObjectRead.elevetion)}°";
        }

        public static void UpdateZoomValue(NumericUpDown zoomSpeedControl, string cameraType, bool isAutoZoomEnabled)
        {
            if (!isAutoZoomEnabled) return;

            double speedValue = MIN_VALUE;
            if (cameraType.Equals("Tokina"))
            {
                speedValue = CalculateZoomSpeed(ObjectRead.zoom, 6);
            }
            else if (cameraType.Equals("plug617"))
            {
                speedValue = CalculateZoomSpeed(11 - ObjectRead.zoom, 6);
            }
            else if (cameraType.Equals("IRay"))
            {
                speedValue = CalculateZoomSpeed(4000 - ObjectRead.zoom, 2000);
            }
            else if (cameraType.Equals("Fujinon"))
            {
                speedValue = CalculateZoomSpeed(11 - ObjectRead.zoom, 6);
            }

            SetZoomSpeedText(zoomSpeedControl, speedValue);
        }

        private static double CalculateAzimuthDifference(double north, double azimuth)
        {
            return azimuth >= north ? azimuth - north : azimuth + AZIMUTH_ADJUSTMENT - north;
        }

        private static void SetSyncButtonText(Button syncButton)
        {
            bool isSyncOk = ObjectRead.agsyn != null && ObjectRead.agsyn.Equals("Ok");
            syncButton.Invoke((MethodInvoker)delegate
            {
                syncButton.Text = isSyncOk ? "Sync(Ok)" : "Sync(No)";
            });
        }

        private static string FormatValue(double value)
        {
            return String.Format("{0:0.00}", value);
        }

        private static double CalculateZoomSpeed(double numerator, double denominator)
        {
            return Math.Max(numerator / denominator, MIN_VALUE);
        }

        private static void SetZoomSpeedText(NumericUpDown zoomSpeedControl, double speedValue)
        {
            zoomSpeedControl.BeginInvoke((MethodInvoker)delegate ()
            {
                zoomSpeedControl.Text = string.Format("{0:0.0}", speedValue);
            });
        }
    }
}
