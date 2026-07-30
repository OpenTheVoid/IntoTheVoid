// Decompiled with JetBrains decompiler
// Type: CommonFloatMixedOperationComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;

#nullable disable
public class CommonFloatMixedOperationComponent : CommonComponentBase
{
  public SharedPFloat R_result;
  public List<IMixedOperation> MixedOperation;
  public SpecifyCalType _calType;

  public override void OnAwake(int uid)
  {
    this.R_result?.SafeSetReferenceID(uid);
    List<IMixedOperation> mixedOperation = this.MixedOperation;
    if (mixedOperation == null)
      return;
    mixedOperation.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonFloatMixedOperationComponent operationComponent = ReferencePool.Acquire<CommonFloatMixedOperationComponent>();
    operationComponent.R_result = this.R_result.Copy();
    operationComponent._calType = this._calType;
    List<IMixedOperation> mixedOperation = this.MixedOperation;
    operationComponent.MixedOperation = mixedOperation != null ? mixedOperation.Copy() : (List<IMixedOperation>) null;
    return (IComponent) operationComponent;
  }

  public override void Clear()
  {
    SharedPFloat rResult = this.R_result;
    if (rResult != null)
      ((IReference) rResult).Release();
    List<IMixedOperation> mixedOperation = this.MixedOperation;
    if (mixedOperation == null)
      return;
    mixedOperation.Release();
  }

  public override bool OnEnter()
  {
    if (this._calType == SpecifyCalType.Add)
      this.R_result.SetValue(this.MixedOperation.Sum<IMixedOperation>((Func<IMixedOperation, float>) (floatValue =>
      {
        SharedPFloat sharedPfloat = ((FloatOperation) floatValue).Value1;
        return sharedPfloat == null ? 0.0f : sharedPfloat.Value;
      })));
    else if (this._calType == SpecifyCalType.Multi)
      this.R_result.SetValue(this.MixedOperation.Aggregate<IMixedOperation, float>(1f, (Func<float, IMixedOperation, float>) ((current, floatValue) =>
      {
        double num1 = (double) current;
        SharedPFloat sharedPfloat = ((FloatOperation) floatValue).Value1;
        double num2 = sharedPfloat != null ? (double) sharedPfloat.Value : 1.0;
        return (float) (num1 * num2);
      })));
    return true;
  }

  public override bool OnExit() => true;
}
