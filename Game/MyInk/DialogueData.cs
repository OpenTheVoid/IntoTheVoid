// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Ink.Runtime;
using Opsive.Shared.Events;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using TPS.Spawner;
using TPSData;
using UnityEngine;

#nullable disable
namespace MyInk;

public class DialogueData
{
  public Story currentStory;
  public FungusSht currentFungusSht;
  public string kNotName;
  public bool isPlaying;
  public bool isAutoContinue;
  public int currentChoicesCount;
  public readonly List<DialogueHistoryInfo> historyInfoMap = new List<DialogueHistoryInfo>();
  public bool typing;
  public bool isVoiceIng;
  public bool IsState;
  public uint voiceID;
  public bool forceExit;
  public bool waitingForDelay;
  public bool isCameraShowing;
  public string talkRoleName;
  private const string platformVariable = "platform";

  public DialogueConfigSht ConfigSht { get; private set; }

  public string Name { get; private set; }

  public void Init(FungusSht fungusSht)
  {
    this.currentFungusSht = fungusSht;
    this.ConfigSht = MonoSingleton<DialogueManager>.Instance.GetDialogueTypeConfig(this.currentFungusSht.DialogueType);
    this.isAutoContinue = this.ConfigSht.AutoContinue;
    this.kNotName = DialogueData.GetKnotName(this.currentFungusSht);
    string textFullPath = AssetPathUtility.GetTextFullPath(this.currentFungusSht.Ink);
    this.isPlaying = true;
    CallBack<TextAsset> loadAssetSuccessCallbacks = new CallBack<TextAsset>(this.TextLoadCallBack);
    ResourceManager.LoadAsset<TextAsset>(textFullPath, loadAssetSuccessCallbacks);
  }

  private void TextLoadCallBack(TextAsset textAsset)
  {
    if (!this.isPlaying)
      return;
    this.currentStory = new Story(textAsset.text);
    if (this.currentStory.variablesState["platform"] != null)
      this.currentStory.variablesState["platform"] = LuaCSharpBridgeUtil.LuaGetPlatformIsPC() ? (object) "PC" : (object) "Mobile";
    this.Name = textAsset.name;
    MonoSingleton<DialogueManager>.Instance.dialogueVariables.StartListening(this.currentStory);
    ResourceManager.UnloadAsset((object) textAsset);
  }

  public bool CheckKnot() => this.currentStory.HasFunction(this.kNotName);

  public string Continue()
  {
    this.typing = true;
    return this.currentStory.Continue();
  }

  public void TypingFinish() => this.typing = false;

  public void CameraShowFinish() => this.isCameraShowing = false;

  public bool CanAutoContinue()
  {
    return this.isAutoContinue && !this.isVoiceIng && !this.typing && this.currentChoicesCount == 0 && !this.isCameraShowing;
  }

  public void StopVoice()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent("DialogueStopVoiceEvent");
    this.isVoiceIng = false;
  }

  private static string GetKnotName(FungusSht fungusSht)
  {
    string knotName = fungusSht.KnotName;
    if (fungusSht.RandomNum > 0)
    {
      int num = Random.Range(1, fungusSht.RandomNum + 1);
      knotName += num.ToString();
    }
    return knotName;
  }

  public void Exit()
  {
    this.isPlaying = false;
    Singleton<RORSpawnManager>.GetInstance().PlayEnemySpawnListenerStatus();
    MonoSingleton<DialogueManager>.Instance.dialogueVariables.StopListening(this.currentStory);
  }

  public void Clear()
  {
    this.currentStory = (Story) null;
    this.currentChoicesCount = 0;
    this.isVoiceIng = false;
    this.isCameraShowing = false;
    this.waitingForDelay = false;
    this.voiceID = 0U;
    this.IsState = false;
    this.forceExit = false;
    this.ConfigSht = (DialogueConfigSht) null;
  }
}
