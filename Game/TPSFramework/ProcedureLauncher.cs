// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureLauncher
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Fsm;
using GameFramework.Procedure;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class ProcedureLauncher : ProcedureBase
{
  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    Debug.Log((object) "ProcedureLauncher.OnEnter");
    base.OnEnter(procedureOwner);
    if (GameEntry.BuiltinData == null)
      return;
    GameEntry.BuiltinData.InitBuildInfo();
    GameEntry.BuiltinData.InitDefaultDictionary();
  }

  protected override void OnUpdate(
    IFsm<IProcedureManager> procedureOwner,
    float elapseSeconds,
    float realElapseSeconds)
  {
    base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
    Debug.Log((object) "ChangeState.ProcedureSplash");
    (this).ChangeState<ProcedureSplash>(procedureOwner);
  }
}
