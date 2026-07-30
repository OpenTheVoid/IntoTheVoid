// Decompiled with JetBrains decompiler
// Type: ChannelManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using LitJson;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Networking;

#nullable disable
public class ChannelManager : Singleton<ChannelManager>
{
  private List<ChannelManager.LoginType> _defaultLoginTypes = new List<ChannelManager.LoginType>()
  {
    ChannelManager.LoginType.OfficialLogin,
    ChannelManager.LoginType.TapTapLogin
  };
  private List<ChannelManager.LoginConfig> _configs = new List<ChannelManager.LoginConfig>()
  {
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.MobileAndroid,
      Channel = 0,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.OfficialLogin,
        ChannelManager.LoginType.TapTapLogin
      }
    },
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.PC,
      Channel = 0,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.OfficialLogin,
        ChannelManager.LoginType.TapTapLogin
      }
    },
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.MobileAndroid,
      Channel = 4,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.OfficialLogin
      }
    },
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.PC,
      Channel = 5,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.OfficialLogin,
        ChannelManager.LoginType.TapTap_PCLogin
      }
    },
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.MobileAndroid,
      Channel = 11,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.XIAOMIILogin
      }
    },
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.MobileAndroid,
      Channel = 19,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.HuaWeiLogin
      }
    },
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.PC,
      Channel = 20,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.NineNinePC
      }
    },
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.MobileAndroid,
      Channel = 21,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.NineNineMobile
      }
    },
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.MobileAndroid,
      Channel = 22,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.HonorLogin
      }
    },
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.MobileAndroid,
      Channel = 23,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.OPPOLogin
      }
    },
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.MobileAndroid,
      Channel = 24,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.VIVOLogin
      }
    },
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.PC,
      Channel = 25,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.WeGameLogin
      }
    },
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.MobileAndroid,
      Channel = 33,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.DeveloperLogin
      }
    },
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.PC,
      Channel = 33,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.DeveloperLogin
      }
    },
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.PC,
      Channel = 29,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.CloudUpdateLogin
      }
    },
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.MobileAndroid,
      Channel = 37,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.OfficialLogin
      }
    },
    new ChannelManager.LoginConfig()
    {
      Platform = ChannelManager.PlatformEnum.PC,
      Channel = 38,
      LoginTypes = new List<ChannelManager.LoginType>()
      {
        ChannelManager.LoginType.SteamLogin
      }
    }
  };
  public int appChannelNum;
  public ChannelManager.LoginType loginChannel;
  public string launcherStr = "";
  private const string Review = "Review";

  public override void Init()
  {
    base.Init();
    this.InitChannelConfig();
  }

  public void InitChannelConfig() => this.SetAppConfigState();

  private void SetAppConfigState()
  {
    this.appChannelNum = (int) APPCofing.instance.channelType;
    try
    {
      string path = Path.Combine(Application.streamingAssetsPath, "config.json");
      if (File.Exists(path))
      {
        string json = File.ReadAllText(path);
        if (!string.IsNullOrWhiteSpace(json))
        {
          JObject jobject = JObject.Parse(json);
          if (jobject["channel"] != null)
          {
            int num = (int) jobject["channel"];
            if (num == 0)
              num = 2;
            this.appChannelNum = num;
          }
          if (jobject["loginChannel"] != null && jobject["loginChannel"].Type == JTokenType.Array)
          {
            List<int> list = jobject["loginChannel"].Select<JToken, int>((Func<JToken, int>) (x => (int) x)).ToList<int>();
            ChannelManager.PlatformEnum platform = (ChannelManager.PlatformEnum) this.GetPlatformIndex();
            if (Application.platform == RuntimePlatform.WindowsEditor)
              platform = !GlobalConfig.instance.dontUsePCAssetInEditor ? ChannelManager.PlatformEnum.PC : ChannelManager.PlatformEnum.MobileAndroid;
            ChannelManager.LoginConfig loginConfig = this._configs.FirstOrDefault<ChannelManager.LoginConfig>((Func<ChannelManager.LoginConfig, bool>) (c => c.Platform == platform && c.Channel == this.appChannelNum));
            if (loginConfig != null)
              loginConfig.LoginTypes = list.ConvertAll<ChannelManager.LoginType>((Converter<int, ChannelManager.LoginType>) (x => (ChannelManager.LoginType) x));
            else
              this._configs.Add(new ChannelManager.LoginConfig()
              {
                Platform = platform,
                Channel = this.appChannelNum,
                LoginTypes = list.ConvertAll<ChannelManager.LoginType>((Converter<int, ChannelManager.LoginType>) (x => (ChannelManager.LoginType) x))
              });
          }
          try
          {
            if (jobject["feihuo"] != null)
              this.launcherStr = (string) jobject["feihuo"];
          }
          catch (Exception ex)
          {
          }
        }
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError("[ChannelManager] 读取渠道配置时发生异常: " + ex.Message);
      LogManager.LogError(ex.ToString());
      throw;
    }
    if (!APPCofing.instance.isReview)
      return;
    APPCofing.instance.netType = APPCofing.NetType.渠道审核服;
    string channelName = APPCofing.instance.channelType.ToString().ToLower();
    if (this.appChannelNum == 5)
      channelName = "tap";
    string version = Application.version;
    AddressConfig.SetNewIp(AddressConfig.NetIPType.ChannelReview, channelName, version);
  }

  public int GetPlatformIndex()
  {
    int platformIndex = 0;
    switch (Application.platform)
    {
      case RuntimePlatform.WindowsPlayer:
        platformIndex = 3;
        break;
      case RuntimePlatform.IPhonePlayer:
        platformIndex = 2;
        break;
      case RuntimePlatform.Android:
        platformIndex = 1;
        break;
    }
    return platformIndex;
  }

  public int GetAppChannelType() => this.appChannelNum;

  public string GetLauncherStr() => this.launcherStr;

  public bool GetIsTapTapPC()
  {
    return Application.platform == RuntimePlatform.WindowsPlayer && this.appChannelNum == 5;
  }

  public List<int> GetLoginTypes()
  {
    ChannelManager.PlatformEnum platform = (ChannelManager.PlatformEnum) this.GetPlatformIndex();
    if (Application.platform == RuntimePlatform.WindowsEditor)
      platform = !GlobalConfig.instance.dontUsePCAssetInEditor ? ChannelManager.PlatformEnum.PC : ChannelManager.PlatformEnum.MobileAndroid;
    ChannelManager.LoginConfig loginConfig = this._configs.FirstOrDefault<ChannelManager.LoginConfig>((Func<ChannelManager.LoginConfig, bool>) (c => c.Platform == platform && c.Channel == this.appChannelNum));
    return (loginConfig != null ? loginConfig.LoginTypes : this._defaultLoginTypes).ConvertAll<int>((Converter<ChannelManager.LoginType, int>) (x => (int) x));
  }

  public void SetLoginChannel(int _loginChannel)
  {
    this.loginChannel = (ChannelManager.LoginType) _loginChannel;
  }

  public int GetLoginChannel() => (int) this.loginChannel;

  public string GetLoginChannelStr()
  {
    int loginChannel = this.GetLoginChannel();
    string loginChannelStr = string.Empty;
    switch (loginChannel)
    {
      case 0:
        loginChannelStr = "developer";
        break;
      case 2:
        loginChannelStr = "official";
        break;
      case 3:
        loginChannelStr = "taptap";
        break;
      case 4:
        loginChannelStr = "haoyou";
        break;
      case 5:
        loginChannelStr = "taptap_pc";
        break;
      case 6:
        loginChannelStr = "xiaomi";
        break;
      case 7:
        loginChannelStr = "huawei";
        break;
      case 8:
        loginChannelStr = "pc4399";
        break;
      case 9:
        loginChannelStr = "android4399";
        break;
      case 10:
        loginChannelStr = "honor";
        break;
      case 11:
        loginChannelStr = "oppo";
        break;
      case 12:
        loginChannelStr = "vivo";
        break;
      case 13:
        loginChannelStr = "wegame";
        break;
      case 14:
        loginChannelStr = "feihuo";
        break;
      case 15:
        loginChannelStr = "steam";
        break;
    }
    return loginChannelStr;
  }

  public bool GetLoginChannelIsTap()
  {
    ChannelManager.LoginType loginChannel = (ChannelManager.LoginType) this.GetLoginChannel();
    return loginChannel == ChannelManager.LoginType.TapTapLogin || loginChannel == ChannelManager.LoginType.TapTap_PCLogin;
  }

  public bool IsShieldOfficialTo()
  {
    return this.appChannelNum == 11 || this.appChannelNum == 19 || this.appChannelNum == 20 || this.appChannelNum == 21 || this.appChannelNum == 22 || this.appChannelNum == 23 || this.appChannelNum == 24 || this.appChannelNum == 25;
  }

  public string GetAgeRange()
  {
    switch ((ChannelManager.LoginType) this.GetLoginChannel())
    {
      case ChannelManager.LoginType.TapTapLogin:
      case ChannelManager.LoginType.TapTap_PCLogin:
        return LuaCSharpBridgeUtil.tapCacheAgeRange;
      default:
        return string.Empty;
    }
  }

  public void SetLoginSecret(
    CharacterManager.AccountData accountData,
    out string secret,
    out string mac_key)
  {
    secret = accountData.secret;
    mac_key = "";
    switch ((ChannelManager.LoginType) this.GetLoginChannel())
    {
      case ChannelManager.LoginType.OfficialLogin:
      case ChannelManager.LoginType.TapTapLogin:
      case ChannelManager.LoginType.TapTap_PCLogin:
        secret = accountData.token;
        mac_key = accountData.account;
        break;
    }
  }

  public void SetAppVersion()
  {
    this.GetWebRequest($"{APPCofing.instance.hotUrl}/{this.GetChannelPath()}/{this.GetPlatformPath()}/Version.txt", new Action<string>(this.OnVersionWebRequestSuccess), (Action<string>) null);
  }

  private string GetChannelPath()
  {
    if (APPCofing.instance.isReview)
      return "Review";
    return APPCofing.instance.channelType != APPCofing.ChannelType.Developer ? APPCofing.ChannelType.Official.ToString() : APPCofing.instance.channelType.ToString();
  }

  private void OnVersionWebRequestSuccess(string str)
  {
    JsonData jsonData1 = JsonMapper.ToObject(str);
    if (jsonData1 == null)
      return;
    JsonData jsonData2 = jsonData1["InternalGameVersion"];
    string[] strArray = APPCofing.instance.branchMark.Split(".", StringSplitOptions.None);
    string appVersion = APPCofing.instance.branchMark + jsonData2?.ToString();
    if (strArray.Length > 1)
      appVersion = $"{strArray[0]}.{jsonData2?.ToString()}.{strArray[1]}";
    Debug.Log((object) ("[ChannelManager] 设置日志上传版本号: " + appVersion));
    CrashSightAgent.SetAppVersion(appVersion);
  }

  private string GetPlatformPath()
  {
    switch (Application.platform)
    {
      case RuntimePlatform.OSXEditor:
      case RuntimePlatform.OSXPlayer:
        return "MacOS";
      case RuntimePlatform.WindowsPlayer:
      case RuntimePlatform.WindowsEditor:
        return "Windows";
      case RuntimePlatform.IPhonePlayer:
        return "IOS";
      case RuntimePlatform.Android:
        return "Android";
      default:
        Debug.LogError((object) ("not supported:" + Application.platform.ToString()));
        return string.Empty;
    }
  }

  private void GetWebRequest(string url, Action<string> succeedCB, Action<string> faidCB)
  {
    UnityWebRequest request = UnityWebRequest.Get(url);
    request.SendWebRequest().completed += (Action<AsyncOperation>) (operation =>
    {
      if (request.result == UnityWebRequest.Result.Success)
      {
        Debug.Log((object) $"Get:{url}__{request.downloadHandler.text}");
        Action<string> action = succeedCB;
        if (action != null)
          action(request.downloadHandler.text);
      }
      else
      {
        Action<string> action = faidCB;
        if (action != null)
          action(request.error);
      }
      request.Dispose();
    });
  }

  public enum PlatformEnum
  {
    Invalid,
    MobileAndroid,
    MobileIos,
    PC,
    Simulator,
  }

  public enum LoginType
  {
    DeveloperLogin,
    bilibiliLogin,
    OfficialLogin,
    TapTapLogin,
    HaoYouLogin,
    TapTap_PCLogin,
    XIAOMIILogin,
    HuaWeiLogin,
    NineNinePC,
    NineNineMobile,
    HonorLogin,
    OPPOLogin,
    VIVOLogin,
    WeGameLogin,
    CloudUpdateLogin,
    SteamLogin,
  }

  public class LoginConfig
  {
    public ChannelManager.PlatformEnum Platform;
    public int Channel;
    public List<ChannelManager.LoginType> LoginTypes;
  }
}
