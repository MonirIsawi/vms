using iSpyApplication.Controls;
using System;
using System.Net.Sockets;

namespace iSpyApplication
{
    [Serializable]
    public static class ObjectRead
    {


        public static Double power { get; set; }
        public static Double speed { get; set; }
        public static int color { get; set; }
        public static int contrast { get; set; }
        public static int brightness { get; set; }
        public static int Saturation { get; set; }
        public static int Sharpness { get; set; }
        public static int ColorTemp { get; set; }
        public static int NR { get; set; }
        public static int WideDR { get; set; }
        public static int DHH { get; set; }
        public static int DDE { get; set; }
        public static int DDE_Status { get; set; }
        public static int Gamma { get; set; }
        public static int Defogging { get; set; }
        public static int whitebal { get; set; }
        public static int DayNightMode { get; set; }
        public static int ZoomDigital { get; set; }
        public static int ISO { get; set; }
        public static int OIS { get; set; }
        public static int AGC { get; set; }
        public static int FilterDay { get; set; }
        public static int FilterNight { get; set; }
        public static int Algothim { get; set; }
        public static double azmith { get; set; }
        public static double elevetion { get; set; }
        public static String egsyn { get; set; }
        public static String agsyn { get; set; }
        public static Double north { get; set; }
        public static int mode { get; set; }
        public static double zoom { get; set; }
     
        public static Boolean check { get; set; }
        public static String checkBR { get; set; }
        public static CameraWindow DayCamera { get; set; }
        public static CameraWindow selectCamera { get; set; }
        public static CameraWindow ThermalCamera { get; set; }
        public static bool Mode { get; set; }
        public static Socket client { get; set; }
    }



}