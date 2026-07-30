// Decompiled with JetBrains decompiler
// Type: FloatArray2FloatFitter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class FloatArray2FloatFitter : GetNumFromArray<SharedPFloat[], SharedPFloat>
{
  public override void SafeSetReferenceID(int uid)
  {
    SharedPFloat[] input = this.input;
    if (input != null)
      input.SafeSetReferenceID(uid);
    this.func?.SafeSetReferenceID(uid);
    this.output?.SafeSetReferenceID(uid);
  }

  public override IGetNumFromArray Copy()
  {
    FloatArray2FloatFitter array2FloatFitter = ReferencePool.Acquire<FloatArray2FloatFitter>();
    SharedPFloat[] input = this.input;
    array2FloatFitter.input = input != null ? input.Copy() : (SharedPFloat[]) null;
    array2FloatFitter.func = this.func?.Copy();
    array2FloatFitter.output = this.output?.Copy();
    return (IGetNumFromArray) array2FloatFitter;
  }

  public override void Clear()
  {
    SharedPFloat[] input = this.input;
    if (input != null)
      input.Release();
    IFitterInterface<SharedPFloat[], SharedPFloat> func = this.func;
    if (func != null)
      ((IReference) func).Release();
    SharedPFloat output = this.output;
    if (output == null)
      return;
    ((IReference) output).Release();
  }
}
