// Decompiled with JetBrains decompiler
// Type: BlendGroupDriver
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[Serializable]
public class BlendGroupDriver
{
  public string name;
  public List<SkinnedMeshRenderer> targets;
  public List<int> ids;

  public BlendGroupDriver(string n)
  {
    this.name = n;
    this.targets = new List<SkinnedMeshRenderer>();
    this.ids = new List<int>();
  }
}
