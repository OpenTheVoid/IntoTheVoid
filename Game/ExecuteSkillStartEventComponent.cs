// Decompiled with JetBrains decompiler
// Type: ExecuteSkillStartEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class ExecuteSkillStartEventComponent : SkillComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<ExecuteSkillStartEventComponent>();
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase>((object) this.m_Caster, "OnSkillStart", this.m_SkillUnit);
    return true;
  }

  public override bool OnExit() => true;
}
