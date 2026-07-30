// Decompiled with JetBrains decompiler
// Type: BuffExecuteSkillStartEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class BuffExecuteSkillStartEventComponent : BuffComponentBase
{
  public SharedPInt SkillID;

  public override void EditorInit() => this.SkillID = SharedPInt.Acquire();

  public override void OnAwake(int uid) => this.SkillID?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    BuffExecuteSkillStartEventComponent startEventComponent = ReferencePool.Acquire<BuffExecuteSkillStartEventComponent>();
    startEventComponent.SkillID = this.SkillID?.Copy();
    return (IComponent) startEventComponent;
  }

  public override void Clear()
  {
    SharedPInt skillId = this.SkillID;
    if (skillId == null)
      return;
    ((IReference) skillId).Release();
  }

  public override bool OnEnter()
  {
    SkillUnitBase outSkillUnit;
    if (Singleton<SkillManager>.GetInstance().TryGetSkill(this.SkillID.Value, this.m_BuffTarget, out outSkillUnit))
      Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase>((object) this.m_BuffTarget, "OnSkillStart", outSkillUnit);
    return true;
  }

  public override bool OnExit() => true;
}
