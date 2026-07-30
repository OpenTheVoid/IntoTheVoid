// Decompiled with JetBrains decompiler
// Type: CommonHitFlyEnemy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using Protos;
using TPS.RunTime;
using TPS.RunTime.Movement;
using UnityEngine;

#nullable disable
public class CommonHitFlyEnemy : CommonComponentBase
{
  public SharedPBeUnit TargetBeUnit;
  public SharedPBeUnitList TargetBeUnitGroup;
  public CommonHitFlyEnemy.IHitDir HitDirType;
  public SharedPVector3 Velocity;
  public SharedPInt Duration;
  public SharedPFloat Gravity;
  public SharedPFloat Damage;
  public MyLayerMask StopLayer;
  public MyLayerMask StuckLayer;

  public override void EditorInit()
  {
    this.TargetBeUnit = SharedPBeUnit.Acquire();
    this.TargetBeUnitGroup = SharedPBeUnitList.Acquire();
    this.Gravity = SharedPFloat.EditorAcquire(-9.8f);
    this.Velocity = SharedPVector3.Acquire();
    this.Duration = SharedPInt.Acquire();
    this.StuckLayer = (MyLayerMask) (1 << LayerManager.MovingPlatform | 1 << LayerManager.Wall);
    base.EditorInit();
  }

  public override void OnAwake(int uid)
  {
    this.TargetBeUnit?.SafeSetReferenceID(uid);
    this.TargetBeUnitGroup?.SafeSetReferenceID(uid);
    this.Velocity?.SafeSetReferenceID(uid);
    this.Duration?.SafeSetReferenceID(uid);
    this.Gravity?.SafeSetReferenceID(uid);
    this.Damage?.SafeSetReferenceID(uid);
    this.HitDirType?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonHitFlyEnemy commonHitFlyEnemy = ReferencePool.Acquire<CommonHitFlyEnemy>();
    commonHitFlyEnemy.TargetBeUnit = this.TargetBeUnit?.Copy();
    commonHitFlyEnemy.TargetBeUnitGroup = this.TargetBeUnitGroup?.Copy();
    commonHitFlyEnemy.HitDirType = this.HitDirType?.Copy();
    commonHitFlyEnemy.Velocity = this.Velocity?.Copy();
    commonHitFlyEnemy.Duration = this.Duration?.Copy();
    commonHitFlyEnemy.Gravity = this.Gravity?.Copy();
    commonHitFlyEnemy.Damage = this.Damage?.Copy();
    commonHitFlyEnemy.StopLayer = this.StopLayer;
    commonHitFlyEnemy.StuckLayer = this.StuckLayer;
    return (IComponent) commonHitFlyEnemy;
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
    if (hitDirType == null)
      return;
    ((IReference) hitDirType).Release();
  }

  public override bool OnEnter()
  {
    if (this.Caster.IsNetworkedPlayer())
      return false;
    SharedPVector3 velocity1 = this.Velocity;
    Vector3 vector3 = velocity1 != null ? velocity1.Value : Vector3.zero;
    SharedPInt duration1 = this.Duration;
    int duration2 = duration1 != null ? duration1.Value : 1000;
    int stopLayer = this.StopLayer.value;
    int stuckLayer = this.StuckLayer.value;
    SharedPFloat gravity1 = this.Gravity;
    float gravity2 = gravity1 != null ? gravity1.Value : -9.8f;
    SharedPFloat damage = this.Damage;
    float damageValue = damage != null ? damage.Value : 0.0f;
    if (this.TargetBeUnit != null && this.TargetBeUnit.Value != null && !this.TargetBeUnit.Value.HasState(StateFlag.DontBeBeatBack))
    {
      Vector3 velocity2 = vector3;
      if (this.HitDirType != null)
        velocity2 = this.HitDirType.Velocity(this.TargetBeUnit.Value, this.Owner, this.Owner.ExcelID);
      this.HitFly(this.TargetBeUnit.Value, velocity2, duration2, (LayerMask) stopLayer, (LayerMask) stuckLayer, gravity2, damageValue);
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
          this.HitFly(beUnit, velocity3, duration2, (LayerMask) stopLayer, (LayerMask) stuckLayer, gravity2, damageValue);
        }
      }
    }
    return true;
  }

  private void HitFly(
    BeUnit enemyUnit,
    Vector3 velocity,
    int duration,
    LayerMask stopLayer,
    LayerMask stuckLayer,
    float gravity,
    float damageValue)
  {
    if (!(enemyUnit is BeAIUnit beAiUnit) || (Object) beAiUnit.beObject == (Object) null || (Object) beAiUnit.beObject.AI == (Object) null || this.Type == ComponentType.Entity && !beAiUnit.beObject.TryGetHitFlyEntityFilter(this.OwnerExcelID))
      return;
    Vector3 vector3 = beAiUnit.beObject.transform.InverseTransformDirection(velocity.normalized);
    AnimatorMonitor animatorMonitor = beAiUnit.beObject.AnimatorMonitor;
    if ((Object) animatorMonitor != (Object) null)
    {
      animatorMonitor.SetBeHitHorizontalMovementParameter(vector3.x, 1f);
      animatorMonitor.SetBeHitForwardMovementParameter(vector3.z, 1f);
    }
    if (beAiUnit.HasState(StateFlag.DontBeBeatBack) || beAiUnit.HasState(StateFlag.DontBeAdsorption))
      return;
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      int networkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId((BeUnit) beAiUnit);
      v3 v3 = new v3()
      {
        X = velocity.x,
        Y = velocity.y,
        Z = velocity.z
      };
      HitFlyData hitFlyData = new HitFlyData()
      {
        Velocity = v3,
        Duration = duration,
        StopLayer = (int) stopLayer,
        StuckLayer = (int) stuckLayer,
        Gravity = gravity,
        DamageValue = damageValue
      };
      RoomManagerDemo.SendActionSubMsg<CS_HitFlyNotify>(new CS_HitFlyNotify()
      {
        NetId = networkedId,
        Data = hitFlyData
      });
    }
    else
    {
      MoveData hitFlyRequest = MoveDataExtensions.CreateHitFlyRequest(velocity, duration, stopLayer, stuckLayer, gravity, damageValue);
      Singleton<AIMovementManager>.GetInstance().RequestMovement(beAiUnit, hitFlyRequest);
    }
  }

  public override bool OnExit() => true;

  public interface IHitDir : 
    IDynamicParams<CommonHitFlyEnemy.IHitDir>,
    IDynamicReference,
    IDynamicCopy<CommonHitFlyEnemy.IHitDir>,
    IReference,
    IDynamicEditorInit
  {
    Vector3 Velocity(BeUnit target, BeUnit owner, int ownerExcelID);
  }

  public abstract class IHitDirBase : 
    CommonHitFlyEnemy.IHitDir,
    IDynamicParams<CommonHitFlyEnemy.IHitDir>,
    IDynamicReference,
    IDynamicCopy<CommonHitFlyEnemy.IHitDir>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPFloat Force;

    public virtual void SafeSetReferenceID(int uid) => this.Force?.SafeSetReferenceID(uid);

    public abstract CommonHitFlyEnemy.IHitDir Copy();

    public virtual void Clear()
    {
      SharedPFloat force = this.Force;
      if (force == null)
        return;
      ((IReference) force).Release();
    }

    public CommonHitFlyEnemy.IHitDirBase CopySelf(CommonHitFlyEnemy.IHitDirBase hitDir)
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

  public class CustomDir : CommonHitFlyEnemy.IHitDirBase
  {
    public SharedPVector3 Dir;

    public override void SafeSetReferenceID(int uid)
    {
      base.SafeSetReferenceID(uid);
      this.Dir?.SafeSetReferenceID(uid);
    }

    public override CommonHitFlyEnemy.IHitDir Copy()
    {
      CommonHitFlyEnemy.CustomDir hitDir = ReferencePool.Acquire<CommonHitFlyEnemy.CustomDir>();
      this.CopySelf((CommonHitFlyEnemy.IHitDirBase) hitDir);
      hitDir.Dir = this.Dir?.Copy();
      return (CommonHitFlyEnemy.IHitDir) hitDir;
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

  public class EntityDir : CommonHitFlyEnemy.IHitDirBase
  {
    public SharedPBeUnit HitEntity;

    public override void SafeSetReferenceID(int uid)
    {
      base.SafeSetReferenceID(uid);
      this.HitEntity?.SafeSetReferenceID(uid);
    }

    public override CommonHitFlyEnemy.IHitDir Copy()
    {
      CommonHitFlyEnemy.EntityDir hitDir = ReferencePool.Acquire<CommonHitFlyEnemy.EntityDir>();
      this.CopySelf((CommonHitFlyEnemy.IHitDirBase) hitDir);
      hitDir.HitEntity = this.HitEntity?.Copy();
      return (CommonHitFlyEnemy.IHitDir) hitDir;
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

  public class OppositeEntityDir : CommonHitFlyEnemy.IHitDirBase
  {
    public SharedPBeUnit HitEntity;

    public override void SafeSetReferenceID(int uid)
    {
      base.SafeSetReferenceID(uid);
      this.HitEntity?.SafeSetReferenceID(uid);
    }

    public override CommonHitFlyEnemy.IHitDir Copy()
    {
      CommonHitFlyEnemy.EntityDir entityDir = ReferencePool.Acquire<CommonHitFlyEnemy.EntityDir>();
      entityDir.HitEntity = this.HitEntity?.Copy();
      return (CommonHitFlyEnemy.IHitDir) entityDir;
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

  public class CharacterDir : CommonHitFlyEnemy.IHitDirBase
  {
    public override CommonHitFlyEnemy.IHitDir Copy()
    {
      CommonHitFlyEnemy.EntityDir hitDir = ReferencePool.Acquire<CommonHitFlyEnemy.EntityDir>();
      this.CopySelf((CommonHitFlyEnemy.IHitDirBase) hitDir);
      return (CommonHitFlyEnemy.IHitDir) hitDir;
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
