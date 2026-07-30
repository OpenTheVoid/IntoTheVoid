// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureInitResources
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Fsm;
using GameFramework.Procedure;
using GameFramework.Resource;

#nullable disable
namespace TPSFramework;

public class ProcedureInitResources : ProcedureBase
{
  private bool m_InitResourcesComplete;

  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnEnter(procedureOwner);
    this.m_InitResourcesComplete = false;
    GameEntry.Resource.InitResources(new InitResourcesCompleteCallback(this.OnInitResourcesComplete));
  }

  protected override void OnUpdate(
    IFsm<IProcedureManager> procedureOwner,
    float elapseSeconds,
    float realElapseSeconds)
  {
    base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
    if (!this.m_InitResourcesComplete)
      return;
    (this).ChangeState<ProcedureLaunch>(procedureOwner);
  }

  private void OnInitResourcesComplete() => this.m_InitResourcesComplete = true;
}
