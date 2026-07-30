// Decompiled with JetBrains decompiler
// Type: CommonDirectionChooseComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Utility;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
public class CommonDirectionChooseComponent : CommonComponentBase
{
  public DirectionType m_DirectionType;
  public SharedPBool m_SetFallbackDir;
  public DirectionType m_FallbackDirType;
  public SharedPBool m_UseLocal;
  public SharedPVector3 m_DirectionOffset;
  public SharedPVector3 R_Dir;

  public override void OnAwake(int uid)
  {
    this.m_SetFallbackDir?.SafeSetReferenceID(uid);
    this.m_UseLocal?.SafeSetReferenceID(uid);
    this.m_DirectionOffset?.SafeSetReferenceID(uid);
    this.R_Dir?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonDirectionChooseComponent directionChooseComponent = ReferencePool.Acquire<CommonDirectionChooseComponent>();
    directionChooseComponent.m_DirectionType = this.m_DirectionType;
    directionChooseComponent.m_SetFallbackDir = this.m_SetFallbackDir?.Copy();
    directionChooseComponent.m_FallbackDirType = this.m_FallbackDirType;
    directionChooseComponent.m_UseLocal = this.m_UseLocal?.Copy();
    directionChooseComponent.m_DirectionOffset = this.m_DirectionOffset?.Copy();
    directionChooseComponent.R_Dir = this.R_Dir?.Copy();
    return (IComponent) directionChooseComponent;
  }

  public override void Clear()
  {
    SharedPBool setFallbackDir = this.m_SetFallbackDir;
    if (setFallbackDir != null)
      ((IReference) setFallbackDir).Release();
    SharedPBool useLocal = this.m_UseLocal;
    if (useLocal != null)
      ((IReference) useLocal).Release();
    SharedPVector3 directionOffset = this.m_DirectionOffset;
    if (directionOffset != null)
      ((IReference) directionOffset).Release();
    SharedPVector3 rDir = this.R_Dir;
    if (rDir == null)
      return;
    ((IReference) rDir).Release();
  }

  public override bool OnEnter()
  {
    switch (this.Type)
    {
      case ComponentType.Entity:
        this.Invoke(this.Self.OriginalCreator, this.Self, (BeUnit) null);
        break;
      case ComponentType.SKill:
        this.Invoke(this.Self.OriginalCreator, this.Self, (BeUnit) null);
        break;
      case ComponentType.Buff:
        this.Invoke(this.Self.OriginalCreator, this.Self, ((BuffUnit) this.Self).Target?.GetBeUnit());
        break;
    }
    return base.OnEnter();
  }

  public bool Invoke(BeUnit caster, BaseUnit self, BeUnit target)
  {
    if (self == null)
    {
      Debug.LogError((object) $"self == null id：{this.OwnerExcelID}");
      return false;
    }
    if (caster == null)
    {
      Debug.LogError((object) $"caster == null id：{this.OwnerExcelID}");
      return false;
    }
    SharedPBool setFallbackDir = this.m_SetFallbackDir;
    bool returnDefaultDir = setFallbackDir != null && !setFallbackDir.Value;
    Vector3 resultDir;
    if (!CommonDirectionChooseComponent.DirectionMapper(caster, self, this.m_DirectionType, returnDefaultDir, out resultDir, Vector3.zero))
      CommonDirectionChooseComponent.DirectionMapper(caster, self, this.m_FallbackDirType, true, out resultDir, Vector3.zero);
    SharedPBool useLocal = this.m_UseLocal;
    if ((useLocal != null ? (useLocal.Value ? 1 : 0) : 0) != 0)
    {
      Transform transform;
      switch (self)
      {
        case BuffUnit _:
          transform = target.beObject.transform;
          break;
        case EntityUnit entityUnit:
          transform = entityUnit.beObject.transform;
          break;
        case SkillUnitBase _:
          transform = caster.beObject.transform;
          break;
        default:
          return false;
      }
      Vector3 vector3_1 = transform.InverseTransformDirection(resultDir);
      SharedPVector3 directionOffset = this.m_DirectionOffset;
      Vector3 vector3_2 = directionOffset != null ? directionOffset.Value : Vector3.zero;
      Vector3 direction = vector3_1 + vector3_2;
      this.R_Dir.Value = transform.TransformDirection(direction);
    }
    else
    {
      SharedPVector3 rDir = this.R_Dir;
      Vector3 vector3_3 = resultDir;
      Vector3? nullable = this.m_DirectionOffset?.Value;
      Vector3 vector3_4 = (nullable.HasValue ? new Vector3?(vector3_3 + nullable ?? default) : new Vector3?()) ?? Vector3.zero;
      rDir.Value = vector3_4;
    }
    return true;
  }

  public static bool DirectionMapper(
    BeUnit caster,
    BaseUnit self,
    DirectionType dirType,
    bool returnDefaultDir,
    out Vector3 resultDir,
    Vector3 startPos)
  {
    resultDir = Vector3.zero;
    switch (dirType)
    {
      case DirectionType.玩家准星朝向:
        resultDir = !Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle || !(caster is CharacterUnit unit) || unit.Invalid() ? TPS.RunTime.Utility.CrossDirection() : unit.CrossDirection();
        break;
      case DirectionType.玩家身体朝向:
        CharacterObject character1 = Singleton<GameGlobalManager>.GetInstance().Character;
        if ((Object) character1 != (Object) null)
        {
          resultDir = character1.GetPointGameObject(TPSData.PointType.chest).transform.forward;
          break;
        }
        break;
      case DirectionType.玩家面部朝向:
        CharacterObject character2 = Singleton<GameGlobalManager>.GetInstance().Character;
        if ((Object) character2 != (Object) null)
        {
          resultDir = character2.GetPointGameObject(TPSData.PointType.head).transform.forward;
          break;
        }
        break;
      case DirectionType.Entity正前方:
        if (self is EntityUnit entityUnit1 && (Object) entityUnit1.beObject != (Object) null)
        {
          resultDir = entityUnit1.beObject.transform.forward;
          break;
        }
        LogManager.UnitLogError(self, "@策划：配置了[Entity正前方] (原[自身正前方]) 但自身不是entity");
        goto case DirectionType.玩家准星朝向;
      case DirectionType.玩家朝攻击目标方向:
        SelfObject characterObj1 = Singleton<CharacterManager>.instance.CharacterObj;
        if ((Object) characterObj1 != (Object) null)
        {
          BeUnit attackTarget = characterObj1.GetAttackTarget();
          if (attackTarget != null && !attackTarget.Invalid())
          {
            resultDir = attackTarget.beObject.transform.position - characterObj1.transform.position;
            break;
          }
          goto case DirectionType.玩家准星朝向;
        }
        goto case DirectionType.玩家准星朝向;
      case DirectionType.Entity正右方:
        if (self is EntityUnit entityUnit2 && (Object) entityUnit2.beObject != (Object) null)
        {
          resultDir = entityUnit2.beObject.transform.right;
          break;
        }
        LogManager.UnitLogError(self, "@策划：配置了[Entity正右方] (原[自身正右方]) 但自身不是entity");
        goto case DirectionType.玩家准星朝向;
      case DirectionType.施法者朝攻击目标方向:
        BeUnit unitByType = CommonGetUnitComponent.GetUnitByType(caster, self, TargetType.当前攻击目标);
        if (unitByType != null)
        {
          resultDir = unitByType.beObject.transform.position - caster.beObject.transform.position;
          break;
        }
        break;
      case DirectionType.摇杆输入方向:
        SelfObject characterObj2 = Singleton<CharacterManager>.instance.CharacterObj;
        if ((Object) characterObj2 != (Object) null)
        {
          UltimateCharacterLocomotionHandler locomotionHandler = characterObj2.CharacterLocomotionHandler;
          PlayerInput getPlayerInput = locomotionHandler.getPlayerInput;
          float axis1 = getPlayerInput.GetAxis(locomotionHandler.HorizontalInputName);
          float axis2 = getPlayerInput.GetAxis(locomotionHandler.ForwardInputName);
          if ((double) Mathf.Abs(axis1) > 1.4012984643248171E-45 || (double) Mathf.Abs(axis2) > 1.4012984643248171E-45)
          {
            Vector3 right = UnityEngineUtility.FindCamera(characterObj2.gameObject).transform.right;
            Vector3 vector3 = Quaternion.AngleAxis(-90f, Vector3.up) * right;
            resultDir = right * axis1 + vector3 * axis2;
            break;
          }
          goto case DirectionType.玩家准星朝向在水平面的投影;
        }
        break;
      case DirectionType.施法者正前方:
        resultDir = caster == null || caster.EntityReleased ? Vector3.forward : caster.beObject.transform.forward;
        break;
      case DirectionType.玩家准星朝向在水平面的投影:
        resultDir = TPS.RunTime.Utility.CrossDirection();
        resultDir.y = 0.0f;
        resultDir = resultDir.normalized;
        break;
      case DirectionType.施法者正后方:
        resultDir = caster == null || caster.EntityReleased ? Vector3.forward : caster.beObject.transform.rotation * Vector3.back;
        break;
      case DirectionType.指向准心点:
        int impactLayers = ~(1 << LayerMask.NameToLayer("Character") | 1 << LayerMask.NameToLayer("cs") | 1 << LayerMask.NameToLayer("Default"));
        resultDir = TPS.RunTime.Utility.GetFireDirection(startPos, (LayerMask) impactLayers);
        break;
      case DirectionType.施法者朝实体方向:
        if (self is EntityUnit entityUnit3)
        {
          resultDir = caster == null || caster.isDestroyed || (Object) caster.beObject == (Object) null ? Vector3.forward : entityUnit3.beObject.transform.position - caster.beObject.transform.position;
          break;
        }
        break;
      case DirectionType.施法者朝实体方向在水平面的投影:
        if (self is EntityUnit entityUnit4)
        {
          if (caster == null || caster.isDestroyed || (Object) caster.beObject == (Object) null)
          {
            resultDir = Vector3.forward;
            break;
          }
          resultDir = entityUnit4.beObject.transform.position - caster.beObject.transform.position;
          resultDir.y = 0.0f;
          resultDir = resultDir.normalized;
          break;
        }
        break;
      case DirectionType.实体朝施法者方向:
        if (self is EntityUnit entityUnit5)
        {
          resultDir = caster == null || caster.isDestroyed || (Object) caster.beObject == (Object) null ? Vector3.forward : caster.beObject.transform.position - entityUnit5.beObject.transform.position;
          break;
        }
        break;
      case DirectionType.实体朝施法者方向在水平面的投影:
        if (self is EntityUnit entityUnit6)
        {
          if (caster == null || caster.isDestroyed || (Object) caster.beObject == (Object) null)
          {
            resultDir = Vector3.forward;
            break;
          }
          resultDir = caster.beObject.transform.position - entityUnit6.beObject.transform.position;
          resultDir.y = 0.0f;
          resultDir = resultDir.normalized;
          break;
        }
        break;
      case DirectionType.摇杆输入方向无输入则是当前单位朝向:
        SelfObject characterObj3 = Singleton<CharacterManager>.instance.CharacterObj;
        if ((Object) characterObj3 != (Object) null)
        {
          UltimateCharacterLocomotionHandler locomotionHandler = characterObj3.CharacterLocomotionHandler;
          PlayerInput getPlayerInput = locomotionHandler.getPlayerInput;
          float axis3 = getPlayerInput.GetAxis(locomotionHandler.HorizontalInputName);
          float axis4 = getPlayerInput.GetAxis(locomotionHandler.ForwardInputName);
          if ((double) Mathf.Abs(axis3) > 1.4012984643248171E-45 || (double) Mathf.Abs(axis4) > 1.4012984643248171E-45)
          {
            Camera mainCamera = Singleton<CameraManager>.GetInstance().MainCamera;
            if (!((Object) mainCamera == (Object) null))
            {
              Vector3 right = mainCamera.transform.right;
              Vector3 vector3 = Quaternion.AngleAxis(-90f, Vector3.up) * right;
              resultDir = right * axis3 + vector3 * axis4;
              break;
            }
            goto case DirectionType.施法者正前方;
          }
          goto case DirectionType.施法者正前方;
        }
        break;
      default:
        if (!returnDefaultDir)
          return false;
        resultDir = !(caster is CharacterUnit) ? CommonComponentBase.GetOwner(caster, self, (BeUnit) null).beObject.transform.forward : TPS.RunTime.Utility.CrossDirection();
        return true;
    }
    return true;
  }
}
