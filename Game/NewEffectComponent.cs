// Decompiled with JetBrains decompiler
// Type: NewEffectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using System.Linq;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPSFramework;
using Unity.Profiling;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class NewEffectComponent : EntityComponentBase
{
  public EffectLevel Level;
  public SharedPInt effect;
  public EntityEffectPosType type = EntityEffectPosType.CurEntityPos;
  public TPSData.PointType PointType;
  public SharedPVector3 effectPositionOffset;
  public SharedPFloat effectTime;
  public SharedPVector3 DynamicVector3;
  public SharedPBeUnit DynamicTarget;
  public SharedPVector3 effectDirection;
  public DynSharedPFixedVector3 scale;
  public SharedPBool independent;
  public TPS.RunTime.EffectRotationType directionType;
  public SharedPBool forceFollow;
  public PointConfig pointConfig;
  public SharedPBool FollowRotation;
  public IEntityGetAfterRotation AfterRotFunc;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (NewEffectComponent));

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
    this.DynamicVector3?.SafeSetReferenceID(uid);
    this.DynamicTarget?.SafeSetReferenceID(uid);
    this.FollowRotation?.SafeSetReferenceID(uid);
    this.AfterRotFunc?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    NewEffectComponent newEffectComponent = ReferencePool.Acquire<NewEffectComponent>();
    newEffectComponent.effect = this.effect?.Copy();
    newEffectComponent.type = this.type;
    newEffectComponent.PointType = this.PointType;
    newEffectComponent.effectPositionOffset = this.effectPositionOffset?.Copy();
    newEffectComponent.effectTime = this.effectTime?.Copy();
    newEffectComponent.effectDirection = this.effectDirection?.Copy();
    newEffectComponent.scale = (DynSharedPFixedVector3) this.scale?.Copy();
    newEffectComponent.independent = this.independent?.Copy();
    newEffectComponent.directionType = this.directionType;
    newEffectComponent.forceFollow = this.forceFollow?.Copy();
    newEffectComponent.pointConfig = this.pointConfig;
    newEffectComponent.DynamicVector3 = this.DynamicVector3?.Copy();
    newEffectComponent.DynamicTarget = this.DynamicTarget?.Copy();
    newEffectComponent.FollowRotation = this.FollowRotation?.Copy();
    newEffectComponent.AfterRotFunc = this.AfterRotFunc?.Copy();
    newEffectComponent.Level = this.Level;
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
    SharedPVector3 dynamicVector3 = this.DynamicVector3;
    if (dynamicVector3 != null)
      ((IReference) dynamicVector3).Release();
    SharedPBeUnit dynamicTarget = this.DynamicTarget;
    if (dynamicTarget != null)
      ((IReference) dynamicTarget).Release();
    SharedPBool followRotation = this.FollowRotation;
    if (followRotation != null)
      ((IReference) followRotation).Release();
    IEntityGetAfterRotation afterRotFunc = this.AfterRotFunc;
    if (afterRotFunc == null)
      return;
    ((IReference) afterRotFunc).Release();
  }

  public override bool OnEnter()
  {
    if (QualityManager.EffectLevel < this.Level)
      return true;
    using (NewEffectComponent.s_PreparePerfMarker.Auto())
    {
      if (this.m_Entity == null || this.effect == null)
        return false;
      EntityObject mEntityObj = this.m_EntityObj;
      GameObject mEntityGo = this.m_EntityGO;
      SharedPFloat effectTime = this.effectTime;
      float num1 = effectTime != null ? effectTime.Value : 0.0f;
      SharedPVector3 dynamicVector3 = this.DynamicVector3;
      Vector3 vector3_1 = dynamicVector3 != null ? dynamicVector3.Value : this.GetPos(mEntityObj, mEntityGo);
      Quaternion rotation = this.GetRotation();
      this.AfterRotFunc?.ChangeRotation(ref rotation);
      bool flag1;
      if (this.DynamicVector3 != null)
      {
        flag1 = true;
      }
      else
      {
        SharedPBool independent = this.independent;
        flag1 = independent == null || independent.Value;
      }
      GameObject gameObject = (GameObject) null;
      SharedPBool forceFollow = this.forceFollow;
      bool flag2 = forceFollow != null && forceFollow.Value;
      if (this.DynamicTarget == null)
      {
        if (flag2)
          gameObject = this.pointConfig.GetPointObject(this.m_Entity.OriginalCreator.beObject);
      }
      else
        gameObject = this.DynamicTarget.Value.beObject.gameObject;
      SharedPInt effect = this.effect;
      int num2 = effect != null ? effect.Value : 0;
      if (num2 == 0)
        return false;
      EffectCompose effectCompose = new EffectCompose();
      effectCompose.ExcelID = num2;
      effectCompose.Position = vector3_1;
      effectCompose.Rotation = rotation;
      ref EffectCompose local1 = ref effectCompose;
      DynSharedPFixedVector3 scale = this.scale;
      Vector3 vector3_2 = scale != null ? scale.Value : Vector3.one;
      local1.Scale = vector3_2;
      effectCompose.Independent = flag1;
      effectCompose.ForceFollow = flag2;
      effectCompose.Parent = mEntityGo;
      effectCompose.ForceFollowObject = gameObject;
      ref EffectCompose local2 = ref effectCompose;
      SharedPVector3 effectPositionOffset = this.effectPositionOffset;
      Vector3 vector3_3 = effectPositionOffset != null ? effectPositionOffset.Value : Vector3.zero;
      local2.PosOffset = vector3_3;
      effectCompose.DurationTime = num1 / 1000f;
      effectCompose.OriginalCreator = this.m_Entity.OriginalCreator;
      ref EffectCompose local3 = ref effectCompose;
      SharedPBool followRotation = this.FollowRotation;
      int num3 = followRotation != null ? (followRotation.Value ? 1 : 0) : 0;
      local3.FollowRotation = num3 != 0;
      EffectCompose compose = effectCompose;
      EffectData effectByIdAsync = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
      if (!flag1)
      {
        if (effectByIdAsync != null)
          this.m_Entity.AddEffect(effectByIdAsync);
      }
    }
    return true;
  }

  private Vector3 GetPos(EntityObject entityBase, GameObject entity)
  {
    Vector3 pos = Vector3.zero;
    switch (this.type)
    {
      case EntityEffectPosType.CurCollisionPos:
      case EntityEffectPosType.BeCollidedPos:
      case EntityEffectPosType.BeCollidedRoot:
        EventParams.OnCollision onCollision;
        if (!this.m_Entity.TryGetEventArg<EventParams.OnCollision>(EntityTriggerType.OnCollision, out onCollision))
          return pos;
        CollisionInfo collisionInfo = onCollision.CollisionCache.FirstOrDefault<CollisionInfo>();
        if (collisionInfo == null)
          return pos;
        switch (this.type)
        {
          case EntityEffectPosType.CurCollisionPos:
            pos = collisionInfo.position;
            break;
          case EntityEffectPosType.BeCollidedPos:
            if ((Object) collisionInfo.hitCollider != (Object) null && (Object) entity.transform != (Object) null)
            {
              pos = collisionInfo.hitCollider.ClosestPoint(entity.transform.position);
              break;
            }
            break;
          case EntityEffectPosType.BeCollidedRoot:
            GameObject hitGameObject = collisionInfo.hitGameObject;
            if ((Object) hitGameObject == (Object) null)
              return pos;
            BeObject component = hitGameObject.GetComponent<BeObject>();
            if (!(bool) (Object) component)
              return pos;
            pos = component.GetPointPos(this.PointType);
            break;
        }
        break;
      case EntityEffectPosType.TriggerPos:
        EventParams.OnTrigger onTrigger;
        if (!this.m_Entity.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnEnter, out onTrigger))
          return pos;
        Collider collider = onTrigger.CacheColliders.FirstOrDefault<Collider>();
        if ((Object) collider != (Object) null)
        {
          pos = collider.bounds.ClosestPoint(entity.transform.position);
          break;
        }
        break;
      default:
        switch (this.type)
        {
          case EntityEffectPosType.CurBodyPos:
            pos = this.m_Entity.OriginalCreator.beObject.GetPointPos(this.PointType);
            break;
          case EntityEffectPosType.CurEntityPos:
            pos = (Object) entity == (Object) null ? Vector3.zero : entity.transform.position;
            break;
        }
        break;
    }
    return pos;
  }

  public override bool OnExit()
  {
    if (this.m_Entity != null)
      this.m_Entity.DestroyEffect();
    return true;
  }

  private Quaternion GetRotation()
  {
    Quaternion rotation = Quaternion.identity;
    switch (this.directionType)
    {
      case TPS.RunTime.EffectRotationType.玩家准星朝向:
        rotation = !Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle || !(this.m_Entity.OriginalCreator is CharacterUnit originalCreator) || originalCreator.Invalid() ? Quaternion.LookRotation(Utility.CrossDirection()) : Quaternion.LookRotation(originalCreator.CrossDirection());
        break;
      case TPS.RunTime.EffectRotationType.玩家当前身体朝向:
        rotation = Quaternion.LookRotation(Singleton<CharacterManager>.instance.CharacterObj.transform.forward);
        break;
      case TPS.RunTime.EffectRotationType.玩家朝攻击目标方向:
        SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
        BeUnit attackTarget = characterObj.GetAttackTarget();
        rotation = attackTarget == null || attackTarget.Invalid() ? Quaternion.LookRotation(this.m_Entity.beObject.transform.forward) : Quaternion.LookRotation(attackTarget.beObject.transform.position - characterObj.transform.position);
        break;
      case TPS.RunTime.EffectRotationType.固定朝上:
        rotation = Quaternion.LookRotation(Vector3.up);
        break;
      case TPS.RunTime.EffectRotationType.实体方向:
        rotation = Quaternion.Euler(this.m_EntityObj.transform.eulerAngles);
        break;
    }
    return rotation;
  }
}
