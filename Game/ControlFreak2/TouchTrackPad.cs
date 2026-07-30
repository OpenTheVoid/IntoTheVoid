// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchTrackPad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2.Internal;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

public class TouchTrackPad : TouchControl
{
  public float touchSmoothing;
  public DigitalBinding pressBinding;
  public AxisBinding horzSwipeBinding;
  public AxisBinding vertSwipeBinding;
  public bool emulateTouchPressure;
  public AxisBinding touchPressureBinding;
  private TouchObject touchObj;
  private TouchControl.TouchStartType touchStartType;
  private TouchGestureBasicState touchState;
  public Action StartTouchAction;

  public TouchTrackPad()
  {
    this.touchSmoothing = 0.5f;
    this.touchState = new TouchGestureBasicState();
    this.pressBinding = new DigitalBinding();
    this.horzSwipeBinding = new AxisBinding("Mouse X", false);
    this.vertSwipeBinding = new AxisBinding("Mouse Y", false);
    this.emulateTouchPressure = true;
    this.touchPressureBinding = new AxisBinding();
  }

  public bool Pressed() => this.touchState.PressedRaw();

  public bool JustPressed() => this.touchState.JustPressedRaw();

  public bool JustReleased() => this.touchState.JustReleasedRaw();

  public bool IsTouchPressureSensitive()
  {
    return this.touchState.PressedRaw() && this.touchState.IsPressureSensitive();
  }

  public float GetTouchPressure()
  {
    return !this.touchState.PressedRaw() ? 0.0f : this.touchState.GetPressure();
  }

  public Vector2 GetSwipeDelta() => this.touchState.GetDeltaVecSmooth();

  public void SetTouchSmoothing(float smTime)
  {
    this.touchSmoothing = Mathf.Clamp01(smTime);
    this.touchState.SetSmoothingTime(this.touchSmoothing * 0.1f);
  }

  protected override void OnInitControl()
  {
    this.ResetControl();
    this.SetTouchSmoothing(this.touchSmoothing);
  }

  protected override void OnDestroyControl() => this.ResetControl();

  public override void ResetControl()
  {
    this.ReleaseAllTouches();
    this.touchState.Reset();
  }

  protected override void OnUpdateControl()
  {
    if (this.touchObj != null && (UnityEngine.Object) this.rig != (UnityEngine.Object) null)
      this.rig.WakeTouchControlsUp();
    this.touchState.Update();
    if (!this.IsActive())
      return;
    this.SyncRigState();
  }

  private void SyncRigState()
  {
    if (this.Pressed())
    {
      Singleton<CameraManager>.instance.distanceAcc_dis = this.touchState.GetSwipeVecRaw().magnitude;
      this.pressBinding.Sync(true, this.rig);
      if (this.IsTouchPressureSensitive())
        this.touchPressureBinding.SyncFloat(this.GetTouchPressure(), InputRig.InputSource.Analog, this.rig);
      else if (this.emulateTouchPressure)
        this.touchPressureBinding.SyncFloat(1f, InputRig.InputSource.Digital, this.rig);
    }
    Vector2 swipeDelta = this.GetSwipeDelta();
    this.horzSwipeBinding.SyncFloat(swipeDelta.x, InputRig.InputSource.TouchDelta, this.rig);
    this.vertSwipeBinding.SyncFloat(swipeDelta.y, InputRig.InputSource.TouchDelta, this.rig);
  }

  protected override bool OnIsBoundToAxis(string axisName, InputRig rig)
  {
    return this.pressBinding.IsBoundToAxis(axisName, rig) || this.touchPressureBinding.IsBoundToAxis(axisName, rig) || this.horzSwipeBinding.IsBoundToAxis(axisName, rig) || this.vertSwipeBinding.IsBoundToAxis(axisName, rig);
  }

  protected override bool OnIsBoundToKey(KeyCode key, InputRig rig)
  {
    return this.pressBinding.IsBoundToKey(key, rig) || this.touchPressureBinding.IsBoundToKey(key, rig) || this.horzSwipeBinding.IsBoundToKey(key, rig) || this.vertSwipeBinding.IsBoundToKey(key, rig);
  }

  protected override void OnGetSubBindingDescriptions(
    BindingDescriptionList descList,
    UnityEngine.Object undoObject,
    string parentMenuPath)
  {
    descList.Add((InputBindingBase) this.pressBinding, "Press", parentMenuPath, (UnityEngine.Object) this);
    descList.Add(this.touchPressureBinding, InputRig.InputSource.Analog, "Touch Pressure", parentMenuPath, (UnityEngine.Object) this);
    descList.Add(this.horzSwipeBinding, InputRig.InputSource.TouchDelta, "Horz. Swipe Delta", parentMenuPath, (UnityEngine.Object) this);
    descList.Add(this.vertSwipeBinding, InputRig.InputSource.TouchDelta, "Vert. Swipe Delta", parentMenuPath, (UnityEngine.Object) this);
  }

  public override bool CanBeTouchedDirectly(TouchObject touchObj)
  {
    return base.CanBeTouchedDirectly(touchObj) && this.touchObj == null;
  }

  public override bool CanBeActivatedByOtherControl(TouchControl c, TouchObject touchObj)
  {
    return base.CanBeActivatedByOtherControl(c, touchObj) && this.touchObj == null;
  }

  public override bool CanBeSwipedOverFromNothing(TouchObject touchObj)
  {
    return this.CanBeSwipedOverFromNothingDefault(touchObj) && this.touchObj == null;
  }

  public override bool CanBeSwipedOverFromRestrictedList(TouchObject touchObj)
  {
    return this.CanBeSwipedOverFromRestrictedListDefault(touchObj) && this.touchObj == null;
  }

  public override bool CanSwipeOverOthers(TouchObject touchObj)
  {
    return this.CanSwipeOverOthersDefault(touchObj, this.touchObj, this.touchStartType);
  }

  public override void ReleaseAllTouches()
  {
    if (this.touchObj == null)
      return;
    this.touchObj.ReleaseControl((TouchControl) this, TouchControl.TouchEndType.Cancel);
    this.touchObj = (TouchObject) null;
  }

  public override bool OnTouchStart(
    TouchObject touchObj,
    TouchControl sender,
    TouchControl.TouchStartType touchStartType)
  {
    if (this.touchObj != null)
      return false;
    this.touchObj = touchObj;
    this.touchStartType = touchStartType;
    this.touchObj.AddControl((TouchControl) this);
    Action startTouchAction = this.StartTouchAction;
    if (startTouchAction != null)
      startTouchAction();
    Vector2 orientedPos = this.ScreenToOrientedPos(touchObj.screenPosStart, touchObj.cam);
    this.touchState.OnTouchStart(orientedPos, orientedPos, 0.0f, touchObj);
    return true;
  }

  public override bool OnTouchEnd(TouchObject touchObj, TouchControl.TouchEndType touchEndType)
  {
    if (this.touchObj == null || this.touchObj != touchObj)
      return false;
    this.touchObj = (TouchObject) null;
    this.touchState.OnTouchEnd(touchEndType != 0);
    return true;
  }

  public override bool OnTouchMove(TouchObject touchObj)
  {
    if (this.touchObj == null || this.touchObj != touchObj)
      return false;
    this.touchState.OnTouchMove(this.ScreenToOrientedPos(touchObj.screenPosCur, touchObj.cam));
    this.CheckSwipeOff(touchObj, this.touchStartType);
    return true;
  }

  public override bool OnTouchPressureChange(TouchObject touchObj)
  {
    if (this.touchObj == null || this.touchObj != touchObj)
      return false;
    this.touchState.OnTouchPressureChange(touchObj.GetPressure());
    return true;
  }
}
