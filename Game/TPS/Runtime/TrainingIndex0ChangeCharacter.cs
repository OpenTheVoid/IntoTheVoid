// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TrainingIndex0ChangeCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using TPS.RunTime.Skill;
using TPSFramework;

#nullable disable
namespace TPS.RunTime;

public class TrainingIndex0ChangeCharacter : NormalChangeCharacter
{
  public override void ExecuteEventCharacterExit(CharacterUnit currentChara)
  {
  }

  public override void OnBeforeChangeCharacterEvent(
    CacheCharacterData Context,
    CharacterUnit curCharacter)
  {
    Context.StorePosAndRot(curCharacter);
    Context.StoreState(curCharacter);
    Context.StoreAirState(curCharacter);
    Context.DealCharacterVisible(curCharacter);
    Context.RemoveBuff(curCharacter);
    Context.StoreLocomotionState(curCharacter);
    Context.StoreFocus(curCharacter);
    Context.StopFire(curCharacter);
  }

  public override void ExecuteEventLastCharacterExit(CharacterUnit lastChara)
  {
    if (lastChara == null)
      return;
    EntityExtension.SetTrainPlayerEntityGroupExpire(lastChara.beObject.Entity.EntityGroup.Name, 10f, 10f);
    lastChara.SetDead(false);
    Singleton<CharacterManager>.GetInstance().ForceClean<CharacterUnit, CharacterManager>();
  }

  public override void OnAfterChangeCharacterEvent(
    CacheCharacterData context,
    CharacterUnit nextCharacter)
  {
    AudioStringProcessor.ClearCache();
    Singleton<AudioManager>.GetInstance().ResetDic();
    context.TeamSetPosAndRot(context, nextCharacter);
    context.SetAnimator(nextCharacter);
    context.AddBuff(nextCharacter);
    context.SetExternalForce(nextCharacter);
  }

  public override void SuccessLoadObjectCallBack(CharacterUnit nextCharacter)
  {
    if (!(nextCharacter is SelfUnit selfUnit))
      return;
    selfUnit.beObject.ResetNormalCamera();
  }

  public override void ShowPrefab(int charaID, SkillIndex skillIndex, CharacterUnit charaUnit)
  {
    if (charaID == 0)
    {
      Singleton<SkillManager>.GetInstance().OnChangeCharacterSkill((CharacterUnit) Singleton<CharacterManager>.GetInstance().Character, SkillBindFlag.BindBtn);
    }
    else
    {
      if (!(charaUnit is SelfUnit beUnit))
        return;
      EntityExtension.ShowCharacter(charaID, beUnit);
    }
  }

  public override void OnLoadCharacterSuccessCallBack(CharacterUnit characterUnit)
  {
    base.OnLoadCharacterSuccessCallBack(characterUnit);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) characterUnit, "OnTrainingCharacterExitBattle");
  }
}
