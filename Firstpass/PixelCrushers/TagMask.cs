// Decompiled with JetBrains decompiler
// Type: PixelCrushers.TagMask
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[Serializable]
public class TagMask
{
  [SerializeField]
  public string[] m_tags = new string[1]{ "Player" };

  public string[] tags
  {
    get => this.m_tags;
    set => this.m_tags = value;
  }

  public bool IsInTagMask(string tag)
  {
    if (this.tags == null || this.tags.Length == 0)
      return true;
    for (int index = 0; index < this.tags.Length; ++index)
    {
      if (string.Equals(tag, this.tags[index]))
        return true;
    }
    return false;
  }
}
