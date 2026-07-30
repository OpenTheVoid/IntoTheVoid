// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;
using UnityEngine;

#nullable disable
namespace MyInk;

public class DialogueManager : MonoSingleton<DialogueManager>
{
  public DialogueVariables dialogueVariables;
  private Dictionary<DialogueType, List<DialogueBase>> _DialogueMap;
  private Dictionary<DialogueType, Queue<DialogueManager.DialogueEnterQueueData>> _ReadyDialogueMap;
  private Dictionary<DialogueType, DialogueConfigSht> _DialogueConfigShtList;
  private const string Path = "Assets/ABResources/Data/Json/Dialogue/load_Globals.json";
  private bool _Dirty;
  private CoroutineHandle _Timer;
  private HashSet<string> audioBanks;

  protected override void Init()
  {
    base.Init();
    this._DialogueMap = new Dictionary<DialogueType, List<DialogueBase>>();
    this._ReadyDialogueMap = new Dictionary<DialogueType, Queue<DialogueManager.DialogueEnterQueueData>>();
    this.audioBanks = new HashSet<string>();
    this._DialogueConfigShtList = new Dictionary<DialogueType, DialogueConfigSht>();
    List<DialogueConfigSht> list = Singleton<ExcelDataLoader>.GetInstance().GetList<DialogueConfigSht>();
    for (int index = 0; index < list.Count; ++index)
      this._DialogueConfigShtList[list[index].DialogueType] = list[index];
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
    ResourceManager.LoadAsset<TextAsset>("Assets/ABResources/Data/Json/Dialogue/load_Globals.json", new CallBack<TextAsset>(this.ReLoadTextCallBack));
  }

  protected override void OnDestroy()
  {
    base.OnDestroy();
    if (this.dialogueVariables != null)
      this.dialogueVariables.SaveVariables();
    Timing.KillCoroutines(this._Timer);
  }

  protected override void Update()
  {
    if (!this._Dirty)
      return;
    this._Dirty = false;
    this._Timer = Timing.CallDelayed(5f, new Action(this.Unload));
    this.TryOpenQueueDialogue();
  }

  private void ReLoadTextCallBack(TextAsset textAsset)
  {
    this.dialogueVariables = new DialogueVariables(textAsset);
    ResourceManager.UnloadAsset((object) textAsset);
  }

  public void EnterDialogue(int fungusID, Action callBack = null, params object[] userData)
  {
    this.EnterDialogue(Singleton<ExcelDataLoader>.instance.Get<FungusSht>(fungusID), callBack, userData);
  }

  public void EnterDialogue(FungusSht fungusSht, Action callBack = null, params object[] userData)
  {
    DialogueBase dialogueBase;
    if (fungusSht == null || !this.TryCreateDialogue(fungusSht, out dialogueBase, callBack, userData))
      return;
    this.InternalEnterDialogue(fungusSht, dialogueBase, callBack, userData);
  }

  public void EnterNpcBubbleDialogue(
    FungusSht fungusSht,
    Action callBack = null,
    params object[] userData)
  {
    DialogueBase dialogueByType = MonoSingleton<DialogueManager>.Instance.GetDialogueByType(fungusSht.DialogueType);
    this.InternalEnterDialogue(fungusSht, dialogueByType, callBack, userData);
  }

  private void InternalEnterDialogue(
    FungusSht fungusSht,
    DialogueBase dialogueBase,
    Action callBack = null,
    params object[] userData)
  {
    this.OnEnterDialogBefore(fungusSht);
    dialogueBase.EnterDialogue(fungusSht, callBack, userData);
    this.OnEnterDialogAfter();
  }

  public void ExitDialogue(DialogueType type)
  {
    List<DialogueBase> dialogueBaseList;
    if (!this._DialogueMap.TryGetValue(type, out dialogueBaseList))
      return;
    for (int index = dialogueBaseList.Count - 1; index >= 0; --index)
      dialogueBaseList[index].Exit();
  }

  public void ForceSkipAllDialogue()
  {
    foreach (KeyValuePair<DialogueType, List<DialogueBase>> dialogue in this._DialogueMap)
    {
      for (int index = dialogue.Value.Count - 1; index >= 0; --index)
        dialogue.Value[index].ForceExit();
    }
    this._Dirty = false;
    this._DialogueMap.Clear();
    this._ReadyDialogueMap.Clear();
  }

  public void RemoveDialogue(DialogueBase dialogue)
  {
    List<DialogueBase> dialogueBaseList;
    if (this._DialogueMap.TryGetValue(dialogue.dialogueData.currentFungusSht.DialogueType, out dialogueBaseList))
    {
      dialogueBaseList.Remove(dialogue);
      this._Dirty = true;
    }
    Timing.CallDelayed(2f, new Action((dialogue).Release));
  }

  private bool TryCreateDialogue(
    FungusSht fungusSht,
    out DialogueBase dialogueBase,
    Action callBack = null,
    params object[] userData)
  {
    dialogueBase = (DialogueBase) null;
    if (this._DialogueConfigShtList == null)
      Debug.LogError((object) "[分支对话测试] DialogueConfigShtList为Null>>>>>>>>>>>>>>>>>>>>>>");
    DialogueConfigSht dialogueConfigSht = this._DialogueConfigShtList[fungusSht.DialogueType];
    if (dialogueConfigSht == null)
      Debug.LogError((object) "[分支对话测试] configSht为Null>>>>>>>>>>>>>>>>>>>>>>");
    foreach (DialogueType fearDialogueType in dialogueConfigSht.FearDialogueTypes)
    {
      if (this.GetIsPlaying(fearDialogueType))
      {
        DialogueBaseHelper.DispatchEndEvent(fungusSht);
        return false;
      }
    }
    bool flag = false;
    List<DialogueBase> dialogueBaseList;
    if (MonoSingleton<DialogueManager>.Instance._DialogueMap.TryGetValue(fungusSht.DialogueType, out dialogueBaseList))
    {
      if (dialogueBaseList == null)
        Debug.LogError((object) "[分支对话测试] dialogueBases为Null>>>>>>>>>>>>>>>>>>>>>>");
      for (int index = dialogueBaseList.Count - 1; index >= 0; --index)
      {
        if (dialogueBaseList[index] == null)
          Debug.LogError((object) $"[分支对话测试] dialogueBases[{index}]为Null>>>>>>>>>>>>>>>>>>>>>>");
        if (dialogueBaseList[index].dialogueData == null)
          Debug.LogError((object) $"[分支对话测试] dialogueBases[{index}].dialogueData 为Null>>>>>>>>>>>>>>>>>>>>>>");
        if (dialogueBaseList[index].dialogueData.currentFungusSht == null)
          Debug.LogError((object) $"[分支对话测试] dialogueBases[{index}].dialogueData.currentFungusSht 为Null>>>>>>>>>>>>>>>>>>>>>>");
        if (fungusSht.ID == dialogueBaseList[index].dialogueData.currentFungusSht.ID)
          return false;
        if (fungusSht.Priority >= dialogueBaseList[index].dialogueData.currentFungusSht.Priority)
        {
          dialogueBaseList[index].Exit();
          flag = true;
        }
        else
        {
          DialogueBaseHelper.DispatchEndEvent(fungusSht);
          return false;
        }
      }
    }
    foreach (DialogueType breakDialogueType in dialogueConfigSht.BreakDialogueTypes)
    {
      if (this.GetIsPlaying(breakDialogueType))
      {
        MonoSingleton<DialogueManager>.Instance.ExitDialogue(breakDialogueType);
        flag = true;
      }
    }
    if (flag)
    {
      this.Enqueue(new DialogueManager.DialogueEnterQueueData(fungusSht, callBack, userData));
      return false;
    }
    dialogueBase = MonoSingleton<DialogueManager>.Instance.GetDialogueByType(fungusSht.DialogueType);
    return true;
  }

  private void TryOpenQueueDialogue()
  {
    foreach (KeyValuePair<DialogueType, Queue<DialogueManager.DialogueEnterQueueData>> readyDialogue in this._ReadyDialogueMap)
    {
      DialogueManager.DialogueEnterQueueData dialogueEnterQueueData;
      if (readyDialogue.Value.TryDequeue(out dialogueEnterQueueData))
      {
        DialogueConfigSht dialogueConfigSht = this._DialogueConfigShtList[dialogueEnterQueueData.fungusSht.DialogueType];
        foreach (DialogueType fearDialogueType in dialogueConfigSht.FearDialogueTypes)
        {
          if (this.GetIsPlaying(fearDialogueType))
            return;
        }
        if (this.GetIsPlaying(dialogueEnterQueueData.fungusSht.DialogueType))
          break;
        foreach (DialogueType breakDialogueType in dialogueConfigSht.BreakDialogueTypes)
        {
          if (this.GetIsPlaying(breakDialogueType))
            return;
        }
        DialogueBase dialogueByType = MonoSingleton<DialogueManager>.Instance.GetDialogueByType(dialogueEnterQueueData.fungusSht.DialogueType);
        this.InternalEnterDialogue(dialogueEnterQueueData.fungusSht, dialogueByType, dialogueEnterQueueData.CallBack, dialogueEnterQueueData.userData);
      }
    }
  }

  private DialogueBase GetDialogueByType(DialogueType dialogueType)
  {
    DialogueBase dialogue = DialogueBaseHelper.GetDialogue(dialogueType);
    List<DialogueBase> dialogueBaseList;
    if (!this._DialogueMap.TryGetValue(dialogueType, out dialogueBaseList))
    {
      dialogueBaseList = new List<DialogueBase>();
      this._DialogueMap.Add(dialogueType, dialogueBaseList);
    }
    dialogueBaseList.Add(dialogue);
    return dialogue;
  }

  private void Enqueue(DialogueManager.DialogueEnterQueueData data)
  {
    Queue<DialogueManager.DialogueEnterQueueData> dialogueEnterQueueDataQueue;
    if (!this._ReadyDialogueMap.TryGetValue(data.fungusSht.DialogueType, out dialogueEnterQueueDataQueue))
    {
      dialogueEnterQueueDataQueue = new Queue<DialogueManager.DialogueEnterQueueData>();
      this._ReadyDialogueMap.Add(data.fungusSht.DialogueType, dialogueEnterQueueDataQueue);
    }
    dialogueEnterQueueDataQueue.Enqueue(data);
  }

  public bool GetIsPlaying(DialogueType type)
  {
    List<DialogueBase> dialogueBaseList;
    // ISSUE: explicit non-virtual call
    return this._DialogueMap.TryGetValue(type, out dialogueBaseList) && dialogueBaseList is { Count: > 0 };
  }

  public bool GetIsPlaying()
  {
    foreach (KeyValuePair<DialogueType, List<DialogueBase>> dialogue in this._DialogueMap)
    {
      List<DialogueBase> dialogueBaseList = dialogue.Value;
      // ISSUE: explicit non-virtual call
      if ((dialogueBaseList != null ? ((dialogueBaseList.Count) > 0 ? 1 : 0) : 0) != 0)
        return true;
    }
    return false;
  }

  public DialogueConfigSht GetDialogueTypeConfig(DialogueType type)
  {
    return this._DialogueConfigShtList[type];
  }

  public bool GetVariableState(string variableName, out string value)
  {
    Ink.Runtime.Object @object = (Ink.Runtime.Object) null;
    value = "";
    if (!this.dialogueVariables.variables.TryGetValue(variableName, out @object))
    {
      LogManager.LogError($"@对话系统, Ink配置错误, global.ink找不到变量:{variableName},检查标签配置>>>>>>>>>>>>>>>>>>>>");
      return false;
    }
    value = @object.ToString();
    return true;
  }

  private void OnEnterDialogBefore(FungusSht fungusSht)
  {
    this.Load(fungusSht);
    if (LuaCSharpBridgeUtil.GetLevelID() != 43400001)
      return;
    RoomBase activeRoom = Singleton<MapManager>.instance.activeRoom;
    if (activeRoom == null || activeRoom.roomSht == null)
      return;
    Singleton<MapManager>.instance.PlayerAmbientMusic(activeRoom.roomSht);
    Singleton<MapManager>.instance.SetBaseRTPC(activeRoom.roomSht);
    int peaceSoundsIndex = Singleton<MapManager>.GetInstance().m_PeaceSoundsIndex;
    Singleton<MapManager>.GetInstance().PlayerMusic(activeRoom.roomSht.PeaceSounds, peaceSoundsIndex);
  }

  private void OnEnterDialogAfter()
  {
  }

  private void Load(FungusSht fungusSht)
  {
    if (fungusSht.Ink == 0)
      return;
    this.audioBanks.Add($"Fungus_{fungusSht.Ink}");
  }

  private void Unload() => this.GetIsPlaying();

  private struct DialogueEnterQueueData(FungusSht sht, Action action = null, params object[] data)
  {
    public readonly FungusSht fungusSht = sht;
    public readonly Action CallBack = action;
    public readonly object[] userData = data;
  }
}
