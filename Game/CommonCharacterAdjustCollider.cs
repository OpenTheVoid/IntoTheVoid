// Decompiled with JetBrains decompiler
// Type: CommonCharacterAdjustCollider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Character;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonCharacterAdjustCollider : CommonComponentBase
{
  public SharedPBool Trigger;
  public SharedPVector3 Center;
  public SharedPFloat Radius;
  public SharedPFloat Height;
  public SharedPBool Revert;
  private bool revert;
  private bool isTrigger;
  private Vector3 center;
  private float height;
  private float radius;
  private CapsuleCollider capsuleCollider;
  private CapsuleColliderPositioner _capsuleColliderPositioner;

  public override void EditorInit()
  {
    this.Trigger = SharedPBool.Acquire();
    this.Center = SharedPVector3.Acquire();
    this.Radius = SharedPFloat.Acquire();
    this.Height = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.Trigger?.SafeSetReferenceID(uid);
    this.Center?.SafeSetReferenceID(uid);
    this.Radius?.SafeSetReferenceID(uid);
    this.Height?.SafeSetReferenceID(uid);
    this.Revert?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCharacterAdjustCollider characterAdjustCollider = ReferencePool.Acquire<CommonCharacterAdjustCollider>();
    characterAdjustCollider.Trigger = this.Trigger?.Copy();
    characterAdjustCollider.Center = this.Center?.Copy();
    characterAdjustCollider.Radius = this.Radius?.Copy();
    characterAdjustCollider.Height = this.Height?.Copy();
    characterAdjustCollider.Revert = this.Revert?.Copy();
    return (IComponent) characterAdjustCollider;
  }

  public override void Clear()
  {
    SharedPBool trigger = this.Trigger;
    if (trigger != null)
      ((IReference) trigger).Release();
    SharedPVector3 center = this.Center;
    if (center != null)
      ((IReference) center).Release();
    SharedPFloat radius = this.Radius;
    if (radius != null)
      ((IReference) radius).Release();
    SharedPFloat height = this.Height;
    if (height != null)
      ((IReference) height).Release();
    SharedPBool revert = this.Revert;
    if (revert == null)
      return;
    ((IReference) revert).Release();
  }

  public override bool OnEnter()
  {
    if (!(this.Owner is CharacterUnit owner))
      return false;
    CharacterObject beObject = owner.beObject;
    if ((Object) beObject == (Object) null || (Object) beObject.HurtBox == (Object) null)
      return false;
    this.capsuleCollider = beObject.HurtBox.hurtCollider as CapsuleCollider;
    if ((Object) this.capsuleCollider == (Object) null)
      return false;
    this._capsuleColliderPositioner = beObject.GetComponentInChildren<CapsuleColliderPositioner>();
    if ((Object) this._capsuleColliderPositioner == (Object) null)
      return false;
    SharedPBool revert = this.Revert;
    this.revert = revert != null && revert.Value;
    if (this.revert)
    {
      this.isTrigger = this.capsuleCollider.isTrigger;
      this.center = this.capsuleCollider.center;
      this.radius = this.capsuleCollider.radius;
      this.height = this.capsuleCollider.height;
    }
    this.capsuleCollider.isTrigger = this.Trigger.Value;
    this.capsuleCollider.center = this.Center.Value;
    this.capsuleCollider.radius = this.Radius.Value;
    this.capsuleCollider.height = this.Height.Value;
    this._capsuleColliderPositioner.HeightOverride = this.Height.Value;
    return true;
  }

  public override bool OnExit()
  {
    if ((Object) this.capsuleCollider == (Object) null || this.Owner.Invalid())
      return false;
    if (this.revert)
    {
      this.capsuleCollider.isTrigger = this.isTrigger;
      this.capsuleCollider.center = this.center;
      this.capsuleCollider.radius = this.radius;
      this.capsuleCollider.height = this.height;
      this._capsuleColliderPositioner.HeightOverride = this.height;
    }
    return true;
  }
}
