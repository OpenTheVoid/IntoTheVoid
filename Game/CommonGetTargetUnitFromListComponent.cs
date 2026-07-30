// Decompiled with JetBrains decompiler
// Type: CommonGetTargetUnitFromListComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
public class CommonGetTargetUnitFromListComponent : CommonComponentBase
{
  public SharedPBeUnitList BeUnitList;
  public SharedPBeUnit R_Target;
  [FormerlySerializedAs("Type")]
  public CommonGetTargetUnitFromListComponent.GetTargetUnitType m_Type;
  private int _sequenceIndex;

  public override void EditorInit()
  {
    this.BeUnitList = SharedPBeUnitList.Acquire();
    this.R_Target = SharedPBeUnit.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.BeUnitList?.SafeSetReferenceID(uid);
    this.R_Target?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetTargetUnitFromListComponent fromListComponent = ReferencePool.Acquire<CommonGetTargetUnitFromListComponent>();
    fromListComponent.BeUnitList = this.BeUnitList?.Copy();
    fromListComponent.R_Target = this.R_Target?.Copy();
    fromListComponent.m_Type = this.m_Type;
    return (IComponent) fromListComponent;
  }

  public override void Clear()
  {
    SharedPBeUnitList beUnitList = this.BeUnitList;
    if (beUnitList != null)
      ((IReference) beUnitList).Release();
    SharedPBeUnit rTarget = this.R_Target;
    if (rTarget == null)
      return;
    ((IReference) rTarget).Release();
  }

  public override bool OnEnter()
  {
    this.R_Target?.SetValue((BeUnit) null);
    switch (this.m_Type)
    {
      case CommonGetTargetUnitFromListComponent.GetTargetUnitType.Random:
        this.RandomSetTargetBeUnit();
        break;
      case CommonGetTargetUnitFromListComponent.GetTargetUnitType.Sequence:
        this.SequenceSetTargetBeUnit();
        break;
      case CommonGetTargetUnitFromListComponent.GetTargetUnitType.Nearest:
        this.NearestSetTargetBeUnit();
        break;
      case CommonGetTargetUnitFromListComponent.GetTargetUnitType.Farthest:
        this.FarthestSetTargetBeUnit();
        break;
      case CommonGetTargetUnitFromListComponent.GetTargetUnitType.Sight:
        this.SightSetTargetBeUnit();
        break;
      case CommonGetTargetUnitFromListComponent.GetTargetUnitType.CloseCrosshairs:
        this.CloseCrosshairsSetTargetBeUnit();
        break;
      case CommonGetTargetUnitFromListComponent.GetTargetUnitType.EntityNearest:
        this.EntityNearestSetTargetBeUnit();
        break;
      case CommonGetTargetUnitFromListComponent.GetTargetUnitType.ReverseOrder:
        this.ReverseOrderSetTargetBeUnit();
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    return true;
  }

  public override bool OnExit() => true;

  private void RandomSetTargetBeUnit()
  {
    this.R_Target.SetValue((BeUnit) null);
    if (this.BeUnitList?.Value == null)
      return;
    List<BeUnit> beUnitList = this.BeUnitList.Value;
    if (beUnitList.Count == 0)
      return;
    int index = UnityEngine.Random.Range(0, beUnitList.Count);
    this.R_Target.SetValue(beUnitList[index]);
  }

  private void SequenceSetTargetBeUnit()
  {
    this.R_Target.SetValue((BeUnit) null);
    if (this.BeUnitList?.Value == null)
      return;
    List<BeUnit> beUnitList = this.BeUnitList.Value;
    if (beUnitList.Count == 0)
      return;
    this.R_Target.SetValue(beUnitList[0]);
  }

  private void ReverseOrderSetTargetBeUnit()
  {
    this.R_Target.SetValue((BeUnit) null);
    if (this.BeUnitList?.Value == null)
      return;
    List<BeUnit> beUnitList1 = this.BeUnitList.Value;
    if (beUnitList1.Count == 0)
      return;
    SharedPBeUnit rTarget = this.R_Target;
    List<BeUnit> beUnitList2 = beUnitList1;
    BeUnit beUnit = beUnitList2[beUnitList2.Count - 1];
    rTarget.SetValue(beUnit);
  }

  private void NearestSetTargetBeUnit()
  {
    this.R_Target.SetValue((BeUnit) null);
    if (this.BeUnitList?.Value == null)
      return;
    BeObject beObject = this.Caster.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    List<BeUnit> beUnitList = this.BeUnitList.Value;
    if (beUnitList.Count == 0)
      return;
    int index1 = 0;
    float num1 = float.MaxValue;
    for (int index2 = 0; index2 < beUnitList.Count; ++index2)
    {
      if (!((UnityEngine.Object) beUnitList[index2].beObject == (UnityEngine.Object) null))
      {
        float num2 = Vector3.Magnitude(beUnitList[index2].beObject.transform.position - beObject.transform.position);
        if ((double) num2 < (double) num1)
        {
          index1 = index2;
          num1 = num2;
        }
      }
    }
    this.R_Target.SetValue(beUnitList[index1]);
  }

  private void EntityNearestSetTargetBeUnit()
  {
    this.R_Target.SetValue((BeUnit) null);
    if (this.BeUnitList?.Value == null)
      return;
    BeObject beObject = this.Owner.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    List<BeUnit> beUnitList = this.BeUnitList.Value;
    if (beUnitList.Count == 0)
      return;
    int index1 = 0;
    float num1 = float.MaxValue;
    for (int index2 = 0; index2 < beUnitList.Count; ++index2)
    {
      if (!((UnityEngine.Object) beUnitList[index2].beObject == (UnityEngine.Object) null))
      {
        float num2 = Vector3.Magnitude(beUnitList[index2].beObject.transform.position - beObject.transform.position);
        if ((double) num2 < (double) num1)
        {
          index1 = index2;
          num1 = num2;
        }
      }
    }
    this.R_Target.SetValue(beUnitList[index1]);
  }

  private void FarthestSetTargetBeUnit()
  {
    this.R_Target.SetValue((BeUnit) null);
    if (this.BeUnitList?.Value == null)
      return;
    List<BeUnit> beUnitList = this.BeUnitList.Value;
    if (beUnitList.Count == 0)
      return;
    int index1 = 0;
    float num1 = float.MinValue;
    for (int index2 = 0; index2 < beUnitList.Count; ++index2)
    {
      float num2 = Vector3.Magnitude(beUnitList[index2].beObject.transform.position - this.Caster.beObject.transform.position);
      if ((double) num2 < (double) num1)
      {
        index1 = index2;
        num1 = num2;
      }
    }
    this.R_Target.SetValue(beUnitList[index1]);
  }

  private void SightSetTargetBeUnit()
  {
    this.R_Target.SetValue((BeUnit) null);
    if (this.BeUnitList?.Value == null)
      return;
    List<BeUnit> beUnitList = this.BeUnitList.Value;
    if (beUnitList.Count == 0)
      return;
    int index1 = 0;
    float num1 = float.MaxValue;
    Vector3 position = Singleton<CameraManager>.instance.MainCamera.transform.position;
    GameObject followTarget = Singleton<CharacterManager>.instance.lockTargetData?.GetFollowTarget();
    Vector3 vector3 = Vector3.one;
    if ((UnityEngine.Object) followTarget != (UnityEngine.Object) null)
      vector3 = followTarget.transform.position;
    for (int index2 = 0; index2 < beUnitList.Count; ++index2)
    {
      float num2 = Vector3.Angle(position - vector3, position - beUnitList[index2].beObject.GetPointPos(TPSData.PointType.chest));
      if ((double) num2 < (double) num1)
      {
        index1 = index2;
        num1 = num2;
      }
    }
    this.R_Target?.SetValue(beUnitList[index1]);
  }

  private void CloseCrosshairsSetTargetBeUnit()
  {
    this.R_Target?.SetValue((BeUnit) null);
    if (this.BeUnitList?.Value == null)
      return;
    List<BeUnit> beUnitList = this.BeUnitList.Value;
    if (beUnitList.Count == 0)
      return;
    int index1 = 0;
    float num1 = float.MaxValue;
    Vector2 b = new Vector2((float) (Screen.width / 2), (float) (Screen.height / 2));
    if ((UnityEngine.Object) Singleton<CameraManager>.instance.MainCamera == (UnityEngine.Object) null)
      return;
    for (int index2 = 0; index2 < beUnitList.Count; ++index2)
    {
      if (beUnitList[index2] == null || (UnityEngine.Object) beUnitList[index2].beObject == (UnityEngine.Object) null)
        return;
      float num2 = Mathf.Abs(Vector2.Distance((Vector2) Singleton<CameraManager>.instance.MainCamera.WorldToScreenPoint(beUnitList[index2].beObject.GetPointPos(TPSData.PointType.chest)), b));
      if ((double) num2 < (double) num1)
      {
        index1 = index2;
        num1 = num2;
      }
    }
    this.R_Target?.SetValue(beUnitList[index1]);
  }

  public enum GetTargetUnitType : byte
  {
    Random,
    Sequence,
    Nearest,
    Farthest,
    Sight,
    CloseCrosshairs,
    EntityNearest,
    ReverseOrder,
  }
}
