// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.ColorBind
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class ColorBind : MonoBehaviour
{
  public EnergyBarBase.Tex tex;
  private MadSprite sprite;

  private void OnEnable() => this.sprite = this.GetComponent<MadSprite>();

  private void Update()
  {
    if (this.tex == null)
      return;
    this.sprite.tint = this.tex.color;
  }
}
