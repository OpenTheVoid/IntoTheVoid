// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.KeywordConstHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPS.RunTime;

public class KeywordConstHelper
{
  public const string KeywordPath = "Assets/ABResources/Data/Scriptables/GameSettingData/GameSettingKeyword.asset";
  public const string UserKeywordVersionName = "KeywordVersion";
  public const string UserDefinedKeywordName = "DefinedKeywordName";
  public const string UserDefaultKeywordName = "DefaultKeywordName";
  public const string UserThreeFingerKeywordName = "ThreeFingerKeywordName";
  public const string UserFourFingerKeywordName = "FourFingerKeywordName";
  public const string VersionHadClear = "VersionHadClear";
  public const int UserDefinedKeywordIndex = -1;
  public const int UserDefaultKeywordIndex = 0;
  public const int UserThreeFingerKeywordIndex = 1;
  public const int UserFourFingerKeywordIndex = 2;
  public const string KeywordSelectIndexName = "KeywordIndex";

  public static string KeywordIndex2Name(int index)
  {
    switch (index)
    {
      case -1:
        return "DefinedKeywordName";
      case 0:
        return "DefaultKeywordName";
      case 1:
        return "ThreeFingerKeywordName";
      case 2:
        return "FourFingerKeywordName";
      default:
        LogManager.LogError($"Cant Find Keyword Index Config Index={index}");
        return string.Empty;
    }
  }

  public static void GetKeywordIndexSizeName(
    SettingComponent settingComponent,
    int index,
    out string weightDes,
    out string heightDes,
    out string netTypeWidthDes,
    out string netTypeHeightDes)
  {
    weightDes = $"KeywordRecordRootSize_W_{index}";
    heightDes = $"KeywordRecordRootSize_H_{index}";
    netTypeWidthDes = $"{((int) APPCofing.instance.netType).ToString()}_{weightDes}";
    netTypeHeightDes = $"{((int) APPCofing.instance.netType).ToString()}_{heightDes}";
  }

  public static void GetKeywordIndexSizeRecord(
    SettingComponent settingComponent,
    int index,
    out int w,
    out int h)
  {
    w = h = 0;
    if ((Object) settingComponent == (Object) null)
      return;
    string weightDes;
    string heightDes;
    string netTypeWidthDes;
    string netTypeHeightDes;
    KeywordConstHelper.GetKeywordIndexSizeName(settingComponent, index, out weightDes, out heightDes, out netTypeWidthDes, out netTypeHeightDes);
    w = settingComponent.GetInt(netTypeWidthDes, 0);
    if (w <= 0)
      w = settingComponent.GetInt(weightDes, 0);
    h = settingComponent.GetInt(netTypeHeightDes, 0);
    if (w > 0)
      return;
    w = settingComponent.GetInt(heightDes, 0);
  }

  public static void SetKeywordIndexSizeRecord(
    SettingComponent settingComponent,
    int index,
    int w,
    int h)
  {
    if ((Object) settingComponent == (Object) null)
      return;
    string weightDes;
    string heightDes;
    string netTypeWidthDes;
    string netTypeHeightDes;
    KeywordConstHelper.GetKeywordIndexSizeName(settingComponent, index, out weightDes, out heightDes, out netTypeWidthDes, out netTypeHeightDes);
    settingComponent.SetInt(weightDes, w);
    settingComponent.SetInt(heightDes, h);
    settingComponent.SetInt(netTypeWidthDes, w);
    settingComponent.SetInt(netTypeHeightDes, h);
    settingComponent.Save();
  }

  private static void RmvKeywordIndexSizeRecord(SettingComponent settingComponent, int index)
  {
    if ((Object) settingComponent == (Object) null)
      return;
    string weightDes;
    string heightDes;
    string netTypeWidthDes;
    string netTypeHeightDes;
    KeywordConstHelper.GetKeywordIndexSizeName(settingComponent, index, out weightDes, out heightDes, out netTypeWidthDes, out netTypeHeightDes);
    settingComponent.TryRemoveSetting(weightDes);
    settingComponent.TryRemoveSetting(heightDes);
    settingComponent.TryRemoveSetting(netTypeWidthDes);
    settingComponent.TryRemoveSetting(netTypeHeightDes);
  }

  public static void RmvAllSizeRecord(SettingComponent settingComponent)
  {
    KeywordConstHelper.RmvKeywordIndexSizeRecord(settingComponent, -1);
    KeywordConstHelper.RmvKeywordIndexSizeRecord(settingComponent, 0);
    KeywordConstHelper.RmvKeywordIndexSizeRecord(settingComponent, 1);
    KeywordConstHelper.RmvKeywordIndexSizeRecord(settingComponent, 2);
  }
}
