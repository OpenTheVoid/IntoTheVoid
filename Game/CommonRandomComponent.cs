// Decompiled with JetBrains decompiler
// Type: CommonRandomComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonRandomComponent : CommonComponentBase
{
  public SharedPBeUnitList InputList;
  public CommonRandomComponent.IRandomFilter Filter;

  public override void OnAwake(int uid)
  {
    this.InputList?.SafeSetReferenceID(uid);
    this.Filter?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonRandomComponent commonRandomComponent = ReferencePool.Acquire<CommonRandomComponent>();
    commonRandomComponent.InputList = this.InputList?.Copy();
    commonRandomComponent.Filter = this.Filter?.Copy();
    return (IComponent) commonRandomComponent;
  }

  public override void Clear()
  {
    SharedPBeUnitList inputList = this.InputList;
    if (inputList != null)
      ((IReference) inputList).Release();
    CommonRandomComponent.IRandomFilter filter = this.Filter;
    if (filter == null)
      return;
    ((IReference) filter).Release();
  }

  public override bool OnEnter()
  {
    if (this.InputList == null)
      return false;
    this.Filter?.Invoke(this.InputList.GetValue());
    return true;
  }

  public override bool OnExit() => true;

  public interface IRandomFilter : 
    IDynamicParams<CommonRandomComponent.IRandomFilter>,
    IDynamicReference,
    IDynamicCopy<CommonRandomComponent.IRandomFilter>,
    IReference,
    IDynamicEditorInit
  {
    void Invoke(List<BeUnit> inputList);
  }

  public class RandomAndNotPutBack : 
    CommonRandomComponent.IRandomFilter,
    IDynamicParams<CommonRandomComponent.IRandomFilter>,
    IDynamicReference,
    IDynamicCopy<CommonRandomComponent.IRandomFilter>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPInt TakeCount;
    public SharedPInt R_InputCount;
    public SharedPInt R_Count;
    public SharedPBeUnit[] R_Array;

    public void SafeSetReferenceID(int uid)
    {
      this.TakeCount?.SafeSetReferenceID(uid);
      this.R_InputCount?.SafeSetReferenceID(uid);
      this.R_Count?.SafeSetReferenceID(uid);
      SharedPBeUnit[] rArray = this.R_Array;
      if (rArray == null)
        return;
      rArray.SafeSetReferenceID(uid);
    }

    public CommonRandomComponent.IRandomFilter Copy()
    {
      CommonRandomComponent.RandomAndNotPutBack randomAndNotPutBack = ReferencePool.Acquire<CommonRandomComponent.RandomAndNotPutBack>();
      randomAndNotPutBack.TakeCount = this.TakeCount?.Copy();
      randomAndNotPutBack.R_InputCount = this.R_InputCount?.Copy();
      randomAndNotPutBack.R_Count = this.R_Count?.Copy();
      SharedPBeUnit[] rArray = this.R_Array;
      randomAndNotPutBack.R_Array = rArray != null ? rArray.Copy() : (SharedPBeUnit[]) null;
      return (CommonRandomComponent.IRandomFilter) randomAndNotPutBack;
    }

    public void Clear()
    {
      SharedPInt takeCount = this.TakeCount;
      if (takeCount != null)
        ((IReference) takeCount).Release();
      SharedPInt rInputCount = this.R_InputCount;
      if (rInputCount != null)
        ((IReference) rInputCount).Release();
      SharedPInt rCount = this.R_Count;
      if (rCount != null)
        ((IReference) rCount).Release();
      SharedPBeUnit[] rArray = this.R_Array;
      if (rArray == null)
        return;
      rArray.Release();
    }

    public void Invoke(List<BeUnit> inputList)
    {
      this.R_Count?.SetValue(0);
      this.R_InputCount?.SetValue(0);
      foreach (SharedParams<BeUnit> r in this.R_Array)
        r.SetValue((BeUnit) null);
      if (LinqExtensions.IsNullOrEmpty<BeUnit>((IList<BeUnit>) inputList))
        return;
      this.R_InputCount?.SetValue(inputList.Count);
      SharedPInt takeCount = this.TakeCount;
      int num1 = takeCount != null ? takeCount.GetValue() : 0;
      if (num1 <= 0)
        return;
      inputList.RemoveAll((Predicate<BeUnit>) (beUnit => beUnit == null));
      if (num1 >= inputList.Count)
      {
        int num2 = Mathf.Min(inputList.Count, this.R_Array.Length);
        this.R_Count?.SetValue(inputList.Count);
        for (int index = 0; index < num2; ++index)
          this.R_Array[index].SetValue(inputList[index]);
      }
      else
      {
        int num3 = Mathf.Min(inputList.Count - num1, this.R_Array.Length);
        for (int index1 = 0; index1 < num3; ++index1)
        {
          int index2 = UnityEngine.Random.Range(0, inputList.Count);
          this.R_Array[index1].SetValue(inputList[index1]);
          inputList.RemoveAt(index2);
        }
        this.R_Count?.SetValue(num1);
      }
    }

    public void EditorInit()
    {
    }
  }
}
