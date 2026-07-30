// Decompiled with JetBrains decompiler
// Type: ControlFreak2.SuperTouchZone
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2.Internal;
using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

[ExecuteInEditMode]
public class SuperTouchZone : TouchControl
{
  public MultiTouchGestureThresholds customThresh;
  [Tooltip("How many fingers can be used on this zone at the same time?")]
  [Range(1f, 3f)]
  public int maxFingers = 3;
  public float touchSmoothing = 0.5f;
  public bool disableTouchMarkers;
  public bool strictMultiTouch;
  public float strictMultiTouchTime;
  public bool freezeTwistWhenTooClose;
  public bool noPinchAfterDrag;
  public bool noPinchAfterTwist;
  public bool noTwistAfterDrag;
  public bool noTwistAfterPinch;
  public bool noDragAfterPinch;
  public bool noDragAfterTwist;
  public bool startPinchWhenTwisting;
  public bool startPinchWhenDragging;
  public bool startDragWhenPinching;
  public bool startDragWhenTwisting;
  public bool startTwistWhenDragging;
  public bool startTwistWhenPinching;
  public SuperTouchZone.GestureDetectionOrder gestureDetectionOrder;
  private SuperTouchZone.MultiFingerTouch[] multiFingerTouch;
  public SuperTouchZone.MultiFingerTouchConfig[] multiFingerConfigs;
  private SuperTouchZone.FingerState[] fingers;
  private SuperTouchZone.FingerState[] fingersOrdered;
  private int rawFingersPressedCur;
  private int rawFingersPressedPrev;
  private bool dontAllowNewFingers;
  private bool waitingForMoreFingers;
  private float elapsedSinceFirstTouch;
  private bool pinchMoved;
  private bool pinchJustMoved;
  private bool twistMoved;
  private bool twistJustMoved;
  private float pinchDistQuietInitial;
  private float pinchDistInitial;
  private float pinchDistCur;
  private float pinchDistPrev;
  private float twistAngleQuietInitial;
  private float twistAngleInitial;
  private float twistAngleCur;
  private float twistAnglePrev;
  private int twistScrollPrev;
  private int twistScrollCur;
  private int pinchScrollPrev;
  private int pinchScrollCur;
  public const int MAX_FINGERS = 3;
  private const float MIN_TWIST_FINGER_DIST_SQ = 0.1f;
  private const float MIN_PINCH_DIST = 0.1f;
  public EmuTouchBinding separateFingersAsEmuTouchesBinding;
  public AnalogConfig twistAnalogConfig;
  public AnalogConfig pinchAnalogConfig;
  public AxisBinding twistAnalogBinding;
  public AxisBinding twistDeltaBinding;
  public DigitalBinding twistRightDigitalBinding;
  public DigitalBinding twistLeftDigitalBinding;
  public ScrollDeltaBinding pinchScrollDeltaBinding;
  public ScrollDeltaBinding twistScrollDeltaBinding;
  public AxisBinding pinchAnalogBinding;
  public AxisBinding pinchDeltaBinding;
  public DigitalBinding pinchDigitalBinding;
  public DigitalBinding spreadDigitalBinding;
  public bool emuWithKeys;
  public KeyCode emuKeyOneFinger;
  public KeyCode emuKeyTwoFingers;
  public KeyCode emuKeyThreeFingers;
  public KeyCode emuKeySwipeU;
  public KeyCode emuKeySwipeR;
  public KeyCode emuKeySwipeD;
  public KeyCode emuKeySwipeL;
  public KeyCode emuKeyTwistR;
  public KeyCode emuKeyTwistL;
  public KeyCode emuKeyPinch;
  public KeyCode emuKeySpread;
  public KeyCode emuMouseTwoFingersKey = KeyCode.LeftControl;
  public KeyCode emuMouseTwistKey = KeyCode.LeftShift;
  public KeyCode emuMousePinchKey = KeyCode.LeftShift;
  public KeyCode emuMouseThreeFingersKey;
  public SuperTouchZone.EmuMouseAxis emuMousePinchAxis;
  public SuperTouchZone.EmuMouseAxis emuMouseTwistAxis = SuperTouchZone.EmuMouseAxis.Y;
  public float emuKeySwipeSpeed = 0.25f;
  public float emuKeyPinchSpeed = 0.25f;
  public float emuKeyTwistSpeed = 45f;
  public float mouseEmuTwistScreenFactor = 0.3f;
  private int multiFingerCountCur;
  private int multiFingerCountPrev;
  private const float MIN_EMU_FINGER_DIST_FACTOR = 0.1f;
  private const float MAX_EMU_FINGER_DIST_FACTOR = 0.9f;
  private SuperTouchZone.EmulatedFingerSystem emulatedFingers;

  public SuperTouchZone()
  {
    this.strictMultiTouchTime = 0.5f;
    this.customThresh = new MultiTouchGestureThresholds();
    this.fingers = new SuperTouchZone.FingerState[3];
    this.fingersOrdered = new SuperTouchZone.FingerState[3];
    for (int index = 0; index < 3; ++index)
    {
      this.fingers[index] = new SuperTouchZone.FingerState(this);
      this.fingersOrdered[index] = this.fingers[index];
    }
    this.multiFingerTouch = new SuperTouchZone.MultiFingerTouch[3];
    for (int index = 0; index < this.multiFingerTouch.Length; ++index)
      this.multiFingerTouch[index] = new SuperTouchZone.MultiFingerTouch(index + 1, this);
    this.multiFingerConfigs = new SuperTouchZone.MultiFingerTouchConfig[3];
    for (int index = 0; index < this.multiFingerConfigs.Length; ++index)
      this.multiFingerConfigs[index] = new SuperTouchZone.MultiFingerTouchConfig();
    this.separateFingersAsEmuTouchesBinding = new EmuTouchBinding();
    this.twistAnalogBinding = new AxisBinding();
    this.twistDeltaBinding = new AxisBinding();
    this.twistLeftDigitalBinding = new DigitalBinding();
    this.twistRightDigitalBinding = new DigitalBinding();
    this.pinchAnalogBinding = new AxisBinding();
    this.pinchDeltaBinding = new AxisBinding();
    this.pinchDigitalBinding = new DigitalBinding();
    this.spreadDigitalBinding = new DigitalBinding();
    this.pinchScrollDeltaBinding = new ScrollDeltaBinding();
    this.twistScrollDeltaBinding = new ScrollDeltaBinding();
    this.pinchAnalogConfig = new AnalogConfig();
    this.twistAnalogConfig = new AnalogConfig();
    this.pinchDistCur = 0.1f;
    this.pinchDistPrev = 0.1f;
    this.pinchDistInitial = 0.1f;
    this.pinchDistQuietInitial = 0.1f;
    this.InitEmulatedFingers();
  }

  protected override void OnDestroyControl() => this.ResetControl();

  protected override void OnInitControl()
  {
    for (int index = 0; index < this.multiFingerTouch.Length; ++index)
      this.multiFingerTouch[index].Init(index < this.multiFingerConfigs.Length ? this.multiFingerConfigs[index] : (SuperTouchZone.MultiFingerTouchConfig) null);
    this.SetTouchSmoothing(this.touchSmoothing);
    this.ResetControl();
  }

  public override void ResetControl()
  {
    this.ReleaseAllTouches();
    for (int index = 0; index < this.multiFingerTouch.Length; ++index)
      this.multiFingerTouch[index].Reset();
    for (int index = 0; index < this.fingers.Length; ++index)
      this.fingers[index].Reset();
    this.twistMoved = false;
    this.twistJustMoved = false;
    this.twistAngleCur = 0.0f;
    this.twistAngleInitial = 0.0f;
    this.twistAnglePrev = 0.0f;
    this.twistAngleQuietInitial = 0.0f;
    this.pinchMoved = false;
    this.pinchJustMoved = false;
    this.pinchDistCur = 0.1f;
    this.pinchDistPrev = 0.1f;
    this.pinchDistInitial = 0.1f;
    this.pinchDistQuietInitial = 0.1f;
    this.pinchScrollCur = 0;
    this.pinchScrollPrev = 0;
    this.twistScrollCur = 0;
    this.twistScrollPrev = 0;
  }

  public bool PressedRaw(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null && multiFingerTouch.touchScreen.PressedRaw();
  }

  public bool JustPressedRaw(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null && multiFingerTouch.touchScreen.JustPressedRaw();
  }

  public bool JustReleasedRaw(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null && multiFingerTouch.touchScreen.JustReleasedRaw();
  }

  public bool PressedNormal(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null && multiFingerTouch.touchScreen.PressedNormal();
  }

  public bool JustPressedNormal(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null && multiFingerTouch.touchScreen.JustPressedNormal();
  }

  public bool JustReleasedNormal(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null && multiFingerTouch.touchScreen.JustReleasedNormal();
  }

  public bool PressedLong(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null && multiFingerTouch.touchScreen.PressedLong();
  }

  public bool JustPressedLong(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null && multiFingerTouch.touchScreen.JustPressedLong();
  }

  public bool JustReleasedLong(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null && multiFingerTouch.touchScreen.JustReleasedLong();
  }

  public bool JustTapped(int fingerCount, int howManyTimes)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null && multiFingerTouch.touchScreen.JustTapped(howManyTimes);
  }

  public bool JustLongTapped(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null && multiFingerTouch.touchScreen.JustLongTapped();
  }

  public bool SwipeActive(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null && multiFingerTouch.touchOriented.Swiped();
  }

  public bool SwipeJustActivated(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null && multiFingerTouch.touchOriented.JustSwiped();
  }

  public Vector2 GetCurPos(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null ? multiFingerTouch.touchScreen.GetCurPosRaw() : Vector2.zero;
  }

  public Vector2 GetStartPos(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null ? multiFingerTouch.touchScreen.GetStartPos() : Vector2.zero;
  }

  public Vector2 GetTapPos(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null ? multiFingerTouch.touchScreen.GetTapPos() : Vector2.zero;
  }

  public Vector2 GetRawSwipeVector(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null ? multiFingerTouch.touchOriented.GetSwipeVecRaw() : Vector2.zero;
  }

  public Vector2 GetRawSwipeDelta(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null ? multiFingerTouch.touchOriented.GetDeltaVecRaw() : Vector2.zero;
  }

  public Vector2 GetUnconstrainedSwipeVector(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null ? multiFingerTouch.touchOriented.GetSwipeVecSmooth() : Vector2.zero;
  }

  public Vector2 GetUnconstrainedSwipeDelta(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null ? multiFingerTouch.touchOriented.GetDeltaVecSmooth() : Vector2.zero;
  }

  public Vector2 GetSwipeVector(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null ? multiFingerTouch.touchOriented.GetConstrainedSwipeVec() : Vector2.zero;
  }

  public Vector2 GetSwipeDelta(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null ? multiFingerTouch.touchOriented.GetConstrainedDeltaVec() : Vector2.zero;
  }

  public Dir GetSwipeDir(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null ? multiFingerTouch.touchOriented.GetSwipeDirState().GetCur() : Dir.N;
  }

  public Vector2 GetScroll(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null ? multiFingerTouch.touchOriented.GetScroll() : Vector2.zero;
  }

  public Vector2 GetScrollDelta(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null ? multiFingerTouch.touchOriented.GetScrollDelta() : Vector2.zero;
  }

  public bool PinchActive() => this.pinchMoved;

  public bool PinchJustActivated() => this.pinchJustMoved;

  public float GetPinchScale() => this.pinchDistCur / this.pinchDistInitial;

  public float GetPinchScaleDelta() => this.pinchDistCur / this.pinchDistPrev;

  public float GetPinchDist() => this.pinchDistCur - this.pinchDistInitial;

  public float GetPinchDistDelta() => this.pinchDistCur - this.pinchDistPrev;

  public bool TwistActive() => this.twistMoved;

  public bool TwistJustActivated() => this.twistJustMoved;

  public float GetTwist() => this.twistAngleCur;

  public float GetTwistDelta() => this.twistAngleCur - this.twistAnglePrev;

  public int GetTwistScrollDelta() => this.twistScrollCur - this.twistScrollPrev;

  public int GetPinchScrollDelta() => this.pinchScrollCur - this.pinchScrollPrev;

  public float GetReleasedDuration(int fingerCount)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(fingerCount);
    return multiFingerTouch != null ? multiFingerTouch.touchScreen.GetReleasedDurationRaw() : 0.0f;
  }

  public void SetTouchSmoothing(float smPow)
  {
    this.touchSmoothing = Mathf.Clamp01(smPow);
    for (int index = 0; index < this.fingers.Length; ++index)
    {
      this.fingers[index].touchScreen.SetSmoothingTime(this.touchSmoothing * 0.1f);
      this.fingers[index].touchOriented.SetSmoothingTime(this.touchSmoothing * 0.1f);
    }
    for (int index = 0; index < this.multiFingerTouch.Length; ++index)
    {
      this.multiFingerTouch[index].touchScreen.SetSmoothingTime(this.touchSmoothing * 0.1f);
      this.multiFingerTouch[index].touchOriented.SetSmoothingTime(this.touchSmoothing * 0.1f);
    }
  }

  protected SuperTouchZone.MultiFingerTouch GetMultiFingerTouch(int fingerCount)
  {
    return fingerCount <= 0 || fingerCount > this.multiFingerTouch.Length ? (SuperTouchZone.MultiFingerTouch) null : this.multiFingerTouch[fingerCount - 1];
  }

  public MultiTouchGestureThresholds GetThresholds() => this.customThresh;

  private Vector2 GetAveragedFingerPos(
    SuperTouchZone.FingerState[] fingers,
    int count,
    bool orientedSpace,
    bool useSmoothPos)
  {
    count = Mathf.Clamp(count, 0, fingers.Length);
    Vector2 lhs1 = Vector2.zero;
    Vector2 lhs2 = Vector2.zero;
    for (int index = 0; index < count; ++index)
    {
      TouchGestureBasicState gestureBasicState = orientedSpace ? fingers[index].touchOriented : fingers[index].touchScreen;
      Vector2 rhs = useSmoothPos ? gestureBasicState.GetCurPosSmooth() : gestureBasicState.GetCurPosRaw();
      if (index == 0)
      {
        lhs1 = lhs2 = rhs;
      }
      else
      {
        lhs1 = Vector2.Min(lhs1, rhs);
        lhs2 = Vector2.Max(lhs2, rhs);
      }
    }
    return lhs1 + (lhs2 - lhs1) * 0.5f;
  }

  private void StartMultiFingerTouch(
    int fingerNum,
    SuperTouchZone.FingerState[] fingers,
    Vector2 startScreenPos,
    Vector2 startOrientedPos,
    bool quietMode)
  {
    for (int index = 0; index < this.multiFingerTouch.Length; ++index)
    {
      SuperTouchZone.MultiFingerTouch multiFingerTouch = this.multiFingerTouch[index];
      if (multiFingerTouch.GetFingerCount() == fingerNum)
      {
        multiFingerTouch.Start(fingers, startScreenPos, startOrientedPos, quietMode, this.elapsedSinceFirstTouch);
        if (multiFingerTouch.GetFingerCount() == 2)
        {
          this.pinchDistQuietInitial = this.GetTwoFingerDist();
          this.twistAngleQuietInitial = this.GetTwoFingerAngle(0.0f);
        }
      }
      else
      {
        if (fingerNum > multiFingerTouch.GetFingerCount())
          multiFingerTouch.End(true);
        else
          multiFingerTouch.EndAndReport();
        if (fingerNum > 0 && multiFingerTouch.GetFingerCount() < fingerNum)
        {
          multiFingerTouch.touchScreen.CancelTap();
          multiFingerTouch.touchOriented.CancelTap();
        }
      }
    }
  }

  private void CancelTapsOnMultiFingersOtherThan(int howManyFingers)
  {
    for (int index = 0; index < this.multiFingerTouch.Length; ++index)
    {
      SuperTouchZone.MultiFingerTouch multiFingerTouch = this.multiFingerTouch[index];
      if (multiFingerTouch.GetFingerCount() != howManyFingers)
      {
        multiFingerTouch.touchOriented.CancelTap();
        multiFingerTouch.touchScreen.CancelTap();
      }
    }
  }

  protected override void OnUpdateControl()
  {
    this.UpdateEmulatedFingers();
    this.rawFingersPressedPrev = this.rawFingersPressedCur;
    this.rawFingersPressedCur = 0;
    bool flag = false;
    for (int index = 0; index < this.fingers.Length; ++index)
    {
      SuperTouchZone.FingerState finger = this.fingers[index];
      finger.Update();
      if (finger.touchScreen.PressedRaw())
      {
        this.fingersOrdered[this.rawFingersPressedCur] = finger;
        ++this.rawFingersPressedCur;
      }
      if (finger.touchScreen.JustReleasedRaw())
        flag = true;
    }
    Vector2 averagedFingerPos1 = this.GetAveragedFingerPos(this.fingersOrdered, this.rawFingersPressedCur, false, false);
    Vector2 averagedFingerPos2 = this.GetAveragedFingerPos(this.fingersOrdered, this.rawFingersPressedCur, true, false);
    if (this.rawFingersPressedCur > 0 && (UnityEngine.Object) this.rig != (UnityEngine.Object) null)
      this.rig.WakeTouchControlsUp();
    if (this.rawFingersPressedCur == 0)
    {
      this.elapsedSinceFirstTouch = 0.0f;
      this.dontAllowNewFingers = false;
    }
    if (!this.strictMultiTouch || this.maxFingers <= 1)
    {
      if (this.rawFingersPressedCur != this.rawFingersPressedPrev)
      {
        this.elapsedSinceFirstTouch = 0.0f;
        this.StartMultiFingerTouch(this.rawFingersPressedCur, this.fingersOrdered, averagedFingerPos1, averagedFingerPos2, false);
        this.dontAllowNewFingers = false;
        this.waitingForMoreFingers = false;
        if (this.rawFingersPressedCur < this.rawFingersPressedPrev)
          this.GetMultiFingerTouch(this.rawFingersPressedCur)?.DisableTapUntilRelease();
      }
    }
    else if (this.rawFingersPressedCur != this.rawFingersPressedPrev | flag)
    {
      if (this.rawFingersPressedCur < this.rawFingersPressedPrev | flag)
      {
        this.dontAllowNewFingers = this.rawFingersPressedCur > 0;
        this.StartMultiFingerTouch(0, this.fingersOrdered, averagedFingerPos1, averagedFingerPos2, false);
      }
      else
      {
        if (this.rawFingersPressedPrev == 0)
        {
          this.waitingForMoreFingers = true;
          this.elapsedSinceFirstTouch = 0.0f;
        }
        this.StartMultiFingerTouch(this.rawFingersPressedCur, this.fingersOrdered, averagedFingerPos1, averagedFingerPos2, this.strictMultiTouch);
      }
    }
    else if (this.strictMultiTouch && this.waitingForMoreFingers && this.rawFingersPressedCur > 0)
    {
      this.elapsedSinceFirstTouch += CFUtils.realDeltaTime;
      if ((double) this.elapsedSinceFirstTouch > (double) this.strictMultiTouchTime)
      {
        this.waitingForMoreFingers = false;
        this.dontAllowNewFingers = true;
      }
    }
    for (int index = 0; index < this.multiFingerTouch.Length; ++index)
    {
      SuperTouchZone.MultiFingerTouch multiFingerTouch = this.multiFingerTouch[index];
      if (multiFingerTouch.GetFingerCount() == this.rawFingersPressedCur)
        multiFingerTouch.SetPos(averagedFingerPos1, averagedFingerPos2);
      multiFingerTouch.Update();
      if (multiFingerTouch.touchScreen.JustPressedRaw())
        this.CancelTapsOnMultiFingersOtherThan(multiFingerTouch.GetFingerCount());
    }
    this.UpdateTwistAndPinch(false);
    if (this.separateFingersAsEmuTouchesBinding.enabled)
    {
      for (int index = 0; index < this.fingers.Length; ++index)
        this.rig.SyncEmuTouch(this.fingers[index].touchScreen, ref this.fingers[index].emuTouchId);
    }
    for (int index = 0; index < this.multiFingerTouch.Length; ++index)
      this.multiFingerTouch[index].SyncToRig();
    MultiTouchGestureThresholds thresholds = this.GetThresholds();
    if (thresholds == null)
      return;
    this.pinchScrollDeltaBinding.SyncScrollDelta(this.GetPinchScrollDelta(), this.rig);
    this.twistScrollDeltaBinding.SyncScrollDelta(this.GetTwistScrollDelta(), this.rig);
    if (this.PinchActive())
    {
      if (this.pinchAnalogBinding.enabled)
        this.pinchAnalogBinding.SyncFloat(this.pinchAnalogConfig.GetAnalogVal(this.GetPinchDist() / thresholds.pinchAnalogRangePx), InputRig.InputSource.Analog, this.rig);
      if (this.pinchDeltaBinding.enabled)
        this.pinchDeltaBinding.SyncFloat(this.GetPinchDistDelta() / thresholds.pinchDeltaRangePx, InputRig.InputSource.NormalizedDelta, this.rig);
      if ((double) this.GetPinchDist() > (double) thresholds.pinchDigitalThreshPx)
        this.spreadDigitalBinding.Sync(true, this.rig);
      else if ((double) this.GetPinchDist() < (double) thresholds.pinchDigitalThreshPx)
        this.pinchDigitalBinding.Sync(true, this.rig);
    }
    if (!this.TwistActive())
      return;
    if (this.twistAnalogBinding.enabled)
      this.twistAnalogBinding.SyncFloat(this.twistAnalogConfig.GetAnalogVal(this.GetTwist() / thresholds.twistAnalogRange), InputRig.InputSource.Analog, this.rig);
    if (this.twistDeltaBinding.enabled)
      this.twistDeltaBinding.SyncFloat(this.GetTwistDelta() / thresholds.twistDeltaRange, InputRig.InputSource.NormalizedDelta, this.rig);
    if ((double) this.GetTwist() > (double) thresholds.twistDigitalThresh)
      this.twistRightDigitalBinding.Sync(true, this.rig);
    if ((double) this.GetTwist() >= (double) thresholds.twistDigitalThresh)
      return;
    this.twistLeftDigitalBinding.Sync(true, this.rig);
  }

  private float GetTwoFingerDist()
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(2);
    SuperTouchZone.FingerState finger1;
    SuperTouchZone.FingerState finger2;
    return multiFingerTouch == null || (finger1 = multiFingerTouch.GetFinger(0)) == null || (finger2 = multiFingerTouch.GetFinger(1)) == null ? 0.0f : Mathf.Max(0.1f, (finger1.touchScreen.GetCurPosSmooth() - finger2.touchScreen.GetCurPosSmooth()).magnitude);
  }

  private float GetTwoFingerAngle(float defaultAngle)
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(2);
    SuperTouchZone.FingerState finger1;
    SuperTouchZone.FingerState finger2;
    if (multiFingerTouch == null || (finger1 = multiFingerTouch.GetFinger(0)) == null || (finger2 = multiFingerTouch.GetFinger(1)) == null)
      return defaultAngle;
    Vector2 vector2 = finger1.touchScreen.GetCurPosSmooth() - finger2.touchScreen.GetCurPosSmooth();
    if ((double) vector2.sqrMagnitude <= 0.10000000149011612)
      return defaultAngle;
    float angle = CFUtils.VecToAngle(vector2.normalized);
    return defaultAngle + Mathf.DeltaAngle(defaultAngle, angle);
  }

  private void UpdateTwistAndPinch() => this.UpdateTwistAndPinch(false);

  private void UpdateTwistAndPinch(bool lastUpdateMode)
  {
    if (lastUpdateMode)
      return;
    this.pinchDistPrev = this.pinchDistCur;
    this.twistAnglePrev = this.twistAngleCur;
    this.twistScrollPrev = this.twistScrollCur;
    this.pinchScrollPrev = this.pinchScrollCur;
    this.pinchJustMoved = false;
    this.twistJustMoved = false;
    MultiTouchGestureThresholds thresholds = this.GetThresholds();
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(2);
    if (multiFingerTouch == null)
      return;
    if (multiFingerTouch.touchScreen.JustPressedRaw())
    {
      this.pinchDistInitial = this.pinchDistQuietInitial;
      this.pinchDistPrev = this.pinchDistCur = this.pinchDistInitial;
      this.pinchJustMoved = false;
      this.pinchMoved = false;
      this.twistAngleInitial = this.twistAngleQuietInitial;
      this.twistAngleCur = 0.0f;
      this.twistAnglePrev = 0.0f;
      this.twistJustMoved = false;
      this.twistMoved = false;
      this.twistScrollCur = this.twistScrollPrev = 0;
      this.pinchScrollCur = this.pinchScrollPrev = 0;
    }
    else if (!multiFingerTouch.touchScreen.PressedRaw())
    {
      this.pinchDistInitial = this.pinchDistCur;
      this.twistAngleInitial = this.twistAngleCur;
      this.twistJustMoved = false;
      this.twistMoved = false;
      this.pinchMoved = false;
      this.pinchJustMoved = false;
    }
    else
    {
      if (!multiFingerTouch.touchScreen.PressedRaw())
        return;
      bool flag1 = false;
      bool flag2 = false;
      bool flag3 = multiFingerTouch.touchScreen.JustSwiped();
      this.pinchDistCur = this.GetTwoFingerDist();
      if (!this.pinchMoved && (double) Mathf.Abs(this.pinchDistInitial - this.pinchDistCur) > (double) thresholds.pinchDistThreshPx)
        flag2 = true;
      this.twistAngleCur = this.GetTwoFingerAngle(this.twistAngleCur) - this.twistAngleInitial;
      if (!this.twistMoved && (double) this.pinchDistCur > (double) thresholds.twistMinDistPx && (double) Mathf.Abs(this.twistAngleCur) > (double) thresholds.twistAngleThresh)
        flag1 = true;
      this.pinchScrollCur = CFUtils.GetScrollValue(this.pinchDistInitial - this.pinchDistCur, this.pinchScrollCur, thresholds.pinchScrollStepPx, thresholds.pinchScrollMagnet);
      this.twistScrollCur = CFUtils.GetScrollValue(this.twistAngleCur, this.twistScrollCur, thresholds.twistScrollStep, thresholds.twistScrollMagnet);
      bool flag4 = false;
      int num = 0;
      switch (this.gestureDetectionOrder)
      {
        case SuperTouchZone.GestureDetectionOrder.TwistPinchSwipe:
          num = 136;
          break;
        case SuperTouchZone.GestureDetectionOrder.TwistSwipePinch:
          num = 80 /*0x50*/;
          break;
        case SuperTouchZone.GestureDetectionOrder.PinchTwistSwipe:
          num = 129;
          break;
        case SuperTouchZone.GestureDetectionOrder.PinchSwipeTwist:
          num = 17;
          break;
        case SuperTouchZone.GestureDetectionOrder.SwipeTwistPinch:
          num = 66;
          break;
        case SuperTouchZone.GestureDetectionOrder.SwipePinchTwist:
          num = 10;
          break;
      }
      for (int index = 0; index < 3; ++index)
      {
        switch (num >> index * 3 & 7)
        {
          case 0:
            if (this.twistMoved | flag1)
            {
              if (this.noDragAfterTwist)
                flag4 = true;
              if (this.noPinchAfterTwist)
              {
                flag2 = false;
                break;
              }
              break;
            }
            break;
          case 1:
            if (this.pinchMoved | flag2)
            {
              if (this.noDragAfterPinch)
                flag4 = true;
              if (this.noTwistAfterPinch)
              {
                flag1 = false;
                break;
              }
              break;
            }
            break;
          case 2:
            if (multiFingerTouch.touchScreen.Swiped() | flag3)
            {
              if (this.noTwistAfterDrag)
                flag1 = false;
              if (this.noPinchAfterDrag)
              {
                flag2 = false;
                break;
              }
              break;
            }
            break;
        }
      }
      if (flag4)
      {
        multiFingerTouch.touchScreen.BlockSwipe();
        multiFingerTouch.touchOriented.BlockSwipe();
        flag3 = false;
      }
      if (flag3)
        this.OnTwoFingerDragStart();
      if (flag2)
        this.OnPinchStart();
      if (!flag1)
        return;
      this.OnTwistStart();
    }
  }

  private void OnPinchStart()
  {
    if (this.pinchMoved)
      return;
    this.pinchMoved = true;
    this.pinchJustMoved = true;
    if (this.startDragWhenPinching)
      this.OnTwoFingerDragStart();
    if (!this.startTwistWhenPinching)
      return;
    this.OnTwistStart();
  }

  private void OnTwistStart()
  {
    if (this.twistMoved)
      return;
    this.twistMoved = true;
    this.twistJustMoved = true;
    if (this.startDragWhenTwisting)
      this.OnTwoFingerDragStart();
    if (!this.startPinchWhenTwisting)
      return;
    this.OnPinchStart();
  }

  private void OnTwoFingerDragStart()
  {
    SuperTouchZone.MultiFingerTouch multiFingerTouch = this.GetMultiFingerTouch(2);
    if (multiFingerTouch == null || multiFingerTouch.touchScreen.Swiped())
      return;
    multiFingerTouch.touchScreen.ForceSwipe();
    multiFingerTouch.touchOriented.ForceSwipe();
    if (this.startTwistWhenDragging)
      this.OnTwistStart();
    if (!this.startPinchWhenDragging)
      return;
    this.OnPinchStart();
  }

  private SuperTouchZone.FingerState GetFirstUnusedFinger(TouchObject newTouchObj)
  {
    if (this.strictMultiTouch && this.dontAllowNewFingers)
      return (SuperTouchZone.FingerState) null;
    int num = Mathf.Min(this.maxFingers, this.fingers.Length);
    for (int index = 0; index < num; ++index)
    {
      SuperTouchZone.FingerState finger = this.fingers[index];
      if (finger.touchObj == null)
        return finger;
    }
    return (SuperTouchZone.FingerState) null;
  }

  private SuperTouchZone.FingerState GetFingerByTouch(TouchObject touchObj)
  {
    if (touchObj == null)
      return (SuperTouchZone.FingerState) null;
    for (int index = 0; index < this.fingers.Length; ++index)
    {
      if (touchObj == this.fingers[index].touchObj)
        return this.fingers[index];
    }
    return (SuperTouchZone.FingerState) null;
  }

  public override bool CanBeActivatedByOtherControl(TouchControl c, TouchObject touchObj)
  {
    return base.CanBeActivatedByOtherControl(c, touchObj) && this.GetFirstUnusedFinger(touchObj) != null;
  }

  public override bool CanBeTouchedDirectly(TouchObject touchObj)
  {
    return base.CanBeTouchedDirectly(touchObj) && this.GetFirstUnusedFinger(touchObj) != null;
  }

  public override bool CanBeSwipedOverFromNothing(TouchObject touchObj)
  {
    return this.CanBeSwipedOverFromNothingDefault(touchObj) && this.GetFirstUnusedFinger(touchObj) != null;
  }

  public override bool CanBeSwipedOverFromRestrictedList(TouchObject touchObj)
  {
    return this.CanBeSwipedOverFromRestrictedListDefault(touchObj) && this.GetFirstUnusedFinger(touchObj) != null;
  }

  public override bool CanSwipeOverOthers(TouchObject touchObj)
  {
    if (this.swipeOverOthersMode == TouchControl.SwipeOverOthersMode.Disabled)
      return false;
    SuperTouchZone.FingerState fingerByTouch = this.GetFingerByTouch(touchObj);
    return fingerByTouch != null && this.CanSwipeOverOthersDefault(touchObj, touchObj, fingerByTouch.touchStartType);
  }

  public override bool OnTouchStart(
    TouchObject touch,
    TouchControl sender,
    TouchControl.TouchStartType touchStartType)
  {
    if (!this.IsInitialized)
      return false;
    SuperTouchZone.FingerState firstUnusedFinger = this.GetFirstUnusedFinger(touch);
    if (firstUnusedFinger == null)
      return false;
    if (this.emulatedFingers.OnSystemTouchStart(touch, sender, touchStartType))
      return true;
    if (!firstUnusedFinger.OnTouchStart(touch, 0.0f, touchStartType))
      return false;
    touch.AddControl((TouchControl) this);
    return true;
  }

  public override bool OnTouchEnd(TouchObject touch, TouchControl.TouchEndType touchEndType)
  {
    if (!this.IsInitialized)
      return false;
    if (this.emulatedFingers.OnSystemTouchEnd(touch, touchEndType))
      return true;
    for (int index = 0; index < this.fingers.Length; ++index)
    {
      if (this.fingers[index].OnTouchEnd(touch, touchEndType))
        return true;
    }
    return false;
  }

  public override bool OnTouchMove(TouchObject touch)
  {
    if (!this.IsInitialized)
      return false;
    if (this.emulatedFingers.OnSystemTouchMove(touch))
      return true;
    for (int index = 0; index < this.fingers.Length; ++index)
    {
      if (this.fingers[index].OnTouchMove(touch))
        return true;
    }
    return false;
  }

  public override bool OnTouchPressureChange(TouchObject touch)
  {
    for (int index = 0; index < this.fingers.Length; ++index)
    {
      if (this.fingers[index].OnTouchPressureChange(touch))
        return true;
    }
    return false;
  }

  public override void ReleaseAllTouches()
  {
    if (!this.IsInitialized)
      return;
    for (int index = 0; index < this.fingers.Length; ++index)
      this.fingers[index].ReleaseTouch(true);
    for (int index = 0; index < this.multiFingerTouch.Length; ++index)
    {
      this.multiFingerTouch[index].End(true);
      this.multiFingerTouch[index].EndDrivingTouch(true);
    }
    this.emulatedFingers.EndMouseAndTouches(true);
    this.rawFingersPressedCur = 0;
  }

  protected override bool OnIsBoundToAxis(string axisName, InputRig rig)
  {
    for (int index = 0; index < Mathf.Min(this.maxFingers, 3); ++index)
    {
      if (this.multiFingerConfigs[index].binding.IsBoundToAxis(axisName, rig))
        return true;
    }
    return this.twistAnalogBinding.IsBoundToAxis(axisName, rig) || this.twistDeltaBinding.IsBoundToAxis(axisName, rig) || this.twistLeftDigitalBinding.IsBoundToAxis(axisName, rig) || this.twistRightDigitalBinding.IsBoundToAxis(axisName, rig) || this.pinchAnalogBinding.IsBoundToAxis(axisName, rig) || this.pinchDeltaBinding.IsBoundToAxis(axisName, rig) || this.pinchDigitalBinding.IsBoundToAxis(axisName, rig) || this.spreadDigitalBinding.IsBoundToAxis(axisName, rig) || this.pinchScrollDeltaBinding.IsBoundToAxis(axisName, rig) || this.twistScrollDeltaBinding.IsBoundToAxis(axisName, rig);
  }

  protected override bool OnIsBoundToKey(KeyCode key, InputRig rig)
  {
    for (int index = 0; index < Mathf.Min(this.maxFingers, 3); ++index)
    {
      if (this.multiFingerConfigs[index].binding.IsBoundToKey(key, rig))
        return true;
    }
    return this.twistAnalogBinding.IsBoundToKey(key, rig) || this.twistDeltaBinding.IsBoundToKey(key, rig) || this.twistLeftDigitalBinding.IsBoundToKey(key, rig) || this.twistRightDigitalBinding.IsBoundToKey(key, rig) || this.pinchAnalogBinding.IsBoundToKey(key, rig) || this.pinchDigitalBinding.IsBoundToKey(key, rig) || this.spreadDigitalBinding.IsBoundToKey(key, rig) || this.pinchScrollDeltaBinding.IsBoundToKey(key, rig) || this.twistScrollDeltaBinding.IsBoundToKey(key, rig);
  }

  public override bool IsUsingKeyForEmulation(KeyCode key)
  {
    return this.emuWithKeys && (key == this.emuKeyOneFinger || key == this.emuKeyTwoFingers || key == this.emuKeyThreeFingers || key == this.emuKeyPinch || key == this.emuKeySpread || key == this.emuKeyTwistL || key == this.emuKeyTwistR || key == this.emuKeySwipeU || key == this.emuKeySwipeR || key == this.emuKeySwipeD || key == this.emuKeySwipeL || key == this.emuMouseTwoFingersKey || key == this.emuMouseThreeFingersKey || key == this.emuMousePinchKey || key == this.emuMouseTwistKey);
  }

  protected override bool OnIsEmulatingTouches()
  {
    if (this.separateFingersAsEmuTouchesBinding.IsEmulatingTouches())
      return true;
    for (int index = 0; index < Mathf.Min(this.maxFingers, 3); ++index)
    {
      if (this.multiFingerConfigs[index].binding.IsEmulatingTouches())
        return true;
    }
    return false;
  }

  protected override bool OnIsEmulatingMousePosition()
  {
    for (int index = 0; index < Mathf.Min(this.maxFingers, 3); ++index)
    {
      if (this.multiFingerConfigs[index].binding.IsEmulatingMousePosition())
        return true;
    }
    return false;
  }

  protected override void OnGetSubBindingDescriptions(
    BindingDescriptionList descList,
    UnityEngine.Object undoObject,
    string parentMenuPath)
  {
    for (int index = 0; index < this.multiFingerConfigs.Length; ++index)
    {
      if (descList.addUnusedBindings || index + 1 <= this.maxFingers)
        descList.Add((InputBindingBase) this.multiFingerConfigs[index].binding, (index + 1).ToString() + "-Finger Touch", parentMenuPath, (UnityEngine.Object) this);
    }
    descList.Add((InputBindingBase) this.separateFingersAsEmuTouchesBinding, "Separate Fingers as Emu Touches", parentMenuPath, (UnityEngine.Object) this);
    if (!descList.addUnusedBindings && this.maxFingers < 2)
      return;
    descList.Add(this.pinchAnalogBinding, InputRig.InputSource.Analog, "Pinch (Analog)", parentMenuPath, (UnityEngine.Object) this);
    descList.Add(this.pinchDeltaBinding, InputRig.InputSource.NormalizedDelta, "Pinch (Analog)", parentMenuPath, (UnityEngine.Object) this);
    descList.Add((InputBindingBase) this.pinchDigitalBinding, "Pinch (Digital)", parentMenuPath, (UnityEngine.Object) this);
    descList.Add((InputBindingBase) this.spreadDigitalBinding, "Spread (Digital)", parentMenuPath, (UnityEngine.Object) this);
    descList.Add(this.twistAnalogBinding, InputRig.InputSource.Analog, "Twist (Analog)", parentMenuPath, (UnityEngine.Object) this);
    descList.Add(this.twistDeltaBinding, InputRig.InputSource.NormalizedDelta, "Twist (Analog)", parentMenuPath, (UnityEngine.Object) this);
    descList.Add((InputBindingBase) this.twistLeftDigitalBinding, "Twist Left (Digital)", parentMenuPath, (UnityEngine.Object) this);
    descList.Add((InputBindingBase) this.twistRightDigitalBinding, "Twist Right (Digital)", parentMenuPath, (UnityEngine.Object) this);
    descList.Add((InputBindingBase) this.pinchScrollDeltaBinding, "Pinch Scroll Delta", parentMenuPath, (UnityEngine.Object) this);
    descList.Add((InputBindingBase) this.twistScrollDeltaBinding, "Twist Scroll Delta", parentMenuPath, (UnityEngine.Object) this);
  }

  public void DrawMarkerGUI() => this.emulatedFingers.DrawMarkers();

  private void InitEmulatedFingers()
  {
    this.emulatedFingers = new SuperTouchZone.EmulatedFingerSystem(this);
  }

  private void ReleaseEmulatedFingers(bool cancel) => this.emulatedFingers.EndTouches(cancel);

  private void UpdateEmulatedFingers() => this.emulatedFingers.Update();

  public enum GestureDetectionOrder
  {
    TwistPinchSwipe,
    TwistSwipePinch,
    PinchTwistSwipe,
    PinchSwipeTwist,
    SwipeTwistPinch,
    SwipePinchTwist,
  }

  public enum EmuMouseAxis
  {
    X,
    Y,
  }

  protected class FingerState
  {
    public SuperTouchZone zone;
    public TouchObject touchObj;
    public TouchControl.TouchStartType touchStartType;
    public int emuTouchId;
    public TouchGestureBasicState touchScreen;
    public TouchGestureBasicState touchOriented;

    public FingerState(SuperTouchZone zone)
    {
      this.zone = zone;
      this.touchObj = (TouchObject) null;
      this.touchScreen = new TouchGestureBasicState();
      this.touchOriented = new TouchGestureBasicState();
      this.emuTouchId = -1;
    }

    public bool IsActive => this.touchObj != null;

    public bool IsControlledByMouse() => this.touchObj != null && this.touchObj.IsMouse();

    public void Reset()
    {
      this.touchScreen.Reset();
      this.touchOriented.Reset();
    }

    public void Update()
    {
      this.touchScreen.Update();
      this.touchOriented.Update();
    }

    public bool OnTouchStart(
      TouchObject touchObj,
      float delay,
      TouchControl.TouchStartType touchStartType)
    {
      if (this.touchObj != null)
        return false;
      this.touchObj = touchObj;
      this.touchStartType = touchStartType;
      Vector2 vector2 = touchStartType == TouchControl.TouchStartType.DirectPress ? touchObj.screenPosStart : touchObj.screenPosCur;
      this.touchScreen.OnTouchStart(vector2, touchObj.screenPosCur, delay, this.touchObj);
      this.touchOriented.OnTouchStart(this.zone.ScreenToOrientedPos(vector2, touchObj.cam), this.zone.ScreenToOrientedPos(touchObj.screenPosCur, touchObj.cam), delay, this.touchObj);
      return true;
    }

    public bool OnTouchEnd(TouchObject touchObj, TouchControl.TouchEndType touchEndType)
    {
      if (this.touchObj != touchObj || this.touchObj == null)
        return false;
      this.touchScreen.OnTouchEnd(touchObj.screenPosCur, touchEndType != 0);
      this.touchOriented.OnTouchEnd(this.zone.ScreenToOrientedPos(touchObj.screenPosCur, touchObj.cam), touchEndType != 0);
      this.touchObj = (TouchObject) null;
      return true;
    }

    public bool OnTouchMove(TouchObject touchObj)
    {
      if (this.touchObj != touchObj || this.touchObj == null)
        return false;
      this.touchScreen.OnTouchMove(touchObj.screenPosCur);
      this.touchOriented.OnTouchMove(this.zone.ScreenToOrientedPos(touchObj.screenPosCur, touchObj.cam));
      this.zone.CheckSwipeOff(touchObj, this.touchStartType);
      return true;
    }

    public bool OnTouchPressureChange(TouchObject touchObj)
    {
      if (this.touchObj != touchObj || this.touchObj == null)
        return false;
      this.touchScreen.OnTouchPressureChange(touchObj.GetPressure());
      this.touchOriented.OnTouchPressureChange(touchObj.GetPressure());
      return true;
    }

    public void ReleaseTouch(bool cancel)
    {
      if (this.touchObj != null)
      {
        this.touchObj.ReleaseControl((TouchControl) this.zone, cancel ? TouchControl.TouchEndType.Cancel : TouchControl.TouchEndType.Release);
        this.touchObj = (TouchObject) null;
      }
      this.touchScreen.OnTouchEnd(cancel);
      this.touchOriented.OnTouchEnd(cancel);
    }
  }

  [Serializable]
  public class MultiFingerTouchConfig
  {
    public TouchGestureStateBinding binding;
    public bool driveOtherControl;
    public TouchControl controlToDriveOnRawPress;
    public TouchControl controlToDriveOnNormalPress;
    public TouchControl controlToDriveOnLongPress;
    public TouchControl controlToDriveOnNormalPressSwipe;
    public TouchControl controlToDriveOnNormalPressSwipeU;
    public TouchControl controlToDriveOnNormalPressSwipeR;
    public TouchControl controlToDriveOnNormalPressSwipeD;
    public TouchControl controlToDriveOnNormalPressSwipeL;
    public TouchControl controlToDriveOnLongPressSwipe;
    public TouchControl controlToDriveOnLongPressSwipeU;
    public TouchControl controlToDriveOnLongPressSwipeR;
    public TouchControl controlToDriveOnLongPressSwipeD;
    public TouchControl controlToDriveOnLongPressSwipeL;
    public TouchGestureConfig touchConfig;
    public JoystickConfig swipeJoyConfig;

    public MultiFingerTouchConfig()
    {
      this.binding = new TouchGestureStateBinding();
      this.driveOtherControl = false;
      this.touchConfig = new TouchGestureConfig();
      this.swipeJoyConfig = new JoystickConfig();
    }
  }

  protected class MultiFingerTouch
  {
    private SuperTouchZone zone;
    public TouchGestureState touchScreen;
    public TouchGestureState touchOriented;
    public float quietModeElapsed;
    private SuperTouchZone.FingerState[] fingers;
    public bool active;
    public bool quietMode;
    private Vector2 posStartScreen;
    private Vector2 posStartOriented;
    private Vector2 posCurScreen;
    private Vector2 posCurOriented;
    private bool controlledByMouse;
    private JoystickState swipeJoyState;
    private SuperTouchZone.MultiFingerTouchConfig config;
    private TouchObject drivingTouch;

    public MultiFingerTouch(int fingerCount, SuperTouchZone zone)
    {
      this.zone = zone;
      this.touchScreen = new TouchGestureState();
      this.touchOriented = new TouchGestureState();
      this.fingers = new SuperTouchZone.FingerState[fingerCount];
      this.drivingTouch = new TouchObject();
      this.swipeJoyState = new JoystickState((JoystickConfig) null);
      this.Reset();
    }

    public void Init(SuperTouchZone.MultiFingerTouchConfig config)
    {
      this.config = config;
      this.touchScreen.SetConfig(config?.touchConfig);
      this.touchOriented.SetConfig(config?.touchConfig);
      this.touchScreen.SetThresholds((TouchGestureThresholds) this.zone.GetThresholds());
      this.touchOriented.SetThresholds((TouchGestureThresholds) this.zone.GetThresholds());
      this.swipeJoyState.config = config.swipeJoyConfig;
    }

    public int GetFingerCount() => this.fingers.Length;

    public SuperTouchZone.FingerState GetFinger(int i) => this.fingers[i];

    public bool IsActive() => this.active;

    public bool IsQuiet() => this.quietMode;

    public void Reset()
    {
      this.touchScreen.Reset();
      this.touchOriented.Reset();
      this.swipeJoyState.Reset();
      this.active = false;
      this.quietMode = false;
    }

    public void EndDrivingTouch(bool cancel) => this.drivingTouch.End(cancel);

    public void SyncToRig()
    {
      if (this.config == null)
        return;
      this.config.binding.SyncTouchState(this.touchScreen, this.touchOriented, this.swipeJoyState, this.zone.rig);
    }

    public void Start(
      SuperTouchZone.FingerState[] fingers,
      Vector2 startScreenPos,
      Vector2 startOrientedPos,
      bool quietMode,
      float quietAlreadyElapsed)
    {
      this.controlledByMouse = true;
      for (int index = 0; index < this.fingers.Length; ++index)
      {
        this.fingers[index] = fingers[index];
        if (!this.fingers[index].IsControlledByMouse())
          this.controlledByMouse = false;
      }
      this.active = true;
      this.quietMode = quietMode;
      this.quietModeElapsed = quietAlreadyElapsed;
      this.posStartScreen = startScreenPos;
      this.posStartOriented = startOrientedPos;
      this.posCurScreen = startScreenPos;
      this.posCurOriented = startOrientedPos;
      if (quietMode)
        return;
      this.touchScreen.OnTouchStart(startScreenPos, startScreenPos, 0.0f, this.controlledByMouse, false, 1f);
      this.touchOriented.OnTouchStart(startOrientedPos, startOrientedPos, 0.0f, this.controlledByMouse, false, 1f);
    }

    public void End(bool cancel)
    {
      if (!this.active)
        return;
      this.active = false;
      this.touchScreen.OnTouchEnd(cancel || this.quietMode);
      this.touchOriented.OnTouchEnd(cancel || this.quietMode);
    }

    public void EndAndReport()
    {
      if (!this.active)
        return;
      if (this.quietMode)
        this.StartOfficially();
      this.active = false;
      this.touchScreen.OnTouchEnd(false);
      this.touchOriented.OnTouchEnd(false);
    }

    public void SetPos(Vector2 screenPos, Vector2 orientedPos)
    {
      this.posCurScreen = screenPos;
      this.posCurOriented = orientedPos;
    }

    private bool IsPotentialTapPossible() => this.active && this.quietMode;

    public void CancelTap()
    {
      this.touchOriented.CancelTap();
      this.touchScreen.CancelTap();
    }

    public void DisableTapUntilRelease()
    {
      this.touchOriented.DisableTapUntilRelease();
      this.touchScreen.DisableTapUntilRelease();
    }

    public void StartOfficially()
    {
      if (!this.active || !this.quietMode)
        return;
      this.quietMode = false;
      this.touchScreen.OnTouchStart(this.posStartScreen, this.posCurScreen, this.quietModeElapsed, this.controlledByMouse, false, 1f);
      this.touchOriented.OnTouchStart(this.posStartOriented, this.posCurOriented, this.quietModeElapsed, this.controlledByMouse, false, 1f);
    }

    public void Update()
    {
      this.touchScreen.HoldDelayedEvents(this.IsPotentialTapPossible());
      this.touchOriented.HoldDelayedEvents(this.IsPotentialTapPossible());
      if (this.active)
      {
        for (int index = 0; index < this.fingers.Length; ++index)
        {
          if (!this.fingers[index].touchScreen.PressedRaw())
          {
            this.EndAndReport();
            break;
          }
          if (this.fingers[index].touchScreen.Moved(this.zone.GetThresholds().tapMoveThreshPxSq))
          {
            this.touchScreen.MarkAsNonStatic();
            this.touchOriented.MarkAsNonStatic();
            if (this.quietMode)
              this.StartOfficially();
          }
        }
        if (this.active)
        {
          if (this.quietMode)
          {
            this.quietModeElapsed += CFUtils.realDeltaTime;
            if ((double) this.quietModeElapsed > (double) this.zone.strictMultiTouchTime)
              this.StartOfficially();
          }
          else
          {
            this.touchScreen.OnTouchMove(this.posCurScreen);
            this.touchOriented.OnTouchMove(this.posCurOriented);
          }
        }
      }
      this.touchScreen.Update();
      this.touchOriented.Update();
      if (this.config == null)
        return;
      if (this.touchOriented.PressedRaw() && this.touchScreen.Swiped())
        this.swipeJoyState.ApplyUnclampedVec(this.touchOriented.GetSwipeVecSmooth() / this.zone.GetThresholds().swipeJoystickRadPx);
      this.swipeJoyState.Update();
      if (this.drivingTouch.IsOn())
      {
        if (!this.touchScreen.PressedRaw())
          this.drivingTouch.End(false);
        else
          this.drivingTouch.MoveIfNeeded(this.touchScreen.GetCurPosRaw(), this.zone.GetCamera());
      }
      else
      {
        if (!this.config.driveOtherControl)
          return;
        if ((UnityEngine.Object) this.config.controlToDriveOnRawPress != (UnityEngine.Object) null)
        {
          if (!this.touchScreen.JustPressedRaw())
            return;
          this.StartDrivingControl(this.config.controlToDriveOnRawPress);
        }
        else if (this.touchOriented.PressedLong())
        {
          if ((UnityEngine.Object) this.config.controlToDriveOnLongPressSwipeU != (UnityEngine.Object) null || (UnityEngine.Object) this.config.controlToDriveOnLongPressSwipeD != (UnityEngine.Object) null || (UnityEngine.Object) this.config.controlToDriveOnLongPressSwipeR != (UnityEngine.Object) null || (UnityEngine.Object) this.config.controlToDriveOnLongPressSwipeL != (UnityEngine.Object) null)
          {
            if (this.touchOriented.GetSwipeDirState4().GetCur() != Dir.N)
            {
              switch (this.touchOriented.GetSwipeDirState4().GetCur())
              {
                case Dir.U:
                  this.StartDrivingControl(this.config.controlToDriveOnLongPressSwipeU);
                  break;
                case Dir.R:
                  this.StartDrivingControl(this.config.controlToDriveOnLongPressSwipeR);
                  break;
                case Dir.D:
                  this.StartDrivingControl(this.config.controlToDriveOnLongPressSwipeD);
                  break;
                case Dir.L:
                  this.StartDrivingControl(this.config.controlToDriveOnLongPressSwipeL);
                  break;
              }
            }
          }
          else if ((UnityEngine.Object) this.config.controlToDriveOnLongPressSwipe != (UnityEngine.Object) null && this.touchOriented.Swiped())
            this.StartDrivingControl(this.config.controlToDriveOnLongPressSwipe);
          if (!((UnityEngine.Object) this.config.controlToDriveOnLongPress != (UnityEngine.Object) null))
            return;
          this.StartDrivingControl(this.config.controlToDriveOnLongPress);
        }
        else
        {
          if (!this.touchOriented.PressedNormal())
            return;
          if ((UnityEngine.Object) this.config.controlToDriveOnNormalPressSwipeU != (UnityEngine.Object) null || (UnityEngine.Object) this.config.controlToDriveOnNormalPressSwipeD != (UnityEngine.Object) null || (UnityEngine.Object) this.config.controlToDriveOnNormalPressSwipeR != (UnityEngine.Object) null || (UnityEngine.Object) this.config.controlToDriveOnNormalPressSwipeL != (UnityEngine.Object) null)
          {
            if (this.touchOriented.PressedNormal() && this.touchOriented.GetSwipeDirState4().GetCur() != Dir.N)
            {
              switch (this.touchOriented.GetSwipeDirState4().GetCur())
              {
                case Dir.U:
                  this.StartDrivingControl(this.config.controlToDriveOnNormalPressSwipeU);
                  break;
                case Dir.R:
                  this.StartDrivingControl(this.config.controlToDriveOnNormalPressSwipeR);
                  break;
                case Dir.D:
                  this.StartDrivingControl(this.config.controlToDriveOnNormalPressSwipeD);
                  break;
                case Dir.L:
                  this.StartDrivingControl(this.config.controlToDriveOnNormalPressSwipeL);
                  break;
              }
            }
          }
          else if ((UnityEngine.Object) this.config.controlToDriveOnNormalPressSwipe != (UnityEngine.Object) null && this.touchOriented.PressedNormal() && this.touchOriented.Swiped())
            this.StartDrivingControl(this.config.controlToDriveOnNormalPressSwipe);
          if (!((UnityEngine.Object) this.config.controlToDriveOnNormalPress != (UnityEngine.Object) null) || !this.touchScreen.PressedNormal())
            return;
          this.StartDrivingControl(this.config.controlToDriveOnNormalPress);
        }
      }
    }

    private void StartDrivingControl(TouchControl c)
    {
      if ((UnityEngine.Object) c == (UnityEngine.Object) null || !c.IsActive() || this.drivingTouch.IsOn())
        return;
      this.drivingTouch.Start(this.touchScreen.GetStartPos(), this.touchScreen.GetCurPosRaw(), this.zone.GetCamera(), false, false, 1f);
      if (c.OnTouchStart(this.drivingTouch, (TouchControl) this.zone, TouchControl.TouchStartType.ProxyPress))
        return;
      this.drivingTouch.End(true);
    }
  }

  private class EmulatedFingerObject : TouchObject
  {
    public Vector2 emuPos;
    public SuperTouchZone parentZone;

    public EmulatedFingerObject(SuperTouchZone parentZone) => this.parentZone = parentZone;
  }

  private class EmulatedFingerSystem
  {
    public SuperTouchZone.EmulatedFingerObject[] fingers;
    private SuperTouchZone zone;
    private TouchObject mouseTouchObj;
    private Vector2 lastMousePos;
    private int curFingerNum;
    private Vector2 centerPos;
    private float twistCur;
    private float pinchDistCur;

    public EmulatedFingerSystem(SuperTouchZone zone)
    {
      this.zone = zone;
      this.fingers = new SuperTouchZone.EmulatedFingerObject[3];
      for (int index = 0; index < this.fingers.Length; ++index)
        this.fingers[index] = new SuperTouchZone.EmulatedFingerObject(zone);
    }

    public void EndMouseAndTouches(bool cancel)
    {
      if (this.mouseTouchObj != null)
      {
        this.mouseTouchObj.ReleaseControl((TouchControl) this.zone, cancel ? TouchControl.TouchEndType.Cancel : TouchControl.TouchEndType.Release);
        this.mouseTouchObj = (TouchObject) null;
      }
      this.EndTouches(cancel);
    }

    public void EndTouches(bool cancel)
    {
      this.curFingerNum = 0;
      for (int index = 0; index < this.fingers.Length; ++index)
        this.fingers[index].End(cancel);
    }

    public bool OnSystemTouchStart(
      TouchObject touchObj,
      TouchControl sender,
      TouchControl.TouchStartType touchStartType)
    {
      if ((UnityEngine.Object) sender != (UnityEngine.Object) null && (UnityEngine.Object) sender != (UnityEngine.Object) this.zone || this.mouseTouchObj != null || touchObj is SuperTouchZone.EmulatedFingerObject emulatedFingerObject && (UnityEngine.Object) emulatedFingerObject.parentZone == (UnityEngine.Object) this.zone)
        return false;
      this.EndTouches(false);
      this.mouseTouchObj = touchObj;
      this.mouseTouchObj.AddControl((TouchControl) this.zone);
      int num = Input.GetKey(this.zone.emuMouseTwoFingersKey) || Input.GetKey(this.zone.emuMouseTwistKey) || Input.GetKey(this.zone.emuMousePinchKey) ? 2 : (Input.GetKey(this.zone.emuMouseThreeFingersKey) ? 3 : 1);
      this.lastMousePos = touchObj.screenPosCur;
      this.twistCur = 0.0f;
      this.pinchDistCur = 0.25f * (float) Mathf.Min(Screen.width, Screen.height);
      this.StartTouches(num, this.lastMousePos, touchObj.IsMouse());
      return true;
    }

    public bool OnSystemTouchEnd(TouchObject touchObj, TouchControl.TouchEndType touchEndType)
    {
      if (this.mouseTouchObj == null || this.mouseTouchObj != touchObj)
        return false;
      this.mouseTouchObj = (TouchObject) null;
      this.EndTouches(touchEndType != 0);
      return true;
    }

    public bool OnSystemTouchMove(TouchObject touchObj)
    {
      return this.mouseTouchObj != null && this.mouseTouchObj == touchObj;
    }

    public void StartTouches(int num, Vector2 center, bool isMouse)
    {
      this.EndTouches(false);
      if (num > this.fingers.Length)
        num = this.fingers.Length;
      this.curFingerNum = num;
      this.centerPos = center;
      for (int fingerId = 0; fingerId < num; ++fingerId)
      {
        SuperTouchZone.EmulatedFingerObject finger = this.fingers[fingerId];
        finger.emuPos = this.GetFingerPos(fingerId);
        finger.Start(finger.emuPos, finger.emuPos, this.zone.GetCamera(), isMouse, false, 1f);
        this.zone.OnTouchStart((TouchObject) finger, (TouchControl) null, TouchControl.TouchStartType.DirectPress);
      }
    }

    public void Update()
    {
      float num1 = (float) Mathf.Min(Screen.width, Screen.height);
      if (this.mouseTouchObj != null)
      {
        Vector2 vector2 = this.mouseTouchObj.screenPosCur - this.lastMousePos;
        this.lastMousePos = this.mouseTouchObj.screenPosCur;
        bool key = Input.GetKey(this.zone.emuMouseTwistKey);
        bool flag1 = Input.GetKey(this.zone.emuMousePinchKey);
        if (this.zone.emuMousePinchAxis == this.zone.emuMouseTwistAxis)
          flag1 = false;
        bool flag2 = Input.GetKey(this.zone.emuMouseTwoFingersKey) || Input.GetKey(this.zone.emuMouseThreeFingersKey) || !key && !flag1;
        if (key)
          this.twistCur += vector2[(int) this.zone.emuMouseTwistAxis] * (90f / Mathf.Max(30f, this.zone.mouseEmuTwistScreenFactor * num1));
        if (flag1)
          this.pinchDistCur += vector2[(int) this.zone.emuMousePinchAxis];
        if (flag2)
          this.centerPos += vector2;
      }
      else
      {
        Vector2 vector2 = new Vector2((float) ((Input.GetKey(this.zone.emuKeySwipeR) ? 1 : 0) + (Input.GetKey(this.zone.emuKeySwipeL) ? -1 : 0)), (float) ((Input.GetKey(this.zone.emuKeySwipeU) ? 1 : 0) + (Input.GetKey(this.zone.emuKeySwipeD) ? -1 : 0)));
        float f1 = (float) ((Input.GetKey(this.zone.emuKeyPinch) ? -1 : 0) + (Input.GetKey(this.zone.emuKeySpread) ? 1 : 0));
        float f2 = (float) ((Input.GetKey(this.zone.emuKeyTwistL) ? -1 : 0) + (Input.GetKey(this.zone.emuKeyTwistR) ? 1 : 0));
        if (this.curFingerNum == 0)
        {
          int num2 = 0;
          if ((double) vector2.sqrMagnitude > 9.9999997473787516E-05 || Input.GetKey(this.zone.emuKeyOneFinger))
            num2 = 1;
          else if ((double) Mathf.Abs(f1) > 9.9999997473787516E-05 || (double) Mathf.Abs(f2) > 1.0 / 1000.0 || Input.GetKey(this.zone.emuKeyTwoFingers))
            num2 = 2;
          else if (Input.GetKey(this.zone.emuKeyThreeFingers))
            num2 = 3;
          this.StartTouches(num2, this.zone.GetScreenSpaceCenter(this.zone.GetCamera()), false);
        }
        else if ((double) vector2.sqrMagnitude < 9.9999997473787516E-05 && (double) Mathf.Abs(f1) < 9.9999997473787516E-05 && (double) Mathf.Abs(f2) < 1.0 / 1000.0 && (this.curFingerNum == 1 ? (!Input.GetKey(this.zone.emuKeyOneFinger) ? 1 : 0) : (this.curFingerNum == 2 ? (!Input.GetKey(this.zone.emuKeyTwoFingers) ? 1 : 0) : (this.curFingerNum == 3 ? (!Input.GetKey(this.zone.emuKeyThreeFingers) ? 1 : 0) : 1))) != 0)
        {
          this.EndTouches(false);
        }
        else
        {
          this.centerPos += vector2 * (num1 * this.zone.emuKeySwipeSpeed * CFUtils.realDeltaTime);
          this.pinchDistCur += f1 * (num1 * this.zone.emuKeyPinchSpeed * CFUtils.realDeltaTime);
          this.pinchDistCur = Mathf.Clamp(this.pinchDistCur, num1 * 0.1f, num1 * 0.9f);
          this.twistCur += f2 * this.zone.emuKeyTwistSpeed * CFUtils.realDeltaTime;
        }
      }
      this.pinchDistCur = Mathf.Clamp(this.pinchDistCur, num1 * 0.1f, num1 * 0.9f);
      for (int fingerId = 0; fingerId < this.fingers.Length; ++fingerId)
      {
        SuperTouchZone.EmulatedFingerObject finger = this.fingers[fingerId];
        finger.emuPos = this.GetFingerPos(fingerId);
        if (finger.IsOn())
          finger.MoveIfNeeded(finger.emuPos, this.zone.GetCamera());
      }
    }

    public void DrawMarkers()
    {
      Texture2D image1 = (Texture2D) null;
      Texture2D image2 = (Texture2D) null;
      Texture2D image3 = (Texture2D) null;
      if ((UnityEngine.Object) TouchMarkerGUI.mInst != (UnityEngine.Object) null)
      {
        image1 = TouchMarkerGUI.mInst.fingerMarker;
        image2 = TouchMarkerGUI.mInst.pinchHintMarker;
        image3 = TouchMarkerGUI.mInst.twistHintMarker;
      }
      if ((UnityEngine.Object) image1 == (UnityEngine.Object) null || (UnityEngine.Object) image2 == (UnityEngine.Object) null || (UnityEngine.Object) image3 == (UnityEngine.Object) null)
        return;
      float num1 = 32f;
      Matrix4x4 matrix = GUI.matrix;
      Color color = GUI.color;
      if (this.curFingerNum > 1)
      {
        int num2 = Input.GetKey(this.zone.emuMouseTwistKey) ? 1 : 0;
        bool flag = Input.GetKey(this.zone.emuMousePinchKey);
        if (this.zone.emuMousePinchAxis == this.zone.emuMouseTwistAxis)
          flag = false;
        float a1 = 0.6f;
        float a2 = 0.6f;
        if ((num2 & (flag ? 1 : 0)) != 0)
        {
          float num3 = Time.unscaledTime / 2f;
          a1 *= Mathf.Clamp01(Mathf.Sin((float) ((double) num3 * 2.0 * 3.1415927410125732)));
          a2 *= Mathf.Clamp01(Mathf.Sin((float) (((double) num3 + 0.5) * 2.0 * 3.1415927410125732)));
        }
        float num4 = 128f;
        Rect position = new Rect((float) (-(double) num4 * 0.5), (float) (-(double) num4 * 0.5), num4, num4);
        Vector2 centerPos = this.centerPos;
        centerPos.y = (float) Screen.height - centerPos.y;
        if (num2 != 0)
        {
          GUI.color = new Color(1f, 1f, 1f, a1);
          GUI.matrix = Matrix4x4.TRS((Vector3) centerPos, Quaternion.Euler(0.0f, 0.0f, this.zone.emuMouseTwistAxis == SuperTouchZone.EmuMouseAxis.Y ? -90f : 0.0f), Vector3.one);
          GUI.DrawTexture(position, (Texture) image3, ScaleMode.ScaleToFit);
        }
        if (flag)
        {
          GUI.color = new Color(1f, 1f, 1f, a2);
          GUI.matrix = Matrix4x4.TRS((Vector3) centerPos, Quaternion.Euler(0.0f, 0.0f, this.zone.emuMousePinchAxis == SuperTouchZone.EmuMouseAxis.Y ? -90f : 0.0f), Vector3.one);
          GUI.DrawTexture(position, (Texture) image2, ScaleMode.ScaleToFit);
        }
      }
      GUI.color = new Color(1f, 1f, 1f, 0.5f);
      for (int fingerId = 0; fingerId < this.fingers.Length; ++fingerId)
      {
        if (this.fingers[fingerId].IsOn())
        {
          Vector2 emuPos = this.fingers[fingerId].emuPos;
          emuPos.y = (float) Screen.height - emuPos.y;
          GUI.matrix = Matrix4x4.TRS((Vector3) emuPos, Quaternion.Euler(0.0f, 0.0f, this.GetFingerAngle(fingerId)), Vector3.one);
          GUI.DrawTexture(new Rect((float) -((double) num1 * 0.5), -num1, num1, num1), (Texture) image1);
        }
      }
      GUI.color = color;
      GUI.matrix = matrix;
    }

    private Vector2 GetFingerPos(int fingerId)
    {
      if (this.curFingerNum <= 1)
        return this.centerPos;
      float num = this.pinchDistCur * 0.5f;
      float f = this.GetFingerAngle(fingerId) * ((float) Math.PI / 180f);
      return this.centerPos + new Vector2(Mathf.Sin(f), Mathf.Cos(f)) * num;
    }

    private float GetFingerAngle(int fingerId)
    {
      return this.curFingerNum <= 1 ? 0.0f : (float) (360.0 * ((double) fingerId / (double) this.curFingerNum)) + this.twistCur;
    }
  }
}
