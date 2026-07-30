// Decompiled with JetBrains decompiler
// Type: CommonVector3RandomComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonVector3RandomComponent : CommonComponentBase
{
  public SharedPVector3[] Input;
  public SharedPInt RandomCount;
  public SharedPVector3[] Out;
  public SharedPVector3 ExcludeValue;

  public override void OnAwake(int uid)
  {
    SharedPVector3[] input = this.Input;
    if (input != null)
      input.SafeSetReferenceID(uid);
    this.RandomCount?.SafeSetReferenceID(uid);
    SharedPVector3[] Input = this.Out;
    if (Input != null)
      Input.SafeSetReferenceID(uid);
    this.ExcludeValue?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonVector3RandomComponent vector3RandomComponent = ReferencePool.Acquire<CommonVector3RandomComponent>();
    SharedPVector3[] input1 = this.Input;
    vector3RandomComponent.Input = input1 != null ? input1.Copy() : (SharedPVector3[]) null;
    vector3RandomComponent.RandomCount = this.RandomCount?.Copy();
    SharedPVector3[] input2 = this.Out;
    vector3RandomComponent.Out = input2 != null ? input2.Copy() : (SharedPVector3[]) null;
    vector3RandomComponent.ExcludeValue = this.ExcludeValue?.Copy();
    return (IComponent) vector3RandomComponent;
  }

  public override void Clear()
  {
    SharedPVector3[] input1 = this.Input;
    if (input1 != null)
      input1.Release();
    SharedPInt randomCount = this.RandomCount;
    if (randomCount != null)
      ((IReference) randomCount).Release();
    SharedPVector3[] input2 = this.Out;
    if (input2 != null)
      input2.Release();
    SharedPVector3 excludeValue = this.ExcludeValue;
    if (excludeValue == null)
      return;
    ((IReference) excludeValue).Release();
  }

  public override bool OnEnter()
  {
    if (this.Input == null)
    {
      LogManager.LogError($"Input == null ownID{this.OwnerExcelID}");
      return false;
    }
    if (this.Out == null)
    {
      LogManager.LogError($"Out == null ownID{this.OwnerExcelID}");
      return false;
    }
    SharedPInt randomCount = this.RandomCount;
    int a = randomCount != null ? randomCount.Value : 0;
    if (a <= 0)
    {
      LogManager.LogError($"RandomCount <= 0, ownID{this.OwnerExcelID}");
      return false;
    }
    if (this.Input.Length == 0)
    {
      LogManager.LogError($"Input.Length == 0, ownID{this.OwnerExcelID}");
      return false;
    }
    int num1 = Mathf.Min(a, this.Input.Length);
    List<int> intList = new List<int>(this.Input.Length);
    Vector3 b = this.ExcludeValue != null ? this.ExcludeValue.Value : Vector3.zero;
    bool flag = this.ExcludeValue != null;
    for (int index = 0; index < this.Input.Length; ++index)
    {
      if (this.Input[index] != null)
      {
        if (flag)
        {
          if ((double) Vector3.Distance(this.Input[index].Value, b) > 0.0001)
            intList.Add(index);
        }
        else
          intList.Add(index);
      }
    }
    if (intList.Count == 0)
      return false;
    if (intList.Count < num1)
      num1 = intList.Count;
    for (int index1 = 0; index1 < intList.Count; ++index1)
    {
      int index2 = Random.Range(index1, intList.Count);
      int num2 = intList[index1];
      intList[index1] = intList[index2];
      intList[index2] = num2;
    }
    if (this.Out.Length < num1)
    {
      LogManager.LogError($"Out.Length < RandomCount, adjusting output array, ownID{this.OwnerExcelID}");
      return false;
    }
    for (int index3 = 0; index3 < num1; ++index3)
    {
      int index4 = intList[index3];
      if (index3 < this.Out.Length && this.Input[index4] != null)
        this.Out[index3].SetValue(this.Input[index4].Value);
    }
    return true;
  }

  public override bool OnExit() => true;
}
