// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureVerifyResources
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Manager;
using GameFramework.Event;
using GameFramework.Fsm;
using GameFramework.Procedure;
using GameFramework.Resource;
using System;
using UnityGameFramework.Runtime;

using ResourceVerifyFailureEventArgs = UnityGameFramework.Runtime.ResourceVerifyFailureEventArgs;
using ResourceVerifyStartEventArgs = UnityGameFramework.Runtime.ResourceVerifyStartEventArgs;
using ResourceVerifySuccessEventArgs = UnityGameFramework.Runtime.ResourceVerifySuccessEventArgs;

#nullable disable
namespace TPSFramework;

public class ProcedureVerifyResources : ProcedureBase
{
  private bool m_VerifyResourcesComplete;
  private int m_TotalCount;
  private int m_curCount;

  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnEnter(procedureOwner);
    this.m_TotalCount = 0;
    this.m_curCount = 0;
    GameEntry.Event.Subscribe(ResourceVerifyStartEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnResourceVerifyStart));
    GameEntry.Event.Subscribe(ResourceVerifySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnResourceVerifySuccess));
    GameEntry.Event.Subscribe(ResourceVerifyFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnResourceVerifyFailure));
    this.m_VerifyResourcesComplete = false;
    GameEntry.Resource.VerifyResources(new VerifyResourcesCompleteCallback(this.OnVerifyResourcesComplete));
  }

  protected override void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
  {
    base.OnLeave(procedureOwner, isShutdown);
    GameEntry.Event.Unsubscribe(ResourceVerifyStartEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnResourceVerifyStart));
    GameEntry.Event.Unsubscribe(ResourceVerifySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnResourceVerifySuccess));
    GameEntry.Event.Unsubscribe(ResourceVerifyFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnResourceVerifyFailure));
  }

  protected override void OnUpdate(
    IFsm<IProcedureManager> procedureOwner,
    float elapseSeconds,
    float realElapseSeconds)
  {
    base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
    if (!this.m_VerifyResourcesComplete)
      return;
    (this).ChangeState<ProcedureCheckResources>(procedureOwner);
  }

  private void OnVerifyResourcesComplete(bool result)
  {
    this.m_VerifyResourcesComplete = true;
    LoginSceneManager.Instance.HideProgressForm();
  }

  private void OnResourceVerifyStart(object sender, GameEventArgs e)
  {
    this.m_TotalCount = ((ResourceVerifyStartEventArgs) e).Count;
  }

  private void OnResourceVerifySuccess(object sender, GameEventArgs e)
  {
    ResourceVerifySuccessEventArgs successEventArgs = (ResourceVerifySuccessEventArgs) e;
    ++this.m_curCount;
    this.RefreshProgress(successEventArgs.Name + " success");
  }

  private void OnResourceVerifyFailure(object sender, GameEventArgs e)
  {
    ++this.m_curCount;
    this.RefreshProgress(((ResourceVerifyFailureEventArgs) e).Name + " failure");
  }

  private void RefreshProgress(string extraInfo)
  {
    LoginSceneManager.Instance.SetProgress((float) this.m_curCount / (float) this.m_TotalCount, $"校验文件中: {this.m_curCount}/{this.m_TotalCount}");
  }
}
