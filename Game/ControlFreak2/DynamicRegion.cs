// Decompiled with JetBrains decompiler
// Type: ControlFreak2.DynamicRegion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace ControlFreak2;

public class DynamicRegion : TouchControl
{
  [NonSerialized]
  private DynamicTouchControl targetControl;

  public DynamicRegion() => this.ignoreFingerRadius = true;

  public DynamicTouchControl GetTargetControl() => this.targetControl;

  public void SetTargetControl(DynamicTouchControl targetControl)
  {
    if ((UnityEngine.Object) this.targetControl == (UnityEngine.Object) targetControl)
      return;
    if ((UnityEngine.Object) this.targetControl != (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) this.targetControl.GetDynamicRegion() == (UnityEngine.Object) this)
        return;
      this.targetControl.OnLinkToDynamicRegion((DynamicRegion) null);
    }
    this.targetControl = targetControl;
    this.targetControl.OnLinkToDynamicRegion(this);
  }

  protected override void OnInitControl() => this.ResetControl();

  protected override void OnUpdateControl()
  {
  }

  protected override void OnDestroyControl()
  {
  }

  public override void ResetControl() => this.ReleaseAllTouches();

  public override void ReleaseAllTouches()
  {
  }

  public override bool OnTouchStart(
    TouchObject touch,
    TouchControl sender,
    TouchControl.TouchStartType touchStartType)
  {
    return (UnityEngine.Object) this.targetControl != (UnityEngine.Object) null && this.targetControl.OnTouchStart(touch, (TouchControl) this, TouchControl.TouchStartType.ProxyPress);
  }

  public override bool OnTouchEnd(TouchObject touch, TouchControl.TouchEndType touchEndType)
  {
    return false;
  }

  public override bool OnTouchMove(TouchObject touch) => false;

  public override bool OnTouchPressureChange(TouchObject touch) => false;

  public override bool CanBeTouchedDirectly(TouchObject touchObj)
  {
    return base.CanBeTouchedDirectly(touchObj) && (UnityEngine.Object) this.targetControl != (UnityEngine.Object) null && this.targetControl.CanBeActivatedByDynamicRegion();
  }

  public override bool CanBeSwipedOverFromNothing(TouchObject touchObj) => false;

  public override bool CanBeSwipedOverFromRestrictedList(TouchObject touchObj)
  {
    return this.CanBeSwipedOverFromRestrictedListDefault(touchObj) && (UnityEngine.Object) this.targetControl != (UnityEngine.Object) null && this.targetControl.CanBeActivatedByDynamicRegion();
  }

  public override bool CanSwipeOverOthers(TouchObject touchObj) => false;

  public override bool CanBeActivatedByOtherControl(TouchControl c, TouchObject touchObj)
  {
    return base.CanBeActivatedByOtherControl(c, touchObj) && (UnityEngine.Object) this.targetControl != (UnityEngine.Object) null && this.targetControl.CanBeActivatedByDynamicRegion();
  }
}
