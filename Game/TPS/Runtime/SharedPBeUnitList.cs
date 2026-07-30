// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SharedPBeUnitList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public class SharedPBeUnitList : SharedParams<List<BeUnit>>
{
  public static SharedPBeUnitList Acquire() => ReferencePool.Acquire<SharedPBeUnitList>();

  public SharedPBeUnitList Copy()
  {
    return this.CopyToParam<SharedPBeUnitList>(ReferencePool.Acquire<SharedPBeUnitList>());
  }

  public override SharedParams<List<BeUnit>> CopySelf()
  {
    return (SharedParams<List<BeUnit>>) this.CopyToParam<SharedPBeUnitList>(ReferencePool.Acquire<SharedPBeUnitList>());
  }
}
