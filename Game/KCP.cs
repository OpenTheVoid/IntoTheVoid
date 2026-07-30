// Decompiled with JetBrains decompiler
// Type: KCP
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
public class KCP
{
  public const int IKCP_RTO_NDL = 30;
  public const int IKCP_RTO_MIN = 100;
  public const int IKCP_RTO_DEF = 200;
  public const int IKCP_RTO_MAX = 60000;
  public const int IKCP_CMD_PUSH = 81;
  public const int IKCP_CMD_ACK = 82;
  public const int IKCP_CMD_WASK = 83;
  public const int IKCP_CMD_WINS = 84;
  public const int IKCP_ASK_SEND = 1;
  public const int IKCP_ASK_TELL = 2;
  public const int IKCP_WND_SND = 32 /*0x20*/;
  public const int IKCP_WND_RCV = 32 /*0x20*/;
  public const int IKCP_MTU_DEF = 1400;
  public const int IKCP_ACK_FAST = 3;
  public const int IKCP_INTERVAL = 100;
  public const int IKCP_OVERHEAD = 24;
  public const int IKCP_DEADLINK = 10;
  public const int IKCP_THRESH_INIT = 2;
  public const int IKCP_THRESH_MIN = 2;
  public const int IKCP_PROBE_INIT = 7000;
  public const int IKCP_PROBE_LIMIT = 120000;
  private uint conv;
  private uint mtu;
  private uint mss;
  private uint state;
  private uint snd_una;
  private uint snd_nxt;
  private uint rcv_nxt;
  private uint ts_recent;
  private uint ts_lastack;
  private uint ssthresh;
  private uint rx_rttval;
  private uint rx_srtt;
  private uint rx_rto;
  private uint rx_minrto;
  private uint snd_wnd;
  private uint rcv_wnd;
  private uint rmt_wnd;
  private uint cwnd;
  private uint probe;
  private uint current;
  private uint interval;
  private uint ts_flush;
  private uint xmit;
  private uint nodelay;
  private uint updated;
  private uint ts_probe;
  private uint probe_wait;
  private uint dead_link;
  private uint incr;
  private KCP.Segment[] snd_queue = new KCP.Segment[0];
  private KCP.Segment[] rcv_queue = new KCP.Segment[0];
  private KCP.Segment[] snd_buf = new KCP.Segment[0];
  private KCP.Segment[] rcv_buf = new KCP.Segment[0];
  private uint[] acklist = new uint[0];
  private byte[] buffer;
  private int fastresend;
  private int nocwnd;
  private int logmask;
  private Action<byte[], int> output;

  public static int ikcp_encode8u(byte[] p, int offset, byte c)
  {
    p[offset] = c;
    return 1;
  }

  public static int ikcp_decode8u(byte[] p, int offset, ref byte c)
  {
    c = p[offset];
    return 1;
  }

  public static int ikcp_encode16u(byte[] p, int offset, ushort w)
  {
    p[offset] = (byte) w;
    p[1 + offset] = (byte) ((uint) w >> 8);
    return 2;
  }

  public static int ikcp_decode16u(byte[] p, int offset, ref ushort c)
  {
    ushort num = (ushort) ((uint) (ushort) (0U | (uint) p[offset]) | (uint) (ushort) ((uint) p[1 + offset] << 8));
    c = num;
    return 2;
  }

  public static int ikcp_encode32u(byte[] p, int offset, uint l)
  {
    p[offset] = (byte) l;
    p[1 + offset] = (byte) (l >> 8);
    p[2 + offset] = (byte) (l >> 16 /*0x10*/);
    p[3 + offset] = (byte) (l >> 24);
    return 4;
  }

  public static int ikcp_decode32u(byte[] p, int offset, ref uint c)
  {
    uint num = 0U | (uint) p[offset] | (uint) p[1 + offset] << 8 | (uint) p[2 + offset] << 16 /*0x10*/ | (uint) p[3 + offset] << 24;
    c = num;
    return 4;
  }

  public static byte[] slice(byte[] p, int start, int stop)
  {
    byte[] destinationArray = new byte[stop - start];
    Array.Copy((Array) p, start, (Array) destinationArray, 0, destinationArray.Length);
    return destinationArray;
  }

  public static T[] slice<T>(T[] p, int start, int stop)
  {
    T[] objArray = new T[stop - start];
    int index1 = 0;
    for (int index2 = start; index2 < stop; ++index2)
    {
      objArray[index1] = p[index2];
      ++index1;
    }
    return objArray;
  }

  public static byte[] append(byte[] p, byte c)
  {
    byte[] destinationArray = new byte[p.Length + 1];
    Array.Copy((Array) p, (Array) destinationArray, p.Length);
    destinationArray[p.Length] = c;
    return destinationArray;
  }

  public static T[] append<T>(T[] p, T c)
  {
    T[] objArray = new T[p.Length + 1];
    for (int index = 0; index < p.Length; ++index)
      objArray[index] = p[index];
    objArray[p.Length] = c;
    return objArray;
  }

  public static T[] append<T>(T[] p, T[] cs)
  {
    T[] objArray = new T[p.Length + cs.Length];
    for (int index = 0; index < p.Length; ++index)
      objArray[index] = p[index];
    for (int index = 0; index < cs.Length; ++index)
      objArray[p.Length + index] = cs[index];
    return objArray;
  }

  private static uint _imin_(uint a, uint b) => a > b ? b : a;

  private static uint _imax_(uint a, uint b) => a < b ? b : a;

  private static uint _ibound_(uint lower, uint middle, uint upper)
  {
    return KCP._imin_(KCP._imax_(lower, middle), upper);
  }

  private static int _itimediff(uint later, uint earlier) => (int) later - (int) earlier;

  public KCP(uint conv_, Action<byte[], int> output_)
  {
    this.conv = conv_;
    this.snd_wnd = 32U /*0x20*/;
    this.rcv_wnd = 32U /*0x20*/;
    this.rmt_wnd = 32U /*0x20*/;
    this.mtu = 1400U;
    this.mss = this.mtu - 24U;
    this.rx_rto = 200U;
    this.rx_minrto = 100U;
    this.interval = 100U;
    this.ts_flush = 100U;
    this.ssthresh = 2U;
    this.dead_link = 10U;
    this.buffer = new byte[((int) this.mtu + 24) * 3];
    this.output = output_;
  }

  public int PeekSize()
  {
    if (this.rcv_queue.Length == 0)
      return -1;
    KCP.Segment rcv1 = this.rcv_queue[0];
    if (rcv1.frg == 0U)
      return rcv1.data.Length;
    if ((long) this.rcv_queue.Length < (long) (rcv1.frg + 1U))
      return -1;
    int num = 0;
    foreach (KCP.Segment rcv2 in this.rcv_queue)
    {
      num += rcv2.data.Length;
      if (rcv2.frg == 0U)
        break;
    }
    return num;
  }

  public int Recv(byte[] buffer)
  {
    if (this.rcv_queue.Length == 0)
      return -1;
    int num = this.PeekSize();
    if (0 > num)
      return -2;
    if (num > buffer.Length)
      return -3;
    bool flag = false;
    if ((long) this.rcv_queue.Length >= (long) this.rcv_wnd)
      flag = true;
    int start1 = 0;
    int destinationIndex = 0;
    foreach (KCP.Segment rcv in this.rcv_queue)
    {
      Array.Copy((Array) rcv.data, 0, (Array) buffer, destinationIndex, rcv.data.Length);
      destinationIndex += rcv.data.Length;
      ++start1;
      if (rcv.frg == 0U)
        break;
    }
    if (0 < start1)
      this.rcv_queue = KCP.slice<KCP.Segment>(this.rcv_queue, start1, this.rcv_queue.Length);
    int start2 = 0;
    foreach (KCP.Segment c in this.rcv_buf)
    {
      if ((int) c.sn == (int) this.rcv_nxt && (long) this.rcv_queue.Length < (long) this.rcv_wnd)
      {
        this.rcv_queue = KCP.append<KCP.Segment>(this.rcv_queue, c);
        ++this.rcv_nxt;
        ++start2;
      }
      else
        break;
    }
    if (0 < start2)
      this.rcv_buf = KCP.slice<KCP.Segment>(this.rcv_buf, start2, this.rcv_buf.Length);
    if ((long) this.rcv_queue.Length < (long) this.rcv_wnd & flag)
      this.probe |= 2U;
    return destinationIndex;
  }

  public int Send(byte[] buffer)
  {
    if (buffer.Length == 0)
      return -1;
    int num1 = (long) buffer.Length >= (long) this.mss ? (int) ((long) buffer.Length + (long) this.mss - 1L) / (int) this.mss : 1;
    if ((int) byte.MaxValue < num1)
      return -2;
    if (num1 == 0)
      num1 = 1;
    int sourceIndex = 0;
    for (int index = 0; index < num1; ++index)
    {
      int num2 = (long) (buffer.Length - sourceIndex) <= (long) this.mss ? buffer.Length - sourceIndex : (int) this.mss;
      KCP.Segment c = new KCP.Segment(num2);
      Array.Copy((Array) buffer, sourceIndex, (Array) c.data, 0, num2);
      sourceIndex += num2;
      c.frg = (uint) (num1 - index - 1);
      this.snd_queue = KCP.append<KCP.Segment>(this.snd_queue, c);
    }
    return 0;
  }

  private void update_ack(int rtt)
  {
    if (this.rx_srtt == 0U)
    {
      this.rx_srtt = (uint) rtt;
      this.rx_rttval = (uint) rtt / 2U;
    }
    else
    {
      int num = rtt - (int) this.rx_srtt;
      if (0 > num)
        num = -num;
      this.rx_rttval = (uint) (3 * (int) this.rx_rttval + num) / 4U;
      this.rx_srtt = (uint) (((ulong) (7U * this.rx_srtt) + (ulong) rtt) / 8UL);
      if (this.rx_srtt < 1U)
        this.rx_srtt = 1U;
    }
    this.rx_rto = KCP._ibound_(this.rx_minrto, this.rx_srtt + KCP._imax_(1U, 4U * this.rx_rttval), 60000U);
  }

  private void shrink_buf()
  {
    if (this.snd_buf.Length != 0)
      this.snd_una = this.snd_buf[0].sn;
    else
      this.snd_una = this.snd_nxt;
  }

  private void parse_ack(uint sn)
  {
    if (KCP._itimediff(sn, this.snd_una) < 0 || KCP._itimediff(sn, this.snd_nxt) >= 0)
      return;
    int stop = 0;
    foreach (KCP.Segment segment in this.snd_buf)
    {
      if ((int) sn == (int) segment.sn)
      {
        this.snd_buf = KCP.append<KCP.Segment>(KCP.slice<KCP.Segment>(this.snd_buf, 0, stop), KCP.slice<KCP.Segment>(this.snd_buf, stop + 1, this.snd_buf.Length));
        break;
      }
      ++segment.fastack;
      ++stop;
    }
  }

  private void parse_una(uint una)
  {
    int start = 0;
    foreach (KCP.Segment segment in this.snd_buf)
    {
      if (KCP._itimediff(una, segment.sn) > 0)
        ++start;
      else
        break;
    }
    if (0 >= start)
      return;
    this.snd_buf = KCP.slice<KCP.Segment>(this.snd_buf, start, this.snd_buf.Length);
  }

  private void ack_push(uint sn, uint ts)
  {
    this.acklist = KCP.append<uint>(this.acklist, new uint[2]
    {
      sn,
      ts
    });
  }

  private void ack_get(int p, ref uint sn, ref uint ts)
  {
    sn = this.acklist[p * 2];
    ts = this.acklist[p * 2 + 1];
  }

  private void parse_data(KCP.Segment newseg)
  {
    uint sn = newseg.sn;
    if (KCP._itimediff(sn, this.rcv_nxt + this.rcv_wnd) >= 0 || KCP._itimediff(sn, this.rcv_nxt) < 0)
      return;
    int num1 = this.rcv_buf.Length - 1;
    int num2 = -1;
    bool flag = false;
    for (int index = num1; index >= 0; --index)
    {
      KCP.Segment segment = this.rcv_buf[index];
      if ((int) segment.sn == (int) sn)
      {
        flag = true;
        break;
      }
      if (KCP._itimediff(sn, segment.sn) > 0)
      {
        num2 = index;
        break;
      }
    }
    if (!flag)
    {
      if (num2 == -1)
        this.rcv_buf = KCP.append<KCP.Segment>(new KCP.Segment[1]
        {
          newseg
        }, this.rcv_buf);
      else
        this.rcv_buf = KCP.append<KCP.Segment>(KCP.slice<KCP.Segment>(this.rcv_buf, 0, num2 + 1), KCP.append<KCP.Segment>(new KCP.Segment[1]
        {
          newseg
        }, KCP.slice<KCP.Segment>(this.rcv_buf, num2 + 1, this.rcv_buf.Length)));
    }
    int start = 0;
    foreach (KCP.Segment c in this.rcv_buf)
    {
      if ((int) c.sn == (int) this.rcv_nxt && (long) this.rcv_queue.Length < (long) this.rcv_wnd)
      {
        this.rcv_queue = KCP.append<KCP.Segment>(this.rcv_queue, c);
        ++this.rcv_nxt;
        ++start;
      }
      else
        break;
    }
    if (0 >= start)
      return;
    this.rcv_buf = KCP.slice<KCP.Segment>(this.rcv_buf, start, this.rcv_buf.Length);
  }

  public int Input(byte[] data)
  {
    uint sndUna = this.snd_una;
    if (data.Length < 24)
      return 0;
    int offset1 = 0;
    while (true)
    {
      uint c1 = 0;
      uint c2 = 0;
      uint c3 = 0;
      uint c4 = 0;
      uint c5 = 0;
      ushort c6 = 0;
      byte c7 = 0;
      byte c8 = 0;
      if (data.Length - offset1 >= 24)
      {
        int offset2 = offset1 + KCP.ikcp_decode32u(data, offset1, ref c5);
        if ((int) this.conv == (int) c5)
        {
          int offset3 = offset2 + KCP.ikcp_decode8u(data, offset2, ref c7);
          int offset4 = offset3 + KCP.ikcp_decode8u(data, offset3, ref c8);
          int offset5 = offset4 + KCP.ikcp_decode16u(data, offset4, ref c6);
          int offset6 = offset5 + KCP.ikcp_decode32u(data, offset5, ref c1);
          int offset7 = offset6 + KCP.ikcp_decode32u(data, offset6, ref c2);
          int offset8 = offset7 + KCP.ikcp_decode32u(data, offset7, ref c4);
          int sourceIndex = offset8 + KCP.ikcp_decode32u(data, offset8, ref c3);
          if ((long) (data.Length - sourceIndex) >= (long) c3)
          {
            switch (c7)
            {
              case 81:
              case 82:
              case 83:
              case 84:
                this.rmt_wnd = (uint) c6;
                this.parse_una(c4);
                this.shrink_buf();
                if ((byte) 82 == c7)
                {
                  if (KCP._itimediff(this.current, c1) >= 0)
                    this.update_ack(KCP._itimediff(this.current, c1));
                  this.parse_ack(c2);
                  this.shrink_buf();
                }
                else if ((byte) 81 == c7)
                {
                  if (KCP._itimediff(c2, this.rcv_nxt + this.rcv_wnd) < 0)
                  {
                    this.ack_push(c2, c1);
                    if (KCP._itimediff(c2, this.rcv_nxt) >= 0)
                    {
                      KCP.Segment newseg = new KCP.Segment((int) c3);
                      newseg.conv = c5;
                      newseg.cmd = (uint) c7;
                      newseg.frg = (uint) c8;
                      newseg.wnd = (uint) c6;
                      newseg.ts = c1;
                      newseg.sn = c2;
                      newseg.una = c4;
                      if (c3 > 0U)
                        Array.Copy((Array) data, (long) sourceIndex, (Array) newseg.data, 0L, (long) c3);
                      this.parse_data(newseg);
                    }
                  }
                }
                else if ((byte) 83 == c7)
                  this.probe |= 2U;
                else if ((byte) 84 != c7)
                  goto label_23;
                offset1 = sourceIndex + (int) c3;
                continue;
              default:
                goto label_9;
            }
          }
          else
            goto label_7;
        }
        else
          break;
      }
      else
        goto label_25;
    }
    return -1;
label_7:
    return -2;
label_9:
    return -3;
label_23:
    return -3;
label_25:
    if (KCP._itimediff(this.snd_una, sndUna) > 0 && this.cwnd < this.rmt_wnd)
    {
      uint mss = this.mss;
      if (this.cwnd < this.ssthresh)
      {
        ++this.cwnd;
        this.incr += mss;
      }
      else
      {
        if (this.incr < mss)
          this.incr = mss;
        this.incr += mss * mss / this.incr + mss / 16U /*0x10*/;
        if ((this.cwnd + 1U) * mss <= this.incr)
          ++this.cwnd;
      }
      if (this.cwnd > this.rmt_wnd)
      {
        this.cwnd = this.rmt_wnd;
        this.incr = this.rmt_wnd * mss;
      }
    }
    return 0;
  }

  private int wnd_unused()
  {
    return (long) this.rcv_queue.Length < (long) this.rcv_wnd ? (int) this.rcv_wnd - this.rcv_queue.Length : 0;
  }

  private void flush()
  {
    uint current = this.current;
    byte[] buffer = this.buffer;
    int num1 = 0;
    int num2 = 0;
    if (this.updated == 0U)
      return;
    KCP.Segment segment1 = new KCP.Segment(0);
    segment1.conv = this.conv;
    segment1.cmd = 82U;
    segment1.wnd = (uint) this.wnd_unused();
    segment1.una = this.rcv_nxt;
    int num3 = this.acklist.Length / 2;
    int num4 = 0;
    for (int p = 0; p < num3; ++p)
    {
      if ((long) (num4 + 24) > (long) this.mtu)
      {
        this.output(this.buffer, num4);
        num4 = 0;
      }
      this.ack_get(p, ref segment1.sn, ref segment1.ts);
      num4 += segment1.encode(this.buffer, num4);
    }
    this.acklist = new uint[0];
    if (this.rmt_wnd == 0U)
    {
      if (this.probe_wait == 0U)
      {
        this.probe_wait = 7000U;
        this.ts_probe = this.current + this.probe_wait;
      }
      else if (KCP._itimediff(this.current, this.ts_probe) >= 0)
      {
        if (this.probe_wait < 7000U)
          this.probe_wait = 7000U;
        this.probe_wait += this.probe_wait / 2U;
        if (this.probe_wait > 120000U)
          this.probe_wait = 120000U;
        this.ts_probe = this.current + this.probe_wait;
        this.probe |= 1U;
      }
    }
    else
    {
      this.ts_probe = 0U;
      this.probe_wait = 0U;
    }
    if (((int) this.probe & 1) != 0)
    {
      segment1.cmd = 83U;
      if (num4 + 24 > (int) this.mtu)
      {
        this.output(this.buffer, num4);
        num4 = 0;
      }
      num4 += segment1.encode(this.buffer, num4);
    }
    this.probe = 0U;
    uint b = KCP._imin_(this.snd_wnd, this.rmt_wnd);
    if (this.nocwnd == 0)
      b = KCP._imin_(this.cwnd, b);
    int start = 0;
    for (int index = 0; index < this.snd_queue.Length && KCP._itimediff(this.snd_nxt, this.snd_una + b) < 0; ++index)
    {
      KCP.Segment snd = this.snd_queue[index];
      snd.conv = this.conv;
      snd.cmd = 81U;
      snd.wnd = segment1.wnd;
      snd.ts = current;
      snd.sn = this.snd_nxt;
      snd.una = this.rcv_nxt;
      snd.resendts = current;
      snd.rto = this.rx_rto;
      snd.fastack = 0U;
      snd.xmit = 0U;
      this.snd_buf = KCP.append<KCP.Segment>(this.snd_buf, snd);
      ++this.snd_nxt;
      ++start;
    }
    if (0 < start)
      this.snd_queue = KCP.slice<KCP.Segment>(this.snd_queue, start, this.snd_queue.Length);
    uint num5 = (uint) this.fastresend;
    if (this.fastresend <= 0)
      num5 = uint.MaxValue;
    uint num6 = this.rx_rto >> 3;
    if (this.nodelay != 0U)
      num6 = 0U;
    foreach (KCP.Segment segment2 in this.snd_buf)
    {
      bool flag = false;
      KCP._itimediff(current, segment2.resendts);
      if (segment2.xmit == 0U)
      {
        flag = true;
        ++segment2.xmit;
        segment2.rto = this.rx_rto;
        segment2.resendts = current + segment2.rto + num6;
      }
      else if (KCP._itimediff(current, segment2.resendts) >= 0)
      {
        flag = true;
        ++segment2.xmit;
        ++this.xmit;
        if (this.nodelay == 0U)
          segment2.rto += this.rx_rto;
        else
          segment2.rto += this.rx_rto / 2U;
        segment2.resendts = current + segment2.rto;
        num2 = 1;
      }
      else if (segment2.fastack >= num5)
      {
        flag = true;
        ++segment2.xmit;
        segment2.fastack = 0U;
        segment2.resendts = current + segment2.rto;
        ++num1;
      }
      if (flag)
      {
        segment2.ts = current;
        segment2.wnd = segment1.wnd;
        segment2.una = this.rcv_nxt;
        int num7 = 24 + segment2.data.Length;
        if ((long) (num4 + num7) > (long) this.mtu)
        {
          this.output(this.buffer, num4);
          num4 = 0;
        }
        num4 += segment2.encode(this.buffer, num4);
        if (segment2.data.Length != 0)
        {
          Array.Copy((Array) segment2.data, 0, (Array) this.buffer, num4, segment2.data.Length);
          num4 += segment2.data.Length;
        }
        if (segment2.xmit >= this.dead_link)
          this.state = 0U;
      }
    }
    if (num4 > 0)
      this.output(this.buffer, num4);
    if (num1 != 0)
    {
      this.ssthresh = (this.snd_nxt - this.snd_una) / 2U;
      if (this.ssthresh < 2U)
        this.ssthresh = 2U;
      this.cwnd = this.ssthresh + num5;
      this.incr = this.cwnd * this.mss;
    }
    if (num2 != 0)
    {
      this.ssthresh = this.cwnd / 2U;
      if (this.ssthresh < 2U)
        this.ssthresh = 2U;
      this.cwnd = 1U;
      this.incr = this.mss;
    }
    if (this.cwnd >= 1U)
      return;
    this.cwnd = 1U;
    this.incr = this.mss;
  }

  public void Update(uint current_)
  {
    this.current = current_;
    if (this.updated == 0U)
    {
      this.updated = 1U;
      this.ts_flush = this.current;
    }
    int num = KCP._itimediff(this.current, this.ts_flush);
    if (num >= 10000 || num < -10000)
    {
      this.ts_flush = this.current;
      num = 0;
    }
    if (num < 0)
      return;
    this.ts_flush += this.interval;
    if (KCP._itimediff(this.current, this.ts_flush) >= 0)
      this.ts_flush = this.current + this.interval;
    this.flush();
  }

  public uint Check(uint current_)
  {
    if (this.updated == 0U)
      return current_;
    uint num1 = this.ts_flush;
    int num2 = int.MaxValue;
    if (KCP._itimediff(current_, num1) >= 10000 || KCP._itimediff(current_, num1) < -10000)
      num1 = current_;
    if (KCP._itimediff(current_, num1) >= 0)
      return current_;
    int num3 = KCP._itimediff(num1, current_);
    foreach (KCP.Segment segment in this.snd_buf)
    {
      int num4 = KCP._itimediff(segment.resendts, current_);
      if (num4 <= 0)
        return current_;
      if (num4 < num2)
        num2 = num4;
    }
    int num5 = num2;
    if (num2 >= num3)
      num5 = num3;
    if ((long) num5 >= (long) this.interval)
      num5 = (int) this.interval;
    return current_ + (uint) num5;
  }

  public int SetMtu(int mtu_)
  {
    if (mtu_ < 50 || mtu_ < 24)
      return -1;
    byte[] numArray = new byte[(mtu_ + 24) * 3];
    if (numArray == null)
      return -2;
    this.mtu = (uint) mtu_;
    this.mss = this.mtu - 24U;
    this.buffer = numArray;
    return 0;
  }

  public int Interval(int interval_)
  {
    if (interval_ > 5000)
      interval_ = 5000;
    else if (interval_ < 10)
      interval_ = 10;
    this.interval = (uint) interval_;
    return 0;
  }

  public int NoDelay(int nodelay_, int interval_, int resend_, int nc_)
  {
    if (nodelay_ > 0)
    {
      this.nodelay = (uint) nodelay_;
      this.rx_minrto = nodelay_ == 0 ? 100U : 30U;
    }
    if (interval_ >= 0)
    {
      if (interval_ > 5000)
        interval_ = 5000;
      else if (interval_ < 10)
        interval_ = 10;
      this.interval = (uint) interval_;
    }
    if (resend_ >= 0)
      this.fastresend = resend_;
    if (nc_ >= 0)
      this.nocwnd = nc_;
    return 0;
  }

  public int WndSize(int sndwnd, int rcvwnd)
  {
    if (sndwnd > 0)
      this.snd_wnd = (uint) sndwnd;
    if (rcvwnd > 0)
      this.rcv_wnd = (uint) rcvwnd;
    return 0;
  }

  public int WaitSnd() => this.snd_buf.Length + this.snd_queue.Length;

  internal class Segment
  {
    internal uint conv;
    internal uint cmd;
    internal uint frg;
    internal uint wnd;
    internal uint ts;
    internal uint sn;
    internal uint una;
    internal uint resendts;
    internal uint rto;
    internal uint fastack;
    internal uint xmit;
    internal byte[] data;

    internal Segment(int size) => this.data = new byte[size];

    internal int encode(byte[] ptr, int offset)
    {
      int num = offset;
      offset += KCP.ikcp_encode32u(ptr, offset, this.conv);
      offset += KCP.ikcp_encode8u(ptr, offset, (byte) this.cmd);
      offset += KCP.ikcp_encode8u(ptr, offset, (byte) this.frg);
      offset += KCP.ikcp_encode16u(ptr, offset, (ushort) this.wnd);
      offset += KCP.ikcp_encode32u(ptr, offset, this.ts);
      offset += KCP.ikcp_encode32u(ptr, offset, this.sn);
      offset += KCP.ikcp_encode32u(ptr, offset, this.una);
      offset += KCP.ikcp_encode32u(ptr, offset, (uint) this.data.Length);
      return offset - num;
    }
  }
}
