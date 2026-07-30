// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

public class TouchObject
{
  private bool isOn;
  private bool isMouse;
  private bool isPressureSensitive;
  private float normalizedPressure;
  private List<TouchControl> controls;
  public Vector2 screenPosCur;
  public Vector2 screenPosStart;
  public Camera cam;
  private bool isSwipeOverRestricted;
  private List<TouchControl> swipeOverTargetList;

  public TouchObject()
  {
    this.controls = new List<TouchControl>(8);
    this.swipeOverTargetList = new List<TouchControl>(16 /*0x10*/);
    this.isSwipeOverRestricted = false;
    this.isOn = false;
    this.isPressureSensitive = false;
    this.normalizedPressure = 1f;
  }

  public bool IsOn() => this.isOn;

  public bool IsMouse() => this.isMouse;

  public bool IsPressureSensitive() => this.isPressureSensitive;

  public float GetPressure() => this.normalizedPressure;

  public int GetControlCount() => this.controls.Count;

  public void Start(
    Vector2 screenPosStart,
    Vector2 screenPosCur,
    Camera cam,
    bool isMouse,
    bool isPressureSensitive,
    float pressure)
  {
    this.cam = cam;
    this.screenPosStart = screenPosStart;
    this.screenPosCur = screenPosCur;
    this.isSwipeOverRestricted = false;
    this.swipeOverTargetList.Clear();
    this.isMouse = isMouse;
    this.isPressureSensitive = isPressureSensitive;
    this.normalizedPressure = pressure;
    this.isOn = true;
    this.OnControlListChange();
  }

  public void MoveIfNeeded(Vector2 screenPos, Camera cam)
  {
    if (cam == this.cam && !(screenPos != this.screenPosCur))
      return;
    this.Move(screenPos, cam);
  }

  public void Move(Vector2 screenPos, Camera cam)
  {
    this.cam = cam;
    this.screenPosCur = screenPos;
    for (int index = 0; index < this.controls.Count; ++index)
    {
      TouchControl control = this.controls[index];
      if ((Object) control != (Object) null)
        control.OnTouchMove(this);
    }
  }

  public void End(bool cancel)
  {
    this.isOn = false;
    for (int index = 0; index < this.controls.Count; ++index)
      this.controls[index].OnTouchEnd(this, cancel ? TouchControl.TouchEndType.Cancel : TouchControl.TouchEndType.Release);
    this.controls.Clear();
    this.swipeOverTargetList.Clear();
    this.OnControlListChange();
  }

  public void SetPressure(float rawPressure, float maxPressure)
  {
    this.isPressureSensitive = true;
    this.normalizedPressure = (double) maxPressure < 1.0 / 1000.0 ? 1f : rawPressure / maxPressure;
    for (int index = 0; index < this.controls.Count; ++index)
    {
      TouchControl control = this.controls[index];
      if ((Object) control != (Object) null)
        control.OnTouchPressureChange(this);
    }
  }

  public void ReleaseControl(TouchControl c, TouchControl.TouchEndType touchEndType)
  {
    int index = this.controls.IndexOf(c);
    if (index < 0)
      return;
    c.OnTouchEnd(this, touchEndType);
    this.controls.RemoveAt(index);
    this.OnControlListChange();
  }

  public void AddControl(TouchControl c)
  {
    if ((Object) c == (Object) null || this.controls.Contains(c))
      return;
    this.controls.Add(c);
    this.OnControlListChange();
  }

  protected void OnControlListChange()
  {
    this.isSwipeOverRestricted = false;
    this.swipeOverTargetList.Clear();
    for (int index1 = 0; index1 < this.controls.Count; ++index1)
    {
      TouchControl control = this.controls[index1];
      if (!((Object) control == (Object) null))
      {
        if (!control.CanSwipeOverOthers(this))
          this.isSwipeOverRestricted = true;
        else if (control.restictSwipeOverTargets)
        {
          this.isSwipeOverRestricted = true;
          for (int index2 = 0; index2 < control.swipeOverTargetList.Count; ++index2)
          {
            TouchControl swipeOverTarget = control.swipeOverTargetList[index2];
            if ((Object) control != (Object) null && !this.controls.Contains(swipeOverTarget) && !this.swipeOverTargetList.Contains(swipeOverTarget))
              this.swipeOverTargetList.Add(swipeOverTarget);
          }
        }
      }
    }
  }

  public bool CanAcceptControl(TouchControl c)
  {
    for (int index = 0; index < this.controls.Count; ++index)
    {
      TouchControl control = this.controls[index];
      if ((Object) control != (Object) null && !control.CanShareTouchWith(c))
        return false;
    }
    return true;
  }

  public List<TouchControl> GetRestrictedSwipeOverTargetList()
  {
    return !this.isSwipeOverRestricted ? (List<TouchControl>) null : this.swipeOverTargetList;
  }

  public bool SwipeOverFromNothingControlFilter(TouchControl c)
  {
    return (Object) c != (Object) null && c.CanBeSwipedOverFromNothing(this);
  }

  public bool DirectTouchControlFilter(TouchControl c)
  {
    return (Object) c != (Object) null && c.CanBeTouchedDirectly(this);
  }
}
