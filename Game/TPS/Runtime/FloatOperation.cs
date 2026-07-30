// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.FloatOperation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public class FloatOperation : 
  IMixedOperation,
  IDynamicReference,
  IDynamicCopy<IMixedOperation>,
  IReference
{
  public SharedPFloat Value1;

  public void SafeSetReferenceID(int uid) => this.Value1?.SafeSetReferenceID(uid);

  public IMixedOperation Copy()
  {
    FloatOperation floatOperation = ReferencePool.Acquire<FloatOperation>();
    floatOperation.Value1 = this.Value1?.Copy();
    return (IMixedOperation) floatOperation;
  }

  public void Clear()
  {
    SharedPFloat reference = this.Value1;
    if (reference == null)
      return;
    ((IReference) reference).Release();
  }
}
