// Decompiled with JetBrains decompiler
// Type: BuglyInit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class BuglyInit : MonoBehaviour
{
  private const string BuglyAppID = "a8698b385e";

  private void Awake()
  {
    BuglyAgent.ConfigDebugMode(false);
    BuglyAgent.ConfigDefault(APPCofing.instance.channelType.ToString(), APPCofing.instance.branchMark, (string) null, 0L);
    BuglyAgent.ConfigAutoReportLogLevel(LogSeverity.LogError);
    BuglyAgent.ConfigAutoQuitApplication(false);
    BuglyAgent.RegisterLogCallback((BuglyAgent.LogCallbackDelegate) null);
    BuglyAgent.InitWithAppId("a8698b385e");
    BuglyAgent.EnableExceptionHandler();
    BuglyAgent.SetLogCallbackExtrasHandler(new Func<Dictionary<string, string>>(BuglyInit.MyLogCallbackExtrasHandler));
    UnityEngine.Object.Destroy((UnityEngine.Object) this);
  }

  private static Dictionary<string, string> MyLogCallbackExtrasHandler()
  {
    BuglyAgent.PrintLog(LogSeverity.Log, "extra handler", Array.Empty<object>());
    Dictionary<string, string> dictionary = new Dictionary<string, string>();
    dictionary.Add("ScreenSolution", $"{Screen.width}x{Screen.height}");
    dictionary.Add("deviceModel", SystemInfo.deviceModel);
    dictionary.Add("deviceName", SystemInfo.deviceName);
    dictionary.Add("deviceType", SystemInfo.deviceType.ToString());
    dictionary.Add("deviceUId", SystemInfo.deviceUniqueIdentifier);
    dictionary.Add("gDId", $"{SystemInfo.graphicsDeviceID}");
    dictionary.Add("gDName", SystemInfo.graphicsDeviceName);
    dictionary.Add("gDVdr", SystemInfo.graphicsDeviceVendor);
    dictionary.Add("gDVer", SystemInfo.graphicsDeviceVersion);
    dictionary.Add("gDVdrID", $"{SystemInfo.graphicsDeviceVendorID}");
    dictionary.Add("graphicsMemorySize", $"{SystemInfo.graphicsMemorySize}");
    dictionary.Add("systemMemorySize", $"{SystemInfo.systemMemorySize}");
    dictionary.Add("UnityVersion", Application.unityVersion);
    BuglyAgent.PrintLog(LogSeverity.LogInfo, "Package extra data", Array.Empty<object>());
    return dictionary;
  }
}
