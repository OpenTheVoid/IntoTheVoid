// Decompiled with JetBrains decompiler
// Type: BuffModifyOtherBuffIntervalTimerComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;

#nullable disable
public class BuffModifyOtherBuffIntervalTimerComponent : BuffComponentBase
{
  public BuffModifyOtherBuffIntervalTimerComponent.TargetGroupType GroupType;
  public SharedPBeUnitList BeUnitList;
  public BuffModifyOtherBuffIntervalTimerComponent.ISelectBuff SelectBuff;
  public SharedPFloat IntervalTimer;
  private BeUnit[] _beUnits;
  private List<BuffUnit> _Bufflist;

  public override void OnAwake(int uid)
  {
    this.SelectBuff?.SafeSetReferenceID(uid);
    this.BeUnitList?.SafeSetReferenceID(uid);
    this.IntervalTimer?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffModifyOtherBuffIntervalTimerComponent intervalTimerComponent = ReferencePool.Acquire<BuffModifyOtherBuffIntervalTimerComponent>();
    intervalTimerComponent.GroupType = this.GroupType;
    intervalTimerComponent.SelectBuff = this.SelectBuff?.Copy();
    intervalTimerComponent.BeUnitList = this.BeUnitList?.Copy();
    intervalTimerComponent.IntervalTimer = this.IntervalTimer?.Copy();
    return (IComponent) intervalTimerComponent;
  }

  public override void Clear()
  {
    BuffModifyOtherBuffIntervalTimerComponent.ISelectBuff selectBuff = this.SelectBuff;
    if (selectBuff != null)
      ((IReference) selectBuff).Release();
    SharedPBeUnitList beUnitList = this.BeUnitList;
    if (beUnitList != null)
      ((IReference) beUnitList).Release();
    SharedPFloat intervalTimer = this.IntervalTimer;
    if (intervalTimer == null)
      return;
    ((IReference) intervalTimer).Release();
  }

  public override bool OnEnter()
  {
    List<BeUnit> beUnitList = new List<BeUnit>();
    SharedPFloat intervalTimer = this.IntervalTimer;
    float num = intervalTimer != null ? intervalTimer.Value : 1f;
    switch (this.GroupType)
    {
      case BuffModifyOtherBuffIntervalTimerComponent.TargetGroupType.Null:
        this._beUnits = beUnitList.ToArray();
        this._Bufflist = new List<BuffUnit>();
        foreach (BeUnit target in this.SelectBeUnitGroup())
        {
          List<BuffUnit> buffUnits;
          if (this.SelectBuff.TryGetTargetBuffGroup(Singleton<BuffManager>.GetInstance().GetBuffs((IBuffTarget) target), out buffUnits))
          {
            foreach (BuffUnit buffUnit in buffUnits)
            {
              this._Bufflist.Add(buffUnit);
              buffUnit.IntervalTimer = (int) ((double) buffUnit.IntervalTimer * (double) num);
            }
          }
        }
        return true;
      case BuffModifyOtherBuffIntervalTimerComponent.TargetGroupType.全体角色:
        beUnitList.Add((BeUnit) Singleton<CharacterManager>.GetInstance().Character);
        goto case BuffModifyOtherBuffIntervalTimerComponent.TargetGroupType.Null;
      case BuffModifyOtherBuffIntervalTimerComponent.TargetGroupType.全体怪物:
        beUnitList.AddRange((IEnumerable<BeUnit>) Singleton<EnemyManager>.GetInstance().EnumerateAllUnits());
        goto case BuffModifyOtherBuffIntervalTimerComponent.TargetGroupType.Null;
      case BuffModifyOtherBuffIntervalTimerComponent.TargetGroupType.全体Drone:
        beUnitList.AddRange((IEnumerable<BeUnit>) Singleton<AlliedManager>.GetInstance().EnumerateAllUnits());
        goto case BuffModifyOtherBuffIntervalTimerComponent.TargetGroupType.Null;
      case BuffModifyOtherBuffIntervalTimerComponent.TargetGroupType.全体单位:
        beUnitList.Add((BeUnit) Singleton<CharacterManager>.GetInstance().Character);
        beUnitList.AddRange((IEnumerable<BeUnit>) Singleton<EnemyManager>.GetInstance().EnumerateAllUnits());
        beUnitList.AddRange((IEnumerable<BeUnit>) Singleton<AlliedManager>.GetInstance().EnumerateAllUnits());
        goto case BuffModifyOtherBuffIntervalTimerComponent.TargetGroupType.Null;
      case BuffModifyOtherBuffIntervalTimerComponent.TargetGroupType.指定单位:
        beUnitList.AddRange((IEnumerable<BeUnit>) (this.BeUnitList?.Value ?? new List<BeUnit>()));
        goto case BuffModifyOtherBuffIntervalTimerComponent.TargetGroupType.Null;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public override bool OnExit()
  {
    foreach (BuffUnit buffUnit in this._Bufflist)
      buffUnit.ResetIntervalTimer();
    this._Bufflist.Clear();
    return true;
  }

  private IEnumerable<BeUnit> SelectBeUnitGroup()
  {
    if (this._beUnits != null)
    {
      BeUnit[] beUnitArray = this._beUnits;
      for (int index = 0; index < beUnitArray.Length; ++index)
      {
        BeUnit beUnit = beUnitArray[index];
        if (beUnit != null)
          yield return beUnit;
      }
      beUnitArray = (BeUnit[]) null;
    }
  }

  [Flags]
  public enum TargetGroupType : byte
  {
    Null = 0,
    全体角色 = 1,
    全体怪物 = 2,
    全体Drone = 4,
    指定单位 = 8,
    全体单位 = 全体Drone | 全体怪物 | 全体角色, // 0x07
  }

  public interface ISelectBuff : 
    IDynamicReference,
    IDynamicCopy<BuffModifyOtherBuffIntervalTimerComponent.ISelectBuff>,
    IReference
  {
    bool TryGetTargetBuffGroup(Dictionary<int, BuffUnit> dictionary, out List<BuffUnit> buffUnits);
  }

  public class ISelectBuffByID : 
    BuffModifyOtherBuffIntervalTimerComponent.ISelectBuff,
    IDynamicReference,
    IDynamicCopy<BuffModifyOtherBuffIntervalTimerComponent.ISelectBuff>,
    IReference
  {
    public SharedPInt ID;

    public void SafeSetReferenceID(int uid) => this.ID?.SafeSetReferenceID(uid);

    public BuffModifyOtherBuffIntervalTimerComponent.ISelectBuff Copy()
    {
      return (BuffModifyOtherBuffIntervalTimerComponent.ISelectBuff) new BuffModifyOtherBuffIntervalTimerComponent.ISelectBuffByID()
      {
        ID = this.ID?.Copy()
      };
    }

    public bool TryGetTargetBuffGroup(
      Dictionary<int, BuffUnit> dictionary,
      out List<BuffUnit> buffUnits)
    {
      buffUnits = new List<BuffUnit>();
      if (this.ID == null || dictionary == null)
        return false;
      int? id = this.ID?.Value;
      buffUnits = dictionary.Where<KeyValuePair<int, BuffUnit>>((Func<KeyValuePair<int, BuffUnit>, bool>) (kPair =>
      {
        int key = kPair.Key;
        int? nullable = id;
        int valueOrDefault = nullable ?? default;
        return key == valueOrDefault & nullable.HasValue;
      })).Select<KeyValuePair<int, BuffUnit>, BuffUnit>((Func<KeyValuePair<int, BuffUnit>, BuffUnit>) (kPair => kPair.Value)).ToList<BuffUnit>();
      return true;
    }

    public void Clear()
    {
      SharedPInt id = this.ID;
      if (id == null)
        return;
      ((IReference) id).Release();
    }
  }

  public class ISelectBuffByFlag : 
    BuffModifyOtherBuffIntervalTimerComponent.ISelectBuff,
    IDynamicReference,
    IDynamicCopy<BuffModifyOtherBuffIntervalTimerComponent.ISelectBuff>,
    IReference
  {
    public BuffFlag[] BuffFlags;

    public void SafeSetReferenceID(int uid)
    {
    }

    public BuffModifyOtherBuffIntervalTimerComponent.ISelectBuff Copy()
    {
      BuffModifyOtherBuffIntervalTimerComponent.ISelectBuffByFlag iselectBuffByFlag = new BuffModifyOtherBuffIntervalTimerComponent.ISelectBuffByFlag();
      iselectBuffByFlag.BuffFlags = new BuffFlag[this.BuffFlags.Length];
      for (int index = 0; index < this.BuffFlags.Length; ++index)
        iselectBuffByFlag.BuffFlags[index] = this.BuffFlags[index];
      return (BuffModifyOtherBuffIntervalTimerComponent.ISelectBuff) iselectBuffByFlag;
    }

    public bool TryGetTargetBuffGroup(
      Dictionary<int, BuffUnit> dictionary,
      out List<BuffUnit> buffUnits)
    {
      buffUnits = new List<BuffUnit>();
      if (this.BuffFlags == null || dictionary == null)
        return false;
      buffUnits = dictionary.SelectMany((Func<KeyValuePair<int, BuffUnit>, IEnumerable<BuffFlag>>) (kPair => (IEnumerable<BuffFlag>) this.BuffFlags), (kPair, flag) => new
      {
        kPair = kPair,
        flag = flag
      }).Where(_param1 => _param1.kPair.Value.BuffFlag == (InfinityFlags<BuffFlag>) _param1.flag).Select(_param1 => _param1.kPair.Value).ToList<BuffUnit>();
      return true;
    }

    public void Clear()
    {
    }
  }
}
