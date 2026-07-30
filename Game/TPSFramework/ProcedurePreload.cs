// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedurePreload
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Fsm;
using GameFramework.Procedure;
using System;
using System.Collections.Generic;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPSFramework;

public class ProcedurePreload : ProcedureBase
{
  public static readonly string[] DataTableNames = new string[11]
  {
    "Aircraft",
    "Armor",
    "Asteroid",
    "Entity",
    "Music",
    "Scene",
    "Sound",
    "Thruster",
    "UIForm",
    "UISound",
    "Weapon"
  };
  private Dictionary<string, bool> m_LoadedFlag = new Dictionary<string, bool>();

  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnEnter(procedureOwner);
    GameEntry.Event.Subscribe(LoadConfigSuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadConfigSuccess));
    GameEntry.Event.Subscribe(LoadConfigFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadConfigFailure));
    GameEntry.Event.Subscribe(LoadDataTableSuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadDataTableSuccess));
    GameEntry.Event.Subscribe(LoadDataTableFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadDataTableFailure));
    GameEntry.Event.Subscribe(LoadDictionarySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadDictionarySuccess));
    GameEntry.Event.Subscribe(LoadDictionaryFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadDictionaryFailure));
    this.m_LoadedFlag.Clear();
  }

  protected override void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
  {
    GameEntry.Event.Unsubscribe(LoadConfigSuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadConfigSuccess));
    GameEntry.Event.Unsubscribe(LoadConfigFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadConfigFailure));
    GameEntry.Event.Unsubscribe(LoadDataTableSuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadDataTableSuccess));
    GameEntry.Event.Unsubscribe(LoadDataTableFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadDataTableFailure));
    GameEntry.Event.Unsubscribe(LoadDictionarySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadDictionarySuccess));
    GameEntry.Event.Unsubscribe(LoadDictionaryFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadDictionaryFailure));
    base.OnLeave(procedureOwner, isShutdown);
  }

  protected override void OnUpdate(
    IFsm<IProcedureManager> procedureOwner,
    float elapseSeconds,
    float realElapseSeconds)
  {
    base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
    procedureOwner.SetData<VarInt32>("NextSceneId", (VarInt32) GameEntry.Config.GetInt("Scene.LaunchScene"));
    (this).ChangeState<ProcedureChangeScene>(procedureOwner);
  }

  private void LoadFont(string fontName)
  {
    this.m_LoadedFlag.Add (GameFramework.Utility.Text.Format<string>("Font.{0}", fontName), false);
  }

  private void OnLoadConfigSuccess(object sender, GameEventArgs e)
  {
    LoadConfigSuccessEventArgs successEventArgs = (LoadConfigSuccessEventArgs) e;
    if (successEventArgs.UserData != this)
      return;
    this.m_LoadedFlag[successEventArgs.ConfigAssetName] = true;
  }

  private void OnLoadConfigFailure(object sender, GameEventArgs e)
  {
    LoadConfigFailureEventArgs failureEventArgs = (LoadConfigFailureEventArgs) e;
    if (failureEventArgs.UserData != this)
      return;
    Log.Error<string, string, string>("Can not load config '{0}' from '{1}' with error message '{2}'.", failureEventArgs.ConfigAssetName, failureEventArgs.ConfigAssetName, failureEventArgs.ErrorMessage);
  }

  private void OnLoadDataTableSuccess(object sender, GameEventArgs e)
  {
    LoadDataTableSuccessEventArgs successEventArgs = (LoadDataTableSuccessEventArgs) e;
    if (successEventArgs.UserData != this)
      return;
    this.m_LoadedFlag[successEventArgs.DataTableAssetName] = true;
  }

  private void OnLoadDataTableFailure(object sender, GameEventArgs e)
  {
    LoadDataTableFailureEventArgs failureEventArgs = (LoadDataTableFailureEventArgs) e;
    if (failureEventArgs.UserData != this)
      return;
    Log.Error<string, string, string>("Can not load data table '{0}' from '{1}' with error message '{2}'.", failureEventArgs.DataTableAssetName, failureEventArgs.DataTableAssetName, failureEventArgs.ErrorMessage);
  }

  private void OnLoadDictionarySuccess(object sender, GameEventArgs e)
  {
    LoadDictionarySuccessEventArgs successEventArgs = (LoadDictionarySuccessEventArgs) e;
    if (successEventArgs.UserData != this)
      return;
    this.m_LoadedFlag[successEventArgs.DictionaryAssetName] = true;
  }

  private void OnLoadDictionaryFailure(object sender, GameEventArgs e)
  {
    LoadDictionaryFailureEventArgs failureEventArgs = (LoadDictionaryFailureEventArgs) e;
    if (failureEventArgs.UserData != this)
      return;
    Log.Error<string, string, string>("Can not load dictionary '{0}' from '{1}' with error message '{2}'.", failureEventArgs.DictionaryAssetName, failureEventArgs.DictionaryAssetName, failureEventArgs.ErrorMessage);
  }
}
