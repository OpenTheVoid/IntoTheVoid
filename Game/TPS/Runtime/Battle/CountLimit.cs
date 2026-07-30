// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CountLimit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Battle;

public class CountLimit : IBeUnitPredict
{
  public SharedPInt Count;

  public override void SafeSetReferenceID(int uid) => this.Count?.SafeSetReferenceID(uid);

  public override IBeUnitPredict Copy()
  {
    CountLimit countLimit = ReferencePool.Acquire<CountLimit>();
    countLimit.Count = this.Count?.Copy();
    return (IBeUnitPredict) countLimit;
  }

  protected override bool _invoke(BeUnit unit)
  {
    foreach (BaseUnit baseUnit in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
    {
      if (baseUnit.UID == unit.UID)
        return true;
    }
    return false;
  }

  public override void Clear()
  {
    SharedPInt count = this.Count;
    if (count == null)
      return;
    ((IReference) count).Release();
  }
}
