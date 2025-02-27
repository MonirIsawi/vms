using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace iSpyApplication
{
    public static class Connection
    {
        #region Helper
        private const string SYNC_CODE = "3720612073796e20";
        private const string VOLUME_CODE = "6520766f6c20";
        private const string AZIMUTH_CODE = "612067657420";
        private const string ELEVATION_CODE = "652067657420";

        public static Socket client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        private static string mainResponse = "";
        private static ManualResetEvent sendDone = new ManualResetEvent(false);
        #endregion

        #region Connection Methods


        public static bool Condition()
        {
            return client!=null && client.Connected;
        }
        public static void CreateSocket()
        {

            IPAddress host = IPAddress.Parse("192.168.1.100");
            IPEndPoint hostep = new IPEndPoint(host, 10000);
           
            client = CreateUDPSocket(hostep);
          
        }
        private static Socket CreateUDPSocket(IPEndPoint endPoint)
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
            socket.Connect(endPoint);
            }
            catch (Exception ex){
                CloseSocket();
                DisplayConnectionError();
            }
            return socket;
        }

        public static void CloseSocket()
        {
            try
            {

                client?.Close();
             
                client =null;


            }
            catch (Exception e)
            {

                MessageBox.Show(e.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public static void DisplayConnectionError()
        {
            MessageBox.Show("No Connection", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        #endregion

        #region Data Sending Methods

        public static void SendData(Socket client, byte[] data)
        {
            if (client != null && client.Connected)
            {
                try
                {
                    client.BeginSend(data, 0, data.Length, 0, SendCallback, client);
                }
                catch
                {
                    DisconnectClient();
                }
            }
        }

        private static void SendCallback(IAsyncResult ar)
        {
            try
            {
                Socket clientSocket = (Socket)ar.AsyncState;
                clientSocket.EndSend(ar);
                sendDone.Set();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private static void DisconnectClient()
        {
            client.Shutdown(SocketShutdown.Both);
            client.Disconnect(true);
        }

        #endregion

        #region Command & Data Processing Methods

        public static void Synchronize()
        {
            if (!client.Connected)
            {
                client.Close();
                return;
            }

            SendSyncRequest();
            UpdateStatusFromResponse();
        }

        private static void SendSyncRequest()
        {
            string syncCommand = PTZ2.Code("e vol", "") +
                                 PTZ2.Code("e get", "") +
                                 PTZ2.Code("a get", "") +
                                 PTZ2.Code("a gsyn", "") +
                                 PTZ2.Code("e gsyn", "");

            SendData(client, PTZ2.StringToByteArray(syncCommand));
        }

        private static void UpdateStatusFromResponse()
        {
            if (mainResponse.Contains(SYNC_CODE))
                UpdateSyncStatus();

            if (mainResponse.Contains(VOLUME_CODE))
                UpdateVolumeStatus();

            if (mainResponse.Contains(AZIMUTH_CODE))
                UpdateAzimuthStatus();

            if (mainResponse.Contains(ELEVATION_CODE))
                UpdateElevationStatus();
        }

        private static void UpdateSyncStatus()
        {
            string syncStatus = ExtractDataFromResponse(SYNC_CODE);
            ObjectRead.agsyn = syncStatus.Trim().Equals("1") ? "Ok" : "No";
        }

        private static void UpdateVolumeStatus()
        {
            string volume = ExtractDataFromResponse(VOLUME_CODE);
            if (!string.IsNullOrEmpty(volume))
                ObjectRead.power = Convert.ToDouble(volume) * 30 / 255;
        }

        private static void UpdateAzimuthStatus()
        {
            string azimuth = ExtractDataFromResponse(AZIMUTH_CODE);
            if (!string.IsNullOrEmpty(azimuth))
                ObjectRead.azmith = Double.Parse(azimuth);
        }

        private static void UpdateElevationStatus()
        {
            string elevation = ExtractDataFromResponse(ELEVATION_CODE);
            if (!string.IsNullOrEmpty(elevation))
                ObjectRead.elevetion = Double.Parse(elevation);
        }

        #endregion

        #region Utility Methods

        private static string ExtractDataFromResponse(string code)
        {
            return HexToASCII(GetBetween(mainResponse, code, "0d0a")).Trim();
        }

        public static string GetBetween(string source, string start, string end)
        {
            int startIndex = source.IndexOf(start) + start.Length;
            int endIndex = source.IndexOf(end, startIndex);
            if (startIndex > 0 && endIndex > startIndex)
                return source.Substring(startIndex, endIndex - startIndex);

            return string.Empty;
        }

        private static string Receive(Socket clientSocket)
        {
            string receivedData = string.Empty;

            if (Condition())
            {
                byte[] buffer = new byte[256];
                clientSocket.Receive(buffer, 0, buffer.Length, 0);
                receivedData = BitConverter.ToString(buffer).Replace("-", "").ToLower();
            }

            return receivedData;
        }

        public static string HexToASCII(string hex)
        {
            if (hex.Length % 2 != 0)
                return string.Empty;

            StringBuilder ascii = new StringBuilder();

            for (int i = 0; i < hex.Length; i += 2)
            {
                string segment = hex.Substring(i, 2);
                char character = (char)Convert.ToInt32(segment, 16);
                ascii.Append(character);
            }

            return ascii.ToString();
        }
        public static void SendCommandToCamera(string codePrefix, string codeContent)
        {
            if (!client.Connected)
            {
                client.Close();
                return;
            }

            string command = PTZ2.Code(codePrefix, codeContent);
            Console.WriteLine(command);
            SendData(client, PTZ2.StringToByteArray(command));
        } 
        public static void SendCommandToCameraTokina(string codePrefix, string codeContent)
        {
            if (!client.Connected)
            {
                client.Close();
                return;
            }

            string command = PTZ2.CodeTokina(codePrefix, codeContent);
            SendData(client, PTZ2.StringToByteArray(command));
        }

        private static double ExtractValueFromResponse(string start, string end, int startIndex, int length)
        {
            string extractedData = GetBetween(mainResponse, start, end);
            if (extractedData.Length >= startIndex + length)
            {
                return Convert.ToDouble(long.Parse(extractedData.Substring(startIndex, length).Trim(), System.Globalization.NumberStyles.HexNumber));
            }
            return -1; // Or any default value indicating failure to extract
        }

        public static void TokinaAutoZoom()
        {
            SendCommandToCamera("s1 data ", "02 80 00 ff 00 03 75 03");
            ObjectRead.zoom = ExtractValueFromResponse("020024000ff0403750", "0d0a", 4, 1);
        }

        public static void FujinonAutoZoom()
        {
            SendCommandToCamera("s1 data ", "ff 01 00 83 00 00 84");
            ObjectRead.zoom = ExtractValueFromResponse("ff010083", "0d0a", 0, 1);
        }

        public static void IrayAutoZoom()
        {
            SendCommandToCamera("s2 data ", "AA 05 08 33 00 00 EA EB AA");
            ObjectRead.zoom = ExtractValueFromResponse("5506083333", "ebaa0d0a", 2, 4);
        }
        public static void plug617AutoZoom()
        {
            SendCommandToCamera("s4 data ", "FF 03 00 55 00 00 58");
            ObjectRead.zoom = ExtractValueFromResponse("ff01005d0", "0d0a", 1, 5);
           

        }

        internal static void Reciveing()
        {
          mainResponse=  Receive(client);
        }
        #endregion
    }
}
