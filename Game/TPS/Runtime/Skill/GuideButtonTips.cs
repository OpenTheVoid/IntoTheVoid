// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.GuideButtonTips
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime.Skill;

public class GuideButtonTips : BaseTips
{
  private ButtonMask _e;
  private GameObject guideLeftGroup;
  private GameObject guideRightGroup;
  private RectTransform tipsRectTransform;

  public void Awake()
  {
    this.guideTipText = this.transform.Find("Text").GetComponent<TextMeshProUGUI>();
    this.guideLeftGroup = this.transform.Find("Left")?.gameObject;
    this.guideRightGroup = this.transform.Find("Right")?.gameObject;
    this.tipsRectTransform = this.GetComponent<RectTransform>();
    this.rate = this.transform.Find("CountDown/CountDownBar/Fill").GetComponent<Image>();
    this.timerObj = this.transform.Find("CountDown/CountDownBar").gameObject;
    this.check = this.transform.Find("CountDown/Check").gameObject;
    this.afterInputShowTime = 0.5f;
  }

  public override void Enter(EnterTipsData data)
  {
    this.maxShowTime = 8f;
    base.Enter(data);
    Vector3 lossyScale = data.btnRectTransform.lossyScale;
    Rect rect = data.btnRectTransform.rect;
    Vector3 position = data.btnRectTransform.position;
    position.x -= (data.btnRectTransform.pivot.x - 0.5f) * data.btnRectTransform.rect.width * lossyScale.x;
    position.y -= (data.btnRectTransform.pivot.y - 0.5f) * data.btnRectTransform.rect.height * lossyScale.y;
    Vector3 vector3 = position;
    Transform cf2Opsive = Singleton<SkillUIManager>.instance.GetCF2Opsive();
    if ((double) data.btnRectTransform.position.x > (double) cf2Opsive.position.x)
    {
      this.guideLeftGroup.CustomActive(false);
      this.guideRightGroup.CustomActive(true);
      position.x -= (float) ((double) rect.width / 2.0 + 40.0) * lossyScale.x;
      vector3.x += rect.width / 2f * lossyScale.x;
      this.tipsRectTransform.pivot = new Vector2(1f, 0.5f);
    }
    else
    {
      this.guideLeftGroup.CustomActive(true);
      this.guideRightGroup.CustomActive(false);
      position.x += (float) ((double) rect.width / 2.0 + 40.0) * lossyScale.x;
      vector3.x -= rect.width / 2f * lossyScale.x;
      this.tipsRectTransform.pivot = new Vector2(0.0f, 0.5f);
    }
    vector3.y += (float) ((double) data.btnRectTransform.rect.height / 2.0 + 40.0) * lossyScale.y;
    this.tipsRectTransform.position = position;
    this.SetActive(true);
  }

  private bool GetIsCoverSkillButton(SkillIndex index)
  {
    foreach (KeyValuePair<SkillIndex, GameObject> btn in Singleton<SkillUIManager>.instance.skillUI.BtnMap)
    {
      if (btn.Key != index && btn.Key != SkillIndex.Skill_LookTrackpad && Singleton<SkillUIManager>.instance.ButtonCanUse(btn.Key) && btn.Value.activeSelf && this.IsOverlapping(this.tipsRectTransform, btn.Value.GetComponent<RectTransform>()))
        return true;
    }
    return false;
  }

  private bool IsOverlapping(RectTransform a, RectTransform b)
  {
    return this.GetWorldRect(a).Overlaps(this.GetWorldRect(b));
  }

  private Rect GetWorldRect(RectTransform rectTransform)
  {
    Vector3[] fourCornersArray = new Vector3[4];
    rectTransform.GetWorldCorners(fourCornersArray);
    float x1 = fourCornersArray[0].x;
    float x2 = fourCornersArray[2].x;
    float y1 = fourCornersArray[0].y;
    float y2 = fourCornersArray[1].y;
    return new Rect(x1, y1, x2 - x1, y2 - y1);
  }
}
