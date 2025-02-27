using System;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;

namespace iSpyApplication
{
    public struct UartCmd
    {
        public byte Code;
        public byte Status;
        public byte Reserved;
        public byte Func;
        public byte CntH;
        public byte CntL;
        public byte CrcH;
        public byte CrcL;
        public byte CntH2;
        public byte CntL2;
        public byte CrcH2;
        public byte CrcL2;
    }
    static class PTZ2
    {

        public static String Code(String Ascii, String Hex)
        {
            int lenght = Hex.Replace(" ", "").Length;
            String len = lenght / 2 > 0 ? String.Join("", (lenght / 2) + 2) + " " : "";
            Ascii = Ascii + len;
            StringBuilder builder = new StringBuilder();
            foreach (char c in Ascii)
            {
                builder.Append(Convert.ToInt32(c).ToString("X"));
            }

            String code = "0120" + builder.ToString() + Hex + " 0D0A";
            return code.Replace(" ", "");
        }
        public static String CodeTokina(String Ascii, String Hex)
        {
            Hex += CheckSum(Hex);
            int lenght = Hex.Replace(" ", "").Length;
            String len = lenght / 2 > 0 ? String.Join("", (lenght / 2)) + " " : "";
            Ascii = Ascii + len;
            StringBuilder builder = new StringBuilder();
            foreach (char c in Ascii)
            {
                builder.Append(Convert.ToInt32(c).ToString("X"));
            }

            String code = "0120" + builder.ToString() + Hex + " 0D0A";

            return code.Replace(" ", "");
        }
        public static void rs(String message)
        {
            SerialPort sp = new SerialPort();
            sp.PortName = "COM1";
            sp.BaudRate = 38400;
            sp.Parity = Parity.None;
            sp.DataBits = 8;
            sp.StopBits = StopBits.One;
            sp.Open();
            byte[] bytestosend = StringToByteArray(message);

            sp.Write(bytestosend, 0, bytestosend.Length);
            sp.Close();
            sp.Dispose();
            sp = null;
        }







        public static void resetMotor()
        {
            Connection.SendCommandToCamera("servoreset", "");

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
           public static String CodeHopeWish(String Hex)
        {
            return ("f0"+(Hex.Length/2).ToString("X2")+Hex+CheckSumPelcod(Hex)+"ff").ToLower();
        }

        public static void Move(Double pan, Double tilt)
        {
            pan *= 500;
            tilt *= 500;

            Connection.SendCommandToCamera("a vel " + pan, "");
            Connection.SendCommandToCamera("e vel " + tilt, "");

        }
        public static void Position(Double pan, Double tilt)
        {
            Connection.SendCommandToCamera("a pos " + pan, "");
            Connection.SendCommandToCamera("e pos " + tilt, "");

        }
        public static void Tack(double min, double max)
        {
            Connection.SendCommandToCamera("a smin " + min, "");
            Connection.SendCommandToCamera("a smax " + max, "");

        }
        public static String CheckSumPelcod(String data)
        {
            int total = StringToByteArray(data).Sum(x => x);
            total %= 0x100;
            return total.ToString("X2");

        }
        public static void Syn()
        {

            Connection.SendCommandToCamera("e syn", "");
            Connection.SendCommandToCamera("a syn", "");
            Connection.SendCommandToCamera("a smin " + 0, "");
            Connection.SendCommandToCamera("a smax " + 0, ""); 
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
        }  public static String colorPluge(int value)
        {
            String dec = value.ToString("X2");
            String code = "55 AA 07 02 00 04 00 00 00 " + dec;
            String contrast = code + CheckSum(code.Replace("55 AA", "")) + "F0";
            return contrast;
        }
        public static void buadrate()
        {
            Connection.SendCommandToCamera("s2 mode 115200 8 1 n", "");
            Connection.SendCommandToCamera("s4 mode 115200 8 1 n", "");

        }
       
        public static string ZoomDigital(int zoom)
        {
            String code = "";
            switch (zoom)
            {
                //AA0C014002000000007F02FF017AEBAA
                case 0:
                    code = "AA 0D 00 2A 01 00 00 00 00 00 7F 02 FF 01 63 EB AA";
                    break;
                case 1:
                    code = "AA 0D 00 2A 01 00 6B 00 55 00 14 02 A9 01 62 EB AA";

                    break;
                case 2:
                    code = "AA 0D 00 2A 01 00 A0 00 80 00 DF 01 7F 01 62 EB AA";
                    break;
                case 3:
                    code = "AA 0D 00 2A 01 00 C0 00 9A 00 BF 01 65 01 62 EB AA";
                    break;
                case 4:
                    code = "AA 0D 00 2A 01 00 D5 00 AB 00 A9 01 54 01 61 EB AA";

                    break;
                case 5:
                    code = "AA 0D 00 2A 01 00 E5 00 B7 00 9A 01 48 01 62 EB AA";

                    break;
                case 6:
                    code = "AA 0D 00 2A 01 00 F0 00 C0 00 8F 01 3 F 01 62 EB AA";

                    break;

            }
            return code;

        }
        private static byte[] GetBytes(UartCmd cmd)
        {
            // Convert UartCmd to byte array
            return new byte[]
            {
            cmd.Code, cmd.Status, cmd.Reserved, cmd.Func,
            cmd.CntH, cmd.CntL, cmd.CrcH, cmd.CrcL
            };
        }
        public static String SendCommand(String Action)
        {
            UartCmd cmd = new UartCmd
            {
                Code = 0x6e,
                CntH = 0x00,
                CntL = 0x02,
                Func = 0x40,


            }; UartCmd cmd2 = new UartCmd
            {
                CntH2 = 0x00,
                CntL2 = 0x02,


            };
            var cmdBytes = GetBytes(cmd);
            var cmdBytes2 = GetBytes(cmd2);
            ushort crc = CrcCalculator.ComputeCrc(cmdBytes.Take(cmdBytes.Length - 2).ToArray());
            cmd.CrcL = (byte)(crc & 0xFF);
            cmd.CrcH = (byte)((crc >> 8) & 0xFF);

            byte[] buffer = new byte[512];
            buffer[0] = 0x00;
            buffer[1] = 0x00;
            crc = CrcCalculator.ComputeCrc(buffer.Take(2).ToArray());
            buffer[3] = (byte)(crc & 0xFF);
            buffer[2] = (byte)((crc >> 8) & 0xFF);
            var code = Combine(GetBytes(cmd), StringToByteArray(Action + CrcCalculator.ComputeCrc(Combine(GetBytes(cmd), StringToByteArray(Action))).ToString("X4")));


            //Console.WriteLine(BitConverter.ToString(code).Replace("-", ""));
            return BitConverter.ToString(code).Replace("-","");
        }
        public static byte[] Combine(byte[] first, byte[] second)
        {
            byte[] bytes = new byte[first.Length + second.Length];
            Buffer.BlockCopy(first, 0, bytes, 0, first.Length);
            Buffer.BlockCopy(second, 0, bytes, first.Length, second.Length);
            return bytes;
        }
    
        public static void ADL_Thermal(Enums.PtzCommand Code)
        {
            Connection.SendCommandToCamera("s2 mode 115200 8 1 n", "");

            switch (Code)
            {
                case Enums.PtzCommand.ZoomIn:
                    Connection.SendCommandToCamera("s2 data ", SendCommand("000e"));

                    break;
                case Enums.PtzCommand.ZoomOut:
                    Connection.SendCommandToCamera("s2 data ", SendCommand("000d"));

                    break;
             
                case Enums.PtzCommand.FocusIn:
                    Connection.SendCommandToCamera("s2 data ", SendCommand("0001"));
                    break;
                case Enums.PtzCommand.FocusOut:
                    Connection.SendCommandToCamera("s2 data ", SendCommand("0002"));

                    break;
                case Enums.PtzCommand.AutoFocus:
                    Connection.SendCommandToCamera("s2 data ", SendCommand("0006"));
                    break;



                case Enums.PtzCommand.StopAutoFocus:
                    Connection.SendCommandToCamera("s2 data ", SendCommand("0000"));

                    break;
            
                case Enums.PtzCommand.Stop:
                    Connection.SendCommandToCamera("s2 data ", SendCommand("0000"));
                    Connection.SendCommandToCamera("s2 data ", SendCommand("000f"));

                    break;
             
            
           
            }


        }  public static void IRay(Enums.PtzCommand Code)
        {
            Connection.SendCommandToCamera("s2 mode 115200 8 1 n", "");

            switch (Code)
            {
                case Enums.PtzCommand.ZoomIn:
                    Connection.SendCommandToCamera("s2 data ", "AA 06 08 31 01 02 00 EC EB AA");

                    break;
                case Enums.PtzCommand.ZoomOut:
                    Connection.SendCommandToCamera("s2 data ", "AA 06 08 31 01 01 00 EB EB AA");

                    break;
                case Enums.PtzCommand.Defalut_Setting:
                    Connection.SendCommandToCamera("s2 data ", "AA 04 00 12 02 C2 EB AA");

                    break;
                case Enums.PtzCommand.FocusIn:
                    Connection.SendCommandToCamera("s2 data ", "AA 06 08 21 01 01 00 DB EB AA");
                    break;
                case Enums.PtzCommand.FocusOut:
                    Connection.SendCommandToCamera("s2 data ", "AA 06 08 21 01 02 00 DC EB AA");

                    break;
                case Enums.PtzCommand.AutoFocus:
                    Connection.SendCommandToCamera("s2 data ", "AA 05 08 2F 01 00 E7 EB AA");
                    Connection.SendCommandToCamera("s2 data ", "AA 05 08 04 01 01 BD EB AA");
                    break;



                case Enums.PtzCommand.StopAutoFocus:
                    Connection.SendCommandToCamera("s2 data ", "AA 05 08 04 01 00 Bc EB AA");

                    break;
            
                case Enums.PtzCommand.Stop:
                    Connection.SendCommandToCamera("s2 data ", "AA 05 08 22 01 00 DA EB AA");
                    Connection.SendCommandToCamera("s2 data ", "AA 05 08 32 01 00 EA EB AA");

                    break;
                case Enums.PtzCommand.Contrast:
                    Connection.SendCommandToCamera("s2 data ", contrastIray(ObjectWrite.contrast));
                    break;
                case Enums.PtzCommand.Brightness:
                    Connection.SendCommandToCamera("s2 data ", brightnessIRay(ObjectWrite.brightness));
                    break;
                case Enums.PtzCommand.SettingModeBrightAndContrast:
                    Connection.SendCommandToCamera("s2 data ", "AA 05 00 3A 01" + ObjectWrite.mode.ToString("X2") + CheckSumPelcod("AA 05 00 3A 01" + ObjectWrite.mode.ToString("X2")) + "EB AA");
                    break;
                case Enums.PtzCommand.Color:
                    Connection.SendCommandToCamera("s2 data ", "AA 05 00 2D 01 " + ObjectWrite.color.ToString("X2") + CheckSumPelcod("AA 05 00 2D 01 " + ObjectWrite.color.ToString("X2")) + " EB AA");
                    break;
                case Enums.PtzCommand.PowerON:
                    Connection.SendCommandToCamera("s2 data ", "AA 05 01 3D 02 01 f0 EB AA");

                    break;
                case Enums.PtzCommand.PowerOFF:
                    Connection.SendCommandToCamera("s2 data ", "AA 05 01 3D 02 00 EF EB AA");

                    break;
                case Enums.PtzCommand.FilterON:
                    Connection.SendCommandToCamera("s2 data ", "AA 05 00 31 01 01 E2 EB AA");

                    break;
                case Enums.PtzCommand.FilterOFF:
                    Connection.SendCommandToCamera("s2 data ", "AA 05 00 31 01 00 E1 EB AA");

                    break;
                case Enums.PtzCommand.Shutter:
                    Connection.SendCommandToCamera("s2 data ", "AA 05 00 16 01 00 C6 EB AA");

                    break;
                case Enums.PtzCommand.Background:
                    Connection.SendCommandToCamera("s2 data ", "AA 05 00 16 01 02 C8 EB AA");


                    break;
            
                case Enums.PtzCommand.ZoomDigital:
                    Connection.SendCommandToCamera("s2 data ", PTZ2.ZoomDigital(ObjectWrite.ZoomDigital));

                    break;
                case Enums.PtzCommand.DDE_Status:
                    Connection.SendCommandToCamera("s2 data ", "AA05011A02" + ObjectWrite.DDE_Status.ToString("X2") + CheckSumPelcod("AA05011A02" + ObjectWrite.DDE_Status.ToString("X2")) + " EB AA");
                    break;
                case Enums.PtzCommand.DDE:
                    Connection.SendCommandToCamera("s2 data ", "AA05011901" + ObjectWrite.DDE.ToString("X2") + CheckSumPelcod("AA05011901" + ObjectWrite.DDE.ToString("X2")) + " EB AA");
                    break;
                case Enums.PtzCommand.Algothim:
                    Connection.SendCommandToCamera("s2 data ", "AA 05 00 3A 01" + ObjectWrite.Algothim.ToString("X2") + CheckSumPelcod("AA 05 00 3A 01" + ObjectWrite.Algothim.ToString("X2")) + "EB AA");
                    break;
            }


        }
        public static void plug617(Enums.PtzCommand Code)
        {
            Console.WriteLine( Code);
            Connection.SendCommandToCamera("s2 mode 115200 8 1 n", "");
            Connection.SendCommandToCamera("s4 mode 115200 8 1 n", "");
            switch (Code)
            {
                case Enums.PtzCommand.ZoomIn:
                    Connection.SendCommandToCamera("s4 data ", "FF 03 00 40 00 00 43");
                    break;
                case Enums.PtzCommand.ZoomOut:
                    Connection.SendCommandToCamera("s4 data ", "FF 03 00 20 00 00 23");
                    break;
                case Enums.PtzCommand.FocusIn:
                    Connection.SendCommandToCamera("s4 data ", "FF 03 01 00 00 00 04");
                    break;
                case Enums.PtzCommand.FocusOut:
                    Connection.SendCommandToCamera("s4 data ", "FF 03 00 80 00 00 83");

                    break;
                case Enums.PtzCommand.AutoFocus:
                    Connection.SendCommandToCamera("s4 data ", "FF 03 00 07 00 42 4C");

                    Connection.SendCommandToCamera("s4 data ", "FF 03 07 00 A2 00 AC");

                    break;
                case Enums.PtzCommand.StopAutoFocus:
                    Connection.SendCommandToCamera("s4 data ", "FF 03 00 07 00 41 4B");

                    break;
                case Enums.PtzCommand.Stop:
                    Connection.SendCommandToCamera("s4 data ", "FF 03 00 00 00 00 03");
                    break;
                case Enums.PtzCommand.Contrast:
                    Connection.SendCommandToCamera("s2 data ", contrastPluge(ObjectWrite.contrast));
                    break;
                case Enums.PtzCommand.Brightness:
                    Connection.SendCommandToCamera("s2 data ", brightnessPluge(ObjectWrite.brightness));
                    break;

                case Enums.PtzCommand.Color:
                    Connection.SendCommandToCamera("s2 data ", colorPluge(ObjectWrite.color));

                    break;
            }


        }
        public static void Tokina(Enums.PtzCommand Code)
        {
            Connection.SendCommandToCamera("s1 mode 38400 8 1 n", "");

            switch (Code)
            {
                case Enums.PtzCommand.ZoomIn:

                    Connection.SendCommandToCameraTokina("s1 data ", "02 80 00 ff 02 03 12 03 02 03 ");
                    break;
                case Enums.PtzCommand.ZoomOut:
                  Connection.SendCommandToCameraTokina("s1 data ", "02 80 00 ff 02 03 12 03 01 03");
                    break;
                case Enums.PtzCommand.FocusIn:
                  Connection.SendCommandToCameraTokina("s1 data ", "02 80 00 ff 02 03 22 03 02 03");
                    break;
                case Enums.PtzCommand.FocusOut:
                  Connection.SendCommandToCameraTokina("s1 data ", "02 80 00 ff 02 03 22 03 01 03");

                    break;
                case Enums.PtzCommand.AutoFocus:
                  Connection.SendCommandToCameraTokina("s1 data ", "02 80 00 ff 01 03 28 01 03");

                  Connection.SendCommandToCameraTokina("s1 data ", "02 80 00 ff 01 03 28 02 03");
                    break;

                case Enums.PtzCommand.StopAutoFocus:
                  Connection.SendCommandToCameraTokina("s1 data ", "02 80 00 ff 00 03 29 03");

                    break;
                case Enums.PtzCommand.Stop:
                  Connection.SendCommandToCameraTokina("s1 data ", "02 80 00 ff 00 03 21 03");
                  Connection.SendCommandToCameraTokina("s1 data ", "02 80 00 ff 00 03 11 03");
                    break;


            }


        }
        public static void Fujinon(Enums.PtzCommand Code)
        {
            Connection.SendCommandToCamera("s1 mode 115200 8 1 n", "");

            switch (Code)
            {
                case Enums.PtzCommand.ZoomIn:

                    Connection.SendCommandToCamera("s1 data ", "ff 01 00 20 00 00 21");
                    break;
                case Enums.PtzCommand.ZoomOut:
                    Connection.SendCommandToCamera("s1 data ", "ff 01 00 40 00 00 41");

                    break;
                case Enums.PtzCommand.FocusIn:
                    Connection.SendCommandToCamera("s1 data ", "ff 01 00 80 00 00 81");

                    break;
                case Enums.PtzCommand.FocusOut:
                    Connection.SendCommandToCamera("s1 data ", "ff 01 01 00 00 00 02");


                    break;

                case Enums.PtzCommand.Stop:
                    Connection.SendCommandToCamera("s1 data ", "ff010000000001");

                    break;
                //default:
                //    //Connection.SendCommandToCamera("s1 data ", PTZ_DC.FujiSetting(Code)));
                //    //Thread.Sleep(100);
                //    break;

            }


        }

    }

}
