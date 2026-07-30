// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureUpdateVersion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Manager;
using GameFramework.Fsm;
using GameFramework.Procedure;
using GameFramework.Resource;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPSFramework;

public class ProcedureUpdateVersion : ProcedureBase
{
  private bool m_UpdateVersionComplete;
  private UpdateVersionListCallbacks m_UpdateVersionListCallbacks;

  protected override void OnInit(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnInit(procedureOwner);
    this.m_UpdateVersionListCallbacks = new UpdateVersionListCallbacks(new UpdateVersionListSuccessCallback(this.OnUpdateVersionListSuccess), new UpdateVersionListFailureCallback(this.OnUpdateVersionListFailure));
  }

  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnEnter(procedureOwner);
    this.m_UpdateVersionComplete = false;
    GameEntry.Resource.UpdateVersionList((int) procedureOwner.GetData<VarInt32>("VersionListLength"), (int) procedureOwner.GetData<VarInt32>("VersionListHashCode"), (int) procedureOwner.GetData<VarInt32>("VersionListCompressedLength"), (int) procedureOwner.GetData<VarInt32>("VersionListCompressedHashCode"), this.m_UpdateVersionListCallbacks);
    procedureOwner.RemoveData("VersionListLength");
    procedureOwner.RemoveData("VersionListHashCode");
    procedureOwner.RemoveData("VersionListCompressedLength");
    procedureOwner.RemoveData("VersionListCompressedHashCode");
    LoginSceneManager.Instance.SetProgress(0.3f, "更新版本信息...");
  }

  protected override void OnUpdate(
    IFsm<IProcedureManager> procedureOwner,
    float elapseSeconds,
    float realElapseSeconds)
  {
    base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
    if (!this.m_UpdateVersionComplete)
      return;
    (this).ChangeState<ProcedureVerifyResources>(procedureOwner);
  }

  private void OnUpdateVersionListSuccess(string downloadPath, string downloadUri)
  {
    this.m_UpdateVersionComplete = true;
    LoginSceneManager.Instance.SetProgress(0.9f, "更新版本信息成功...");
  }

  private void OnUpdateVersionListFailure(string downloadUri, string errorMessage)
  {
    LoginSceneManager.Instance.SetProgress(0.9f, "更新版本信息失败...");
  }
}
