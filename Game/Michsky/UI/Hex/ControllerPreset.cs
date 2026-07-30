// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ControllerPreset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

[CreateAssetMenu(fileName = "New Controller Preset", menuName = "Hex UI/Controller/Controller Preset")]
public class ControllerPreset : ScriptableObject
{
  [Header("Settings")]
  public string controllerName = "Controller Name";
  [Space(10f)]
  public List<ControllerPreset.ControllerItem> items = new List<ControllerPreset.ControllerItem>();

  public enum ItemType
  {
    Icon,
    Text,
  }

  [Serializable]
  public class ControllerItem
  {
    public string itemID;
    public ControllerPreset.ItemType itemType;
    public Sprite itemIcon;
    public string itemText;
  }
}
