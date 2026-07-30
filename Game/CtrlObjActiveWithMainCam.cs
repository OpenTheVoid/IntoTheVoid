// Decompiled with JetBrains decompiler
// Type: CtrlObjActiveWithMainCam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Frame.Render;
using Opsive.Shared.Events;
using System;
using UnityEngine;

#nullable disable
public class CtrlObjActiveWithMainCam : MonoBehaviour
{
  private void Awake()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<StateBase, StateBase>("RenderStateChange", new Action<StateBase, StateBase>(this.ActiveGameObject));
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<StateBase, StateBase>("RenderStateChange", new Action<StateBase, StateBase>(this.ActiveGameObject));
  }

  private void ActiveGameObject(StateBase currentState, StateBase lastState)
  {
    if (currentState == null)
      return;
    this.gameObject.CustomActive(RenderMachineMgr.IsMaskCamera(currentState.renderStateType));
  }
}
