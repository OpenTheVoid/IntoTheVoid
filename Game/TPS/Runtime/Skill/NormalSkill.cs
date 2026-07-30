// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.NormalSkill
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using Protos;
using TPS.RunTime.Tools;
using TPSData;

#nullable disable
namespace TPS.RunTime.Skill;

public class NormalSkill : SkillUnitBase
{
  protected override void CalculateSkillSpeed(bool restart)
  {
    this.skillSpeed = this.GetSkillAttrValue(SkillAttr.AttrType.SkillSpeedFix);
  }

  public override bool CanStartSkill()
  {
    return this.CheckState() && !this.CheckCD() && Singleton<SkillUIManager>.GetInstance().ButtonCanUse(this.RuntimeType) && this.IsValidSpendCost();
  }

  protected override void EnterSkillRecoverTime()
  {
  }

  public override void StartSkill(SkillAbility skillAbility = null)
  {
    base.StartSkill(skillAbility);
  }

  protected override void PlayBeUnitVoice()
  {
    if (!(this.OriginCreate is CharacterUnit originCreate) || !originCreate.IsLocalPlayer())
      return;
    if (this.RuntimeType == SkillIndex.Skill_R)
      Singleton<AudioManager>.instance.PlayCharacterSkillVoice(61250253, originCreate.ExcelID, index: this.skillSht.SkillVocIndex);
    if (this.RuntimeType == SkillIndex.Skill_A1)
      Singleton<AudioManager>.instance.PlayCharacterSkillVoice(61250373, originCreate.ExcelID, index: this.skillSht.SkillVocIndex);
    if (this.RuntimeType != SkillIndex.Skill_A5)
      return;
    Singleton<AudioManager>.instance.PlayCharacterSkillVoice(61250445, originCreate.ExcelID, index: this.skillSht.SkillVocIndex);
  }

  private void ActionSkill(AlliedUnit droneUnit)
  {
    SkillUnitBase outSkillUnit;
    Singleton<SkillManager>.GetInstance().TryGetSkill(this.excelID, (BeUnit) droneUnit, out outSkillUnit);
    outSkillUnit?.StartSkill();
  }

  protected virtual bool IsValidSpendCost(bool showTips = true) => this.CheckCostAttr(showTips);

  public override void SpendCost(bool isOverride = false, float costValue = 0.0f)
  {
    AttributeType costAttr = SkillTools.GetCostAttr(this.CostType);
    if (costAttr == AttributeType.Null)
      return;
    if (!isOverride)
      costValue = this.GetSkillAttrValue(SkillAttr.AttrType.CostValue);
    switch (costAttr)
    {
      case AttributeType.CurEnergy:
        bool flag1 = Singleton<BuffManager>.instance.UnitExistBuffFlag((IBuffTarget) this.OriginalCreator, BuffFlag.InfiniteEnergy);
        if (GlobalConfig.instance.InfiniteEnergy || flag1)
          break;
        this.OriginalCreator.AddAttrValue(costAttr, -costValue);
        this.AddStatus(SkillStatus.InCharging);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase, float>((object) this.OriginalCreator, "OnSkillEnergyCost", (SkillUnitBase) this, costValue);
        break;
      case AttributeType.CurFuel:
        bool flag2 = Singleton<BuffManager>.instance.UnitExistBuffFlag((IBuffTarget) this.OriginalCreator, BuffFlag.InfiniteFuel);
        if (GlobalConfig.instance.InfiniteEnergy || flag2)
          break;
        this.OriginalCreator.AddAttrValue(costAttr, -costValue);
        this.AddStatus(SkillStatus.InCharging);
        break;
      default:
        this.OriginalCreator.AddAttrValue(costAttr, -costValue);
        break;
    }
  }

  protected void SkillChangeCharacter(
    SkillAbility skillAbility,
    int characterId,
    SkillIndex skillIndex = SkillIndex.Null)
  {
    if (Singleton<CharacterManager>.instance.Character.ExcelID == Singleton<TeamManager>.instance.MechaID && !(Singleton<CharacterManager>.instance.Character is TempCharacterUnit))
      return;
    if (this.AnimationType == AnimationType.SupportQTE)
      Singleton<TeamManager>.GetInstance().SupportSkillChangeCharacter(characterId, skillIndex);
    else if (skillAbility != null && skillAbility.CharacterUnit != null)
    {
      if (characterId == skillAbility.CharacterUnit.ExcelID)
        return;
      NormalSkill.ChangeCharacter(characterId, skillIndex);
    }
    else
    {
      if (characterId == Singleton<CharacterManager>.GetInstance().characterID)
        return;
      NormalSkill.ChangeCharacter(characterId, skillIndex);
    }
  }

  private static void ChangeCharacter(int characterId, SkillIndex skillIndex)
  {
    Singleton<TeamManager>.GetInstance().SkillChangeCharacter(characterId, skillIndex);
    if (!RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      return;
    RoomManagerDemo.SendActionSubMsg<CS_SwitchChara>(new CS_SwitchChara()
    {
      PlayerId = Singleton<CharacterManager>.instance.accountData.uid,
      CharacterId = characterId
    });
  }
}
