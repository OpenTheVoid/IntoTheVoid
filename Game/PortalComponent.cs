// Decompiled with JetBrains decompiler
// Type: PortalComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Character;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class PortalComponent : EntityComponentBase
{
  public SharedPVector3 TargetPos;

  public override void OnAwake(int uid) => this.TargetPos?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    PortalComponent portalComponent = ReferencePool.Acquire<PortalComponent>();
    portalComponent.TargetPos = this.TargetPos?.Copy();
    return (IComponent) portalComponent;
  }

  public override void Clear()
  {
    SharedPVector3 targetPos = this.TargetPos;
    if (targetPos == null)
      return;
    ((IReference) targetPos).Release();
  }

  public override bool OnEnter()
  {
    if (this.TargetPos == null)
      return false;
    SelfUnit character = Singleton<CharacterManager>.GetInstance().Character;
    if (character == null || (Object) character.beObject == (Object) null)
      return false;
    UltimateCharacterLocomotion characterLocomotion = character.beObject.CharacterLocomotion;
    if ((Object) characterLocomotion != (Object) null)
    {
      Vector3 vector3 = this.TargetPos.Value - character.beObject.transform.position;
      character.beObject.CameraAddPositionForce(-vector3);
      characterLocomotion.SetPosition(this.TargetPos.Value, false);
    }
    return base.OnEnter();
  }
}
