// Decompiled with JetBrains decompiler
// Type: BestHTTP.PlatformSupport.TcpClient.General.TcpClient
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;

#nullable disable
namespace BestHTTP.PlatformSupport.TcpClient.General;

public class TcpClient : IDisposable
{
  private NetworkStream stream;
  private bool active;
  private Socket client;
  private bool disposed;
  private BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties values;
  private int recv_timeout;
  private int send_timeout;
  private int recv_buffer_size;
  private int send_buffer_size;
  private LingerOption linger_state;
  private bool no_delay;

  private void Init(AddressFamily family)
  {
    this.active = false;
    if (this.client != null)
    {
      this.client.Close();
      this.client = (Socket) null;
    }
    this.client = new Socket(family, SocketType.Stream, ProtocolType.Tcp);
  }

  public TcpClient()
  {
    this.Init(AddressFamily.InterNetwork);
    this.client.Bind((EndPoint) new IPEndPoint(IPAddress.Any, 0));
    this.ConnectTimeout = TimeSpan.FromSeconds(2.0);
  }

  public TcpClient(AddressFamily family)
  {
    if (family != AddressFamily.InterNetwork && family != AddressFamily.InterNetworkV6)
      throw new ArgumentException("Family must be InterNetwork or InterNetworkV6", nameof (family));
    this.Init(family);
    IPAddress address = IPAddress.Any;
    if (family == AddressFamily.InterNetworkV6)
      address = IPAddress.IPv6Any;
    this.client.Bind((EndPoint) new IPEndPoint(address, 0));
    this.ConnectTimeout = TimeSpan.FromSeconds(2.0);
  }

  public TcpClient(IPEndPoint localEP)
  {
    this.Init(localEP.AddressFamily);
    this.client.Bind((EndPoint) localEP);
    this.ConnectTimeout = TimeSpan.FromSeconds(2.0);
  }

  public TcpClient(string hostname, int port)
  {
    this.ConnectTimeout = TimeSpan.FromSeconds(2.0);
    this.Connect(hostname, port);
  }

  protected bool Active
  {
    get => this.active;
    set => this.active = value;
  }

  public Socket Client
  {
    get => this.client;
    set
    {
      this.client = value;
      this.stream = (NetworkStream) null;
    }
  }

  public int Available => this.client.Available;

  public bool Connected => this.client.Connected;

  public bool IsConnected()
  {
    try
    {
      return !this.Client.Poll(1, SelectMode.SelectRead) || this.Client.Available != 0;
    }
    catch (Exception ex)
    {
      return false;
    }
  }

  public bool ExclusiveAddressUse
  {
    get => this.client.ExclusiveAddressUse;
    set => this.client.ExclusiveAddressUse = value;
  }

  internal void SetTcpClient(Socket s) => this.Client = s;

  public LingerOption LingerState
  {
    get
    {
      return (this.values & BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties.LingerState) != (BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties) 0 ? this.linger_state : (LingerOption) this.client.GetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Linger);
    }
    set
    {
      if (!this.client.Connected)
      {
        this.linger_state = value;
        this.values |= BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties.LingerState;
      }
      else
        this.client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Linger, (object) value);
    }
  }

  public bool NoDelay
  {
    get
    {
      return (this.values & BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties.NoDelay) != (BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties) 0 ? this.no_delay : (bool) this.client.GetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.Debug);
    }
    set
    {
      if (!this.client.Connected)
      {
        this.no_delay = value;
        this.values |= BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties.NoDelay;
      }
      else
        this.client.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.Debug, value ? 1 : 0);
    }
  }

  public int ReceiveBufferSize
  {
    get
    {
      return (this.values & BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties.ReceiveBufferSize) != (BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties) 0 ? this.recv_buffer_size : (int) this.client.GetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer);
    }
    set
    {
      if (!this.client.Connected)
      {
        this.recv_buffer_size = value;
        this.values |= BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties.ReceiveBufferSize;
      }
      else
        this.client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, value);
    }
  }

  public int ReceiveTimeout
  {
    get
    {
      return (this.values & BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties.ReceiveTimeout) != (BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties) 0 ? this.recv_timeout : (int) this.client.GetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveTimeout);
    }
    set
    {
      if (!this.client.Connected)
      {
        this.recv_timeout = value;
        this.values |= BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties.ReceiveTimeout;
      }
      else
        this.client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveTimeout, value);
    }
  }

  public int SendBufferSize
  {
    get
    {
      return (this.values & BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties.SendBufferSize) != (BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties) 0 ? this.send_buffer_size : (int) this.client.GetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer);
    }
    set
    {
      if (!this.client.Connected)
      {
        this.send_buffer_size = value;
        this.values |= BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties.SendBufferSize;
      }
      else
        this.client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, value);
    }
  }

  public int SendTimeout
  {
    get
    {
      return (this.values & BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties.SendTimeout) != (BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties) 0 ? this.send_timeout : (int) this.client.GetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendTimeout);
    }
    set
    {
      if (!this.client.Connected)
      {
        this.send_timeout = value;
        this.values |= BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties.SendTimeout;
      }
      else
        this.client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendTimeout, value);
    }
  }

  public TimeSpan ConnectTimeout { get; set; }

  public void Close() => ((IDisposable) this).Dispose();

  public void Connect(IPEndPoint remoteEP)
  {
    try
    {
      if (this.ConnectTimeout > TimeSpan.Zero)
      {
        ManualResetEvent mre = new ManualResetEvent(false);
        IAsyncResult asyncResult = this.client.BeginConnect((EndPoint) remoteEP, (AsyncCallback) (res => mre.Set()), (object) null);
        this.active = mre.WaitOne(this.ConnectTimeout);
        if (this.active)
        {
          this.client.EndConnect(asyncResult);
        }
        else
        {
          try
          {
            this.client.Close();
          }
          catch
          {
          }
          throw new TimeoutException("Connection timed out!");
        }
      }
      else
      {
        this.client.Connect((EndPoint) remoteEP);
        this.active = true;
      }
    }
    finally
    {
      this.CheckDisposed();
    }
  }

  public void Connect(IPAddress address, int port) => this.Connect(new IPEndPoint(address, port));

  private void SetOptions()
  {
    int values = (int) this.values;
    this.values = (BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties) 0;
    if ((values & 1) != 0)
      this.LingerState = this.linger_state;
    if ((values & 2) != 0)
      this.NoDelay = this.no_delay;
    if ((values & 4) != 0)
      this.ReceiveBufferSize = this.recv_buffer_size;
    if ((values & 8) != 0)
      this.ReceiveTimeout = this.recv_timeout;
    if ((values & 16 /*0x10*/) != 0)
      this.SendBufferSize = this.send_buffer_size;
    if ((values & 32 /*0x20*/) == 0)
      return;
    this.SendTimeout = this.send_timeout;
  }

  public void Connect(string hostname, int port)
  {
    this.Connect(Dns.GetHostAddresses(hostname), port);
  }

  public void Connect(IPAddress[] ipAddresses, int port)
  {
    this.CheckDisposed();
    if (ipAddresses == null)
      throw new ArgumentNullException(nameof (ipAddresses));
    for (int index = 0; index < ipAddresses.Length; ++index)
    {
      try
      {
        IPAddress ipAddress = ipAddresses[index];
        if (ipAddress.Equals((object) IPAddress.Any) || ipAddress.Equals((object) IPAddress.IPv6Any))
          throw new SocketException(10049);
        this.Init(ipAddress.AddressFamily);
        if (ipAddress.AddressFamily == AddressFamily.InterNetwork)
        {
          this.client.Bind((EndPoint) new IPEndPoint(IPAddress.Any, 0));
        }
        else
        {
          if (ipAddress.AddressFamily != AddressFamily.InterNetworkV6)
            throw new NotSupportedException("This method is only valid for sockets in the InterNetwork and InterNetworkV6 families");
          this.client.Bind((EndPoint) new IPEndPoint(IPAddress.IPv6Any, 0));
        }
        this.Connect(new IPEndPoint(ipAddress, port));
        if (this.values != (BestHTTP.PlatformSupport.TcpClient.General.TcpClient.Properties) 0)
          this.SetOptions();
        this.client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
        break;
      }
      catch (Exception ex)
      {
        this.Init(AddressFamily.InterNetwork);
        if (index == ipAddresses.Length - 1)
          throw ex;
      }
    }
  }

  public void EndConnect(IAsyncResult asyncResult) => this.client.EndConnect(asyncResult);

  public IAsyncResult BeginConnect(
    IPAddress address,
    int port,
    AsyncCallback requestCallback,
    object state)
  {
    return this.client.BeginConnect(address, port, requestCallback, state);
  }

  public IAsyncResult BeginConnect(
    IPAddress[] addresses,
    int port,
    AsyncCallback requestCallback,
    object state)
  {
    return this.client.BeginConnect(addresses, port, requestCallback, state);
  }

  public IAsyncResult BeginConnect(
    string host,
    int port,
    AsyncCallback requestCallback,
    object state)
  {
    return this.client.BeginConnect(host, port, requestCallback, state);
  }

  void IDisposable.Dispose()
  {
    this.Dispose(true);
    GC.SuppressFinalize((object) this);
  }

  protected virtual void Dispose(bool disposing)
  {
    if (this.disposed)
      return;
    this.disposed = true;
    if (!disposing)
      return;
    NetworkStream stream = this.stream;
    this.stream = (NetworkStream) null;
    if (stream != null)
    {
      stream.Close();
      this.active = false;
    }
    else
    {
      if (this.client == null)
        return;
      this.client.Close();
      this.client = (Socket) null;
    }
  }

  ~TcpClient() => this.Dispose(false);

  public Stream GetStream()
  {
    try
    {
      if (this.stream == null)
        this.stream = new NetworkStream(this.client, true);
      return (Stream) this.stream;
    }
    finally
    {
      this.CheckDisposed();
    }
  }

  private void CheckDisposed()
  {
    if (this.disposed)
      throw new ObjectDisposedException(this.GetType().FullName);
  }

  private enum Properties : uint
  {
    LingerState = 1,
    NoDelay = 2,
    ReceiveBufferSize = 4,
    ReceiveTimeout = 8,
    SendBufferSize = 16, // 0x00000010
    SendTimeout = 32, // 0x00000020
  }
}
