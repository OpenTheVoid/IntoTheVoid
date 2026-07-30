// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Prototyping.SkeletonColorInitialize
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Prototyping;

public class SkeletonColorInitialize : MonoBehaviour
{
  public Color skeletonColor = Color.white;
  public List<SkeletonColorInitialize.SlotSettings> slotSettings = new List<SkeletonColorInitialize.SlotSettings>();

  private void Start() => this.ApplySettings();

  private void ApplySettings()
  {
    ISkeletonComponent component = this.GetComponent<ISkeletonComponent>();
    if (component == null)
      return;
    Skeleton skeleton = component.Skeleton;
    skeleton.SetColor(this.skeletonColor);
    foreach (SkeletonColorInitialize.SlotSettings slotSetting in this.slotSettings)
    {
      Spine.Slot slot = skeleton.FindSlot(slotSetting.slot);
      if (slot != null)
        slot.SetColor(slotSetting.color);
    }
  }

  [Serializable]
  public class SlotSettings
  {
    [SpineSlot("", "", false, true, false)]
    public string slot = string.Empty;
    public Color color = Color.white;
  }
}
