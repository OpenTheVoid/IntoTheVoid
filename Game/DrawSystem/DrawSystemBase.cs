// Decompiled with JetBrains decompiler
// Type: DrawSystem.DrawSystemBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace DrawSystem;

public abstract class DrawSystemBase
{
  protected Color _color;

  public Color color
  {
    get => this._color;
    set => this.SetColor(value);
  }

  protected abstract void SetColor(Color color);
}
