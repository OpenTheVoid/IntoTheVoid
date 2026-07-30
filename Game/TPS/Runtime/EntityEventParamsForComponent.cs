// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityEventParamsForComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime.GameEvent;

#nullable disable
namespace TPS.RunTime;

public static class EntityEventParamsForComponent
{
  public abstract class EntityEventParamsBase : 
    IEntityEventTriggerForComponent<EntityEventParamsForComponent.EntityEventParamsBase>,
    IDynamicParams<EntityEventParamsForComponent.EntityEventParamsBase>,
    IDynamicReference,
    IDynamicCopy<EntityEventParamsForComponent.EntityEventParamsBase>,
    IReference,
    IDynamicEditorInit
  {
    public abstract void Invoke(EntityUnit entity);

    public abstract void SafeSetReferenceID(int uid);

    public abstract EntityEventParamsForComponent.EntityEventParamsBase Copy();

    public abstract void Clear();
    public void EditorInit()
    {
    }
  }

  public class OnRuneActivate : EntityEventParamsForComponent.EntityEventParamsBase
  {
    public SharedPInt R_effectID;

    public override void Invoke(EntityUnit entity)
    {
      if (!(entity.OriginalCreator is InteractiveUnit originalCreator))
        return;
      EventParams.RuneTypeCacheData runeTypeCacheData;
      if (!entity.TryGetSubEventArg<EventParams.RuneTypeCacheData>(EntitySubTriggerEventType.OnRuneActivate, out runeTypeCacheData))
        LogManager.LogError($"@策划 获取{(Enum) EntitySubTriggerEventType.OnRuneActivate}参数失败，请检查配置");
      else if (!(Singleton<GameEventManager>.instance.GetSpecifyGameEvents((BaseUnit) originalCreator, "GameEventRunBox") is GameEventRuneBox specifyGameEvents))
        LogManager.LogError($"实体 = {entity.ExcelID}, 实体创建者 = {originalCreator.ExcelID} 没有GameEventRunBox");
      else
        this.R_effectID?.SetValue(specifyGameEvents.GetDefaultEffectIDByRunType(runeTypeCacheData.RuneType));
    }

    public override void SafeSetReferenceID(int uid) => this.R_effectID?.SafeSetReferenceID(uid);

    public override EntityEventParamsForComponent.EntityEventParamsBase Copy()
    {
      EntityEventParamsForComponent.OnRuneActivate onRuneActivate = ReferencePool.Acquire<EntityEventParamsForComponent.OnRuneActivate>();
      onRuneActivate.R_effectID = this.R_effectID?.Copy();
      return (EntityEventParamsForComponent.EntityEventParamsBase) onRuneActivate;
    }

    public override void Clear()
    {
      SharedPInt rEffectId = this.R_effectID;
      if (rEffectId == null)
        return;
      ((IReference) rEffectId).Release();
    }
  }

  public class OnEntityUniversalEventEntity : EntityEventParamsForComponent.EntityEventParamsBase
  {
    public SharedPInt EventID;
    public SharedPInt R_Val1;
    public SharedPInt R_Val2;
    public SharedPInt R_Val3;
    public SharedPInt R_Val4;
    public SharedPInt R_Val5;
    private static readonly EntitySubTriggerEventType[] EventArray = new EntitySubTriggerEventType[6]
    {
      EntitySubTriggerEventType.OnEntityUniversalEvent1,
      EntitySubTriggerEventType.OnEntityUniversalEvent2,
      EntitySubTriggerEventType.OnEntityUniversalEvent3,
      EntitySubTriggerEventType.OnEntityUniversalEvent4,
      EntitySubTriggerEventType.OnEntityUniversalEvent5,
      EntitySubTriggerEventType.OnEntityUniversalEvent6
    };

    public override void Invoke(EntityUnit entity)
    {
      if (this.EventID == null)
      {
        LogManager.LogError("@策划 获取实体事件参数组件：OnEntityUniversalEventEntity EventID为空");
      }
      else
      {
        int num = this.EventID.GetValue();
        if (num > EntityEventParamsForComponent.OnEntityUniversalEventEntity.EventArray.Length)
        {
          LogManager.LogError($"未实现事件 EntitySubTriggerEventType.OnEntityUniversalEvent{num}");
        }
        else
        {
          EventParams.Int5Cache int5Cache;
          if (!entity.TryGetSubEventArg<EventParams.Int5Cache>(EntityEventParamsForComponent.OnEntityUniversalEventEntity.EventArray[num - 1], out int5Cache))
          {
            LogManager.LogError($"@策划 获取{EntityEventParamsForComponent.OnEntityUniversalEventEntity.EventArray[num - 1]}参数失败，请检查配置");
          }
          else
          {
            this.R_Val1?.SetValue(int5Cache.val1);
            this.R_Val2?.SetValue(int5Cache.val2);
            this.R_Val3?.SetValue(int5Cache.val3);
            this.R_Val4?.SetValue(int5Cache.val4);
            this.R_Val5?.SetValue(int5Cache.val5);
          }
        }
      }
    }

    public override void SafeSetReferenceID(int uid)
    {
      this.EventID?.SafeSetReferenceID(uid);
      this.R_Val1?.SafeSetReferenceID(uid);
      this.R_Val2?.SafeSetReferenceID(uid);
      this.R_Val3?.SafeSetReferenceID(uid);
      this.R_Val4?.SafeSetReferenceID(uid);
      this.R_Val5?.SafeSetReferenceID(uid);
    }

    public override EntityEventParamsForComponent.EntityEventParamsBase Copy()
    {
      EntityEventParamsForComponent.OnEntityUniversalEventEntity universalEventEntity = ReferencePool.Acquire<EntityEventParamsForComponent.OnEntityUniversalEventEntity>();
      universalEventEntity.EventID = this.EventID?.Copy();
      universalEventEntity.R_Val1 = this.R_Val1?.Copy();
      universalEventEntity.R_Val2 = this.R_Val2?.Copy();
      universalEventEntity.R_Val3 = this.R_Val3?.Copy();
      universalEventEntity.R_Val4 = this.R_Val4?.Copy();
      universalEventEntity.R_Val5 = this.R_Val5?.Copy();
      return (EntityEventParamsForComponent.EntityEventParamsBase) universalEventEntity;
    }

    public override void Clear()
    {
      SharedPInt eventId = this.EventID;
      if (eventId != null)
        ((IReference) eventId).Release();
      SharedPInt rVal1 = this.R_Val1;
      if (rVal1 != null)
        ((IReference) rVal1).Release();
      SharedPInt rVal2 = this.R_Val2;
      if (rVal2 != null)
        ((IReference) rVal2).Release();
      SharedPInt rVal3 = this.R_Val3;
      if (rVal3 != null)
        ((IReference) rVal3).Release();
      SharedPInt rVal4 = this.R_Val4;
      if (rVal4 != null)
        ((IReference) rVal4).Release();
      SharedPInt rVal5 = this.R_Val5;
      if (rVal5 == null)
        return;
      ((IReference) rVal5).Release();
    }
  }

  public class OnInteract : EntityEventParamsForComponent.EntityEventParamsBase
  {
    public SharedPInt R_selectIndex;

    public override void Invoke(EntityUnit entity)
    {
      EventParams.IntCache intCache;
      if (!entity.TryGetEventArg<EventParams.IntCache>(EntityTriggerType.OnInteract, out intCache))
        LogManager.LogError($"@策划 获取{(Enum) EntityTriggerType.OnInteract}参数失败，请检查配置");
      else
        this.R_selectIndex?.SetValue(intCache.Value);
    }

    public override void SafeSetReferenceID(int uid) => this.R_selectIndex?.SafeSetReferenceID(uid);

    public override EntityEventParamsForComponent.EntityEventParamsBase Copy()
    {
      EntityEventParamsForComponent.OnInteract onInteract = ReferencePool.Acquire<EntityEventParamsForComponent.OnInteract>();
      onInteract.R_selectIndex = this.R_selectIndex?.Copy();
      return (EntityEventParamsForComponent.EntityEventParamsBase) onInteract;
    }

    public override void Clear()
    {
      SharedPInt rSelectIndex = this.R_selectIndex;
      if (rSelectIndex == null)
        return;
      ((IReference) rSelectIndex).Release();
    }
  }

  public class OnKillOther : EntityEventParamsForComponent.EntityEventParamsBase
  {
    public SharedPBeUnit R_BeUnit;
    public SharedPVector3 R_BeUnitChestPosition;
    public SharedPVector3 R_HitObjPosition;

    public override void SafeSetReferenceID(int uid)
    {
      this.R_BeUnit?.SafeSetReferenceID(uid);
      this.R_BeUnitChestPosition?.SafeSetReferenceID(uid);
      this.R_HitObjPosition?.SafeSetReferenceID(uid);
    }

    public override EntityEventParamsForComponent.EntityEventParamsBase Copy()
    {
      EntityEventParamsForComponent.OnKillOther onKillOther = ReferencePool.Acquire<EntityEventParamsForComponent.OnKillOther>();
      onKillOther.R_BeUnit = this.R_BeUnit?.Copy();
      onKillOther.R_BeUnitChestPosition = this.R_BeUnitChestPosition?.Copy();
      onKillOther.R_HitObjPosition = this.R_HitObjPosition?.Copy();
      return (EntityEventParamsForComponent.EntityEventParamsBase) onKillOther;
    }

    public override void Clear()
    {
      SharedPBeUnit rBeUnit = this.R_BeUnit;
      if (rBeUnit != null)
        ((IReference) rBeUnit).Release();
      SharedPVector3 unitChestPosition = this.R_BeUnitChestPosition;
      if (unitChestPosition != null)
        ((IReference) unitChestPosition).Release();
      SharedPVector3 rHitObjPosition = this.R_HitObjPosition;
      if (rHitObjPosition == null)
        return;
      ((IReference) rHitObjPosition).Release();
    }

    public override void Invoke(EntityUnit entity)
    {
      EventParams.DamageInfoCache damageInfoCache;
      if (!entity.TryGetSubEventArg<EventParams.DamageInfoCache>(EntitySubTriggerEventType.OnKillOther, out damageInfoCache))
      {
        LogManager.LogError($"@策划 获取{(Enum) EntitySubTriggerEventType.OnKillOther}参数失败，请检查配置");
      }
      else
      {
        DamageProcessInfo damageProcessInfo = damageInfoCache.DamageProcessInfo;
        if (damageProcessInfo == null)
          return;
        this.R_BeUnit?.SetValue(damageProcessInfo.Receiver);
        if ((UnityEngine.Object) damageProcessInfo.Receiver.beObject != (UnityEngine.Object) null)
          this.R_BeUnitChestPosition?.SetValue(damageProcessInfo.Receiver.beObject.GetPointPos(TPSData.PointType.chest));
        this.R_HitObjPosition?.SetValue(damageProcessInfo.hurtBox.gameObject.transform.position);
      }
    }
  }
}
