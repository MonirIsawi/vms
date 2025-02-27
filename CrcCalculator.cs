using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iSpyApplication
{
    public class CrcCalculator
    {
    
        private const ushort Poly = 0x1021;
        private static readonly ushort[] CrcTable = new ushort[256];

        static CrcCalculator()
        {
            InitCrcccittTab();
        }

        private static void InitCrcccittTab()
        {
            for (int i = 0; i < 256; i++)
            {
                ushort crc = 0;
                ushort c = (ushort)(i << 8);

                for (int j = 0; j < 8; j++)
                {
                    if (((crc ^ c) & 0x8000) != 0)
                        crc = (ushort)((crc << 1) ^ Poly);
                    else
                        crc <<= 1;

                    c <<= 1;
                }

                CrcTable[i] = crc;
            }
        }

        public static ushort UpdateCrcCcitt(ushort crc, byte c)
        {
            ushort tmp = (ushort)((crc >> 8) ^ c);
            return (ushort)((crc << 8) ^ CrcTable[tmp]);
        }

        public static ushort ComputeCrc(byte[] data)
        {
            ushort crc = 0;

            foreach (byte b in data)
            {
                crc = UpdateCrcCcitt(crc, b);
                Console.WriteLine((crc).ToString("X4"));
            }
            return crc;
        }
    }
}
