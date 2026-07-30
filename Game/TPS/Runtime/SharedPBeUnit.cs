// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SharedPBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public class SharedPBeUnit : SharedParams<BeUnit>
{
  public static SharedPBeUnit Acquire() => ReferencePool.Acquire<SharedPBeUnit>();

  public SharedPBeUnit Copy()
  {
    return this.CopyToParam<SharedPBeUnit>(ReferencePool.Acquire<SharedPBeUnit>());
  }

  public override SharedParams<BeUnit> CopySelf()
  {
    return (SharedParams<BeUnit>) this.CopyToParam<SharedPBeUnit>(ReferencePool.Acquire<SharedPBeUnit>());
  }
}
