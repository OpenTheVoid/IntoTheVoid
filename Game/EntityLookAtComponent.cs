// Decompiled with JetBrains decompiler
// Type: EntityLookAtComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Utility;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
public class EntityLookAtComponent : EntityComponentBase
{
  public DirectionType m_DirectionType;
  public SharedPBeUnit TargetBeUnit;
  public SharedPInt LifeTime;
  public SharedPVector3 R_Direction;
  private CoroutineHandle _timer;

  public override void OnAwake(int uid)
  {
    this.LifeTime?.SafeSetReferenceID(uid);
    this.R_Direction?.SafeSetReferenceID(uid);
    this.TargetBeUnit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EntityLookAtComponent entityLookAtComponent = ReferencePool.Acquire<EntityLookAtComponent>();
    entityLookAtComponent.m_DirectionType = this.m_DirectionType;
    entityLookAtComponent.LifeTime = this.LifeTime?.Copy();
    entityLookAtComponent.R_Direction = this.R_Direction?.Copy();
    entityLookAtComponent.TargetBeUnit = this.TargetBeUnit?.Copy();
    return (IComponent) entityLookAtComponent;
  }

  public override void Clear()
  {
    SharedPInt lifeTime = this.LifeTime;
    if (lifeTime != null)
      ((IReference) lifeTime).Release();
    SharedPVector3 rDirection = this.R_Direction;
    if (rDirection != null)
      ((IReference) rDirection).Release();
    SharedPBeUnit targetBeUnit = this.TargetBeUnit;
    if (targetBeUnit == null)
      return;
    ((IReference) targetBeUnit).Release();
  }

  public override bool OnEnter()
  {
    Vector3 direction = new Vector3();
    SharedPInt lifeTime = this.LifeTime;
    int maxValue = lifeTime != null ? lifeTime.Value : 0;
    if (maxValue == -1)
      maxValue = int.MaxValue;
    Timing.KillCoroutines(this._timer);
    this._timer = Timing.CallContinuously((float) maxValue, new Action(__onUpdate));
    return base.OnEnter();

    void __onUpdate()
    {
      this.GetMoveDirection(this.m_DirectionType, ref direction);
      this.m_EntityObj.transform.forward = direction;
      if (this.R_Direction == null)
        return;
      this.R_Direction.Value = direction.normalized;
    }
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this._timer);
    return base.OnExit();
  }

  private bool GetMoveDirection(DirectionType type, ref Vector3 direction)
  {
    switch (type)
    {
      case DirectionType.玩家准星朝向:
        direction = TPS.RunTime.Utility.CrossDirection();
        return true;
      case DirectionType.玩家身体朝向:
        direction = Singleton<CharacterManager>.instance.CharacterObj.GetPointGameObject(TPSData.PointType.chest).transform.forward;
        return true;
      case DirectionType.玩家面部朝向:
        direction = Singleton<CharacterManager>.instance.CharacterObj.GetPointGameObject(TPSData.PointType.head).transform.forward;
        return true;
      case DirectionType.Entity正前方:
        direction = this.m_EntityObj.transform.forward;
        return true;
      case DirectionType.玩家朝攻击目标方向:
        SelfObject characterObj1 = Singleton<CharacterManager>.instance.CharacterObj;
        BeUnit attackTarget1 = characterObj1.GetAttackTarget();
        if (attackTarget1 == null || attackTarget1.Invalid())
          return false;
        direction = attackTarget1.beObject.transform.position - characterObj1.transform.position;
        return true;
      case DirectionType.Entity正右方:
        direction = this.m_EntityObj.transform.right;
        return true;
      case DirectionType.施法者朝攻击目标方向:
        BeObject beObject = this.m_Entity.OriginalCreator.beObject;
        BeUnit attackTarget2 = beObject.GetAttackTarget();
        if (attackTarget2 == null || attackTarget2.Invalid())
          return false;
        direction = attackTarget2.beObject.transform.position - beObject.transform.position;
        return true;
      case DirectionType.摇杆输入方向:
        SelfObject characterObj2 = Singleton<CharacterManager>.instance.CharacterObj;
        UltimateCharacterLocomotionHandler locomotionHandler = characterObj2.CharacterLocomotionHandler;
        PlayerInput getPlayerInput = locomotionHandler.getPlayerInput;
        float axis1 = getPlayerInput.GetAxis(locomotionHandler.HorizontalInputName);
        float axis2 = getPlayerInput.GetAxis(locomotionHandler.ForwardInputName);
        if ((double) Mathf.Abs(axis1) > 1.4012984643248171E-45 || (double) Mathf.Abs(axis2) > 1.4012984643248171E-45)
        {
          Vector3 right = UnityEngineUtility.FindCamera(characterObj2.gameObject).transform.right;
          Vector3 vector3 = Quaternion.AngleAxis(-90f, Vector3.up) * right;
          direction = right * axis1 + vector3 * axis2;
          return true;
        }
        goto case DirectionType.玩家准星朝向在水平面的投影;
      case DirectionType.施法者正前方:
        direction = this.m_Entity.OriginalCreator.beObject.transform.forward;
        return true;
      case DirectionType.玩家准星朝向在水平面的投影:
        direction = TPS.RunTime.Utility.CrossDirection();
        direction.y = 0.0f;
        direction = direction.normalized;
        return true;
      case DirectionType.实体朝向玩家在水平面的投影:
        SelfObject characterObj3 = Singleton<CharacterManager>.instance.CharacterObj;
        if (!(bool) (UnityEngine.Object) characterObj3 || !(bool) (UnityEngine.Object) this.m_EntityObj)
          return false;
        direction = characterObj3.transform.position - this.m_EntityObj.transform.position;
        direction.y = 0.0f;
        return true;
      case DirectionType.施法者朝实体方向:
        BeUnit originalCreator1 = this.m_Entity.OriginalCreator;
        if (originalCreator1 == null || originalCreator1.isDestroyed || (UnityEngine.Object) originalCreator1.beObject == (UnityEngine.Object) null)
        {
          LogManager.LogError("@策划：[施法者正前方] caster == null !!! ");
          direction = Vector3.forward;
          return false;
        }
        direction = this.m_EntityObj.transform.position - originalCreator1.beObject.transform.position;
        return true;
      case DirectionType.施法者朝实体方向在水平面的投影:
        BeUnit originalCreator2 = this.m_Entity.OriginalCreator;
        if (originalCreator2 == null || originalCreator2.isDestroyed || (UnityEngine.Object) originalCreator2.beObject == (UnityEngine.Object) null)
        {
          LogManager.LogError("@策划：[施法者正前方] caster == null !!! ");
          direction = Vector3.forward;
          return false;
        }
        direction = this.m_EntityObj.transform.position - originalCreator2.beObject.transform.position;
        direction.y = 0.0f;
        return true;
      case DirectionType.实体朝施法者方向:
        BeUnit originalCreator3 = this.m_Entity.OriginalCreator;
        if (originalCreator3 == null || originalCreator3.isDestroyed || (UnityEngine.Object) originalCreator3.beObject == (UnityEngine.Object) null)
        {
          LogManager.LogError("@策划：[施法者正前方] caster == null !!! ");
          direction = Vector3.forward;
          return false;
        }
        direction = originalCreator3.beObject.transform.position - this.m_EntityObj.transform.position;
        return true;
      case DirectionType.实体朝施法者方向在水平面的投影:
        BeUnit originalCreator4 = this.m_Entity.OriginalCreator;
        if (originalCreator4 == null || originalCreator4.isDestroyed || (UnityEngine.Object) originalCreator4.beObject == (UnityEngine.Object) null)
        {
          LogManager.LogError("@策划：[施法者正前方] caster == null !!! ");
          direction = Vector3.forward;
          return false;
        }
        direction = originalCreator4.beObject.transform.position - this.m_EntityObj.transform.position;
        direction.y = 0.0f;
        return true;
      case DirectionType.动态目标:
        if (this.TargetBeUnit == null || this.TargetBeUnit.Value == null || (UnityEngine.Object) this.TargetBeUnit.Value.beObject == (UnityEngine.Object) null)
          return false;
        direction = this.TargetBeUnit.Value.beObject.GetPointPos(TPSData.PointType.chest) - this.m_EntityObj.transform.position;
        return true;
      default:
        Debug.LogError((object) "方向配置错误：没有指定方向类型");
        return false;
    }
  }
}
