// Decompiled with JetBrains decompiler
// Type: ComboSkillComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class ComboSkillComponent : SkillComponentBase
{
  public SkillIndex SkillIndex;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    ComboSkillComponent comboSkillComponent = ReferencePool.Acquire<ComboSkillComponent>();
    comboSkillComponent.SkillIndex = this.SkillIndex;
    return (IComponent) comboSkillComponent;
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    Singleton<SkillManager>.GetInstance().TryStartSkillAbility(this.SkillIndex);
    return true;
  }

  public override bool OnExit() => true;
}
