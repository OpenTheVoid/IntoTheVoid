// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IntOperation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public class IntOperation : 
  IMixedOperation,
  IDynamicReference,
  IDynamicCopy<IMixedOperation>,
  IReference
{
  public SharedPInt Value1;

  public void SafeSetReferenceID(int uid) => this.Value1?.SafeSetReferenceID(uid);

  public IMixedOperation Copy()
  {
    IntOperation intOperation = ReferencePool.Acquire<IntOperation>();
    intOperation.Value1 = this.Value1?.Copy();
    return (IMixedOperation) intOperation;
  }

  public void Clear()
  {
    SharedPInt reference = this.Value1;
    if (reference == null)
      return;
    ((IReference) reference).Release();
  }
}
