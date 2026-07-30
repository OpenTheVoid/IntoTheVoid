// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueTagHandle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Ink.Runtime;
using MEC;
using Opsive.Shared.Events;
using Protos;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime;
using TPS.RunTime.Quest;
using TPSData;
using UnityEngine;



#nullable disable
namespace MyInk;

public class DialogueTagHandle
{
  private readonly DialogueBase _dialogue;
  private Dictionary<string, Action<string[]>> tags;

  public DialogueTagHandle(DialogueBase dialogue)
  {
    this._dialogue = dialogue;
    this.SetTagEvent();
  }

  public bool ExecuteTagEvent(string[] splitTag)
  {
    Action<string[]> action;
    if (!this.tags.TryGetValue(splitTag[0].Trim(), out action))
      return false;
    action(splitTag);
    return true;
  }

  private void SetTagEvent()
  {
    this.tags = new Dictionary<string, Action<string[]>>()
    {
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.ID],
        new Action<string[]>(this.IDEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.PlayBGM],
        new Action<string[]>(this.PlayBGMEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.IsState],
        new Action<string[]>(this.SetIsState)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.BGMEnd],
        new Action<string[]>(this.StopBGMEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.PlayComic],
        new Action<string[]>(this.PlayComicEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.ReName],
        new Action<string[]>(this.ReNameEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.voc],
        new Action<string[]>(this.SetVoiceEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.GuideHeadIcon],
        new Action<string[]>(this.SetGuideHeadIcon)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.NextText],
        new Action<string[]>(this.SetNextText)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.BGVector4],
        new Action<string[]>(this.BGVector4)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.BGRotate],
        new Action<string[]>(this.BGRotate)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.AMBEnd],
        new Action<string[]>(this.StopAMBEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.PlayAMB],
        new Action<string[]>(this.PlayAMBEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.CoverWindow],
        new Action<string[]>(this.CoverWindowEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.OpenQuest],
        new Action<string[]>(this.OpenQuest)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.TagUpdate],
        new Action<string[]>(this.QuestTagUpdate)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.DispatchClickChoice],
        new Action<string[]>(this.DispatchClickChoiceEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.ChangeChoiceIcon],
        new Action<string[]>(this.ChangeChoiceIconEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.ZoomNpcFeature],
        new Action<string[]>(this.ZoomNpcFeatureEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.CameraMove],
        new Action<string[]>(this.CameraMoveEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.CameraLookAt],
        new Action<string[]>(this.CameraLookAtEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.MakeChoice],
        new Action<string[]>(this.MakeChoice)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.HideUI],
        new Action<string[]>(this.HideUI)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.ShowUI],
        new Action<string[]>(this.ShowUI)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.AnimState],
        new Action<string[]>(this.AnimState)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.DroneMoveToNode],
        new Action<string[]>(this.DroneMoveToNodeEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.PosLAnim],
        new Action<string[]>(this.PosLAnimEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.PosMAnim],
        new Action<string[]>(this.PosMAnimEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.PosRAnim],
        new Action<string[]>(this.PosRAnimEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.PosL2Anim],
        new Action<string[]>(this.PosL2AnimEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.PosM2Anim],
        new Action<string[]>(this.PosM2AnimEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.PosR2Anim],
        new Action<string[]>(this.PosR2AnimEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.BGAnim],
        new Action<string[]>(this.BGAnimEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.ShowBG],
        new Action<string[]>(this.ShowBGEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.ShowPosLBG],
        new Action<string[]>(this.ShowPosLBGEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.ShowPosMBG],
        new Action<string[]>(this.ShowPosMBGEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.ShowPosRBG],
        new Action<string[]>(this.ShowPosRBGEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.ShowPosL2BG],
        new Action<string[]>(this.ShowPosL2BGEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.ShowPosM2BG],
        new Action<string[]>(this.ShowPosM2BGEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.ShowPosR2BG],
        new Action<string[]>(this.ShowPosR2BGEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.PlayCameraAnimation],
        new Action<string[]>(this.PlayCameraAnimation)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.BGOffset],
        new Action<string[]>(this.BGOffsetEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.ModelOffset],
        new Action<string[]>(this.ModelOffsetEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.Remote],
        new Action<string[]>(this.RemoteEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.RemoteEnd],
        new Action<string[]>(this.ExitRemoteEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.StartEffect],
        new Action<string[]>(this.StartEffectEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.EndEffect],
        new Action<string[]>(this.EndEffectEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.Aside],
        new Action<string[]>(this.EnterAsideEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.AsideEnd],
        new Action<string[]>(this.ExitAsideEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.FocusNode],
        new Action<string[]>(this.FocusNodeEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.FocusDrone],
        new Action<string[]>(this.FocusDroneEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.PhoneDialogue],
        new Action<string[]>(this.PhoneDialogueEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.NodeDialogue],
        new Action<string[]>(this.NodeDialogueEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.DroneDialogue],
        new Action<string[]>(this.DroneDialogueEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.DroneAppear],
        new Action<string[]>(this.DroneAppearEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.DroneLeave],
        new Action<string[]>(this.DroneLeaveEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.TextBoxEmo],
        new Action<string[]>(this.TextBoxEmoEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.PlayTimeline],
        new Action<string[]>(this.PlayTimelineEvent)
      },
      {
        InkDefine.inkTagMap[InkDefine.InkTagType.PlayCamShow],
        new Action<string[]>(this.PlayCamShowEvent)
      }
    };
  }

  private void IDEvent(string[] obj)
  {
    this._dialogue.dialogueData.talkRoleName = obj[1];
    this._dialogue.m_DialogueUI.SetCharacterIDTag(obj);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<string[]>("DialogueChangeIDEvent", obj);
  }

  private void PlayBGMEvent(string[] arg2)
  {
    Singleton<AudioManager>.instance.StopLPF();
    Singleton<AudioManager>.instance.PlayFungusBGM(arg2[1].Trim());
  }

  private void SetIsState(string[] arg2) => this._dialogue.dialogueData.IsState = false;

  private void PlayAMBEvent(string[] arg2)
  {
    Singleton<AudioManager>.instance.StopAMB();
    Singleton<AudioManager>.instance.PlayAMB(arg2[1].Trim());
  }

  private void CoverWindowEvent(string[] arg2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("Mask_InvertMask", false);
  }

  private void OpenQuest(string[] arg2)
  {
    AddQuestPoolRequest questPoolRequest = new AddQuestPoolRequest();
    questPoolRequest.QuestPoolID = int.Parse(arg2[1]);
    NetworkManager.SendProtoMessage((IMessage) questPoolRequest);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("Dialogue_Tag_RequestOpenQuest", questPoolRequest.QuestPoolID);
  }

  private void QuestTagUpdate(string[] arg2)
  {
    int key = int.Parse(arg2[1]);
    TagHandle.ChangeTag(Singleton<ExcelDataLoader>.GetInstance().Get<QuestTagSht>(key).QuestTag, int.Parse(arg2[2]), ActionTag.UpdateSynchronizeTag);
  }

  private void DispatchClickChoiceEvent(string[] arg2)
  {
    QuestEvent.DispatchClickChoiceEvent(this._dialogue.dialogueData.currentFungusSht.ID, int.Parse(arg2[1]));
  }

  private void ChangeChoiceIconEvent(string[] arg2)
  {
    int[] numArray = new int[arg2.Length - 1];
    for (int index = 1; index < arg2.Length; ++index)
      numArray[index - 1] = int.Parse(arg2[index]);
  }

  private void ZoomNpcFeatureEvent(string[] arg2)
  {
  }

  private void CameraMoveEvent(string[] arg2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("DialogueCameraMoveEvent", false);
  }

  private void CameraLookAtEvent(string[] arg2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, string>("CameraLookTarget", int.Parse(arg2[1]), arg2[2]);
  }

  private void MakeChoice(string[] arg2)
  {
    int num = int.Parse(arg2[1]);
    if (!(this._dialogue is NpcDialogue dialogue))
      return;
    dialogue.needMakeChoiceIndex = num;
  }

  private void HideUI(string[] arg2) => this._dialogue.m_DialogueUI.SetUIActive(false);

  private void ShowUI(string[] arg2) => this._dialogue.m_DialogueUI.SetUIActive(true);

  private void AnimState(string[] arg2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<string[]>("DialogueChangeAnimStateEvent", string.Join(":", RuntimeHelpers.GetSubArray<string>(arg2, Range.StartAt((1)))).Split("|", StringSplitOptions.None));
  }

  private void StopBGMEvent(string[] arg2)
  {
    Singleton<AudioManager>.instance.StopBGM();
    Singleton<AudioManager>.instance.PauseInkBGM();
  }

  private void StopAMBEvent(string[] arg2) => Singleton<AudioManager>.instance.StopAMB();

  private void PlayComicEvent(string[] arg2)
  {
    LogManager.LogError($"[对话系统] 废弃的Tag命令:PlayComic, 节点:{this._dialogue.dialogueData.kNotName}>>>>>>>>>>>>>");
  }

  private void ReNameEvent(string[] arg2)
  {
    this._dialogue.m_DialogueUI.gameObject.UICustomActive(false);
    GameEntry.Lua.SetLayerParentActive(LayerType.TopBar, true);
    // ISSUE: method pointer
    GlobalEvent.DispatchEvent("OpenRenameUI", (object) true, (object) new Action(() =>
    {
      if (this._dialogue != null && ((UnityEngine.Object) this._dialogue.m_DialogueUI != (UnityEngine.Object) null))
      {
        this._dialogue.m_DialogueUI.gameObject.UICustomActive(true);
        this._dialogue.m_DialogueUI.TextHandle.Resume();
      }
      if (this._dialogue != null && this._dialogue.dialogueData.isPlaying)
        GameEntry.Lua.SetLayerParentActive(LayerType.TopBar, false);
      Singleton<AudioManager>.instance.DialogueAudioResume();
    }));
    Timing.CallDelayed(0.2f, (Action) (() =>
    {
      Singleton<AudioManager>.instance.DialogueAudioPause();
      this._dialogue.m_DialogueUI.TextHandle.Pause();
    }));
  }

  private void SetVoiceEvent(string[] arg2) => this._dialogue.SetVoice(int.Parse(arg2[1]));

  private void PosLAnimEvent(string[] arg2)
  {
    string str = arg2[1].Trim();
    if (str.Contains("In"))
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_PlayLeftInAnimation", int.Parse(str.Replace("In", "")));
    }
    else
    {
      if (!str.Contains("Out"))
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_PlayLeftOutAnimation", int.Parse(str.Replace("Out", "")));
    }
  }

  private void PosMAnimEvent(string[] arg2)
  {
    string str = arg2[1].Trim();
    if (str.Contains("In"))
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_PlayMiddleInAnimation", int.Parse(str.Replace("In", "")));
    }
    else
    {
      if (!str.Contains("Out"))
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_PlayMiddleOutAnimation", int.Parse(str.Replace("Out", "")));
    }
  }

  private void PosRAnimEvent(string[] arg2)
  {
    string str = arg2[1].Trim();
    if (str.Contains("In"))
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_PlayRightInAnimation", int.Parse(str.Replace("In", "")));
    }
    else
    {
      if (!str.Contains("Out"))
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_PlayRightOutAnimation", int.Parse(str.Replace("Out", "")));
    }
  }

  private void PosL2AnimEvent(string[] arg2)
  {
    string str = arg2[1].Trim();
    if (str.Contains("In"))
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_PlayLeft2InAnimation", int.Parse(str.Replace("In", "")));
    }
    else
    {
      if (!str.Contains("Out"))
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_PlayLeft2OutAnimation", int.Parse(str.Replace("Out", "")));
    }
  }

  private void PosM2AnimEvent(string[] arg2)
  {
    string str = arg2[1].Trim();
    if (str.Contains("In"))
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_PlayMiddle2InAnimation", int.Parse(str.Replace("In", "")));
    }
    else
    {
      if (!str.Contains("Out"))
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_PlayMiddle2OutAnimation", int.Parse(str.Replace("Out", "")));
    }
  }

  private void PosR2AnimEvent(string[] arg2)
  {
    string str = arg2[1].Trim();
    if (str.Contains("In"))
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_PlayRight2InAnimation", int.Parse(str.Replace("In", "")));
    }
    else
    {
      if (!str.Contains("Out"))
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_PlayRight2OutAnimation", int.Parse(str.Replace("Out", "")));
    }
  }

  private void BGAnimEvent(string[] arg2)
  {
    for (int index = 1; index < arg2.Length; ++index)
    {
      string str = arg2[index].Trim();
      if (str.Contains("In"))
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_SetBGInTweenAnimation", int.Parse(str.Replace("In", "")));
      else if (str.Contains("Out"))
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_SetBGOutTweenAnimation", int.Parse(str.Replace("Out", "")));
    }
  }

  private void ShowBGEvent(string[] arg2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_ChangeBG", int.Parse(arg2[1].Trim()));
  }

  private void ShowPosLBGEvent(string[] arg2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_ShowPosLBG", int.Parse(arg2[1].Trim()));
  }

  private void ShowPosMBGEvent(string[] arg2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_ShowPosMBG", int.Parse(arg2[1].Trim()));
  }

  private void ShowPosRBGEvent(string[] arg2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_ShowPosRBG", int.Parse(arg2[1].Trim()));
  }

  private void ShowPosL2BGEvent(string[] arg2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_ShowPosL2BG", int.Parse(arg2[1].Trim()));
  }

  private void ShowPosM2BGEvent(string[] arg2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_ShowPosM2BG", int.Parse(arg2[1].Trim()));
  }

  private void ShowPosR2BGEvent(string[] arg2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("COMIC_ShowPosR2BG", int.Parse(arg2[1].Trim()));
  }

  private void PlayCameraAnimation(string[] arg2) => arg2[1].Trim();

  private void ModelOffsetEvent(string[] arg2)
  {
    string str1;
    if (!MonoSingleton<DialogueManager>.Instance.GetVariableState(arg2[1].Trim(), out str1))
      return;
    string str2 = arg2[2].Trim();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<string, string>("COMIC_SetModelOffset", str1, str2);
  }

  private void BGOffsetEvent(string[] arg2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<string>("COMIC_SetBGOffset", arg2[1].Trim());
  }

  private void RemoteEvent(string[] arg2)
  {
    string str;
    if (!MonoSingleton<DialogueManager>.Instance.GetVariableState(arg2[1].Trim(), out str))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<string, bool>("COMIC_Remote", str, true);
  }

  private void ExitRemoteEvent(string[] arg2)
  {
    string str;
    if (!MonoSingleton<DialogueManager>.Instance.GetVariableState(arg2[1].Trim(), out str))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<string, bool>("COMIC_Remote", str, false);
  }

  private void StartEffectEvent(string[] arg2) => Opsive.Shared.Events.EventHandler.ExecuteEvent("COMIC_StartEffect");

  private void EndEffectEvent(string[] arg2) => Opsive.Shared.Events.EventHandler.ExecuteEvent("COMIC_EndEffect");

  private void SetGuideHeadIcon(string[] arg2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("Mask_ChangeGuideHeadIcon", int.Parse(arg2[1].Trim()));
  }

  private void SetNextText(string[] arg2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("Mask_ChangeNextText", int.Parse(arg2[1].Trim()));
  }

  private void BGVector4(string[] arg2)
  {
    if (arg2.Length > 5)
    {
      string[] strArray1 = string.Join(":", arg2).Split("=", StringSplitOptions.None);
      string[] strArray2 = strArray1[0].Split(":", StringSplitOptions.None);
      Vector4 vector4 = new Vector4(float.Parse(strArray2[1]), float.Parse(strArray2[2]), float.Parse(strArray2[3]), float.Parse(strArray2[4]));
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Vector4, float>("COMIC_BGVector4", vector4, 0.0f);
      string[] strArray3 = strArray1[1].Split(":", StringSplitOptions.None);
      vector4 = new Vector4(float.Parse(strArray3[0]), float.Parse(strArray3[1]), float.Parse(strArray3[2]), float.Parse(strArray3[3]));
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Vector4, float>("COMIC_BGVector4", vector4, 3f);
    }
    else
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Vector4, float>("COMIC_BGVector4", new Vector4(float.Parse(arg2[1]), float.Parse(arg2[2]), float.Parse(arg2[3]), float.Parse(arg2[4])), 3f);
  }

  private void BGRotate(string[] arg2)
  {
    string str = string.Join(":", arg2);
    if (str.Contains("-"))
    {
      string[] strArray = str.Split("-", StringSplitOptions.None);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, float>("COMIC_BGRotate", int.Parse(strArray[0].Split(":", StringSplitOptions.None)[1]), 0.0f);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, float>("COMIC_BGRotate", int.Parse(strArray[1].Split(":", StringSplitOptions.None)[0]), 3f);
    }
    else
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, float>("COMIC_BGRotate", int.Parse(arg2[1]), 3f);
  }

  private void EnterAsideEvent(string[] arg2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("EnterAside", true);
  }

  private void ExitAsideEvent(string[] arg2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("EnterAside", false);
  }

  private void FocusNodeEvent(string[] arg2)
  {
    if (!(this._dialogue.m_DialogueUI is DialogueMapUI mDialogueUi))
      return;
    string tagKey = arg2[0].Trim();
    mDialogueUi.SetFocusNode(tagKey, arg2);
  }

  private void FocusDroneEvent(string[] arg2)
  {
    if (!(this._dialogue.m_DialogueUI is DialogueMapUI mDialogueUi))
      return;
    mDialogueUi.SetFocusDrone();
  }

  private void PhoneDialogueEvent(string[] arg2)
  {
    if (!(this._dialogue.m_DialogueUI is DialogueMapUI mDialogueUi))
      return;
    mDialogueUi.SetPhoneDialogue();
  }

  private void NodeDialogueEvent(string[] arg2)
  {
    if (!(this._dialogue.m_DialogueUI is DialogueMapUI mDialogueUi))
      return;
    string tagKey = arg2[0].Trim();
    mDialogueUi.SetNodeDialogue(tagKey, arg2);
  }

  private void DroneDialogueEvent(string[] arg2)
  {
    if (!(this._dialogue.m_DialogueUI is DialogueMapUI mDialogueUi))
      return;
    string tagKey = arg2[0].Trim();
    mDialogueUi.SetDroneDialogue(tagKey, arg2);
  }

  private void DroneMoveToNodeEvent(string[] arg2)
  {
    this._dialogue.m_DialogueUI.SetDroneMoveTo(arg2[0].Trim(), arg2);
  }

  private void DroneAppearEvent(string[] arg2)
  {
    if (!(this._dialogue.m_DialogueUI is DialogueMapUI mDialogueUi))
      return;
    string tagKey = arg2[0].Trim();
    mDialogueUi.SetDroneAppear(tagKey, arg2);
  }

  private void DroneLeaveEvent(string[] arg2)
  {
    if (!(this._dialogue.m_DialogueUI is DialogueMapUI mDialogueUi))
      return;
    mDialogueUi.SetDroneLeave();
  }

  private void TextBoxEmoEvent(string[] arg2)
  {
    if (!(this._dialogue.m_DialogueUI is DialogueMapUI mDialogueUi))
      return;
    string tagKey = arg2[0].Trim();
    mDialogueUi.SetTextEmo(tagKey, arg2);
  }

  private void PlayTimelineEvent(string[] arg2)
  {
    int result;
    if (!(this._dialogue.m_DialogueUI is DialogueUI_NPC mDialogueUi) || !(this._dialogue is NpcDialogue dialogue) || !int.TryParse(arg2[1].Trim(), out result))
      return;
    mDialogueUi.SetTimelineMode(true);
    dialogue.PlayTimeline(result);
  }

  private void PlayCamShowEvent(string[] arg2)
  {
    if (!(this._dialogue is NpcDialogue dialogue))
      return;
    dialogue.EnterCamShowMod();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("DialogueCameraMoveEvent", true);
  }
}
