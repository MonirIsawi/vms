using System;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace iSpyApplication
{

    static class PTZ_DC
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

        public static void Move(Double pan, Double tilt)
        {

            float r = ((float)pan);
            float u = ((float)tilt);

            float f = 50f;
            u = u * -1;
            r = r * 1;
            String code2 = "";
            if (pan == 0 && tilt == 0)
            {
                code2 = "000205 000000 " + FloatToHex(r) + FloatToHex((float)u) + FloatToHex((float)f) + "00";
            }
            else
            {
                code2 = "000205 ffffff" + FloatToHex(r) + FloatToHex((float)u) + FloatToHex((float)f) + "00";

            }

            Connection_DC.PTZ_TX.Send(code(code2.Replace(" ", "")));

        }

        public static String length(String len)
        {
            String s = StringToByteArray(len).Length.ToString("X4");
            return s.Substring(2, 2) + s.Substring(0, 2);
        }
        static UInt32 crc;
        static string LittleEndian(Int32 num)
        {
            int number = Convert.ToInt32(num);
            byte[] bytes = BitConverter.GetBytes(number);
            string retval = "";
            foreach (byte b in bytes)
                retval += b.ToString("X2");
            return retval;
        }
        public static byte[] code(params String[] code)
        {
            String len = "";
            foreach (String s2 in code)
            {
                len += s2;
            }
            int cad = Properties.Settings.Default.CAD;
            String s = "aa55 0000" + length(len) + "39 00 00 00" + LittleEndian(cad);
            foreach (String s2 in code)
            {
                s += s2;
            }
            crc = CRC32_Calculate(StringToByteArray(s));
            byte[] s3 = StringToByteArray(crc.ToString("X8"));
            return StringToByteArray(s + ByteArrayToString(s3.Reverse().ToArray()));
        }
        public static string FloatToHex(float val)
        {
            var bytes = BitConverter.GetBytes(val);
            return BitConverter.ToString(bytes.Reverse().ToArray()).Replace("-", string.Empty);
        }
        public static string FloatToHexPos(float val)
        {
            var bytes = BitConverter.GetBytes(val);
            return BitConverter.ToString(bytes).Replace("-", string.Empty);
        }
        public static string ByteArrayToString(byte[] ba)
        {
            return BitConverter.ToString(ba).Replace("-", "");
        }
        private static UInt32 CRC32_Calculate(byte[] data)
        {
            UInt32 crc = 0xFFFFFFFF;
            UInt16 i;
            uint j;
            for (i = 0; i < data.Length; i++)
            {
                crc ^= (UInt32)(data[i]);
                for (j = 0; j < 4; j++)
                {
                    crc = (crc << 8) ^ (crc32_table[(crc >> 24) & 0xFF]);
                }
            }
            return crc;

        }
        static UInt32[] crc32_table =
{
0x00000000, 0x04C11DB7, 0x09823B6E, 0x0D4326D9, 0x130476DC, 0x17C56B6B, 0x1A864DB2, 0x1E475005,
0x2608EDB8, 0x22C9F00F, 0x2F8AD6D6, 0x2B4BCB61, 0x350C9B64, 0x31CD86D3, 0x3C8EA00A, 0x384FBDBD,
0x4C11DB70, 0x48D0C6C7, 0x4593E01E, 0x4152FDA9, 0x5F15ADAC, 0x5BD4B01B, 0x569796C2, 0x52568B75,
0x6A1936C8, 0x6ED82B7F, 0x639B0DA6, 0x675A1011, 0x791D4014, 0x7DDC5DA3, 0x709F7B7A, 0x745E66CD,
0x9823B6E0, 0x9CE2AB57, 0x91A18D8E, 0x95609039, 0x8B27C03C, 0x8FE6DD8B, 0x82A5FB52, 0x8664E6E5,
0xBE2B5B58, 0xBAEA46EF, 0xB7A96036, 0xB3687D81, 0xAD2F2D84, 0xA9EE3033, 0xA4AD16EA, 0xA06C0B5D,
0xD4326D90, 0xD0F37027, 0xDDB056FE, 0xD9714B49, 0xC7361B4C, 0xC3F706FB, 0xCEB42022, 0xCA753D95,
0xF23A8028, 0xF6FB9D9F, 0xFBB8BB46, 0xFF79A6F1, 0xE13EF6F4, 0xE5FFEB43, 0xE8BCCD9A, 0xEC7DD02D,
0x34867077, 0x30476DC0, 0x3D044B19, 0x39C556AE, 0x278206AB, 0x23431B1C, 0x2E003DC5, 0x2AC12072,
0x128E9DCF, 0x164F8078, 0x1B0CA6A1, 0x1FCDBB16, 0x018AEB13, 0x054BF6A4, 0x0808D07D, 0x0CC9CDCA,
0x7897AB07, 0x7C56B6B0, 0x71159069, 0x75D48DDE, 0x6B93DDDB, 0x6F52C06C, 0x6211E6B5, 0x66D0FB02,
0x5E9F46BF, 0x5A5E5B08, 0x571D7DD1, 0x53DC6066, 0x4D9B3063, 0x495A2DD4, 0x44190B0D, 0x40D816BA,
0xACA5C697, 0xA864DB20, 0xA527FDF9, 0xA1E6E04E, 0xBFA1B04B, 0xBB60ADFC, 0xB6238B25, 0xB2E29692,
0x8AAD2B2F, 0x8E6C3698, 0x832F1041, 0x87EE0DF6, 0x99A95DF3, 0x9D684044, 0x902B669D, 0x94EA7B2A,
0xE0B41DE7, 0xE4750050, 0xE9362689, 0xEDF73B3E, 0xF3B06B3B, 0xF771768C, 0xFA325055, 0xFEF34DE2,
0xC6BCF05F, 0xC27DEDE8, 0xCF3ECB31, 0xCBFFD686, 0xD5B88683, 0xD1799B34, 0xDC3ABDED, 0xD8FBA05A,
0x690CE0EE, 0x6DCDFD59, 0x608EDB80, 0x644FC637, 0x7A089632, 0x7EC98B85, 0x738AAD5C, 0x774BB0EB,
0x4F040D56, 0x4BC510E1, 0x46863638, 0x42472B8F, 0x5C007B8A, 0x58C1663D, 0x558240E4, 0x51435D53,
0x251D3B9E, 0x21DC2629, 0x2C9F00F0, 0x285E1D47, 0x36194D42, 0x32D850F5, 0x3F9B762C, 0x3B5A6B9B,
0x0315D626, 0x07D4CB91, 0x0A97ED48, 0x0E56F0FF, 0x1011A0FA, 0x14D0BD4D, 0x19939B94, 0x1D528623,
0xF12F560E, 0xF5EE4BB9, 0xF8AD6D60, 0xFC6C70D7, 0xE22B20D2, 0xE6EA3D65, 0xEBA91BBC, 0xEF68060B,
0xD727BBB6, 0xD3E6A601, 0xDEA580D8, 0xDA649D6F, 0xC423CD6A, 0xC0E2D0DD, 0xCDA1F604, 0xC960EBB3,
0xBD3E8D7E, 0xB9FF90C9, 0xB4BCB610, 0xB07DABA7, 0xAE3AFBA2, 0xAAFBE615, 0xA7B8C0CC, 0xA379DD7B,
0x9B3660C6, 0x9FF77D71, 0x92B45BA8, 0x9675461F, 0x8832161A, 0x8CF30BAD, 0x81B02D74, 0x857130C3,
0x5D8A9099, 0x594B8D2E, 0x5408ABF7, 0x50C9B640, 0x4E8EE645, 0x4A4FFBF2, 0x470CDD2B, 0x43CDC09C,
0x7B827D21, 0x7F436096, 0x7200464F, 0x76C15BF8, 0x68860BFD, 0x6C47164A, 0x61043093, 0x65C52D24,
0x119B4BE9, 0x155A565E, 0x18197087, 0x1CD86D30, 0x029F3D35, 0x065E2082, 0x0B1D065B, 0x0FDC1BEC,
0x3793A651, 0x3352BBE6, 0x3E119D3F, 0x3AD08088, 0x2497D08D, 0x2056CD3A, 0x2D15EBE3, 0x29D4F654,
0xC5A92679, 0xC1683BCE, 0xCC2B1D17, 0xC8EA00A0, 0xD6AD50A5, 0xD26C4D12, 0xDF2F6BCB, 0xDBEE767C,
0xE3A1CBC1, 0xE760D676, 0xEA23F0AF, 0xEEE2ED18, 0xF0A5BD1D, 0xF464A0AA, 0xF9278673, 0xFDE69BC4,
0x89B8FD09, 0x8D79E0BE, 0x803AC667, 0x84FBDBD0, 0x9ABC8BD5, 0x9E7D9662, 0x933EB0BB, 0x97FFAD0C,
0xAFB010B1, 0xAB710D06, 0xA6322BDF, 0xA2F33668, 0xBCB4666D, 0xB8757BDA, 0xB5365D03, 0xB1F740B4
};
        public static void Position(Double pan, Double tilt)
        {
            float u = 75f;
            float r = 75f;

            float f = 50f;
            float f2 = 50f;
            u = u * 10;
            r = r * 10;
            String code2 = "000505 0000 " + FloatToHexPos((float)pan) + FloatToHexPos((float)tilt) + FloatToHexPos(r) + FloatToHexPos((float)u) + FloatToHexPos((float)f) + FloatToHexPos((float)f2);

            Connection_DC.PTZ_TX.Send(code(code2.Replace(" ", "")));

        }
        public static void Tack(double min, double max)
        {

            float u = 0f;
            float r = 0f;

            u = u * 10;
            r = r * 10;
            min = min - 360;
            //double a = 0;
            //if (Connection_DC.Stat.north > 180) a = Connection_DC.Stat.north - 360;
            //if (Connection_DC.Stat.north < 180) a = Connection_DC.Stat.north;
            //min = min + a;
            String code2 = "003205 0000000000000000 " + FloatToHexPos((float)min) + FloatToHexPos((float)max) + FloatToHexPos(-35) + FloatToHexPos(35);
            Thread.Sleep(100);
            Connection_DC.PTZ_TX.Send(code(code2.Replace(" ", "")));

        }
        public static String CheckSumPelcod(String data)
        {
            int total = StringToByteArray(data).Sum(x => x);
            total %= 0x100;
            return total.ToString("X2");

        }
        public static void Syn()
        {

            String code2 = "000005 03";
                               
            Connection_DC.PTZ_TX.Send(code(code2.Replace(" ", "")));
        }
        public static void NoSyn()
        {
        
            String code2 = "0001 05";
                               
            Connection_DC.PTZ_TX.Send(code(code2.Replace(" ", "")));
        }
        public static void SynFuji()
        {


            if (Connection_DC.DAY_485_TX.Available > 0)
            {

                Connection_DC.DAY_485_TX.Send(StringToByteArray("ff 01 07 77 00 00 7f"));
                long Cam_Date1 = long.Parse(Connection_DC.Receive(Connection_DC.DAY_485_TX).Substring(8, 4), System.Globalization.NumberStyles.HexNumber);
                long PC_Y = long.Parse(DateTime.Now.ToString("yyyy"));
                long PC_M = long.Parse(DateTime.Now.ToString("MM"));
                long PC_D = long.Parse(DateTime.Now.ToString("dd"));
                long PC_H = long.Parse(string.Format("{0:HH}", DateTime.Now));
                long PC_m = long.Parse(string.Format("{0:mm}", DateTime.Now));
                long PC_S = long.Parse(string.Format("{0:ss}", DateTime.Now));
                String codeY = "01 06 77" + PC_Y.ToString("X4");
                String code_M_D = "01 04 77" + PC_M.ToString("X2") + PC_D.ToString("X2");
                String code_H_m = "01 02 77" + PC_H.ToString("X2") + PC_m.ToString("X2");
                String codeS = "01 00 77 00" + PC_S.ToString("X2");
                if (Cam_Date1 != PC_Y)
                {
                    Connection_DC.DAY_485_TX.Send(StringToByteArray("ff" + codeY + CheckSumPelcod(codeY)));
                    Connection_DC.DAY_485_TX.Send(StringToByteArray("ff" + code_M_D + CheckSumPelcod(code_M_D)));
                    Connection_DC.DAY_485_TX.Send(StringToByteArray("ff" + code_H_m + CheckSumPelcod(code_H_m)));
                    Connection_DC.DAY_485_TX.Send(StringToByteArray("ff" + codeS + CheckSumPelcod(codeS)));
                }

            }


        }
        public static void FactoryFuji(Button btnSetTime)
        {


            if (!Connection_DC.Condition())
                return;

            Connection_DC.DAY_485_TX.Send(StringToByteArray("ff 07 f0 6f 00 01 67"));

            if (Connection_DC.DAY_485_TX.Available > 0)
            {


                Thread.Sleep(1000);
                btnSetTime.Invoke((MethodInvoker)delegate ()
                {
                    btnSetTime.Text = "7";

                });
                Connection_DC.DAY_485_TX.Send(StringToByteArray("ff 07 f0 83 00 01 7b"));


                Thread.Sleep(5000);
                btnSetTime.Invoke((MethodInvoker)delegate ()
                {
                    btnSetTime.Text = "6";

                });
                Connection_DC.DAY_485_TX.Send(StringToByteArray("ff 07 f0 ab 00 01 a3"));


                Thread.Sleep(1000);
                btnSetTime.Invoke((MethodInvoker)delegate ()
                {
                    btnSetTime.Text = "5";

                });
            }

            Connection_DC.DAY_485_TX.Send(StringToByteArray("ff 01 f0 ab 00 01 9d"));


            if (Connection_DC.DAY_485_TX.Available > 0)
            {

                Thread.Sleep(5000);
                btnSetTime.Invoke((MethodInvoker)delegate ()
                {
                    btnSetTime.Text = "4";

                });
                Connection_DC.DAY_485_TX.Send(StringToByteArray("ff 01 f0 4d 00 00 3e"));
                if (Connection_DC.DAY_485_TX.Available > 0)

                    Thread.Sleep(1000);
                btnSetTime.Invoke((MethodInvoker)delegate ()
                {
                    btnSetTime.Text = "3";

                });

                Connection_DC.DAY_485_TX.Send(StringToByteArray("ff 01 07 77 00 00 7f"));
                long PC_Y = long.Parse(DateTime.Now.ToString("yyyy"));
                long PC_M = long.Parse(DateTime.Now.ToString("MM"));
                long PC_D = long.Parse(DateTime.Now.ToString("dd"));
                long PC_H = long.Parse(string.Format("{0:HH}", DateTime.Now));
                long PC_m = long.Parse(string.Format("{0:mm}", DateTime.Now));
                long PC_S = long.Parse(string.Format("{0:ss}", DateTime.Now));
                String codeY = "01 06 77" + PC_Y.ToString("X4");
                String code_M_D = "01 04 77" + PC_M.ToString("X2") + PC_D.ToString("X2");
                String code_H_m = "01 02 77" + PC_H.ToString("X2") + PC_m.ToString("X2");
                String codeS = "01 00 77 00" + PC_S.ToString("X2");
                {
                    if (Connection_DC.DAY_485_TX.Available > 0)

                        Thread.Sleep(1000);

                    Connection_DC.DAY_485_TX.Send(StringToByteArray("ff" + codeY + CheckSumPelcod(codeY)));
                    if (Connection_DC.DAY_485_TX.Available > 0)

                        Thread.Sleep(1000);

                    Connection_DC.DAY_485_TX.Send(StringToByteArray("ff" + code_M_D + CheckSumPelcod(code_M_D)));
                    if (Connection_DC.DAY_485_TX.Available > 0)

                        Thread.Sleep(1000);
                    btnSetTime.Invoke((MethodInvoker)delegate ()
                    {
                        btnSetTime.Text = "2";

                    });
                    Connection_DC.DAY_485_TX.Send(StringToByteArray("ff" + code_H_m + CheckSumPelcod(code_H_m)));
                    if (Connection_DC.DAY_485_TX.Available > 0)

                        Thread.Sleep(1000);
                    btnSetTime.Invoke((MethodInvoker)delegate ()
                    {
                        btnSetTime.Text = "1";

                    });
                    Connection_DC.DAY_485_TX.Send(StringToByteArray("ff" + codeS + CheckSumPelcod(codeS)));
                }
                if (Connection_DC.DAY_485_TX.Available > 0)

                    Thread.Sleep(1000);

                btnSetTime.Invoke((MethodInvoker)delegate ()
                {
                    btnSetTime.Text = "Set Time";

                });
            }

            //else
            //    btnSetTime.Invoke((MethodInvoker)delegate ()
            //    {
            //        btnSetTime.Text = "error";

            //    });
        }
        public static String brightnessIRay(int value)
        {
            String dec = value.ToString("X4");
            String code = "AA 06 00 3C 01" + dec.Substring(2, 2) + dec.Substring(0, 2);
            String brightness = code + CheckSumPelcod(code) + "  EB AA";
            return brightness;
        }
        public static String brightnessFuji(int value)
        {
            String dec = value.ToString("X2");
            String code = "01 f0 eb 00" + dec;
            String brightness = "ff" + code + CheckSumPelcod(code);
            return brightness;
        }
        public static String FujiSetting(Enums.PtzCommand Code)
        {

            String dec = "";
            String code = "";
            String action = "";
            switch (Code)
            {
                case Enums.PtzCommand.Contrast:
                    dec = ObjectWrite.contrast.ToString("X2");

                    code = "01 f0 ed 00" + dec;

                    action = "ff" + code + CheckSumPelcod(code);

                    break;
                case Enums.PtzCommand.Brightness:
                    dec = ObjectWrite.brightness.ToString("X2");
                    code = "01 f0 eb 00" + dec;
                    action = "ff" + code + CheckSumPelcod(code);
                    break;
                case Enums.PtzCommand.Saturation:
                    dec = ObjectWrite.Saturation.ToString("X2");

                    code = "01 f0 2f 00" + dec;

                    action = "ff" + code + CheckSumPelcod(code);
                    break;
                case Enums.PtzCommand.Sharpness:
                    dec = ObjectWrite.Sharpness.ToString("X2");

                    code = "01 f0 f1 00" + dec;

                    action = "ff" + code + CheckSumPelcod(code);
                    break;
                case Enums.PtzCommand.DHH:
                    dec = ObjectWrite.DHH.ToString("X2");

                    code = "01 f0 27 00" + dec;

                    action = "ff" + code + CheckSumPelcod(code);
                    break;
                case Enums.PtzCommand.Defogging:
                    dec = ObjectWrite.Defogging.ToString("X2");

                    code = "01 f0 29 00" + dec;

                    action = "ff" + code + CheckSumPelcod(code);
                    break;
                case Enums.PtzCommand.WideDR:
                    dec = ObjectWrite.WideDR.ToString("X2");

                    code = "01 f0 23 00" + dec;

                    action = "ff" + code + CheckSumPelcod(code);
                    break;
                case Enums.PtzCommand.ZoomDigitalOn:
                    code = "01 f0 37 00 01";

                    action = "ff" + code + CheckSumPelcod(code);
                    break;
                case Enums.PtzCommand.ZoomDigitalOff:
                    code = "01 f0 37 00 02";

                    action = "ff" + code + CheckSumPelcod(code);
                    break;
                case Enums.PtzCommand.ZoomDigital:
                    dec = ObjectWrite.ZoomDigital.ToString("X2");

                    code = "01 f1 21 00 " + dec;

                    action = "ff" + code + CheckSumPelcod(code);
                    break;
                case Enums.PtzCommand.NR:
                    dec = ObjectWrite.NR.ToString("X2");

                    code = "01 f0 39 00" + dec;

                    action = "ff" + code + CheckSumPelcod(code);
                    break;
                case Enums.PtzCommand.ColorTemp:
                    dec = ObjectWrite.ColorTemp.ToString("X2");

                    code = "01 f0 33 00" + dec;

                    action = "ff" + code + CheckSumPelcod(code);
                    break;
                case Enums.PtzCommand.WhiteBal:
                    dec = (ObjectWrite.whitebal + 1).ToString("X2");

                    code = "01 f0 35 00" + dec;

                    action = "ff" + code + CheckSumPelcod(code);
                    break;
                case Enums.PtzCommand.DayNightMode:
                    dec = (ObjectWrite.DayNightMode).ToString("X2");

                    code = "01 f0 0f 00" + dec;

                    action = "ff" + code + CheckSumPelcod(code);
                    break;
                case Enums.PtzCommand.OIS:
                    dec = (ObjectWrite.OIS + 1).ToString("X2");

                    code = "01 f0 13 00" + dec;

                    action = "ff" + code + CheckSumPelcod(code);
                    break;
                case Enums.PtzCommand.ISO:
                    dec = (ObjectWrite.ISO + 1).ToString("X2");

                    code = "01 00 99 00" + dec;

                    action = "ff" + code + CheckSumPelcod(code);
                    break;
                case Enums.PtzCommand.AGC:
                    dec = (ObjectWrite.AGC).ToString("X2");

                    code = "01 00 2f 00" + dec;

                    action = "ff" + code + CheckSumPelcod(code);
                    break;
                case Enums.PtzCommand.FilterDay:
                    dec = (ObjectWrite.FilterDay).ToString("X2");

                    code = "01 f1 0d 00" + dec;

                    action = "ff" + code + CheckSumPelcod(code);
                    break;

                case Enums.PtzCommand.FilterNight:
                    dec = (ObjectWrite.FilterNight).ToString("X2");

                    code = "01 f1 0f 00" + dec;

                    action = "ff" + code + CheckSumPelcod(code);
                    break;

            }
            return action;
        }
        public static String brightnessPluge(int value)
        {
            String dec = value.ToString("X2");
            String code = "55 AA 07 02 02 0a 00 00 00 " + dec;
            String brightness = code + CheckSum(code.Replace("55 AA", ""));
            return brightness + "F0";
        }
        public static String contrastFuji(int value)
        {
            String dec = value.ToString("X2");
            String code = "01 f0 ed 00" + dec;
            String contrast = "ff" + code + CheckSumPelcod(code);
            return contrast;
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
        public static string ZoomDigital(int zoom)
        {
            String code = "";
            //switch (zoom)
            //{
            //    case 0:
            //        code = "AA0C014002000000007F02FF017AEBAA";
            //        break;
            //    case 1:
            //        code = "AA 0C 0140026B0055001402A90179EBAA";

            //        break;
            //    case 2:
            //        code = "AA 0C 014002A0008000DF 017F0179EBAA";
            //        break;
            //    case 3:
            //        code = "AA 0C 014002C0009A00BF01650179EBAA";
            //        break;
            //    case 4:
            //        code = "AA 0C 014002D500AB00A901540178EBAA";

            //        break;
            //    case 5:
            //        code = "AA 0C 014002E500B7009A01480179EBAA";

            //        break;
            //    case 6:
            //        code = "AA 0C 014002F000C0008F013F 0179EBAA";

            //        break;

            //}
            return code;

        }
        public static void IRay(Enums.PtzCommand Code)
        {

            switch (Code)
            {
                case Enums.PtzCommand.ZoomIn:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 06 08 31 01 02 00 EC EB AA"));

                    break;
                case Enums.PtzCommand.ZoomOut:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 06 08 31 01 01 00 EB EB AA"));

                    break;
                case Enums.PtzCommand.FocusIn:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 06 08 21 01 01 00 DB EB AA"));
                    break;
                case Enums.PtzCommand.FocusOut:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 06 08 21 01 02 00 DC EB AA"));

                    break;
                case Enums.PtzCommand.AutoFocus:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 05 08 2F 01 00 E7 EB AA"));
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 05 08 04 01 01 BD EB AA"));
                    break;
                case Enums.PtzCommand.StopAutoFocus:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 05 08 04 01 00 Bc EB AA"));
                    break;
                case Enums.PtzCommand.Stop:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 05 08 22 01 00 DA EB AA"));
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 05 08 32 01 00 EA EB AA"));
                    break;
                case Enums.PtzCommand.Contrast:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray(contrastIray(ObjectWrite.contrast)));
                    break;
                case Enums.PtzCommand.Brightness:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray(brightnessIRay(ObjectWrite.brightness)));
                    break;
                case Enums.PtzCommand.Algothim:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 05 00 3A 01" + ObjectWrite.Algothim.ToString("X2") + CheckSumPelcod("AA 05 00 3A 01" + ObjectWrite.Algothim.ToString("X2")) + "EB AA"));
                    break;
                case Enums.PtzCommand.Color:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 05 00 2D 01 " + ObjectWrite.color.ToString("X2") + CheckSumPelcod("AA 05 00 2D 01 " + ObjectWrite.color.ToString("X2")) + " EB AA"));
                    break;
                case Enums.PtzCommand.PowerON:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 05 01 3D 02 01 f0 EB AA"));

                    break;
                case Enums.PtzCommand.PowerOFF:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 05 01 3D 02 00 EF EB AA"));

                    break;
                case Enums.PtzCommand.FilterON:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 05 00 31 01 01 E2 EB AA"));

                    break;
                case Enums.PtzCommand.FilterOFF:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 05 00 31 01 00 E1 EB AA"));

                    break;
                case Enums.PtzCommand.Shutter:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 05 00 16 01 00 C6 EB AA"));

                    break;
                case Enums.PtzCommand.Background:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA 05 00 16 01 02 C8 EB AA"));


                    break;
                case Enums.PtzCommand.ZoomDigital:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray(ZoomDigital(ObjectWrite.ZoomDigital)));

                    break;
                case Enums.PtzCommand.DDE_Status:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA05011A02" + ObjectWrite.DDE_Status.ToString("X2") + CheckSumPelcod("AA05011A02" + ObjectWrite.DDE_Status.ToString("X2")) + " EB AA"));
                    break;
                case Enums.PtzCommand.DDE:
                    Connection_DC.THERMAL_TX.Send(StringToByteArray("AA05011901" + ObjectWrite.DDE.ToString("X2") + CheckSumPelcod("AA05011901" + ObjectWrite.DDE.ToString("X2")) + " EB AA"));
                    break;

            }


        }
     
        private static void Fujinon(Enums.PtzCommand Code)
        {
            String code_485 = "";
            String code_232 = "";
            switch (Code)
            {
                case Enums.PtzCommand.ZoomIn:   code_485 = "ff 01 00 20 00 00 21"; break;
                case Enums.PtzCommand.ZoomOut:  code_485 = "ff 01 00 40 00 00 41"; break;
                case Enums.PtzCommand.FocusIn:  code_485 = "ff 01 00 80 00 00 81"; break;
                case Enums.PtzCommand.FocusOut: code_485 = "ff 01 01 00 00 00 02"; break;
                case Enums.PtzCommand.Stop:     code_485 = "ff 01 00 00 00 00 01"; break;
                case Enums.PtzCommand.PowerON:  code_232 = "ff 01 00 09 00 01 0b"; break;
                case Enums.PtzCommand.PowerOFF: code_232 = "ff 01 00 0b 00 01 0d"; break;

                default:
                    Connection_DC.DAY_485_TX.Send(StringToByteArray(FujiSetting(Code)));
                    Thread.Sleep(100);
                    break;
            }
            if (code_485 != "") Connection_DC.DAY_485_TX.Send(StringToByteArray(code_485));
            if (code_232 != "") Connection_DC.DAY_232_TX.Send(StringToByteArray(code_232));

        }
        private static void ADL_DAY(Enums.PtzCommand Code)
        {
            String code_485 = "";
            String code_232 = "";

            switch (Code)
            {
                case Enums.PtzCommand.ZoomIn:   code_485 = "ff 01 00 20 00 00 21";  break;
                case Enums.PtzCommand.ZoomOut:  code_485 = "ff 01 00 40 00 00 41";  break;
                case Enums.PtzCommand.FocusIn:  code_485 = "ff 01 00 80 00 00 81";  break;
                case Enums.PtzCommand.FocusOut: code_485 = "ff 01 01 00 00 00 02";  break;
                case Enums.PtzCommand.Stop:     code_485 = "ff 01 00 00 00 00 01";  break;
                case Enums.PtzCommand.PowerON:  code_232 = "ff 01 00 09 00 01 0b";  break;
                case Enums.PtzCommand.PowerOFF: code_232 = "ff 01 00 0b 00 01 0d";  break;      
            }

       if(code_485!="")   Connection_DC.DAY_485_TX.Send(StringToByteArray(code_485));
       if(code_232 != "") Connection_DC.DAY_232_TX.Send(StringToByteArray(code_232));
            

        }
        public static void Hopewish(Enums.PtzCommand Code)
        {

            string commandString = string.Empty;

            switch (Code)
            {
                case Enums.PtzCommand.ZoomIn:
                    commandString = "261100";
                    break;
                case Enums.PtzCommand.ZoomOut:
                    commandString = "26110f";
                    break;
                case Enums.PtzCommand.FocusIn:
                    commandString = "260100";
                    break;
                case Enums.PtzCommand.FocusOut:
                    commandString = "26010f";
                    break;
                case Enums.PtzCommand.AutoFocus:
                    commandString = "26c27903";
                    break;
                case Enums.PtzCommand.StopAutoFocus:
                    commandString = "26c27902";
                    break;
                case Enums.PtzCommand.Stop:
                    commandString = "2610";
                    break;
                case Enums.PtzCommand.Color:
                    commandString = $"2632{ObjectWrite.color:X2}";
                    break;   
                case Enums.PtzCommand.Algothim:
                    commandString = $"2682{ObjectWrite.Algothim:X2}";
                    break;
                case Enums.PtzCommand.Brightness:
                    commandString = $"260a{ObjectWrite.brightness:X2}";
                    break;
                case Enums.PtzCommand.Contrast:
                    commandString = $"2609{ObjectWrite.contrast:X2}";
                    break;  
                case Enums.PtzCommand.ZoomDigital:
                    commandString = $"2682{(ObjectWrite.ZoomDigital ):X2}";
                    break;   
                case Enums.PtzCommand.FilterON:
                    commandString = $"260f0f";
                    break; 
                case Enums.PtzCommand.FilterOFF:
                    commandString = $"260f00";
                    break;
            }

            if (!string.IsNullOrEmpty(commandString))
            {
                Console.WriteLine(PTZ2.CodeHopeWish(commandString));
            Connection_DC.THERMAL_TX.Send(StringToByteArray(PTZ2.CodeHopeWish(commandString)));
            }


        }
        public static void PTZCamera(Enums.PtzCommand Action)
        {
         string   lens = ObjectWrite.selectCamera.Camobject.lenstype;
          int  ptz = ObjectWrite.selectCamera.Camobject.ptz;

            if (ptz.Equals(-9))
            {
                if (lens.Equals("IRay")) IRay(Action);
                if (lens.Equals("Fujinon")) Fujinon(Action);
                if (lens.Equals("ADL_Day")) ADL_DAY(Action);
                
                if (lens.Equals("HopeWish")) Hopewish(Action);

            }
            if (ptz.Equals(-7))
            {
                if (lens.Equals("IRay")) PTZ2.IRay(Action);
                if (lens.Equals("Fujinon")) PTZ2.Fujinon(Action);
                if (lens.Equals("Tokina")) PTZ2.Tokina(Action);
                if (lens.Equals("plug617")) PTZ2.plug617(Action);
                if (lens.Equals("ADL_Thermal")) PTZ2.ADL_Thermal(Action);

            }
        }
        public static void PTZControl( Double pan, Double tilt, Double  speed)
        {
            int ptz = ObjectWrite.selectCamera.Camobject.ptz;

            if (ptz == -7)
            {
                PTZ2.Move(pan * speed, tilt * speed);
            }
            else if (ptz == -9)
            {

                Move(pan * speed, tilt * speed);

            }
            else
            {
                PTZPelcoD.Move(pan * speed, tilt * speed);
            }
        }
    }

}
