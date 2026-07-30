// Decompiled with JetBrains decompiler
// Type: MyInk.MaskDialogue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.BeginnerGuidance;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPSData;



#nullable disable
namespace MyInk;

public class MaskDialogue : DefaultDialogue
{
  private GuidanceMaskUI _MaskUI;
  private bool _IsNeedExitMask;

  public override void EnterDialogue(
    FungusSht fungusSht,
    Action callback = null,
    params object[] userData)
  {
    Singleton<AudioManager>.instance.PlayLPF();
    this._MaskUI = (GuidanceMaskUI) userData[0];
    base.EnterDialogue(fungusSht, callback, Array.Empty<object>());
  }

  public override void Exit()
  {
    Singleton<AudioManager>.instance.StopLPF();
    base.Exit();
  }

  protected override void OnLoadEvent()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<GuidanceMaskUI>("Mask_InitMaskUI", this._MaskUI);
  }

  protected override void ContinueFinish()
  {
    this._IsNeedExitMask = true;
    base.ContinueFinish();
  }

  protected override void CompleteExit()
  {
    base.CompleteExit();
    if (this._IsNeedExitMask)
      Singleton<GuideManager>.instance.ExitMask();
    this._IsNeedExitMask = false;
  }
}
