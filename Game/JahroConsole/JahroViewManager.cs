// Decompiled with JetBrains decompiler
// Type: JahroConsole.JahroViewManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Data;
using JahroConsole.View;
using System;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace JahroConsole;

public sealed class JahroViewManager : MonoBehaviour
{
  public UnityAction<JahroViewManager.ConsoleViewStates> OnStateChanged;
  private ConsoleOpenButton _launchButton;
  private ConsoleMainWindow _mainWindow;
  private Canvas _canvas;
  private bool _launchButtonEnabled;
  private bool _keyboardShortcutEnabled;
  private bool _tapAreaEnabled;

  private void Awake()
  {
    this._launchButton = this.GetComponentInChildren<ConsoleOpenButton>(true);
    this._mainWindow = this.GetComponentInChildren<ConsoleMainWindow>(true);
    this._canvas = this.GetComponentInChildren<Canvas>(true);
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
  }

  private void Start()
  {
    this.LoadState(ConsoleStorageController.Instance.ConsoleStorage);
    if (this._tapAreaEnabled)
      this.InitTouch();
    if (this._keyboardShortcutEnabled)
      this.InitKeyboard();
    if (!this._launchButtonEnabled)
      this._launchButton.Hide();
    else
      this._launchButton.Show();
  }

  internal void SetCanvasSortingOrder(int sortingOrder) => this._canvas.sortingOrder = sortingOrder;

  public void HideWindow()
  {
    if (this._launchButtonEnabled)
      this._launchButton.Show();
    this._mainWindow.Close();
    if (this.OnStateChanged == null)
      return;
    this.OnStateChanged(JahroViewManager.ConsoleViewStates.MainWindowHide);
  }

  public void ShowWindow()
  {
    this._launchButton.Hide();
    this._mainWindow.Show();
    if (this.OnStateChanged == null)
      return;
    this.OnStateChanged(JahroViewManager.ConsoleViewStates.MainWindowShow);
  }

  public bool IsWindowOpen() => this._mainWindow.IsOpen();

  public void ShowLaunchButton() => this._launchButton.Show();

  public void HideLaunchButton() => this._launchButton.Hide();

  public bool IsOpenButtonVisible() => this._launchButton.gameObject.activeSelf;

  public void Release()
  {
  }

  private void InitTouch()
  {
    this.gameObject.AddComponent<GestureTrackerTap>().OnTapsTracked += new Action(this.ShowWindow);
  }

  private void InitKeyboard()
  {
    KeyboardTracker keyboardTracker = this.gameObject.AddComponent<KeyboardTracker>();
    keyboardTracker.OnTildaPressed += (Action) (() =>
    {
      if (this.IsWindowOpen())
        this.HideWindow();
      else
        this.ShowWindow();
    });
    keyboardTracker.OnEscPressed += (Action) (() =>
    {
      if (!this.IsWindowOpen())
        return;
      this.HideWindow();
    });
    keyboardTracker.SwitchToTextMode += (Action) (() =>
    {
      if (!this.IsWindowOpen())
        return;
      this._mainWindow.SwitchToMode(ConsoleMainWindow.Mode.Text);
    });
    keyboardTracker.SwitchToVisualMode += (Action) (() =>
    {
      if (!this.IsWindowOpen())
        return;
      this._mainWindow.SwitchToMode(ConsoleMainWindow.Mode.Visual);
    });
  }

  private void OnApplicationQuit() => ConsoleStorageController.SaveState();

  private void OnApplicationPause(bool pause)
  {
    if (!pause)
      return;
    ConsoleStorageController.SaveState();
  }

  private void LoadState(ConsoleStorage storage)
  {
    this._launchButtonEnabled = storage.ProjectSettings.ShowLaunchButton;
    this._keyboardShortcutEnabled = storage.ProjectSettings.UseLaunchKeyboardShortcut;
    this._tapAreaEnabled = storage.ProjectSettings.UseLaunchTapArea;
  }

  public static void DestroyInstance()
  {
    if (!JahroViewManager.IsViewInstantiated())
      return;
    JahroViewManager instance = JahroViewManager.GetInstance();
    instance.Release();
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) instance.gameObject);
  }

  public static bool IsViewInstantiated()
  {
    return (UnityEngine.Object) JahroViewManager.GetInstance() != (UnityEngine.Object) null;
  }

  public static JahroViewManager GetInstance() => UnityEngine.Object.FindObjectOfType<JahroViewManager>();

  internal static JahroViewManager InstantiateView()
  {
    JahroViewManager component = UnityEngine.Object.Instantiate<GameObject>(ResourceManager.LoadAssetSync<GameObject>("Assets/CODEROR/Scripts/Battle/CheatCommand/JahroConsole/Resources/Prefabs/JahroConsole.prefab")).GetComponent<JahroViewManager>();
    Canvas[] objectsOfType = UnityEngine.Object.FindObjectsOfType<Canvas>();
    int num = 0;
    foreach (Canvas canvas in objectsOfType)
    {
      if (canvas.sortingOrder > num)
        num = canvas.sortingOrder;
    }
    component.SetCanvasSortingOrder(num + 1);
    component.HideWindow();
    return component;
  }

  public enum ConsoleViewStates
  {
    MainWindowShow,
    MainWindowHide,
  }
}
