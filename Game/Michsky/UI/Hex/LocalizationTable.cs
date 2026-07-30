// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.LocalizationTable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

[CreateAssetMenu(fileName = "New Localization Table", menuName = "Hex UI/Localization/Localization Table")]
public class LocalizationTable : ScriptableObject
{
  public string tableID;
  public LocalizationSettings localizationSettings;
  public List<LocalizationTable.TableContent> tableContent = new List<LocalizationTable.TableContent>();

  [Serializable]
  public class TableContent
  {
    public string key;
  }
}
