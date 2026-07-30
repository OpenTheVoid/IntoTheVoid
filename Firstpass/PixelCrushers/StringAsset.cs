// Decompiled with JetBrains decompiler
// Type: PixelCrushers.StringAsset
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

public class StringAsset : ScriptableObject
{
  [TextArea]
  [SerializeField]
  private string m_text;

  public string text
  {
    get => this.m_text;
    set => this.m_text = value;
  }

  public override string ToString() => this.text;
}
