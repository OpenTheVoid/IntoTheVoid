// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedurePlayEnterGameAnim
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Manager;
using GameFramework.Fsm;
using GameFramework.Procedure;
using System;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class ProcedurePlayEnterGameAnim : ProcedureBase
{
  public Action OnEnterGameAniFinish;

  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnEnter(procedureOwner);
    GameEntry.Lua.SetBgState(false);
    LoginSceneManager.Instance.PlayEnterGame((Action) (() =>
    {
      if (this.OnEnterGameAniFinish != null)
      {
        Debug.Log((object) "播放进入动画");
        this.OnEnterGameAniFinish();
        this.OnEnterGameAniFinish = (Action) null;
      }
      else
      {
        Debug.Log((object) "切换预加载");
        (this).ChangeState<ProcedureCityPreLoad>(procedureOwner);
      }
    }));
  }

  protected override void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
  {
    LoginSceneManager.Instance.CloseLoginScene();
    base.OnLeave(procedureOwner, isShutdown);
  }
}
