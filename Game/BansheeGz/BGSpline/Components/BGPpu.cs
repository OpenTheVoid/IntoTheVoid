// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Components.BGPpu
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace BansheeGz.BGSpline.Components;

[Serializable]
public struct BGPpu(int x, int y)
{
  private int x = x;
  private int y = y;

  public int X
  {
    get => this.x;
    set => this.x = value;
  }

  public int Y
  {
    get => this.y;
    set => this.y = value;
  }
}
