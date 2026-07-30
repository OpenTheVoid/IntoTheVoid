// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.KeyboardTracker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace JahroConsole.View;

internal class KeyboardTracker : MonoBehaviour
{
  public Action OnTildaPressed = (Action) (() => { });
  public Action OnEscPressed = (Action) (() => { });
  public Action SwitchToTextMode = (Action) (() => { });
  public Action SwitchToVisualMode = (Action) (() => { });

  private void Update()
  {
    if (Input.GetKeyDown(KeyCode.BackQuote))
      this.OnTildaPressed();
    else if (Input.GetKeyDown(KeyCode.Escape) && Application.isMobilePlatform)
      this.OnEscPressed();
    else if (Input.GetKey(KeyCode.LeftAlt) && Input.GetKeyDown(KeyCode.Alpha1))
    {
      this.SwitchToTextMode();
    }
    else
    {
      if (!Input.GetKey(KeyCode.LeftAlt) || !Input.GetKeyDown(KeyCode.Alpha2))
        return;
      this.SwitchToVisualMode();
    }
  }

  public static float GetSoftKeyboardHeight()
  {
    return Application.isEditor ? 0.0f : TouchScreenKeyboard.area.height / (float) Screen.height;
  }
}
