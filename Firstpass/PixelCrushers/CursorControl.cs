// Decompiled with JetBrains decompiler
// Type: PixelCrushers.CursorControl
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

public static class CursorControl
{
  private static CursorLockMode previousLockMode = CursorLockMode.Locked;

  public static bool isCursorActive
  {
    get => CursorControl.isCursorVisible && !CursorControl.isCursorLocked;
  }

  public static void SetCursorActive(bool value)
  {
    CursorControl.ShowCursor(value);
    CursorControl.LockCursor(!value);
  }

  public static bool isCursorVisible => Cursor.visible;

  public static bool isCursorLocked => Cursor.lockState != 0;

  public static void ShowCursor(bool value) => Cursor.visible = value;

  public static void LockCursor(bool value)
  {
    if (!value && CursorControl.isCursorLocked)
      CursorControl.previousLockMode = Cursor.lockState;
    Cursor.lockState = value ? CursorControl.previousLockMode : CursorLockMode.None;
  }
}
