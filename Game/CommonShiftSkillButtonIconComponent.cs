// Decompiled with JetBrains decompiler
// Type: CommonShiftSkillButtonIconComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class CommonShiftSkillButtonIconComponent : CommonComponentBase
{
  public SkillIndex SkillIndex;
  public SharedPInt ResID;

  public override void EditorInit() => this.ResID = SharedPInt.EditorAcquire(-1);

  public override void OnAwake(int uid) => this.ResID?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonShiftSkillButtonIconComponent buttonIconComponent = ReferencePool.Acquire<CommonShiftSkillButtonIconComponent>();
    buttonIconComponent.SkillIndex = this.SkillIndex;
    buttonIconComponent.ResID = this.ResID?.Copy();
    return (IComponent) buttonIconComponent;
  }

  public override void Clear()
  {
    SharedPInt resId = this.ResID;
    if (resId == null)
      return;
    ((IReference) resId).Release();
  }

  public override bool OnEnter()
  {
    if (!(this.Caster is CharacterUnit caster))
    {
      LogManager.UnitLogError(this.Self, "[切换局内技能图标] Caster不是角色");
      return false;
    }
    if (caster.IsNetworkedPlayer())
      return false;
    SharedPInt resId = this.ResID;
    int num = resId != null ? resId.GetValue() : 0;
    if (num == 0)
    {
      LogManager.LogError($"{this.Self.ExcelID} [切换局内技能图标] 输入的资源ID不合法");
      return false;
    }
    switch (this.Self)
    {
      case SkillUnitBase _:
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, SkillIndex, int>("ShiftSkillButtonIcon", this.Caster, this.SkillIndex, num);
        break;
      case EntityUnit _:
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, SkillIndex, int>("ShiftSkillButtonIcon", this.Caster, this.SkillIndex, num);
        break;
      case BuffUnit _:
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, SkillIndex, int>("ShiftSkillButtonIcon", this.Caster, this.SkillIndex, num);
        break;
    }
    return true;
  }

  public override bool OnExit() => true;
}
