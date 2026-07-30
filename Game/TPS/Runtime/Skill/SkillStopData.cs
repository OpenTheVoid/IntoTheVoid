// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillStopData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Skill;

public class SkillStopData : IReference
{
  public static SkillStopData Acquire() => ReferencePool.Acquire<SkillStopData>();

  public int SkillID { get; set; }

  public float FadeOutTime { get; set; }

  public void Clear()
  {
    this.SkillID = 0;
    this.FadeOutTime = 0.0f;
  }
}
