// Decompiled with JetBrains decompiler
// Type: ControlFreak2.DynamicTouchControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2.Internal;
using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

public abstract class DynamicTouchControl : TouchControl
{
  public bool fadeOutWhenReleased = true;
  public bool startFadedOut;
  public float fadeOutTargetAlpha;
  public float fadeInDuration = 0.2f;
  public float fadeOutDelay = 0.5f;
  public float fadeOutDuration = 0.5f;
  public bool centerOnDirectTouch = true;
  public bool centerOnIndirectTouch = true;
  public bool centerWhenFollowing;
  public bool stickyMode;
  public bool clampInsideRegion = true;
  public bool clampInsideCanvas = true;
  public bool returnToStartingPosition;
  public Vector2 directInitialVector;
  public Vector2 indirectInitialVector;
  public float touchSmoothing;
  [Tooltip("Stick's origin smoothing - the higher the value, the slower the movement.")]
  [Range(0.0f, 1f)]
  public float originSmoothTime = 0.5f;
  private const float ORIGIN_ANIM_MAX_TIME = 0.2f;
  public DynamicRegion targetDynamicRegion;
  protected bool linkedToDynamicRegion;
  protected bool touchStartedByRegion;
  protected TouchControl.TouchStartType touchStartType;
  private bool useDynamicRegion = true;
  protected TouchGestureBasicState touchStateOriented;
  protected TouchGestureBasicState touchStateScreen;
  protected TouchGestureBasicState touchStateWorld;
  protected TouchObject touchObj;
  private RectTransform initialRectCopy;
  private Vector3 originPos;
  private Vector3 originStartPos;
  private bool originAnimOn;
  private float originAnimElapsed;
  private bool dynamicIsFadingOut;
  private bool dynamicAlphaAnimOn;
  private bool dynamicWaitingToFadeOut;
  private float dynamicAlphaAnimDur;
  private float dynamicAlphaAnimElapsed;
  private float dynamicFadeOutDelayElapsed;
  private float dynamicAlphaCur;
  private float dynamicAlphaStart;
  private float dynamicAlphaTarget;
  private GameObject initialRectCopyGo;
  private Vector2 initialAnchorMax;
  private Vector2 initialAnchorMin;
  private Vector2 initialOffsetMin;
  private Vector2 initialOffsetMax;
  private Vector2 initialPivot;
  private Vector3 initialAnchoredPosition3D;
  public Action StartTouchAction;

  public bool UseDynamicRegion
  {
    set
    {
      this.useDynamicRegion = value;
      this.SetOriginPos(this.GetDefaultPos(), false);
      if (value)
        return;
      this.SetDynamicAlpha(1f, 0.0f);
    }
    get => this.useDynamicRegion;
  }

  public TouchGestureBasicState TouchStateScreen => this.touchStateScreen;

  public TouchGestureBasicState TouchStateOriented => this.touchStateOriented;

  public TouchGestureBasicState TouchStateWorld => this.touchStateWorld;

  public DynamicTouchControl()
  {
    this.touchStateScreen = new TouchGestureBasicState();
    this.touchStateWorld = new TouchGestureBasicState();
    this.touchStateOriented = new TouchGestureBasicState();
    this.directInitialVector = Vector2.zero;
    this.indirectInitialVector = Vector2.zero;
    this.startFadedOut = true;
    this.fadeOutWhenReleased = true;
    this.touchSmoothing = 0.1f;
  }

  protected override void OnInitControl()
  {
    this.SetTargetDynamicRegion(this.targetDynamicRegion);
    this.SetTouchSmoothing(this.touchSmoothing);
    this.StoreDefaultPos();
  }

  public override void ResetControl()
  {
    if (this.CanFadeOut() && this.startFadedOut && !CFUtils.editorStopped)
      this.DynamicFadeOut(false);
    else
      this.DynamicWakeUp(false);
  }

  public override void InvalidateHierarchy()
  {
    base.InvalidateHierarchy();
    this.StoreDefaultPos();
  }

  public bool Pressed() => this.touchStateWorld.PressedRaw();

  public bool JustPressed() => this.touchStateWorld.JustPressedRaw();

  public bool JustReleased() => this.touchStateWorld.JustReleasedRaw();

  public bool IsTouchPressureSensitive()
  {
    return this.touchStateWorld.PressedRaw() && this.touchStateWorld.IsPressureSensitive();
  }

  public float GetTouchPressure()
  {
    return !this.touchStateWorld.PressedRaw() ? 0.0f : this.touchStateWorld.GetPressure();
  }

  public void SetTouchSmoothing(float smTime)
  {
    this.touchSmoothing = Mathf.Clamp01(smTime);
    this.touchStateWorld.SetSmoothingTime(this.touchSmoothing * 0.1f);
    this.touchStateOriented.SetSmoothingTime(this.touchSmoothing * 0.1f);
    this.touchStateScreen.SetSmoothingTime(this.touchSmoothing * 0.1f);
  }

  public void SetTargetDynamicRegion(DynamicRegion targetDynamicRegion)
  {
    this.targetDynamicRegion = targetDynamicRegion;
    if (!((UnityEngine.Object) targetDynamicRegion != (UnityEngine.Object) null) || !targetDynamicRegion.CanBeUsed())
      return;
    targetDynamicRegion.SetTargetControl(this);
  }

  public void OnLinkToDynamicRegion(DynamicRegion dynRegion)
  {
    this.linkedToDynamicRegion = (UnityEngine.Object) dynRegion != (UnityEngine.Object) null && (UnityEngine.Object) dynRegion == (UnityEngine.Object) this.targetDynamicRegion;
  }

  public DynamicRegion GetDynamicRegion()
  {
    return !this.linkedToDynamicRegion || !this.useDynamicRegion ? (DynamicRegion) null : this.targetDynamicRegion;
  }

  public bool IsInDynamicMode() => (UnityEngine.Object) this.GetDynamicRegion() != (UnityEngine.Object) null;

  public float GetDynamicAlpha() => this.dynamicAlphaCur;

  public override float GetAlpha() => this.GetDynamicAlpha() * base.GetAlpha();

  private void SetDynamicAlpha(float alpha, float animDur)
  {
    if ((double) animDur > 1.0 / 1000.0)
    {
      this.dynamicAlphaAnimDur = animDur;
      this.dynamicAlphaStart = this.dynamicAlphaCur;
      this.dynamicAlphaTarget = alpha;
      this.dynamicAlphaAnimElapsed = 0.0f;
      this.dynamicAlphaAnimOn = true;
    }
    else
    {
      this.dynamicAlphaAnimOn = false;
      this.dynamicAlphaAnimElapsed = 0.0f;
      this.dynamicAlphaCur = this.dynamicAlphaTarget = this.dynamicAlphaStart = alpha;
    }
  }

  private void DynamicWakeUp(bool animate)
  {
    this.dynamicIsFadingOut = false;
    this.dynamicWaitingToFadeOut = false;
    this.SetDynamicAlpha(1f, animate ? this.fadeInDuration : 0.0f);
  }

  private void DynamicFadeOut(bool animate)
  {
    if (!animate)
    {
      this.dynamicIsFadingOut = true;
      this.dynamicWaitingToFadeOut = false;
      this.dynamicFadeOutDelayElapsed = 0.0f;
      this.SetDynamicAlpha(this.fadeOutTargetAlpha, 0.0f);
    }
    else
    {
      if (this.dynamicIsFadingOut)
        return;
      this.dynamicIsFadingOut = true;
      this.dynamicWaitingToFadeOut = true;
      this.dynamicFadeOutDelayElapsed = 0.0f;
    }
  }

  private bool CanFadeOut() => this.fadeOutWhenReleased && this.IsInDynamicMode();

  private void UpdateDynamicAlpha()
  {
    if (this.dynamicAlphaAnimOn)
    {
      this.dynamicAlphaAnimElapsed += CFUtils.realDeltaTime;
      if ((double) this.dynamicAlphaAnimElapsed > (double) this.dynamicAlphaAnimDur)
      {
        this.dynamicAlphaAnimOn = false;
        this.dynamicAlphaCur = this.dynamicAlphaTarget;
      }
      else
        this.dynamicAlphaCur = Mathf.Lerp(this.dynamicAlphaStart, this.dynamicAlphaTarget, this.dynamicAlphaAnimElapsed / this.dynamicAlphaAnimDur);
    }
    if (!this.dynamicIsFadingOut || !this.dynamicWaitingToFadeOut)
      return;
    this.dynamicFadeOutDelayElapsed += CFUtils.realDeltaTime;
    if ((double) this.dynamicFadeOutDelayElapsed < (double) this.fadeOutDelay)
      return;
    this.dynamicWaitingToFadeOut = false;
    this.SetDynamicAlpha(this.fadeOutTargetAlpha, this.fadeOutDuration);
  }

  public override void SetWorldPos(Vector2 pos2D)
  {
    this.SetOriginPos((Vector3) pos2D, false);
    this.StoreDefaultPos();
  }

  protected void SetOriginPos(Vector3 pos, bool animate)
  {
    this.originPos = pos;
    if (animate)
    {
      this.originStartPos = this.GetWorldPos();
      this.originAnimOn = true;
      this.originAnimElapsed = 0.0f;
    }
    else
    {
      this.SetWorldPosRaw((Vector2) this.originPos);
      this.originStartPos = this.originPos;
      this.originAnimOn = false;
    }
  }

  protected void SetOriginPos(Vector3 pos) => this.SetOriginPos(pos, true);

  protected Vector2 GetOriginOffset() => (Vector2) (this.transform.position - this.originPos);

  protected void UpdateOriginAnimation()
  {
    if (!this.originAnimOn)
      return;
    this.originAnimElapsed += CFUtils.realDeltaTime;
    if ((double) this.originAnimElapsed >= (double) this.originSmoothTime * 0.20000000298023224)
    {
      this.originAnimOn = false;
      this.SetWorldPosRaw((Vector2) this.originPos);
    }
    else
      this.SetWorldPosRaw((Vector2) Vector3.Lerp(this.originStartPos, this.originPos, this.originAnimElapsed / (this.originSmoothTime * 0.2f)));
  }

  protected void StoreDefaultPos()
  {
    if (CFUtils.editorStopped)
      return;
    if ((UnityEngine.Object) this.initialRectCopyGo == (UnityEngine.Object) null)
      this.initialRectCopyGo = new GameObject(this.name + "_INITIAL_POS", new System.Type[1]
      {
        typeof (InitialPosPlaceholder)
      });
    RectTransform component = this.GetComponent<RectTransform>();
    this.initialRectCopyGo.transform.SetParent(component.parent, false);
    this.initialRectCopy = this.initialRectCopyGo.GetComponent<RectTransform>();
    this.initialRectCopyGo.hideFlags = HideFlags.HideAndDontSave;
    this.initialAnchorMin = component.anchorMin;
    this.initialAnchorMax = component.anchorMax;
    this.initialOffsetMin = component.offsetMin;
    this.initialOffsetMax = component.offsetMax;
    this.initialAnchoredPosition3D = component.anchoredPosition3D;
    this.initialPivot = component.pivot;
    this.SetupInitialRectPosition();
  }

  private void SetupInitialRectPosition()
  {
    if ((UnityEngine.Object) this.initialRectCopy == (UnityEngine.Object) null)
      return;
    this.initialRectCopy.anchoredPosition3D = this.initialAnchoredPosition3D;
    this.initialRectCopy.anchorMin = this.initialAnchorMin;
    this.initialRectCopy.anchorMax = this.initialAnchorMax;
    this.initialRectCopy.offsetMin = this.initialOffsetMin;
    this.initialRectCopy.offsetMax = this.initialOffsetMax;
    this.initialRectCopy.pivot = this.initialPivot;
  }

  protected Vector3 GetDefaultPos()
  {
    return !((UnityEngine.Object) this.initialRectCopy == (UnityEngine.Object) null) ? this.initialRectCopy.position : this.transform.position;
  }

  public void RefreshDefaultPos() => this.StoreDefaultPos();

  protected override void OnDestroyControl()
  {
    this.ResetControl();
    if (!((UnityEngine.Object) this.initialRectCopyGo != (UnityEngine.Object) null))
      return;
    UnityEngine.Object.Destroy((UnityEngine.Object) this.initialRectCopyGo);
  }

  protected override void OnUpdateControl()
  {
    if (this.touchObj != null && (UnityEngine.Object) this.rig != (UnityEngine.Object) null)
      this.rig.WakeTouchControlsUp();
    this.UpdateDynamicAlpha();
    this.touchStateWorld.Update();
    this.touchStateScreen.Update();
    this.touchStateOriented.Update();
    if (this.touchStateScreen.JustPressedRaw())
    {
      this.DynamicWakeUp(true);
      if (!this.IsInDynamicMode())
      {
        this.SetOriginPos(this.GetWorldPos(), false);
      }
      else
      {
        bool flag = (double) this.GetDynamicAlpha() < 1.0 / 1000.0;
        if (!this.centerOnDirectTouch && !this.touchStartedByRegion)
        {
          this.SetOriginPos(this.GetWorldPos(), false);
        }
        else
        {
          Vector2 vector2 = this.touchStateWorld.GetStartPos();
          if (this.touchStartedByRegion)
          {
            if (this.indirectInitialVector != Vector2.zero)
              vector2 -= this.NormalizedToWorldOffset(this.indirectInitialVector);
          }
          else if (this.directInitialVector != Vector2.zero)
            vector2 -= this.NormalizedToWorldOffset(this.directInitialVector);
          if (!flag && !this.centerOnIndirectTouch)
            vector2 = (Vector2) this.GetFollowPos((Vector3) vector2, (Vector3) Vector2.zero);
          if (this.clampInsideRegion && (UnityEngine.Object) this.GetDynamicRegion() != (UnityEngine.Object) null)
            vector2 = (Vector2) this.ClampInsideOther((Vector3) vector2, (TouchControl) this.GetDynamicRegion());
          if (this.clampInsideCanvas && (UnityEngine.Object) this.canvas != (UnityEngine.Object) null)
            vector2 = (Vector2) this.ClampInsideCanvas((Vector3) vector2, this.canvas);
          this.SetOriginPos((Vector3) vector2, !flag);
        }
      }
    }
    if (this.touchStateWorld.JustReleasedRaw() && (!this.IsInDynamicMode() || this.returnToStartingPosition))
      this.SetOriginPos(this.GetDefaultPos(), true);
    if (this.IsInDynamicMode() && this.fadeOutWhenReleased && !this.touchStateWorld.PressedRaw())
      this.DynamicFadeOut(true);
    this.touchStartedByRegion = false;
    if (this.touchStateWorld.PressedRaw() && this.stickyMode && (this.swipeOffMode == TouchControl.SwipeOffMode.Disabled || this.swipeOffMode == TouchControl.SwipeOffMode.OnlyIfSwipedOver && this.touchStartType != TouchControl.TouchStartType.SwipeOver))
    {
      bool posWasOutside = true;
      Vector3 vector3 = (Vector3) this.touchStateWorld.GetCurPosSmooth();
      if (!this.centerWhenFollowing)
      {
        posWasOutside = false;
        vector3 = this.GetFollowPos(vector3, this.GetOriginOffset(), out posWasOutside);
      }
      if (posWasOutside)
      {
        if (this.clampInsideRegion && (UnityEngine.Object) this.GetDynamicRegion() != (UnityEngine.Object) null)
          vector3 = this.ClampInsideOther(vector3, (TouchControl) this.GetDynamicRegion());
        if (this.clampInsideCanvas && (UnityEngine.Object) this.canvas != (UnityEngine.Object) null)
          vector3 = this.ClampInsideCanvas(vector3, this.canvas);
        this.SetOriginPos(vector3);
      }
    }
    this.UpdateOriginAnimation();
  }

  public override bool OnTouchStart(
    TouchObject touch,
    TouchControl sender,
    TouchControl.TouchStartType touchStartType)
  {
    if (this.touchObj != null)
      return false;
    this.touchObj = touch;
    this.touchObj.AddControl((TouchControl) this);
    Action startTouchAction = this.StartTouchAction;
    if (startTouchAction != null)
      startTouchAction();
    Vector3 vector3 = (Vector3) (touchStartType == TouchControl.TouchStartType.DirectPress ? touch.screenPosStart : touch.screenPosCur);
    Vector3 screenPosCur = (Vector3) touch.screenPosCur;
    Vector3 orientedPos1 = (Vector3) this.ScreenToOrientedPos((Vector2) vector3, touch.cam);
    Vector3 orientedPos2 = (Vector3) this.ScreenToOrientedPos((Vector2) screenPosCur, touch.cam);
    this.touchStateWorld.OnTouchStart((Vector2) this.ScreenToWorldPos((Vector2) vector3, touch.cam), (Vector2) this.ScreenToWorldPos((Vector2) screenPosCur, touch.cam), 0.0f, this.touchObj);
    this.touchStateScreen.OnTouchStart((Vector2) vector3, (Vector2) screenPosCur, 0.0f, this.touchObj);
    this.touchStateOriented.OnTouchStart((Vector2) orientedPos1, (Vector2) orientedPos2, 0.0f, this.touchObj);
    this.touchStartedByRegion = (UnityEngine.Object) sender != (UnityEngine.Object) null && (UnityEngine.Object) sender != (UnityEngine.Object) this;
    this.touchStartedByRegion = false;
    this.touchStartType = touchStartType;
    return true;
  }

  public override bool OnTouchEnd(TouchObject touch, TouchControl.TouchEndType touchEndType)
  {
    if (touch != this.touchObj || this.touchObj == null)
      return false;
    this.touchObj = (TouchObject) null;
    this.touchStateWorld.OnTouchEnd(touchEndType != 0);
    this.touchStateScreen.OnTouchEnd(touchEndType != 0);
    this.touchStateOriented.OnTouchEnd(touchEndType != 0);
    return true;
  }

  public override bool OnTouchMove(TouchObject touch)
  {
    if (touch != this.touchObj || this.touchObj == null)
      return false;
    Vector3 screenPosCur = (Vector3) touch.screenPosCur;
    Vector3 worldPos = this.ScreenToWorldPos(touch.screenPosCur, touch.cam);
    Vector3 orientedPos = (Vector3) this.ScreenToOrientedPos(touch.screenPosCur, touch.cam);
    this.touchStateWorld.OnTouchMove((Vector2) worldPos);
    this.touchStateScreen.OnTouchMove((Vector2) screenPosCur);
    this.touchStateOriented.OnTouchMove((Vector2) orientedPos);
    this.CheckSwipeOff(touch, this.touchStartType);
    return true;
  }

  public override bool OnTouchPressureChange(TouchObject touch)
  {
    if (touch != this.touchObj || this.touchObj == null)
      return false;
    this.touchStateWorld.OnTouchPressureChange(touch.GetPressure());
    this.touchStateScreen.OnTouchPressureChange(touch.GetPressure());
    this.touchStateOriented.OnTouchPressureChange(touch.GetPressure());
    return true;
  }

  public override void ReleaseAllTouches()
  {
    if (this.touchObj != null)
    {
      this.touchObj.ReleaseControl((TouchControl) this, TouchControl.TouchEndType.Cancel);
      this.touchObj = (TouchObject) null;
    }
    this.touchStateWorld.OnTouchEnd(true);
    this.touchStateOriented.OnTouchEnd(true);
    this.touchStateScreen.OnTouchEnd(true);
  }

  public override bool CanBeTouchedDirectly(TouchObject touchObj)
  {
    return base.CanBeTouchedDirectly(touchObj) && this.touchObj == null;
  }

  public override bool CanBeSwipedOverFromNothing(TouchObject touchObj)
  {
    return this.CanBeSwipedOverFromNothingDefault(touchObj) && this.touchObj == null && this.IsActiveAndVisible();
  }

  public override bool CanBeSwipedOverFromRestrictedList(TouchObject touchObj)
  {
    return this.CanBeSwipedOverFromRestrictedListDefault(touchObj) && this.touchObj == null && this.IsActiveAndVisible();
  }

  public override bool CanSwipeOverOthers(TouchObject touchObj)
  {
    return this.CanSwipeOverOthersDefault(touchObj, this.touchObj, this.touchStartType);
  }

  public virtual bool CanBeActivatedByDynamicRegion() => this.touchObj == null && this.IsActive();

  public override bool CanBeActivatedByOtherControl(TouchControl c, TouchObject touchObj)
  {
    return base.CanBeActivatedByOtherControl(c, touchObj) && this.touchObj == null;
  }
}
