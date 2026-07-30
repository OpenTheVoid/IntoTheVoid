// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IBeUnitState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public interface IBeUnitState
{
  HashSet<ISkillFlag> SkillFlagGroup { get; set; }

  PerformFlag PFlag { get; set; }

  StateFlag LFlag { get; set; }

  StateFlag BFlag { get; set; }

  Dictionary<StateFlag, int> BTagFlag { get; set; }

  StateFlag SystemFlag { get; set; }

  void ModifyState();
}
