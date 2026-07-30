// Decompiled with JetBrains decompiler
// Type: CommonGetTargetGameobjectFromListComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonGetTargetGameobjectFromListComponent : CommonComponentBase
{
  public SharedPGameObjectList GameObjectList;
  public SharedPGameObject R_Target;
  public CommonGetTargetGameobjectFromListComponent.GetTargetUnitType m_Type;
  private int _sequenceIndex;

  public override void OnAwake(int uid)
  {
    this.GameObjectList?.SafeSetReferenceID(uid);
    this.R_Target?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetTargetGameobjectFromListComponent fromListComponent = ReferencePool.Acquire<CommonGetTargetGameobjectFromListComponent>();
    fromListComponent.GameObjectList = this.GameObjectList?.Copy();
    fromListComponent.R_Target = this.R_Target?.Copy();
    fromListComponent.m_Type = this.m_Type;
    return (IComponent) fromListComponent;
  }

  public override void Clear()
  {
    SharedPGameObjectList gameObjectList = this.GameObjectList;
    if (gameObjectList != null)
      ((IReference) gameObjectList).Release();
    SharedPGameObject rTarget = this.R_Target;
    if (rTarget == null)
      return;
    ((IReference) rTarget).Release();
  }

  public override bool OnEnter()
  {
    this.R_Target?.SetValue((GameObject) null);
    switch (this.m_Type)
    {
      case CommonGetTargetGameobjectFromListComponent.GetTargetUnitType.Random:
        this.RandomSetTargetBeUnit();
        break;
      case CommonGetTargetGameobjectFromListComponent.GetTargetUnitType.Sequence:
        this.SequenceSetTargetBeUnit();
        break;
      case CommonGetTargetGameobjectFromListComponent.GetTargetUnitType.Nearest:
        this.NearestSetTargetBeUnit();
        break;
      case CommonGetTargetGameobjectFromListComponent.GetTargetUnitType.Farthest:
        this.FarthestSetTargetBeUnit();
        break;
    }
    return true;
  }

  private void RandomSetTargetBeUnit()
  {
    this.R_Target.SetValue((GameObject) null);
    if (this.GameObjectList?.Value == null)
      return;
    List<GameObject> gameObjectList = this.GameObjectList.Value;
    if (gameObjectList.Count == 0)
      return;
    int index = Random.Range(0, gameObjectList.Count);
    this.R_Target.SetValue(gameObjectList[index]);
  }

  private void SequenceSetTargetBeUnit()
  {
    if (this.GameObjectList?.Value == null || this._sequenceIndex >= this.GameObjectList.Value.Count)
      return;
    ++this._sequenceIndex;
  }

  private void NearestSetTargetBeUnit()
  {
    this.R_Target.SetValue((GameObject) null);
    if (this.GameObjectList?.Value == null)
      return;
    List<GameObject> gameObjectList = this.GameObjectList.Value;
    if (gameObjectList.Count == 0)
      return;
    int index1 = 0;
    float num1 = float.MaxValue;
    for (int index2 = 0; index2 < gameObjectList.Count; ++index2)
    {
      float num2 = Vector3.Magnitude(gameObjectList[index2].transform.position - this.Caster.beObject.transform.position);
      if ((double) num2 < (double) num1)
      {
        index1 = index2;
        num1 = num2;
      }
    }
    this.R_Target.SetValue(gameObjectList[index1]);
  }

  private void FarthestSetTargetBeUnit()
  {
    this.R_Target.SetValue((GameObject) null);
    if (this.GameObjectList?.Value == null)
      return;
    List<GameObject> gameObjectList = this.GameObjectList.Value;
    if (gameObjectList.Count == 0)
      return;
    int index1 = 0;
    float num1 = float.MinValue;
    for (int index2 = 0; index2 < gameObjectList.Count; ++index2)
    {
      float num2 = Vector3.Magnitude(gameObjectList[index2].transform.position - this.Caster.beObject.transform.position);
      if ((double) num2 < (double) num1)
      {
        index1 = index2;
        num1 = num2;
      }
    }
    this.R_Target.SetValue(gameObjectList[index1]);
  }

  public override bool OnExit() => true;

  public enum GetTargetUnitType : byte
  {
    Random,
    Sequence,
    Nearest,
    Farthest,
  }
}
