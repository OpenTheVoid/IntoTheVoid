// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.GuideHoverTips
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime.Skill;

public class GuideHoverTips : BaseTips
{
  private RectTransform tipsRectTransform;

  public void Awake()
  {
    this.guideTipText = this.transform.Find("Text").GetComponent<TextMeshProUGUI>();
    this.rate = this.transform.Find("CountDown/CountDownBar/Fill").GetComponent<Image>();
    this.timerObj = this.transform.Find("CountDown/CountDownBar").gameObject;
    this.check = this.transform.Find("CountDown/Check").gameObject;
    this.tipsRectTransform = this.GetComponent<RectTransform>();
    this.afterInputShowTime = 1f;
  }

  public override void Enter(EnterTipsData data)
  {
    this.maxShowTime = 10f;
    base.Enter(data);
    this.tipsRectTransform.anchoredPosition = new Vector2(0.0f, -140f);
  }
}
