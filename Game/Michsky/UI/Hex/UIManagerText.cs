// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.UIManagerText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

[ExecuteInEditMode]
[DisallowMultipleComponent]
[RequireComponent(typeof (TextMeshProUGUI))]
[AddComponentMenu("Hex UI/UI Manager/UI Manager Text")]
public class UIManagerText : MonoBehaviour
{
  private TextMeshProUGUI objText;
  public UIManagerText.FontType fontType = UIManagerText.FontType.SHSC_Bold;
  public UIManagerText.ColorType colorType = UIManagerText.ColorType.Color_D8D8D8;
  public bool useCustomColor;
  public bool useCustomAlpha;
  public bool useCustomFont;
  private bool dynamicLoad;

  public UIManager UIManagerAsset => MonoSingleton<HexUIManager>.Instance.customUIManager;

  private void Awake()
  {
    this.enabled = true;
    if ((Object) this.objText == (Object) null)
      this.objText = this.GetComponent<TextMeshProUGUI>();
    if (this.UIManagerAsset.enableDynamicUpdate)
      return;
    this.UpdateText();
    this.enabled = false;
  }

  private void Update()
  {
    if ((Object) this.UIManagerAsset == (Object) null || !this.UIManagerAsset.enableDynamicUpdate)
      return;
    this.UpdateText();
  }

  private void UpdateText()
  {
    if ((Object) this.objText == (Object) null)
      return;
    if (!this.useCustomFont)
    {
      if (this.fontType == UIManagerText.FontType.SHSC_Regular && (Object) this.objText.font != (Object) this.UIManagerAsset.shsc_Regular)
        this.objText.font = this.UIManagerAsset.shsc_Regular;
      else if (this.fontType == UIManagerText.FontType.SHSC_Bold && (Object) this.objText.font != (Object) this.UIManagerAsset.shsc_Bold)
        this.objText.font = this.UIManagerAsset.shsc_Bold;
      else if (this.fontType == UIManagerText.FontType.CKTK_Bold && (Object) this.objText.font != (Object) this.UIManagerAsset.cktk_Bold)
        this.objText.font = this.UIManagerAsset.cktk_Bold;
      else if (this.fontType == UIManagerText.FontType.SHSC_Regular_Dynamic && (Object) this.objText.font != (Object) this.UIManagerAsset.shsc_Regular_Dynamic)
        this.objText.font = this.UIManagerAsset.shsc_Regular_Dynamic;
      else if (this.fontType == UIManagerText.FontType.SHSC_Bold_Dynamic && (Object) this.objText.font != (Object) this.UIManagerAsset.shsc_Bold_Dynamic)
        this.objText.font = this.UIManagerAsset.shsc_Bold_Dynamic;
      else if (this.fontType == UIManagerText.FontType.CKTK_Bold_Dynamic && (Object) this.objText.font != (Object) this.UIManagerAsset.cktk_Bold_Dynamic)
        this.objText.font = this.UIManagerAsset.cktk_Bold_Dynamic;
    }
    if (this.useCustomColor)
      return;
    if (!this.useCustomAlpha)
    {
      if (this.colorType == UIManagerText.ColorType.Color_D8D8D8 && this.objText.color != this.UIManagerAsset.color_D8D8D8)
        this.objText.color = this.UIManagerAsset.color_D8D8D8;
      else if (this.colorType == UIManagerText.ColorType.Color_929292 && this.objText.color != this.UIManagerAsset.color_929292)
        this.objText.color = this.UIManagerAsset.color_929292;
      else if (this.colorType == UIManagerText.ColorType.Color_EDB343 && this.objText.color != this.UIManagerAsset.color_EDB343)
        this.objText.color = this.UIManagerAsset.color_EDB343;
      else if (this.colorType == UIManagerText.ColorType.Color_FD3F55 && this.objText.color != this.UIManagerAsset.color_FD3F55)
        this.objText.color = this.UIManagerAsset.color_FD3F55;
      else if (this.colorType == UIManagerText.ColorType.Color_6E6E6E && this.objText.color != this.UIManagerAsset.color_6E6E6E)
        this.objText.color = this.UIManagerAsset.color_6E6E6E;
      else if (this.colorType == UIManagerText.ColorType.Color_3F3F3F && this.objText.color != this.UIManagerAsset.color_3F3F3F)
        this.objText.color = this.UIManagerAsset.color_3F3F3F;
      else if (this.colorType == UIManagerText.ColorType.Color_252525 && this.objText.color != this.UIManagerAsset.color_252525)
      {
        this.objText.color = this.UIManagerAsset.color_252525;
      }
      else
      {
        if (this.colorType != UIManagerText.ColorType.Color_000000 || !(this.objText.color != this.UIManagerAsset.color_000000))
          return;
        this.objText.color = this.UIManagerAsset.color_000000;
      }
    }
    else if (this.colorType == UIManagerText.ColorType.Color_D8D8D8)
      this.objText.color = new Color(this.UIManagerAsset.color_D8D8D8.r, this.UIManagerAsset.color_D8D8D8.g, this.UIManagerAsset.color_D8D8D8.b, this.objText.color.a);
    else if (this.colorType == UIManagerText.ColorType.Color_929292)
      this.objText.color = new Color(this.UIManagerAsset.color_929292.r, this.UIManagerAsset.color_929292.g, this.UIManagerAsset.color_929292.b, this.objText.color.a);
    else if (this.colorType == UIManagerText.ColorType.Color_EDB343)
      this.objText.color = new Color(this.UIManagerAsset.color_EDB343.r, this.UIManagerAsset.color_EDB343.g, this.UIManagerAsset.color_EDB343.b, this.objText.color.a);
    else if (this.colorType == UIManagerText.ColorType.Color_FD3F55)
      this.objText.color = new Color(this.UIManagerAsset.color_FD3F55.r, this.UIManagerAsset.color_FD3F55.g, this.UIManagerAsset.color_FD3F55.b, this.objText.color.a);
    else if (this.colorType == UIManagerText.ColorType.Color_6E6E6E)
      this.objText.color = new Color(this.UIManagerAsset.color_6E6E6E.r, this.UIManagerAsset.color_6E6E6E.g, this.UIManagerAsset.color_6E6E6E.b, this.objText.color.a);
    else if (this.colorType == UIManagerText.ColorType.Color_3F3F3F)
      this.objText.color = new Color(this.UIManagerAsset.color_3F3F3F.r, this.UIManagerAsset.color_3F3F3F.g, this.UIManagerAsset.color_3F3F3F.b, this.objText.color.a);
    else if (this.colorType == UIManagerText.ColorType.Color_252525)
    {
      this.objText.color = new Color(this.UIManagerAsset.color_252525.r, this.UIManagerAsset.color_252525.g, this.UIManagerAsset.color_252525.b, this.objText.color.a);
    }
    else
    {
      if (this.colorType != UIManagerText.ColorType.Color_000000)
        return;
      this.objText.color = new Color(this.UIManagerAsset.color_000000.r, this.UIManagerAsset.color_000000.g, this.UIManagerAsset.color_000000.b, this.objText.color.a);
    }
  }

  public enum FontType
  {
    SHSC_Regular,
    SHSC_Bold,
    CKTK_Bold,
    SHSC_Regular_Dynamic,
    SHSC_Bold_Dynamic,
    CKTK_Bold_Dynamic,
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
