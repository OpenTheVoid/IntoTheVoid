// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchControlPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2.Internal;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

[ExecuteInEditMode]
public class TouchControlPanel : ComponentBase
{
  private const float staticFingerTimeout = 2f;
  public bool autoConnectToRig = true;
  public InputRig rig;
  [NonSerialized]
  protected List<TouchControl> controls;
  [NonSerialized]
  private List<TouchControlPanel.SystemTouch> touchList;
  [NonSerialized]
  private TouchControl.HitPool hitPool;
  private const int MAX_SYSTEM_TOUCHES = 16 /*0x10*/;
  private const int MAX_RAYCAST_HITS = 8;
  private float fingerRadInPx;

  public TouchControlPanel()
  {
    this.controls = new List<TouchControl>(16 /*0x10*/);
    this.hitPool = new TouchControl.HitPool();
    this.hitPool.EnsureCapacity(8);
    this.touchList = new List<TouchControlPanel.SystemTouch>(16 /*0x10*/);
    for (int index = 0; index < 16 /*0x10*/; ++index)
      this.touchList.Add(new TouchControlPanel.SystemTouch(this));
  }

  protected override void OnInitComponent() => this.InvalidateHierarchy();

  protected override void OnDestroyComponent()
  {
    this.ReleaseAll(true);
    if (this.controls == null)
      return;
    foreach (TouchControl control in this.controls)
    {
      if ((UnityEngine.Object) control != (UnityEngine.Object) null)
        control.SetTouchControlPanel((TouchControlPanel) null);
    }
  }

  protected override void OnEnableComponent()
  {
  }

  protected override void OnDisableComponent() => this.ReleaseAll(true);

  private void Update() => this.UpdatePanel();

  public void UpdatePanel() => this.UpdateTouches();

  public void InvalidateHierarchy()
  {
    if (!this.autoConnectToRig && !((UnityEngine.Object) this.rig == (UnityEngine.Object) null))
      return;
    this.rig = this.GetComponent<InputRig>();
    if (!((UnityEngine.Object) this.rig == (UnityEngine.Object) null))
      return;
    this.rig = this.GetComponentInParent<InputRig>();
  }

  public void AddControl(TouchControl c)
  {
    if (!this.CanBeUsed() || this.controls.Contains(c))
      return;
    this.controls.Add(c);
  }

  public void RemoveControl(TouchControl c)
  {
    if (!this.CanBeUsed() || this.controls == null)
      return;
    this.controls.Remove(c);
  }

  public List<TouchControl> GetControlList() => this.controls;

  private void Prepare()
  {
    this.fingerRadInPx = ((UnityEngine.Object) this.rig != (UnityEngine.Object) null ? this.rig.fingerRadiusInCm : 0.1f) * CFScreen.dpcm;
  }

  public bool Raycast(Vector2 sp, Camera eventCamera)
  {
    if ((UnityEngine.Object) this.rig != (UnityEngine.Object) null)
    {
      if (this.rig.AreTouchControlsHiddenManually())
        return false;
      if (this.rig.AreTouchControlsSleeping() || this.rig.swipeOverFromNothing)
        return true;
    }
    this.Prepare();
    return this.hitPool.HitTestAny(this.controls, sp, eventCamera, this.fingerRadInPx, new TouchControl.HitPool.TouchControlFilterFunc(this.RaycastControlFilter));
  }

  private bool RaycastControlFilter(TouchControl c)
  {
    return (UnityEngine.Object) c != (UnityEngine.Object) null && c.CanBeTouchedDirectly((TouchObject) null);
  }

  public void OnSystemTouchStart(TouchControlPanel.SystemTouchEventData data)
  {
    if (!this.IsInitialized)
      return;
    if ((UnityEngine.Object) this.rig != (UnityEngine.Object) null)
      this.rig.WakeTouchControlsUp();
    TouchControlPanel.SystemTouch systemTouch = this.StartNewTouch(data);
    if (systemTouch == null)
      return;
    this.Prepare();
    if (this.hitPool.HitTest(this.controls, data.pos, data.cam, fingerRadPx: this.fingerRadInPx, filter: new TouchControl.HitPool.TouchControlFilterFunc(systemTouch.touch.DirectTouchControlFilter)) <= 0)
      return;
    for (int index = 0; index < this.hitPool.GetList().Count; ++index)
    {
      TouchControl.Hit hit = this.hitPool.GetList()[index];
      if (hit != null && !((UnityEngine.Object) hit.c == (UnityEngine.Object) null) && (!hit.c.dontAcceptSharedTouches || systemTouch.touch.GetControlCount() <= 0) && hit.c.OnTouchStart(systemTouch.touch, (TouchControl) null, TouchControl.TouchStartType.DirectPress) && !hit.c.shareTouch)
        break;
    }
  }

  public void OnSystemTouchEnd(TouchControlPanel.SystemTouchEventData data)
  {
    if (!this.IsInitialized)
      return;
    if ((UnityEngine.Object) this.rig != (UnityEngine.Object) null)
      this.rig.WakeTouchControlsUp();
    this.FindTouch(data.id)?.touch.End(false);
  }

  public void OnSystemTouchMove(TouchControlPanel.SystemTouchEventData data)
  {
    if (!this.IsInitialized)
      return;
    if ((UnityEngine.Object) this.rig != (UnityEngine.Object) null)
      this.rig.WakeTouchControlsUp();
    TouchControlPanel.SystemTouch touch = this.FindTouch(data.id);
    if (touch == null)
      return;
    touch.WakeUp();
    Vector2 pos = data.pos;
    touch.touch.Move(pos, data.cam);
    List<TouchControl> swipeOverTargetList = touch.touch.GetRestrictedSwipeOverTargetList();
    List<TouchControl> controlList = swipeOverTargetList ?? this.controls;
    if (controlList.Count <= 0 || this.hitPool.HitTest(controlList, touch.touch.screenPosCur, touch.touch.cam) <= 0)
      return;
    for (int index = 0; index < this.hitPool.GetList().Count; ++index)
    {
      TouchControl c = this.hitPool.GetList()[index].c;
      if (c.IsActive() && (swipeOverTargetList == null ? (c.CanBeSwipedOverFromNothing(touch.touch) ? 1 : 0) : (c.CanBeSwipedOverFromRestrictedList(touch.touch) ? 1 : 0)) != 0 && c.OnTouchStart(touch.touch, (TouchControl) null, TouchControl.TouchStartType.SwipeOver) && !c.shareTouch)
        break;
    }
  }

  public void UpdateTouches()
  {
    for (int index = 0; index < this.touchList.Count; ++index)
      this.touchList[index].Update();
    this.UpdateTouchPressure();
  }

  private bool IsTouchPressureSensitive(int touchId, out float pressureOut)
  {
    pressureOut = 1f;
    if (Input.touchPressureSupported)
    {
      for (int index = 0; index < Input.touchCount; ++index)
      {
        UnityEngine.Touch touch = Input.GetTouch(index);
        if (touch.phase != TouchPhase.Canceled && touch.phase != TouchPhase.Ended && touch.fingerId == touchId)
        {
          pressureOut = touch.pressure / touch.maximumPossiblePressure;
          return true;
        }
      }
    }
    return false;
  }

  private void UpdateTouchPressure()
  {
    if (!Input.touchPressureSupported)
      return;
    for (int index = 0; index < Input.touchCount; ++index)
    {
      UnityEngine.Touch touch = Input.GetTouch(index);
      if (touch.phase != TouchPhase.Canceled && touch.phase != TouchPhase.Ended)
        this.FindTouch(touch.fingerId)?.touch.SetPressure(touch.pressure, touch.maximumPossiblePressure);
    }
  }

  private void ReleaseAll(bool cancel)
  {
    for (int index = 0; index < this.touchList.Count; ++index)
      this.touchList[index].touch.End(cancel);
  }

  private TouchControlPanel.SystemTouch FindTouch(int hwId)
  {
    for (int index = 0; index < this.touchList.Count; ++index)
    {
      TouchControlPanel.SystemTouch touch = this.touchList[index];
      if (touch.touch.IsOn() && touch.hwId == hwId)
        return touch;
    }
    return (TouchControlPanel.SystemTouch) null;
  }

  private TouchControlPanel.SystemTouch StartNewTouch(TouchControlPanel.SystemTouchEventData data)
  {
    TouchControlPanel.SystemTouch systemTouch = (TouchControlPanel.SystemTouch) null;
    for (int index = 0; index < this.touchList.Count; ++index)
    {
      TouchControlPanel.SystemTouch touch = this.touchList[index];
      if (!touch.touch.IsOn())
        systemTouch = touch;
      else if (touch.hwId == data.id)
        touch.touch.End(true);
    }
    if (systemTouch == null)
      return (TouchControlPanel.SystemTouch) null;
    systemTouch.elapsedSinceLastAction = 0.0f;
    systemTouch.hwId = data.id;
    systemTouch.startFrame = Time.frameCount;
    float pressureOut = 1f;
    bool isPressureSensitive = !data.isMouseEvent && this.IsTouchPressureSensitive(systemTouch.hwId, out pressureOut);
    systemTouch.touch.Start(data.pos, data.pos, data.cam, data.isMouseEvent, isPressureSensitive, pressureOut);
    return systemTouch;
  }

  public int GetActiveTouchCount()
  {
    int activeTouchCount = 0;
    for (int index = 0; index < this.touchList.Count; ++index)
    {
      if (this.touchList[index].touch.IsOn())
        ++activeTouchCount;
    }
    return activeTouchCount;
  }

  public class SystemTouchEventData
  {
    public Vector2 pos;
    public Camera cam;
    public int id;
    public bool isMouseEvent;
    public int touchId;
  }

  private class SystemTouch
  {
    public TouchObject touch;
    public int hwId;
    public float elapsedSinceLastAction;
    public int startFrame;

    public SystemTouch(TouchControlPanel panel)
    {
      this.touch = new TouchObject();
      this.hwId = 0;
      this.elapsedSinceLastAction = 0.0f;
    }

    public void WakeUp() => this.elapsedSinceLastAction = 0.0f;

    public void Update()
    {
      if (!this.touch.IsOn() || (double) (this.elapsedSinceLastAction += Time.unscaledDeltaTime) <= 2.0 || Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2) || Input.touchCount != 0)
        return;
      this.touch.End(true);
    }
  }
}
