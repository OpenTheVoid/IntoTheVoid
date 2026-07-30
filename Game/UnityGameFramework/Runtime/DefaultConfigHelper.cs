// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultConfigHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Config;
using System;
using System.IO;
using System.Text;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public class DefaultConfigHelper : ConfigHelperBase
{
  private static readonly string[] ColumnSplitSeparator = new string[1]
  {
    "\t"
  };
  private static readonly string BytesAssetExtension = ".bytes";
  private const int ColumnCount = 4;
  private ResourceComponent m_ResourceComponent;

  public override bool ReadData(
    IConfigManager configManager,
    string configAssetName,
    object configAsset,
    object userData)
  {
    TextAsset textAsset = configAsset as TextAsset;
    if (!((UnityEngine.Object) textAsset != (UnityEngine.Object) null))
      return false;
    return configAssetName.EndsWith(DefaultConfigHelper.BytesAssetExtension, StringComparison.Ordinal) ? ((IDataProvider<IConfigManager>) configManager).ParseData(textAsset.bytes, userData) : ((IDataProvider<IConfigManager>) configManager).ParseData(textAsset.text, userData);
  }

  public override bool ReadData(
    IConfigManager configManager,
    string configAssetName,
    byte[] configBytes,
    int startIndex,
    int length,
    object userData)
  {
    return configAssetName.EndsWith(DefaultConfigHelper.BytesAssetExtension, StringComparison.Ordinal) ? ((IDataProvider<IConfigManager>) configManager).ParseData(configBytes, startIndex, length, userData) : ((IDataProvider<IConfigManager>) configManager).ParseData(Utility.Converter.GetString(configBytes, startIndex, length), userData);
  }

  public override bool ParseData(
    IConfigManager configManager,
    string configString,
    object userData)
  {
    try
    {
      int position = 0;
      string str1;
      while ((str1 = configString.ReadLine(ref position)) != null)
      {
        if (str1[0] != '#')
        {
          string[] strArray = str1.Split(DefaultConfigHelper.ColumnSplitSeparator, StringSplitOptions.None);
          if (strArray.Length != 4)
            return false;
          string str2 = strArray[1];
          string str3 = strArray[3];
          if (!configManager.AddConfig(str2, str3))
            return false;
        }
      }
      return true;
    }
    catch (Exception ex)
    {
      return false;
    }
  }

  public override bool ParseData(
    IConfigManager configManager,
    byte[] configBytes,
    int startIndex,
    int length,
    object userData)
  {
    try
    {
      using (MemoryStream input = new MemoryStream(configBytes, startIndex, length, false))
      {
        using (BinaryReader binaryReader = new BinaryReader((Stream) input, Encoding.UTF8))
        {
          while (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
          {
            string str1 = binaryReader.ReadString();
            string str2 = binaryReader.ReadString();
            if (!configManager.AddConfig(str1, str2))
              return false;
          }
        }
      }
      return true;
    }
    catch (Exception ex)
    {
      return false;
    }
  }

  public override void ReleaseDataAsset(IConfigManager configManager, object configAsset)
  {
    this.m_ResourceComponent.UnloadAsset(configAsset);
  }

  private void Start()
  {
    this.m_ResourceComponent = GameEntry.GetComponent<ResourceComponent>();
    if (!((UnityEngine.Object) this.m_ResourceComponent == (UnityEngine.Object) null))
      return;
    Log.Fatal("Resource component is invalid.");
  }
}
