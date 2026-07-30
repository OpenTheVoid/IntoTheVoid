// Decompiled with JetBrains decompiler
// Type: IntArray2IntFitter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class IntArray2IntFitter : GetNumFromArray<SharedPInt[], SharedPInt>
{
  public override void SafeSetReferenceID(int uid)
  {
    SharedPInt[] input = this.input;
    if (input != null)
      input.SafeSetReferenceID(uid);
    this.func?.SafeSetReferenceID(uid);
    this.output?.SafeSetReferenceID(uid);
  }

  public override IGetNumFromArray Copy()
  {
    IntArray2IntFitter intArray2IntFitter = ReferencePool.Acquire<IntArray2IntFitter>();
    SharedPInt[] input = this.input;
    intArray2IntFitter.input = input != null ? input.Copy() : (SharedPInt[]) null;
    intArray2IntFitter.func = this.func?.Copy();
    intArray2IntFitter.output = this.output?.Copy();
    return (IGetNumFromArray) intArray2IntFitter;
  }

  public override void Clear()
  {
    SharedPInt[] input = this.input;
    if (input != null)
      input.Release();
    IFitterInterface<SharedPInt[], SharedPInt> func = this.func;
    if (func != null)
      ((IReference) func).Release();
    SharedPInt output = this.output;
    if (output == null)
      return;
    ((IReference) output).Release();
  }
}
