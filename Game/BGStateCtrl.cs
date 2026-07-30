// Decompiled with JetBrains decompiler
// Type: BGStateCtrl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using UnityEngine;

#nullable disable
public class BGStateCtrl : MonoBehaviour
{
  private void Start()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>("UIShowOrHideBG", new Action<bool>(this.OnUIShowOrHideBG));
  }

  private void OnUIShowOrHideBG(bool show) => this.gameObject.CustomActive(show);

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>("UIShowOrHideBG", new Action<bool>(this.OnUIShowOrHideBG));
  }
}
