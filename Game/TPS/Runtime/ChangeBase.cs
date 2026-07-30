// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ChangeBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using TPS.RunTime.Skill;
using TPSFramework;

#nullable disable
namespace TPS.RunTime;

public abstract class ChangeBase : IChangeCharacterInterface
{
  public virtual void BeforeChangeCharacter(CacheCharacterData context)
  {
  }

  public virtual void PlayerChangeCharacterSkill(
    CharacterUnit characterUnit,
    SkillIndex skillIndex,
    bool forceUpdateAnim)
  {
  }

  public virtual void UpdateCharacterID(int characterId, CharacterUnit nextCharacter)
  {
    nextCharacter.UpdateCurrent = true;
    if (nextCharacter is SelfUnit selfUnit)
      Singleton<CharacterManager>.GetInstance().Character = selfUnit;
    Singleton<CharacterManager>.GetInstance().characterID = characterId;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("ChangeChara", characterId);
  }

  public virtual void OnLoadCharacterSuccessCallBack(CharacterUnit characterUnit)
  {
    this.UpdateSpeedChange(characterUnit);
    Singleton<SkillManager>.GetInstance().ResetAllSwitchTimeImage(characterUnit);
  }

  public virtual void ExecuteEventCharacterExit(CharacterUnit currentChara)
  {
    Singleton<SkillManager>.GetInstance().CloseAllSwitchTimeImage(currentChara);
  }

  public virtual void ExecuteEventLastCharacterExit(CharacterUnit lastChara)
  {
  }

  public virtual void OnChangeCharacterAbility(CharacterUnit characterUnit)
  {
    Singleton<SkillUIManager>.GetInstance().OnChangeCharacterAbility(characterUnit);
    Singleton<SkillManager>.GetInstance().OnChangeCharacterSkill(characterUnit, SkillBindFlag.BindBtn);
  }

  public virtual void ShowPrefab(int charaID, SkillIndex skillIndex, CharacterUnit charaUnit)
  {
    switch (charaUnit)
    {
      case SelfUnit beUnit1:
        EntityExtension.ShowCharacter(charaID, beUnit1);
        break;
      case PlayerUnit beUnit2:
        EntityExtension.ShowBattlePlayer(charaID, beUnit2);
        break;
    }
  }

  public virtual void ShowPrefabAfter(CharacterUnit nextCharacter)
  {
  }

  public virtual void OnBeforeChangeCharacterEvent(
    CacheCharacterData Context,
    CharacterUnit curCharacter)
  {
    Context.StorePosAndRot(curCharacter);
    Context.StoreAnimatorState(curCharacter);
    Context.StoreState(curCharacter);
    Context.StoreAirState(curCharacter);
    Context.DealCharacterVisible(curCharacter);
    Context.RemoveBuff(curCharacter);
    Context.StoreLocomotionState(curCharacter);
    Context.StoreFocus(curCharacter);
  }

  public void UpdateSpeedChange(CharacterUnit characterUnit)
  {
    if (characterUnit == null || characterUnit.Invalid())
      return;
    SpeedChange ability = characterUnit.beObject.CharacterLocomotion.GetAbility<SpeedChange>();
    if (ability != null)
    {
      ability.StartType = Ability.AbilityStartType.ButtonUp;
      ability.StopType = Ability.AbilityStopType.ButtonDown;
      ability.InputNames = new string[1]{ "SpeedChange" };
    }
    characterUnit.beObject.CharacterLocomotion.TryStartAbility((Ability) ability);
  }

  public virtual void OnAfterChangeCharacterEvent(
    CacheCharacterData context,
    CharacterUnit nextCharacter)
  {
    context.SetPosAndRot(context, nextCharacter);
    context.SetAnimator(nextCharacter);
    context.AddBuff(nextCharacter);
    context.SetExternalForce(nextCharacter);
  }

  public virtual void SuccessLoadObjectCallBack(CharacterUnit nextCharacter)
  {
  }
}
