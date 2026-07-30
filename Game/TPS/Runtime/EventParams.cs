// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EventParams
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPS.RunTime.Skill;
using TPS.Spawner;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class EventParams
{
  public readonly struct FloatCache(float value) : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly float Value = value;
  }

  public readonly struct IntCache(int value) : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly int Value = value;
  }

  public readonly struct Int5Cache(int val1, int val2, int val3, int val4, int val5) : 
    IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public static EventParams.Int5Cache Zero;
    public readonly int val1 = val1;
    public readonly int val2 = val2;
    public readonly int val3 = val3;
    public readonly int val4 = val4;
    public readonly int val5 = val5;
  }

  public readonly struct BeUnitCache(BeUnit beUnit) : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly BeUnit BeUnit = beUnit;
  }

  public readonly struct CharacterUnitCache(CharacterUnit character) : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly CharacterUnit Character = character;
  }

  public readonly struct AlliedUnitCache(AlliedUnit alliedUnit) : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly AlliedUnit AlliedUnit = alliedUnit;
  }

  public readonly struct SkillUnitCache(SkillUnitBase skill, float cost = 0.0f) : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly SkillUnitBase Skill = skill;
    public readonly float Cost = cost;
  }

  public readonly struct EntityUnitCache(EntityUnit entity) : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly EntityUnit Entity = entity;
  }

  public readonly struct BuffUnitCache(BuffUnit buff) : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly BuffUnit Buff = buff;
  }

  public readonly struct AttachPointUnitCache(BeAttachPointUnit attachPointUnit) : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly BeAttachPointUnit AttachPointUnit = attachPointUnit;
  }

  public readonly struct DamageInfoCache(DamageProcessInfo damageProcessInfo) : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly DamageProcessInfo DamageProcessInfo = damageProcessInfo;
  }

  public readonly struct OnAttrValueChange(int attrType, float finalValue, float changeValue) : 
    IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly int AttrType = attrType;
    public readonly float FinalValue = finalValue;
    public readonly float ChangeValue = changeValue;
  }

  public readonly struct OnBeforeCreateEntities(
    EntityMetaInfo info,
    EntityComposer composer,
    EntityUnit[] entityUnits) : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly EntityMetaInfo Info = info;
    public readonly EntityComposer Composer = composer;
    public readonly EntityUnit[] EntityUnits = entityUnits;
  }

  public readonly struct AddDotBuff(DotInfo info, ElementFlag elementFlag) : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly DotInfo Info = info;
    public readonly ElementFlag ElementFlag = elementFlag;
  }

  public readonly struct OnShowOrHideAttachPoint(BeAttachPointUnit attachPointUnit, bool show) : 
    IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly BeAttachPointUnit AttachPointUnit = attachPointUnit;
    public readonly bool Show = show;
  }

  public readonly struct RuneTypeCacheData(RuneType runeType) : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly RuneType RuneType = runeType;
  }

  public readonly struct OnCollision : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    private readonly HashSetPool<CollisionInfo> _Pool;

    public HashSet<CollisionInfo> CollisionCache => this._Pool.Value;

    public OnCollision(Collider hitCollider, Vector3 position, Vector3 forceDirection)
    {
      this._Pool = ReferencePool.Acquire<HashSetPool<CollisionInfo>>();
      this._Pool.Value.Add(new CollisionInfo()
      {
        hitCollider = hitCollider,
        hitGameObject = hitCollider.gameObject,
        position = position
      });
    }

    public void Add(Collider hitCollider, Vector3 position, Vector3 forceDirection)
    {
      this._Pool.Value.Add(new CollisionInfo()
      {
        hitCollider = hitCollider,
        hitGameObject = hitCollider.gameObject,
        position = position
      });
    }

    public void Remove() => ReferencePool.Release((IReference) this._Pool);
  }

  public readonly struct OnTrigger : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    private readonly HashSetPool<Collider> _Pool;
    private readonly DictionaryPool<Collider, Vector3> _Pool2;

    public HashSet<Collider> CacheColliders => this._Pool.Value;

    public Dictionary<Collider, Vector3> snapShotPos => this._Pool2.Value;

    public OnTrigger(Vector3 shotPos, Collider hitCollider)
    {
      this._Pool = ReferencePool.Acquire<HashSetPool<Collider>>();
      this._Pool2 = ReferencePool.Acquire<DictionaryPool<Collider, Vector3>>();
      this._Pool.Value.Add(hitCollider);
      this._Pool2.Value[hitCollider] = shotPos;
    }

    public void Add(Vector3 shotPos, Collider hitCollider)
    {
      this._Pool.Value.Add(hitCollider);
      this._Pool2.Value[hitCollider] = shotPos;
    }

    public void Remove()
    {
      ReferencePool.Release((IReference) this._Pool);
      ReferencePool.Release((IReference) this._Pool2);
    }
  }

  public readonly struct RoomBaseCache(RoomBase roomState) : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly RoomBase roomBase = roomState;
  }

  public readonly struct OnRoomWaveChange(int spawnerID, int wave, WaveEvent waveEvent) : 
    IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly int spawnerID = spawnerID;
    public readonly int wave = wave;
    public readonly WaveEvent waveEvent = waveEvent;
  }

  public readonly struct OnDrop(BeUnit beUnit) : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly BeUnit Owner = beUnit;
  }

  public readonly struct AnimationEventArg(int animationType, int eventIndex) : IEventTriggerCache
  {
    void TPS.RunTime.IEventTriggerCache.Remove() { }
    public readonly int AnimationType = animationType;
    public readonly int EventIndex = eventIndex;
  }
}
