// Decompiled with JetBrains decompiler
// Type: CommonHitFlyAdsorbedEnemy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using Protos;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Movement;
using UnityEngine;

#nullable disable
public class CommonHitFlyAdsorbedEnemy : CommonComponentBase
{
  public SharedPBeUnit TargetBeUnit;
  public SharedPBeUnitList TargetBeUnitGroup;
  public CommonHitFlyEnemy.IHitDir HitDirType;
  public SharedPVector3 Velocity;
  [Header("时间参数")]
  public SharedPInt HitFlyDuration;
  public SharedPInt AdsorptionInterval;
  [Tooltip("单位从被吸附开始到移动到吸附位置所需的时间")]
  public SharedPInt AdsorbMoveDuration;
  [Tooltip("true:目标位置实时更新，false:使用吸附开始时的位置快照")]
  public SharedPBool UseRealtimeTarget;
  public SharedPInt Duration;
  public SharedPFloat Gravity;
  public SharedPFloat Damage;
  public MyLayerMask StopLayer;
  public MyLayerMask StuckLayer;
  private readonly HashSet<BeAIUnit> _affectedEnemies = new HashSet<BeAIUnit>();

  public override void EditorInit()
  {
    this.TargetBeUnit = SharedPBeUnit.Acquire();
    this.TargetBeUnitGroup = SharedPBeUnitList.Acquire();
    this.Gravity = SharedPFloat.EditorAcquire(-9.8f);
    this.Velocity = SharedPVector3.Acquire();
    this.HitFlyDuration = SharedPInt.Acquire();
    this.AdsorptionInterval = SharedPInt.Acquire();
    this.Duration = SharedPInt.Acquire();
    this.StuckLayer = (MyLayerMask) (1 << LayerManager.MovingPlatform | 1 << LayerManager.Wall);
    base.EditorInit();
  }

  public override void OnAwake(int uid)
  {
    this.TargetBeUnit?.SafeSetReferenceID(uid);
    this.TargetBeUnitGroup?.SafeSetReferenceID(uid);
    this.Velocity?.SafeSetReferenceID(uid);
    this.HitFlyDuration?.SafeSetReferenceID(uid);
    this.AdsorptionInterval?.SafeSetReferenceID(uid);
    this.Duration?.SafeSetReferenceID(uid);
    this.Gravity?.SafeSetReferenceID(uid);
    this.Damage?.SafeSetReferenceID(uid);
    this.HitDirType?.SafeSetReferenceID(uid);
    this.AdsorbMoveDuration?.SafeSetReferenceID(uid);
    this.UseRealtimeTarget?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonHitFlyAdsorbedEnemy flyAdsorbedEnemy = ReferencePool.Acquire<CommonHitFlyAdsorbedEnemy>();
    flyAdsorbedEnemy.TargetBeUnit = this.TargetBeUnit?.Copy();
    flyAdsorbedEnemy.TargetBeUnitGroup = this.TargetBeUnitGroup?.Copy();
    flyAdsorbedEnemy.HitDirType = this.HitDirType?.Copy();
    flyAdsorbedEnemy.Velocity = this.Velocity?.Copy();
    flyAdsorbedEnemy.HitFlyDuration = this.HitFlyDuration?.Copy();
    flyAdsorbedEnemy.AdsorptionInterval = this.AdsorptionInterval?.Copy();
    flyAdsorbedEnemy.Duration = this.Duration?.Copy();
    flyAdsorbedEnemy.Gravity = this.Gravity?.Copy();
    flyAdsorbedEnemy.Damage = this.Damage?.Copy();
    flyAdsorbedEnemy.StopLayer = this.StopLayer;
    flyAdsorbedEnemy.StuckLayer = this.StuckLayer;
    flyAdsorbedEnemy.AdsorbMoveDuration = this.AdsorbMoveDuration?.Copy();
    flyAdsorbedEnemy.UseRealtimeTarget = this.UseRealtimeTarget?.Copy();
    return (IComponent) flyAdsorbedEnemy;
  }

  public override void Clear()
  {
    SharedPBeUnit targetBeUnit = this.TargetBeUnit;
    if (targetBeUnit != null)
      ((IReference) targetBeUnit).Release();
    SharedPBeUnitList targetBeUnitGroup = this.TargetBeUnitGroup;
    if (targetBeUnitGroup != null)
      ((IReference) targetBeUnitGroup).Release();
    SharedPVector3 velocity = this.Velocity;
    if (velocity != null)
      ((IReference) velocity).Release();
    SharedPInt hitFlyDuration = this.HitFlyDuration;
    if (hitFlyDuration != null)
      ((IReference) hitFlyDuration).Release();
    SharedPInt adsorptionInterval = this.AdsorptionInterval;
    if (adsorptionInterval != null)
      ((IReference) adsorptionInterval).Release();
    SharedPInt duration = this.Duration;
    if (duration != null)
      ((IReference) duration).Release();
    SharedPFloat gravity = this.Gravity;
    if (gravity != null)
      ((IReference) gravity).Release();
    SharedPFloat damage = this.Damage;
    if (damage != null)
      ((IReference) damage).Release();
    CommonHitFlyEnemy.IHitDir hitDirType = this.HitDirType;
    if (hitDirType != null)
      ((IReference) hitDirType).Release();
    SharedPInt adsorbMoveDuration = this.AdsorbMoveDuration;
    if (adsorbMoveDuration != null)
      ((IReference) adsorbMoveDuration).Release();
    SharedPBool useRealtimeTarget = this.UseRealtimeTarget;
    if (useRealtimeTarget == null)
      return;
    ((IReference) useRealtimeTarget).Release();
  }

  public override bool OnEnter()
  {
    if (this.Caster.IsNetworkedPlayer())
      return false;
    HitFlyAdsorbedStrategy.RegisterComponent(this);
    this._affectedEnemies.Clear();
    SharedPVector3 velocity1 = this.Velocity;
    Vector3 vector3 = velocity1 != null ? velocity1.Value : Vector3.zero;
    SharedPInt duration1 = this.Duration;
    int duration2 = duration1 != null ? duration1.Value : 1000;
    if (duration2 == -1)
      duration2 = int.MaxValue;
    int stopLayer = this.StopLayer.value;
    int stuckLayer = this.StuckLayer.value;
    SharedPFloat gravity1 = this.Gravity;
    float gravity2 = gravity1 != null ? gravity1.Value : -9.8f;
    SharedPFloat damage = this.Damage;
    float damageValue = damage != null ? damage.Value : 0.0f;
    SharedPInt hitFlyDuration1 = this.HitFlyDuration;
    int hitFlyDuration2 = hitFlyDuration1 != null ? hitFlyDuration1.Value : 1000;
    SharedPInt adsorptionInterval1 = this.AdsorptionInterval;
    int adsorptionInterval2 = adsorptionInterval1 != null ? adsorptionInterval1.Value : 500;
    if (this.TargetBeUnit != null && this.TargetBeUnit.Value != null && !this.TargetBeUnit.Value.HasState(StateFlag.DontBeBeatBack))
    {
      Vector3 velocity2 = vector3;
      if (this.HitDirType != null)
        velocity2 = this.HitDirType.Velocity(this.TargetBeUnit.Value, this.Owner, this.Owner.ExcelID);
      this.HitFlyAdsorbed(this.TargetBeUnit.Value, velocity2, duration2, (LayerMask) stopLayer, (LayerMask) stuckLayer, gravity2, damageValue, hitFlyDuration2, adsorptionInterval2);
    }
    if (this.TargetBeUnitGroup != null && this.TargetBeUnitGroup.Value != null)
    {
      foreach (BeUnit beUnit in this.TargetBeUnitGroup.Value)
      {
        if (!beUnit.HasState(StateFlag.DontBeBeatBack))
        {
          Vector3 velocity3 = vector3;
          if (this.HitDirType != null)
            velocity3 = this.HitDirType.Velocity(beUnit, this.Owner, this.Owner.ExcelID);
          this.HitFlyAdsorbed(beUnit, velocity3, duration2, (LayerMask) stopLayer, (LayerMask) stuckLayer, gravity2, damageValue, hitFlyDuration2, adsorptionInterval2);
        }
      }
    }
    return true;
  }

  public override bool OnExit()
  {
    HitFlyAdsorbedStrategy.UnregisterComponent(this);
    foreach (BeAIUnit affectedEnemy in this._affectedEnemies)
    {
      if (affectedEnemy != null && !affectedEnemy.isDestroyed && (Object) affectedEnemy.beObject != (Object) null)
        HitFlyAdsorbedStrategy.ForceExitHitFlyAdsorbed(affectedEnemy.beObject.gameObject);
    }
    this._affectedEnemies.Clear();
    return true;
  }

  public void ExecuteHitFlyAdsorbed(BeAIUnit enemyUnit)
  {
    if (enemyUnit == null)
      return;
    SharedPInt duration1 = this.Duration;
    int duration2 = duration1 != null ? duration1.Value : 1000;
    if (duration2 == -1)
      duration2 = int.MaxValue;
    SharedPVector3 velocity1 = this.Velocity;
    Vector3 vector3 = velocity1 != null ? velocity1.Value : Vector3.zero;
    int stopLayer = this.StopLayer.value;
    int stuckLayer = this.StuckLayer.value;
    float gravity = 9.8f;
    float damageValue = 0.0f;
    SharedPInt hitFlyDuration1 = this.HitFlyDuration;
    int hitFlyDuration2 = hitFlyDuration1 != null ? hitFlyDuration1.Value : 1000;
    SharedPInt adsorptionInterval1 = this.AdsorptionInterval;
    int adsorptionInterval2 = adsorptionInterval1 != null ? adsorptionInterval1.Value : 500;
    Vector3 velocity2 = vector3;
    if (this.HitDirType != null)
      velocity2 = this.HitDirType.Velocity((BeUnit) enemyUnit, this.Owner, this.Owner.ExcelID);
    this.HitFlyAdsorbed((BeUnit) enemyUnit, velocity2, duration2, (LayerMask) stopLayer, (LayerMask) stuckLayer, gravity, damageValue, hitFlyDuration2, adsorptionInterval2);
  }

  public void ExecuteHitFlyAdsorbedForGroup(HashSet<BeAIUnit> targets)
  {
    if (targets == null || targets.Count == 0)
      return;
    foreach (BeAIUnit target in targets)
    {
      if (target != null && !target.isDestroyed)
        this.ExecuteHitFlyAdsorbed(target);
    }
  }

  private void HitFlyAdsorbed(
    BeUnit enemyUnit,
    Vector3 velocity,
    int duration,
    LayerMask stopLayer,
    LayerMask stuckLayer,
    float gravity,
    float damageValue,
    int hitFlyDuration,
    int adsorptionInterval)
  {
    if (!(enemyUnit is BeAIUnit beAiUnit) || (Object) beAiUnit.beObject == (Object) null || (Object) beAiUnit.beObject.AI == (Object) null || this.Type == ComponentType.Entity && !beAiUnit.beObject.TryGetHitFlyEntityFilter(this.OwnerExcelID))
      return;
    if (!this._affectedEnemies.Contains(beAiUnit))
      this._affectedEnemies.Add(beAiUnit);
    Vector3 vector3 = beAiUnit.beObject.transform.InverseTransformDirection(velocity.normalized);
    AnimatorMonitor animatorMonitor = beAiUnit.beObject.AnimatorMonitor;
    if ((Object) animatorMonitor != (Object) null)
    {
      animatorMonitor.SetBeHitHorizontalMovementParameter(vector3.x, 1f);
      animatorMonitor.SetBeHitForwardMovementParameter(vector3.z, 1f);
    }
    if (beAiUnit.HasState(StateFlag.DontBeBeatBack) || beAiUnit.HasState(StateFlag.DontBeAdsorption))
      return;
    GameObject adsorbTarget = (GameObject) null;
    BeUnit caster = this.Caster;
    if (caster != null && (Object) caster.beObject != (Object) null)
      adsorbTarget = caster.beObject.GetPointGameObject(TPSData.PointType.chest);
    SharedPInt adsorbMoveDuration1 = this.AdsorbMoveDuration;
    int adsorbMoveDuration2 = adsorbMoveDuration1 != null ? adsorbMoveDuration1.Value : 500;
    SharedPBool useRealtimeTarget1 = this.UseRealtimeTarget;
    bool useRealtimeTarget2 = useRealtimeTarget1 == null || useRealtimeTarget1.Value;
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      int networkedId1 = Singleton<RoomManagerDemo>.instance.GetNetworkedId((BeUnit) beAiUnit);
      int networkedId2 = Singleton<RoomManagerDemo>.instance.GetNetworkedId(caster);
      v3 v3 = new v3()
      {
        X = velocity.x,
        Y = velocity.y,
        Z = velocity.z
      };
      HitFlyAdsorbedData hitFlyAdsorbedData = new HitFlyAdsorbedData()
      {
        Velocity = v3,
        Duration = duration,
        StopLayer = (int) stopLayer,
        StuckLayer = (int) stuckLayer,
        Force = 0.0f,
        FollowTargetNid = networkedId2,
        StickOnGround = false,
        HitFlyDuration = hitFlyDuration,
        AdsorptionInterval = adsorptionInterval,
        AdsorbMoveDuration = adsorbMoveDuration2,
        UseRealtimeTarget = useRealtimeTarget2
      };
      RoomManagerDemo.SendActionSubMsg<CS_HitFlyAdsorbedNotify>(new CS_HitFlyAdsorbedNotify()
      {
        NetId = networkedId1,
        Data = hitFlyAdsorbedData
      });
    }
    else
    {
      MoveData hitFlyAdsorbedData = MoveDataExtensions.CreateHitFlyAdsorbedData(velocity.normalized, stopLayer, stuckLayer, lifeTime: duration, adsorbTarget: adsorbTarget, stickOnGround: false, hitFlyDuration: hitFlyDuration, adsorptionInterval: adsorptionInterval, adsorbMoveDuration: (float) adsorbMoveDuration2, useRealtimeTarget: useRealtimeTarget2);
      hitFlyAdsorbedData.SetSourceComponent<CommonHitFlyAdsorbedEnemy>(this);
      Singleton<AIMovementManager>.GetInstance().RequestMovement(beAiUnit, hitFlyAdsorbedData);
    }
  }

  public HashSet<BeAIUnit> GetCurrentTargets()
  {
    HashSet<BeAIUnit> currentTargets = new HashSet<BeAIUnit>();
    if (this.TargetBeUnit?.Value is BeAIUnit self1 && !self1.isDestroyed && !self1.HasState(StateFlag.DontBeBeatBack))
      currentTargets.Add(self1);
    if (this.TargetBeUnitGroup?.Value != null)
    {
      foreach (BeUnit beUnit in this.TargetBeUnitGroup.Value)
      {
        if (beUnit is BeAIUnit self2 && !self2.isDestroyed && !self2.HasState(StateFlag.DontBeBeatBack))
          currentTargets.Add(self2);
      }
    }
    return currentTargets;
  }

  public bool HasTargetsChanged(HashSet<BeAIUnit> previousTargets)
  {
    HashSet<BeAIUnit> currentTargets = this.GetCurrentTargets();
    return currentTargets.Count != previousTargets.Count || !currentTargets.SetEquals((IEnumerable<BeAIUnit>) previousTargets);
  }

  public interface IHitDir : 
    IDynamicParams<CommonHitFlyAdsorbedEnemy.IHitDir>,
    IDynamicReference,
    IDynamicCopy<CommonHitFlyAdsorbedEnemy.IHitDir>,
    IReference,
    IDynamicEditorInit
  {
    Vector3 Velocity(BeUnit target, BeUnit owner, int ownerExcelID);
  }

  public abstract class IHitDirBase : 
    CommonHitFlyAdsorbedEnemy.IHitDir,
    IDynamicParams<CommonHitFlyAdsorbedEnemy.IHitDir>,
    IDynamicReference,
    IDynamicCopy<CommonHitFlyAdsorbedEnemy.IHitDir>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPFloat Force;

    public virtual void SafeSetReferenceID(int uid) => this.Force?.SafeSetReferenceID(uid);

    public abstract CommonHitFlyAdsorbedEnemy.IHitDir Copy();

    public virtual void Clear()
    {
      SharedPFloat force = this.Force;
      if (force == null)
        return;
      ((IReference) force).Release();
    }

    public CommonHitFlyAdsorbedEnemy.IHitDirBase CopySelf(
      CommonHitFlyAdsorbedEnemy.IHitDirBase hitDir)
    {
      hitDir.Force = this.Force?.Copy();
      return hitDir;
    }

    public virtual Vector3 Velocity(BeUnit target, BeUnit owner, int ownerExcelID)
    {
      Vector3 vector3 = this.VelocityDir(target, owner, ownerExcelID);
      if (this.Force != null)
        vector3 = vector3.normalized * this.Force.Value;
      return vector3;
    }

    public abstract Vector3 VelocityDir(BeUnit target, BeUnit owner, int ownerExcelID);
    public void EditorInit()
    {
    }
  }

  public class CustomDir : CommonHitFlyAdsorbedEnemy.IHitDirBase
  {
    public SharedPVector3 Dir;

    public override void SafeSetReferenceID(int uid)
    {
      base.SafeSetReferenceID(uid);
      this.Dir?.SafeSetReferenceID(uid);
    }

    public override CommonHitFlyAdsorbedEnemy.IHitDir Copy()
    {
      CommonHitFlyAdsorbedEnemy.CustomDir hitDir = ReferencePool.Acquire<CommonHitFlyAdsorbedEnemy.CustomDir>();
      this.CopySelf((CommonHitFlyAdsorbedEnemy.IHitDirBase) hitDir);
      hitDir.Dir = this.Dir?.Copy();
      return (CommonHitFlyAdsorbedEnemy.IHitDir) hitDir;
    }

    public override void Clear()
    {
      base.Clear();
      SharedPVector3 dir = this.Dir;
      if (dir == null)
        return;
      ((IReference) dir).Release();
    }

    public override Vector3 VelocityDir(BeUnit target, BeUnit owner, int ownerExcelID)
    {
      if (this.Dir == null)
      {
        LogManager.LogError($"{ownerExcelID} Dir == null");
        return Vector3.zero;
      }
      if (this.Force != null)
        return this.Dir.Value * this.Force.Value;
      LogManager.LogError($"{ownerExcelID} Force == null");
      return this.Dir.Value;
    }
  }

  public class EntityDir : CommonHitFlyAdsorbedEnemy.IHitDirBase
  {
    public SharedPBeUnit HitEntity;

    public override void SafeSetReferenceID(int uid)
    {
      base.SafeSetReferenceID(uid);
      this.HitEntity?.SafeSetReferenceID(uid);
    }

    public override CommonHitFlyAdsorbedEnemy.IHitDir Copy()
    {
      CommonHitFlyAdsorbedEnemy.EntityDir hitDir = ReferencePool.Acquire<CommonHitFlyAdsorbedEnemy.EntityDir>();
      this.CopySelf((CommonHitFlyAdsorbedEnemy.IHitDirBase) hitDir);
      hitDir.HitEntity = this.HitEntity?.Copy();
      return (CommonHitFlyAdsorbedEnemy.IHitDir) hitDir;
    }

    public override void Clear()
    {
      SharedPBeUnit hitEntity = this.HitEntity;
      if (hitEntity == null)
        return;
      ((IReference) hitEntity).Release();
    }

    public override Vector3 VelocityDir(BeUnit target, BeUnit owner, int ownerExcelID)
    {
      BeUnit beUnit = this.HitEntity?.Value;
      if (beUnit == null)
      {
        if (owner is EntityUnit entityUnit)
        {
          beUnit = (BeUnit) entityUnit;
        }
        else
        {
          LogManager.LogError($"{ownerExcelID} {owner.ExcelID} 使用了EntityDir 并且未配置实体单位");
          return Vector3.zero;
        }
      }
      return (Object) beUnit.beObject == (Object) null || (Object) target.beObject == (Object) null ? Vector3.zero : target.beObject.gameObject.transform.position - beUnit.beObject.gameObject.transform.position;
    }
  }

  public class OppositeEntityDir : CommonHitFlyAdsorbedEnemy.IHitDirBase
  {
    public SharedPBeUnit HitEntity;

    public override void SafeSetReferenceID(int uid)
    {
      base.SafeSetReferenceID(uid);
      this.HitEntity?.SafeSetReferenceID(uid);
    }

    public override CommonHitFlyAdsorbedEnemy.IHitDir Copy()
    {
      CommonHitFlyAdsorbedEnemy.EntityDir entityDir = ReferencePool.Acquire<CommonHitFlyAdsorbedEnemy.EntityDir>();
      entityDir.HitEntity = this.HitEntity?.Copy();
      return (CommonHitFlyAdsorbedEnemy.IHitDir) entityDir;
    }

    public override void Clear()
    {
      SharedPBeUnit hitEntity = this.HitEntity;
      if (hitEntity == null)
        return;
      ((IReference) hitEntity).Release();
    }

    public override Vector3 VelocityDir(BeUnit target, BeUnit owner, int ownerExcelID)
    {
      BeUnit beUnit = this.HitEntity?.Value;
      if (beUnit == null)
      {
        if (owner is EntityUnit entityUnit)
        {
          beUnit = (BeUnit) entityUnit;
        }
        else
        {
          LogManager.LogError($"{ownerExcelID} {owner.ExcelID} 使用了EntityDir 并且未配置实体单位");
          return Vector3.zero;
        }
      }
      if ((Object) beUnit.beObject == (Object) null)
      {
        LogManager.LogError($"{ownerExcelID} HitEntity.Value.beObject 已销毁");
        return Vector3.zero;
      }
      return (Object) beUnit.beObject == (Object) null || (Object) target.beObject == (Object) null ? Vector3.zero : beUnit.beObject.gameObject.transform.position - target.beObject.gameObject.transform.position;
    }
  }

  public class CharacterDir : CommonHitFlyAdsorbedEnemy.IHitDirBase
  {
    public override CommonHitFlyAdsorbedEnemy.IHitDir Copy()
    {
      CommonHitFlyAdsorbedEnemy.EntityDir hitDir = ReferencePool.Acquire<CommonHitFlyAdsorbedEnemy.EntityDir>();
      this.CopySelf((CommonHitFlyAdsorbedEnemy.IHitDirBase) hitDir);
      return (CommonHitFlyAdsorbedEnemy.IHitDir) hitDir;
    }

    public override Vector3 VelocityDir(BeUnit target, BeUnit owner, int ownerExcelID)
    {
      SelfUnit character = Singleton<CharacterManager>.GetInstance().Character;
      if (character == null)
        return Vector3.zero;
      if ((Object) character.beObject == (Object) null)
      {
        LogManager.LogError($"{ownerExcelID} HitEntity.Value.beObject 已销毁");
        return Vector3.zero;
      }
      if (owner is EntityUnit entityUnit)
        return (Object) entityUnit.beObject == (Object) null ? Vector3.zero : target.beObject.gameObject.transform.position - entityUnit.beObject.gameObject.transform.position;
      LogManager.LogError($"{ownerExcelID} {owner.ExcelID} 使用了EntityDir ");
      return Vector3.zero;
    }
  }
}
