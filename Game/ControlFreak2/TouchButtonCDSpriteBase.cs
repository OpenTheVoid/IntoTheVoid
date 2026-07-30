// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchButtonCDSpriteBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2.Internal;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace ControlFreak2;

[RequireComponent(typeof (RectTransform))]
[RequireComponent(typeof (CanvasGroup))]
[ExecuteInEditMode]
public class TouchButtonCDSpriteBase : ComponentBase
{
  [SerializeField]
  protected TouchButton sourceControl;
  protected Image _cdImage;
  private TextMeshProUGUI cdText;
  private int oldCurCd;

  protected override void OnDestroyComponent()
  {
  }

  protected override void OnDisableComponent()
  {
  }

  protected override void OnEnableComponent()
  {
  }

  protected override void OnInitComponent()
  {
    if ((Object) this._cdImage == (Object) null)
      this._cdImage = this.transform.Find("CD_Image")?.GetComponent<Image>();
    if ((Object) this.cdText == (Object) null)
      this.cdText = this.transform.Find("CDText")?.GetComponent<TextMeshProUGUI>();
    if ((bool) (Object) this._cdImage)
      this._cdImage.fillAmount = 0.0f;
    if (!(bool) (Object) this.cdText)
      return;
    this.cdText.text = "";
  }

  protected virtual void SetInCd(bool inCd)
  {
  }

  public virtual void SetUnClickable()
  {
    if (!(bool) (Object) this.cdText)
      return;
    this.cdText.text = "";
  }

  public virtual void SetClickable()
  {
    if (!(bool) (Object) this.cdText)
      return;
    this.cdText.text = "";
  }

  public virtual void SetDisable()
  {
    if (!(bool) (Object) this.cdText)
      return;
    this.cdText.text = "";
  }

  public void SetSourceControl(TouchButton c)
  {
    if ((Object) c == (Object) null)
      return;
    this.sourceControl = c;
    this.sourceControl.SetCD(this);
  }

  public void SetStateSprite(Sprite sprite)
  {
    if (!(bool) (Object) this._cdImage)
      return;
    this._cdImage.sprite = sprite;
  }

  public void UISkillStartCoolDown(int maxCd)
  {
    if (maxCd <= 0)
      return;
    this.SetInCd(true);
  }

  public void UISkillUpdateCoolDown(int curCd, int maxCd)
  {
    if (this.oldCurCd == curCd)
      return;
    this.oldCurCd = curCd;
    if (curCd <= 0)
    {
      this.UISkillCompleteCoolDown();
    }
    else
    {
      int num1 = curCd / maxCd;
      if ((bool) (Object) this._cdImage)
        this._cdImage.fillAmount = (float) num1;
      if (!(bool) (Object) this.cdText)
        return;
      float num2 = (float) curCd / 1000f;
      if ((double) num2 < 1.0)
        this.cdText.text = num2.ToString("f1");
      else
        this.cdText.text = num2.ToString("f0");
    }
  }

  public void UISkillCompleteCoolDown()
  {
    if ((bool) (Object) this._cdImage)
      this._cdImage.fillAmount = 0.0f;
    if ((bool) (Object) this.cdText)
      this.cdText.text = "";
    this.SetInCd(false);
  }
}
