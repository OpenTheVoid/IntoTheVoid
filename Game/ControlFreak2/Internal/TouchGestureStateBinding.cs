// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.TouchGestureStateBinding
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

[Serializable]
public class TouchGestureStateBinding : InputBindingBase
{
  public DigitalBinding rawPressBinding;
  public DigitalBinding normalPressBinding;
  public DigitalBinding longPressBinding;
  public DigitalBinding rawTapBinding;
  public DigitalBinding tapBinding;
  public DigitalBinding doubleTapBinding;
  public DigitalBinding longTapBinding;
  public DirectionBinding normalPressSwipeDirBinding;
  public DirectionBinding longPressSwipeDirBinding;
  public AxisBinding normalPressSwipeHorzAxisBinding;
  public AxisBinding normalPressSwipeVertAxisBinding;
  public AxisBinding longPressSwipeHorzAxisBinding;
  public AxisBinding longPressSwipeVertAxisBinding;
  public ScrollDeltaBinding normalPressScrollHorzBinding;
  public ScrollDeltaBinding normalPressScrollVertBinding;
  public ScrollDeltaBinding longPressScrollHorzBinding;
  public ScrollDeltaBinding longPressScrollVertBinding;
  public MousePositionBinding rawPressMousePosBinding;
  public MousePositionBinding normalPressMousePosBinding;
  public MousePositionBinding longPressMousePosBinding;
  public MousePositionBinding tapMousePosBinding;
  public MousePositionBinding doubleTapMousePosBinding;
  public MousePositionBinding longTapMousePosBinding;
  public MousePositionBinding normalPressSwipeMousePosBinding;
  public MousePositionBinding longPressSwipeMousePosBinding;
  public EmuTouchBinding rawPressEmuTouchBinding;
  public EmuTouchBinding normalPressEmuTouchBinding;
  public EmuTouchBinding longPressEmuTouchBinding;
  public JoystickStateBinding normalPressSwipeJoyBinding;
  public JoystickStateBinding longPressSwipeJoyBinding;

  public TouchGestureStateBinding(InputBindingBase parent = null)
    : base(parent)
  {
    this.enabled = false;
    this.rawPressBinding = new DigitalBinding((InputBindingBase) this);
    this.longPressBinding = new DigitalBinding((InputBindingBase) this);
    this.normalPressBinding = new DigitalBinding((InputBindingBase) this);
    this.rawTapBinding = new DigitalBinding((InputBindingBase) this);
    this.tapBinding = new DigitalBinding((InputBindingBase) this);
    this.doubleTapBinding = new DigitalBinding((InputBindingBase) this);
    this.longTapBinding = new DigitalBinding((InputBindingBase) this);
    this.normalPressSwipeHorzAxisBinding = new AxisBinding((InputBindingBase) this);
    this.normalPressSwipeVertAxisBinding = new AxisBinding((InputBindingBase) this);
    this.longPressSwipeHorzAxisBinding = new AxisBinding((InputBindingBase) this);
    this.longPressSwipeVertAxisBinding = new AxisBinding((InputBindingBase) this);
    this.normalPressScrollHorzBinding = new ScrollDeltaBinding((InputBindingBase) this);
    this.normalPressScrollVertBinding = new ScrollDeltaBinding((InputBindingBase) this);
    this.longPressScrollHorzBinding = new ScrollDeltaBinding((InputBindingBase) this);
    this.longPressScrollVertBinding = new ScrollDeltaBinding((InputBindingBase) this);
    this.rawPressEmuTouchBinding = new EmuTouchBinding((InputBindingBase) this);
    this.normalPressEmuTouchBinding = new EmuTouchBinding((InputBindingBase) this);
    this.longPressEmuTouchBinding = new EmuTouchBinding((InputBindingBase) this);
    this.rawPressMousePosBinding = new MousePositionBinding(10, false, (InputBindingBase) this);
    this.normalPressMousePosBinding = new MousePositionBinding(20, false, (InputBindingBase) this);
    this.longPressMousePosBinding = new MousePositionBinding(20, false, (InputBindingBase) this);
    this.tapMousePosBinding = new MousePositionBinding(30, false, (InputBindingBase) this);
    this.doubleTapMousePosBinding = new MousePositionBinding(30, false, (InputBindingBase) this);
    this.longTapMousePosBinding = new MousePositionBinding(30, false, (InputBindingBase) this);
    this.normalPressSwipeMousePosBinding = new MousePositionBinding(20, false, (InputBindingBase) this);
    this.longPressSwipeMousePosBinding = new MousePositionBinding(20, false, (InputBindingBase) this);
    this.normalPressSwipeDirBinding = new DirectionBinding((InputBindingBase) this);
    this.longPressSwipeDirBinding = new DirectionBinding((InputBindingBase) this);
    this.normalPressSwipeJoyBinding = new JoystickStateBinding((InputBindingBase) this);
    this.longPressSwipeJoyBinding = new JoystickStateBinding((InputBindingBase) this);
  }

  public void CopyFrom(TouchGestureStateBinding b)
  {
    if (!(this.enabled = b.enabled))
      return;
    this.Enable();
    this.rawPressBinding.CopyFrom(b.rawPressBinding);
    this.normalPressBinding.CopyFrom(b.normalPressBinding);
    this.longPressBinding.CopyFrom(b.longPressBinding);
    this.rawTapBinding.CopyFrom(b.rawTapBinding);
    this.tapBinding.CopyFrom(b.tapBinding);
    this.doubleTapBinding.CopyFrom(b.doubleTapBinding);
    this.longTapBinding.CopyFrom(b.longTapBinding);
    this.normalPressSwipeDirBinding.CopyFrom(b.normalPressSwipeDirBinding);
    this.longPressSwipeDirBinding.CopyFrom(b.longPressSwipeDirBinding);
    this.normalPressSwipeHorzAxisBinding.CopyFrom(b.normalPressSwipeHorzAxisBinding);
    this.normalPressSwipeVertAxisBinding.CopyFrom(b.normalPressSwipeVertAxisBinding);
    this.longPressSwipeHorzAxisBinding.CopyFrom(b.longPressSwipeHorzAxisBinding);
    this.longPressSwipeVertAxisBinding.CopyFrom(b.longPressSwipeVertAxisBinding);
    this.normalPressScrollHorzBinding.CopyFrom(b.normalPressScrollHorzBinding);
    this.normalPressScrollVertBinding.CopyFrom(b.normalPressScrollVertBinding);
    this.longPressScrollHorzBinding.CopyFrom(b.longPressScrollHorzBinding);
    this.longPressScrollVertBinding.CopyFrom(b.longPressScrollVertBinding);
    this.rawPressMousePosBinding.CopyFrom(b.rawPressMousePosBinding);
    this.normalPressMousePosBinding.CopyFrom(b.normalPressMousePosBinding);
    this.longPressMousePosBinding.CopyFrom(b.longPressMousePosBinding);
    this.tapMousePosBinding.CopyFrom(b.tapMousePosBinding);
    this.doubleTapMousePosBinding.CopyFrom(b.doubleTapMousePosBinding);
    this.longTapMousePosBinding.CopyFrom(b.longTapMousePosBinding);
    this.normalPressSwipeMousePosBinding.CopyFrom(b.normalPressSwipeMousePosBinding);
    this.longPressSwipeMousePosBinding.CopyFrom(b.longPressSwipeMousePosBinding);
    this.rawPressEmuTouchBinding.CopyFrom(b.rawPressEmuTouchBinding);
    this.normalPressEmuTouchBinding.CopyFrom(b.normalPressEmuTouchBinding);
    this.longPressEmuTouchBinding.CopyFrom(b.longPressEmuTouchBinding);
    this.normalPressSwipeJoyBinding.CopyFrom(b.normalPressSwipeJoyBinding);
    this.longPressSwipeJoyBinding.CopyFrom(b.longPressSwipeJoyBinding);
  }

  public void SyncTouchState(
    TouchGestureState screenState,
    TouchGestureState orientedState,
    JoystickState swipeJoyState,
    InputRig rig)
  {
    if (screenState == null || !this.enabled || (UnityEngine.Object) rig == (UnityEngine.Object) null)
      return;
    if (orientedState == null)
      orientedState = screenState;
    if (screenState.JustTapped(1))
    {
      this.tapBinding.Sync(true, rig);
      this.tapMousePosBinding.SyncPos(screenState.GetTapPos(), rig);
    }
    if (screenState.JustTapped(2))
    {
      this.doubleTapBinding.Sync(true, rig);
      this.doubleTapMousePosBinding.SyncPos(screenState.GetTapPos(), rig);
    }
    if (screenState.JustLongTapped())
    {
      this.longTapBinding.Sync(true, rig);
      this.longTapMousePosBinding.SyncPos(screenState.GetTapPos(), rig);
    }
    if (orientedState.PressedLong())
      this.longPressSwipeDirBinding.SyncDirectionState(orientedState.GetSwipeDirState(), rig);
    else if (orientedState.PressedNormal())
      this.normalPressSwipeDirBinding.SyncDirectionState(orientedState.GetSwipeDirState(), rig);
    if (orientedState.PressedRaw())
    {
      this.rawPressBinding.Sync(true, rig);
      this.rawPressMousePosBinding.SyncPos(screenState.GetCurPosSmooth(), rig);
      if (screenState.PressedNormal())
      {
        this.normalPressBinding.Sync(true, rig);
        this.normalPressMousePosBinding.SyncPos(screenState.GetCurPosSmooth(), rig);
      }
      if (screenState.PressedLong())
      {
        this.longPressBinding.Sync(true, rig);
        this.longPressMousePosBinding.SyncPos(screenState.GetCurPosSmooth(), rig);
      }
      Vector2 constrainedDeltaVec = orientedState.GetConstrainedDeltaVec();
      Vector2 scrollDelta = orientedState.GetScrollDelta();
      if (orientedState.PressedLong())
      {
        this.longPressScrollHorzBinding.SyncScrollDelta(Mathf.RoundToInt(scrollDelta.x), rig);
        this.longPressScrollVertBinding.SyncScrollDelta(Mathf.RoundToInt(scrollDelta.y), rig);
        if (screenState.Swiped())
        {
          this.longPressSwipeMousePosBinding.SyncPos(screenState.GetCurPosSmooth(), rig);
          this.longPressSwipeHorzAxisBinding.SyncFloat(constrainedDeltaVec.x, InputRig.InputSource.TouchDelta, rig);
          this.longPressSwipeVertAxisBinding.SyncFloat(constrainedDeltaVec.y, InputRig.InputSource.TouchDelta, rig);
        }
        if (swipeJoyState != null)
          this.longPressSwipeJoyBinding.SyncJoyState(swipeJoyState, rig);
      }
      else if (orientedState.PressedNormal())
      {
        this.normalPressScrollHorzBinding.SyncScrollDelta(Mathf.RoundToInt(scrollDelta.x), rig);
        this.normalPressScrollVertBinding.SyncScrollDelta(Mathf.RoundToInt(scrollDelta.y), rig);
        if (screenState.Swiped())
        {
          this.normalPressSwipeMousePosBinding.SyncPos(screenState.GetCurPosSmooth(), rig);
          this.normalPressSwipeHorzAxisBinding.SyncFloat(constrainedDeltaVec.x, InputRig.InputSource.TouchDelta, rig);
          this.normalPressSwipeVertAxisBinding.SyncFloat(constrainedDeltaVec.y, InputRig.InputSource.TouchDelta, rig);
        }
        if (swipeJoyState != null)
          this.normalPressSwipeJoyBinding.SyncJoyState(swipeJoyState, rig);
      }
    }
    this.rawPressEmuTouchBinding.SyncState((TouchGestureBasicState) screenState, rig);
    if (orientedState.PressedLong())
    {
      this.longPressEmuTouchBinding.SyncState((TouchGestureBasicState) screenState, rig);
    }
    else
    {
      if (!orientedState.PressedNormal())
        return;
      this.normalPressEmuTouchBinding.SyncState((TouchGestureBasicState) screenState, rig);
    }
  }

  protected override bool OnIsBoundToAxis(string axisName, InputRig rig)
  {
    if (!this.enabled)
      return false;
    return this.rawPressBinding.IsBoundToAxis(axisName, rig) || this.normalPressBinding.IsBoundToAxis(axisName, rig) || this.longPressBinding.IsBoundToAxis(axisName, rig) || this.tapBinding.IsBoundToAxis(axisName, rig) || this.doubleTapBinding.IsBoundToAxis(axisName, rig) || this.longTapBinding.IsBoundToAxis(axisName, rig) || this.normalPressSwipeDirBinding.IsBoundToAxis(axisName, rig) || this.longPressSwipeDirBinding.IsBoundToAxis(axisName, rig) || this.normalPressSwipeHorzAxisBinding.IsBoundToAxis(axisName, rig) || this.normalPressSwipeVertAxisBinding.IsBoundToAxis(axisName, rig) || this.longPressSwipeHorzAxisBinding.IsBoundToAxis(axisName, rig) || this.longPressSwipeVertAxisBinding.IsBoundToAxis(axisName, rig) || this.normalPressScrollHorzBinding.IsBoundToAxis(axisName, rig) || this.normalPressScrollVertBinding.IsBoundToAxis(axisName, rig) || this.longPressScrollHorzBinding.IsBoundToAxis(axisName, rig) || this.longPressScrollVertBinding.IsBoundToAxis(axisName, rig) || this.rawPressMousePosBinding.IsBoundToAxis(axisName, rig) || this.normalPressMousePosBinding.IsBoundToAxis(axisName, rig) || this.longPressMousePosBinding.IsBoundToAxis(axisName, rig) || this.tapMousePosBinding.IsBoundToAxis(axisName, rig) || this.doubleTapMousePosBinding.IsBoundToAxis(axisName, rig) || this.longTapMousePosBinding.IsBoundToAxis(axisName, rig) || this.normalPressSwipeMousePosBinding.IsBoundToAxis(axisName, rig) || this.longPressSwipeMousePosBinding.IsBoundToAxis(axisName, rig) || this.longPressSwipeJoyBinding.IsBoundToAxis(axisName, rig) || this.normalPressSwipeJoyBinding.IsBoundToAxis(axisName, rig) || this.rawPressEmuTouchBinding.IsBoundToAxis(axisName, rig) || this.normalPressEmuTouchBinding.IsBoundToAxis(axisName, rig) || this.longPressEmuTouchBinding.IsBoundToAxis(axisName, rig);
  }

  protected override bool OnIsBoundToKey(KeyCode keyCode, InputRig rig)
  {
    if (!this.enabled)
      return false;
    return this.rawPressBinding.IsBoundToKey(keyCode, rig) || this.normalPressBinding.IsBoundToKey(keyCode, rig) || this.longPressBinding.IsBoundToKey(keyCode, rig) || this.tapBinding.IsBoundToKey(keyCode, rig) || this.doubleTapBinding.IsBoundToKey(keyCode, rig) || this.longTapBinding.IsBoundToKey(keyCode, rig) || this.normalPressSwipeDirBinding.IsBoundToKey(keyCode, rig) || this.longPressSwipeDirBinding.IsBoundToKey(keyCode, rig) || this.normalPressSwipeHorzAxisBinding.IsBoundToKey(keyCode, rig) || this.normalPressSwipeVertAxisBinding.IsBoundToKey(keyCode, rig) || this.longPressSwipeHorzAxisBinding.IsBoundToKey(keyCode, rig) || this.longPressSwipeVertAxisBinding.IsBoundToKey(keyCode, rig) || this.longPressSwipeJoyBinding.IsBoundToKey(keyCode, rig) || this.normalPressSwipeJoyBinding.IsBoundToKey(keyCode, rig) || this.normalPressScrollHorzBinding.IsBoundToKey(keyCode, rig) || this.normalPressScrollVertBinding.IsBoundToKey(keyCode, rig) || this.longPressScrollHorzBinding.IsBoundToKey(keyCode, rig) || this.longPressScrollVertBinding.IsBoundToKey(keyCode, rig);
  }

  protected override bool OnIsEmulatingMousePosition()
  {
    return this.rawPressMousePosBinding.IsEmulatingMousePosition() || this.normalPressMousePosBinding.IsEmulatingMousePosition() || this.longPressMousePosBinding.IsEmulatingMousePosition() || this.tapMousePosBinding.IsEmulatingMousePosition() || this.doubleTapMousePosBinding.IsEmulatingMousePosition() || this.longTapMousePosBinding.IsEmulatingMousePosition() || this.normalPressSwipeMousePosBinding.IsEmulatingMousePosition() || this.longPressSwipeMousePosBinding.IsEmulatingMousePosition() || this.longPressSwipeJoyBinding.IsEmulatingMousePosition() || this.normalPressSwipeJoyBinding.IsEmulatingMousePosition() || this.rawPressEmuTouchBinding.IsEmulatingMousePosition() || this.normalPressEmuTouchBinding.IsEmulatingMousePosition() || this.longPressEmuTouchBinding.IsEmulatingMousePosition();
  }

  protected override bool OnIsEmulatingTouches()
  {
    return this.rawPressMousePosBinding.IsEmulatingTouches() || this.normalPressMousePosBinding.IsEmulatingTouches() || this.longPressMousePosBinding.IsEmulatingTouches() || this.tapMousePosBinding.IsEmulatingTouches() || this.doubleTapMousePosBinding.IsEmulatingTouches() || this.longTapMousePosBinding.IsEmulatingTouches() || this.normalPressSwipeMousePosBinding.IsEmulatingTouches() || this.longPressSwipeMousePosBinding.IsEmulatingTouches() || this.longPressSwipeJoyBinding.IsEmulatingTouches() || this.normalPressSwipeJoyBinding.IsEmulatingTouches() || this.rawPressEmuTouchBinding.IsEmulatingTouches() || this.normalPressEmuTouchBinding.IsEmulatingTouches() || this.longPressEmuTouchBinding.IsEmulatingTouches();
  }

  protected override void OnGetSubBindingDescriptions(
    BindingDescriptionList descList,
    UnityEngine.Object undoObject,
    string parentMenuPath)
  {
    descList.Add((InputBindingBase) this.rawPressBinding, "Press (Raw)", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.normalPressBinding, "Press (Normal)", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.longPressBinding, "Long Press", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.tapBinding, "Tap", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.doubleTapBinding, "Double Tap", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.longTapBinding, "Long Tap", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.normalPressScrollHorzBinding, "Horizontal Scroll (Normal Press)", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.normalPressScrollVertBinding, "Vertical Scroll (Normal Press)", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.longPressScrollHorzBinding, "Horizontal Scroll (Long Press)", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.longPressScrollVertBinding, "Vertical Scroll (Long Press)", parentMenuPath, undoObject);
    descList.Add(this.normalPressSwipeHorzAxisBinding, InputRig.InputSource.TouchDelta, "Horizontal Swipe Delta (Normal Press)", parentMenuPath, undoObject);
    descList.Add(this.normalPressSwipeVertAxisBinding, InputRig.InputSource.TouchDelta, "Vertical Swipe Delta (Normal Press)", parentMenuPath, undoObject);
    descList.Add(this.longPressSwipeHorzAxisBinding, InputRig.InputSource.TouchDelta, "Horizontal Swipe Delta (Long Press)", parentMenuPath, undoObject);
    descList.Add(this.longPressSwipeVertAxisBinding, InputRig.InputSource.TouchDelta, "Vertical Swipe Delta (Long Press)", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.normalPressSwipeDirBinding, "Swipe Direction (Normal Press)", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.longPressSwipeDirBinding, "Swipe Direction (Long Press)", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.normalPressSwipeJoyBinding, "Swipe Joystick (Normal Press)", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.longPressSwipeJoyBinding, "Swipe Joystick (Long Press)", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.rawPressMousePosBinding, "Raw Press Position", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.normalPressMousePosBinding, "Normal Press Position", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.longPressMousePosBinding, "Long Press Position", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.tapMousePosBinding, "Tap Position", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.doubleTapMousePosBinding, "Double Tap Position", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.longTapMousePosBinding, "Long Tap Position", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.normalPressSwipeMousePosBinding, "Swipe Position (Normal Press)", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.longPressSwipeMousePosBinding, "Swipe Position (Long Press)", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.normalPressEmuTouchBinding, "Emulated Touch (Normal Press)", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.longPressEmuTouchBinding, "Emulated Touch (Long Press)", parentMenuPath, undoObject);
  }
}
