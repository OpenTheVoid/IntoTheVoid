// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchSteeringWheel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2.Internal;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

public class TouchSteeringWheel : DynamicTouchControl
{
  public TouchSteeringWheel.WheelMode wheelMode;
  public bool limitTurnSpeed;
  public float minTurnTime = 0.05f;
  public float maxReturnTime = 0.25f;
  public float maxTurnAngle = 60f;
  public float turnModeDeadZone = 0.05f;
  public bool physicalMode;
  public float physicalMoveRangeCm = 2f;
  public bool sendInputWhileReturning;
  public AnalogConfig analogConfig;
  public DigitalBinding pressBinding;
  public AxisBinding analogTurnBinding;
  public DigitalBinding turnRightBinding;
  public DigitalBinding turnLeftBinding;
  public bool emulateTouchPressure;
  public AxisBinding touchPressureBinding;
  private Vector2 pressOrigin;
  private float rawValCur;
  private float valCur;
  private float valPrev;
  private Vector2 startVec;
  private float startRawVal;
  private float startAngle;
  private float curAngle;
  private float angleDelta;
  private bool angleIsSafe;

  public TouchSteeringWheel()
  {
    this.analogConfig = new AnalogConfig();
    this.analogConfig.analogDeadZone = 0.0f;
    this.touchSmoothing = 0.1f;
    this.centerOnDirectTouch = false;
    this.centerWhenFollowing = false;
    this.wheelMode = TouchSteeringWheel.WheelMode.Swipe;
    this.pressBinding = new DigitalBinding();
    this.analogTurnBinding = new AxisBinding("Horizontal", false);
    this.turnLeftBinding = new DigitalBinding(KeyCode.None, true, "Horizontal", true, false);
    this.turnRightBinding = new DigitalBinding(KeyCode.None, true, "Horizontal", false, false);
    this.emulateTouchPressure = true;
    this.touchPressureBinding = new AxisBinding();
  }

  public float GetValue() => this.valCur;

  public float GetValueDelta() => this.valCur - this.valPrev;

  protected override void OnInitControl()
  {
    base.OnInitControl();
    this.ResetControl();
  }

  public override void ResetControl()
  {
    base.ResetControl();
    this.ReleaseAllTouches();
    this.touchStateWorld.Reset();
    this.touchStateScreen.Reset();
    this.touchStateOriented.Reset();
    this.valCur = 0.0f;
    this.valPrev = 0.0f;
    this.rawValCur = 0.0f;
    this.startRawVal = 0.0f;
    this.startVec = Vector2.zero;
    this.angleIsSafe = false;
    this.startAngle = 0.0f;
    this.curAngle = 0.0f;
    this.angleDelta = 0.0f;
  }

  protected override void OnUpdateControl()
  {
    base.OnUpdateControl();
    this.valPrev = this.valCur;
    if (this.touchStateWorld.JustPressedRaw())
    {
      this.startRawVal = this.rawValCur;
      if (this.wheelMode == TouchSteeringWheel.WheelMode.Swipe)
      {
        this.startVec = !this.physicalMode ? this.WorldToNormalizedPos(this.touchStateWorld.GetStartPos(), this.GetOriginOffset(), out Vector2 _) : this.touchStateOriented.GetCurPosSmooth();
      }
      else
      {
        this.startVec = this.WorldToNormalizedPos(this.touchStateWorld.GetStartPos(), this.GetOriginOffset(), out Vector2 _);
        this.angleIsSafe = false;
        this.curAngle = 0.0f;
        this.startAngle = 0.0f;
        this.angleDelta = 0.0f;
      }
    }
    if (this.touchStateWorld.PressedRaw())
    {
      float num;
      if (this.wheelMode == TouchSteeringWheel.WheelMode.Swipe)
      {
        num = !this.physicalMode ? ((Vector3) this.WorldToNormalizedPos(this.touchStateWorld.GetCurPosSmooth(), this.GetOriginOffset(), out Vector2 _)).x - this.startVec.x : (float) (((double) this.touchStateOriented.GetCurPosSmooth().x - (double) this.startVec.x) / ((double) this.physicalMoveRangeCm * (double) CFScreen.dpcm * 0.5));
      }
      else
      {
        Vector3 normalizedPos = (Vector3) this.WorldToNormalizedPos(this.touchStateWorld.GetCurPosSmooth(), this.GetOriginOffset(), out Vector2 _);
        if ((double) normalizedPos.sqrMagnitude < (double) this.turnModeDeadZone * (double) this.turnModeDeadZone)
        {
          this.angleIsSafe = false;
        }
        else
        {
          this.curAngle = this.GetWheelAngle((Vector2) normalizedPos, this.curAngle);
          if (!this.angleIsSafe)
          {
            this.startAngle = this.curAngle;
            this.startRawVal = this.rawValCur;
            this.angleIsSafe = true;
          }
        }
        this.angleDelta = CFUtils.SmartDeltaAngle(this.startAngle, this.curAngle, this.angleDelta);
        this.angleDelta = Mathf.Clamp(this.angleDelta, (float) (-(double) this.maxTurnAngle - 360.0), this.maxTurnAngle + 360f);
        num = this.angleDelta / this.maxTurnAngle;
      }
      this.rawValCur = CFUtils.MoveTowards(this.rawValCur, this.startRawVal + num, this.limitTurnSpeed ? this.minTurnTime : 0.0f, CFUtils.realDeltaTime, 1f / 1000f);
    }
    else
      this.rawValCur = CFUtils.MoveTowards(this.rawValCur, 0.0f, this.limitTurnSpeed ? this.maxReturnTime : 0.0f, CFUtils.realDeltaTime, 1f / 1000f);
    this.rawValCur = Mathf.Clamp(this.rawValCur, -1f, 1f);
    this.valCur = this.analogConfig.GetAnalogVal(this.rawValCur);
    if (!this.IsActive())
      return;
    this.SyncRigState();
  }

  private void SyncRigState()
  {
    if (this.Pressed() || this.sendInputWhileReturning)
      this.analogTurnBinding.SyncFloat(this.GetValue(), InputRig.InputSource.Analog, this.rig);
    if (!this.Pressed())
      return;
    this.pressBinding.Sync(this.Pressed(), this.rig);
    if ((double) this.GetValue() <= -(double) this.analogConfig.digitalEnterThresh)
      this.turnLeftBinding.Sync(true, this.rig);
    else if ((double) this.GetValue() >= (double) this.analogConfig.digitalEnterThresh)
      this.turnRightBinding.Sync(true, this.rig);
    if (this.IsTouchPressureSensitive())
    {
      this.touchPressureBinding.SyncFloat(this.GetTouchPressure(), InputRig.InputSource.Analog, this.rig);
    }
    else
    {
      if (!this.emulateTouchPressure)
        return;
      this.touchPressureBinding.SyncFloat(1f, InputRig.InputSource.Digital, this.rig);
    }
  }

  private float GetWheelAngle(Vector2 np, float fallbackAngle)
  {
    if ((double) np.sqrMagnitude < (double) this.turnModeDeadZone * (double) this.turnModeDeadZone)
      return fallbackAngle;
    np.Normalize();
    return Mathf.Atan2(np.x, np.y) * 57.29578f;
  }

  protected override bool OnIsBoundToAxis(string axisName, InputRig rig)
  {
    return this.analogTurnBinding.IsBoundToAxis(axisName, rig) || this.pressBinding.IsBoundToAxis(axisName, rig) || this.touchPressureBinding.IsBoundToAxis(axisName, rig) || this.turnLeftBinding.IsBoundToAxis(axisName, rig) || this.turnRightBinding.IsBoundToAxis(axisName, rig);
  }

  protected override bool OnIsBoundToKey(KeyCode key, InputRig rig)
  {
    return this.analogTurnBinding.IsBoundToKey(key, rig) || this.pressBinding.IsBoundToKey(key, rig) || this.touchPressureBinding.IsBoundToKey(key, rig) || this.turnLeftBinding.IsBoundToKey(key, rig) || this.turnRightBinding.IsBoundToKey(key, rig);
  }

  protected override void OnGetSubBindingDescriptions(
    BindingDescriptionList descList,
    Object undoObject,
    string parentMenuPath)
  {
    descList.Add((InputBindingBase) this.pressBinding, "Press", parentMenuPath, (Object) this);
    descList.Add(this.touchPressureBinding, InputRig.InputSource.Analog, "Touch Pressure", parentMenuPath, (Object) this);
    descList.Add(this.analogTurnBinding, InputRig.InputSource.Analog, "Analog Turn", parentMenuPath, (Object) this);
    descList.Add((InputBindingBase) this.turnLeftBinding, "Turn Left", parentMenuPath, (Object) this);
    descList.Add((InputBindingBase) this.turnRightBinding, "Turn Right", parentMenuPath, (Object) this);
  }

  public enum WheelMode
  {
    Swipe,
    Turn,
  }
}
