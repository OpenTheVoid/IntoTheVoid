// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BuffEventParamsForComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Linq;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class BuffEventParamsForComponent
{
  public abstract class BuffEventParamsBase : 
    IBuffEventTriggerForComponent<BuffEventParamsForComponent.BuffEventParamsBase>,
    IDynamicParams<BuffEventParamsForComponent.BuffEventParamsBase>,
    IDynamicReference,
    IDynamicCopy<BuffEventParamsForComponent.BuffEventParamsBase>,
    IReference,
    IDynamicEditorInit
  {
    public abstract void Invoke(BuffUnit buff);

    public abstract void SafeSetReferenceID(int uid);

    public abstract BuffEventParamsForComponent.BuffEventParamsBase Copy();

    public abstract void Clear();
    public void EditorInit()
    {
    }
  }

  public class OnHitOther : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPBeUnit Other;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.DamageInfoCache damageInfoCache;
      if (!buff.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHitOther, out damageInfoCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        BeUnit receiver = damageInfoCache.DamageProcessInfo.Receiver;
        if (receiver == null)
          return;
        this.Other?.SetValue(receiver);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.Other?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnHitOther onHitOther = ReferencePool.Acquire<BuffEventParamsForComponent.OnHitOther>();
      onHitOther.Other = this.Other?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onHitOther;
    }

    public override void Clear()
    {
      SharedPBeUnit other = this.Other;
      if (other == null)
        return;
      ((IReference) other).Release();
    }
  }

  public class OnHitOtherAfter : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPBeUnit Other;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.DamageInfoCache damageInfoCache;
      if (!buff.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHitOtherAfter, out damageInfoCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        BeUnit receiver = damageInfoCache.DamageProcessInfo?.Receiver;
        if (receiver == null)
          return;
        this.Other?.SetValue(receiver);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.Other?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnHitOtherAfter onHitOtherAfter = ReferencePool.Acquire<BuffEventParamsForComponent.OnHitOtherAfter>();
      onHitOtherAfter.Other = this.Other?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onHitOtherAfter;
    }

    public override void Clear()
    {
      SharedPBeUnit other = this.Other;
      if (other == null)
        return;
      ((IReference) other).Release();
    }
  }

  public class OnHitOtherBefore : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPBeUnit Other;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.DamageInfoCache damageInfoCache;
      if (!buff.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHitOtherBefore, out damageInfoCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        BeUnit receiver = damageInfoCache.DamageProcessInfo?.Receiver;
        if (receiver == null)
          return;
        this.Other?.SetValue(receiver);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.Other?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnHitOtherBefore onHitOtherBefore = ReferencePool.Acquire<BuffEventParamsForComponent.OnHitOtherBefore>();
      onHitOtherBefore.Other = this.Other?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onHitOtherBefore;
    }

    public override void Clear()
    {
      SharedPBeUnit other = this.Other;
      if (other == null)
        return;
      ((IReference) other).Release();
    }
  }

  public class OnHit : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPFloat R_Target;
    public SharedPBool R_IsSeckill;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.DamageInfoCache damageInfoCache;
      if (!buff.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHit, out damageInfoCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (damageInfoCache.DamageProcessInfo == null)
          return;
        this.R_Target?.SetValue(damageInfoCache.DamageProcessInfo.damage);
        this.R_IsSeckill?.SetValue(damageInfoCache.DamageProcessInfo.HasFlag(DamageFlag.Seckill));
      }
    }

    public override void SafeSetReferenceID(int uid)
    {
      this.R_Target?.SafeSetReferenceID(uid);
      this.R_IsSeckill?.SafeSetReferenceID(uid);
    }

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnHit onHit = ReferencePool.Acquire<BuffEventParamsForComponent.OnHit>();
      onHit.R_Target = this.R_Target?.Copy();
      onHit.R_IsSeckill = this.R_IsSeckill?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onHit;
    }

    public override void Clear()
    {
      SharedPFloat rTarget = this.R_Target;
      if (rTarget != null)
        ((IReference) rTarget).Release();
      SharedPBool rIsSeckill = this.R_IsSeckill;
      if (rIsSeckill == null)
        return;
      ((IReference) rIsSeckill).Release();
    }
  }

  public class OnHitAfter : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPFloat R_Target;
    public SharedPBool R_IsSeckill;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.DamageInfoCache damageInfoCache;
      if (!buff.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHitAfter, out damageInfoCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (damageInfoCache.DamageProcessInfo == null)
          return;
        this.R_Target?.SetValue(damageInfoCache.DamageProcessInfo.damage);
        this.R_IsSeckill?.SetValue(damageInfoCache.DamageProcessInfo.HasFlag(DamageFlag.Seckill));
      }
    }

    public override void SafeSetReferenceID(int uid)
    {
      this.R_Target?.SafeSetReferenceID(uid);
      this.R_IsSeckill?.SafeSetReferenceID(uid);
    }

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnHitAfter onHitAfter = ReferencePool.Acquire<BuffEventParamsForComponent.OnHitAfter>();
      onHitAfter.R_Target = this.R_Target?.Copy();
      onHitAfter.R_IsSeckill = this.R_IsSeckill?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onHitAfter;
    }

    public override void Clear()
    {
      SharedPFloat rTarget = this.R_Target;
      if (rTarget != null)
        ((IReference) rTarget).Release();
      SharedPBool rIsSeckill = this.R_IsSeckill;
      if (rIsSeckill == null)
        return;
      ((IReference) rIsSeckill).Release();
    }
  }

  public class OnKillOther : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPBeUnit Other;
    public SharedPVector3 R_BeUnitChestPosition;
    public SharedPVector3 R_HitObjPosition;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.DamageInfoCache damageInfoCache;
      if (!buff.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnKillOther, out damageInfoCache))
      {
        LogManager.LogError("BuffUnit OnKillOther 未获取到数据！！");
      }
      else
      {
        DamageProcessInfo damageProcessInfo = damageInfoCache.DamageProcessInfo;
        if (damageProcessInfo == null)
          return;
        this.Other?.SetValue(damageProcessInfo.Receiver);
        if ((Object) damageProcessInfo.Receiver.beObject != (Object) null)
          this.R_BeUnitChestPosition?.SetValue(damageProcessInfo.Receiver.beObject.GetPointPos(TPSData.PointType.chest));
        this.R_HitObjPosition?.SetValue(damageProcessInfo.hurtBox.gameObject.transform.position);
      }
    }

    public override void SafeSetReferenceID(int uid)
    {
      this.Other?.SafeSetReferenceID(uid);
      this.R_BeUnitChestPosition?.SafeSetReferenceID(uid);
      this.R_HitObjPosition?.SafeSetReferenceID(uid);
    }

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnKillOther onKillOther = ReferencePool.Acquire<BuffEventParamsForComponent.OnKillOther>();
      onKillOther.Other = this.Other?.Copy();
      onKillOther.R_BeUnitChestPosition = this.R_BeUnitChestPosition?.Copy();
      onKillOther.R_HitObjPosition = this.R_HitObjPosition?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onKillOther;
    }

    public override void Clear()
    {
      SharedPBeUnit other = this.Other;
      if (other != null)
        ((IReference) other).Release();
      SharedPVector3 unitChestPosition = this.R_BeUnitChestPosition;
      if (unitChestPosition != null)
        ((IReference) unitChestPosition).Release();
      SharedPVector3 rHitObjPosition = this.R_HitObjPosition;
      if (rHitObjPosition == null)
        return;
      ((IReference) rHitObjPosition).Release();
    }
  }

  public class OnKillOtherBefore : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPBeUnit Other;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.DamageInfoCache damageInfoCache;
      if (!buff.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnKillOtherBefore, out damageInfoCache))
      {
        LogManager.LogError("BuffUnit OnKillOtherBefore 未获取到数据！！");
      }
      else
      {
        BeUnit receiver = damageInfoCache.DamageProcessInfo?.Receiver;
        if (receiver == null)
          return;
        this.Other?.SetValue(receiver);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.Other?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnKillOtherBefore onKillOtherBefore = ReferencePool.Acquire<BuffEventParamsForComponent.OnKillOtherBefore>();
      onKillOtherBefore.Other = this.Other?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onKillOtherBefore;
    }

    public override void Clear()
    {
      SharedPBeUnit other = this.Other;
      if (other == null)
        return;
      ((IReference) other).Release();
    }
  }

  public class OnAttrValueChange : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public AttributeType AttrType;
    public SharedPFloat R_ChangeValue;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.OnAttrValueChange onAttrValueChange;
      if (!buff.TryGetEventArg<EventParams.OnAttrValueChange>(BuffTriggerEventType.OnAttrValueChange, out onAttrValueChange))
      {
        LogManager.LogError("BuffUnit OnKillOtherBefore 未获取到数据！！");
      }
      else
      {
        if ((AttributeType) onAttrValueChange.AttrType != this.AttrType)
          return;
        this.R_ChangeValue?.SetValue(onAttrValueChange.ChangeValue);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.R_ChangeValue?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnAttrValueChange onAttrValueChange = ReferencePool.Acquire<BuffEventParamsForComponent.OnAttrValueChange>();
      onAttrValueChange.AttrType = this.AttrType;
      onAttrValueChange.R_ChangeValue = this.R_ChangeValue?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onAttrValueChange;
    }

    public override void Clear()
    {
      SharedPFloat rChangeValue = this.R_ChangeValue;
      if (rChangeValue == null)
        return;
      ((IReference) rChangeValue).Release();
    }
  }

  public class OnInteract : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPBeUnit Other;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.EntityUnitCache entityUnitCache;
      if (!buff.TryGetEventArg<EventParams.EntityUnitCache>(BuffTriggerEventType.OnInteract, out entityUnitCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (entityUnitCache.Entity == null)
          return;
        this.Other?.SetValue((BeUnit) entityUnitCache.Entity);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.Other?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnInteract onInteract = ReferencePool.Acquire<BuffEventParamsForComponent.OnInteract>();
      onInteract.Other = this.Other?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onInteract;
    }

    public override void Clear()
    {
      SharedPBeUnit other = this.Other;
      if (other == null)
        return;
      ((IReference) other).Release();
    }
  }

  public class OnSkillStart : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_SkillID;
    public SharedPFloat R_SkillCost;
    public SharedPFloat R_BaseSkillCD;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.SkillUnitCache skillUnitCache;
      if (!buff.TryGetEventArg<EventParams.SkillUnitCache>(BuffTriggerEventType.OnSkillStart, out skillUnitCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (skillUnitCache.Skill == null)
          return;
        int excelId = skillUnitCache.Skill.ExcelID;
        this.R_SkillID?.SetValue(excelId);
        this.R_SkillCost?.SetValue(skillUnitCache.Skill.GetSkillAttrValue(SkillAttr.AttrType.CostValue));
        if (this.R_BaseSkillCD == null)
          return;
        this.R_BaseSkillCD?.SetValue((float) Singleton<ExcelDataLoader>.instance.Get<AllSkillSht>(excelId).CoolDown);
      }
    }

    public override void SafeSetReferenceID(int uid)
    {
      this.R_SkillID?.SafeSetReferenceID(uid);
      this.R_SkillCost?.SafeSetReferenceID(uid);
      this.R_BaseSkillCD?.SafeSetReferenceID(uid);
    }

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnSkillStart onSkillStart = ReferencePool.Acquire<BuffEventParamsForComponent.OnSkillStart>();
      onSkillStart.R_SkillID = this.R_SkillID?.Copy();
      onSkillStart.R_SkillCost = this.R_SkillCost?.Copy();
      onSkillStart.R_BaseSkillCD = this.R_BaseSkillCD?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onSkillStart;
    }

    public override void Clear()
    {
      SharedPInt rSkillId = this.R_SkillID;
      if (rSkillId != null)
        ((IReference) rSkillId).Release();
      SharedPFloat rSkillCost = this.R_SkillCost;
      if (rSkillCost != null)
        ((IReference) rSkillCost).Release();
      SharedPFloat rBaseSkillCd = this.R_BaseSkillCD;
      if (rBaseSkillCd == null)
        return;
      ((IReference) rBaseSkillCd).Release();
    }
  }

  public class OnSkillEnergyCost : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_SkillID;
    public SharedPFloat R_SkillCost;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.SkillUnitCache skillUnitCache;
      if (!buff.TryGetEventArg<EventParams.SkillUnitCache>(BuffTriggerEventType.OnSkillEnergyCost, out skillUnitCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (skillUnitCache.Skill == null)
          return;
        this.R_SkillID?.SetValue(skillUnitCache.Skill.ExcelID);
        this.R_SkillCost?.SetValue(skillUnitCache.Cost);
      }
    }

    public override void SafeSetReferenceID(int uid)
    {
      this.R_SkillID?.SafeSetReferenceID(uid);
      this.R_SkillCost?.SafeSetReferenceID(uid);
    }

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnSkillEnergyCost onSkillEnergyCost = ReferencePool.Acquire<BuffEventParamsForComponent.OnSkillEnergyCost>();
      onSkillEnergyCost.R_SkillID = this.R_SkillID?.Copy();
      onSkillEnergyCost.R_SkillCost = this.R_SkillCost?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onSkillEnergyCost;
    }

    public override void Clear()
    {
      SharedPInt rSkillId = this.R_SkillID;
      if (rSkillId != null)
        ((IReference) rSkillId).Release();
      SharedPFloat rSkillCost = this.R_SkillCost;
      if (rSkillCost == null)
        return;
      ((IReference) rSkillCost).Release();
    }
  }

  public class OnSkillCreateEntityBefore : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_SkillID;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.SkillUnitCache skillUnitCache;
      if (!buff.TryGetEventArg<EventParams.SkillUnitCache>(BuffTriggerEventType.OnSkillCreateEntityBefore, out skillUnitCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (skillUnitCache.Skill == null)
          return;
        this.R_SkillID?.SetValue(skillUnitCache.Skill.ExcelID);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.R_SkillID?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnSkillCreateEntityBefore createEntityBefore = ReferencePool.Acquire<BuffEventParamsForComponent.OnSkillCreateEntityBefore>();
      createEntityBefore.R_SkillID = this.R_SkillID?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) createEntityBefore;
    }

    public override void Clear()
    {
      SharedPInt rSkillId = this.R_SkillID;
      if (rSkillId == null)
        return;
      ((IReference) rSkillId).Release();
    }
  }

  public class OnSkillCreateEntityAfter : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_SkillID;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.SkillUnitCache skillUnitCache;
      if (!buff.TryGetEventArg<EventParams.SkillUnitCache>(BuffTriggerEventType.OnSkillCreateEntityAfter, out skillUnitCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (skillUnitCache.Skill == null)
          return;
        this.R_SkillID?.SetValue(skillUnitCache.Skill.ExcelID);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.R_SkillID?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnSkillCreateEntityAfter createEntityAfter = ReferencePool.Acquire<BuffEventParamsForComponent.OnSkillCreateEntityAfter>();
      createEntityAfter.R_SkillID = this.R_SkillID?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) createEntityAfter;
    }

    public override void Clear()
    {
      SharedPInt rSkillId = this.R_SkillID;
      if (rSkillId == null)
        return;
      ((IReference) rSkillId).Release();
    }
  }

  public class OnSkillStartCoolDown : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_SkillID;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.SkillUnitCache skillUnitCache;
      if (!buff.TryGetEventArg<EventParams.SkillUnitCache>(BuffTriggerEventType.OnSkillStartCoolDown, out skillUnitCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (skillUnitCache.Skill == null)
          return;
        this.R_SkillID?.SetValue(skillUnitCache.Skill.ExcelID);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.R_SkillID?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnSkillStartCoolDown skillStartCoolDown = ReferencePool.Acquire<BuffEventParamsForComponent.OnSkillStartCoolDown>();
      skillStartCoolDown.R_SkillID = this.R_SkillID?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) skillStartCoolDown;
    }

    public override void Clear()
    {
      SharedPInt rSkillId = this.R_SkillID;
      if (rSkillId == null)
        return;
      ((IReference) rSkillId).Release();
    }
  }

  public class OnSkillEndCoolDown : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_SkillID;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.SkillUnitCache skillUnitCache;
      if (!buff.TryGetEventArg<EventParams.SkillUnitCache>(BuffTriggerEventType.OnSkillEndCoolDown, out skillUnitCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (skillUnitCache.Skill == null)
          return;
        this.R_SkillID?.SetValue(skillUnitCache.Skill.ExcelID);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.R_SkillID?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnSkillEndCoolDown skillEndCoolDown = ReferencePool.Acquire<BuffEventParamsForComponent.OnSkillEndCoolDown>();
      skillEndCoolDown.R_SkillID = this.R_SkillID?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) skillEndCoolDown;
    }

    public override void Clear()
    {
      SharedPInt rSkillId = this.R_SkillID;
      if (rSkillId == null)
        return;
      ((IReference) rSkillId).Release();
    }
  }

  public class OnSkillComplete : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_SkillID;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.SkillUnitCache skillUnitCache;
      if (!buff.TryGetEventArg<EventParams.SkillUnitCache>(BuffTriggerEventType.OnSkillComplete, out skillUnitCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (skillUnitCache.Skill == null)
          return;
        this.R_SkillID?.SetValue(skillUnitCache.Skill.ExcelID);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.R_SkillID?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnSkillComplete onSkillComplete = ReferencePool.Acquire<BuffEventParamsForComponent.OnSkillComplete>();
      onSkillComplete.R_SkillID = this.R_SkillID?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onSkillComplete;
    }

    public override void Clear()
    {
      SharedPInt rSkillId = this.R_SkillID;
      if (rSkillId == null)
        return;
      ((IReference) rSkillId).Release();
    }
  }

  public class OnCharacterEnterRoom : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_RoomID;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.IntCache intCache;
      if (!buff.TryGetEventArg<EventParams.IntCache>(BuffTriggerEventType.OnCharacterEnterRoom, out intCache))
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      else
        this.R_RoomID?.SetValue(intCache.Value);
    }

    public override void SafeSetReferenceID(int uid) => this.R_RoomID?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnCharacterEnterRoom characterEnterRoom = ReferencePool.Acquire<BuffEventParamsForComponent.OnCharacterEnterRoom>();
      characterEnterRoom.R_RoomID = this.R_RoomID?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) characterEnterRoom;
    }

    public override void Clear()
    {
      SharedPInt rRoomId = this.R_RoomID;
      if (rRoomId == null)
        return;
      ((IReference) rRoomId).Release();
    }
  }

  public class AfterAddBuff : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_BuffID;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.BuffUnitCache buffUnitCache;
      if (!buff.TryGetEventArg<EventParams.BuffUnitCache>(BuffTriggerEventType.AfterAddBuff, out buffUnitCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (buffUnitCache.Buff == null)
          return;
        this.R_BuffID?.SetValue(buffUnitCache.Buff.ExcelID);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.R_BuffID?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.AfterAddBuff afterAddBuff = ReferencePool.Acquire<BuffEventParamsForComponent.AfterAddBuff>();
      afterAddBuff.R_BuffID = this.R_BuffID?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) afterAddBuff;
    }

    public override void Clear()
    {
      SharedPInt rBuffId = this.R_BuffID;
      if (rBuffId == null)
        return;
      ((IReference) rBuffId).Release();
    }
  }

  public class OnGetRelic : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_RelicID;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.IntCache intCache;
      if (!buff.TryGetEventArg<EventParams.IntCache>(BuffTriggerEventType.OnGetRelic, out intCache))
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      else
        this.R_RelicID?.SetValue(intCache.Value);
    }

    public override void SafeSetReferenceID(int uid) => this.R_RelicID?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnGetRelic onGetRelic = ReferencePool.Acquire<BuffEventParamsForComponent.OnGetRelic>();
      onGetRelic.R_RelicID = this.R_RelicID?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onGetRelic;
    }

    public override void Clear()
    {
      SharedPInt rRelicId = this.R_RelicID;
      if (rRelicId == null)
        return;
      ((IReference) rRelicId).Release();
    }
  }

  public class OnRemoveBuff : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_BuffID;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.BuffUnitCache buffUnitCache;
      if (!buff.TryGetEventArg<EventParams.BuffUnitCache>(BuffTriggerEventType.OnRemoveBuff, out buffUnitCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (buffUnitCache.Buff == null)
          return;
        this.R_BuffID?.SetValue(buffUnitCache.Buff.ExcelID);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.R_BuffID?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnRemoveBuff onRemoveBuff = ReferencePool.Acquire<BuffEventParamsForComponent.OnRemoveBuff>();
      onRemoveBuff.R_BuffID = this.R_BuffID?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onRemoveBuff;
    }

    public override void Clear()
    {
      SharedPInt rBuffId = this.R_BuffID;
      if (rBuffId == null)
        return;
      ((IReference) rBuffId).Release();
    }
  }

  public class AfterRemoveBuff : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_BuffID;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.BuffUnitCache buffUnitCache;
      if (!buff.TryGetEventArg<EventParams.BuffUnitCache>(BuffTriggerEventType.AfterRemoveBuff, out buffUnitCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (buffUnitCache.Buff == null)
          return;
        this.R_BuffID?.SetValue(buffUnitCache.Buff.ExcelID);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.R_BuffID?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.AfterRemoveBuff afterRemoveBuff = ReferencePool.Acquire<BuffEventParamsForComponent.AfterRemoveBuff>();
      afterRemoveBuff.R_BuffID = this.R_BuffID?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) afterRemoveBuff;
    }

    public override void Clear()
    {
      SharedPInt rBuffId = this.R_BuffID;
      if (rBuffId == null)
        return;
      ((IReference) rBuffId).Release();
    }
  }

  public class OnBeforeCreateEntities : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_EntityID;
    public SharedPBeUnitList R_EntityUnits;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.OnBeforeCreateEntities beforeCreateEntities;
      if (!buff.TryGetEventArg<EventParams.OnBeforeCreateEntities>(BuffTriggerEventType.OnBeforeCreateEntities, out beforeCreateEntities))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        this.R_EntityID?.SetValue(beforeCreateEntities.Info.ID);
        this.R_EntityUnits?.SetValue(beforeCreateEntities.EntityUnits.Cast<BeUnit>().ToList<BeUnit>());
      }
    }

    public override void SafeSetReferenceID(int uid)
    {
      this.R_EntityID?.SafeSetReferenceID(uid);
      this.R_EntityUnits?.SafeSetReferenceID(uid);
    }

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnBeforeCreateEntities beforeCreateEntities = ReferencePool.Acquire<BuffEventParamsForComponent.OnBeforeCreateEntities>();
      beforeCreateEntities.R_EntityID = this.R_EntityID?.Copy();
      beforeCreateEntities.R_EntityUnits = this.R_EntityUnits?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) beforeCreateEntities;
    }

    public override void Clear()
    {
      SharedPInt rEntityId = this.R_EntityID;
      if (rEntityId != null)
        ((IReference) rEntityId).Release();
      SharedPBeUnitList rEntityUnits = this.R_EntityUnits;
      if (rEntityUnits == null)
        return;
      ((IReference) rEntityUnits).Release();
    }
  }

  public class OnEntityDestroy : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_EntityID;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.EntityUnitCache entityUnitCache;
      if (!buff.TryGetEventArg<EventParams.EntityUnitCache>(BuffTriggerEventType.OnDestroyEntities, out entityUnitCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (entityUnitCache.Entity == null)
          return;
        this.R_EntityID?.SetValue(entityUnitCache.Entity.ExcelID);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.R_EntityID?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnEntityDestroy onEntityDestroy = ReferencePool.Acquire<BuffEventParamsForComponent.OnEntityDestroy>();
      onEntityDestroy.R_EntityID = this.R_EntityID?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onEntityDestroy;
    }

    public override void Clear()
    {
      SharedPInt rEntityId = this.R_EntityID;
      if (rEntityId == null)
        return;
      ((IReference) rEntityId).Release();
    }
  }

  public class OnEntityInvalid : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_EntityID;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.EntityUnitCache entityUnitCache;
      if (!buff.TryGetEventArg<EventParams.EntityUnitCache>(BuffTriggerEventType.OnEntityInvalid, out entityUnitCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (entityUnitCache.Entity == null)
          return;
        this.R_EntityID?.SetValue(entityUnitCache.Entity.ExcelID);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.R_EntityID?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnEntityInvalid onEntityInvalid = ReferencePool.Acquire<BuffEventParamsForComponent.OnEntityInvalid>();
      onEntityInvalid.R_EntityID = this.R_EntityID?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onEntityInvalid;
    }

    public override void Clear()
    {
      SharedPInt rEntityId = this.R_EntityID;
      if (rEntityId == null)
        return;
      ((IReference) rEntityId).Release();
    }
  }

  public class OnBreakWeaknesses : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public override void Invoke(BuffUnit buff)
    {
      if (buff.TryGetEventArg<EventParams.EntityUnitCache>(BuffTriggerEventType.OnEntityInvalid, out EventParams.EntityUnitCache _))
        return;
      LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
    }

    public override void SafeSetReferenceID(int uid)
    {
    }

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      return (BuffEventParamsForComponent.BuffEventParamsBase) ReferencePool.Acquire<BuffEventParamsForComponent.OnBreakWeaknesses>();
    }

    public override void Clear()
    {
    }
  }

  public class OnAddGold : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPFloat R_ChangeValue;
    public SharedPFloat R_FinalValue;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.OnAttrValueChange onAttrValueChange;
      if (!buff.TryGetEventArg<EventParams.OnAttrValueChange>(BuffTriggerEventType.OnAttrValueChange, out onAttrValueChange))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (onAttrValueChange.AttrType != 24 || (double) onAttrValueChange.ChangeValue < 0.0)
          return;
        this.R_ChangeValue?.SetValue(onAttrValueChange.ChangeValue);
        this.R_FinalValue?.SetValue(onAttrValueChange.FinalValue);
      }
    }

    public override void SafeSetReferenceID(int uid)
    {
      this.R_ChangeValue?.SafeSetReferenceID(uid);
      this.R_FinalValue?.SafeSetReferenceID(uid);
    }

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnAddGold onAddGold = ReferencePool.Acquire<BuffEventParamsForComponent.OnAddGold>();
      onAddGold.R_ChangeValue = this.R_ChangeValue?.Copy();
      onAddGold.R_FinalValue = this.R_FinalValue?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onAddGold;
    }

    public override void Clear()
    {
      SharedPFloat rChangeValue = this.R_ChangeValue;
      if (rChangeValue != null)
        ((IReference) rChangeValue).Release();
      SharedPFloat rFinalValue = this.R_FinalValue;
      if (rFinalValue == null)
        return;
      ((IReference) rFinalValue).Release();
    }
  }

  public class OnCostGold : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPFloat R_ChangeValue;
    public SharedPFloat R_FinalValue;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.OnAttrValueChange onAttrValueChange;
      if (!buff.TryGetEventArg<EventParams.OnAttrValueChange>(BuffTriggerEventType.OnAttrValueChange, out onAttrValueChange))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (onAttrValueChange.AttrType != 24 || (double) onAttrValueChange.ChangeValue > 0.0)
          return;
        this.R_ChangeValue?.SetValue(onAttrValueChange.ChangeValue);
        this.R_FinalValue?.SetValue(onAttrValueChange.FinalValue);
      }
    }

    public override void SafeSetReferenceID(int uid)
    {
      this.R_ChangeValue?.SafeSetReferenceID(uid);
      this.R_FinalValue?.SafeSetReferenceID(uid);
    }

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnCostGold onCostGold = ReferencePool.Acquire<BuffEventParamsForComponent.OnCostGold>();
      onCostGold.R_ChangeValue = this.R_ChangeValue?.Copy();
      onCostGold.R_FinalValue = this.R_FinalValue?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onCostGold;
    }

    public override void Clear()
    {
      SharedPFloat rChangeValue = this.R_ChangeValue;
      if (rChangeValue != null)
        ((IReference) rChangeValue).Release();
      SharedPFloat rFinalValue = this.R_FinalValue;
      if (rFinalValue == null)
        return;
      ((IReference) rFinalValue).Release();
    }
  }

  public class OnReload : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_CurCount;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.IntCache intCache;
      if (!buff.TryGetEventArg<EventParams.IntCache>(BuffTriggerEventType.OnBeginReload, out intCache))
        LogManager.LogError("BuffUnit OnBeginReload 未获取到数据！！");
      else
        this.R_CurCount?.SetValue(intCache.Value);
    }

    public override void SafeSetReferenceID(int uid) => this.R_CurCount?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnReload onReload = ReferencePool.Acquire<BuffEventParamsForComponent.OnReload>();
      onReload.R_CurCount = this.R_CurCount?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onReload;
    }

    public override void Clear()
    {
      SharedPInt rCurCount = this.R_CurCount;
      if (rCurCount == null)
        return;
      ((IReference) rCurCount).Release();
    }
  }

  public class OnSkillN2 : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPInt R_SkillID;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.SkillUnitCache skillUnitCache;
      if (!buff.TryGetEventArg<EventParams.SkillUnitCache>(BuffTriggerEventType.OnSkillN2Start, out skillUnitCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (skillUnitCache.Skill == null)
          return;
        this.R_SkillID?.SetValue(skillUnitCache.Skill.ExcelID);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.R_SkillID?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnSkillN2 onSkillN2 = ReferencePool.Acquire<BuffEventParamsForComponent.OnSkillN2>();
      onSkillN2.R_SkillID = this.R_SkillID?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onSkillN2;
    }

    public override void Clear()
    {
      SharedPInt rSkillId = this.R_SkillID;
      if (rSkillId == null)
        return;
      ((IReference) rSkillId).Release();
    }
  }

  public class OnCharacterLoginOrExit : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public override void Invoke(BuffUnit buff)
    {
      if (buff.TryGetEventArg<EventParams.CharacterUnitCache>(BuffTriggerEventType.OnCharaExitBattle, out EventParams.CharacterUnitCache _))
        return;
      LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
    }

    public override void SafeSetReferenceID(int uid)
    {
    }

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      return (BuffEventParamsForComponent.BuffEventParamsBase) ReferencePool.Acquire<BuffEventParamsForComponent.OnCharacterLoginOrExit>();
    }

    public override void Clear()
    {
    }
  }

  public class OnFalter : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public BuffTriggerEventType buffTriggerEventType;
    public SharedPVector3 R_HitPos;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.DamageInfoCache damageInfoCache;
      if (!buff.TryGetEventArg<EventParams.DamageInfoCache>(this.buffTriggerEventType, out damageInfoCache))
      {
        LogManager.LogError("BuffUnit OnHit 未获取到数据！！");
      }
      else
      {
        if (damageInfoCache.DamageProcessInfo == null)
          return;
        this.R_HitPos?.SetValue(damageInfoCache.DamageProcessInfo.hurtBox.hitPoint);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.R_HitPos?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnFalter onFalter = ReferencePool.Acquire<BuffEventParamsForComponent.OnFalter>();
      onFalter.buffTriggerEventType = this.buffTriggerEventType;
      onFalter.R_HitPos = this.R_HitPos?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) onFalter;
    }

    public override void Clear() => this.R_HitPos?.Clear();
  }

  public class OnAlliedUnitCreate : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPBeUnit R_BeUnit;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.AlliedUnitCache alliedUnitCache;
      if (!buff.TryGetEventArg<EventParams.AlliedUnitCache>(BuffTriggerEventType.OnAlliedUnitCreate, out alliedUnitCache))
      {
        LogManager.LogError("OnAlliedUnitCreate 未获取到数据！！");
      }
      else
      {
        if (alliedUnitCache.AlliedUnit == null)
          return;
        this.R_BeUnit?.SetValue((BeUnit) alliedUnitCache.AlliedUnit);
      }
    }

    public override void SafeSetReferenceID(int uid) => this.R_BeUnit?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnAlliedUnitCreate alliedUnitCreate = ReferencePool.Acquire<BuffEventParamsForComponent.OnAlliedUnitCreate>();
      alliedUnitCreate.R_BeUnit = this.R_BeUnit?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) alliedUnitCreate;
    }

    public override void Clear() => this.R_BeUnit?.Clear();
  }

  public class OnGameGlobalTimeScale : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPFloat R_Value;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.FloatCache floatCache;
      if (!buff.TryGetEventArg<EventParams.FloatCache>(BuffTriggerEventType.OnGameGlobalTimeScale, out floatCache))
        LogManager.LogError("OnGameGlobalTimeScale 未获取到数据！！");
      else
        this.R_Value?.SetValue(floatCache.Value);
    }

    public override void SafeSetReferenceID(int uid) => this.R_Value?.SafeSetReferenceID(uid);

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.OnGameGlobalTimeScale gameGlobalTimeScale = ReferencePool.Acquire<BuffEventParamsForComponent.OnGameGlobalTimeScale>();
      gameGlobalTimeScale.R_Value = this.R_Value?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) gameGlobalTimeScale;
    }

    public override void Clear() => this.R_Value?.Clear();
  }

  public class AddDotBuff : BuffEventParamsForComponent.BuffEventParamsBase
  {
    public SharedPFloat R_Damge;
    public SharedPBeUnit R_BeUnit;

    public override void Invoke(BuffUnit buff)
    {
      EventParams.AddDotBuff addDotBuff;
      if (!buff.TryGetEventArg<EventParams.AddDotBuff>(BuffTriggerEventType.AddDotBuff, out addDotBuff))
      {
        LogManager.LogError("BuffUnit AddDotBuff 未获取到数据！！");
      }
      else
      {
        this.R_Damge?.SetValue(addDotBuff.Info.Damage);
        this.R_BeUnit?.SetValue(addDotBuff.Info.ReceiverSnapShot.owner);
      }
    }

    public override void SafeSetReferenceID(int uid)
    {
      this.R_Damge?.SafeSetReferenceID(uid);
      this.R_BeUnit?.SafeSetReferenceID(uid);
    }

    public override BuffEventParamsForComponent.BuffEventParamsBase Copy()
    {
      BuffEventParamsForComponent.AddDotBuff addDotBuff = ReferencePool.Acquire<BuffEventParamsForComponent.AddDotBuff>();
      addDotBuff.R_Damge = this.R_Damge?.Copy();
      addDotBuff.R_BeUnit = this.R_BeUnit?.Copy();
      return (BuffEventParamsForComponent.BuffEventParamsBase) addDotBuff;
    }

    public override void Clear()
    {
      SharedPFloat rDamge = this.R_Damge;
      if (rDamge != null)
        ((IReference) rDamge).Release();
      SharedPBeUnit rBeUnit = this.R_BeUnit;
      if (rBeUnit == null)
        return;
      ((IReference) rBeUnit).Release();
    }
  }
}
