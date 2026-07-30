// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.BuffEventCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class BuffEventCond : ConditionBase
{
  public BuffTriggerEventType EventType;
  public BuffEventCond.IBuffEventCond Cond;
  public SharedPBool IsReverse;

  public override void EditorInit()
  {
    this.EventType = BuffTriggerEventType.None;
    this.IsReverse = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.Cond?.SafeSetReferenceID(uid);
    this.IsReverse?.SafeSetReferenceID(uid);
  }

  public override IConditionComponent Copy()
  {
    BuffEventCond buffEventCond = ReferencePool.Acquire<BuffEventCond>();
    buffEventCond.Cond = this.Cond?.Copy();
    buffEventCond.EventType = this.EventType;
    buffEventCond.IsReverse = this.IsReverse?.Copy();
    return (IConditionComponent) buffEventCond;
  }

  public override void Clear()
  {
    BuffEventCond.IBuffEventCond cond = this.Cond;
    if (cond != null)
      ((IReference) cond).Release();
    SharedPBool isReverse = this.IsReverse;
    if (isReverse == null)
      return;
    ((IReference) isReverse).Release();
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
    {
      LogManager.LogError($"{this.beUnit.ExcelID}:Buff有关的条件判定(Buff限定) 只能用在buff里");
      return false;
    }
    EventParams.BuffUnitCache buffUnitCache;
    if (!beUnit.TryGetEventArg<EventParams.BuffUnitCache>(this.EventType, out buffUnitCache))
    {
      LogManager.LogError($"{this.beUnit.ExcelID}:Buff有关的条件判定(Buff限定) 触发 {this.EventType} 时并没有 Buff 数据保存");
      return false;
    }
    BuffUnit buff = buffUnitCache.Buff;
    if (buff == null)
    {
      LogManager.LogError($"{this.beUnit.ExcelID}:Buff有关的条件判定(Buff限定) 触发 {this.EventType} 时拿到的 Buff 为空");
      return false;
    }
    BuffEventCond.IBuffEventCond cond = this.Cond;
    bool flag = cond != null && cond.Invoke(buff);
    SharedPBool isReverse = this.IsReverse;
    return (isReverse != null ? (isReverse.GetValue() ? 1 : 0) : 0) == 0 ? flag : !flag;
  }

  public interface IBuffEventCond : 
    IDynamicReference,
    IDynamicCopy<BuffEventCond.IBuffEventCond>,
    IReference
  {
    bool Invoke(BuffUnit buffUnit);
  }

  public abstract class BuffEventCondBase : 
    BuffEventCond.IBuffEventCond,
    IDynamicReference,
    IDynamicCopy<BuffEventCond.IBuffEventCond>,
    IReference
  {
    public abstract void SafeSetReferenceID(int uid);

    public abstract BuffEventCond.IBuffEventCond Copy();

    public abstract void Clear();

    public abstract bool Invoke(BuffUnit buffUnit);
  }

  public class FlagCond : BuffEventCond.BuffEventCondBase
  {
    public BuffFlag flag;

    private static IEnumerable<ValueDropdownItem<BuffFlag>> GetBuffFlagOptions()
    {
      return BuffUtilities.GetBuffFlagOptions();
    }

    public override void SafeSetReferenceID(int uid)
    {
    }

    public override BuffEventCond.IBuffEventCond Copy()
    {
      BuffEventCond.FlagCond flagCond = ReferencePool.Acquire<BuffEventCond.FlagCond>();
      flagCond.flag = this.flag;
      return (BuffEventCond.IBuffEventCond) flagCond;
    }

    public override void Clear()
    {
    }

    public override bool Invoke(BuffUnit buffUnit)
    {
      return (buffUnit.BuffFlag & (InfinityFlags<BuffFlag>) this.flag) != 0;
    }
  }

  public class TagCond : BuffEventCond.BuffEventCondBase
  {
    public BuffTag tag;

    public override void SafeSetReferenceID(int uid)
    {
    }

    public override BuffEventCond.IBuffEventCond Copy()
    {
      BuffEventCond.TagCond tagCond = ReferencePool.Acquire<BuffEventCond.TagCond>();
      tagCond.tag = this.tag;
      return (BuffEventCond.IBuffEventCond) tagCond;
    }

    public override void Clear()
    {
    }

    public override bool Invoke(BuffUnit buffUnit)
    {
      BuffTag[] buffTag = buffUnit.BuffTag;
      if (LinqExtensions.IsNullOrEmpty<BuffTag>((IList<BuffTag>) buffTag))
        return false;
      for (int index = 0; index < buffTag.Length; ++index)
      {
        if (buffTag[index] == this.tag)
          return true;
      }
      return false;
    }
  }

  public class BuffIDCond : BuffEventCond.BuffEventCondBase
  {
    public SharedPInt BuffID;

    public override void SafeSetReferenceID(int uid) => this.BuffID?.SafeSetReferenceID(uid);

    public override BuffEventCond.IBuffEventCond Copy()
    {
      BuffEventCond.BuffIDCond buffIdCond = ReferencePool.Acquire<BuffEventCond.BuffIDCond>();
      buffIdCond.BuffID = this.BuffID?.Copy();
      return (BuffEventCond.IBuffEventCond) buffIdCond;
    }

    public override void Clear()
    {
      SharedPInt buffId = this.BuffID;
      if (buffId == null)
        return;
      ((IReference) buffId).Release();
    }

    public override bool Invoke(BuffUnit buffUnit)
    {
      return this.BuffID != null && this.BuffID.GetValue() == buffUnit.ExcelID;
    }
  }
}
