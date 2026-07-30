// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.LocalizationLanguage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

[CreateAssetMenu(fileName = "New Localization Table", menuName = "Hex UI/Localization/Language Asset")]
public class LocalizationLanguage : ScriptableObject
{
  public LocalizationSettings localizationSettings;
  public string languageID;
  public string languageName;
  public string localizedName;
  public List<LocalizationLanguage.TableList> tableList = new List<LocalizationLanguage.TableList>();

  [Serializable]
  public class TableList
  {
    public LocalizationTable table;
    public List<LocalizationLanguage.TableContent> tableContent = new List<LocalizationLanguage.TableContent>();
  }

  [Serializable]
  public class TableContent
  {
    public string key;
    [TextArea]
    public string value;
    public AudioClip audioValue;
    public Sprite spriteValue;
  }
}
