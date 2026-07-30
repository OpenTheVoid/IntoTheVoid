// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AssignTargetBySequence
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public class AssignTargetBySequence : EntityAssignTargetFunc
{
  public override IEntityGetTarget Copy()
  {
    return (IEntityGetTarget) ReferencePool.Acquire<AssignTargetBySequence>();
  }

  public override BeUnit[] GetTarget(List<BeUnit> inputTarget, int count)
  {
    BeUnit[] target = new BeUnit[count];
    for (int index = 0; index < inputTarget.Count; ++index)
      target[index] = index < inputTarget.Count ? inputTarget[index] : inputTarget[index - inputTarget.Count];
    return target;
  }
}
