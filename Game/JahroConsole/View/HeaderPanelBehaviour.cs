// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.HeaderPanelBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class HeaderPanelBehaviour : MonoBehaviour
{
  [SerializeField]
  private Button FullscreenButton;
  [SerializeField]
  private Button CloseButton;
  [SerializeField]
  private Button OptionsButton;
  [SerializeField]
  private Toggle ConsoleViewToggle;
  [SerializeField]
  private Toggle VisualViewToggle;
  [SerializeField]
  internal LogsIndicatorBehaviour LogsIndicator;
  private ConsoleMainWindow _mainWindow;
  private ScaleControlBehaviour _scaleControl;
  private RectTransform _windowTransform;
  private RectTransform _canvasTransform;
  private HorizontalLayoutGroup _layoutGroup;
  private LayoutElement _layoutElement;
  private Vector2 _dragOffset;
  private bool _dragging;

  public void Init(ConsoleMainWindow mainWindow)
  {
    this._mainWindow = mainWindow;
    this._windowTransform = mainWindow.GetComponent<RectTransform>();
    this._canvasTransform = mainWindow.Canvas.GetComponent<RectTransform>();
    this._layoutGroup = this.GetComponent<HorizontalLayoutGroup>();
    this._layoutElement = this.GetComponent<LayoutElement>();
    this._scaleControl = this.GetComponentInChildren<ScaleControlBehaviour>();
    mainWindow.OnSafeAreaChanged += new Action<Rect, float>(this.OnSafeAreaChanged);
    if (mainWindow.IsMobileMode)
    {
      this.FullscreenButton.gameObject.CustomActive(false);
      this.CloseButton.gameObject.CustomActive(false);
      this.OptionsButton.gameObject.CustomActive(true);
      this.OptionsButton.onClick.AddListener(new UnityAction(this.OnOptionsClick));
      this._scaleControl.gameObject.CustomActive(false);
    }
    else
    {
      this.InitDrag();
      this.OptionsButton.gameObject.CustomActive(false);
      this._scaleControl.gameObject.CustomActive(true);
      this.FullscreenButton.onClick.AddListener(new UnityAction(this.OnFullscreenClick));
      this.CloseButton.onClick.AddListener(new UnityAction(this.OnCloseButtonClick));
    }
    this._scaleControl.Init(mainWindow.ScalingBehaviour);
    this.ConsoleViewToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnConsoleTabValueChange));
    this.VisualViewToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnVisualTabValueChange));
  }

  public void OnCloseButtonClick() => this._mainWindow.Close();

  public void OnFullscreenClick() => this._mainWindow.SetFullscreenMode();

  public void UpdateToggleStates()
  {
    switch (this._mainWindow.CurrentMode)
    {
      case ConsoleMainWindow.Mode.Text:
        this.ConsoleViewToggle.isOn = true;
        break;
      case ConsoleMainWindow.Mode.Visual:
        this.VisualViewToggle.isOn = true;
        break;
    }
  }

  public void OnOptionsClick() => this._mainWindow.OpenOptionsMenu();

  private void OnSafeAreaChanged(Rect safeArea, float scaleFactor)
  {
    RectOffset padding = this._layoutGroup.padding;
    int left = (int) Mathf.Max(safeArea.x / scaleFactor, 14f);
    int top = (int) Mathf.Max(((float) Screen.height - (safeArea.y + safeArea.height)) / scaleFactor, 0.0f);
    float num = (float) (52 + top);
    this._layoutGroup.padding = new RectOffset(left, padding.right, top, padding.bottom);
    this._layoutElement.preferredHeight = num;
  }

  private void InitDrag()
  {
    EventTrigger component = this.gameObject.GetComponent<EventTrigger>();
    component.triggers[0].callback.AddListener(new UnityAction<BaseEventData>(this.OnHeaderPointerDown));
    component.triggers[1].callback.AddListener(new UnityAction<BaseEventData>(this.OnHeaderPointerDrag));
    component.triggers[2].callback.AddListener(new UnityAction<BaseEventData>(this.OnHeaderPointerUp));
  }

  private void OnConsoleTabValueChange(bool active)
  {
    if (!active)
      return;
    this._mainWindow.SwitchToMode(ConsoleMainWindow.Mode.Text);
  }

  private void OnVisualTabValueChange(bool active)
  {
    if (!active)
      return;
    this._mainWindow.SwitchToMode(ConsoleMainWindow.Mode.Visual);
  }

  private void OnHeaderPointerDown(BaseEventData eventData)
  {
    PointerEventData pointerEventData = (PointerEventData) eventData;
    Vector2 localPoint;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(this._windowTransform, pointerEventData.position, pointerEventData.pressEventCamera, out localPoint);
    this._dragOffset.x = localPoint.x;
    this._dragOffset.y = localPoint.y;
    this._dragging = true;
  }

  private void OnHeaderPointerDrag(BaseEventData eventData)
  {
    if (!this._dragging)
      return;
    PointerEventData pointerEventData = (PointerEventData) eventData;
    if ((double) (pointerEventData.pressPosition - pointerEventData.position).magnitude < (double) EventSystem.current.pixelDragThreshold)
      return;
    Vector2 localPoint;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(this._canvasTransform, pointerEventData.position, pointerEventData.pressEventCamera, out localPoint);
    localPoint.x += this._canvasTransform.rect.width / 2f - this._dragOffset.x;
    localPoint.y -= this._canvasTransform.rect.height / 2f + this._dragOffset.y;
    this._windowTransform.anchoredPosition = localPoint;
    this._mainWindow.WindowPositionChanged(this._windowTransform.anchoredPosition);
  }

  private void OnHeaderPointerUp(BaseEventData eventData) => this._dragging = false;
}
