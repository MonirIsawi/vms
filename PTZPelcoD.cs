using System;
using System.IO.Ports;
using System.Linq;
using System.Threading;

namespace iSpyApplication
{

    static class PTZPelcoD
    {


        public static String Code(String Hex)
        {
            return Hex.ToUpper().Replace(" ", "");
        }
        public static String CodePelcoD(String Hex)
        {
            String code = Hex + CheckSumPelcod(Hex.Replace("FF", "")) + "";
            return code.ToUpper().Replace(" ", "");
        }



        public static byte[] StringToByteArray(string hex)
        {
            hex = hex.Replace(" ", "");
            return Enumerable.Range(0, hex.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                             .ToArray();

        }


        public static String CheckSum(String Hex)
        {
            int result = 0;

            foreach (byte value in StringToByteArray(Hex))
            {
                result ^= value;
            }

            return result.ToString("X2");
        }
        public static String CheckSumPelcod(String data)
        {
            int total = StringToByteArray(data).Sum(x => x);
            total %= 0x100;
            return total.ToString("X2");

        }

        public static void Move(Double pan, Double tilt)
        {


            String Speedpan = Convert.ToInt32(string.Format("{0:0.0}", pan).Replace(".", "").Replace("-", "")).ToString("X2");
            String Speedtilt = Convert.ToInt32(string.Format("{0:0.0}", tilt).Replace(".", "").Replace("-", "")).ToString("X2");


            if (pan > 0 && tilt == 0) ConnectionPelcoD.SendPort1(CodePelcoD("FF 01 00 02 " + Speedpan + " 00"));
            if (pan < 0 && tilt == 0) ConnectionPelcoD.SendPort1(CodePelcoD("FF 01 00 04 " + Speedpan + " 00"));
            if (pan == 0 && tilt < 0) ConnectionPelcoD.SendPort1(CodePelcoD("FF 01 00 08 00 " + Speedtilt));
            if (pan == 0 && tilt > 0) ConnectionPelcoD.SendPort1(CodePelcoD("FF 01 00 10 00 " + Speedtilt));
            if (pan > 0 && tilt < 0) ConnectionPelcoD.SendPort1(CodePelcoD("FF 01 00 0a " + Speedpan + Speedtilt));
            if (pan < 0 && tilt < 0) ConnectionPelcoD.SendPort1(CodePelcoD("FF 01 00 0c " + Speedpan + Speedtilt));
            if (pan > 0 && tilt > 0) ConnectionPelcoD.SendPort1(CodePelcoD("FF 01 00 12  " + Speedpan + Speedtilt));
            if (pan < 0 && tilt > 0) ConnectionPelcoD.SendPort1(CodePelcoD("FF 01 00 14  " + Speedpan + Speedtilt));
            if (pan == 0 && tilt == 0) ConnectionPelcoD.SendPort1(CodePelcoD("FF 01 00 00 00 00"));




        }

        public static void Position(Double pan, Double tilt)
        {

            pan = pan * 100;
            tilt = tilt * 100;
            tilt = tilt > 0 ? tilt = 36000 - tilt : 0 - tilt;

            ConnectionPelcoD.SendPort1(CodePelcoD("FF 01 00 4B " + Convert.ToInt32(pan).ToString("X4")));
            Thread.Sleep(500);
            ConnectionPelcoD.SendPort1(CodePelcoD("FF 01 00 4D " + Convert.ToInt32(tilt).ToString("X4")));
            Thread.Sleep(500);


        }

        public static String brightnessIRay(int value)
        {
            String dec = value.ToString("X4");
            String code = "AA 06 00 3C 01" + dec.Substring(2, 2) + dec.Substring(0, 2);
            String brightness = code + CheckSumPelcod(code) + "  EB AA";
            return brightness;
        }
        public static String brightnessPluge(int value)
        {
            String dec = value.ToString("X2");
            String code = "55 AA 07 02 02 0a 00 00 00 " + dec;
            String brightness = code + CheckSum(code.Replace("55 AA", ""));
            return brightness + "F0";
        }
        public static String brightnessPelcoD(int value, String Ad)
        {
            String address = Convert.ToInt32(string.Format("{0:0.0}", Ad).Replace(".", "").Replace("-", "")).ToString("X2");

            String dec = value.ToString("X2");
            String code = CodePelcoD("FF " + address + " 00 3b 00 " + dec);
            return code;
        }
        public static String contrastPelcoD(int value, String Ad)
        {
            String address = Convert.ToInt32(string.Format("{0:0.0}", Ad).Replace(".", "").Replace("-", "")).ToString("X2");

            String dec = value.ToString("X2");
            String code = CodePelcoD("FF " + address + " 00 3c 00 " + dec);

            return code;
        }
        public static String contrastIray(int value)
        {
            String code = "AA 05 00 3B 01" + value.ToString("X2");
            String contrast = code + CheckSumPelcod(code) + "  EB AA";
            return contrast;
        }
        public static String contrastPluge(int value)
        {
            String dec = value.ToString("X2");
            String code = "55 AA 07 02 02 0b 00 00 00 " + dec;
            String contrast = code + CheckSum(code.Replace("55 AA", "")) + "F0";
            return contrast;
        }

        public static void IRay(String Code)
        {

            switch (Code)
            {
                case "zoom+":
                    ConnectionPelcoD.SendPort3(PTZPelcoD.Code("AA 06 08 31 01 02 00 EC EB AA"));

                    break;
                case "zoom-":
                    ConnectionPelcoD.SendPort3(PTZPelcoD.Code("AA 06 08 31 01 01 00 EB EB AA"));

                    break;
                case "focus+":
                    ConnectionPelcoD.SendPort3(PTZPelcoD.Code("AA 06 08 21 01 01 00 DB EB AA"));
                    break;
                case "focus-":
                    ConnectionPelcoD.SendPort3(PTZPelcoD.Code("AA 06 08 21 01 02 00 DC EB AA"));

                    break;
                case "AutoFocus":
                    ConnectionPelcoD.SendPort3(PTZPelcoD.Code("AA 05 08 2F 01 00 E7 EB AA"));
                    break;

                case "AutoFocus2":
                    ConnectionPelcoD.SendPort3(PTZPelcoD.Code("AA 05 08 04 01 01 BD EB AA"));
                    break;

                case "StopAutoFoucs":
                    ConnectionPelcoD.SendPort3(PTZPelcoD.Code("AA 05 08 04 01 00 Bc EB AA"));

                    break;
                case "Stop":
                    ConnectionPelcoD.SendPort3(PTZPelcoD.Code("AA 05 08 22 01 00 DA EB AA")
                    + PTZPelcoD.Code("AA 05 08 32 01 00 EA EB AA"));

                    break;

            }


        }
        public static void PelcoD_Camera(String Code, String addres)
        {
            String address = Convert.ToInt32(string.Format("{0:0.0}", addres).Replace(".", "").Replace("-", "")).ToString("X2");

            switch (Code)
            {
                case "zoom+":
                    ConnectionPelcoD.SendPort1(CodePelcoD("FF " + address + " 00 20 00 00"));

                    break;
                case "zoom-":
                    ConnectionPelcoD.SendPort1(CodePelcoD("FF " + address + " 00 40 00 00"));
                    break;
                case "focus+":
                    ConnectionPelcoD.SendPort1(CodePelcoD("FF " + address + " 01 00 00 00"));

                    break;
                case "focus-":
                    ConnectionPelcoD.SendPort1(CodePelcoD("FF " + address + " 00 80 00 00"));


                    break;
                case "AutoFocus2":
                    ConnectionPelcoD.SendPort1(CodePelcoD("FF " + address + " 00 07 00 EA"));


                    break;
                case "AutoFocus":
                    ConnectionPelcoD.SendPort1(CodePelcoD("FF " + address + " 00 07 00 EA"));


                    break;
                case "StopAutoFoucs":
                    ConnectionPelcoD.SendPort1(CodePelcoD("FF " + address + " 00 07 00 EB"));


                    break;
                case "Stop":
                    ConnectionPelcoD.SendPort1(CodePelcoD("FF " + address + " 00 00 00 00"));

                    break;

            }


        }
        public static void plug617(String Code)
        {

            switch (Code)
            {
                case "zoom+":
                    ConnectionPelcoD.SendPort1(PTZPelcoD.Code("FF 03 00 20 00 00 23"));
                    break;
                case "zoom-":
                    ConnectionPelcoD.SendPort1(PTZPelcoD.Code("FF 03 00 40 00 00 43"));
                    break;
                case "focus+":
                    ConnectionPelcoD.SendPort1(PTZPelcoD.Code("FF 03 01 00 00 00 04"));
                    break;
                case "focus-":
                    ConnectionPelcoD.SendPort1(PTZPelcoD.Code("FF 03 00 80 00 00 83"));

                    break;
                case "AutoFocus2":
                    ConnectionPelcoD.SendPort1(PTZPelcoD.Code("FF 03 00 07 00 42 4C"));

                    break;
                case "AutoFocus":
                    ConnectionPelcoD.SendPort1(PTZPelcoD.Code("FF 03 07 00 A2 00 AC"));

                    break;
                case "StopAutoFoucs":
                    ConnectionPelcoD.SendPort1(PTZPelcoD.Code("FF 03 00 07 00 41 4B"));

                    break;
                case "Stop":
                    ConnectionPelcoD.SendPort1(PTZPelcoD.Code("FF 03 00 00 00 00 03"));
                    break;

            }


        }
        public static String CodeTokina(String Hex)
        {
            Hex += CheckSum(Hex);

            return Hex.Replace(" ", "");
        }
        public static void Tokina(String Code)
        {

            switch (Code)
            {
                case "zoom+":

                    ConnectionPelcoD.SendPort2(PTZPelcoD.CodeTokina("02 80 00 ff 02 03 12 03 02 03"));
                    break;
                case "zoom-":
                    ConnectionPelcoD.SendPort2(PTZPelcoD.CodeTokina("02 80 00 ff 02 03 12 03 01 03 "));
                    break;
                case "focus+":
                    ConnectionPelcoD.SendPort2(PTZPelcoD.CodeTokina("02 80 00 ff 02 03 22 03 01 03"));
                    break;
                case "focus-":
                    ConnectionPelcoD.SendPort2(PTZPelcoD.CodeTokina("02 80 00 ff 02 03 22 03 02 03"));

                    break;
                case "AutoFocus":
                    ConnectionPelcoD.SendPort2(PTZPelcoD.CodeTokina("02 80 00 ff 01 03 28 01 03"));

                    break;
                case "AutoFocus2":
                    ConnectionPelcoD.SendPort2(PTZPelcoD.CodeTokina("02 80 00 ff 01 03 28 02 03"));

                    break;
                case "StopAutoFoucs":
                    ConnectionPelcoD.SendPort2(PTZPelcoD.CodeTokina("02 80 00 ff 00 03 29 03"));

                    break;
                case "StopFoucs":
                    ConnectionPelcoD.SendPort2(PTZPelcoD.CodeTokina("02 80 00 ff 00 03 21 03"));
                    break;
                case "StopZoom":
                    ConnectionPelcoD.SendPort2(PTZPelcoD.CodeTokina("02 80 00 ff 00 03 11 03"));
                    break;

            }


        }
        public static void Fujinon(String Code)
        {

            switch (Code)
            {
                case "zoom+":

                    ConnectionPelcoD.SendPort1(PTZPelcoD.Code("ff 01 00 20 00 00 21"));
                    break;
                case "zoom-":
                    ConnectionPelcoD.SendPort1(PTZPelcoD.Code("ff 01 00 40 00 00 41"));

                    break;
                case "focus+":
                    ConnectionPelcoD.SendPort1(PTZPelcoD.Code("ff 01 00 80 00 00 81"));

                    break;
                case "focus-":
                    ConnectionPelcoD.SendPort1(PTZPelcoD.Code("ff 01 01 00 00 00 02"));
                    break;
                case "StopFoucs":
                    ConnectionPelcoD.SendPort1(PTZPelcoD.Code("ff 01 00 00 00 00 01"));

                    break;
                case "StopZoom":
                    ConnectionPelcoD.SendPort1(PTZPelcoD.Code("ff 01 00 00 00 00 01"));
                    break;

            }


        }
        public static void rs(String p, int baud, String message)
        {
            try
            {


                SerialPort sp = new SerialPort();

                sp.PortName = p;
                sp.BaudRate = baud;
                sp.Parity = Parity.None;
                sp.DataBits = 8;
                sp.StopBits = StopBits.One;
                sp.Open();

                byte[] bytestosend = StringToByteArray(message);

                sp.Write(bytestosend, 0, bytestosend.Length);
                sp.Close();
                sp.Dispose();
            }
            catch (Exception objException)
            {
                Console.WriteLine(objException.ToString());
            }
        }
        internal static void Syn()
        {
            try
            {
                String command = "" +
                    "reg query HKLM\\HARDWARE\\DEVICEMAP\\SERIALCOMM";

                System.Diagnostics.ProcessStartInfo procStartInfo =
                    new System.Diagnostics.ProcessStartInfo("cmd", "/c " + command);


                procStartInfo.RedirectStandardOutput = true;
                procStartInfo.UseShellExecute = false;
                procStartInfo.CreateNoWindow = true;
                System.Diagnostics.Process proc = new System.Diagnostics.Process();
                proc.StartInfo = procStartInfo;
                proc.Start();
                String result = proc.StandardOutput.ReadToEnd().Split(new[] { "\\Device\\Serial" }, StringSplitOptions.None)[1].Split(new[] { "REG_SZ" }, StringSplitOptions.None)[1].Trim();

                Console.WriteLine(result);
                //Thread.Sleep(1000);

                rs(result, 9600, "31");
                ConnectionPelcoD.SendPort4("AA 06 01 77 02 08 00 32 EB AA");
                //Thread.Sleep(1000);

                ConnectionPelcoD.SendPort4("AA 06 01 77 02 08 00 32 EB AA");
                //Thread.Sleep(1000);

                ConnectionPelcoD.SendPort4("AA 06 01 77 02 08 00 32 EB AA");

                Thread.Sleep(2000);
                rs(result, 9600, "30");
                Thread.Sleep(2000);

            }
            catch (Exception objException)
            {
                Console.WriteLine(objException.ToString());
            }
        }
    }

}
