// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.ConsoleMainWindow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Data;
using System;
using UnityEngine;

#nullable disable
namespace JahroConsole.View;

public class ConsoleMainWindow : MonoBehaviour
{
  private readonly float DELTA_TO_FULLSCREEN = (float) Screen.width * 0.01f;
  public RectTransform HeaderPanelTransform;
  private ConsoleOpenButton OpenButton;
  private RectTransform _canvasTransform;
  private ConsoleBaseView[] _views;
  private ConsoleBaseView _activeView;
  private int _lastScreenWidth;
  private int _lastScreenHeight;
  private Vector3[] _cornetsArray = new Vector3[4];
  private Rect _lastSafeArea = new Rect(0.0f, 0.0f, 0.0f, 0.0f);
  public Action OnWindowSizeChanged;
  public Action<Rect, float> OnSafeAreaChanged;

  public Canvas Canvas { get; private set; }

  public RectTransform WindowTransform { get; private set; }

  [SerializeField]
  internal HeaderPanelBehaviour HeaderPanelBehaviour { get; private set; }

  [SerializeField]
  internal BottomPanelBehaviour BottomPanelBehaviour { get; private set; }

  internal CanvasScalingBehaviour ScalingBehaviour { get; private set; }

  internal bool Fullscreen { get; private set; }

  public bool IsMobileMode => Application.isMobilePlatform;

  public ConsoleMainWindow.Mode CurrentMode { get; private set; }

  private void Awake()
  {
    this.WindowTransform = this.GetComponent<RectTransform>();
    this.Canvas = this.GetComponentInParent<Canvas>();
    this._canvasTransform = this.Canvas.GetComponent<RectTransform>();
    this.ScalingBehaviour = this.GetComponent<CanvasScalingBehaviour>();
    this.ScalingBehaviour.OnScaleChanged += new Action<float>(this.OnScaleChanged);
    this.HeaderPanelBehaviour = this.GetComponentInChildren<HeaderPanelBehaviour>();
    this.BottomPanelBehaviour = this.GetComponentInChildren<BottomPanelBehaviour>();
    this._views = this.GetComponentsInChildren<ConsoleBaseView>(true);
    foreach (ConsoleBaseView view in this._views)
    {
      view.Init(this);
      view.Deactivate();
    }
  }

  private void Start()
  {
    this.HeaderPanelBehaviour.Init(this);
    this.BottomPanelBehaviour.Init(this);
    ConsoleStorageController.Instance.OnStorageSave += new Action<ConsoleStorage>(this.OnStateSave);
    this.LoadState(ConsoleStorageController.Instance.ConsoleStorage);
  }

  private void Update()
  {
    if (this._lastScreenWidth != Screen.width || this._lastScreenHeight != Screen.height)
    {
      this._lastScreenWidth = Screen.width;
      this._lastScreenHeight = Screen.height;
      if (this.Fullscreen)
        this.SetFullscreenMode();
      Action windowSizeChanged = this.OnWindowSizeChanged;
      if (windowSizeChanged != null)
        windowSizeChanged();
    }
    Rect safeArea = Screen.safeArea;
    if (!(safeArea != this._lastSafeArea))
      return;
    this._lastSafeArea = safeArea;
    Action<Rect, float> onSafeAreaChanged = this.OnSafeAreaChanged;
    if (onSafeAreaChanged == null)
      return;
    onSafeAreaChanged(safeArea, this.Canvas.scaleFactor);
  }

  internal void SetFullscreenMode()
  {
    this.Fullscreen = true;
    this.WindowTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, 0.0f, this._canvasTransform.rect.width);
    this.WindowTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, 0.0f, this._canvasTransform.rect.height);
  }

  private void OnScaleChanged(float scale)
  {
    if (!this.Fullscreen)
      return;
    this.WindowTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, 0.0f, this._canvasTransform.rect.width);
    this.WindowTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, 0.0f, this._canvasTransform.rect.height);
  }

  internal void WindowRectChanged(Rect rect)
  {
    this.Fullscreen = this.IsCloseToFullscreen();
    foreach (ConsoleBaseView view in this._views)
      view.OnWindowRectChanged(rect);
  }

  internal void WindowPositionChanged(Vector2 anchoredPosition)
  {
    this.Fullscreen = this.IsCloseToFullscreen();
  }

  internal void SetOpenButton(ConsoleOpenButton openButton) => this.OpenButton = openButton;

  internal void Show()
  {
    this.gameObject.CustomActive(true);
    CursorManager.SetCursor(true, CursorFlag.CheatCommand);
  }

  internal void Close()
  {
    this.gameObject.CustomActive(false);
    CursorManager.SetCursor(false, CursorFlag.CheatCommand);
    if (!((UnityEngine.Object) this.OpenButton != (UnityEngine.Object) null))
      return;
    this.OpenButton.Show();
  }

  internal bool IsOpen() => this.gameObject.activeInHierarchy;

  internal void SwitchToMode(ConsoleMainWindow.Mode mode)
  {
    this.CurrentMode = mode;
    this.HeaderPanelBehaviour.UpdateToggleStates();
    this.OnActiveViewChanged();
  }

  internal void OpenOptionsMenu()
  {
    if ((UnityEngine.Object) this._activeView.OptionsView == (UnityEngine.Object) null)
      return;
    if (this._activeView.OptionsView.IsOpen())
      this._activeView.CloseOptions();
    else
      this._activeView.ShowOptions();
  }

  internal void ForceCloseOptions() => this._activeView.CloseOptions();

  private void OnStateSave(ConsoleStorage storage)
  {
    storage.GeneralSettings.WindowAnchoredPosition = this.WindowTransform.anchoredPosition;
    storage.GeneralSettings.WindowSize = this.WindowTransform.rect.size;
    storage.GeneralSettings.Fullscreen = this.Fullscreen;
    storage.GeneralSettings.Mode = this.CurrentMode.ToString();
    storage.GeneralSettings.scale = this.ScalingBehaviour.GetScale();
    foreach (ConsoleBaseView view in this._views)
      view.OnStateSave(storage);
  }

  private void LoadState(ConsoleStorage storage)
  {
    this.Fullscreen = storage.GeneralSettings.Fullscreen;
    if (this.Fullscreen)
    {
      RectTransform windowTransform1 = this.WindowTransform;
      Rect rect = this._canvasTransform.rect;
      double width = (double) rect.width;
      windowTransform1.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, 0.0f, (float) width);
      RectTransform windowTransform2 = this.WindowTransform;
      rect = this._canvasTransform.rect;
      double height = (double) rect.height;
      windowTransform2.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, 0.0f, (float) height);
    }
    else
    {
      Vector2 windowSize = storage.GeneralSettings.WindowSize;
      this.WindowTransform.anchoredPosition = storage.GeneralSettings.WindowAnchoredPosition;
      this.WindowTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, this.WindowTransform.anchoredPosition.x, windowSize.x);
      this.WindowTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, -this.WindowTransform.anchoredPosition.y, windowSize.y);
    }
    if (!string.IsNullOrEmpty(storage.GeneralSettings.Mode))
      this.SwitchToMode((ConsoleMainWindow.Mode) Enum.Parse(typeof (ConsoleMainWindow.Mode), storage.GeneralSettings.Mode));
    else
      this.SwitchToMode(ConsoleMainWindow.Mode.Text);
    this.ScalingBehaviour.SetScale(storage.GeneralSettings.scale);
    foreach (ConsoleBaseView view in this._views)
      view.OnStateLoad(storage);
  }

  private void OnActiveViewChanged()
  {
    ConsoleBaseView activeView = this._activeView;
    foreach (ConsoleBaseView view in this._views)
    {
      if (this.CurrentMode == ConsoleMainWindow.Mode.Text && view is ConsoleTextView)
        this._activeView = view;
      else if (this.CurrentMode == ConsoleMainWindow.Mode.Visual && view is ConsoleVisualView)
        this._activeView = view;
    }
    if (!((UnityEngine.Object) activeView != (UnityEngine.Object) this._activeView))
      return;
    if ((UnityEngine.Object) activeView != (UnityEngine.Object) null)
      activeView.Deactivate();
    this._activeView.Activate();
  }

  private bool IsCloseToFullscreen()
  {
    this._canvasTransform.GetWorldCorners(this._cornetsArray);
    Vector3 cornets1 = this._cornetsArray[0];
    Vector3 cornets2 = this._cornetsArray[1];
    Vector3 cornets3 = this._cornetsArray[2];
    Vector3 cornets4 = this._cornetsArray[3];
    this.WindowTransform.GetWorldCorners(this._cornetsArray);
    Vector3 vector3_1 = cornets1 - this._cornetsArray[0];
    Vector3 vector3_2 = cornets2 - this._cornetsArray[1];
    Vector3 vector3_3 = cornets3 - this._cornetsArray[2];
    Vector3 vector3_4 = cornets4 - this._cornetsArray[3];
    return (double) vector3_1.magnitude < (double) this.DELTA_TO_FULLSCREEN && (double) vector3_2.magnitude < (double) this.DELTA_TO_FULLSCREEN && (double) vector3_3.magnitude < (double) this.DELTA_TO_FULLSCREEN && (double) vector3_4.magnitude < (double) this.DELTA_TO_FULLSCREEN;
  }

  public enum Mode
  {
    Text,
    Visual,
  }
}
