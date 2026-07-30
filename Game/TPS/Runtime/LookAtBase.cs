// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LookAtBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public abstract class LookAtBase
{
  public float angleSpeed;
  public bool OnlyYAxis;

  protected SkillUnitBase SkillUnit { get; set; }

  public abstract void StartFrame(SkillUnitBase skillUnit);

  public abstract void Update();

  public abstract void EndFrame();
}
