// Decompiled with JetBrains decompiler
// Type: PixelCrushers.InputDeviceMethods
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class InputDeviceMethods : MonoBehaviour
{
  public void UseJoystick()
  {
    if ((Object) InputDeviceManager.instance == (Object) null)
      return;
    InputDeviceManager.instance.SetInputDevice(InputDevice.Joystick);
  }

  public void UseKeyboard()
  {
    if ((Object) InputDeviceManager.instance == (Object) null)
      return;
    InputDeviceManager.instance.SetInputDevice(InputDevice.Keyboard);
  }

  public void UseMouse()
  {
    if ((Object) InputDeviceManager.instance == (Object) null)
      return;
    InputDeviceManager.instance.SetInputDevice(InputDevice.Mouse);
  }

  public void UseTouch()
  {
    if ((Object) InputDeviceManager.instance == (Object) null)
      return;
    InputDeviceManager.instance.SetInputDevice(InputDevice.Touch);
  }

  public void SetCursor(bool visible)
  {
    if ((Object) InputDeviceManager.instance == (Object) null)
      return;
    InputDeviceManager.instance.SetCursor(visible);
  }

  public void ForceCursor(bool visible)
  {
    if ((Object) InputDeviceManager.instance == (Object) null)
      return;
    InputDeviceManager.instance.ForceCursor(visible);
  }

  public void BrieflyIgnoreMouseMovement()
  {
    if ((Object) InputDeviceManager.instance == (Object) null)
      return;
    InputDeviceManager.instance.BrieflyIgnoreMouseMovement();
  }
}
