// Decompiled with JetBrains decompiler
// Type: RigidbodyComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class RigidbodyComponent : EntityComponentBase
{
  public SharedPFloat mass;
  public SharedPFloat drag;
  public SharedPFloat angularDrag;
  public SharedPBool useGravity;
  public SharedPBool isKinematic;
  public SharedPInt timer;
  public SharedPBool ForceSetKinematicFalse;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (RigidbodyComponent));
  private CoroutineHandle _timer;

  public override void EditorInit()
  {
    this.mass = SharedPFloat.Acquire();
    this.drag = SharedPFloat.Acquire();
    this.angularDrag = SharedPFloat.Acquire();
    this.useGravity = SharedPBool.Acquire();
    this.isKinematic = SharedPBool.Acquire();
    this.timer = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.mass?.SafeSetReferenceID(uid);
    this.drag?.SafeSetReferenceID(uid);
    this.angularDrag?.SafeSetReferenceID(uid);
    this.useGravity?.SafeSetReferenceID(uid);
    this.isKinematic?.SafeSetReferenceID(uid);
    this.timer?.SafeSetReferenceID(uid);
    this.ForceSetKinematicFalse?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    RigidbodyComponent rigidbodyComponent = ReferencePool.Acquire<RigidbodyComponent>();
    rigidbodyComponent.mass = this.mass?.Copy();
    rigidbodyComponent.drag = this.drag?.Copy();
    rigidbodyComponent.angularDrag = this.angularDrag?.Copy();
    rigidbodyComponent.useGravity = this.useGravity?.Copy();
    rigidbodyComponent.isKinematic = this.isKinematic?.Copy();
    rigidbodyComponent.timer = this.timer?.Copy();
    rigidbodyComponent.ForceSetKinematicFalse = this.ForceSetKinematicFalse?.Copy();
    return (IComponent) rigidbodyComponent;
  }

  public override void Clear()
  {
    SharedPFloat mass = this.mass;
    if (mass != null)
      ((IReference) mass).Release();
    SharedPFloat drag = this.drag;
    if (drag != null)
      ((IReference) drag).Release();
    SharedPFloat angularDrag = this.angularDrag;
    if (angularDrag != null)
      ((IReference) angularDrag).Release();
    SharedPBool useGravity = this.useGravity;
    if (useGravity != null)
      ((IReference) useGravity).Release();
    SharedPBool isKinematic = this.isKinematic;
    if (isKinematic != null)
      ((IReference) isKinematic).Release();
    SharedPInt timer = this.timer;
    if (timer != null)
      ((IReference) timer).Release();
    SharedPBool setKinematicFalse = this.ForceSetKinematicFalse;
    if (setKinematicFalse == null)
      return;
    ((IReference) setKinematicFalse).Release();
  }

  public override bool OnEnter()
  {
    using (RigidbodyComponent.s_PreparePerfMarker.Auto())
    {
      Rigidbody rigid = this.m_Entity.beObject.gameObject.SafeAddComponent<Rigidbody>();
      rigid.isKinematic = this.isKinematic.Value;
      rigid.useGravity = this.useGravity.Value;
      rigid.mass = this.mass.Value;
      rigid.drag = this.drag.Value;
      rigid.angularDrag = this.angularDrag.Value;
      rigid.velocity = Vector3.zero;
      if (this.timer != null && this.timer.Value != 0)
      {
        this._timer = Timing.CallDelayed((float) this.timer.Value / 1000f, (Action) (() =>
        {
          if ((UnityEngine.Object) rigid != (UnityEngine.Object) null)
            rigid.isKinematic = true;
          SharedPBool setKinematicFalse = this.ForceSetKinematicFalse;
          if ((setKinematicFalse != null ? (setKinematicFalse.Value ? 1 : 0) : 0) == 0)
            return;
          rigid.isKinematic = false;
        }));
      }
      else
      {
        if ((UnityEngine.Object) rigid != (UnityEngine.Object) null)
          rigid.isKinematic = true;
        SharedPBool setKinematicFalse = this.ForceSetKinematicFalse;
        if ((setKinematicFalse != null ? (setKinematicFalse.Value ? 1 : 0) : 0) != 0)
          rigid.isKinematic = false;
      }
    }
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this._timer);
    return base.OnExit();
  }
}
