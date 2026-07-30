// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.DelayedEditorAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace UI.ThreeDimensional;

internal class DelayedEditorAction
{
  internal double TimeToExecute;
  internal Action Action;
  internal MonoBehaviour ActionTarget;
  internal bool ForceEvenIfTargetIsGone;

  public DelayedEditorAction(
    double timeToExecute,
    Action action,
    MonoBehaviour actionTarget,
    bool forceEvenIfTargetIsGone = false)
  {
    this.TimeToExecute = timeToExecute;
    this.Action = action;
    this.ActionTarget = actionTarget;
    this.ForceEvenIfTargetIsGone = forceEvenIfTargetIsGone;
  }
}
