// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultLocalizationHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Localization;
using System;
using System.IO;
using System.Text;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public class DefaultLocalizationHelper : LocalizationHelperBase
{
  private static readonly string[] ColumnSplitSeparator = new string[1]
  {
    "\t"
  };
  private static readonly string BytesAssetExtension = ".bytes";
  private const int ColumnCount = 4;
  private ResourceComponent m_ResourceComponent;

  public override LanguageEnum SystemLanguageEnum
  {
    get
    {
      switch (Application.systemLanguage)
      {
        case SystemLanguage.Afrikaans:
          return (LanguageEnum) 1;
        case SystemLanguage.Arabic:
          return (LanguageEnum) 3;
        case SystemLanguage.Basque:
          return (LanguageEnum) 4;
        case SystemLanguage.Belarusian:
          return (LanguageEnum) 5;
        case SystemLanguage.Bulgarian:
          return (LanguageEnum) 6;
        case SystemLanguage.Catalan:
          return (LanguageEnum) 7;
        case SystemLanguage.Chinese:
          return (LanguageEnum) 8;
        case SystemLanguage.Czech:
          return (LanguageEnum) 11;
        case SystemLanguage.Danish:
          return (LanguageEnum) 12;
        case SystemLanguage.Dutch:
          return (LanguageEnum) 13;
        case SystemLanguage.English:
          return (LanguageEnum) 14;
        case SystemLanguage.Estonian:
          return (LanguageEnum) 15;
        case SystemLanguage.Faroese:
          return (LanguageEnum) 16 /*0x10*/;
        case SystemLanguage.Finnish:
          return (LanguageEnum) 17;
        case SystemLanguage.French:
          return (LanguageEnum) 18;
        case SystemLanguage.German:
          return (LanguageEnum) 20;
        case SystemLanguage.Greek:
          return (LanguageEnum) 21;
        case SystemLanguage.Hebrew:
          return (LanguageEnum) 22;
        case SystemLanguage.Hungarian:
          return (LanguageEnum) 23;
        case SystemLanguage.Icelandic:
          return (LanguageEnum) 24;
        case SystemLanguage.Indonesian:
          return (LanguageEnum) 25;
        case SystemLanguage.Italian:
          return (LanguageEnum) 26;
        case SystemLanguage.Japanese:
          return (LanguageEnum) 27;
        case SystemLanguage.Korean:
          return (LanguageEnum) 28;
        case SystemLanguage.Latvian:
          return (LanguageEnum) 29;
        case SystemLanguage.Lithuanian:
          return (LanguageEnum) 30;
        case SystemLanguage.Norwegian:
          return (LanguageEnum) 33;
        case SystemLanguage.Polish:
          return (LanguageEnum) 35;
        case SystemLanguage.Portuguese:
          return (LanguageEnum) 37;
        case SystemLanguage.Romanian:
          return (LanguageEnum) 38;
        case SystemLanguage.Russian:
          return (LanguageEnum) 39;
        case SystemLanguage.SerboCroatian:
          return (LanguageEnum) 40;
        case SystemLanguage.Slovak:
          return (LanguageEnum) 43;
        case SystemLanguage.Slovenian:
          return (LanguageEnum) 44;
        case SystemLanguage.Spanish:
          return (LanguageEnum) 45;
        case SystemLanguage.Swedish:
          return (LanguageEnum) 46;
        case SystemLanguage.Thai:
          return (LanguageEnum) 47;
        case SystemLanguage.Turkish:
          return (LanguageEnum) 48 /*0x30*/;
        case SystemLanguage.Ukrainian:
          return (LanguageEnum) 49;
        case SystemLanguage.Vietnamese:
          return (LanguageEnum) 50;
        case SystemLanguage.ChineseSimplified:
          return (LanguageEnum) 8;
        case SystemLanguage.ChineseTraditional:
          return (LanguageEnum) 9;
        case SystemLanguage.Unknown:
          return (LanguageEnum) 0;
        default:
          return (LanguageEnum) 0;
      }
    }
  }

  public override bool ReadData(
    ILocalizationManager localizationManager,
    string dictionaryAssetName,
    object dictionaryAsset,
    object userData)
  {
    TextAsset textAsset = dictionaryAsset as TextAsset;
    if (!((UnityEngine.Object) textAsset != (UnityEngine.Object) null))
      return false;
    return dictionaryAssetName.EndsWith(DefaultLocalizationHelper.BytesAssetExtension, StringComparison.Ordinal) ? ((IDataProvider<ILocalizationManager>) localizationManager).ParseData(textAsset.bytes, userData) : ((IDataProvider<ILocalizationManager>) localizationManager).ParseData(textAsset.text, userData);
  }

  public override bool ReadData(
    ILocalizationManager localizationManager,
    string dictionaryAssetName,
    byte[] dictionaryBytes,
    int startIndex,
    int length,
    object userData)
  {
    return dictionaryAssetName.EndsWith(DefaultLocalizationHelper.BytesAssetExtension, StringComparison.Ordinal) ? ((IDataProvider<ILocalizationManager>) localizationManager).ParseData(dictionaryBytes, startIndex, length, userData) : ((IDataProvider<ILocalizationManager>) localizationManager).ParseData(Utility.Converter.GetString(dictionaryBytes, startIndex, length), userData);
  }

  public override bool ParseData(
    ILocalizationManager localizationManager,
    string dictionaryString,
    object userData)
  {
    try
    {
      int position = 0;
      string str1;
      while ((str1 = dictionaryString.ReadLine(ref position)) != null)
      {
        if (str1[0] != '#')
        {
          string[] strArray = str1.Split(DefaultLocalizationHelper.ColumnSplitSeparator, StringSplitOptions.None);
          if (strArray.Length != 4)
            return false;
          string str2 = strArray[1];
          string str3 = strArray[3];
          if (!localizationManager.AddRawString(str2, str3))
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
    ILocalizationManager localizationManager,
    byte[] dictionaryBytes,
    int startIndex,
    int length,
    object userData)
  {
    try
    {
      using (MemoryStream input = new MemoryStream(dictionaryBytes, startIndex, length, false))
      {
        using (BinaryReader binaryReader = new BinaryReader((Stream) input, Encoding.UTF8))
        {
          while (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
          {
            string str1 = binaryReader.ReadString();
            string str2 = binaryReader.ReadString();
            if (!localizationManager.AddRawString(str1, str2))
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

  public override void ReleaseDataAsset(
    ILocalizationManager localizationManager,
    object dictionaryAsset)
  {
    this.m_ResourceComponent.UnloadAsset(dictionaryAsset);
  }

  private void Start()
  {
    this.m_ResourceComponent = GameEntry.GetComponent<ResourceComponent>();
    if (!((UnityEngine.Object) this.m_ResourceComponent == (UnityEngine.Object) null))
      return;
    Log.Fatal("Resource component is invalid.");
  }
}
