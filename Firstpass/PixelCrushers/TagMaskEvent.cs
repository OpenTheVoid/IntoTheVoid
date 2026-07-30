// Decompiled with JetBrains decompiler
// Type: PixelCrushers.TagMaskEvent
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

public abstract class TagMaskEvent : MonoBehaviour
{
  [Tooltip("Only fire event if triggered by GameObject with one of these tags.")]
  public TagMask tagMask = new TagMask();

  public bool IsInTagMask(string tag) => this.tagMask.IsInTagMask(tag);
}
