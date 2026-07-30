// Decompiled with JetBrains decompiler
// Type: APPCofing
// Assembly: GameStart, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 203043D4-A907-4C6D-BD0E-8587AF193B2B
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\Solution\_AotAssemblies\GameStart.dll

using Sirenix.OdinInspector;
using System.Collections;
using UnityEngine;

#nullable disable
public class APPCofing : ScriptableObject
{
  private static APPCofing m_instance;
  public bool debug;
  public string branchMark;
  public bool closeHotlDll;
  public bool useLocalHotlDll;
  public string localDllUrl = "http://192.168.1.123/";
  public APPCofing.NetType netType;
  public APPCofing.ChannelType channelType;
  public bool channelReviewState;
  public bool openHot = true;
  public bool isBuildAndroidSudio;
  public bool is_iosJumpCheck;
  public bool is_prod;
  public string server_url = "http://119.45.28.183:8083/ios_conf";
  public string iosOfficial_url = "https://package.jinzhangshu.com/ResOfficialABRes";
  public string iosJump_url = "https://apps.apple.com/cn/app/id6736858041";
  public bool isReview;
  public int basePackageType;
  public string hotUrl = "https://package.jinzhangshu.com/ABRes";
  public string ABPlatform = "Android";
  public bool isABAssets;
  public bool isABLua;
  public bool isABSheet;

  public static APPCofing instance
  {
    get
    {
      if ((Object) APPCofing.m_instance == (Object) null)
        APPCofing.m_instance = Resources.Load<APPCofing>(nameof (APPCofing));
      return APPCofing.m_instance;
    }
  }

  public static IEnumerable GetHotUrlList()
  {
    return (IEnumerable) new ValueDropdownList<string>()
    {
      {
        "主干内测",
        "https://package.jinzhangshu.com/ABRes"
      },
      {
        "分支内测",
        "https://package.jinzhangshu.com/MidABRes"
      },
      {
        "分支外放",
        "https://package.jinzhangshu.com/MidOfficialABRes"
      },
      {
        "预发布内测",
        "https://package.jinzhangshu.com/PResABRes"
      },
      {
        "预发布外放",
        "https://package.jinzhangshu.com/PResOfficialABRes"
      },
      {
        "线上内测",
        "https://package.jinzhangshu.com/ResABRes"
      },
      {
        "线上外放",
        "https://package.jinzhangshu.com/ResOfficialABRes"
      }
    };
  }

  private static IEnumerable PlatformList()
  {
    return (IEnumerable) new ValueDropdownList<string>()
    {
      {
        "安卓",
        "Android"
      },
      {
        "PC",
        "Windows"
      },
      {
        "苹果",
        "IOS"
      }
    };
  }

  public void BuidSet(
    bool _debug,
    APPCofing.NetType _netType,
    APPCofing.ChannelType ty,
    string _hotUrl = "",
    bool _is_iosJumpCheck = false,
    string _branchMark = "1.0",
    bool _closeHotlDll = false,
    bool _useLocalHotlDll = false,
    string _localDllUrl = "",
    bool _channelReviewState = false,
    bool _openHot = true,
    bool _BuildAndroidSudio = false,
    int _basePackageType = 0)
  {
    this.debug = _debug;
    this.netType = _netType;
    this.channelType = ty;
    if (!string.IsNullOrEmpty(_hotUrl))
      this.hotUrl = _hotUrl;
    this.is_iosJumpCheck = _is_iosJumpCheck;
    this.branchMark = _branchMark;
    this.closeHotlDll = _closeHotlDll;
    this.useLocalHotlDll = _useLocalHotlDll;
    this.localDllUrl = _localDllUrl;
    this.channelReviewState = _channelReviewState;
    this.openHot = _openHot;
    this.isBuildAndroidSudio = _BuildAndroidSudio;
    this.basePackageType = _basePackageType;
  }

  public enum NetType
  {
    开发模式,
    集群服,
    玩家内测,
    好游快爆新品试玩节,
    IOS送审服,
    篝火测试服,
    公测正式服,
    分支内测服,
    渠道审核服,
    SZ_服,
    线下测试服,
  }

  public enum ChannelType
  {
    Developer = 0,
    bilibili = 1,
    Official = 2,
    TapTap = 3,
    HaoYou = 4,
    TapTap_PC = 5,
    AppTreasure = 6,
    XiaoMi = 11, // 0x0000000B
    DouYin = 13, // 0x0000000D
    DouYinAD = 14, // 0x0000000E
    BaiDu = 17, // 0x00000011
    Official_Test = 18, // 0x00000012
    HuaWei = 19, // 0x00000013
    NineNinePC = 20, // 0x00000014
    NineNineMobile = 21, // 0x00000015
    Honor = 22, // 0x00000016
    OPPO = 23, // 0x00000017
    VIVO = 24, // 0x00000018
    WeGame = 25, // 0x00000019
    HuYa = 27, // 0x0000001B
    CloudUpdate = 29, // 0x0000001D
    BaiDuBrand = 30, // 0x0000001E
    OfflineTest = 33, // 0x00000021
    Official_SH = 34, // 0x00000022
    MiGu = 37, // 0x00000025
    Steam = 38, // 0x00000026
    BuiltTest = 999, // 0x000003E7
  }
}
