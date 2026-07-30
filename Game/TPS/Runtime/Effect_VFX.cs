// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Effect_VFX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using System.Collections.Generic;
using TPS.RunTime.Skill;
using TPSFramework;
using UnityEngine;
using UnityEngine.Pool;

#nullable disable
namespace TPS.RunTime;

public class Effect_VFX : EffectComponent
{
  public bool BeScaleAffected;
  public int effect;
  public TPSData.PointType PointType;
  public Vector3 effectPositionOffset;
  public float effectTime;
  public Vector3 effectDirection;
  public Vector3 scale = new Vector3(1f, 1f, 1f);
  public bool independent;
  public EffectRotationType directionType;
  public bool ForceFollow;
  public bool FollowRotation;
  public bool ExitHideEffect;
  public bool ScaleByFollow;
  public bool FollowScale;
  private List<EffectData> _effectData;

  public override void Enter(GameObject ownerObj)
  {
  }

  public override void Exit(GameObject ownerObj)
  {
  }

  public override void OnSkillEnd(GameObject ownerObj, SkillUnitBase skillUnitBase)
  {
    if (!this.ExitHideEffect || this._effectData == null)
      return;
    for (int index = this._effectData.Count - 1; index >= 0; --index)
    {
      EffectData effectData = this._effectData[index];
      Singleton<EffectManager>.GetInstance().RecycleEffect(effectData);
      this._effectData.RemoveAt(index);
    }
    this._effectData.Clear();
  }

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    if (this._effectData == null)
      this._effectData = CollectionPool<List<EffectData>, EffectData>.Get();
    float effectTime = this.effectTime;
    BeObject beObject = ownerObj.TryGetBeObject();
    if ((Object) beObject == (Object) null)
      beObject = (BeObject) Singleton<CharacterManager>.GetInstance().Character.beObject;
    Vector3 pointPos = beObject.GetPointPos(this.PointType);
    GameObject pointGameObject = beObject.GetPointGameObject(this.PointType);
    Quaternion rotation = this.GetRotation(beObject);
    if (!this.BeScaleAffected)
      speed = 1f;
    GameObject gameObject = !this.independent ? pointGameObject : (GameObject) null;
    Vector3 vector3 = this.scale;
    if (this.ScaleByFollow)
      vector3 = new Vector3(this.scale.x * pointGameObject.transform.localScale.x, this.scale.y * pointGameObject.transform.localScale.y, this.scale.z * pointGameObject.transform.localScale.z);
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = this.effect,
      Position = pointPos,
      Rotation = rotation,
      Scale = vector3,
      Independent = this.independent,
      ForceFollow = this.ForceFollow,
      Parent = gameObject,
      ForceFollowObject = pointGameObject,
      PosOffset = this.effectPositionOffset,
      DurationTime = effectTime / 1000f,
      OriginalCreator = ownerObj.TryGetBeUnit(),
      Speed = speed,
      FollowRotation = this.FollowRotation,
      FollowScale = this.FollowScale
    };
    EffectData effectByIdAsync = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
    if (effectByIdAsync == null)
      return;
    BeUnit beUnit = ownerObj.TryGetBeUnit();
    SkillUnitBase outSkillUnit;
    Singleton<SkillManager>.instance.TryGetSkill(this.SkillID, beUnit, out outSkillUnit);
    Singleton<EffectManager>.instance.AddIndependentEffects((BaseUnit) outSkillUnit, beUnit, this.effect, effectByIdAsync, ComponentType.SKill);
    this._effectData.Add(effectByIdAsync);
  }

  private Quaternion GetRotation(BeObject beObject)
  {
    Quaternion rotation = Quaternion.identity;
    switch (this.directionType)
    {
      case EffectRotationType.玩家准星朝向:
        rotation = !Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle || !(beObject is CharacterObject characterObject1) ? Quaternion.LookRotation(Utility.CrossDirection()) : Quaternion.LookRotation(characterObject1.beUnit.CrossDirection());
        break;
      case EffectRotationType.玩家当前身体朝向:
        rotation = !(beObject is CharacterObject characterObject2) ? Quaternion.LookRotation(Singleton<CharacterManager>.GetInstance().CharacterObj.transform.forward) : Quaternion.LookRotation(characterObject2.transform.forward);
        break;
      case EffectRotationType.玩家朝攻击目标方向:
        BeUnit attackTarget = (!(beObject is CharacterObject characterObject3) ? (BeObject) Singleton<CharacterManager>.GetInstance().CharacterObj : (BeObject) characterObject3).GetAttackTarget();
        rotation = attackTarget == null || attackTarget.Invalid() ? Quaternion.LookRotation(Singleton<GameGlobalManager>.GetInstance().Character.transform.forward) : Quaternion.LookRotation(attackTarget.beObject.transform.position - beObject.transform.position);
        break;
      case EffectRotationType.固定朝上:
        rotation = Quaternion.LookRotation(Vector3.up);
        break;
      case EffectRotationType.当前挂点方向:
        GameObject pointGameObject = beObject.GetPointGameObject(this.PointType);
        if (!(bool) (Object) pointGameObject)
          return Quaternion.identity;
        Quaternion q = Quaternion.Euler(this.effectDirection);
        return (pointGameObject.transform.localToWorldMatrix * Matrix4x4.Rotate(q)).rotation;
      default:
        Debug.LogError((object) $"创建特效没有实现这种枚举: {this.directionType}");
        break;
    }
    return rotation;
  }
}
