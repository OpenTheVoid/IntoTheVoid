// Decompiled with JetBrains decompiler
// Type: CommonArrayRandomNumberComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class CommonArrayRandomNumberComponent : CommonComponentBase
{
  public CommonArrayRandomNumberComponent.IRandom RandomType;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker("CommonRandomNumberComponent");

  public override void EditorInit()
  {
  }

  public override void OnAwake(int uid) => this.RandomType?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonArrayRandomNumberComponent randomNumberComponent = ReferencePool.Acquire<CommonArrayRandomNumberComponent>();
    randomNumberComponent.RandomType = this.RandomType?.Copy();
    return (IComponent) randomNumberComponent;
  }

  public override void Clear()
  {
    CommonArrayRandomNumberComponent.IRandom randomType = this.RandomType;
    if (randomType == null)
      return;
    ((IReference) randomType).Release();
  }

  public override bool OnEnter()
  {
    using (CommonArrayRandomNumberComponent.s_PreparePerfMarker.Auto())
      this.RandomType?.Invoke();
    return base.OnEnter();
  }

  public interface IRandom : 
    IDynamicParams<CommonArrayRandomNumberComponent.IRandom>,
    IDynamicReference,
    IDynamicCopy<CommonArrayRandomNumberComponent.IRandom>,
    IReference,
    IDynamicEditorInit
  {
    void Invoke();
  }

  public class FloatRandom : 
    CommonArrayRandomNumberComponent.IRandom,
    IDynamicParams<CommonArrayRandomNumberComponent.IRandom>,
    IDynamicReference,
    IDynamicCopy<CommonArrayRandomNumberComponent.IRandom>,
    IReference,
    IDynamicEditorInit
  {
    public float[] Input;
    public SharedPFloat R_Value;

    public void SafeSetReferenceID(int uid) => this.R_Value?.SafeSetReferenceID(uid);

    public CommonArrayRandomNumberComponent.IRandom Copy()
    {
      CommonArrayRandomNumberComponent.FloatRandom floatRandom = ReferencePool.Acquire<CommonArrayRandomNumberComponent.FloatRandom>();
      floatRandom.Input = this.Input;
      floatRandom.R_Value = this.R_Value?.Copy();
      return (CommonArrayRandomNumberComponent.IRandom) floatRandom;
    }

    public void Clear()
    {
      SharedPFloat rValue = this.R_Value;
      if (rValue == null)
        return;
      ((IReference) rValue).Release();
    }

    public void Invoke()
    {
      if (LinqExtensions.IsNullOrEmpty<float>((IList<float>) this.Input))
        LogManager.LogError("[FloatRandom]  input IsNullOrEmpty");
      else
        this.R_Value?.SetValue(this.Input[Random.Range(0, this.Input.Length)]);
    }

    public void EditorInit()
    {
    }
  }

  public class IntRandom : 
    CommonArrayRandomNumberComponent.IRandom,
    IDynamicParams<CommonArrayRandomNumberComponent.IRandom>,
    IDynamicReference,
    IDynamicCopy<CommonArrayRandomNumberComponent.IRandom>,
    IReference,
    IDynamicEditorInit
  {
    public int[] Input;
    public SharedPInt Q_Value;
    public SharedPInt R_Value;

    public void SafeSetReferenceID(int uid)
    {
      this.Q_Value?.SafeSetReferenceID(uid);
      this.R_Value?.SafeSetReferenceID(uid);
    }

    public CommonArrayRandomNumberComponent.IRandom Copy()
    {
      CommonArrayRandomNumberComponent.IntRandom intRandom = ReferencePool.Acquire<CommonArrayRandomNumberComponent.IntRandom>();
      intRandom.Input = this.Input;
      intRandom.R_Value = this.R_Value?.Copy();
      intRandom.Q_Value = this.Q_Value?.Copy();
      return (CommonArrayRandomNumberComponent.IRandom) intRandom;
    }

    public void Clear()
    {
      SharedPInt rValue = this.R_Value;
      if (rValue != null)
        ((IReference) rValue).Release();
      SharedPInt qValue = this.Q_Value;
      if (qValue == null)
        return;
      ((IReference) qValue).Release();
    }

    public void Invoke()
    {
      if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.Input))
      {
        LogManager.LogError("[FloatRandom]  input IsNullOrEmpty");
      }
      else
      {
        int length = this.Input.Length;
        int index;
        if (this.Q_Value != null)
        {
          SharedPInt qValue = this.Q_Value;
          int num = qValue != null ? qValue.Value : 0;
          do
          {
            index = Random.Range(0, length);
          }
          while (this.Input[index] == num);
        }
        else
          index = Random.Range(0, length);
        this.R_Value?.SetValue(this.Input[index]);
      }
    }

    public void EditorInit()
    {
    }
  }
}
