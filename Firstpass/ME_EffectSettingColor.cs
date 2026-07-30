// Decompiled with JetBrains decompiler
// Type: ME_EffectSettingColor
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public class ME_EffectSettingColor : MonoBehaviour
{
  public Color Color = Color.red;
  private Color previousColor;

  private void OnEnable() => this.Update();

  private void Update()
  {
    if (!(this.previousColor != this.Color))
      return;
    this.UpdateColor();
  }

  private void UpdateColor()
  {
    ME_ColorHelper.ChangeObjectColorByHUE(this.gameObject, ME_ColorHelper.ColorToHSV(this.Color).H);
    this.previousColor = this.Color;
  }
}
