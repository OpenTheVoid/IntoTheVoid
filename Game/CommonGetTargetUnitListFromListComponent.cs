// Decompiled with JetBrains decompiler
// Type: CommonGetTargetUnitListFromListComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonGetTargetUnitListFromListComponent : CommonComponentBase
{
  public SharedPBeUnitList BeUnitList;
  public SharedPInt Count;
  public SharedPBeUnitList R_Target;
  public CommonGetTargetUnitListFromListComponent.GetTargetUnitType m_Type;
  private int _count = 1;

  public override void EditorInit()
  {
    this.BeUnitList = SharedPBeUnitList.Acquire();
    this.Count = SharedPInt.Acquire();
    this.R_Target = SharedPBeUnitList.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.BeUnitList?.SafeSetReferenceID(uid);
    this.Count?.SafeSetReferenceID(uid);
    this.R_Target?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetTargetUnitListFromListComponent fromListComponent = ReferencePool.Acquire<CommonGetTargetUnitListFromListComponent>();
    fromListComponent.BeUnitList = this.BeUnitList?.Copy();
    fromListComponent.R_Target = this.R_Target?.Copy();
    fromListComponent.m_Type = this.m_Type;
    fromListComponent.Count = this.Count?.Copy();
    return (IComponent) fromListComponent;
  }

  public override void Clear()
  {
    SharedPBeUnitList beUnitList = this.BeUnitList;
    if (beUnitList != null)
      ((IReference) beUnitList).Release();
    SharedPBeUnitList rTarget = this.R_Target;
    if (rTarget != null)
      ((IReference) rTarget).Release();
    SharedPInt count = this.Count;
    if (count == null)
      return;
    ((IReference) count).Release();
  }

  public override bool OnEnter()
  {
    this.R_Target?.SetValue((List<BeUnit>) null);
    if (this.BeUnitList == null)
    {
      LogManager.LogError($"{this.OwnerExcelID} BeUnitList = null");
      return false;
    }
    if (this.BeUnitList.Value == null)
      return true;
    SharedPInt count = this.Count;
    this._count = count != null ? count.Value : 1;
    this._count = Mathf.Min(this._count, this.BeUnitList.Value.Count);
    if (this._count == 0)
      return true;
    switch (this.m_Type)
    {
      case CommonGetTargetUnitListFromListComponent.GetTargetUnitType.Random:
        this.RandomSetTargetBeUnit();
        break;
      case CommonGetTargetUnitListFromListComponent.GetTargetUnitType.Sequence:
        this.SequenceSetTargetBeUnit();
        break;
    }
    return true;
  }

  public override bool OnExit() => true;

  private void RandomSetTargetBeUnit()
  {
    this.R_Target.SetValue((List<BeUnit>) null);
    if (this.BeUnitList?.Value == null)
      return;
    List<BeUnit> collection = this.BeUnitList.Value;
    if (collection.Count == 0)
      return;
    List<BeUnit> beUnitList1 = new List<BeUnit>((IEnumerable<BeUnit>) collection);
    List<BeUnit> beUnitList2 = new List<BeUnit>(this._count);
    for (int index1 = 0; index1 < this._count; ++index1)
    {
      int index2 = Random.Range(index1, beUnitList1.Count);
      List<BeUnit> beUnitList3 = beUnitList1;
      int num = index1;
      List<BeUnit> beUnitList4 = beUnitList1;
      int index3 = index2;
      BeUnit beUnit1 = beUnitList1[index2];
      BeUnit beUnit2 = beUnitList1[index1];
      int index4 = num;
      BeUnit beUnit3;
      BeUnit beUnit4 = beUnit3 = beUnit1;
      beUnitList3[index4] = beUnit3;
      beUnitList4[index3] = beUnit4 = beUnit2;
      beUnitList2.Add(beUnitList1[index1]);
    }
    this.R_Target.SetValue(beUnitList2);
  }

  private void SequenceSetTargetBeUnit()
  {
    if (this.BeUnitList?.Value == null)
      return;
    List<BeUnit> beUnitList1 = this.BeUnitList.Value;
    List<BeUnit> beUnitList2 = new List<BeUnit>();
    for (int index = 0; index < this._count; ++index)
      beUnitList2.Add(beUnitList1[index]);
    this.R_Target.SetValue(beUnitList2);
  }

  public enum GetTargetUnitType : byte
  {
    Random,
    Sequence,
  }
}
