// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureSplash
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Fsm;
using GameFramework.Procedure;
using GameFramework.Resource;

#nullable disable
namespace TPSFramework;

public class ProcedureSplash : ProcedureBase
{
  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    this.InitRes(procedureOwner);
  }

  protected override void OnUpdate(
    IFsm<IProcedureManager> procedureOwner,
    float elapseSeconds,
    float realElapseSeconds)
  {
    base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
  }

  private void InitRes(IFsm<IProcedureManager> procedureOwner)
  {
    if (!GameEntry.Base.EditorResourceMode)
      return;
    (this).ChangeState<ProcedureLaunch>(procedureOwner);
  }

  private void GameFrameResInit(IFsm<IProcedureManager> procedureOwner)
  {
    if (GameEntry.Resource.ResourceMode == (ResourceMode)1)
    {
      (this).ChangeState<ProcedureInitResources>(procedureOwner);
    }
    else
    {
      GameEntry.Base.FrameRate = 30;
      (this).ChangeState<ProcedureCheckVersion>(procedureOwner);
    }
  }
}
