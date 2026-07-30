// Decompiled with JetBrains decompiler
// Type: RingTriggerComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using GameFramework;
using GameFramework.Pool;
using MEC;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class RingTriggerComponent : EntityComponentBase
{
  public RingTriggerComponent.RingRotation m_Rotation;
  public SharedPFloat m_Radius;
  public SharedPBool m_RadiusScaleWithEntityX;
  public SharedPFloat m_ThickNess;
  public SharedPBool m_ThickNessScaleWithEntityX;
  public SharedPInt m_RingEffectId;
  private CoroutineHandle _timer;
  private HashSet<Collider> _triggerLastFrame;
  private HashSet<Collider> _triggerThisFrame;
  private Collider[] _checkCollidersCache;
  private Collider[] _ringCollidersCache;
  private Collider[] _innerRingCollidersCache;
  private Collider[] _outterRingCollidersCache;
  private Vector3 _entityPos;
  private Quaternion _entityRot;
  private BaseObject _ringEffectGO;
  private float _radius;
  private float _thickNess;
  private bool _isInFixedUpdate;
  private DrawSystemMesh _drawSystemMesh;
  private CoroutineHandle _colliderTimer;
  private float _originShapeRadius;
  private float _radiusValue;
  private float _hickNess;
  private bool _radiusScaleWithEntityXValue;
  private bool _thickNessScaleWithEntityXValue;
  private static readonly int ImpactLayer = 1 << LayerManager.Character | 1 << LayerManager.SubCharacter | 1 << LayerManager.Enemy;

  public override void OnAwake(int uid)
  {
    this.m_Radius?.SafeSetReferenceID(uid);
    this.m_RadiusScaleWithEntityX?.SafeSetReferenceID(uid);
    this.m_ThickNess?.SafeSetReferenceID(uid);
    this.m_ThickNessScaleWithEntityX?.SafeSetReferenceID(uid);
    this.m_RingEffectId?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    RingTriggerComponent triggerComponent = ReferencePool.Acquire<RingTriggerComponent>();
    triggerComponent.m_Rotation = this.m_Rotation;
    triggerComponent.m_Radius = this.m_Radius?.Copy();
    triggerComponent.m_RadiusScaleWithEntityX = this.m_RadiusScaleWithEntityX?.Copy();
    triggerComponent.m_ThickNess = this.m_ThickNess?.Copy();
    triggerComponent.m_ThickNessScaleWithEntityX = this.m_ThickNessScaleWithEntityX?.Copy();
    triggerComponent.m_RingEffectId = this.m_RingEffectId?.Copy();
    return (IComponent) triggerComponent;
  }

  public override void Clear()
  {
    SharedPFloat radius = this.m_Radius;
    if (radius != null)
      ((IReference) radius).Release();
    SharedPBool scaleWithEntityX1 = this.m_RadiusScaleWithEntityX;
    if (scaleWithEntityX1 != null)
      ((IReference) scaleWithEntityX1).Release();
    SharedPFloat thickNess = this.m_ThickNess;
    if (thickNess != null)
      ((IReference) thickNess).Release();
    SharedPBool scaleWithEntityX2 = this.m_ThickNessScaleWithEntityX;
    if (scaleWithEntityX2 != null)
      ((IReference) scaleWithEntityX2).Release();
    SharedPInt ringEffectId = this.m_RingEffectId;
    if (ringEffectId == null)
      return;
    ((IReference) ringEffectId).Release();
  }

  public override bool OnEnter()
  {
    this._triggerLastFrame = new HashSet<Collider>();
    this._triggerThisFrame = new HashSet<Collider>();
    this._checkCollidersCache = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(100);
    this._ringCollidersCache = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(100);
    this._innerRingCollidersCache = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(100);
    this._outterRingCollidersCache = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(100);
    EntityExtension.ShowCommonEntity(this.m_RingEffectId.Value, (TPSFramework.CreateBeObjectSuccessCallback) (ringEffectGo =>
    {
      this._ringEffectGO = (BaseObject) ringEffectGo;
      this._ringEffectGO.gameObject.CustomActive(false);
      this.Init();
      this._timer = Timing.CallContinuously(float.MaxValue, new Action(this.InnerFixedUpdate), MEC.Segment.FixedUpdate);
    }));
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this._timer);
    if (!this._isInFixedUpdate)
      this.Dispose();
    return base.OnExit();
  }

  private void Dispose()
  {
    if ((UnityEngine.Object) this._ringEffectGO == (UnityEngine.Object) null)
      return;
    EntityExtension.HideCommonEntity(this._ringEffectGO);
    this._ringEffectGO = (BaseObject) null;
    this._triggerLastFrame?.Clear();
    this._triggerLastFrame = (HashSet<Collider>) null;
    this._triggerThisFrame?.Clear();
    this._triggerThisFrame = (HashSet<Collider>) null;
    GameFramework.Pool.ArrayPool<Collider>.Shared.Return(this._checkCollidersCache, true);
    GameFramework.Pool.ArrayPool<Collider>.Shared.Return(this._ringCollidersCache, true);
    GameFramework.Pool.ArrayPool<Collider>.Shared.Return(this._innerRingCollidersCache, true);
    GameFramework.Pool.ArrayPool<Collider>.Shared.Return(this._outterRingCollidersCache, true);
    this._checkCollidersCache = (Collider[]) null;
    this._ringCollidersCache = (Collider[]) null;
    this._innerRingCollidersCache = (Collider[]) null;
    this._outterRingCollidersCache = (Collider[]) null;
    Timing.KillCoroutines(this._colliderTimer);
    if (this._drawSystemMesh == null)
      return;
    Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Sphere, this._drawSystemMesh);
    this._drawSystemMesh = (DrawSystemMesh) null;
  }

  private void Init()
  {
    this._radiusValue = this.m_Radius.Value;
    this._hickNess = this.m_ThickNess.Value;
    SharedPBool scaleWithEntityX1 = this.m_RadiusScaleWithEntityX;
    this._radiusScaleWithEntityXValue = scaleWithEntityX1 != null && scaleWithEntityX1.Value;
    SharedPBool scaleWithEntityX2 = this.m_ThickNessScaleWithEntityX;
    this._thickNessScaleWithEntityXValue = scaleWithEntityX2 != null && scaleWithEntityX2.Value;
  }

  private void InnerFixedUpdate()
  {
    this._isInFixedUpdate = true;
    this._triggerLastFrame.Clear();
    foreach (Collider collider in this._triggerThisFrame)
      this._triggerLastFrame.Add(collider);
    this._triggerThisFrame.Clear();
    Transform transform = this.m_EntityObj.transform;
    this._entityPos = transform.position;
    this._entityRot = transform.rotation;
    float x = transform.localScale.x;
    this._radius = this._radiusValue * (this._radiusScaleWithEntityXValue ? x : 1f);
    this._thickNess = this._hickNess * (this._thickNessScaleWithEntityXValue ? x : 1f);
    this.ReDrawRingEffect();
    this.CheckOverlapSphere();
    foreach (Collider collider in this._triggerThisFrame.Where<Collider>((Func<Collider, bool>) (collider => !this._triggerLastFrame.Contains(collider))))
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider>((object) this.m_EntityGO, "OnEntityTriggerEnter", collider);
    foreach (Collider collider in this._triggerLastFrame.Where<Collider>((Func<Collider, bool>) (collider => !this._triggerThisFrame.Contains(collider))))
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider>((object) this.m_EntityGO, "OnEntityTriggerExit", collider);
    if (this.m_Entity.isDestroyed)
      this.Dispose();
    this._isInFixedUpdate = false;
  }

  private bool IsValid(Collider checkCollider, int count)
  {
    if ((UnityEngine.Object) checkCollider == (UnityEngine.Object) null)
      return false;
    bool flag = false;
    for (int index = 0; index < count; ++index)
    {
      if ((UnityEngine.Object) this._innerRingCollidersCache[index] == (UnityEngine.Object) checkCollider)
        flag = true;
    }
    return !flag;
  }

  private void CheckOverlapSphere()
  {
    Vector3 entityPos = this._entityPos;
    float radius = this._radius;
    int count = Physics.OverlapSphereNonAlloc(entityPos, radius - 2f * this._thickNess, this._checkCollidersCache, RingTriggerComponent.ImpactLayer);
    for (int index = 0; index < 10; ++index)
      this._innerRingCollidersCache[index] = count <= index ? (Collider) null : this._checkCollidersCache[index];
    int num = Physics.OverlapSphereNonAlloc(entityPos, radius, this._checkCollidersCache, RingTriggerComponent.ImpactLayer);
    if (GlobalConfig.instance.drawGizmos)
    {
      if (this._drawSystemMesh == null)
      {
        this._drawSystemMesh = DrawInGame.DrawSphere(entityPos, radius, DrawType.Outline, Color.gray);
        this._drawSystemMesh.obj.name = "OverlapSphere";
        if ((bool) (UnityEngine.Object) this._drawSystemMesh.obj.GetComponent<SphereCollider>())
          this._drawSystemMesh.obj.GetComponent<SphereCollider>().isTrigger = true;
        CallBack();
      }
      else
        CallBack();
    }
    if (num <= 0)
      return;
    for (int index = 0; index < num; ++index)
    {
      Collider checkCollider = this._checkCollidersCache[index];
      if (this.IsValid(checkCollider, count))
        this.ThickNessCheckTrigger(checkCollider.transform.position);
    }

    void CallBack()
    {
      if (this._drawSystemMesh == null)
        return;
      Timing.KillCoroutines(this._colliderTimer);
      // ISSUE: method pointer
      this._colliderTimer = Timing.CallDelayed(3f, new Action(this.\u003CCheckOverlapSphere\u003Eg__OnComplete\u007C37_1));
    }
  }

  private void ThickNessCheckTrigger(Vector3 targetPos)
  {
    Vector3 vector = targetPos - this._entityPos;
    switch (this.m_Rotation)
    {
      case RingTriggerComponent.RingRotation.圆环垂直于实体的y轴:
        vector = Vector3.ProjectOnPlane(vector, this.m_EntityObj.transform.up);
        break;
      case RingTriggerComponent.RingRotation.圆环垂直于实体的z轴:
        vector = Vector3.ProjectOnPlane(vector, this.m_EntityObj.transform.forward);
        break;
    }
    Vector3 position = this._entityPos + vector.normalized * this._radius;
    int num = Physics.OverlapSphereNonAlloc(position, this._thickNess, this._checkCollidersCache, RingTriggerComponent.ImpactLayer);
    if (GlobalConfig.instance.drawGizmos && this._drawSystemMesh == null)
    {
      this._drawSystemMesh = DrawInGame.DrawSphere(position, this._thickNess, DrawType.Outline, Color.gray);
      this._drawSystemMesh.obj.name = "RingTrigger";
      if ((bool) (UnityEngine.Object) this._drawSystemMesh.obj.GetComponent<SphereCollider>())
        this._drawSystemMesh.obj.GetComponent<SphereCollider>().isTrigger = true;
      // ISSUE: method pointer
      Timing.CallDelayed(3f, new Action(this.\u003CThickNessCheckTrigger\u003Eg__OnComplete\u007C38_0));
    }
    for (int index = 0; index < num; ++index)
      this._triggerThisFrame.Add(this._checkCollidersCache[index]);
  }

  [CompilerGenerated]
  private void \u003CCheckOverlapSphere\u003Eg__OnComplete\u007C37_1()
  {
    Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Sphere, this._drawSystemMesh);
    this._drawSystemMesh = (DrawSystemMesh) null;
  }

  [CompilerGenerated]
  private void \u003CThickNessCheckTrigger\u003Eg__OnComplete\u007C38_0()
  {
    Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Sphere, this._drawSystemMesh);
    this._drawSystemMesh = (DrawSystemMesh) null;
  }

  private void OnDrawGizmos()
  {
    Gizmos.color = Color.yellow;
    Gizmos.DrawWireSphere(this._entityPos, this._radius);
    Gizmos.DrawWireSphere(this._entityPos, this._radius - 2f * this._thickNess);
  }

  private void ReDrawRingEffect()
  {
    this._ringEffectGO.gameObject.CustomActive(true);
    this._ringEffectGO.CachedTransform.SetPositionAndRotation(this._entityPos, this._entityRot);
    this._ringEffectGO.CachedTransform.localScale = new Vector3(this._radius * 2f, this._ringEffectGO.CachedTransform.localScale.y, this._radius * 2f);
  }

  public enum RingRotation : byte
  {
    圆环垂直于实体的y轴,
    圆环垂直于实体的z轴,
  }
}
