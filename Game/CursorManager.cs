// Decompiled with JetBrains decompiler
// Type: CursorManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Runtime;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CursorManager : MonoSingleton<CursorManager>
{
  private static CursorFlag _flag;
  private static bool _delayLock;
  private static bool _previousFullScreenState;

  private static bool previousFullScreenState
  {
    get => CursorManager._previousFullScreenState;
    set
    {
      CursorManager._previousFullScreenState = value;
      Cursor.lockState = value ? CursorLockMode.Confined : CursorLockMode.None;
    }
  }

  public static void SetCursor(bool isVisible, CursorFlag flag = CursorFlag.System)
  {
    if (isVisible)
      CursorManager._flag |= flag;
    else
      CursorManager._flag &= ~flag;
    CursorManager.UpdateCursor();
  }

  private void SetCursorState(bool isDown)
  {
    if (isDown)
      CursorManager._flag |= CursorFlag.Keycode;
    else
      CursorManager._flag &= ~CursorFlag.Keycode;
    CursorManager.UpdateCursor();
  }

  protected override void OnStart()
  {
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
    CursorManager.previousFullScreenState = Screen.fullScreen;
    if (Application.isMobilePlatform)
      return;
    ResourceManager.LoadAsset<Texture2D>("Assets/ABResources/UI/WindowsResource/CommonUINew/PCMouseIcon.png", (CallBack<Texture2D>) (texture2D => Cursor.SetCursor(texture2D, new Vector2(), CursorMode.Auto)));
  }

  protected override void Update()
  {
    base.Update();
    if (((Application.platform == RuntimePlatform.WindowsPlayer ? 1 : (Application.platform == RuntimePlatform.WindowsEditor ? 1 : 0)) | (Application.platform == RuntimePlatform.OSXPlayer ? (true ? 1 : 0) : (Application.platform == RuntimePlatform.OSXEditor ? 1 : 0))) == 0)
      return;
    if (Input.GetKeyDown(KeyCode.LeftAlt) || Input.GetKeyDown(KeyCode.RightAlt))
      this.SetCursorState(true);
    else if (Input.GetKeyUp(KeyCode.LeftAlt) || Input.GetKeyUp(KeyCode.RightAlt))
      this.SetCursorState(false);
    if (Screen.fullScreen == CursorManager.previousFullScreenState)
      return;
    CursorManager.previousFullScreenState = Screen.fullScreen;
  }

  private void OnApplicationPause(bool pause)
  {
    int num = pause ? 1 : 0;
  }

  private void OnApplicationFocus(bool focus)
  {
    if (!focus)
      return;
    this.SetCursorState(false);
  }

  private static void UpdateCursor()
  {
    if (((Application.platform == RuntimePlatform.WindowsPlayer ? 1 : (Application.platform == RuntimePlatform.WindowsEditor ? 1 : 0)) | (Application.platform == RuntimePlatform.OSXPlayer ? (true ? 1 : 0) : (Application.platform == RuntimePlatform.OSXEditor ? 1 : 0))) == 0)
      return;
    if (CursorManager._flag != CursorFlag.none)
    {
      Cursor.visible = true;
      Cursor.lockState = CursorManager.previousFullScreenState ? CursorLockMode.Confined : CursorLockMode.None;
      if ((CursorManager._flag & CursorFlag.ReviveUI) != CursorFlag.none)
        CameraRotateRatioManager.RemoveState(CameraRatioType.Alt);
      else
        CameraRotateRatioManager.AddState(CameraRatioType.Alt);
      CursorManager._delayLock = CursorManager._flag.HasFlag((Enum) CursorFlag.System);
      MonoSingleton<CursorManager>.Instance.CancelInvoke("SetCursorLock");
    }
    else
    {
      Cursor.visible = false;
      if (CursorManager._delayLock)
        MonoSingleton<CursorManager>.Instance.Invoke("SetCursorLock", 0.2f);
      else
        Cursor.lockState = CursorLockMode.Locked;
      Singleton<CameraManager>.instance.ProgramRotateRatio = Vector2.one;
      CameraRotateRatioManager.RemoveState(CameraRatioType.Alt);
    }
  }

  public static bool GetMouseIsShow() => CursorManager._flag != 0;

  public static bool HasSystemFlag()
  {
    return (CursorManager._flag & CursorFlag.System) != CursorFlag.none || (CursorManager._flag & CursorFlag.GuideMask) != 0;
  }

  public void SetCursorLock() => Cursor.lockState = CursorLockMode.Locked;
}
