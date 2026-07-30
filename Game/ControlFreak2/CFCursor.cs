// Decompiled with JetBrains decompiler
// Type: ControlFreak2.CFCursor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

public static class CFCursor
{
  private static CursorLockMode mLockState = CursorLockMode.None;
  private static bool mVisible = true;

  public static event Action onLockStateChange;

  public static CursorLockMode lockState
  {
    set
    {
      int mLockState1 = (int) CFCursor.mLockState;
      CFCursor.mLockState = value;
      if (CFCursor.IsCursorLockingAllowed())
      {
        CFCursor.InternalSetLockMode(value);
        CFCursor.mLockState = CFCursor.InternalGetLockMode();
      }
      else
        CFCursor.InternalSetLockMode(CursorLockMode.None);
      int mLockState2 = (int) CFCursor.mLockState;
      if (mLockState1 == mLockState2 || CFCursor.onLockStateChange == null)
        return;
      CFCursor.onLockStateChange();
    }
    get
    {
      if (CFCursor.IsCursorLockingAllowed() && CFCursor.mLockState != CFCursor.InternalGetLockMode())
      {
        CFCursor.mLockState = CFCursor.InternalGetLockMode();
        if (CFCursor.onLockStateChange != null)
          CFCursor.onLockStateChange();
      }
      return CFCursor.mLockState;
    }
  }

  public static bool visible
  {
    set
    {
      CFCursor.mVisible = value;
      if (CFCursor.IsCursorLockingAllowed())
        CFCursor.InternalSetVisible(value);
      else
        CFCursor.InternalSetVisible(true);
    }
    get
    {
      return CFCursor.IsCursorLockingAllowed() ? (CFCursor.mVisible = CFCursor.InternalIsVisible()) : CFCursor.mVisible;
    }
  }

  private static bool IsCursorLockingAllowed()
  {
    return !((UnityEngine.Object) CF2Input.activeRig != (UnityEngine.Object) null) || !CF2Input.IsInMobileMode();
  }

  public static void InternalRefresh()
  {
    if (!CFCursor.IsCursorLockingAllowed())
    {
      CFCursor.InternalSetLockMode(CursorLockMode.None);
      CFCursor.InternalSetVisible(true);
    }
    else
    {
      CursorLockMode lockMode = CFCursor.InternalGetLockMode();
      bool flag = CFCursor.InternalIsVisible();
      CFCursor.InternalSetLockMode(CFCursor.mLockState);
      CFCursor.InternalSetVisible(CFCursor.mVisible);
      CFCursor.mLockState = CFCursor.InternalGetLockMode();
      CFCursor.mVisible = CFCursor.InternalIsVisible();
      if (CFCursor.mLockState == lockMode && CFCursor.mVisible == flag || CFCursor.onLockStateChange == null)
        return;
      CFCursor.onLockStateChange();
    }
  }

  public static void SetCursor(Texture2D tex, Vector2 hotSpot, CursorMode mode)
  {
    Cursor.SetCursor(tex, hotSpot, mode);
  }

  private static CursorLockMode InternalGetLockMode() => Cursor.lockState;

  private static void InternalSetLockMode(CursorLockMode mode) => Cursor.lockState = mode;

  private static bool InternalIsVisible() => Cursor.visible;

  private static void InternalSetVisible(bool visible) => Cursor.visible = visible;
}
