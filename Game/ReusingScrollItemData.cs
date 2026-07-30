// Decompiled with JetBrains decompiler
// Type: ReusingScrollItemData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class ReusingScrollItemData : Dictionary<string, object>
{
  public float m_size;
  public Bounds m_bounds;

  public Bounds GetBounds() => new Bounds();
}
