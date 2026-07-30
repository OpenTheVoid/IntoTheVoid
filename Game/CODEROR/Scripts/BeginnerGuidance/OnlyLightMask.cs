// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.BeginnerGuidance.OnlyLightMask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MyInk;
using Opsive.Shared.Events;
using SoftMasking;
using System;
using UnityEngine;



#nullable disable
namespace CODEROR.Scripts.BeginnerGuidance;

internal class OnlyLightMask : CommonMask
{
  [SerializeField]
  private SoftMask _Mask;

  public OnlyLightMask(GameObject root)
    : base(root)
  {
    this._Finger = root.transform.Find("HightLightImage").GetComponent<RectTransform>();
    this._Mask = root.transform.Find("HightLightImage/mask").GetComponent<SoftMask>();
  }

  protected override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>(DialogueGameEvent.SetMaskState, new Action<bool>(this.SetMaskState));
  }

  protected override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>(DialogueGameEvent.SetMaskState, new Action<bool>(this.SetMaskState));
  }

  public override void Exit()
  {
    base.Exit();
    this.SetMaskState(true);
  }

  private void SetMaskState(bool enable) => this._Mask.invertMask = enable;
}
