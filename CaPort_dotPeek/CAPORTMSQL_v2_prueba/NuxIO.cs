using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace CAPORTMSQL_v2_prueba;

public class ValueEnteredEventArgs : EventArgs
{
    public string IPAddress { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public int Type { get; set; }
}

public class NuxIO
{
    public string DestinationAddress { get; set; } = string.Empty;
    public int PortNo { get; set; }
    public string LastError { get; set; } = string.Empty;

    private Socket? _clientSocket;
    private AsyncCallback? _pfnCallBack;
    private readonly List<NuxMessage> _messages = new();
    private readonly object _messagesLock = new();

    public event EventHandler<ValueEnteredEventArgs>? ValueEnteredEvent;

    public int Open()
    {
        try
        {
            _clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            
            // FIX: Obtener solo IPv4
            var hostEntry = Dns.GetHostEntry(Dns.GetHostName());
            var localIPv4 = hostEntry.AddressList.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);
            
            if (localIPv4 == null)
            {
                LastError = "No se encontró dirección IPv4 local";
                _clientSocket = null;
                return 0;
            }

            _clientSocket.Bind(new IPEndPoint(localIPv4, PortNo));
            return WaitForDataUdp();
        }
        catch (Exception ex)
        {
            _clientSocket = null;
            LastError = ex.Message;
            return 0;
        }
    }

    private int WaitForDataUdp()
    {
        try
        {
            if (_clientSocket == null) return 0;

            _pfnCallBack ??= new AsyncCallback(OnDataReceivedUdp);
            
            EndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
            var state = new SocketPacket { thisSocket = _clientSocket };
            _clientSocket.BeginReceiveFrom(state.dataBuffer, 0, state.dataBuffer.Length, 
                SocketFlags.None, ref remoteEP, _pfnCallBack, state);
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return 0;
        }
        return 1;
    }

    private void OnDataReceivedUdp(IAsyncResult asyn)
    {
        EndPoint endPoint = new IPEndPoint(IPAddress.Any, 0);
        var asyncState = (SocketPacket?)asyn.AsyncState;
        if (asyncState == null) return;

        try
        {
            var from = asyncState.thisSocket.EndReceiveFrom(asyn, ref endPoint);
            var chars = new char[from + 1];
            Encoding.UTF8.GetDecoder().GetChars(asyncState.dataBuffer, 0, from, chars, 0);
            var str = new string(chars);

            if (from >= 9 && str.Substring(0, 8) == "*Nux*IO*")
            {
                var e = new ValueEnteredEventArgs
                {
                    IPAddress = ((IPEndPoint)endPoint).Address.ToString(),
                    Value = str.Substring(9)
                };

                if (str.Substring(8, 1) == "2") e.Type = 2;
                if (str.Substring(8, 1) == "3") e.Type = 3;
                if (str.Substring(8, 1) == "4") e.Type = 4;

                ValueEnteredEvent?.Invoke(this, e);
            }
            else if (asyncState.dataBuffer[0] == 65 || asyncState.dataBuffer[0] == 68 || asyncState.dataBuffer[0] == 76)
            {
                var nuxMessage = new NuxMessage
                {
                    ipFrom = ((IPEndPoint)endPoint).Address,
                    messageBuffer = new byte[from]
                };
                Array.Copy(asyncState.dataBuffer, nuxMessage.messageBuffer, from);

                lock (_messagesLock)
                {
                    _messages.Add(nuxMessage);
                }
            }
        }
        catch (ObjectDisposedException) { }
        catch { }

        try { WaitForDataUdp(); }
        catch (ObjectDisposedException) { }
        catch { }
    }

    public void Close()
    {
        try
        {
            _clientSocket?.Close();
            _clientSocket = null;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
        }
    }

    public int SetRelay(int nRelay, bool nSet)
    {
        try
        {
            if (_clientSocket != null)
            {
                var ipAddress = IPAddress.Parse(DestinationAddress);
                var remoteEP = new IPEndPoint(ipAddress, PortNo);
                var buffer = new byte[3]
                {
                    nSet ? (byte)65 : (byte)68,
                    (byte)82,
                    (byte)nRelay.ToString()[0]
                };

                ClearMessages(ipAddress);
                _clientSocket.SendTo(buffer, remoteEP);

                var nValidar = new byte[4]
                {
                    nSet ? (byte)65 : (byte)68,
                    (byte)82,
                    (byte)nRelay.ToString()[0],
                    (byte)49
                };

                return CheckOK(ipAddress, nValidar);
            }
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return 0;
        }
        return 1;
    }

    public int CheckRelay(int nRelay, ref bool bStatus)
    {
        try
        {
            if (_clientSocket != null)
            {
                var ipAddress = IPAddress.Parse(DestinationAddress);
                var remoteEP = new IPEndPoint(ipAddress, PortNo);
                var buffer1 = new byte[3] { (byte)76, (byte)82, (byte)nRelay.ToString()[0] };

                ClearMessages(ipAddress);
                _clientSocket.SendTo(buffer1, remoteEP);

                var buffer2 = new byte[4];
                if (ReceiveBytes(ipAddress, buffer2, 4) == 1)
                {
                    if (buffer2[0] == 76 && buffer2[1] == 82 && buffer2[2] == (byte)nRelay.ToString()[0])
                    {
                        bStatus = buffer2[3] == 49;
                        return 1;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return 0;
        }
        return 0;
    }

    private int CheckOK(IPAddress ip, byte[] nValidar)
    {
        var buffer = new byte[4];
        if (ReceiveBytes(ip, buffer, 4) != 1) return 0;
        return nValidar.SequenceEqual(buffer) ? 1 : 0;
    }

    private void ClearMessages(IPAddress ip)
    {
        lock (_messagesLock)
        {
            _messages.RemoveAll(m => m.ipFrom.Equals(ip));
        }
    }

    private int ReceiveBytes(IPAddress ip, byte[] buffer, int nNumberBytes)
    {
        var startTick = Environment.TickCount;

        do
        {
            var loopStart = Environment.TickCount;
            while (Environment.TickCount - loopStart < 100)
            {
                Thread.Sleep(10);
            }

            lock (_messagesLock)
            {
                foreach (var msg in _messages)
                {
                    if (msg.ipFrom.Equals(ip) && msg.messageBuffer.Length == nNumberBytes &&
                        (msg.messageBuffer[0] == 76 || msg.messageBuffer[0] == 65 || msg.messageBuffer[0] == 68))
                    {
                        Array.Copy(msg.messageBuffer, buffer, nNumberBytes);
                        return 1;
                    }
                }
            }
        }
        while (Environment.TickCount - startTick < 1000);

        return 0;
    }

    private class SocketPacket
    {
        public Socket thisSocket = null!;
        public byte[] dataBuffer = new byte[1024];
    }

    private class NuxMessage
    {
        public IPAddress ipFrom = null!;
        public byte[] messageBuffer = Array.Empty<byte>();
    }
}
