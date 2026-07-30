// Decompiled with JetBrains decompiler
// Type: ControlFreak2.CF2Input
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

public static class CF2Input
{
  private const bool simulateMouseWithTouchesWhenRigIsActive = false;
  private static CF2Input.MobileMode mMobileMode;
  private static bool mSimulateMouseWithTouches;
  private static InputRig mRig;

  public static event Action onMobileModeChange;

  public static event Action onActiveRigChange;

  public static CF2Input.MobileMode GetMobileMode() => CF2Input.mMobileMode;

  public static void SetMobileMode(CF2Input.MobileMode mode)
  {
    CF2Input.mMobileMode = mode;
    if (CF2Input.onMobileModeChange == null)
      return;
    CF2Input.onMobileModeChange();
  }

  public static bool IsInMobileMode()
  {
    if (CF2Input.mMobileMode == CF2Input.MobileMode.Enabled)
      return true;
    return CF2Input.mMobileMode == CF2Input.MobileMode.Auto && CF2Input.IsMobilePlatform();
  }

  public static bool IsMobilePlatform() => Application.isMobilePlatform;

  [Obsolete("Use .IsInMobileMode()")]
  public static bool ControllerActive() => CF2Input.IsInMobileMode();

  public static InputRig activeRig
  {
    get => CF2Input.mRig;
    set
    {
      if ((UnityEngine.Object) value == (UnityEngine.Object) CF2Input.mRig)
        return;
      if ((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null)
        CF2Input.mRig.OnDisactivateRig();
      else
        CF2Input.mSimulateMouseWithTouches = Input.simulateMouseWithTouches;
      CF2Input.mRig = value;
      if ((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null)
      {
        CF2Input.mRig.OnActivateRig();
        Input.simulateMouseWithTouches = false;
      }
      else
        Input.simulateMouseWithTouches = CF2Input.mSimulateMouseWithTouches;
      if (CF2Input.onActiveRigChange == null)
        return;
      CF2Input.onActiveRigChange();
    }
  }

  public static void ResetInputAxes()
  {
    if ((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null)
      CF2Input.mRig.ResetInputAxes();
    Input.ResetInputAxes();
  }

  public static float GetAxis(string axisName)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetAxis(axisName) : CF2Input.mRig.GetAxis(axisName);
  }

  public static float GetAxis(string axisName, ref int cachedId)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetAxis(axisName) : CF2Input.mRig.GetAxis(axisName, ref cachedId);
  }

  public static float GetAxisRaw(string axisName)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetAxisRaw(axisName) : CF2Input.mRig.GetAxisRaw(axisName);
  }

  public static float GetAxisRaw(string axisName, ref int cachedId)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetAxisRaw(axisName) : CF2Input.mRig.GetAxisRaw(axisName, ref cachedId);
  }

  public static bool GetButton(string axisName)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetButton(axisName) : CF2Input.mRig.GetButton(axisName);
  }

  public static bool GetButton(string axisName, ref int cachedId)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetButton(axisName) : CF2Input.mRig.GetButton(axisName, ref cachedId);
  }

  public static bool GetButtonDown(string axisName)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetButtonDown(axisName) : CF2Input.mRig.GetButtonDown(axisName);
  }

  public static bool GetButtonDown(string axisName, ref int cachedId)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetButtonDown(axisName) : CF2Input.mRig.GetButtonDown(axisName, ref cachedId);
  }

  public static bool GetButtonUp(string axisName)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetButtonUp(axisName) : CF2Input.mRig.GetButtonUp(axisName);
  }

  public static bool GetButtonUp(string axisName, ref int cachedId)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetButtonUp(axisName) : CF2Input.mRig.GetButtonUp(axisName, ref cachedId);
  }

  public static bool GetKey(KeyCode keyCode)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetKey(keyCode) : CF2Input.mRig.GetKey(keyCode);
  }

  public static bool GetKeyDown(KeyCode keyCode)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetKeyDown(keyCode) : CF2Input.mRig.GetKeyDown(keyCode);
  }

  public static bool GetKeyUp(KeyCode keyCode)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetKeyUp(keyCode) : CF2Input.mRig.GetKeyUp(keyCode);
  }

  [Obsolete("Please, use GetKey(KeyCode) version instead!")]
  public static bool GetKey(string keyName)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetKey(keyName) : CF2Input.mRig.GetKey(keyName);
  }

  [Obsolete("Please, use GetKeyDown(KeyCode) version instead!")]
  public static bool GetKeyDown(string keyName)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetKeyDown(keyName) : CF2Input.mRig.GetKeyDown(keyName);
  }

  [Obsolete("Please, use GetKeyUp(KeyCode) version instead!")]
  public static bool GetKeyUp(string keyName)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetKeyUp(keyName) : CF2Input.mRig.GetKeyUp(keyName);
  }

  public static bool anyKey
  {
    get => !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.anyKey : CF2Input.mRig.AnyKey();
  }

  public static bool anyKeyDown
  {
    get
    {
      return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.anyKeyDown : CF2Input.mRig.AnyKeyDown();
    }
  }

  public static int touchCount
  {
    get
    {
      return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.touchCount : CF2Input.mRig.GetEmuTouchCount();
    }
  }

  public static InputRig.Touch[] touches
  {
    get
    {
      return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? InputRig.Touch.TranslateUnityTouches(Input.touches) : CF2Input.mRig.GetEmuTouchArray();
    }
  }

  public static InputRig.Touch GetTouch(int i)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? new InputRig.Touch(Input.GetTouch(i)) : CF2Input.mRig.GetEmuTouch(i);
  }

  public static bool GetMouseButton(int mouseButton)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetMouseButton(mouseButton) : CF2Input.mRig.GetMouseButton(mouseButton);
  }

  public static bool GetMouseButtonDown(int mouseButton)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetMouseButtonDown(mouseButton) : CF2Input.mRig.GetMouseButtonDown(mouseButton);
  }

  public static bool GetMouseButtonUp(int mouseButton)
  {
    return !((UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null) ? Input.GetMouseButtonUp(mouseButton) : CF2Input.mRig.GetMouseButtonUp(mouseButton);
  }

  public static Vector3 mousePosition
  {
    get
    {
      return !((UnityEngine.Object) CF2Input.mRig == (UnityEngine.Object) null) ? CF2Input.mRig.mouseConfig.GetPosition() : Input.mousePosition;
    }
  }

  public static Vector2 mouseScrollDelta
  {
    get
    {
      return !((UnityEngine.Object) CF2Input.mRig == (UnityEngine.Object) null) ? CF2Input.mRig.scrollWheel.GetDelta() : new Vector2(Input.mouseScrollDelta.x, Input.mouseScrollDelta.y);
    }
  }

  public static bool simulateMouseWithTouches
  {
    get
    {
      return !((UnityEngine.Object) CF2Input.mRig == (UnityEngine.Object) null) ? CF2Input.mSimulateMouseWithTouches : Input.simulateMouseWithTouches;
    }
    set
    {
      CF2Input.mSimulateMouseWithTouches = value;
      if ((UnityEngine.Object) CF2Input.mRig == (UnityEngine.Object) null)
        Input.simulateMouseWithTouches = CF2Input.mSimulateMouseWithTouches;
      else
        Input.simulateMouseWithTouches = false;
    }
  }

  public static TouchButtonCDSpriteBase GetCDSpriteBase(string axisName)
  {
    return (UnityEngine.Object) CF2Input.mRig != (UnityEngine.Object) null ? CF2Input.mRig.GetCDSprite(axisName) : (TouchButtonCDSpriteBase) null;
  }

  public static void CalibrateTilt()
  {
    if (!((UnityEngine.Object) CF2Input.activeRig != (UnityEngine.Object) null))
      return;
    CF2Input.activeRig.CalibrateTilt();
  }

  public enum MobileMode
  {
    Auto,
    Enabled,
    Disabled,
  }
}
