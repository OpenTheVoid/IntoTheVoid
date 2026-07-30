// Decompiled with JetBrains decompiler
// Type: CommonIntMixedOperationComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;

#nullable disable
public class CommonIntMixedOperationComponent : CommonComponentBase
{
  public SharedPInt R_result;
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
    CommonIntMixedOperationComponent operationComponent = ReferencePool.Acquire<CommonIntMixedOperationComponent>();
    operationComponent.R_result = this.R_result?.Copy();
    operationComponent._calType = this._calType;
    List<IMixedOperation> mixedOperation = this.MixedOperation;
    operationComponent.MixedOperation = mixedOperation != null ? mixedOperation.Copy() : (List<IMixedOperation>) null;
    return (IComponent) operationComponent;
  }

  public override void Clear()
  {
    SharedPInt rResult = this.R_result;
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
      this.R_result.SetValue(this.MixedOperation.Sum<IMixedOperation>((Func<IMixedOperation, int>) (intValue =>
      {
        SharedPInt sharedPint = ((IntOperation) intValue).Value1;
        return sharedPint == null ? 0 : sharedPint.Value;
      })));
    else if (this._calType == SpecifyCalType.Multi)
      this.R_result.SetValue(this.MixedOperation.Aggregate<IMixedOperation, int>(1, (Func<int, IMixedOperation, int>) ((current, intValue) =>
      {
        int num1 = current;
        SharedPInt sharedPint = ((IntOperation) intValue).Value1;
        int num2 = sharedPint != null ? sharedPint.Value : 1;
        return num1 * num2;
      })));
    return true;
  }

  public override bool OnExit() => true;
}
