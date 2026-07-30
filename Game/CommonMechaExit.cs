// Decompiled with JetBrains decompiler
// Type: CommonMechaExit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class CommonMechaExit : CommonComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) ReferencePool.Acquire<CommonMechaExit>();

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    if (this.Caster is PlayerUnit)
      return true;
    Singleton<TeamManager>.GetInstance().MechaExit();
    if (this.Type == ComponentType.SKill)
      ((SkillUnitBase) this.Self).StopSkill();
    return true;
  }

  public override bool OnExit() => true;
}
