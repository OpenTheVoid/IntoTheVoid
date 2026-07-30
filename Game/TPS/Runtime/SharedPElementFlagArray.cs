// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SharedPElementFlagArray
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public class SharedPElementFlagArray : SharedParams<ElementFlag[]>
{
  public static SharedPElementFlagArray Acquire()
  {
    return ReferencePool.Acquire<SharedPElementFlagArray>();
  }

  public SharedPElementFlagArray Copy()
  {
    return this.CopyToParam<SharedPElementFlagArray>(ReferencePool.Acquire<SharedPElementFlagArray>());
  }

  public override SharedParams<ElementFlag[]> CopySelf()
  {
    return (SharedParams<ElementFlag[]>) this.CopyToParam<SharedPElementFlagArray>(ReferencePool.Acquire<SharedPElementFlagArray>());
  }
}
