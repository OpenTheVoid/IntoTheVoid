// Decompiled with JetBrains decompiler
// Type: ModifyOtherBuffComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class ModifyOtherBuffComponent : BuffComponentBase
{
  public SharedPBeUnit BeUnit;
  public SharedPBeUnitList BeUnitList;
  public SharedPInt BuffID;
  public ModifyOtherBuffComponent.IModifyOtherBuff[] ModifyOtherBuff;
  private List<BuffUnit> buffList;

  public override void EditorInit()
  {
    this.BeUnit = SharedPBeUnit.Acquire();
    this.BuffID = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.BeUnit?.SafeSetReferenceID(uid);
    this.BeUnitList?.SafeSetReferenceID(uid);
    this.BuffID?.SafeSetReferenceID(uid);
    ModifyOtherBuffComponent.IModifyOtherBuff[] modifyOtherBuff = this.ModifyOtherBuff;
    if (modifyOtherBuff == null)
      return;
    modifyOtherBuff.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ModifyOtherBuffComponent otherBuffComponent = ReferencePool.Acquire<ModifyOtherBuffComponent>();
    otherBuffComponent.BeUnit = this.BeUnit?.Copy();
    otherBuffComponent.BeUnitList = this.BeUnitList?.Copy();
    otherBuffComponent.BuffID = this.BuffID?.Copy();
    ModifyOtherBuffComponent.IModifyOtherBuff[] modifyOtherBuff = this.ModifyOtherBuff;
    otherBuffComponent.ModifyOtherBuff = modifyOtherBuff != null ? modifyOtherBuff.Copy() : (ModifyOtherBuffComponent.IModifyOtherBuff[]) null;
    return (IComponent) otherBuffComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit beUnit = this.BeUnit;
    if (beUnit != null)
      ((IReference) beUnit).Release();
    SharedPBeUnitList beUnitList = this.BeUnitList;
    if (beUnitList != null)
      ((IReference) beUnitList).Release();
    SharedPInt buffId = this.BuffID;
    if (buffId != null)
      ((IReference) buffId).Release();
    ModifyOtherBuffComponent.IModifyOtherBuff[] modifyOtherBuff = this.ModifyOtherBuff;
    if (modifyOtherBuff == null)
      return;
    modifyOtherBuff.Release();
  }

  public override bool OnEnter()
  {
    SharedPInt buffId = this.BuffID;
    int buffID = buffId != null ? buffId.GetValue() : 0;
    if (buffID <= 0 || LinqExtensions.IsNullOrEmpty<ModifyOtherBuffComponent.IModifyOtherBuff>((IList<ModifyOtherBuffComponent.IModifyOtherBuff>) this.ModifyOtherBuff))
      return false;
    List<TPS.RunTime.BeUnit> beUnits = this.GetBeUnits();
    if (beUnits.Count == 0)
    {
      IPool<TPS.RunTime.BeUnit>.Release(beUnits);
      return false;
    }
    if (this.buffList == null)
      this.buffList = IPool<BuffUnit>.Get();
    this.buffList.Clear();
    foreach (TPS.RunTime.BeUnit target in beUnits)
    {
      BuffUnit buff = Singleton<BuffManager>.instance.GetBuff((IBuffTarget) target, buffID);
      if (buff == null)
      {
        LogManager.UnitLogError((BaseUnit) this.m_Buff, $"[修改单位指定buff] 单位{target.ExcelID}上没有buff{buffID}");
      }
      else
      {
        this.buffList.Add(buff);
        foreach (ModifyOtherBuffComponent.IModifyOtherBuff modifyOtherBuff in this.ModifyOtherBuff)
          modifyOtherBuff?.OnEnter(buff);
      }
    }
    IPool<TPS.RunTime.BeUnit>.Release(beUnits);
    return true;
  }

  public override bool OnExit()
  {
    if (LinqExtensions.IsNullOrEmpty<ModifyOtherBuffComponent.IModifyOtherBuff>((IList<ModifyOtherBuffComponent.IModifyOtherBuff>) this.ModifyOtherBuff) || LinqExtensions.IsNullOrEmpty<BuffUnit>((IList<BuffUnit>) this.buffList))
      return false;
    foreach (BuffUnit buff in this.buffList)
    {
      foreach (ModifyOtherBuffComponent.IModifyOtherBuff modifyOtherBuff in this.ModifyOtherBuff)
        modifyOtherBuff?.OnExit(buff);
    }
    IPool<BuffUnit>.Release(this.buffList);
    this.buffList = (List<BuffUnit>) null;
    return true;
  }

  private List<TPS.RunTime.BeUnit> GetBeUnits()
  {
    List<TPS.RunTime.BeUnit> beUnits = IPool<TPS.RunTime.BeUnit>.Get();
    TPS.RunTime.BeUnit beUnit1 = this.BeUnit?.GetValue();
    List<TPS.RunTime.BeUnit> beUnitList = this.BeUnitList?.GetValue();
    if (beUnit1 != null)
      beUnits.Add(beUnit1);
    if (beUnitList != null)
    {
      foreach (TPS.RunTime.BeUnit beUnit2 in beUnitList)
      {
        if (beUnit2 != null)
          beUnits.Add(beUnit2);
      }
    }
    return beUnits;
  }

  public interface IModifyOtherBuff : 
    IDynamicReference,
    IDynamicCopy<ModifyOtherBuffComponent.IModifyOtherBuff>,
    IReference
  {
    void OnEnter(BuffUnit buff);

    void OnExit(BuffUnit buff);
  }

  public abstract class ModifyOtherBuffBase : 
    ModifyOtherBuffComponent.IModifyOtherBuff,
    IDynamicReference,
    IDynamicCopy<ModifyOtherBuffComponent.IModifyOtherBuff>,
    IReference
  {
    public abstract void SafeSetReferenceID(int uid);

    public abstract ModifyOtherBuffComponent.IModifyOtherBuff Copy();

    public abstract void Clear();

    public abstract void OnEnter(BuffUnit buff);

    public abstract void OnExit(BuffUnit buff);
  }

  public class ModifyInterval : ModifyOtherBuffComponent.ModifyOtherBuffBase
  {
    public SharedPFloat IntervalTimer;

    public override void SafeSetReferenceID(int uid) => this.IntervalTimer?.SafeSetReferenceID(uid);

    public override ModifyOtherBuffComponent.IModifyOtherBuff Copy()
    {
      ModifyOtherBuffComponent.ModifyInterval modifyInterval = ReferencePool.Acquire<ModifyOtherBuffComponent.ModifyInterval>();
      modifyInterval.IntervalTimer = this.IntervalTimer?.Copy();
      return (ModifyOtherBuffComponent.IModifyOtherBuff) modifyInterval;
    }

    public override void Clear()
    {
      SharedPFloat intervalTimer = this.IntervalTimer;
      if (intervalTimer == null)
        return;
      ((IReference) intervalTimer).Release();
    }

    public override void OnEnter(BuffUnit buff)
    {
      SharedPFloat intervalTimer = this.IntervalTimer;
      float num = intervalTimer != null ? intervalTimer.Value : 1f;
      buff.IntervalTimer = (int) ((double) buff.IntervalTimer * (double) num);
    }

    public override void OnExit(BuffUnit buff) => buff.ResetIntervalTimer();
  }

  public class ModifyDuration : ModifyOtherBuffComponent.ModifyOtherBuffBase
  {
    public SharedPFloat DelayDeadTimer;
    public SharedPFloat AppendDelayDead;
    public SharedPFloat IntervalTimer;
    public SharedPBool ResetDuration;

    public override void SafeSetReferenceID(int uid)
    {
      this.DelayDeadTimer?.SafeSetReferenceID(uid);
      this.AppendDelayDead?.SafeSetReferenceID(uid);
      this.IntervalTimer?.SafeSetReferenceID(uid);
      this.ResetDuration?.SafeSetReferenceID(uid);
    }

    public override ModifyOtherBuffComponent.IModifyOtherBuff Copy()
    {
      ModifyOtherBuffComponent.ModifyDuration modifyDuration = ReferencePool.Acquire<ModifyOtherBuffComponent.ModifyDuration>();
      modifyDuration.DelayDeadTimer = this.DelayDeadTimer?.Copy();
      modifyDuration.AppendDelayDead = this.AppendDelayDead?.Copy();
      modifyDuration.IntervalTimer = this.IntervalTimer?.Copy();
      modifyDuration.ResetDuration = this.ResetDuration?.Copy();
      return (ModifyOtherBuffComponent.IModifyOtherBuff) modifyDuration;
    }

    public override void Clear()
    {
      SharedPFloat delayDeadTimer = this.DelayDeadTimer;
      if (delayDeadTimer != null)
        ((IReference) delayDeadTimer).Release();
      SharedPFloat appendDelayDead = this.AppendDelayDead;
      if (appendDelayDead != null)
        ((IReference) appendDelayDead).Release();
      SharedPFloat intervalTimer = this.IntervalTimer;
      if (intervalTimer != null)
        ((IReference) intervalTimer).Release();
      SharedPBool resetDuration = this.ResetDuration;
      if (resetDuration == null)
        return;
      ((IReference) resetDuration).Release();
    }

    public override void OnEnter(BuffUnit buff)
    {
      if (this.IntervalTimer != null)
        buff.IntervalTimer = (int) this.IntervalTimer.Value;
      if (this.DelayDeadTimer != null)
      {
        float num1 = this.DelayDeadTimer.GetValue();
        if ((int) num1 != -1)
        {
          if (buff.BuffType == BuffType.Debuff)
          {
            TPS.RunTime.BeUnit beUnit = buff.Target.GetBeUnit();
            if (beUnit != null)
            {
              float num2 = Mathf.Clamp(beUnit.GetAttrValue(AttributeType.Toughness, AttributeStateType.Final, false), 0.0f, 100f);
              buff.TotalDurationTime = (int) ((double) num1 * (100.0 - (double) num2) / 100.0);
            }
          }
          else
            buff.TotalDurationTime = (int) num1;
        }
        else
          buff.TotalDurationTime = -1;
      }
      if (this.AppendDelayDead != null)
      {
        if (buff.BuffType == BuffType.Debuff)
        {
          TPS.RunTime.BeUnit beUnit = buff.Target.GetBeUnit();
          if (beUnit != null)
          {
            float num = Mathf.Clamp(beUnit.GetAttrValue(AttributeType.Toughness, AttributeStateType.Final, false), 0.0f, 100f);
            buff.TotalDurationTime += (int) ((double) this.AppendDelayDead.Value * (100.0 - (double) num) / 100.0);
          }
        }
        else
          buff.TotalDurationTime += (int) this.AppendDelayDead.Value;
      }
      if (this.ResetDuration == null || !this.ResetDuration.Value)
        return;
      buff.ResetDelayRemoveTimer(true);
    }

    public override void OnExit(BuffUnit buff)
    {
    }
  }

  public class ModifyMaxStack : ModifyOtherBuffComponent.ModifyOtherBuffBase
  {
    public SharedPInt AddLayer;
    private bool isAddEvent;
    private int addLayer;
    private int buffID;

    public override void SafeSetReferenceID(int uid) => this.AddLayer?.SafeSetReferenceID(uid);

    public override ModifyOtherBuffComponent.IModifyOtherBuff Copy()
    {
      ModifyOtherBuffComponent.ModifyMaxStack modifyMaxStack = ReferencePool.Acquire<ModifyOtherBuffComponent.ModifyMaxStack>();
      modifyMaxStack.AddLayer = this.AddLayer?.Copy();
      return (ModifyOtherBuffComponent.IModifyOtherBuff) modifyMaxStack;
    }

    public override void Clear()
    {
      SharedPInt addLayer = this.AddLayer;
      if (addLayer == null)
        return;
      ((IReference) addLayer).Release();
    }

    public override void OnEnter(BuffUnit buff)
    {
      this.buffID = buff.ExcelID;
      SharedPInt addLayer = this.AddLayer;
      this.addLayer = addLayer != null ? addLayer.GetValue() : 0;
      if (this.addLayer == 0)
        return;
      if (!this.isAddEvent)
      {
        Opsive.Shared.Events.EventHandler.RegisterEvent<BuffUnit>("AfterAddNewBuff", new Action<BuffUnit>(this.AddBuffEvent));
        this.isAddEvent = true;
      }
      buff.MaxStack += this.addLayer;
    }

    public override void OnExit(BuffUnit buff)
    {
      if (this.addLayer == 0)
        return;
      Opsive.Shared.Events.EventHandler.UnregisterEvent<BuffUnit>("AfterAddNewBuff", new Action<BuffUnit>(this.AddBuffEvent));
      buff.MaxStack -= this.addLayer;
      this.isAddEvent = false;
      this.addLayer = 0;
    }

    private void AddBuffEvent(BuffUnit buff)
    {
      if (buff == null || this.addLayer == 0 || buff.ExcelID != this.buffID)
        return;
      buff.MaxStack += this.addLayer;
    }
  }

  public class ModifySetMaxStack : ModifyOtherBuffComponent.ModifyOtherBuffBase
  {
    public SharedPInt SetLayer;
    private bool isAddEvent;
    private int setLayer;
    private int buffID;

    public override void SafeSetReferenceID(int uid) => this.SetLayer?.SafeSetReferenceID(uid);

    public override ModifyOtherBuffComponent.IModifyOtherBuff Copy()
    {
      ModifyOtherBuffComponent.ModifySetMaxStack modifySetMaxStack = ReferencePool.Acquire<ModifyOtherBuffComponent.ModifySetMaxStack>();
      modifySetMaxStack.SetLayer = this.SetLayer?.Copy();
      return (ModifyOtherBuffComponent.IModifyOtherBuff) modifySetMaxStack;
    }

    public override void Clear()
    {
      SharedPInt setLayer = this.SetLayer;
      if (setLayer == null)
        return;
      ((IReference) setLayer).Release();
    }

    public override void OnEnter(BuffUnit buff)
    {
      this.buffID = buff.ExcelID;
      SharedPInt setLayer = this.SetLayer;
      this.setLayer = setLayer != null ? setLayer.GetValue() : 0;
      if (this.setLayer == 0)
        return;
      buff.MaxStack = this.setLayer;
    }

    public override void OnExit(BuffUnit buff)
    {
      if (this.setLayer == 0)
        return;
      this.isAddEvent = false;
      this.setLayer = 0;
    }

    private void AddBuffEvent(BuffUnit buff)
    {
      if (buff == null || this.setLayer == 0 || buff.ExcelID != this.buffID)
        return;
      buff.MaxStack = this.setLayer;
    }
  }
}
