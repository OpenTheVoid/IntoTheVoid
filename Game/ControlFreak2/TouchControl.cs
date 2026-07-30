// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2.Internal;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

[RequireComponent(typeof (RectTransform))]
public abstract class TouchControl : ComponentBase, IBindingContainer
{
  public bool ignoreFingerRadius;
  public bool cantBeControlledDirectly;
  public bool shareTouch;
  public bool dontAcceptSharedTouches;
  public bool canBeSwipedOver;
  public bool restictSwipeOverTargets;
  public TouchControl.SwipeOverOthersMode swipeOverOthersMode = TouchControl.SwipeOverOthersMode.OnlyIfTouchedDirectly;
  public TouchControl.SwipeOffMode swipeOffMode = TouchControl.SwipeOffMode.OnlyIfSwipedOver;
  public List<TouchControl> swipeOverTargetList;
  public TouchControl.Shape shape;
  [NonSerialized]
  protected List<TouchControlAnimatorBase> animatorList;
  public TouchButtonCDSpriteBase cdSpriteBase;
  public DisablingConditionSet disablingConditions;
  [NonSerialized]
  private int hidingFlagsCur;
  [NonSerialized]
  private InputRig _rig;
  [NonSerialized]
  private Canvas _canvas;
  [NonSerialized]
  private TouchControlPanel _panel;
  protected const int HIDDEN_BY_USER = 0;
  protected const int HIDDEN_BY_DISABLED_GO = 1;
  protected const int HIDDEN_BY_CONDITIONS = 4;
  protected const int HIDDEN_BY_RIG = 5;
  protected const int HIDDEN_DUE_TO_INACTIVITY = 6;
  protected const int HIDDEN_AND_DISABLED_MASK = -65;
  [NonSerialized]
  private bool isHidden;
  [NonSerialized]
  private bool baseAlphaAnimOn;
  [NonSerialized]
  private float baseAlphaStart;
  [NonSerialized]
  private float baseAlphaEnd;
  [NonSerialized]
  private float baseAlphaCur;
  [NonSerialized]
  private float baseAlphaAnimDur;
  [NonSerialized]
  private float baseAlphaAnimElapsed;

  public InputRig rig
  {
    get => this._rig;
    protected set => this._rig = value;
  }

  public Canvas canvas
  {
    get => this._canvas;
    protected set => this._canvas = value;
  }

  public TouchControlPanel panel
  {
    get => this._panel;
    protected set => this._panel = value;
  }

  public TouchControl()
  {
    this.disablingConditions = new DisablingConditionSet((InputRig) null);
    this.animatorList = new List<TouchControlAnimatorBase>(2);
    this.swipeOverTargetList = new List<TouchControl>(2);
  }

  protected abstract void OnInitControl();

  protected abstract void OnUpdateControl();

  protected abstract void OnDestroyControl();

  public void GetSubBindingDescriptions(
    BindingDescriptionList descList,
    UnityEngine.Object undoObject,
    string parentMenuPath)
  {
    this.OnGetSubBindingDescriptions(descList, undoObject, parentMenuPath);
  }

  public bool IsBoundToAxis(string axisName, InputRig rig) => this.OnIsBoundToAxis(axisName, rig);

  public bool IsBoundToKey(KeyCode key, InputRig rig) => this.OnIsBoundToKey(key, rig);

  public bool IsEmulatingTouches() => this.OnIsEmulatingTouches();

  public bool IsEmulatingMousePosition() => this.OnIsEmulatingMousePosition();

  public virtual bool IsUsingKeyForEmulation(KeyCode key) => false;

  protected virtual void OnGetSubBindingDescriptions(
    BindingDescriptionList descList,
    UnityEngine.Object undoObject,
    string parentMenuPath)
  {
  }

  protected virtual bool OnIsBoundToAxis(string axisName, InputRig rig) => false;

  protected virtual bool OnIsBoundToKey(KeyCode key, InputRig rig) => false;

  protected virtual bool OnIsEmulatingTouches() => false;

  protected virtual bool OnIsEmulatingMousePosition() => false;

  public abstract void ResetControl();

  public abstract void ReleaseAllTouches();

  public abstract bool OnTouchStart(
    TouchObject touch,
    TouchControl sender,
    TouchControl.TouchStartType touchStartType);

  public abstract bool OnTouchEnd(TouchObject touch, TouchControl.TouchEndType touchEndType);

  public abstract bool OnTouchMove(TouchObject touch);

  public abstract bool OnTouchPressureChange(TouchObject touch);

  protected bool CheckSwipeOff(TouchObject touchObj, TouchControl.TouchStartType touchStartType)
  {
    if (touchObj == null || this.swipeOffMode == TouchControl.SwipeOffMode.Disabled || this.swipeOffMode == TouchControl.SwipeOffMode.OnlyIfSwipedOver && touchStartType != TouchControl.TouchStartType.SwipeOver || this.RaycastScreen(touchObj.screenPosCur, touchObj.cam))
      return false;
    touchObj.ReleaseControl(this, TouchControl.TouchEndType.SwipeOff);
    return true;
  }

  public virtual bool CanShareTouchWith(TouchControl c) => true;

  public abstract bool CanBeSwipedOverFromNothing(TouchObject touchObj);

  protected bool CanBeSwipedOverFromNothingDefault(TouchObject touchObj)
  {
    return this.canBeSwipedOver && this.IsActive();
  }

  public abstract bool CanBeSwipedOverFromRestrictedList(TouchObject touchObj);

  protected bool CanBeSwipedOverFromRestrictedListDefault(TouchObject touchObj) => this.IsActive();

  public abstract bool CanSwipeOverOthers(TouchObject touchObj);

  protected bool CanSwipeOverOthersDefault(
    TouchObject touchObj,
    TouchObject myTouchObj,
    TouchControl.TouchStartType touchStartType)
  {
    if (myTouchObj != touchObj)
      return false;
    if (this.swipeOverOthersMode == TouchControl.SwipeOverOthersMode.Enabled)
      return true;
    return this.swipeOverOthersMode == TouchControl.SwipeOverOthersMode.OnlyIfTouchedDirectly && touchStartType != TouchControl.TouchStartType.SwipeOver;
  }

  public virtual bool CanBeTouchedDirectly(TouchObject touchObj)
  {
    return !this.cantBeControlledDirectly && this.IsActive();
  }

  public virtual bool CanBeActivatedByOtherControl(TouchControl c, TouchObject touchObj)
  {
    return this.IsActive();
  }

  public static int CompareByDepth(TouchControl a, TouchControl b)
  {
    if ((UnityEngine.Object) a == (UnityEngine.Object) null || (UnityEngine.Object) b == (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) a == (UnityEngine.Object) null && (UnityEngine.Object) b == (UnityEngine.Object) null)
        return 0;
      return !((UnityEngine.Object) a == (UnityEngine.Object) null) ? -1 : 1;
    }
    float z1 = a.transform.position.z;
    float z2 = a.transform.position.z;
    if ((double) Mathf.Abs(z1 - z2) < 1.0 / 1000.0)
      return 0;
    return (double) z1 >= (double) z2 ? 1 : -1;
  }

  public void ShowOrHideControl(bool show, bool noAnim = false)
  {
    this.SetHidingFlag(0, !show);
    this.SyncBaseAlphaToHidingConditions(noAnim);
  }

  public void ShowControl(bool noAnim = false) => this.ShowOrHideControl(true, noAnim);

  public void HideControl(bool noAnim = false) => this.ShowOrHideControl(false, noAnim);

  public bool IsHiddenManually() => (this.hidingFlagsCur | 0) != 0;

  public void ToggleVisibility(bool noAnim)
  {
    this.ShowOrHideControl(this.IsHiddenManually(), noAnim);
  }

  public void ToggleVisibility() => this.ShowOrHideControl(this.IsHiddenManually());

  public bool IsActiveButInvisible()
  {
    return this.IsActive() && (double) this.GetAlpha() <= 9.9999997473787516E-05;
  }

  public bool IsActiveAndVisible()
  {
    return this.IsActive() && (double) this.GetAlpha() > 9.9999997473787516E-05;
  }

  public bool IsActive() => (this.hidingFlagsCur & -65) == 0;

  public void SetHidingFlag(int flagBit, bool state)
  {
    if (flagBit < 0 || flagBit > 31 /*0x1F*/)
      return;
    this.hidingFlagsCur = state ? this.hidingFlagsCur | 1 << flagBit : this.hidingFlagsCur & ~(1 << flagBit);
    if (this.IsActive())
      return;
    this.ReleaseAllTouches();
  }

  public void SyncDisablingConditions(bool skipAnim)
  {
    this.SetHidingFlag(1, !this.enabled || !this.gameObject.activeInHierarchy);
    if ((UnityEngine.Object) this.rig != (UnityEngine.Object) null)
    {
      this.SetHidingFlag(4, this.disablingConditions.IsInEffect());
      this.SetHidingFlag(5, this.rig.AreTouchControlsHiddenManually());
    }
    this.SyncBaseAlphaToHidingConditions(skipAnim);
    if (!skipAnim)
      return;
    this.UpdateAnimators(skipAnim);
  }

  public void AddAnimator(TouchControlAnimatorBase a)
  {
    if (this.animatorList.Contains(a))
      return;
    this.animatorList.Add(a);
  }

  public void RemoveAnimator(TouchControlAnimatorBase a)
  {
    if (!this.animatorList.Contains(a))
      return;
    this.animatorList.Remove(a);
  }

  public List<TouchControlAnimatorBase> GetAnimatorList() => this.animatorList;

  protected void UpdateAnimators(bool skipAnim)
  {
    for (int index = 0; index < this.animatorList.Count; ++index)
    {
      TouchControlAnimatorBase animator = this.animatorList[index];
      if ((UnityEngine.Object) animator != (UnityEngine.Object) null && animator.enabled)
        animator.UpdateAnimator(skipAnim);
    }
  }

  private void SyncBaseAlphaToHidingConditions(bool noAnim)
  {
    float targetAlpha = this.hidingFlagsCur == 0 ? 1f : 0.0f;
    if ((double) Mathf.Abs(targetAlpha - (this.baseAlphaAnimOn ? this.baseAlphaEnd : this.baseAlphaCur)) <= 1.0 / 1000.0)
      return;
    this.StartAlphaAnim(targetAlpha, noAnim || (UnityEngine.Object) this.rig == (UnityEngine.Object) null ? 0.0f : this.rig.controlBaseAlphaAnimDuration);
  }

  private void StartAlphaAnim(float targetAlpha, float duration)
  {
    this.baseAlphaStart = this.baseAlphaCur;
    this.baseAlphaEnd = targetAlpha;
    if ((double) duration <= 9.9999997473787516E-05)
    {
      this.baseAlphaAnimOn = false;
      this.baseAlphaCur = this.baseAlphaEnd;
    }
    else
    {
      this.baseAlphaAnimOn = true;
      this.baseAlphaAnimElapsed = 0.0f;
      this.baseAlphaAnimDur = duration;
    }
  }

  private void UpdateBaseAlpha()
  {
    if (!this.baseAlphaAnimOn)
      return;
    this.baseAlphaAnimElapsed += CFUtils.realDeltaTime;
    if ((double) this.baseAlphaAnimElapsed >= (double) this.baseAlphaAnimDur)
    {
      this.baseAlphaCur = this.baseAlphaEnd;
      this.baseAlphaAnimOn = false;
    }
    else
      this.baseAlphaCur = this.baseAlphaStart + (this.baseAlphaEnd - this.baseAlphaStart) * (this.baseAlphaAnimElapsed / this.baseAlphaAnimDur);
  }

  public float GetBaseAlpha() => this.baseAlphaCur;

  public virtual float GetAlpha() => this.baseAlphaCur;

  public Camera GetCamera()
  {
    return !((UnityEngine.Object) this.canvas != (UnityEngine.Object) null) || this.canvas.renderMode == RenderMode.ScreenSpaceOverlay ? (Camera) null : this.canvas.worldCamera;
  }

  public void SetRig(InputRig rig)
  {
    if ((UnityEngine.Object) rig != (UnityEngine.Object) null && !rig.CanBeUsed(false))
      rig = (InputRig) null;
    if ((UnityEngine.Object) this.rig != (UnityEngine.Object) rig)
    {
      if ((UnityEngine.Object) this.rig != (UnityEngine.Object) null)
        this.rig.RemoveControl(this);
      this.rig = rig;
      if ((UnityEngine.Object) this.rig != (UnityEngine.Object) null)
        this.rig.AddControl(this);
    }
    this.disablingConditions.SetRig(this.rig);
    this.SyncDisablingConditions(true);
  }

  public void SetTouchControlPanel(TouchControlPanel panel)
  {
    if ((UnityEngine.Object) this.panel == (UnityEngine.Object) panel)
      return;
    if ((UnityEngine.Object) this.panel != (UnityEngine.Object) null)
      this.panel.RemoveControl(this);
    if ((UnityEngine.Object) panel != (UnityEngine.Object) null && !panel.CanBeUsed())
      panel = (TouchControlPanel) null;
    this.panel = panel;
    if (!((UnityEngine.Object) this.panel != (UnityEngine.Object) null))
      return;
    this.panel.AddControl(this);
  }

  public virtual void InvalidateHierarchy()
  {
    InputRig rig = (InputRig) null;
    TouchControlPanel panel = (TouchControlPanel) null;
    Canvas canvas = (Canvas) null;
    for (Transform parent = this.transform.parent; (UnityEngine.Object) parent != (UnityEngine.Object) null; parent = parent.parent)
    {
      TouchControlPanel component1 = parent.GetComponent<TouchControlPanel>();
      InputRig component2 = parent.GetComponent<InputRig>();
      Canvas component3 = parent.GetComponent<Canvas>();
      if ((UnityEngine.Object) panel == (UnityEngine.Object) null && (UnityEngine.Object) component1 != (UnityEngine.Object) null)
        panel = component1;
      if ((UnityEngine.Object) rig == (UnityEngine.Object) null && (UnityEngine.Object) component2 != (UnityEngine.Object) null)
        rig = component2;
      if ((UnityEngine.Object) canvas == (UnityEngine.Object) null && (UnityEngine.Object) component3 != (UnityEngine.Object) null)
        canvas = component3;
      if ((UnityEngine.Object) rig != (UnityEngine.Object) null && (UnityEngine.Object) panel != (UnityEngine.Object) null && (UnityEngine.Object) canvas != (UnityEngine.Object) null)
        break;
    }
    this.canvas = canvas;
    if ((UnityEngine.Object) this.rig != (UnityEngine.Object) rig)
      this.SetRig(rig);
    if (!((UnityEngine.Object) this.panel != (UnityEngine.Object) panel))
      return;
    this.SetTouchControlPanel(panel);
  }

  public Vector3 GetWorldPos() => this.transform.position;

  public virtual void SetWorldPos(Vector2 pos2D) => this.SetWorldPosRaw(pos2D);

  protected void SetWorldPosRaw(Vector2 pos2D)
  {
    Transform transform = this.transform;
    transform.position = new Vector3(pos2D.x, pos2D.y, transform.position.z);
  }

  public virtual Rect GetLocalRect()
  {
    RectTransform transform = this.transform as RectTransform;
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
      return new Rect(0.0f, 0.0f, 1f, 1f);
    Rect rect = transform.rect;
    if (this.shape != TouchControl.Shape.Circle && this.shape != TouchControl.Shape.Square)
      return rect;
    Vector2 center = rect.center;
    float num = Mathf.Min(rect.width, rect.height);
    return new Rect(center.x - num * 0.5f, center.y - num * 0.5f, num, num);
  }

  protected Vector3 ScreenToWorldPos(Vector2 sp, Camera cam)
  {
    Transform transform = this.transform;
    Vector3 position = (Vector3) sp;
    if ((UnityEngine.Object) cam != (UnityEngine.Object) null)
    {
      if ((double) Mathf.Abs(Vector3.Dot(transform.forward, cam.transform.forward)) >= 0.99998998641967773)
      {
        position = cam.ScreenToWorldPoint(position) with
        {
          z = transform.position.z
        };
      }
      else
      {
        float enter = 0.0f;
        Ray ray = cam.ScreenPointToRay((Vector3) sp);
        if (new Plane(transform.forward, transform.position).Raycast(ray, out enter))
          position = ray.origin + ray.direction * enter;
        else
          position = cam.ScreenToWorldPoint(position) with
          {
            z = transform.position.z
          };
      }
    }
    else
      position.z = transform.position.z;
    return position;
  }

  protected Vector2 WorldToLocalPos(Vector3 wp, Vector2 worldOffset)
  {
    return (Vector2) this.transform.worldToLocalMatrix.MultiplyPoint3x4(wp + (Vector3) worldOffset);
  }

  protected Vector2 WorldToLocalPos(Vector3 wp) => this.WorldToLocalPos(wp, Vector2.zero);

  protected Vector2 ScreenToLocalPos(Vector2 sp, Camera cam, Vector2 worldOffset)
  {
    return this.WorldToLocalPos(this.ScreenToWorldPos(sp, cam), worldOffset);
  }

  protected Vector2 ScreenToLocalPos(Vector2 sp, Camera cam)
  {
    return this.ScreenToLocalPos(sp, cam, Vector2.zero);
  }

  protected Vector2 ScreenToNormalizedPos(Vector2 sp, Camera cam, Vector2 worldOffset)
  {
    return this.LocalToNormalizedPos(this.WorldToLocalPos(this.ScreenToWorldPos(sp, cam), worldOffset));
  }

  protected Vector2 ScreenToNormalizedPos(Vector2 sp, Camera cam)
  {
    return this.ScreenToNormalizedPos(sp, cam, Vector2.zero);
  }

  protected Vector2 LocalToNormalizedPos(Vector2 lp)
  {
    Vector2 vector2 = lp;
    Rect localRect = this.GetLocalRect();
    Vector2 normalizedPos = vector2 - localRect.center;
    normalizedPos.x /= localRect.width * 0.5f;
    normalizedPos.y /= localRect.height * 0.5f;
    return normalizedPos;
  }

  protected Vector2 WorldToNormalizedPos(Vector2 wp, Vector2 worldOffset, out Vector2 localPos)
  {
    localPos = this.WorldToLocalPos((Vector3) wp, worldOffset);
    return this.LocalToNormalizedPos(localPos);
  }

  protected Vector2 WorldToNormalizedPos(Vector2 wp)
  {
    return this.WorldToNormalizedPos(wp, Vector2.zero, out Vector2 _);
  }

  protected Vector2 NormalizedToLocalPos(Vector2 np)
  {
    Rect localRect = this.GetLocalRect();
    np.x *= localRect.width * 0.5f;
    np.y *= localRect.height * 0.5f;
    return np + localRect.center;
  }

  protected Vector2 NormalizedToLocalOffset(Vector2 np)
  {
    Rect localRect = this.GetLocalRect();
    np.x *= localRect.width * 0.5f;
    np.y *= localRect.height * 0.5f;
    return np;
  }

  protected Vector3 NormalizedToWorldPos(Vector2 np)
  {
    return this.transform.localToWorldMatrix.MultiplyPoint3x4((Vector3) this.NormalizedToLocalPos(np));
  }

  protected Vector2 NormalizedToWorldOffset(Vector2 np)
  {
    return (Vector2) this.transform.localToWorldMatrix.MultiplyVector((Vector3) this.NormalizedToLocalOffset(np));
  }

  protected Vector3 WorldToScreenPos(Vector3 wp, Camera cam)
  {
    return !((UnityEngine.Object) cam != (UnityEngine.Object) null) ? wp : cam.WorldToScreenPoint(wp);
  }

  protected Vector2 LocalToScreenPos(Vector2 lp, Camera cam)
  {
    return (Vector2) ((UnityEngine.Object) cam != (UnityEngine.Object) null ? cam.WorldToScreenPoint(this.transform.localToWorldMatrix.MultiplyPoint3x4((Vector3) lp)) : this.transform.localToWorldMatrix.MultiplyPoint3x4((Vector3) lp));
  }

  public Vector2 ScreenToOrientedPos(Vector2 sp, Camera cam)
  {
    Quaternion identity = Quaternion.identity;
    return (Vector2) (Quaternion.Inverse(this.transform.rotation) * (Vector3) sp);
  }

  public Vector3 GetWorldSpaceCenter()
  {
    Vector2 center = this.GetLocalRect().center;
    return center == Vector2.zero ? this.transform.position : this.transform.localToWorldMatrix.MultiplyPoint3x4((Vector3) center);
  }

  public Vector3 GetWorldSpaceSize() => this.GetWorldSpaceAABB().size;

  public Bounds GetWorldSpaceAABB()
  {
    return CFUtils.TransformRectAsBounds(this.GetLocalRect(), this.transform.localToWorldMatrix, this.shape == TouchControl.Shape.Circle || this.shape == TouchControl.Shape.Ellipse);
  }

  public Vector2 GetScreenSpaceCenter(Camera cam)
  {
    Vector2 worldSpaceCenter = (Vector2) this.GetWorldSpaceCenter();
    return !((UnityEngine.Object) cam == (UnityEngine.Object) null) ? (Vector2) cam.WorldToScreenPoint((Vector3) worldSpaceCenter) : worldSpaceCenter;
  }

  public Matrix4x4 GetWorldToNormalizedMatrix()
  {
    Rect localRect = this.GetLocalRect();
    return Matrix4x4.Scale(new Vector3(2f / localRect.width, 2f / localRect.height, 1f)) * Matrix4x4.TRS(-localRect.center, Quaternion.identity, Vector3.one) * this.transform.worldToLocalMatrix;
  }

  public Matrix4x4 GetNormalizedToWorldMatrix()
  {
    Rect localRect = this.GetLocalRect();
    return this.transform.localToWorldMatrix * Matrix4x4.TRS((Vector3) localRect.center, Quaternion.identity, new Vector3(localRect.width * 0.5f, localRect.height * 0.5f, 1f));
  }

  protected Vector3 GetFollowPos(
    Vector3 targetWorldPos,
    Vector2 worldOffset,
    out bool posWasOutside)
  {
    Vector3 np = (Vector3) this.WorldToNormalizedPos((Vector2) targetWorldPos, worldOffset, out Vector2 _);
    if (this.shape == TouchControl.Shape.Circle || this.shape == TouchControl.Shape.Ellipse)
    {
      if ((double) np.sqrMagnitude <= 1.0)
      {
        posWasOutside = false;
        return targetWorldPos;
      }
      np = (Vector3) CFUtils.ClampInsideUnitCircle((Vector2) np);
    }
    else
    {
      if ((double) np.x >= -1.0 && (double) np.x <= 1.0 && (double) np.y >= -1.0 && (double) np.y <= 1.0)
      {
        posWasOutside = false;
        return targetWorldPos;
      }
      np = (Vector3) CFUtils.ClampInsideUnitSquare((Vector2) np);
    }
    Vector3 worldPos = this.NormalizedToWorldPos((Vector2) np);
    Vector3 worldSpaceCenter = this.GetWorldSpaceCenter();
    posWasOutside = true;
    return targetWorldPos - (worldPos - worldSpaceCenter);
  }

  protected Vector3 GetFollowPos(Vector3 targetWorldPos, Vector3 worldOffset)
  {
    return this.GetFollowPos(targetWorldPos, (Vector2) worldOffset, out bool _);
  }

  protected Vector3 ClampInsideCanvas(Vector3 targetWorldPos, Canvas limiterCanvas)
  {
    RectTransform transform;
    if ((UnityEngine.Object) limiterCanvas == (UnityEngine.Object) null || (UnityEngine.Object) (transform = limiterCanvas.transform as RectTransform) == (UnityEngine.Object) null)
      return targetWorldPos;
    Rect localRect = this.GetLocalRect();
    Rect rect = transform.rect;
    Matrix4x4 matrix4x4 = limiterCanvas.transform.worldToLocalMatrix * CFUtils.ChangeMatrixTranl(this.transform.localToWorldMatrix, targetWorldPos);
    bool rectIsRound = this.shape == TouchControl.Shape.Circle || this.shape == TouchControl.Shape.Ellipse;
    Matrix4x4 tr = matrix4x4;
    int num = rectIsRound ? 1 : 0;
    Vector2 vector = CFUtils.ClampRectInside(CFUtils.TransformRect(localRect, tr, num != 0), rectIsRound, rect, false);
    return vector == Vector2.zero ? targetWorldPos : targetWorldPos + limiterCanvas.transform.localToWorldMatrix.MultiplyVector((Vector3) vector);
  }

  protected Vector3 ClampInsideOther(Vector3 targetWorldPos, TouchControl limiter)
  {
    Rect localRect1 = this.GetLocalRect();
    Rect localRect2 = limiter.GetLocalRect();
    Matrix4x4 matrix4x4 = limiter.transform.worldToLocalMatrix * CFUtils.ChangeMatrixTranl(this.transform.localToWorldMatrix, targetWorldPos);
    bool rectIsRound = this.shape == TouchControl.Shape.Circle || this.shape == TouchControl.Shape.Ellipse;
    bool limiterIsRound = limiter.shape == TouchControl.Shape.Circle || limiter.shape == TouchControl.Shape.Ellipse;
    Matrix4x4 tr = matrix4x4;
    int num = rectIsRound ? 1 : 0;
    Vector2 vector = CFUtils.ClampRectInside(CFUtils.TransformRect(localRect1, tr, num != 0), rectIsRound, localRect2, limiterIsRound);
    return vector == Vector2.zero ? targetWorldPos : targetWorldPos + limiter.transform.localToWorldMatrix.MultiplyVector((Vector3) vector);
  }

  public bool RaycastScreen(Vector2 screenPos, Camera cam)
  {
    return this.RaycastLocal(this.ScreenToLocalPos(screenPos, cam));
  }

  public bool RaycastLocal(Vector2 localPos)
  {
    Rect localRect = this.GetLocalRect();
    switch (this.shape)
    {
      case TouchControl.Shape.Rectangle:
      case TouchControl.Shape.Square:
        return (double) localPos.x >= (double) localRect.x && (double) localPos.x <= (double) localRect.xMax && (double) localPos.y >= (double) localRect.y && (double) localPos.y <= (double) localRect.yMax;
      case TouchControl.Shape.Circle:
        float num = localRect.width * 0.5f;
        return (double) (localPos - localRect.center).sqrMagnitude <= (double) num * (double) num;
      case TouchControl.Shape.Ellipse:
        Vector2 vector2 = localPos - localRect.center;
        vector2.x /= localRect.width * 0.5f;
        vector2.y /= localRect.height * 0.5f;
        return (double) vector2.sqrMagnitude <= 1.0;
      default:
        return false;
    }
  }

  public bool HitTest(Vector2 sp, Camera cam, float fingerRadPx, TouchControl.Hit hit)
  {
    hit.Reset();
    bool flag1 = this.ignoreFingerRadius || (double) fingerRadPx < 1.0 / 1000.0;
    Vector2 localPos = this.ScreenToLocalPos(sp, cam);
    Rect localRect = this.GetLocalRect();
    bool flag2 = false;
    Vector2 lp = Vector2.zero;
    Vector2 vector2_1 = localPos - localRect.center;
    switch (this.shape)
    {
      case TouchControl.Shape.Rectangle:
      case TouchControl.Shape.Square:
        if (!(flag2 = (double) localPos.x >= (double) localRect.x && (double) localPos.x <= (double) localRect.xMax && (double) localPos.y >= (double) localRect.y && (double) localPos.y <= (double) localRect.yMax) && !flag1)
        {
          lp = CFUtils.ClampInsideRect(localPos, localRect);
          break;
        }
        break;
      case TouchControl.Shape.Circle:
        float num1 = localRect.width * 0.5f;
        if (!(flag2 = (double) vector2_1.sqrMagnitude <= (double) num1 * (double) num1) && !flag1)
        {
          lp = vector2_1.normalized * num1;
          break;
        }
        break;
      case TouchControl.Shape.Ellipse:
        Vector2 vector2_2 = vector2_1;
        vector2_2.x /= localRect.width * 0.5f;
        vector2_2.y /= localRect.height * 0.5f;
        if (!(flag2 = (double) vector2_2.sqrMagnitude <= 1.0) && !flag1 && !flag1)
        {
          lp = vector2_1.normalized;
          lp.x *= localRect.width * 0.5f;
          lp.y *= localRect.height * 0.5f;
          break;
        }
        break;
    }
    if (flag1 && !flag2)
      return false;
    Vector2 screenPos = this.LocalToScreenPos(lp, cam);
    Vector2 vector2_3;
    int num2;
    if (!flag2)
    {
      vector2_3 = sp - screenPos;
      num2 = (double) vector2_3.sqrMagnitude <= (double) fingerRadPx * (double) fingerRadPx ? 1 : 0;
    }
    else
      num2 = 0;
    bool flag3 = num2 != 0;
    if (!(flag2 | flag3))
      return false;
    hit.c = this;
    hit.indirectHit = flag3;
    hit.depth = this.transform.position.z;
    hit.localPos = localPos;
    hit.closestLocalPos = flag2 ? localPos : lp;
    TouchControl.Hit hit1 = hit;
    vector2_3 = sp - this.LocalToScreenPos(localRect.center, cam);
    double sqrMagnitude = (double) vector2_3.sqrMagnitude;
    hit1.screenDistSqPx = (float) sqrMagnitude;
    hit.screenPos = sp;
    hit.closestScreenPos = screenPos;
    return true;
  }

  protected override void OnInitComponent()
  {
    this.StartAlphaAnim(1f, 0.0f);
    this.InvalidateHierarchy();
    this.OnInitControl();
    this.SyncDisablingConditions(true);
  }

  protected override void OnEnableComponent()
  {
    this.ResetControl();
    this.SyncDisablingConditions(true);
  }

  protected override void OnDisableComponent()
  {
    this.SyncDisablingConditions(true);
    this.ReleaseAllTouches();
    this.ResetControl();
  }

  protected override void OnDestroyComponent()
  {
    this.SetRig((InputRig) null);
    this.SetTouchControlPanel((TouchControlPanel) null);
    this.OnDestroyControl();
  }

  public void UpdateControl()
  {
    if (!this.enabled || !this.gameObject.activeInHierarchy || !this.CanBeUsed())
      return;
    if (this.baseAlphaAnimOn)
      this.UpdateBaseAlpha();
    this.OnUpdateControl();
    if (this.animatorList.Count <= 0 || (double) this.baseAlphaCur <= 1.0 / 1000.0)
      return;
    this.UpdateAnimators(false);
  }

  protected void DrawDefaultGizmo(bool drawFullRect) => this.DrawDefaultGizmo(drawFullRect, 0.33f);

  protected void DrawDefaultGizmo(bool drawFullRect, float fullRectColorShade)
  {
  }

  protected virtual void DrawCustomGizmos(bool selected)
  {
    Color color = Gizmos.color;
    Gizmos.color = selected ? Color.red : Color.white;
    this.DrawDefaultGizmo(true);
    Gizmos.color = color;
  }

  private void OnDrawGizmos()
  {
    if (!this.IsInitialized)
      return;
    this.DrawCustomGizmos(false);
  }

  private void OnDrawGizmosSelected()
  {
    if (!this.IsInitialized)
      return;
    this.DrawCustomGizmos(true);
  }

  public enum Shape
  {
    Rectangle,
    Square,
    Circle,
    Ellipse,
  }

  public enum SwipeOffMode
  {
    Disabled,
    Enabled,
    OnlyIfSwipedOver,
  }

  public enum SwipeOverOthersMode
  {
    Disabled,
    Enabled,
    OnlyIfTouchedDirectly,
  }

  public enum TouchStartType
  {
    DirectPress,
    ProxyPress,
    SwipeOver,
  }

  public enum TouchEndType
  {
    Release,
    Cancel,
    SwipeOff,
  }

  public class Hit
  {
    public TouchControl c;
    public float depth;
    public bool indirectHit;
    public Vector2 localPos;
    public Vector2 closestLocalPos;
    public Vector2 screenPos;
    public Vector2 closestScreenPos;
    public float screenDistSqPx;

    public void Reset() => this.c = (TouchControl) null;

    public bool IsEmpty() => (UnityEngine.Object) this.c == (UnityEngine.Object) null;

    public void CopyFrom(TouchControl.Hit b)
    {
      this.c = b.c;
      this.depth = b.depth;
      this.indirectHit = b.indirectHit;
      this.localPos = b.localPos;
      this.closestLocalPos = b.closestLocalPos;
      this.screenPos = b.screenPos;
      this.closestScreenPos = b.closestScreenPos;
      this.screenDistSqPx = b.screenDistSqPx;
    }

    public bool IsHigherThan(TouchControl.Hit r)
    {
      if ((UnityEngine.Object) this.c == (UnityEngine.Object) null != ((UnityEngine.Object) r.c == (UnityEngine.Object) null))
        return (UnityEngine.Object) this.c != (UnityEngine.Object) null;
      if (Mathf.RoundToInt(this.depth) <= Mathf.RoundToInt(r.depth) && !(this.c is DynamicRegion) && r.c is DynamicRegion)
        return true;
      if (this.indirectHit != r.indirectHit)
        return !this.indirectHit;
      if (Mathf.RoundToInt(this.depth) != Mathf.RoundToInt(r.depth))
        return (double) this.depth < (double) r.depth;
      return (double) this.screenDistSqPx != (double) r.screenDistSqPx && (double) this.screenDistSqPx < (double) r.screenDistSqPx;
    }
  }

  public class HitPool : ObjectPoolBase<TouchControl.Hit>
  {
    private TouchControl.Hit tempHit;

    public HitPool() => this.tempHit = new TouchControl.Hit();

    public bool HitTestAny(
      List<TouchControl> controlList,
      Vector2 screenPos,
      Camera cam,
      float fingerRadPx = 0.0f,
      TouchControl.HitPool.TouchControlFilterFunc filter = null)
    {
      this.EnsureCapacity(1);
      this.Clear();
      for (int index = 0; index < controlList.Count; ++index)
      {
        TouchControl control = controlList[index];
        if (!((UnityEngine.Object) control == (UnityEngine.Object) null) && (filter == null || filter(control)) && control.HitTest(screenPos, cam, fingerRadPx, this.tempHit))
        {
          this.GetNewObject().CopyFrom(this.tempHit);
          return true;
        }
      }
      return false;
    }

    public int HitTest(
      List<TouchControl> controlList,
      Vector2 screenPos,
      Camera cam,
      int maxHits = 8,
      float fingerRadPx = 0.0f,
      TouchControl.HitPool.TouchControlFilterFunc filter = null)
    {
      if (maxHits < 1)
        maxHits = 1;
      this.Clear();
      this.EnsureCapacity(maxHits);
      for (int index1 = 0; index1 < controlList.Count; ++index1)
      {
        TouchControl control = controlList[index1];
        if (!((UnityEngine.Object) control == (UnityEngine.Object) null) && (filter == null || filter(control)) && control.HitTest(screenPos, cam, fingerRadPx, this.tempHit))
        {
          int num = -1;
          for (int index2 = 0; index2 < this.GetList().Count; ++index2)
          {
            if (this.tempHit.IsHigherThan(this.GetList()[index2]))
            {
              num = index2;
              break;
            }
          }
          if (this.GetUsedCount() < maxHits)
            this.GetNewObject(num).CopyFrom(this.tempHit);
          else if (num >= 0)
          {
            TouchControl.Hit hit = this.GetList()[maxHits - 1];
            this.GetList().RemoveAt(maxHits - 1);
            this.GetList().Insert(num, hit);
            hit.CopyFrom(this.tempHit);
          }
        }
      }
      return this.GetUsedCount();
    }

    protected override TouchControl.Hit CreateInternalObject() => new TouchControl.Hit();

    public delegate bool TouchControlFilterFunc(TouchControl c);
  }
}
