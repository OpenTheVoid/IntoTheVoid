// Decompiled with JetBrains decompiler
// Type: AirFlueComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class AirFlueComponent : EntityComponentBase
{
  public SharedPVector3 direction;
  public SharedPFloat forceMag;
  public SharedPBool scaleByMass;

  public override void OnAwake(int uid)
  {
    this.direction?.SafeSetReferenceID(uid);
    this.forceMag?.SafeSetReferenceID(uid);
    this.scaleByMass?.SafeSetReferenceID(uid);
    MonoEventManager.s_OnApplicationOnDrawGizmos += new ApplicationVoidCallback(this.OnDrawGizmos);
  }

  public override IComponent Copy()
  {
    AirFlueComponent airFlueComponent = ReferencePool.Acquire<AirFlueComponent>();
    airFlueComponent.direction = this.direction?.Copy();
    airFlueComponent.forceMag = this.forceMag?.Copy();
    airFlueComponent.scaleByMass = this.scaleByMass?.Copy();
    return (IComponent) airFlueComponent;
  }

  public override void Clear()
  {
    SharedPVector3 direction = this.direction;
    if (direction != null)
      ((IReference) direction).Release();
    SharedPFloat forceMag = this.forceMag;
    if (forceMag != null)
      ((IReference) forceMag).Release();
    SharedPBool scaleByMass = this.scaleByMass;
    if (scaleByMass == null)
      return;
    ((IReference) scaleByMass).Release();
  }

  public override bool OnEnter()
  {
    this.AirFlueComponentOnEnter();
    return base.OnEnter();
  }

  private void AirFlueComponentOnEnter()
  {
    if (this.Invalid)
      return;
    if (this.direction == null || this.forceMag == null)
    {
      LogManager.ECLogError((EntityComponentBase) this, "AirFlueComponent 组件配置错误");
    }
    else
    {
      Vector3 direction = this.direction.Value;
      float num1 = this.forceMag.Value;
      EventParams.CharacterUnitCache characterUnitCache;
      if (!this.m_Entity.TryGetEventArg<EventParams.CharacterUnitCache>(EntityTriggerType.OnCharacterEnter, out characterUnitCache))
        return;
      CharacterUnit character = characterUnitCache.Character;
      if (character == null)
        return;
      Vector3 vector3 = this.m_EntityObj.transform.TransformDirection(direction);
      Jump ability = character.beObject.CharacterLocomotion.GetAbility<Jump>();
      if (ability != null)
        character.beObject.CharacterLocomotion.TryStopAbility((Ability) ability);
      UltimateCharacterLocomotion characterLocomotion = character.beObject.CharacterLocomotion;
      Vector3 force = vector3 * num1;
      SharedPBool scaleByMass = this.scaleByMass;
      int num2 = scaleByMass != null ? (scaleByMass.Value ? 1 : 0) : 0;
      characterLocomotion.AddForce(force, 1, num2 != 0, true);
    }
  }

  public override bool OnExit()
  {
    MonoEventManager.s_OnApplicationOnDrawGizmos -= new ApplicationVoidCallback(this.OnDrawGizmos);
    return true;
  }

  private void OnDrawGizmos()
  {
    if (this.Invalid || this.direction == null || this.forceMag == null)
      return;
    Transform transform = this.m_EntityObj.transform;
    Vector3 vector3 = transform.TransformDirection(this.direction.Value);
    Vector3 position = transform.position;
    Gizmos.color = Color.yellow;
    Gizmos.DrawLine(position, vector3.normalized * 2f + position);
  }
}
