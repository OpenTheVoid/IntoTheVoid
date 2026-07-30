// Decompiled with JetBrains decompiler
// Type: StartCoolDownComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class StartCoolDownComponent : BuffComponentBase
{
  public SharedPInt SkillID;

  public override bool IsStateless => true;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override void OnEnter(BaseUnit context)
  {
    if (context is BuffUnit buffUnit)
    {
      BeUnit beUnit = buffUnit.Target.GetBeUnit();
      int uid = beUnit.UID;
      SharedPInt skillId = this.SkillID;
      int num = skillId != null ? skillId.GetValue(uid) : 0;
      if (num > 0)
      {
        if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
        {
          SkillUnitBase outSkillUnit;
          if (Singleton<SkillManager>.GetInstance().TryGetSkill(num, beUnit, out outSkillUnit) && outSkillUnit != null)
            outSkillUnit.StartCoolDown();
        }
        else
          Singleton<SkillManager>.GetInstance().GetUnitByExcelID(num)?.StartCoolDown();
      }
    }
    base.OnEnter(context);
  }

  public override bool OnEnter()
  {
    this.OnEnter((BaseUnit) this.m_Buff);
    return true;
  }

  public override bool OnExit() => true;
}
