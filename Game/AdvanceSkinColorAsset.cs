// Decompiled with JetBrains decompiler
// Type: AdvanceSkinColorAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class AdvanceSkinColorAsset : ScriptableObject
{
  public List<ColorPartConfig> colorParts = new List<ColorPartConfig>();

  public ColorPartConfig GetConfigById(int id)
  {
    if (LinqExtensions.IsNullOrEmpty<ColorPartConfig>((IList<ColorPartConfig>) this.colorParts))
      return (ColorPartConfig) null;
    for (int index = 0; index < this.colorParts.Count; ++index)
    {
      ColorPartConfig colorPart = this.colorParts[index];
      if (colorPart != null && colorPart.uid == id)
        return colorPart;
    }
    return (ColorPartConfig) null;
  }
}
