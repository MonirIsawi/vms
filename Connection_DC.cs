using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace iSpyApplication
{
    public static class Connection_DC
    {

        #region Helper
        static String main = "";
      
        public static string GetBetween(string strSource, string strStart, string strEnd)
        {
            if (strSource.Contains(strStart) && strSource.Contains(strEnd))
            {
                int Start, End;
                Start = strSource.IndexOf(strStart, 0) + strStart.Length;
                End = strSource.IndexOf(strEnd, Start);
                if (End > 0 && Start > 0)
                    return strSource.Substring(Start, End - Start);
            }
            return "0";
        }
        static String autoSpeed = "";
        static float HexToFloat(string hexVal)
        {
            byte[] data = new byte[hexVal.Length / 2];
            for (int i = 0; i < data.Length; ++i)
            {
                data[i] = Convert.ToByte(hexVal.Substring(i * 2, 2), 16);
            }
            return BitConverter.ToSingle(data, 0);
        }
        #endregion
        #region PTZ Feedback
        public static void Sync(bool b)
        {
            {

                if (Condition())
                {

                    try
                    {


                      PTZ_SYNC_RX.Send(PTZ_DC.code("002105"));
                       
                        String str = Receive(PTZ_SYNC_RX);


                        if (str.Length > 260)
                        {
                            ObjectRead.azmith = HexToFloat(str.Substring(34, 8));
                            ObjectRead.elevetion = HexToFloat(str.Substring(58, 8));
                            ObjectRead.power = HexToFloat(str.Substring(260, 8));
                        }
                    }
                    catch (SocketException e) when (e.SocketErrorCode is SocketError.ConnectionAborted)
                    {
                    }
                }
                Thread.Sleep(500);
            }


        }
        public static void Init(Boolean b = true)

        {
            while (b)
            {




                if (!Condition())
                    return;

                        PTZ_INIT.Send(PTZ_DC.code("002005"));

                        String str2 = Receive(PTZ_INIT);

                        if (str2.Length > 1)
                        {
                            int sync = int.Parse(str2.Substring(70, 2), System.Globalization.NumberStyles.HexNumber);
                            if (sync == 14)
                            {
                                ObjectRead.agsyn = "Ok";
                                b = false;
                            }
                            else ObjectRead.agsyn = "No";
                        }
                    
                
            
                Thread.Sleep(500);
            }

        }
        #endregion
        #region Lens Feedback
        public static void FujinonAutoZoom()
        {
            if (true)
            {
                DAY_485_RX.Send(PTZ_DC.StringToByteArray("ff010083000084"));

                String main = Receive(DAY_485_RX);
                if (GetBetween((main), "ff010083", "0000000000000000000").Length == 6)
                {
                   ObjectRead.zoom = Convert.ToDouble(long.Parse(GetBetween((main), "ff010083", "00000000000").Substring(0, 1).Trim(), System.Globalization.NumberStyles.HexNumber));
                }
            }
        }
        public static void IrayAutoZoom(bool chk = true)
        {
            if (chk)
            {

                if (THERMAL_TX.Connected)
                {
                    autoSpeed = "AA 05 08 33 00 00 EA EB AA";

                    THERMAL_TX.Send(PTZ2.StringToByteArray(autoSpeed));

                    String str2 = Receive(THERMAL_TX);

                    if (GetBetween((str2), "5506083333", "ebaa").Length == 6)
                    {

                       ObjectRead.zoom = Convert.ToDouble(long.Parse(GetBetween((str2), "5506083333", "ebaa").Substring(2, 4).Trim(), System.Globalization.NumberStyles.HexNumber));
                    }
                }
                else
                {
                    THERMAL_TX.Close();
                }
            }

        }

        #endregion
        #region Receive Data
        public class StateObject
        {
            // Client socket.
            public Socket workSocket = null;
            // Size of receive buffer.
            public const int BufferSize = 256;
            // Receive buffer.
            public byte[] buffer = new byte[BufferSize];
            // Received data string.
            public StringBuilder sb = new StringBuilder();
        }
        public static string Receive(Socket client)

        {
            String s = "";
            if (client != null && client.Connected)
            {


                StateObject state = new StateObject();

                try
                {

                    if (client.Available > 0)
                    {

                        state.workSocket = client;
                        client.Receive(state.buffer, 0, StateObject.BufferSize, 0);

                        s = BitConverter.ToString((state.buffer)).Replace("-", "").ToLower();
                    }

                }
                catch (Exception e)
                {
                }
            }
            return s;
        }
        #endregion
        #region Connection
        // Create a TCP/IP socket.
        public static Socket PTZ_TX , THERMAL_TX, THERMAL_RX , DAY_485_TX, DAY_485_RX, PTZ_SYNC_RX , PTZ_INIT, LASER_TX , LASER_RX, DAY_232_TX = null;
  

        public static Boolean Condition()
        {
            return PTZ_TX != null && PTZ_TX.Connected;
        }
        public static void CreateSocket(String RS)
        {
          
            IPAddress host = IPAddress.Parse("10.10.10.105");
            IPAddress host2 = IPAddress.Parse("10.10.10.10");
            IPEndPoint hostep = new IPEndPoint(host, 3001);
            IPEndPoint endPointLaser = new IPEndPoint(host2, 3011);
            IPEndPoint RS_485 = new IPEndPoint(host, 3011);
            IPEndPoint RS_232 = new IPEndPoint(host, 3012);
            IPEndPoint hostepFuj = new IPEndPoint(host2, 3012);
            IPEndPoint hostepWiper = new IPEndPoint(host2, 3014);
            PTZ_TX = CreateUDPSocket(hostep);
            PTZ_SYNC_RX = CreateUDPSocket(hostep);
            PTZ_INIT = CreateUDPSocket(hostep);
        
            DAY_485_TX = CreateUDPSocket(hostepFuj);
            DAY_485_RX = CreateUDPSocket(hostepFuj);
            LASER_RX = CreateUDPSocket(endPointLaser);
            LASER_TX = CreateUDPSocket(endPointLaser);
            DAY_232_TX = CreateUDPSocket(hostepWiper);
           if( ObjectWrite.ThermalCamera.Camobject.lenstype.Equals("IRay"))
            {

            if (RS != null)
            {


                if (RS.Equals("RS_485"))
                {
                    THERMAL_TX = CreateUDPSocket(RS_485);
                    THERMAL_RX = CreateUDPSocket(RS_485);

                }
                if (RS.Equals("RS_232"))
                {
                    THERMAL_TX = CreateUDPSocket(RS_232);
                    THERMAL_RX = CreateUDPSocket(RS_232);

                }
            }
            }
            else
            {
                THERMAL_TX = CreateUDPSocket(RS_232);
                THERMAL_RX = CreateUDPSocket(RS_232);
            }
        }
        private static Socket CreateUDPSocket(IPEndPoint endPoint)
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            socket.Connect(endPoint);
            return socket;
        }
   
        public static void CloseSocket()
        {
            try
            {

                PTZ_TX?.Close();
                PTZ_SYNC_RX?.Close();
                PTZ_INIT?.Close();
                THERMAL_TX?.Close();
                THERMAL_RX?.Close();
                DAY_485_TX?.Close();
                DAY_485_RX?.Close();
                LASER_RX?.Close();
                LASER_TX?.Close();
                DAY_232_TX?.Close();
                
                PTZ_TX = PTZ_SYNC_RX = PTZ_INIT = DAY_485_TX = DAY_485_RX = THERMAL_TX = THERMAL_RX 
                    = LASER_RX = LASER_TX = DAY_232_TX = null;


            }
            catch (Exception e)
            {

                MessageBox.Show(e.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        #endregion


    }
}