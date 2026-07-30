// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.LocalizationSettings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

[CreateAssetMenu(fileName = "New Localization Settings", menuName = "Hex UI/Localization/Localization Settings")]
public class LocalizationSettings : ScriptableObject
{
  public List<LocalizationSettings.Language> languages = new List<LocalizationSettings.Language>();
  public List<LocalizationSettings.Table> tables = new List<LocalizationSettings.Table>();
  public string defaultLanguageID;
  public int defaultLanguageIndex;
  public bool enableExperimental;
  public static string notInitializedText = "NOT_INITIALIZED";

  [Serializable]
  public class Language
  {
    public string languageID = "en-US";
    public string languageName = "English";
    public string localizedName = "English (US)";
    public LocalizationLanguage localizationLanguage;
  }

  [Serializable]
  public class Table
  {
    public string tableID;
    public LocalizationTable localizationTable;
  }
}
