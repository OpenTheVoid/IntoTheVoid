// Decompiled with JetBrains decompiler
// Type: InputUIEventProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.UI;
using MEC;
using Michsky.UI.Hex;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class InputUIEventProxy : IInputProxyBase
{
  private static bool s_UIIsActive = true;

  public static bool IsUIActive
  {
    get => InputUIEventProxy.s_UIIsActive;
    set => InputUIEventProxy.s_UIIsActive = value;
  }

  public static InputButtonClickRegisterInfo GetOnClickListener(
    Button button,
    long eventID,
    InputEventHandle<InputUIOnClickEvent> callBack)
  {
    InputButtonClickRegisterInfo info = HeapObjectPool<InputButtonClickRegisterInfo>.GetObject();
    info.eventKey = InputUIOnClickEvent.GetEventKey(eventID);
    info.callBack = callBack;
    info.m_button = button;
    info.m_OnClick = (UnityAction) (() =>
    {
      if (info.IsInCD())
        return;
      info.StartCDCalculate();
      InputUIEventProxy.DispatchOnClickEvent(eventID, InputUIEventType.Click);
    });
    info.AddListener();
    return info;
  }

  public static InputSliderRegisterInfo GetOnSliderChangeListener(
    Slider slider,
    long eventID,
    InputEventHandle<InputUISliderChangeEvent> callback)
  {
    InputSliderRegisterInfo sliderChangeListener = HeapObjectPool<InputSliderRegisterInfo>.GetObject();
    sliderChangeListener.eventKey = InputUISliderChangeEvent.GetEventKey(eventID);
    sliderChangeListener.callBack = callback;
    sliderChangeListener.m_slider = slider;
    sliderChangeListener.m_SliderChange = (UnityAction<float>) (num => InputUIEventProxy.DispatchSliderChangeEvent(eventID, num));
    sliderChangeListener.AddListener();
    return sliderChangeListener;
  }

  public static InputToggleClickRegisterInfo GetToggleChangeListener(
    Toggle toggle,
    long eventID,
    InputEventHandle<InputUIToggleChangeEvent> callback)
  {
    InputToggleClickRegisterInfo toggleChangeListener = HeapObjectPool<InputToggleClickRegisterInfo>.GetObject();
    toggleChangeListener.eventKey = InputUIToggleChangeEvent.GetEventKey(eventID);
    toggleChangeListener.m_toggle = toggle;
    toggleChangeListener.callBack = callback;
    toggleChangeListener.m_ToggleChange = (UnityAction<bool>) (show => InputUIEventProxy.DispatchToggleChangeEvent(eventID, show));
    toggleChangeListener.AddListener();
    return toggleChangeListener;
  }

  public static InputScrollRectRegisterInfo GetScrollRectChangeListener(
    ScrollRect scroll,
    long eventID,
    InputEventHandle<InputUIOnScrollEvent> callback)
  {
    InputScrollRectRegisterInfo rectChangeListener = HeapObjectPool<InputScrollRectRegisterInfo>.GetObject();
    rectChangeListener.eventKey = InputUIOnScrollEvent.GetEventKey(eventID);
    rectChangeListener.m_scroll = scroll;
    rectChangeListener.callBack = callback;
    rectChangeListener.m_ScrollChange = (UnityAction<Vector2>) (pos => InputUIEventProxy.DispatchScrollEvent(eventID, pos));
    rectChangeListener.AddListener();
    return rectChangeListener;
  }

  public static InputScrollRectBeginDragRegisterInfo GetScrollRectBeginDragListener(
    ScrollRect scroll,
    long eventID,
    InputEventHandle<InputUIOnBeginDragEvent> callback)
  {
    InputScrollRectBeginDragRegisterInfo beginDragListener = HeapObjectPool<InputScrollRectBeginDragRegisterInfo>.GetObject();
    beginDragListener.eventKey = InputUIOnBeginDragEvent.GetEventKey(eventID);
    beginDragListener.callBack = callback;
    beginDragListener.m_scroll = scroll;
    beginDragListener.m_OnBeginDrag = (UnityAction<PointerEventData>) (data => InputUIEventProxy.DispatchBeginDragEvent(eventID, data));
    beginDragListener.AddListener();
    return beginDragListener;
  }

  public static InputScrollRectEndDragRegisterInfo GetScrollRectEndDragListener(
    ScrollRect scroll,
    long eventID,
    InputEventHandle<InputUIOnEndDragEvent> callback)
  {
    InputScrollRectEndDragRegisterInfo rectEndDragListener = HeapObjectPool<InputScrollRectEndDragRegisterInfo>.GetObject();
    rectEndDragListener.eventKey = InputUIOnEndDragEvent.GetEventKey(eventID);
    rectEndDragListener.callBack = callback;
    rectEndDragListener.m_scroll = scroll;
    rectEndDragListener.m_OnEndDrag = (UnityAction<PointerEventData>) (data => InputUIEventProxy.DispatchEndDragEvent(eventID, data));
    rectEndDragListener.AddListener();
    return rectEndDragListener;
  }

  public static InputEventRegisterInfo<InputUILongPressEvent> GetLongPressListener(
    LongPressAcceptor acceptor,
    long eventID,
    InputEventHandle<InputUILongPressEvent> callback)
  {
    InputLongPressRegisterInfo longPressListener = HeapObjectPool<InputLongPressRegisterInfo>.GetObject();
    longPressListener.eventKey = InputUILongPressEvent.GetEventKey(eventID);
    longPressListener.callBack = callback;
    longPressListener.m_acceptor = acceptor;
    longPressListener.m_OnLongPress = (InputUIEventLongPressCallBack) (type => InputUIEventProxy.DispatchLongPressEvent(eventID, type));
    longPressListener.AddListener();
    return (InputEventRegisterInfo<InputUILongPressEvent>) longPressListener;
  }

  public static InputFieldRegisterInfo GetOnInputFieldListener(
    TMP_InputField inputField,
    long eventID,
    InputEventHandle<InputUIInputFieldEvent> callback)
  {
    InputFieldRegisterInfo inputFieldListener = HeapObjectPool<InputFieldRegisterInfo>.GetObject();
    inputFieldListener.eventKey = InputUIInputFieldEvent.GetEventKey(eventID);
    inputFieldListener.callBack = callback;
    inputFieldListener.m_inputField = inputField;
    inputFieldListener.m_iputChange = (UnityAction<string>) (str => InputUIEventProxy.DispatchInputingEvent(eventID, str));
    inputFieldListener.AddListener();
    return inputFieldListener;
  }

  public static InputEndRegisterInfo GetOnInputEndListener(
    TMP_InputField inputField,
    long eventID,
    InputEventHandle<InputUIInputEndEvent> callback)
  {
    InputEndRegisterInfo inputEndListener = HeapObjectPool<InputEndRegisterInfo>.GetObject();
    inputEndListener.eventKey = InputUIInputEndEvent.GetEventKey(eventID);
    inputEndListener.callBack = callback;
    inputEndListener.m_inputField = inputField;
    inputEndListener.m_iputChange = (UnityAction<string>) (str => InputUIEventProxy.DispatchInputEndEvent(eventID, str));
    inputEndListener.AddListener();
    return inputEndListener;
  }

  public static InputSelectRegisterInfo GetOnInputSelectListener(
    TMP_InputField inputField,
    long eventID,
    InputEventHandle<InputUIInputSelectEvent> callback)
  {
    InputSelectRegisterInfo inputSelectListener = HeapObjectPool<InputSelectRegisterInfo>.GetObject();
    inputSelectListener.eventKey = InputUIInputSelectEvent.GetEventKey(eventID);
    inputSelectListener.callBack = callback;
    inputSelectListener.m_inputField = inputField;
    inputSelectListener.m_iputChange = (UnityAction<string>) (str => InputUIEventProxy.DispatchInputSelectEvent(eventID, str));
    inputSelectListener.AddListener();
    return inputSelectListener;
  }

  public static InputDropdownRegisterInfo GetDropDownListener(
    TMP_Dropdown dropDown,
    long eventID,
    InputEventHandle<InputUIDropDownEvent> callback)
  {
    InputDropdownRegisterInfo dropDownListener = HeapObjectPool<InputDropdownRegisterInfo>.GetObject();
    dropDownListener.eventKey = InputUIDropDownEvent.GetEventKey(eventID);
    dropDownListener.callBack = callback;
    dropDownListener.m_dropdown = dropDown;
    dropDownListener.m_dropChange = (UnityAction<int>) (num => InputUIEventProxy.DispatchDropdownEvent(eventID, num));
    dropDownListener.AddListener();
    return dropDownListener;
  }

  public static InputEventRegisterInfo<InputUIOnDragEvent> GetOnDragListener(
    DragAcceptor acceptor,
    long eventID,
    InputEventHandle<InputUIOnDragEvent> callback)
  {
    InputDragRegisterInfo onDragListener = HeapObjectPool<InputDragRegisterInfo>.GetObject();
    onDragListener.eventKey = InputUIOnDragEvent.GetEventKey(eventID);
    onDragListener.callBack = callback;
    onDragListener.m_acceptor = acceptor;
    onDragListener.m_OnDrag = (InputUIEventDragCallBack) (data => InputUIEventProxy.DispatchDragEvent(eventID, data));
    onDragListener.AddListener();
    return (InputEventRegisterInfo<InputUIOnDragEvent>) onDragListener;
  }

  public static InputBeginDragRegisterInfo GetOnBeginDragListener(
    DragAcceptor acceptor,
    long eventID,
    InputEventHandle<InputUIOnBeginDragEvent> callback)
  {
    InputBeginDragRegisterInfo beginDragListener = HeapObjectPool<InputBeginDragRegisterInfo>.GetObject();
    beginDragListener.eventKey = InputUIOnBeginDragEvent.GetEventKey(eventID);
    beginDragListener.callBack = callback;
    beginDragListener.m_acceptor = acceptor;
    beginDragListener.m_OnBeginDrag = (InputUIEventDragCallBack) (data => InputUIEventProxy.DispatchBeginDragEvent(eventID, data));
    beginDragListener.AddListener();
    return beginDragListener;
  }

  public static InputEndDragRegisterInfo GetOnEndDragListener(
    DragAcceptor acceptor,
    long eventID,
    InputEventHandle<InputUIOnEndDragEvent> callback)
  {
    InputEndDragRegisterInfo onEndDragListener = HeapObjectPool<InputEndDragRegisterInfo>.GetObject();
    onEndDragListener.eventKey = InputUIOnEndDragEvent.GetEventKey(eventID);
    onEndDragListener.callBack = callback;
    onEndDragListener.m_acceptor = acceptor;
    onEndDragListener.m_OnEndDrag = (InputUIEventDragCallBack) (data => InputUIEventProxy.DispatchEndDragEvent(eventID, data));
    onEndDragListener.AddListener();
    return onEndDragListener;
  }

  public static InputMouseUpRegisterInfo GetOnMouseUpListener(
    DragAcceptor acceptor,
    long eventID,
    InputEventHandle<InputUIOnMouseEvent> callback)
  {
    InputMouseUpRegisterInfo onMouseUpListener = HeapObjectPool<InputMouseUpRegisterInfo>.GetObject();
    onMouseUpListener.eventKey = InputUIOnMouseEvent.GetEventKey(eventID, false);
    onMouseUpListener.callBack = callback;
    onMouseUpListener.m_acceptor = acceptor;
    onMouseUpListener.m_MouseUp = (InputUIEventMouseCallBack) (data => InputUIEventProxy.DispatchMouseEvent(eventID, false));
    onMouseUpListener.AddListener();
    return onMouseUpListener;
  }

  public static InputMoveEndRegisterInfo GetOnDragMoveEndListener(
    DragMoveComponent acceptor,
    long eventID,
    InputEventHandle<InputUIOnMouseEvent> callback)
  {
    InputMoveEndRegisterInfo dragMoveEndListener = HeapObjectPool<InputMoveEndRegisterInfo>.GetObject();
    dragMoveEndListener.eventKey = InputUIOnMouseEvent.GetEventKey(eventID, false);
    dragMoveEndListener.callBack = callback;
    dragMoveEndListener.m_acceptor = acceptor;
    dragMoveEndListener.m_MoveEndEvent = (InputUIEventMouseCallBack) (data => InputUIEventProxy.DispatchMouseEvent(eventID, false));
    dragMoveEndListener.AddListener();
    return dragMoveEndListener;
  }

  public static InputMouseDownRegisterInfo GetOnMouseDownListener(
    DragAcceptor acceptor,
    long eventID,
    InputEventHandle<InputUIOnMouseEvent> callback)
  {
    InputMouseDownRegisterInfo mouseDownListener = HeapObjectPool<InputMouseDownRegisterInfo>.GetObject();
    mouseDownListener.eventKey = InputUIOnMouseEvent.GetEventKey(eventID, true);
    mouseDownListener.callBack = callback;
    mouseDownListener.m_acceptor = acceptor;
    mouseDownListener.m_MouseDown = (InputUIEventMouseCallBack) (data => InputUIEventProxy.DispatchMouseEvent(eventID, true));
    mouseDownListener.AddListener();
    return mouseDownListener;
  }

  public static InputMouseEnterRegisterInfo GetOnMouseEnterListener(
    DragAcceptor acceptor,
    long eventID,
    InputEventHandle<InputUIOnMouseEvent> callback)
  {
    InputMouseEnterRegisterInfo mouseEnterListener = HeapObjectPool<InputMouseEnterRegisterInfo>.GetObject();
    mouseEnterListener.eventKey = InputUIOnMouseEvent.GetEventKey(eventID, true);
    mouseEnterListener.callBack = callback;
    mouseEnterListener.m_acceptor = acceptor;
    mouseEnterListener.m_MouseEnter = (InputUIEventMouseCallBack) (data => InputUIEventProxy.DispatchMouseEvent(eventID, true));
    mouseEnterListener.AddListener();
    return mouseEnterListener;
  }

  public static InputMouseExistRegisterInfo GetOnMouseExitListener(
    DragAcceptor acceptor,
    long eventID,
    InputEventHandle<InputUIOnMouseEvent> callback)
  {
    InputMouseExistRegisterInfo mouseExitListener = HeapObjectPool<InputMouseExistRegisterInfo>.GetObject();
    mouseExitListener.eventKey = InputUIOnMouseEvent.GetEventKey(eventID, true);
    mouseExitListener.callBack = callback;
    mouseExitListener.m_acceptor = acceptor;
    mouseExitListener.m_MouseExist = (InputUIEventMouseCallBack) (data => InputUIEventProxy.DispatchMouseEvent(eventID, true));
    mouseExitListener.AddListener();
    return mouseExitListener;
  }

  internal static InputEventRegisterInfo<InputUIOnEndDragEvent> GetOnEndDragListener(
    long eventID,
    InputEventHandle<InputUIOnEndDragEvent> callback)
  {
    InputEventRegisterInfo<InputUIOnEndDragEvent> onEndDragListener = HeapObjectPool<InputEventRegisterInfo<InputUIOnEndDragEvent>>.GetObject();
    onEndDragListener.eventKey = InputUIOnEndDragEvent.GetEventKey(eventID);
    onEndDragListener.callBack = callback;
    onEndDragListener.AddListener();
    return onEndDragListener;
  }

  internal static InputEventRegisterInfo<InputUIOnDragEvent> GetOnDragListener(
    long eventID,
    InputEventHandle<InputUIOnDragEvent> callback)
  {
    InputEventRegisterInfo<InputUIOnDragEvent> onDragListener = HeapObjectPool<InputEventRegisterInfo<InputUIOnDragEvent>>.GetObject();
    onDragListener.eventKey = InputUIOnDragEvent.GetEventKey(eventID);
    onDragListener.callBack = callback;
    onDragListener.AddListener();
    return onDragListener;
  }

  internal static InputEventRegisterInfo<InputUIOnBeginDragEvent> GetOnBeginDragListener(
    long eventID,
    InputEventHandle<InputUIOnBeginDragEvent> callback)
  {
    InputEventRegisterInfo<InputUIOnBeginDragEvent> beginDragListener = HeapObjectPool<InputEventRegisterInfo<InputUIOnBeginDragEvent>>.GetObject();
    beginDragListener.eventKey = InputUIOnBeginDragEvent.GetEventKey(eventID);
    beginDragListener.callBack = callback;
    beginDragListener.AddListener();
    return beginDragListener;
  }

  internal static InputEventRegisterInfo<InputUIOnMouseEvent> GetOnMouseListener(
    long eventID,
    bool isDown,
    InputEventHandle<InputUIOnMouseEvent> callback)
  {
    InputEventRegisterInfo<InputUIOnMouseEvent> onMouseListener = HeapObjectPool<InputEventRegisterInfo<InputUIOnMouseEvent>>.GetObject();
    onMouseListener.eventKey = InputUIOnMouseEvent.GetEventKey(eventID, isDown);
    onMouseListener.callBack = callback;
    onMouseListener.AddListener();
    return onMouseListener;
  }

  public static InputEventRegisterInfo<InputUIOnScrollEvent> GetOnScrollListener(
    long eventID,
    InputEventHandle<InputUIOnScrollEvent> callback)
  {
    InputEventRegisterInfo<InputUIOnScrollEvent> onScrollListener = HeapObjectPool<InputEventRegisterInfo<InputUIOnScrollEvent>>.GetObject();
    onScrollListener.eventKey = InputUIOnScrollEvent.GetEventKey(eventID);
    onScrollListener.callBack = callback;
    onScrollListener.AddListener();
    return onScrollListener;
  }

  public static InputEventRegisterInfo<InputUIDoubleClickEvent> GetDoubleClickListener(
    DoubleClickAcceptor acceptor,
    long eventID,
    InputEventHandle<InputUIDoubleClickEvent> callback)
  {
    InputDoubleClickRegisterInfo doubleClickListener = HeapObjectPool<InputDoubleClickRegisterInfo>.GetObject();
    doubleClickListener.eventKey = InputUIDoubleClickEvent.GetEventKey(eventID);
    doubleClickListener.callBack = callback;
    doubleClickListener.m_acceptor = acceptor;
    doubleClickListener.m_OnDoubleClick = (InputUIEventDoubleClickCallBack) (type => InputUIEventProxy.DispatchDoubleClickEvent(eventID, type));
    doubleClickListener.AddListener();
    return (InputEventRegisterInfo<InputUIDoubleClickEvent>) doubleClickListener;
  }

  public static InputButtonRightClickRegisterInfo GetOnRightClickListener(
    Button button,
    long eventID,
    InputEventHandle<InputUIOnRightClickEvent> callback)
  {
    InputButtonRightClickRegisterInfo rightClickListener = HeapObjectPool<InputButtonRightClickRegisterInfo>.GetObject();
    rightClickListener.eventKey = InputUIOnRightClickEvent.GetEventKey(eventID);
    rightClickListener.callBack = callback;
    rightClickListener.m_button = button;
    rightClickListener.m_OnRightClick = (UnityAction) (() => InputUIEventProxy.DispatchRightClickEvent(eventID));
    rightClickListener.AddListener();
    return rightClickListener;
  }

  public static InputUICustomButtonRegisterInfo GetOnUICustomButtonListener(
    UICustomButton customButton,
    long eventID,
    InputEventHandle<InputUICustomButtonEvent> callback)
  {
    InputUICustomButtonRegisterInfo info = HeapObjectPool<InputUICustomButtonRegisterInfo>.GetObject();
    info.eventKey = InputUICustomButtonEvent.GetEventKey(eventID);
    info.callBack = callback;
    info.m_button = customButton;
    info.m_OnClick = (UnityAction) (() =>
    {
      if (info.IsInCD())
        return;
      info.StartCDCalculate();
      InputUIEventProxy.DispatchUICustomButtonEvent(eventID, customButton.m_eventType);
    });
    info.AddListener();
    return info;
  }

  public static void DispatchOnClickEvent(long uiEventKey, InputUIEventType type)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUIOnClickEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUIOnClickEvent>(uiEventKey);
    uiEvent.m_type = type;
    uiEvent.EventKey = InputUIOnClickEvent.GetEventKey(uiEventKey);
    InputManager.Dispatch("InputUIOnClickEvent", (IInputEventBase) uiEvent);
    HeapObjectPool<InputUIOnClickEvent>.PutObject(uiEvent);
  }

  public static void DispatchToggleChangeEvent(long uiEventID, bool isToggle)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUIToggleChangeEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUIToggleChangeEvent>(uiEventID);
    uiEvent.m_toggle = isToggle;
    InputManager.Dispatch("InputUIToggleChangeEvent", (IInputEventBase) uiEvent);
    HeapObjectPool<InputUIToggleChangeEvent>.PutObject(uiEvent);
  }

  public static void DispatchLongPressEvent(long uiEventID, InputUIEventType type)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUILongPressEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUILongPressEvent>(uiEventID);
    uiEvent.m_type = type;
    uiEvent.EventKey = InputUILongPressEvent.GetEventKey(uiEventID);
    InputManager.Dispatch("InputUILongPressEvent", (IInputEventBase) uiEvent);
    HeapObjectPool<InputUILongPressEvent>.PutObject(uiEvent);
  }

  public static void DispatchScrollEvent(long uiEventID, Vector2 position)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUIOnScrollEvent onScrollEvent = InputUIEventProxy.GetOnScrollEvent(uiEventID, position);
    InputManager.Dispatch("InputUIOnScrollEvent", (IInputEventBase) onScrollEvent);
    HeapObjectPool<InputUIOnScrollEvent>.PutObject(onScrollEvent);
  }

  public static void DispatchDragEvent(long eventID, PointerEventData data)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUIOnDragEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUIOnDragEvent>(eventID);
    uiEvent.m_dragPosition = data.position;
    uiEvent.m_delta = data.delta;
    InputManager.Dispatch("InputUIOnDragEvent", (IInputEventBase) uiEvent);
    HeapObjectPool<InputUIOnDragEvent>.PutObject(uiEvent);
  }

  public static void DispatchInputingEvent(long uiEventID, string str)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUIInputFieldEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUIInputFieldEvent>(uiEventID);
    uiEvent.str = str;
    InputManager.Dispatch("InputUIInputFieldEvent", (IInputEventBase) uiEvent);
    HeapObjectPool<InputUIInputFieldEvent>.PutObject(uiEvent);
  }

  public static void DispatchInputEndEvent(long uiEventKey, string str)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUIInputEndEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUIInputEndEvent>(uiEventKey);
    uiEvent.str = str;
    InputManager.Dispatch("InputUIInputEndEvent", (IInputEventBase) uiEvent);
    HeapObjectPool<InputUIInputEndEvent>.PutObject(uiEvent);
  }

  public static void DispatchInputSelectEvent(long uiEventKey, string str)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUIInputSelectEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUIInputSelectEvent>(uiEventKey);
    uiEvent.str = str;
    InputManager.Dispatch("InputUIInputSelectEvent", (IInputEventBase) uiEvent);
    HeapObjectPool<InputUIInputSelectEvent>.PutObject(uiEvent);
  }

  public static void DispatchDropdownEvent(long eventID, int num)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUIDropDownEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUIDropDownEvent>(eventID);
    uiEvent.m_num = num;
    InputManager.Dispatch("InputUIDropDownEvent", (IInputEventBase) uiEvent);
    HeapObjectPool<InputUIDropDownEvent>.PutObject(uiEvent);
  }

  public static void DispatchBeginDragEvent(long eventID, PointerEventData data)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUIOnBeginDragEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUIOnBeginDragEvent>(eventID);
    uiEvent.m_dragPosition = data.position;
    uiEvent.m_delta = data.delta;
    InputManager.Dispatch("InputUIOnBeginDragEvent", (IInputEventBase) uiEvent);
    HeapObjectPool<InputUIOnBeginDragEvent>.PutObject(uiEvent);
  }

  public static void DispatchMouseEvent(long eventID, bool isDown)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUIOnMouseEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUIOnMouseEvent>(eventID);
    uiEvent.m_isDown = isDown;
    uiEvent.m_type = isDown ? InputUIEventType.PressDown : InputUIEventType.PressUp;
    InputManager.Dispatch("InputUIOnMouseEvent", (IInputEventBase) uiEvent);
    HeapObjectPool<InputUIOnMouseEvent>.PutObject(uiEvent);
  }

  public static void DispatchEndDragEvent(long eventID, PointerEventData data)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUIOnEndDragEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUIOnEndDragEvent>(eventID);
    uiEvent.m_dragPosition = data.position;
    uiEvent.m_delta = data.delta;
    InputManager.Dispatch("InputUIOnEndDragEvent", (IInputEventBase) uiEvent);
    HeapObjectPool<InputUIOnEndDragEvent>.PutObject(uiEvent);
  }

  public static void DispatchSliderChangeEvent(long uiEventKey, float val)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUISliderChangeEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUISliderChangeEvent>(uiEventKey);
    uiEvent.value = val;
    InputManager.Dispatch("InputUISliderChangeEvent", (IInputEventBase) uiEvent);
    HeapObjectPool<InputUISliderChangeEvent>.PutObject(uiEvent);
  }

  public static void DispatchDoubleClickEvent(long eventID, InputUIEventType type)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUIDoubleClickEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUIDoubleClickEvent>(eventID);
    uiEvent.m_type = type;
    uiEvent.EventKey = InputUIDoubleClickEvent.GetEventKey(eventID);
    InputManager.Dispatch("InputUIDoubleClickEvent", (IInputEventBase) uiEvent);
    HeapObjectPool<InputUIDoubleClickEvent>.PutObject(uiEvent);
  }

  public static void DispatchRightClickEvent(long uiEventKey)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUIOnRightClickEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUIOnRightClickEvent>(uiEventKey);
    InputManager.Dispatch("InputUIOnRightClickEvent", (IInputEventBase) uiEvent);
    HeapObjectPool<InputUIOnRightClickEvent>.PutObject(uiEvent);
  }

  public static void DispatchUICustomButtonEvent(long uiEventKey, InputUIEventType type)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUICustomButtonEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUICustomButtonEvent>(uiEventKey);
    uiEvent.clickType = type;
    InputManager.Dispatch("InputUICustomButtonEvent", (IInputEventBase) uiEvent);
    HeapObjectPool<InputUICustomButtonEvent>.PutObject(uiEvent);
  }

  private static T GetUIEvent<T>(string UIName, string ComponentName, string parm) where T : InputUIEventBase, new()
  {
    T uiEvent = HeapObjectPool<T>.GetObject();
    uiEvent.Reset();
    uiEvent.m_name = UIName;
    uiEvent.m_compName = ComponentName;
    uiEvent.m_pram = parm;
    return uiEvent;
  }

  private static T GetUIEvent<T>(long eventKey) where T : InputUIEventBase, new()
  {
    T uiEvent = HeapObjectPool<T>.GetObject();
    uiEvent.Reset();
    uiEvent.m_eventID = eventKey;
    return uiEvent;
  }

  private static InputUIOnScrollEvent GetOnScrollEvent(long uiEventID, Vector2 position)
  {
    InputUIOnScrollEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUIOnScrollEvent>(uiEventID);
    uiEvent.m_pos = position;
    return uiEvent;
  }

  public static InputUIEventProxy.InputPanelButtonClickRegisterInfo GetHexPanelButtonOnClickListener(
    PanelButton button,
    long eventID,
    bool bCheckRightClick,
    InputEventHandle<InputUIOnClickEvent> callback)
  {
    InputUIEventProxy.InputPanelButtonClickRegisterInfo info = new InputUIEventProxy.InputPanelButtonClickRegisterInfo();
    info.eventKey = InputUIOnClickEvent.GetEventKey(eventID);
    info.callBack = callback;
    info.m_button = button;
    info.m_OnClick = (UnityAction) (() =>
    {
      if (info.IsInCD())
        return;
      info.StartCDCalculate();
      InputUIEventProxy.DispatchOnClickEvent(eventID, InputUIEventType.Click);
    });
    if (bCheckRightClick)
      info.m_OnRightClick = (UnityAction) (() =>
      {
        if (info.IsInCD())
          return;
        info.StartCDCalculate();
        InputUIEventProxy.DispatchOnClickEvent(eventID, InputUIEventType.RightClick);
      });
    info.AddListener();
    return info;
  }

  public static InputUIEventProxy.InputButtonManagerClickRegisterInfo GetHexButtonManagerOnClickListener(
    ButtonManager button,
    long eventID,
    InputEventHandle<InputUIOnClickEvent> callback)
  {
    InputUIEventProxy.InputButtonManagerClickRegisterInfo info = new InputUIEventProxy.InputButtonManagerClickRegisterInfo();
    info.eventKey = InputUIOnClickEvent.GetEventKey(eventID);
    info.callBack = callback;
    info.m_button = button;
    info.m_OnClick = (UnityAction) (() =>
    {
      if (info.IsInCD())
        return;
      info.StartCDCalculate();
      InputUIEventProxy.DispatchOnClickEvent(eventID, InputUIEventType.Click);
    });
    info.AddListener();
    return info;
  }

  public static InputUIEventProxy.InputShopButtonManagerClickRegisterInfo GetHexShopButtonManagerOnClickListener(
    ShopButtonManager button,
    long eventID,
    InputEventHandle<InputUIOnClickEvent> callback)
  {
    InputUIEventProxy.InputShopButtonManagerClickRegisterInfo info = new InputUIEventProxy.InputShopButtonManagerClickRegisterInfo();
    info.eventKey = InputUIOnClickEvent.GetEventKey(eventID);
    info.callBack = callback;
    info.m_button = button;
    info.m_OnClick = (UnityAction) (() =>
    {
      if (info.IsInCD())
        return;
      info.StartCDCalculate();
      InputUIEventProxy.DispatchOnClickEvent(eventID, InputUIEventType.Click);
    });
    info.AddListener();
    return info;
  }

  public static InputUIEventProxy.InputHexDropDownRegisterInfo GetHexDropdownListener(
    HexDropdown button,
    long eventID,
    InputEventHandle<InputUIDropDownEvent> callback)
  {
    InputUIEventProxy.InputHexDropDownRegisterInfo dropdownListener = new InputUIEventProxy.InputHexDropDownRegisterInfo();
    dropdownListener.eventKey = InputUIDropDownEvent.GetEventKey(eventID);
    dropdownListener.callBack = callback;
    dropdownListener.m_dropdown = button;
    dropdownListener.m_dropChange = (UnityAction<int>) (num => InputUIEventProxy.DispatchDropdownEvent(eventID, num));
    dropdownListener.AddListener();
    return dropdownListener;
  }

  public static InputUIEventProxy.InputHexHorizontalSelectorRegisterInfo GetHexHorizontalSelectorListener(
    HorizontalSelector horizontalSelector,
    long eventID,
    InputEventHandle<InputUIHorizontalSelectorEvent> callback)
  {
    InputUIEventProxy.InputHexHorizontalSelectorRegisterInfo selectorListener = new InputUIEventProxy.InputHexHorizontalSelectorRegisterInfo();
    selectorListener.eventKey = InputUIHorizontalSelectorEvent.GetEventKey(eventID);
    selectorListener.callBack = callback;
    selectorListener.m_horizontalSelector = horizontalSelector;
    selectorListener.m_horizontalSelectorChange = (UnityAction<int>) (num => InputUIEventProxy.DispatchDropdownEvent(eventID, num));
    selectorListener.AddListener();
    return selectorListener;
  }

  public static InputUIEventProxy.InpuHextSwitchManagerRegisterInfo GetHexSwitchManagerListener(
    SwitchManager switchManager,
    long eventID,
    InputEventHandle<InputUIToggleChangeEvent> callback)
  {
    InputUIEventProxy.InpuHextSwitchManagerRegisterInfo switchManagerListener = new InputUIEventProxy.InpuHextSwitchManagerRegisterInfo();
    switchManagerListener.eventKey = InputUIToggleChangeEvent.GetEventKey(eventID);
    switchManagerListener.callBack = callback;
    switchManagerListener.m_switchManager = switchManager;
    switchManagerListener.m_SwitchChange = (UnityAction<bool>) (isOn => InputUIEventProxy.DispatchToggleChangeEvent(eventID, isOn));
    switchManagerListener.AddListener();
    return switchManagerListener;
  }

  public static InputUIEventProxy.InputSpotButtonManagerClickRegisterInfo GetHexSpotButtonManagerListener(
    SpotButtonManager button,
    long eventID,
    InputEventHandle<InputUIOnClickEvent> callback)
  {
    InputUIEventProxy.InputSpotButtonManagerClickRegisterInfo info = new InputUIEventProxy.InputSpotButtonManagerClickRegisterInfo();
    info.eventKey = InputUIOnClickEvent.GetEventKey(eventID);
    info.callBack = callback;
    info.m_button = button;
    info.m_OnClick = (UnityAction) (() =>
    {
      if (info.IsInCD())
        return;
      info.StartCDCalculate();
      InputUIEventProxy.DispatchOnClickEvent(eventID, InputUIEventType.Click);
    });
    info.AddListener();
    return info;
  }

  public static InputUIEventProxy.InputHexNewsSliderRegisterInfo GetHexNewsSliderListener(
    NewsSlider newsSlider,
    long eventID,
    InputEventHandle<InputUIDropDownEvent> callback)
  {
    InputUIEventProxy.InputHexNewsSliderRegisterInfo newsSliderListener = new InputUIEventProxy.InputHexNewsSliderRegisterInfo();
    newsSliderListener.eventKey = InputUIDropDownEvent.GetEventKey(eventID);
    newsSliderListener.callBack = callback;
    newsSliderListener.m_newsSlider = newsSlider;
    newsSliderListener.m_clickChange = (UnityAction<int>) (num => InputUIEventProxy.DispatchDropdownEvent(eventID, num));
    newsSliderListener.AddListener();
    return newsSliderListener;
  }

  public static void DispatchHorizontalSelectorEvent(long eventID, int num)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    InputUIHorizontalSelectorEvent uiEvent = InputUIEventProxy.GetUIEvent<InputUIHorizontalSelectorEvent>(eventID);
    uiEvent.m_num = num;
    InputManager.Dispatch("InputUIHorizontalSelectorEvent", (IInputEventBase) uiEvent);
    HeapObjectPool<InputUIHorizontalSelectorEvent>.PutObject(uiEvent);
  }

  [LuaCallCSharp(GenFlag.No)]
  public abstract class InputCooldownRegisterInfo<T> : InputEventRegisterInfo<T> where T : IInputEventBase
  {
    private float cdSecond = 0.3f;
    private int cdInvokeNum;
    private CoroutineHandle corHandle;
    protected GameObject targetObject;

    public bool inCD { private set; get; }

    public void StartCDCalculate()
    {
      if ((UnityEngine.Object) this.targetObject == (UnityEngine.Object) null || this.inCD)
        return;
      this.inCD = true;
      this.cdInvokeNum = 0;
      if (this.corHandle.IsValid)
        Timing.KillCoroutines(this.corHandle);
      this.corHandle = Timing.CallDelayed(this.cdSecond, new Action(this.ResetCD), this.targetObject);
    }

    public bool IsInCD()
    {
      if (this.inCD && this.cdInvokeNum <= 2)
      {
        ++this.cdInvokeNum;
        return true;
      }
      this.ResetCD();
      return false;
    }

    protected void ResetCD()
    {
      if (this.corHandle.IsValid)
        Timing.KillCoroutines(this.corHandle);
      this.inCD = false;
      this.cdInvokeNum = 0;
    }

    public override void OnInit() => this.ResetCD();

    public override void OnPop() => this.ResetCD();
  }

  public class InputPanelButtonClickRegisterInfo : 
    InputUIEventProxy.InputCooldownRegisterInfo<InputUIOnClickEvent>
  {
    public PanelButton m_button;
    public UnityAction m_OnClick;
    public UnityAction m_OnRightClick;

    public override void RemoveListener()
    {
      this.ResetCD();
      base.RemoveListener();
      this.m_button.onClick.RemoveListener(this.m_OnClick);
      EventTrigger component = this.m_button.GetComponent<EventTrigger>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        component.triggers.RemoveAll((Predicate<EventTrigger.Entry>) (e => e.eventID == EventTriggerType.PointerClick));
      this.m_button = (PanelButton) null;
      this.targetObject = (GameObject) null;
    }

    public override void AddListener()
    {
      base.AddListener();
      this.targetObject = this.m_button.gameObject;
      if (this.m_OnRightClick == null)
      {
        this.m_button.onClick.AddListener(this.m_OnClick);
      }
      else
      {
        EventTrigger eventTrigger = this.m_button.gameObject.SafeAddComponent<EventTrigger>();
        if (eventTrigger.triggers.Exists((Predicate<EventTrigger.Entry>) (e => e.eventID == EventTriggerType.PointerClick)))
          return;
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.PointerClick;
        entry.callback.AddListener((UnityAction<BaseEventData>) (eventData =>
        {
          if (!(eventData is PointerEventData pointerEventData2))
            return;
          if (pointerEventData2.button == PointerEventData.InputButton.Right)
          {
            UnityAction onRightClick = this.m_OnRightClick;
            if (onRightClick == null)
              return;
            onRightClick();
          }
          else
          {
            if (pointerEventData2.button != PointerEventData.InputButton.Left)
              return;
            UnityAction onClick = this.m_OnClick;
            if (onClick == null)
              return;
            onClick();
          }
        }));
        eventTrigger.triggers.Add(entry);
      }
    }
  }

  [LuaCallCSharp(GenFlag.No)]
  public class InputButtonManagerClickRegisterInfo : 
    InputUIEventProxy.InputCooldownRegisterInfo<InputUIOnClickEvent>
  {
    public ButtonManager m_button;
    public UnityAction m_OnClick;

    public override void RemoveListener()
    {
      this.ResetCD();
      base.RemoveListener();
      this.m_button.onClick.RemoveListener(this.m_OnClick);
      this.m_button = (ButtonManager) null;
      this.targetObject = (GameObject) null;
    }

    public override void AddListener()
    {
      base.AddListener();
      this.targetObject = this.m_button.gameObject;
      this.m_button.onClick.AddListener(this.m_OnClick);
    }
  }

  [LuaCallCSharp(GenFlag.No)]
  public class InputSpotButtonManagerClickRegisterInfo : 
    InputUIEventProxy.InputCooldownRegisterInfo<InputUIOnClickEvent>
  {
    public SpotButtonManager m_button;
    public UnityAction m_OnClick;

    public override void RemoveListener()
    {
      this.ResetCD();
      base.RemoveListener();
      this.m_button.onClick.RemoveListener(this.m_OnClick);
      this.m_button = (SpotButtonManager) null;
      this.targetObject = (GameObject) null;
    }

    public override void AddListener()
    {
      base.AddListener();
      this.targetObject = this.m_button.gameObject;
      this.m_button.onClick.AddListener(this.m_OnClick);
    }
  }

  [LuaCallCSharp(GenFlag.No)]
  public class InputShopButtonManagerClickRegisterInfo : 
    InputUIEventProxy.InputCooldownRegisterInfo<InputUIOnClickEvent>
  {
    public ShopButtonManager m_button;
    public UnityAction m_OnClick;

    public override void RemoveListener()
    {
      this.ResetCD();
      base.RemoveListener();
      this.m_button.onClick.RemoveListener(this.m_OnClick);
      this.m_button = (ShopButtonManager) null;
      this.targetObject = (GameObject) null;
    }

    public override void AddListener()
    {
      base.AddListener();
      this.targetObject = this.m_button.gameObject;
      this.m_button.onClick.AddListener(this.m_OnClick);
    }
  }

  [LuaCallCSharp(GenFlag.No)]
  public class InputHexDropDownRegisterInfo : InputEventRegisterInfo<InputUIDropDownEvent>
  {
    public HexDropdown m_dropdown;
    public UnityAction<int> m_dropChange;

    public override void RemoveListener()
    {
      base.RemoveListener();
      this.m_dropdown.onValueChanged.RemoveListener(this.m_dropChange);
      this.m_dropdown = (HexDropdown) null;
    }

    public override void AddListener()
    {
      base.AddListener();
      this.m_dropdown.onValueChanged.AddListener(this.m_dropChange);
    }
  }

  [LuaCallCSharp(GenFlag.No)]
  public class InputHexHorizontalSelectorRegisterInfo : 
    InputEventRegisterInfo<InputUIHorizontalSelectorEvent>
  {
    public HorizontalSelector m_horizontalSelector;
    public UnityAction<int> m_horizontalSelectorChange;

    public override void RemoveListener()
    {
      base.RemoveListener();
      this.m_horizontalSelector.onValueChanged.RemoveListener(this.m_horizontalSelectorChange);
      this.m_horizontalSelector = (HorizontalSelector) null;
    }

    public override void AddListener()
    {
      base.AddListener();
      this.m_horizontalSelector.onValueChanged.AddListener(this.m_horizontalSelectorChange);
    }
  }

  [LuaCallCSharp(GenFlag.No)]
  public class InpuHextSwitchManagerRegisterInfo : InputEventRegisterInfo<InputUIToggleChangeEvent>
  {
    public SwitchManager m_switchManager;
    public UnityAction<bool> m_SwitchChange;

    public override void RemoveListener()
    {
      base.RemoveListener();
      this.m_switchManager.onValueChanged.RemoveListener(this.m_SwitchChange);
      this.m_SwitchChange = (UnityAction<bool>) null;
    }

    public override void AddListener()
    {
      base.AddListener();
      this.m_switchManager.onValueChanged.AddListener(this.m_SwitchChange);
    }
  }

  [LuaCallCSharp(GenFlag.No)]
  public class InputHexNewsSliderRegisterInfo : InputEventRegisterInfo<InputUIDropDownEvent>
  {
    public NewsSlider m_newsSlider;
    public UnityAction<int> m_clickChange;

    public override void RemoveListener()
    {
      base.RemoveListener();
      this.m_newsSlider.itemClickEvent.RemoveListener(this.m_clickChange);
      this.m_newsSlider = (NewsSlider) null;
    }

    public override void AddListener()
    {
      base.AddListener();
      this.m_newsSlider.itemClickEvent.AddListener(this.m_clickChange);
    }
  }
}
