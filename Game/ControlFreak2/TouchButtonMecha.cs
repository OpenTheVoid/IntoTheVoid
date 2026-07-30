// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchButtonMecha
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace ControlFreak2;

[RequireComponent(typeof (RectTransform))]
[RequireComponent(typeof (CanvasGroup))]
[ExecuteInEditMode]
public class TouchButtonMecha : TouchButtonSkill
{
  public override void UISkillUpdateCharge(float curEnergy, float costEnergy, float maxEnergy)
  {
    if ((double) curEnergy >= (double) maxEnergy && (double) maxEnergy != 0.0)
    {
      this.UISkillCompleteCharge();
    }
    else
    {
      if (!(bool) (Object) this.energyBar)
        return;
      this.energyBar.fillAmount = (double) maxEnergy == 0.0 ? 0.0f : curEnergy / maxEnergy;
    }
  }
}
