// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchButtonSkill
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TMPro;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.UI;

using Utility = GameFramework.Utility;

#nullable disable
namespace ControlFreak2;

[RequireComponent(typeof (RectTransform))]
[RequireComponent(typeof (CanvasGroup))]
[ExecuteInEditMode]
public class TouchButtonSkill : TouchButtonCDSpriteBase
{
  protected Image energyBar;
  private TMP_Text costText;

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
    this.energyBar = this.transform.Find("SkillCharge")?.GetComponent<Image>();
    this.costText = this.transform.Find("SkillCount/numbertext")?.GetComponent<TMP_Text>();
    base.OnInitComponent();
  }

  public override void SetUnClickable() => this.energyBar.CustomActive(false);

  public override void SetClickable() => this.energyBar.CustomActive(true);

  public override void SetDisable() => this.energyBar.CustomActive(false);

  public virtual void UISkillUpdateCharge(float curEnergy, float costEnergy, float maxEnergy)
  {
    if ((bool) (Object) this.costText)
      this.costText.text = GameFramework.Utility.Text.Format<float>("{0}", TPS.RunTime.Utility.Round(costEnergy));
    if ((double) curEnergy >= (double) costEnergy)
    {
      this.UISkillCompleteCharge();
    }
    else
    {
      if (!(bool) (Object) this.energyBar)
        return;
      this.energyBar.fillAmount = curEnergy / costEnergy;
    }
  }

  public void UISkillCompleteCharge()
  {
    if (!(bool) (Object) this.energyBar)
      return;
    this.energyBar.fillAmount = 1f;
  }
}
