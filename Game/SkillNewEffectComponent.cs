// Decompiled with JetBrains decompiler
// Type: SkillNewEffectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class SkillNewEffectComponent : SkillComponentBase
{
  public SharedPInt effect;
  public TPSData.PointType PointType;
  public SharedPVector3 effectPositionOffset;
  public SharedPFloat effectTime;
  public SharedPVector3 effectDirection;
  public DynSharedPFixedVector3 scale;
  public SharedPBool independent;
  public TPS.RunTime.EffectRotationType directionType;
  public SharedPBool forceFollow;
  public PointConfig pointConfig;
  public SharedPBool FollowRotation;
  public SharedPVector3 dynamicPoint;
  public SharedPVector3 dynamicDirection;
  public IEntityGetAfterRotation AfterRotFunc;
  private Dictionary<int, List<EffectData>> effectGoDict = new Dictionary<int, List<EffectData>>();

  public override void EditorInit()
  {
    this.effect = SharedPInt.Acquire();
    this.effectPositionOffset = SharedPVector3.Acquire();
    this.effectTime = SharedPFloat.Acquire();
    this.effectDirection = SharedPVector3.Acquire();
    this.scale = DynSharedPFixedVector3.Acquire();
    this.scale.EditorInit();
    this.independent = SharedPBool.Acquire();
    this.forceFollow = SharedPBool.Acquire();
    this.FollowRotation = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.effect?.SafeSetReferenceID(uid);
    this.effectPositionOffset?.SafeSetReferenceID(uid);
    this.effectTime?.SafeSetReferenceID(uid);
    this.effectDirection?.SafeSetReferenceID(uid);
    this.scale?.SafeSetReferenceID(uid);
    this.independent?.SafeSetReferenceID(uid);
    this.forceFollow?.SafeSetReferenceID(uid);
    this.FollowRotation?.SafeSetReferenceID(uid);
    this.dynamicPoint?.SafeSetReferenceID(uid);
    this.dynamicDirection?.SafeSetReferenceID(uid);
    this.AfterRotFunc?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SkillNewEffectComponent newEffectComponent = ReferencePool.Acquire<SkillNewEffectComponent>();
    newEffectComponent.effect = this.effect?.Copy();
    newEffectComponent.PointType = this.PointType;
    newEffectComponent.effectPositionOffset = this.effectPositionOffset?.Copy();
    newEffectComponent.effectTime = this.effectTime?.Copy();
    newEffectComponent.effectDirection = this.effectDirection?.Copy();
    newEffectComponent.scale = (DynSharedPFixedVector3) this.scale?.Copy();
    newEffectComponent.independent = this.independent?.Copy();
    newEffectComponent.directionType = this.directionType;
    newEffectComponent.forceFollow = this.forceFollow?.Copy();
    newEffectComponent.pointConfig = this.pointConfig;
    newEffectComponent.FollowRotation = this.FollowRotation?.Copy();
    newEffectComponent.dynamicPoint = this.dynamicPoint?.Copy();
    newEffectComponent.dynamicDirection = this.dynamicDirection?.Copy();
    newEffectComponent.AfterRotFunc = this.AfterRotFunc?.Copy();
    return (IComponent) newEffectComponent;
  }

  public override void Clear()
  {
    SharedPInt effect = this.effect;
    if (effect != null)
      ((IReference) effect).Release();
    SharedPVector3 effectPositionOffset = this.effectPositionOffset;
    if (effectPositionOffset != null)
      ((IReference) effectPositionOffset).Release();
    SharedPFloat effectTime = this.effectTime;
    if (effectTime != null)
      ((IReference) effectTime).Release();
    SharedPVector3 effectDirection = this.effectDirection;
    if (effectDirection != null)
      ((IReference) effectDirection).Release();
    DynSharedPFixedVector3 scale = this.scale;
    if (scale != null)
      ((IReference) scale).Release();
    SharedPBool independent = this.independent;
    if (independent != null)
      ((IReference) independent).Release();
    SharedPBool forceFollow = this.forceFollow;
    if (forceFollow != null)
      ((IReference) forceFollow).Release();
    SharedPBool followRotation = this.FollowRotation;
    if (followRotation != null)
      ((IReference) followRotation).Release();
    SharedPVector3 dynamicPoint = this.dynamicPoint;
    if (dynamicPoint != null)
      ((IReference) dynamicPoint).Release();
    SharedPVector3 dynamicDirection = this.dynamicDirection;
    if (dynamicDirection != null)
      ((IReference) dynamicDirection).Release();
    IEntityGetAfterRotation afterRotFunc = this.AfterRotFunc;
    if (afterRotFunc == null)
      return;
    ((IReference) afterRotFunc).Release();
  }

  public override bool OnEnter()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>((object) this.m_Caster, "OnDestroySkillEffect", new Action<int, int>(this.DelSkillEffect));
    this.NewEffect();
    return true;
  }

  public override bool OnExit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>((object) this.m_Caster, "OnDestroySkillEffect", new Action<int, int>(this.DelSkillEffect));
    if (this.effectGoDict == null || this.effectGoDict.Count <= 0)
      return true;
    foreach (List<EffectData> effectDataList in this.effectGoDict.Values)
    {
      if (!LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) effectDataList))
      {
        for (int index = 0; index < effectDataList.Count; ++index)
        {
          EffectData effectData = effectDataList[index];
          if (effectData != null && (!((UnityEngine.Object) effectData.BeObject != (UnityEngine.Object) null) || !effectData.BeObject.independent))
            Singleton<EffectManager>.instance.RecycleEffect(effectData);
        }
      }
    }
    this.effectGoDict.Clear();
    return true;
  }

  private void NewEffect()
  {
    SharedPBool independent = this.independent;
    bool flag1 = independent == null || independent.Value;
    SharedPBool forceFollow = this.forceFollow;
    bool flag2 = forceFollow != null && forceFollow.Value;
    SharedPVector3 dynamicPoint1 = this.dynamicPoint;
    Vector3 vector3_1 = dynamicPoint1 != null ? dynamicPoint1.Value : (flag2 ? this.pointConfig.GetPoint(this.m_Caster.beObject) : this.m_CasterObj.GetPointPos(this.PointType));
    SharedPVector3 dynamicDirection = this.dynamicDirection;
    int num1;
    if (dynamicDirection == null)
    {
      num1 = 0;
    }
    else
    {
      Vector3 vector3_2 = dynamicDirection.Value;
      num1 = 1;
    }
    Quaternion rotation = num1 != 0 ? Quaternion.LookRotation(this.dynamicDirection.Value) : this.GetRotation();
    this.AfterRotFunc?.ChangeRotation(ref rotation);
    SharedPVector3 dynamicPoint2 = this.dynamicPoint;
    int num2;
    if (dynamicPoint2 == null)
    {
      num2 = 0;
    }
    else
    {
      Vector3 vector3_3 = dynamicPoint2.Value;
      num2 = 1;
    }
    if (num2 != 0)
      flag1 = true;
    GameObject gameObject = (GameObject) null;
    if (flag2)
      gameObject = this.pointConfig.GetPointObject(this.m_Caster.beObject);
    SharedPFloat effectTime = this.effectTime;
    float num3 = (float) ((effectTime != null ? (double) effectTime.Value : 0.0) / 1000.0);
    EffectCompose effectCompose = new EffectCompose();
    effectCompose.ExcelID = this.effect.Value;
    effectCompose.Position = vector3_1;
    effectCompose.Rotation = rotation;
    ref EffectCompose local1 = ref effectCompose;
    DynSharedPFixedVector3 scale = this.scale;
    Vector3 vector3_4 = scale != null ? scale.Value : Vector3.one;
    local1.Scale = vector3_4;
    effectCompose.Independent = flag1;
    effectCompose.ForceFollow = flag2;
    effectCompose.Parent = this.m_CasterObj.gameObject;
    effectCompose.ForceFollowObject = gameObject;
    ref EffectCompose local2 = ref effectCompose;
    SharedPVector3 effectPositionOffset = this.effectPositionOffset;
    Vector3 vector3_5 = effectPositionOffset != null ? effectPositionOffset.Value : Vector3.zero;
    local2.PosOffset = vector3_5;
    effectCompose.DurationTime = num3;
    ref EffectCompose local3 = ref effectCompose;
    SharedPBool followRotation = this.FollowRotation;
    int num4 = followRotation != null ? (followRotation.Value ? 1 : 0) : 0;
    local3.FollowRotation = num4 != 0;
    effectCompose.OriginalCreator = this.m_SkillUnit.OriginalCreator;
    EffectCompose compose = effectCompose;
    EffectData effectByIdAsync = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, (LoadSuccessesNextFrameCallBack) null);
    if (effectByIdAsync == null)
      return;
    this.effectGoDict = this.effectGoDict ?? new Dictionary<int, List<EffectData>>();
    List<EffectData> effectDataList;
    if (this.effectGoDict.TryGetValue(effectByIdAsync.ExcelID, out effectDataList))
      effectDataList.Add(effectByIdAsync);
    else
      this.effectGoDict[effectByIdAsync.ExcelID] = new List<EffectData>()
      {
        effectByIdAsync
      };
  }

  private Quaternion GetRotation()
  {
    Quaternion rotation = Quaternion.identity;
    switch (this.directionType)
    {
      case TPS.RunTime.EffectRotationType.玩家准星朝向:
        rotation = !Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle || !(this.m_SkillUnit.OriginalCreator is CharacterUnit originalCreator) || originalCreator.Invalid() ? Quaternion.LookRotation(Utility.CrossDirection()) : Quaternion.LookRotation(originalCreator.CrossDirection());
        break;
      case TPS.RunTime.EffectRotationType.玩家当前身体朝向:
        rotation = Quaternion.LookRotation(Singleton<CharacterManager>.instance.CharacterObj.transform.forward);
        break;
      case TPS.RunTime.EffectRotationType.玩家朝攻击目标方向:
        SelfObject characterObj1 = Singleton<CharacterManager>.instance.CharacterObj;
        BeUnit attackTarget = characterObj1.GetAttackTarget();
        if (attackTarget == null || attackTarget.Invalid())
        {
          LogManager.LogError("玩家没有目标!");
          break;
        }
        rotation = Quaternion.LookRotation(attackTarget.beObject.transform.position - characterObj1.transform.position);
        break;
      case TPS.RunTime.EffectRotationType.施法者当前身体朝向:
        if ((UnityEngine.Object) this.m_CasterObj == (UnityEngine.Object) null)
          return Quaternion.identity;
        rotation = Quaternion.LookRotation(this.m_CasterObj.transform.forward);
        break;
      case TPS.RunTime.EffectRotationType.施法者朝向玩家方向:
        if ((UnityEngine.Object) this.m_CasterObj == (UnityEngine.Object) null)
          return Quaternion.identity;
        SelfObject characterObj2 = Singleton<CharacterManager>.instance.CharacterObj;
        if ((UnityEngine.Object) this.m_CasterObj == (UnityEngine.Object) characterObj2)
          return Quaternion.identity;
        rotation = Quaternion.LookRotation(characterObj2.transform.position - this.m_CasterObj.transform.position);
        break;
      case TPS.RunTime.EffectRotationType.当前挂点方向:
        if ((UnityEngine.Object) this.m_CasterObj == (UnityEngine.Object) null)
          return Quaternion.identity;
        GameObject pointGameObject = this.m_CasterObj.GetPointGameObject(this.PointType);
        if ((bool) (UnityEngine.Object) pointGameObject)
        {
          rotation = pointGameObject.transform.rotation;
          break;
        }
        break;
    }
    return rotation;
  }

  private void DelSkillEffect(int skillID, int effectID)
  {
    List<EffectData> effectDataList;
    if (this.m_SkillUnit == null || skillID != this.m_SkillUnit.ExcelID || this.effectGoDict == null || this.effectGoDict.Count <= 0 || !this.effectGoDict.TryGetValue(effectID, out effectDataList) || LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) effectDataList))
      return;
    foreach (EffectData effectData in effectDataList)
    {
      if (effectData != null)
        Singleton<EffectManager>.instance.RecycleEffect(effectData);
    }
  }
}
