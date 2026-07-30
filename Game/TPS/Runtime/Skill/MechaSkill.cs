// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.MechaSkill
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using TPS.Lua;
using TPS.RunTime.Battle;
using TPS.RunTime.Quest;
using TPSData;

#nullable disable
namespace TPS.RunTime.Skill;

public class MechaSkill : NormalSkill
{
  private float _cooldownEndBattleTime = -1f;

  public override void OnInit() => base.OnInit();

  public override void OnDestroy() => base.OnDestroy();

  public override bool CanStartSkill()
  {
    if (!Singleton<SkillUIManager>.GetInstance().ButtonCanUse(this.RuntimeType) || Singleton<TeamManager>.GetInstance().MechaID == Singleton<CharacterManager>.GetInstance().characterID)
      return false;
    int result;
    if (this.CheckCd(out result))
    {
      switch (result)
      {
        case 1:
          LuaCSharpBridgeUtil.ShowTips("启动时间未到", LuaCSharpBridgeUtil.BattleToastTypeEnums.Default);
          break;
        case 2:
          LuaCSharpBridgeUtil.ShowTips("冷却中", LuaCSharpBridgeUtil.BattleToastTypeEnums.Default);
          break;
      }
      return false;
    }
    return Singleton<SkillUIManager>.GetInstance().ButtonCanUse(this.RuntimeType) && this.IsValidSpendCost();
  }

  private void StartMechCoolDown(CharacterUnit mechUnit)
  {
    if (mechUnit == null)
      return;
    float num = mechUnit.GetAttrValue(AttributeType.BattleSupCoolDown, AttributeStateType.Final, false) / 1000f;
    if ((double) num <= 0.0)
      return;
    this._cooldownEndBattleTime = Singleton<FightDataManager>.GetInstance().BattleTime + num;
    this._curCd = (int) ((double) num * 1000.0);
    this._maxCd = (int) ((double) num * 1000.0);
    this.AddStatus(SkillStatus.InCooling);
    this.ExecuteOnSkillStartCoolDownEvent(this._maxCd);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, float>("SupportCd", mechUnit.ExcelID, num);
  }

  public bool CheckCd(out int result)
  {
    result = 0;
    CharacterUnit mechaUnit = Singleton<TeamManager>.GetInstance().GetMechaUnit();
    if (mechaUnit == null)
      return true;
    if (GlobalConfig.instance.NoSkillCoolDown)
      return false;
    float num1 = mechaUnit.GetAttrValue(AttributeType.BattleSupStartTime, AttributeStateType.Final, false) / 1000f;
    if ((double) Singleton<FightDataManager>.GetInstance().BattleTime < (double) num1)
    {
      result = 1;
      return true;
    }
    if ((double) this._cooldownEndBattleTime > 0.0)
    {
      float battleTime = Singleton<FightDataManager>.GetInstance().BattleTime;
      if ((double) battleTime < (double) this._cooldownEndBattleTime)
      {
        int num2 = (int) (((double) this._cooldownEndBattleTime - (double) battleTime) * 1000.0);
        if (num2 > 0)
        {
          this._curCd = num2;
          this.SetSkillAttrValue(SkillAttr.AttrType.CurCd, (float) this._curCd);
          return true;
        }
        this._cooldownEndBattleTime = -1f;
        this.OnCoolDownComplete();
      }
    }
    SkillUnitBase outSkillUnit;
    Singleton<SkillManager>.GetInstance().TryGetSkill(this.excelID, (BeUnit) mechaUnit, out outSkillUnit);
    if (outSkillUnit == null)
      return true;
    int num3 = this.HasStatus(SkillStatus.InCooling) ? 1 : (outSkillUnit.HasStatus(SkillStatus.InCooling) ? 1 : 0);
    if (num3 == 0)
      return num3 != 0;
    result = 2;
    return num3 != 0;
  }

  public override bool CheckCD() => this.CheckCd(out int _);

  protected override bool CheckCostAttr(bool showTips = true)
  {
    return !Singleton<TeamManager>.GetInstance().GetMechaUnit().IsDead && base.CheckCostAttr(showTips);
  }

  public override void SpendCost(bool isOverride = false, float costValue = 0.0f)
  {
  }

  public override void StartSkill(SkillAbility skillAbility = null)
  {
    this.SkillChangeCharacter(skillAbility, Singleton<TeamManager>.GetInstance().MechaID, SkillIndex.Skill_Replace);
    CharacterUnit mechaUnit = Singleton<TeamManager>.GetInstance().GetMechaUnit();
    float attrValue = mechaUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
    mechaUnit.SetAttrValue(AttributeType.CurHp, attrValue);
    this.StartMechCoolDown(mechaUnit);
    Singleton<AudioManager>.instance.PlayBeUnitVoice(61250256);
    QuestEvent.CallMecha(ValuePars.Default());
  }

  protected override void ExecuteEventsAfterUpdateValues()
  {
  }

  protected override void OnCoolDownComplete() => this.RemoveStatus(SkillStatus.InCooling);
}
