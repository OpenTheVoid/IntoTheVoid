// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.OutOfRange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class OutOfRange
{
  private GameObject outOfRangeUI;
  private bool oldActive;

  public void Init(Transform transform)
  {
    this.outOfRangeUI = transform.gameObject;
    this.outOfRangeUI.UICustomActive(false);
  }

  public void UnInit()
  {
    this.outOfRangeUI.UICustomActive(false);
    this.outOfRangeUI = (GameObject) null;
  }

  public void ChangeState(AimFocus.UIState state)
  {
    this.SetActive(state.HasFlag((Enum) AimFocus.UIState.OutOfRange) && !state.HasFlag((Enum) AimFocus.UIState.Reload));
  }

  private void SetActive(bool active)
  {
    if ((UnityEngine.Object) this.outOfRangeUI == (UnityEngine.Object) null || this.oldActive == active)
      return;
    this.oldActive = active;
    this.outOfRangeUI.UICustomActive(active);
  }
}
