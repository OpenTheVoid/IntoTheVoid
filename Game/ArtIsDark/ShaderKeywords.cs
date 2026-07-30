// Decompiled with JetBrains decompiler
// Type: ArtIsDark.ShaderKeywords
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace ArtIsDark;

[Serializable]
public class ShaderKeywords
{
  public string shaderName;
  public string path;
  public List<string> keywordsUsedList = new List<string>();
  public bool expand;
  public bool selected;
}
