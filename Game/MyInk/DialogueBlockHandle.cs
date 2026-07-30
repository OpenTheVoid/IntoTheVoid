// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueBlockHandle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using Guirao.UltimateTextDamage;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using TPS.GameCheat.Runtime;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace MyInk;

public class DialogueBlockHandle
{
  public static void ComicBlock()
  {
    CameraBlockManager.AddState(CameraBlockManager.CameraFlag.PlayDialogue);
    if (!(bool) (Object) Singleton<CharacterManager>.GetInstance().CharacterObj)
      return;
    InputRig.globalInput = false;
    CursorManager.SetCursor(true, CursorFlag.Dialogue);
    Singleton<AudioManager>.instance.InteractableAudioPause();
  }

  public static void ComicResume()
  {
    CameraBlockManager.RemoveState(CameraBlockManager.CameraFlag.PlayDialogue);
    InputRig.globalInput = true;
    IInputProxyBase.IsActive = true;
    CursorManager.SetCursor(false, CursorFlag.Dialogue);
    Singleton<AudioManager>.instance.InteractableAudioResume();
  }

  public static void BlockCharacter()
  {
    CheatCommands.CommandSetQuest(true);
    Singleton<SkillUIManager>.instance.SetTouchPanelActive(false);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("QuestEntityShowOrHide", false);
    SelfObject characterObj = Singleton<CharacterManager>.GetInstance().CharacterObj;
    if ((bool) (Object) characterObj)
    {
      DialogState ability = characterObj.CharacterLocomotion.GetAbility<DialogState>();
      if (ability != null)
        characterObj.CharacterLocomotion.TryStartAbility((Ability) ability);
    }
    DialogueBlockHandle.ComicBlock();
  }

  public static void ResumeCharacter()
  {
    CheatCommands.CommandSetQuest(false);
    Singleton<SkillUIManager>.instance.SetTouchPanelActive(true);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("QuestEntityShowOrHide", true);
    SelfObject characterObj = Singleton<CharacterManager>.GetInstance().CharacterObj;
    if ((bool) (Object) characterObj)
    {
      DialogState ability = characterObj.CharacterLocomotion.GetAbility<DialogState>();
      if (ability != null)
        characterObj.CharacterLocomotion.TryStopAbility((Ability) ability);
    }
    DialogueBlockHandle.ComicResume();
  }

  public static void SetBlockState(bool isBlock, FungusSht sht)
  {
    if (isBlock)
    {
      switch (sht.DialogueAnimType)
      {
        case DialogueAnimType.Null:
          if (sht.DialogueType == DialogueType.Out)
          {
            GameGlobalManager.Pause(PauseFlag.Dialogue);
            break;
          }
          GameGlobalManager.Pause(PauseFlag.Dialogue, PauseType.IgnoreCharacterScale);
          break;
        case DialogueAnimType.AllStop:
          GameGlobalManager.Pause(PauseFlag.Dialogue);
          break;
        case DialogueAnimType.OnlyPlayer:
          GameGlobalManager.Pause(PauseFlag.Dialogue, PauseType.IgnoreCharacterScale);
          break;
        case DialogueAnimType.Characters:
          GameGlobalManager.Pause(PauseFlag.Dialogue, PauseType.IgnoreCharacterAndInteractiveScale);
          break;
      }
    }
    else
    {
      switch (sht.DialogueAnimType)
      {
        case DialogueAnimType.Null:
          if (sht.DialogueType == DialogueType.Out)
          {
            GameGlobalManager.Resume(PauseFlag.Dialogue);
            break;
          }
          GameGlobalManager.Resume(PauseFlag.Dialogue, PauseType.IgnoreCharacterScale);
          break;
        case DialogueAnimType.AllStop:
          GameGlobalManager.Resume(PauseFlag.Dialogue);
          break;
        case DialogueAnimType.OnlyPlayer:
          GameGlobalManager.Resume(PauseFlag.Dialogue, PauseType.IgnoreCharacterScale);
          break;
        case DialogueAnimType.Characters:
          GameGlobalManager.Resume(PauseFlag.Dialogue, PauseType.IgnoreCharacterAndInteractiveScale);
          break;
      }
    }
  }

  public static void OnlyBlockCharacter()
  {
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    if (!(bool) (Object) characterObj)
      return;
    DialogState ability = characterObj.CharacterLocomotion.GetAbility<DialogState>();
    if (ability == null)
      return;
    characterObj.CharacterLocomotion.TryStartAbility((Ability) ability);
  }

  public static void OnlyResumeCharacter()
  {
    SelfObject characterObj = Singleton<CharacterManager>.GetInstance().CharacterObj;
    if (!(bool) (Object) characterObj)
      return;
    DialogState ability1 = characterObj.CharacterLocomotion.GetAbility<DialogState>();
    if (ability1 != null)
      characterObj.CharacterLocomotion.TryStopAbility((Ability) ability1);
    SpeedChange ability2 = characterObj.CharacterLocomotion.GetAbility<SpeedChange>();
    characterObj.CharacterLocomotion.TryStartAbility((Ability) ability2);
  }

  public static void SetOtherUIActive(bool active)
  {
    UltimateTextDamageManager.ShowOrHide(active);
    Singleton<UIGuidManager>.instance.SetActive(active);
    Singleton<MapManager>.instance.SetMapCanvasUIActive(active);
    Singleton<SkillUIManager>.instance.SetOpsiveCanvasActive(active);
    Singleton<SkillUIManager>.instance.SetPlayerCanvasActive(active);
  }
}
