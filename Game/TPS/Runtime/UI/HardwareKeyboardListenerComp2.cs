// Decompiled with JetBrains decompiler
// Type: TPS.Runtime.UI.HardwareKeyboardListenerComp2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using Vuplex.WebView;
using Vuplex.WebView.Demos;

#nullable disable
namespace TPS.Runtime.UI;

public class HardwareKeyboardListenerComp2 : MonoBehaviour
{
  private CanvasWebViewPrefab canvasWebViewPrefab;
  private HardwareKeyboardListener hardwareKeyboardListener;
  private EventHandler<KeyboardInputEventArgs> _keyDownHandler;
  private EventHandler<KeyboardInputEventArgs> _keyUpHandler;

  private CanvasWebViewPrefab _canvasWebViewPrefab
  {
    get
    {
      if ((UnityEngine.Object) this.canvasWebViewPrefab == (UnityEngine.Object) null)
        this.canvasWebViewPrefab = this.GetComponent<CanvasWebViewPrefab>();
      return this.canvasWebViewPrefab;
    }
    set => this.canvasWebViewPrefab = value;
  }

  private HardwareKeyboardListener _hardwareKeyboardListener
  {
    get
    {
      if ((UnityEngine.Object) this.hardwareKeyboardListener == (UnityEngine.Object) null)
        this.hardwareKeyboardListener = HardwareKeyboardListener.Instantiate();
      return this.hardwareKeyboardListener;
    }
    set => this.hardwareKeyboardListener = value;
  }

  private void OnEnable()
  {
    this._setUpHardwareKeyboard();
    Input.imeCompositionMode = IMECompositionMode.On;
  }

  private void OnDisable()
  {
    Input.imeCompositionMode = IMECompositionMode.Off;
    this._cleanUpHardwareKeyboard();
  }

  private void _setUpHardwareKeyboard()
  {
    this._keyDownHandler = this.hardwareKeyboardListenerOnKeyDownReceived();
    this._keyUpHandler = this.hardwareKeyboardListenerOnKeyUpReceived();
    this._hardwareKeyboardListener.KeyDownReceived += this._keyDownHandler;
    this._hardwareKeyboardListener.KeyUpReceived += this._keyUpHandler;
  }

  private void _cleanUpHardwareKeyboard()
  {
    if (!((UnityEngine.Object) this._hardwareKeyboardListener != (UnityEngine.Object) null))
      return;
    if (this._keyDownHandler != null)
    {
      this._hardwareKeyboardListener.KeyDownReceived -= this._keyDownHandler;
      this._keyDownHandler = (EventHandler<KeyboardInputEventArgs>) null;
    }
    if (this._keyUpHandler == null)
      return;
    this._hardwareKeyboardListener.KeyUpReceived -= this._keyUpHandler;
    this._keyUpHandler = (EventHandler<KeyboardInputEventArgs>) null;
  }

  private EventHandler<KeyboardInputEventArgs> hardwareKeyboardListenerOnKeyUpReceived()
  {
    return (EventHandler<KeyboardInputEventArgs>) ((sender, eventArgs) =>
    {
      if (!(this._canvasWebViewPrefab.WebView is IWithKeyDownAndUp webView2))
        return;
      webView2.KeyUp(eventArgs.Value, eventArgs.Modifiers);
    });
  }

  private EventHandler<KeyboardInputEventArgs> hardwareKeyboardListenerOnKeyDownReceived()
  {
    return (EventHandler<KeyboardInputEventArgs>) ((sender, eventArgs) =>
    {
      if (this._canvasWebViewPrefab.WebView is IWithKeyDownAndUp webView2)
        webView2.KeyDown(eventArgs.Value, eventArgs.Modifiers);
      else
        this._canvasWebViewPrefab.WebView.SendKey(eventArgs.Value);
    });
  }
}
