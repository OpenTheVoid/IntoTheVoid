// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ControllerPresetManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

[CreateAssetMenu(fileName = "New Controller Preset Manager", menuName = "Hex UI/Controller/Controller Preset Manager")]
public class ControllerPresetManager : ScriptableObject
{
  public ControllerPreset keyboardPreset;
  public ControllerPreset xboxPreset;
  public ControllerPreset dualsensePreset;
  public List<ControllerPreset> customPresets = new List<ControllerPreset>();
}
