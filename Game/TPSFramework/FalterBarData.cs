// Decompiled with JetBrains decompiler
// Type: TPSFramework.FalterBarData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class FalterBarData : BarEntityData
{
  private FalterBarEntityObject falterBarObject;

  public void Init(
    int resID,
    GameObject followObject,
    float scale,
    Vector3 offset,
    float[] scaleConfig,
    CallBack cb = null)
  {
    this.m_FollowObject = followObject;
    this.m_OriginalScale = scale;
    this.m_Offset = offset;
    this.m_ScaleConfig = scaleConfig;
    if (this.m_ParentCanvas == null)
      this.m_ParentCanvas = Singleton<SkillUIManager>.instance.GetEnemyBarCanvas();
    this.ShowEntity<FalterBarEntityObject>(resID, (CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.SetParent(this.m_ParentCanvas);
      this.BarObject = (BarEntityObjectBase) (this.falterBarObject = (FalterBarEntityObject) entity);
      this.falterBarObject.InitFollowObject(this.m_FollowObject, this.m_Offset, this.m_ParentCanvas);
      this.UpdateScale(true);
      this.SetVisible(false);
      CallBack callBack = cb;
      if (callBack == null)
        return;
      callBack();
    }));
  }

  public override void SetFadeAnimation()
  {
    base.SetFadeAnimation();
    this.falterBarObject = (FalterBarEntityObject) null;
  }

  public void SetFalterAnim(float percent)
  {
    if (!(bool) (Object) this.falterBarObject)
      return;
    this.falterBarObject.SetFalterAnim(percent);
  }

  public void SetFalterEndAnim(float duration)
  {
    if (!(bool) (Object) this.falterBarObject)
      return;
    this.falterBarObject.SetFalterEndAnim(duration);
  }
}
