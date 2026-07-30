// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureCheckVersion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Manager;
using GameFramework;
using GameFramework.Event;
using GameFramework.Fsm;
using GameFramework.Procedure;
using System;

using GameFramework.Resource;

using UnityEngine;
using UnityGameFramework.Runtime;

using Version = GameFramework.Version;

#nullable disable
namespace TPSFramework;

public class ProcedureCheckVersion : ProcedureBase
{
  private bool m_CheckVersionComplete;
  private bool m_NeedUpdateVersion;
  private VersionInfo m_VersionInfo;

  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnEnter(procedureOwner);
    this.m_CheckVersionComplete = false;
    this.m_NeedUpdateVersion = false;
    this.m_VersionInfo = (VersionInfo) null;
    GameEntry.Event.Subscribe(WebRequestSuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnWebRequestSuccess));
    GameEntry.Event.Subscribe(WebRequestFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnWebRequestFailure));
    LoginSceneManager.Instance.SetProgress(0.1f, "请求版本信息...");
    GameEntry.WebRequest.AddWebRequest (GameFramework.Utility.Text.Format<string>(GameEntry.BuiltinData.BuildInfo.CheckVersionUrl, this.GetPlatformPath()), (object) this);
  }

  protected override void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
  {
    GameEntry.Event.Unsubscribe(WebRequestSuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnWebRequestSuccess));
    GameEntry.Event.Unsubscribe(WebRequestFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnWebRequestFailure));
    base.OnLeave(procedureOwner, isShutdown);
  }

  protected override void OnUpdate(
    IFsm<IProcedureManager> procedureOwner,
    float elapseSeconds,
    float realElapseSeconds)
  {
    base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
    if (!this.m_CheckVersionComplete)
      return;
    if (this.m_NeedUpdateVersion)
    {
      procedureOwner.SetData<VarInt32>("VersionListLength", (VarInt32) this.m_VersionInfo.VersionListLength);
      procedureOwner.SetData<VarInt32>("VersionListHashCode", (VarInt32) this.m_VersionInfo.VersionListHashCode);
      procedureOwner.SetData<VarInt32>("VersionListCompressedLength", (VarInt32) this.m_VersionInfo.VersionListCompressedLength);
      procedureOwner.SetData<VarInt32>("VersionListCompressedHashCode", (VarInt32) this.m_VersionInfo.VersionListCompressedHashCode);
      (this).ChangeState<ProcedureUpdateVersion>(procedureOwner);
    }
    else
      (this).ChangeState<ProcedureCheckResources>(procedureOwner);
  }

  private void GotoUpdateApp(object userData)
  {
    string windowsAppUrl = GameEntry.BuiltinData.BuildInfo.WindowsAppUrl;
    if (string.IsNullOrEmpty(windowsAppUrl))
      return;
    Application.OpenURL(windowsAppUrl);
  }

  private void OnWebRequestSuccess(object sender, GameEventArgs e)
  {
    WebRequestSuccessEventArgs successEventArgs = (WebRequestSuccessEventArgs) e;
    if (successEventArgs.UserData != this)
      return;
    this.m_VersionInfo = GameFramework.Utility.Json.ToObject<VersionInfo>(Utility.Converter.GetString(successEventArgs.GetWebResponseBytes()));
    if (this.m_VersionInfo == null)
    {
      LoginSceneManager.Instance.ShowErrorDialog(true, "Parse VersionInfo failure.");
      Log.Error("Parse VersionInfo failure.");
    }
    else
    {
      LoginSceneManager.Instance.SetProgress(0.9f, $"Latest game version is '{this.m_VersionInfo.LatestGameVersion} ({this.m_VersionInfo.InternalGameVersion})', local game version is '{Version.GameVersion} ({Version.InternalGameVersion})'.");
      if (this.m_VersionInfo.ForceUpdateGame)
      {
        Debug.Log((object) "强制更新游戏");
        this.GotoUpdateApp((object) null);
        UnityGameFramework.Runtime.GameEntry.Shutdown(ShutdownType.Quit);
      }
      else
      {
        GameEntry.Resource.UpdatePrefixUri = Utility.Path.GetRegularPath(this.m_VersionInfo.UpdatePrefixUri);
        this.m_CheckVersionComplete = true;
        this.m_NeedUpdateVersion = GameEntry.Resource.CheckVersionList(this.m_VersionInfo.InternalResourceVersion) == (CheckVersionListResult)1;
      }
    }
  }

  private void OnWebRequestFailure(object sender, GameEventArgs e)
  {
    WebRequestFailureEventArgs failureEventArgs = (WebRequestFailureEventArgs) e;
    if (failureEventArgs.UserData != this)
      return;
    LoginSceneManager.Instance.ShowErrorDialog(false, $"Check version failure, error message is '{failureEventArgs.ErrorMessage}'.");
  }

  private string GetPlatformPath()
  {
    switch (Application.platform)
    {
      case RuntimePlatform.OSXEditor:
      case RuntimePlatform.OSXPlayer:
        return "MacOS";
      case RuntimePlatform.WindowsPlayer:
      case RuntimePlatform.WindowsEditor:
        return "Windows";
      case RuntimePlatform.IPhonePlayer:
        return "IOS";
      case RuntimePlatform.Android:
        return "Android";
      default:
        throw new NotSupportedException (GameFramework.Utility.Text.Format<RuntimePlatform>("Platform '{0}' is not supported.", Application.platform));
    }
  }
}
