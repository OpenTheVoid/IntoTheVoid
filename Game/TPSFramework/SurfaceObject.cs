// Decompiled with JetBrains decompiler
// Type: TPSFramework.SurfaceObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Diagnostics;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class SurfaceObject : BaseObject
{
  private SurfaceEntityData entityData;
  public ParticleSystem decalParticle;
  public JZSDecal[] Decal;
  private bool CalLifeTime;
  private float LifeTime;
  private float FadeoutTime;

  public int Id => this.Entity.Id;

  public Transform ParentTransform { get; private set; }

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    this.ParentTransform = this.CachedTransform.parent;
    if (this.Decal == null)
      this.Decal = this.gameObject.GetComponentsInChildren<JZSDecal>();
    if (this.Decal == null)
    {
      this.Decal = new JZSDecal[1];
      this.Decal[0] = this.gameObject.SafeAddComponent<JZSDecal>();
    }
    this.decalParticle = this.gameObject.GetComponentInChildren<ParticleSystem>();
  }

  public void RefreshDecal(int resID, bool fadeOut, float lifeTime, float fadeoutTime)
  {
    if (this.Decal == null)
      this.Decal = this.gameObject.GetComponentsInChildren<JZSDecal>();
    ResAsset data = Singleton<EffectManager>.GetInstance().GetData(resID);
    int num = 0;
    if ((Object) data != (Object) null)
      num = data.delayDestoryTimer;
    this.CalLifeTime = true;
    this.LifeTime = lifeTime + (float) num / 1000f + fadeoutTime;
    this.FadeoutTime = fadeoutTime;
    foreach (JZSDecal jzsDecal in this.Decal)
      jzsDecal.RefreshDecal(fadeOut, lifeTime + (float) num / 1000f, fadeoutTime);
  }

  public void EmitParams(ParticleSystem.EmitParams emitParams)
  {
    this.decalParticle.Emit(emitParams, 1);
  }

  private void Recycle()
  {
    if (this.entityData == null)
      return;
    Singleton<SurfaceManager>.instance.AddRecycleSurfaceObject(this.entityData);
    this.entityData = (SurfaceEntityData) null;
  }

  protected internal override void OnPreLoad(object userData) => base.OnPreLoad(userData);

  protected internal override void OnShow(object userData)
  {
    base.OnShow(userData);
    if (!(userData is SurfaceEntityData surfaceEntityData))
      return;
    this.entityData = surfaceEntityData;
    surfaceEntityData.BeObject = this;
    this.CachedTransform.SetLocalPositionAndRotation(this.entityData.Position, this.entityData.Rotation);
    if (surfaceEntityData == null)
      return;
    CreateSurfaceSuccessCallback onShowEntity = surfaceEntityData.OnShowEntity;
    if (onShowEntity == null)
      return;
    onShowEntity(this);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public void SetName(int id)
  {
    this.Name = GameFramework.Utility.Text.Format<string>("[Entity {0}]", this.Id.ToString());
  }

  protected internal override void OnHide(bool isShutdown, object userData)
  {
    if (!((Object) this.ParentTransform != (Object) null) || !((Object) this.ParentTransform.gameObject != (Object) null) || !((Object) this.CachedTransform != (Object) null))
      return;
    this.CachedTransform.SetParent(this.ParentTransform);
    base.OnHide(isShutdown, userData);
  }

  public void HideOn() => EntityExtension.HideSurface((BaseObject) this);

  protected internal override void OnUpdate(float elapseSeconds, float realElapseSeconds)
  {
    base.OnUpdate(elapseSeconds, realElapseSeconds);
    if (!this.CalLifeTime)
      return;
    if ((double) this.LifeTime <= 0.0)
    {
      this.Recycle();
      this.CalLifeTime = false;
    }
    this.LifeTime -= elapseSeconds;
  }

  protected internal override void OnRecycle() => base.OnRecycle();
}
