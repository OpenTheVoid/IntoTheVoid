// Decompiled with JetBrains decompiler
// Type: TPS.Net.AddressConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

#nullable disable
namespace TPS.Net;

public class AddressConfig
{
  public static string OutIP = "121.5.42.238";
  private static readonly string WZ_internetIP = "192.168.1.71";
  private static readonly string XG_internetIP = "192.168.1.122";
  private static readonly string Test_internetIP = "121.5.42.238";
  private static readonly string InternalTest_internetIP = "119.45.43.137";
  private static readonly string HaoYou_internetIP = "146.56.243.46";
  public static readonly string ZZR_internetIP = "192.168.1.101";
  public static readonly string HZC_internetIP = "192.168.1.7";
  public static readonly string CDM_internetIP = "192.168.1.30";
  public static readonly string LW_internetIP = "192.168.1.54";
  public static readonly string InternalServer = "192.168.1.101";
  public static readonly string InternalServer_ExternalAddress = "5n0585j098.goho.co";
  public static readonly string testsvr102 = "192.168.1.102";
  public static readonly string testsvr103 = "192.168.1.103";
  public static readonly string testsvr104 = "192.168.1.104";
  public static readonly string IOS_Submission = "119.45.28.183";
  public static readonly string bonfireTest = "146.56.228.187";
  public static readonly string OpenBate = "1.13.127.58";
  public static readonly string PreRelase = "119.45.229.160";
  public static readonly string ChannelReview = "tapcweb.jinzhangshu.com";
  public static readonly string offlineTest_IP = "119.45.173.225";
  public static int CulsterIPIndex = 0;
  public static int IpType = 4;
  public static List<string> ClusterIPList;
  private static Dictionary<int, string> loginIpDic = new Dictionary<int, string>()
  {
    {
      0,
      AddressConfig.OutIP
    },
    {
      1,
      AddressConfig.WZ_internetIP
    },
    {
      2,
      AddressConfig.XG_internetIP
    },
    {
      3,
      AddressConfig.Test_internetIP
    },
    {
      5,
      AddressConfig.InternalTest_internetIP
    },
    {
      6,
      AddressConfig.HaoYou_internetIP
    },
    {
      7,
      AddressConfig.ZZR_internetIP
    },
    {
      8,
      AddressConfig.HZC_internetIP
    },
    {
      9,
      AddressConfig.CDM_internetIP
    },
    {
      10,
      AddressConfig.LW_internetIP
    },
    {
      11,
      AddressConfig.InternalServer
    },
    {
      12,
      AddressConfig.InternalServer_ExternalAddress
    },
    {
      13,
      AddressConfig.testsvr102
    },
    {
      14,
      AddressConfig.testsvr103
    },
    {
      15,
      AddressConfig.testsvr104
    },
    {
      16 /*0x10*/,
      AddressConfig.IOS_Submission
    },
    {
      17,
      AddressConfig.bonfireTest
    },
    {
      18,
      AddressConfig.OpenBate
    },
    {
      19,
      AddressConfig.PreRelase
    },
    {
      20,
      AddressConfig.ChannelReview
    },
    {
      21,
      AddressConfig.offlineTest_IP
    }
  };
  private static Dictionary<int, string> httpIpDic = new Dictionary<int, string>()
  {
    {
      0,
      "http://121.5.42.238:18083"
    },
    {
      1,
      "http://192.168.1.71:8083"
    },
    {
      2,
      "http://192.168.1.122:8083"
    },
    {
      3,
      "http://121.5.42.238:8083"
    },
    {
      4,
      "http://119.45.11.195:30885"
    },
    {
      5,
      "http://119.45.43.137:8083"
    },
    {
      6,
      "http://146.56.243.46:8083"
    },
    {
      7,
      "http://192.168.1.103:8083"
    },
    {
      8,
      "http://192.168.1.7:8083"
    },
    {
      9,
      "http://192.168.1.30:8083"
    },
    {
      10,
      "http://192.168.1.54:8083"
    },
    {
      11,
      "http://192.168.1.101:8083"
    },
    {
      12,
      "https://t50585x098.vicp.fun"
    },
    {
      13,
      "http://192.168.1.102:8083"
    },
    {
      14,
      "http://192.168.1.103:8083"
    },
    {
      15,
      "http://192.168.1.104:8083"
    },
    {
      16 /*0x10*/,
      "http://119.45.28.183:8083"
    },
    {
      17,
      "http://146.56.228.187:8083"
    },
    {
      18,
      "https://cweb.jinzhangshu.com"
    },
    {
      19,
      "http://pre.web.jinzhangshu.com"
    },
    {
      20,
      "https://tapcweb.jinzhangshu.com:8183"
    },
    {
      21,
      "http://119.45.173.225:8083"
    }
  };
  private static Dictionary<int, int> servePort = new Dictionary<int, int>()
  {
    {
      0,
      15313
    },
    {
      1,
      5313
    },
    {
      2,
      5313
    },
    {
      3,
      5313
    },
    {
      4,
      30532
    },
    {
      5,
      5313
    },
    {
      6,
      5313
    },
    {
      7,
      5313
    },
    {
      8,
      5313
    },
    {
      9,
      5313
    },
    {
      10,
      5313
    },
    {
      11,
      5313
    },
    {
      12,
      13982
    },
    {
      13,
      5313
    },
    {
      14,
      5313
    },
    {
      15,
      5313
    },
    {
      16 /*0x10*/,
      5313
    },
    {
      17,
      5313
    },
    {
      18,
      30531
    },
    {
      19,
      30531
    },
    {
      20,
      30531
    },
    {
      21,
      5313
    }
  };
  public static Dictionary<int, string> SystemWebRequestMap = new Dictionary<int, string>()
  {
    {
      5,
      "http://119.45.43.137:8086"
    },
    {
      13,
      "http://192.168.1.102:8086"
    },
    {
      14,
      "http://192.168.1.103:8086"
    },
    {
      15,
      "http://192.168.1.104:8086"
    },
    {
      18,
      "https://query.jinzhangshu.com"
    },
    {
      19,
      "http://pre.query.jinzhangshu.com"
    },
    {
      20,
      "https://tapcweb.jinzhangshu.com:8184"
    },
    {
      21,
      "http://119.45.173.225:8086"
    }
  };

  public static void SetNewIp(
    AddressConfig.NetIPType ipType,
    string channelName,
    string GameVersion)
  {
    ServicePointManager.DnsRefreshTimeout = 0;
    ServicePointManager.UseNagleAlgorithm = false;
    ServicePointManager.Expect100Continue = false;
    string str1 = AddressConfig.ConvertVersion(GameVersion);
    string str2 = $"{channelName}v{str1}cweb.jinzhangshu.com";
    if (AddressConfig.loginIpDic.ContainsKey((int) ipType))
      AddressConfig.loginIpDic[(int) ipType] = str2;
    if (AddressConfig.httpIpDic.ContainsKey((int) ipType))
    {
      string str3 = $"https://{str2}:8183";
      AddressConfig.httpIpDic[(int) ipType] = str3;
    }
    if (!AddressConfig.SystemWebRequestMap.ContainsKey((int) ipType))
      return;
    string str4 = $"https://{str2}:8184";
    AddressConfig.SystemWebRequestMap[(int) ipType] = str4;
  }

  public static string ConvertVersion(string version)
  {
    return string.Join("", ((IEnumerable<string>) version.Split('.', StringSplitOptions.None)).Select<string, string>((Func<string, string>) (p => int.Parse(p).ToString("D2"))));
  }

  public static void SetClusterIPList(List<string> ips)
  {
    if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) ips))
      LogManager.LogError("集群服务器ip数据位null");
    else
      AddressConfig.ClusterIPList = ips;
  }

  public static bool ChangeClusterIpToNext(out string nextIp)
  {
    nextIp = "";
    return false;
  }

  public static void GetNetAddress(
    out string ip,
    out string httpIp,
    out int port,
    out string extraWebAddress)
  {
    ip = string.Empty;
    ip = AddressConfig.loginIpDic.ContainsKey(AddressConfig.IpType) ? AddressConfig.loginIpDic[AddressConfig.IpType] : AddressConfig.loginIpDic[0];
    httpIp = AddressConfig.httpIpDic.ContainsKey(AddressConfig.IpType) ? AddressConfig.httpIpDic[AddressConfig.IpType] : AddressConfig.httpIpDic[0];
    port = AddressConfig.servePort.ContainsKey(AddressConfig.IpType) ? AddressConfig.servePort[AddressConfig.IpType] : AddressConfig.servePort[0];
    extraWebAddress = AddressConfig.SystemWebRequestMap.ContainsKey(AddressConfig.IpType) ? AddressConfig.SystemWebRequestMap[AddressConfig.IpType] : string.Empty;
  }

  public static bool IsClusterIp() => AddressConfig.IpType == 18;

  public enum NetIPType
  {
    Out_IP,
    WZ_IP,
    XG_IP,
    Test_IP,
    Cluster_IP,
    InternalTest_IP,
    HaoYou_IP,
    ZZR_IP,
    HZC_IP,
    CDM_IP,
    LW_IP,
    InternalServer,
    InternalServer_ExternalAddress,
    testsvr102,
    testsvr103,
    testsvr104,
    IOS_SubmissionServer,
    BonfireTest,
    OpenBeta,
    PreRelease,
    ChannelReview,
    offlineTest_IP,
  }
}
