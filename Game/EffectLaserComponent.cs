// Decompiled with JetBrains decompiler
// Type: EffectLaserComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using System.Runtime.CompilerServices;

using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class EffectLaserComponent : LaserCompentBase_Ze
{
  public SharedPVector3 m_Scale;
  private EffectObject lineEffect;

  public override void OnAwake(int uid)
  {
    base.OnAwake(uid);
    this.m_Scale?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EffectLaserComponent com = ReferencePool.Acquire<EffectLaserComponent>();
    com.m_Scale = this.m_Scale?.Copy();
    this.CopyComp((LaserCompentBase_Ze) com);
    return (IComponent) com;
  }

  public override void Clear()
  {
    SharedPVector3 scale = this.m_Scale;
    if (scale != null)
      ((IReference) scale).Release();
    base.Clear();
  }

  public override bool OnEnter()
  {
    this.isDone = false;
    this.CreateLinkEffect();
    return true;
  }

  public override bool OnExit()
  {
    this.OnDispose();
    return true;
  }

  private void CreateLinkEffect()
  {
    if (this.m_LineEffectID == null || this.m_LineEffectID.Value <= 0)
      return;
    int num = this.m_LineEffectID.Value;
    EffectCompose effectCompose = new EffectCompose();
    effectCompose.ExcelID = num;
    effectCompose.Position = this.m_EntityObj.transform.position;
    effectCompose.Rotation = Quaternion.identity;
    ref EffectCompose local = ref effectCompose;
    SharedPVector3 scale = this.m_Scale;
    Vector3 vector3 = scale != null ? scale.Value : Vector3.one;
    local.Scale = vector3;
    effectCompose.Independent = true;
    effectCompose.ForceFollow = false;
    effectCompose.Parent = (GameObject) null;
    effectCompose.ForceFollowObject = (GameObject) null;
    effectCompose.PosOffset = Vector3.zero;
    effectCompose.DurationTime = -1f;
    effectCompose.FollowRotation = false;
    effectCompose.OriginalCreator = (BeUnit) this.m_Entity;
    EffectCompose compose = effectCompose;
    // ISSUE: method pointer
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.\u003CCreateLinkEffect\u003Eg__CallBack\u007C7_0));
  }

  [CompilerGenerated]
  private void \u003CCreateLinkEffect\u003Eg__CallBack\u007C7_0(EffectObject effectObject)
  {
    if (!((UnityEngine.Object) effectObject))
      return;
    if (this.isDone)
    {
      Singleton<EffectManager>.instance.RecycleEffect(effectObject.gameObject);
    }
    else
    {
      this.lineEffect = effectObject;
      this.LaserLaunch();
    }
  }

  private void LaserLaunch()
  {
    float num = this.m_LifeTime.Value / 1000f;
    this.raycastHandle = Timing.CallPeriodicallyAwake((double) num < 0.0 ? float.MaxValue : num, 0.0f, new Action(this.Update), new Action(this.OnDispose), MEC.Segment.LateUpdate);
  }

  private void Update()
  {
    Vector3 vec1;
    int num = this.GetStartPos(out vec1) ? 1 : 0;
    Vector3 vec2;
    bool endPos = this.GetEndPos(out vec2);
    if (num == 0 || !endPos)
    {
      this.OnDispose();
    }
    else
    {
      Vector3 vector3_1 = vec2 - vec1;
      this.lineEffect.CachedTransform.position = vec1;
      SharedPVector3 scale = this.m_Scale;
      Vector3 vector3_2 = scale != null ? scale.Value : this.lineEffect.CachedTransform.localScale;
      vector3_2 = new Vector3(vector3_2.x, vector3_2.y, vector3_1.magnitude);
      this.lineEffect.CachedTransform.localScale = vector3_2;
    }
  }

  private void OnDispose()
  {
    if ((bool) (UnityEngine.Object) this.lineEffect)
      Singleton<EffectManager>.instance.RecycleEffect(this.lineEffect.gameObject);
    Timing.KillCoroutines(this.raycastHandle);
    this.isDone = true;
  }
}
