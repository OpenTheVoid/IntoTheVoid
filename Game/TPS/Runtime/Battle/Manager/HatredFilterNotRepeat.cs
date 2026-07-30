// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.Manager.HatredFilterNotRepeat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Battle.Manager;

public class HatredFilterNotRepeat : HatredFilterBase
{
  private HashSet<BeUnit> oldTargets;

  public override void Init() => this.oldTargets = IHashSetPool<BeUnit>.Get();

  public override void UnInit()
  {
    if (this.oldTargets == null)
      return;
    IHashSetPool<BeUnit>.Release(this.oldTargets);
    this.oldTargets = (HashSet<BeUnit>) null;
  }

  public override bool Filter(BeUnit beUnit)
  {
    HashSet<BeUnit> oldTargets = this.oldTargets;
    // ISSUE: explicit non-virtual call
    return (oldTargets != null ? ((oldTargets.Contains(beUnit)) ? 1 : 0) : 0) == 0;
  }

  public void Add(BeUnit beUnit) => this.oldTargets?.Add(beUnit);

  public void Clear() => this.oldTargets?.Clear();
}
