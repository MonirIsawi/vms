using System;
using System.Text;
using System.Net.Sockets;
using System.Net;
using System.Threading;
using System.Text.RegularExpressions;
using System.Linq;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Net.NetworkInformation;

namespace iSpyApplication
{
    public static class ConnectionPelcoD
    {
        static bool SocketConnected(Socket s)
        {
            bool part1 = s.Poll(1000, SelectMode.SelectRead);
            bool part2 = (s.Available == 0);

            if (part1 && part2)
                return false;
            else
                return true;
        }
        public static void Send(Socket client, byte[] a)
        {
            try
            {
                client.BeginSend(a, 0, a.Length, 0,
                    new AsyncCallback(SendCallback), client);
            }
            catch (Exception ex)
            {
                //client.Shutdown(SocketShutdown.Both);
                //client.Disconnect(true);
            }


        }
        public static Socket client = null;
        public static Socket client2 = null;
        public static Socket client3 = null;

        public static Boolean condition(Socket socket)
        {
            return socket != null && socket.Connected;
        }
        public static void CreateSocket()
        {
            client = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            client2 = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            client3 = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        }
        public static void Connect1()
        {
            try
            {

                IPAddress host = IPAddress.Parse("192.168.1.64");
                IPAddress host2 = IPAddress.Parse("192.168.1.22");
                IPEndPoint hostep = new IPEndPoint(host, 2222);
                IPEndPoint iPEndPoint = new IPEndPoint(host2, 1111);
                EndPoint port = (EndPoint)iPEndPoint;
                client.Connect(hostep);
                //client2.Connect(hostep);
                client2.Bind(new IPEndPoint(0, 1111));
                //client3.Connect(hostep);

                //client.BeginConnect(remoteEP,
                //    new AsyncCallback(ConnectCallback), client);

                //connectDone.WaitOne();



            }
            catch (Exception e)
            {

                MessageBox.Show(e.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
        public static void CloseSocket()
        {
            try
            {


                client.Close();
                client2.Close();
                client3.Close();
                client = null;
                client2 = null;
                client3 = null;


            }
            catch (Exception e)
            {

                MessageBox.Show(e.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
        static String main = "";
        public static void SendPort1(String message)
        {
            Send(client, PTZPelcoD.StringToByteArray(message));

            sendDone.WaitOne();
        }

        public static void SendPort3(String message)
        {
            Send(client, PTZPelcoD.StringToByteArray(message));

            sendDone.WaitOne();
        }
        public static void SendPort4(String message)
        {
            Send(client, PTZPelcoD.StringToByteArray(message));

            sendDone.WaitOne();
        }
        public static void SendPort2(String message)
        {
            Send(client, PTZPelcoD.StringToByteArray(message));

            sendDone.WaitOne();

        }


        public static string getBetween(string strSource, string strStart, string strEnd)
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
        static String cameraMode = "";
        public static void syn()
        {
            String main = Receive(client2);
            if (getBetween(main, "ff01006d", "00000000").Length > 3)
            {
               ObjectRead.zoom = Convert.ToDouble(long.Parse(getBetween((main), "ff01006d", "00000000").Substring(0, 1).Trim(), System.Globalization.NumberStyles.HexNumber));
               ObjectRead.zoom = Convert.ToDouble(long.Parse(getBetween((main), "ff02006d", "00000000").Substring(0, 1).Trim(), System.Globalization.NumberStyles.HexNumber));

            }
        }
        public static void rec()
        {

            //main = Receive(client2);
            main = Receive(client);


        }

        public static void TokinaAutoZoom()
        {

            if (client.Connected)
            {

                autoSpeed = PTZPelcoD.CodeTokina("02 80 00 ff 00 03 75 03");

                Send(client, PTZPelcoD.StringToByteArray(autoSpeed));
                main = Receive(client);
                if (getBetween((main), "20024000ff0403750", "000000000").Length == 11)
                {
                   ObjectRead.zoom = Convert.ToDouble(long.Parse(getBetween((main), "20024000ff0403750", "000000000").Substring(4, 6).Substring(0, 1).Trim(), System.Globalization.NumberStyles.HexNumber));
                }

            }
            else
            {
                client.Close();
            }
        }
        public static void FujinonAutoZoom()
        {
            if (client.Connected)
            {
                autoSpeed = PTZPelcoD.Code("ff 01 00 83 00 00 84");
                Send(client, PTZPelcoD.StringToByteArray(autoSpeed));
                if (getBetween((main), "ff010083", "0d0a").Length == 6)
                {
                   ObjectRead.zoom = Convert.ToDouble(long.Parse(getBetween((main), "ff010083", "0d0a").Substring(0, 1).Trim(), System.Globalization.NumberStyles.HexNumber));
                }
            }
            else
            {
                client.Close();
            }
        }
        public static void PelcoDAutoZoom(String add)
        {
            if (client.Connected)
            {
                autoSpeed = PTZPelcoD.Code(PTZPelcoD.CheckSumPelcod("FF 01 03 81 03 00"))
                 ;
                Send(client, PTZPelcoD.StringToByteArray(autoSpeed));
                main = Receive(client);
                Console.WriteLine(main);
                if (getBetween((main), "ff01006d", "000000000000").Length == 6)
                {
                    Console.WriteLine(getBetween((main), "ff01006d", "000000000000"));

                    //    zoomFuji = Convert.ToDouble(long.Parse(getBetween((main), "ff01005d", "000000000000").Substring(0, 1).Trim(), System.Globalization.NumberStyles.HexNumber));
                    //Console.WriteLine(zoomFuji);
                }
            }
            else
            {
                client.Close();
            }
        }
        public static void IrayAutoZoom()
        {

            if (client.Connected)
            {
                autoSpeed = PTZPelcoD.Code("AA 05 08 33 00 00 EA EB AA");

                Send(client, PTZPelcoD.StringToByteArray(autoSpeed));
               ObjectRead.checkBR = main;
                if (getBetween((main), "5506083333", "ebaa").Length == 6)
                {

                   ObjectRead.zoom = Convert.ToDouble(long.Parse(getBetween((main), "5506083333", "ebaa").Substring(2, 4).Trim(), System.Globalization.NumberStyles.HexNumber));
                }
            }
            else
            {
                client.Close();
            }
        }
   
        static Boolean check = true;
        public static void plug617AutoZoom()
        {
            if (client.Connected)
            {
                String autoSpeed =
               PTZPelcoD.Code("FF 03 00 55 00 00 58");
                Send(client, PTZPelcoD.StringToByteArray(autoSpeed));
                if (getBetween((main), "ff01005d0", "0d0a").Length == 5)
                {

                   ObjectRead.zoom = long.Parse(getBetween((main), "ff01005d0", "0d0a").Substring(0, 1), System.Globalization.NumberStyles.HexNumber);

                }
            }
            else
            {
                client.Close();
            }

        }
      
       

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
        private static string Receive(Socket client)

        {

            StateObject state = new StateObject();
            String s = "";

            try
            {


                //IPEndPoint sender = new IPEndPoint(IPAddress.Parse("0.0.0.0"), 1111);
                //EndPoint Remote = (EndPoint)(sender);

                state.workSocket = client;
                client.Receive(state.buffer, 0, StateObject.BufferSize, 0);
                s = BitConverter.ToString((state.buffer)).Replace("-", "").ToLower();


                //Console.WriteLine((BitConverter.ToString(state.buffer).Replace("-", string.Empty)));
                //s = Encoding.Default.GetString(state.buffer, 0, StateObject.BufferSize);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            return s;
        }
        public static String hexToASCII(String hex)
        {
            // initialize the ASCII code string as empty.
            String ascii = "";
            if (hex.Length % 2 == 0)
            {
                for (int i = 0; i < hex.Length; i += 2)
                {

                    // extract two characters from hex string
                    String part = hex.Substring(i, 2);

                    // change it into base 16 and
                    // typecast as the character
                    char ch = (char)Convert.ToInt32(part, 16); ;

                    // add this char to final ASCII string
                    ascii = ascii + ch;
                }
            }
            return ascii;
        }
        private static String response = String.Empty;



        // Create a TCP/IP socket.
        //      public static Socket client = new Socket(AddressFamily.InterNetwork,
        //SocketType.Stream, ProtocolType.Tcp); 

        //      public static Socket client2 = new Socket(AddressFamily.InterNetwork,
        //SocketType.Stream, ProtocolType.Tcp);
        //      public static Socket client3 = new Socket(AddressFamily.InterNetwork,
        //SocketType.Stream, ProtocolType.Tcp);
        //      public static Socket client4 = new Socket(AddressFamily.InterNetwork,
        //SocketType.Stream, ProtocolType.Tcp);
        public static bool ConnectWithTimeout(this Socket socket, string host, int port, int timeout)
        {
            bool connected = false;
            try
            {
                Ping myPing = new Ping();
                PingReply reply = myPing.Send(host, port);
                connected = true;

                Task result = socket.ConnectAsync(host, port);
                int index = Task.WaitAny(new[] { result }, timeout);

                connected = socket.Connected;
                if (!connected)
                {
                    socket.Close();
                }

            }
            catch (Exception ex)
            {
                connected = false;


            }
            return connected;
        }




        private static ManualResetEvent connectDone =

            new ManualResetEvent(false);
        private static ManualResetEvent sendDone =
            new ManualResetEvent(false);
        private static ManualResetEvent receiveDone =
            new ManualResetEvent(false);
        private static void SendCallback(IAsyncResult ar)
        {
            try
            {
                // Retrieve the socket from the state object.
                Socket client = (Socket)ar.AsyncState;

                // Complete sending the data to the remote device.
                int bytesSent = client.EndSend(ar);

                // Signal that all bytes have been sent.
                sendDone.Set();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
        }
        private static void ConnectCallback(IAsyncResult ar)
        {
            try
            {
                // Retrieve the socket from the state object.
                Socket client = (Socket)ar.AsyncState;

                // Complete the connection.
                client.EndConnect(ar);

                Console.WriteLine("Socket connected to {0}",
                    client.RemoteEndPoint.ToString());

                // Signal that the connection has been made.
                connectDone.Set();
            }
            catch (Exception e)
            {
                client.Close();
                Console.WriteLine(e.ToString());
                MessageBox.Show("No Connection", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

            }
        }


    }
}