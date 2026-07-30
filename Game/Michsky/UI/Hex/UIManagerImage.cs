// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.UIManagerImage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[ExecuteInEditMode]
[DisallowMultipleComponent]
[RequireComponent(typeof (Image))]
[AddComponentMenu("Hex UI/UI Manager/UI Manager Image")]
public class UIManagerImage : MonoBehaviour
{
  private Image objImage;
  public UIManagerImage.ColorType colorType = UIManagerImage.ColorType.Color_D8D8D8;
  public bool useCustomColor;
  public bool useCustomAlpha;
  private bool dynamicLoad;

  public UIManager UIManagerAsset => MonoSingleton<HexUIManager>.Instance.customUIManager;

  private void Awake()
  {
    this.enabled = true;
    if ((Object) this.objImage == (Object) null)
      this.objImage = this.GetComponent<Image>();
    if (this.UIManagerAsset.enableDynamicUpdate)
      return;
    this.UpdateImage();
    this.enabled = false;
  }

  private void Update()
  {
    if ((Object) this.UIManagerAsset == (Object) null || !this.UIManagerAsset.enableDynamicUpdate)
      return;
    this.UpdateImage();
  }

  private void UpdateImage()
  {
    if ((Object) this.objImage == (Object) null || this.useCustomColor)
      return;
    if (!this.useCustomAlpha)
    {
      if (this.colorType == UIManagerImage.ColorType.Color_D8D8D8 && this.objImage.color != this.UIManagerAsset.color_D8D8D8)
        this.objImage.color = this.UIManagerAsset.color_D8D8D8;
      else if (this.colorType == UIManagerImage.ColorType.Color_929292 && this.objImage.color != this.UIManagerAsset.color_929292)
        this.objImage.color = this.UIManagerAsset.color_929292;
      else if (this.colorType == UIManagerImage.ColorType.Color_EDB343 && this.objImage.color != this.UIManagerAsset.color_EDB343)
        this.objImage.color = this.UIManagerAsset.color_EDB343;
      else if (this.colorType == UIManagerImage.ColorType.Color_FD3F55 && this.objImage.color != this.UIManagerAsset.color_FD3F55)
        this.objImage.color = this.UIManagerAsset.color_FD3F55;
      else if (this.colorType == UIManagerImage.ColorType.Color_6E6E6E && this.objImage.color != this.UIManagerAsset.color_6E6E6E)
        this.objImage.color = this.UIManagerAsset.color_6E6E6E;
      else if (this.colorType == UIManagerImage.ColorType.Color_3F3F3F && this.objImage.color != this.UIManagerAsset.color_3F3F3F)
        this.objImage.color = this.UIManagerAsset.color_3F3F3F;
      else if (this.colorType == UIManagerImage.ColorType.Color_252525 && this.objImage.color != this.UIManagerAsset.color_252525)
      {
        this.objImage.color = this.UIManagerAsset.color_252525;
      }
      else
      {
        if (this.colorType != UIManagerImage.ColorType.Color_000000 || !(this.objImage.color != this.UIManagerAsset.color_000000))
          return;
        this.objImage.color = this.UIManagerAsset.color_000000;
      }
    }
    else if (this.colorType == UIManagerImage.ColorType.Color_D8D8D8)
      this.objImage.color = new Color(this.UIManagerAsset.color_D8D8D8.r, this.UIManagerAsset.color_D8D8D8.g, this.UIManagerAsset.color_D8D8D8.b, this.objImage.color.a);
    else if (this.colorType == UIManagerImage.ColorType.Color_929292)
      this.objImage.color = new Color(this.UIManagerAsset.color_929292.r, this.UIManagerAsset.color_929292.g, this.UIManagerAsset.color_929292.b, this.objImage.color.a);
    else if (this.colorType == UIManagerImage.ColorType.Color_EDB343)
      this.objImage.color = new Color(this.UIManagerAsset.color_EDB343.r, this.UIManagerAsset.color_EDB343.g, this.UIManagerAsset.color_EDB343.b, this.objImage.color.a);
    else if (this.colorType == UIManagerImage.ColorType.Color_FD3F55)
      this.objImage.color = new Color(this.UIManagerAsset.color_FD3F55.r, this.UIManagerAsset.color_FD3F55.g, this.UIManagerAsset.color_FD3F55.b, this.objImage.color.a);
    else if (this.colorType == UIManagerImage.ColorType.Color_6E6E6E)
      this.objImage.color = new Color(this.UIManagerAsset.color_6E6E6E.r, this.UIManagerAsset.color_6E6E6E.g, this.UIManagerAsset.color_6E6E6E.b, this.objImage.color.a);
    else if (this.colorType == UIManagerImage.ColorType.Color_3F3F3F)
      this.objImage.color = new Color(this.UIManagerAsset.color_3F3F3F.r, this.UIManagerAsset.color_3F3F3F.g, this.UIManagerAsset.color_3F3F3F.b, this.objImage.color.a);
    else if (this.colorType == UIManagerImage.ColorType.Color_252525)
    {
      this.objImage.color = new Color(this.UIManagerAsset.color_252525.r, this.UIManagerAsset.color_252525.g, this.UIManagerAsset.color_252525.b, this.objImage.color.a);
    }
    else
    {
      if (this.colorType != UIManagerImage.ColorType.Color_000000)
        return;
      this.objImage.color = new Color(this.UIManagerAsset.color_000000.r, this.UIManagerAsset.color_000000.g, this.UIManagerAsset.color_000000.b, this.objImage.color.a);
    }
  }

  public enum ColorType
  {
    Color_EDB343,
    Color_FD3F55,
    Color_D8D8D8,
    Color_929292,
    Color_6E6E6E,
    Color_3F3F3F,
    Color_252525,
    Color_000000,
  }
}
