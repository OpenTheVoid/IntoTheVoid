// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.InputUIEventProxyWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.UI;
using Michsky.UI.Hex;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class InputUIEventProxyWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (InputUIEventProxy);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(InputUIEventProxyWrap.__CreateInstance), 49, 1, 1);
    Utils.RegisterFunc(L, -4, "GetOnClickListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetOnClickListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOnSliderChangeListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetOnSliderChangeListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetToggleChangeListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetToggleChangeListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetScrollRectChangeListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetScrollRectChangeListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetScrollRectBeginDragListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetScrollRectBeginDragListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetScrollRectEndDragListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetScrollRectEndDragListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetLongPressListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetLongPressListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOnInputFieldListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetOnInputFieldListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOnInputEndListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetOnInputEndListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOnInputSelectListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetOnInputSelectListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetDropDownListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetDropDownListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOnDragListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetOnDragListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOnBeginDragListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetOnBeginDragListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOnEndDragListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetOnEndDragListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOnMouseUpListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetOnMouseUpListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOnDragMoveEndListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetOnDragMoveEndListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOnMouseDownListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetOnMouseDownListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOnMouseEnterListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetOnMouseEnterListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOnMouseExitListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetOnMouseExitListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOnScrollListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetOnScrollListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetDoubleClickListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetDoubleClickListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOnRightClickListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetOnRightClickListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOnUICustomButtonListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetOnUICustomButtonListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchOnClickEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchOnClickEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchToggleChangeEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchToggleChangeEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchLongPressEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchLongPressEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchScrollEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchScrollEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchDragEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchDragEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchInputingEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchInputingEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchInputEndEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchInputEndEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchInputSelectEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchInputSelectEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchDropdownEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchDropdownEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchBeginDragEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchBeginDragEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchMouseEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchMouseEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchEndDragEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchEndDragEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchSliderChangeEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchSliderChangeEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchDoubleClickEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchDoubleClickEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchRightClickEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchRightClickEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchUICustomButtonEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchUICustomButtonEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetHexPanelButtonOnClickListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetHexPanelButtonOnClickListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetHexButtonManagerOnClickListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetHexButtonManagerOnClickListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetHexShopButtonManagerOnClickListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetHexShopButtonManagerOnClickListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetHexDropdownListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetHexDropdownListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetHexHorizontalSelectorListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetHexHorizontalSelectorListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetHexSwitchManagerListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetHexSwitchManagerListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetHexSpotButtonManagerListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetHexSpotButtonManagerListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetHexNewsSliderListener", new lua_CSFunction(InputUIEventProxyWrap._m_GetHexNewsSliderListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchHorizontalSelectorEvent", new lua_CSFunction(InputUIEventProxyWrap._m_DispatchHorizontalSelectorEvent_xlua_st_));
    Utils.RegisterFunc(L, -2, "IsUIActive", new lua_CSFunction(InputUIEventProxyWrap._g_get_IsUIActive));
    Utils.RegisterFunc(L, -1, "IsUIActive", new lua_CSFunction(InputUIEventProxyWrap._s_set_IsUIActive));
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        InputUIEventProxy o = new InputUIEventProxy();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to InputUIEventProxy constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnClickListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputButtonClickRegisterInfo onClickListener = InputUIEventProxy.GetOnClickListener((Button) objectTranslator.GetObject(L, 1, typeof (Button)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIOnClickEvent>>(L, 3));
      objectTranslator.Push(L, (object) onClickListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnSliderChangeListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputSliderRegisterInfo sliderChangeListener = InputUIEventProxy.GetOnSliderChangeListener((Slider) objectTranslator.GetObject(L, 1, typeof (Slider)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUISliderChangeEvent>>(L, 3));
      objectTranslator.Push(L, (object) sliderChangeListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetToggleChangeListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputToggleClickRegisterInfo toggleChangeListener = InputUIEventProxy.GetToggleChangeListener((Toggle) objectTranslator.GetObject(L, 1, typeof (Toggle)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIToggleChangeEvent>>(L, 3));
      objectTranslator.Push(L, (object) toggleChangeListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetScrollRectChangeListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputScrollRectRegisterInfo rectChangeListener = InputUIEventProxy.GetScrollRectChangeListener((ScrollRect) objectTranslator.GetObject(L, 1, typeof (ScrollRect)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIOnScrollEvent>>(L, 3));
      objectTranslator.Push(L, (object) rectChangeListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetScrollRectBeginDragListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputScrollRectBeginDragRegisterInfo beginDragListener = InputUIEventProxy.GetScrollRectBeginDragListener((ScrollRect) objectTranslator.GetObject(L, 1, typeof (ScrollRect)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIOnBeginDragEvent>>(L, 3));
      objectTranslator.Push(L, (object) beginDragListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetScrollRectEndDragListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputScrollRectEndDragRegisterInfo rectEndDragListener = InputUIEventProxy.GetScrollRectEndDragListener((ScrollRect) objectTranslator.GetObject(L, 1, typeof (ScrollRect)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIOnEndDragEvent>>(L, 3));
      objectTranslator.Push(L, (object) rectEndDragListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLongPressListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputEventRegisterInfo<InputUILongPressEvent> longPressListener = InputUIEventProxy.GetLongPressListener((LongPressAcceptor) objectTranslator.GetObject(L, 1, typeof (LongPressAcceptor)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUILongPressEvent>>(L, 3));
      objectTranslator.Push(L, (object) longPressListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnInputFieldListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputFieldRegisterInfo inputFieldListener = InputUIEventProxy.GetOnInputFieldListener((TMP_InputField) objectTranslator.GetObject(L, 1, typeof (TMP_InputField)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIInputFieldEvent>>(L, 3));
      objectTranslator.Push(L, (object) inputFieldListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnInputEndListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputEndRegisterInfo inputEndListener = InputUIEventProxy.GetOnInputEndListener((TMP_InputField) objectTranslator.GetObject(L, 1, typeof (TMP_InputField)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIInputEndEvent>>(L, 3));
      objectTranslator.Push(L, (object) inputEndListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnInputSelectListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputSelectRegisterInfo inputSelectListener = InputUIEventProxy.GetOnInputSelectListener((TMP_InputField) objectTranslator.GetObject(L, 1, typeof (TMP_InputField)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIInputSelectEvent>>(L, 3));
      objectTranslator.Push(L, (object) inputSelectListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDropDownListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputDropdownRegisterInfo dropDownListener = InputUIEventProxy.GetDropDownListener((TMP_Dropdown) objectTranslator.GetObject(L, 1, typeof (TMP_Dropdown)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIDropDownEvent>>(L, 3));
      objectTranslator.Push(L, (object) dropDownListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnDragListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputEventRegisterInfo<InputUIOnDragEvent> onDragListener = InputUIEventProxy.GetOnDragListener((DragAcceptor) objectTranslator.GetObject(L, 1, typeof (DragAcceptor)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIOnDragEvent>>(L, 3));
      objectTranslator.Push(L, (object) onDragListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnBeginDragListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputBeginDragRegisterInfo beginDragListener = InputUIEventProxy.GetOnBeginDragListener((DragAcceptor) objectTranslator.GetObject(L, 1, typeof (DragAcceptor)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIOnBeginDragEvent>>(L, 3));
      objectTranslator.Push(L, (object) beginDragListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnEndDragListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputEndDragRegisterInfo onEndDragListener = InputUIEventProxy.GetOnEndDragListener((DragAcceptor) objectTranslator.GetObject(L, 1, typeof (DragAcceptor)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIOnEndDragEvent>>(L, 3));
      objectTranslator.Push(L, (object) onEndDragListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnMouseUpListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputMouseUpRegisterInfo onMouseUpListener = InputUIEventProxy.GetOnMouseUpListener((DragAcceptor) objectTranslator.GetObject(L, 1, typeof (DragAcceptor)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIOnMouseEvent>>(L, 3));
      objectTranslator.Push(L, (object) onMouseUpListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnDragMoveEndListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputMoveEndRegisterInfo dragMoveEndListener = InputUIEventProxy.GetOnDragMoveEndListener((DragMoveComponent) objectTranslator.GetObject(L, 1, typeof (DragMoveComponent)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIOnMouseEvent>>(L, 3));
      objectTranslator.Push(L, (object) dragMoveEndListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnMouseDownListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputMouseDownRegisterInfo mouseDownListener = InputUIEventProxy.GetOnMouseDownListener((DragAcceptor) objectTranslator.GetObject(L, 1, typeof (DragAcceptor)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIOnMouseEvent>>(L, 3));
      objectTranslator.Push(L, (object) mouseDownListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnMouseEnterListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputMouseEnterRegisterInfo mouseEnterListener = InputUIEventProxy.GetOnMouseEnterListener((DragAcceptor) objectTranslator.GetObject(L, 1, typeof (DragAcceptor)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIOnMouseEvent>>(L, 3));
      objectTranslator.Push(L, (object) mouseEnterListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnMouseExitListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputMouseExistRegisterInfo mouseExitListener = InputUIEventProxy.GetOnMouseExitListener((DragAcceptor) objectTranslator.GetObject(L, 1, typeof (DragAcceptor)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIOnMouseEvent>>(L, 3));
      objectTranslator.Push(L, (object) mouseExitListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnScrollListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputEventRegisterInfo<InputUIOnScrollEvent> onScrollListener = InputUIEventProxy.GetOnScrollListener(XLua.LuaDLL.Lua.lua_toint64(L, 1), objectTranslator.GetDelegate<InputEventHandle<InputUIOnScrollEvent>>(L, 2));
      objectTranslator.Push(L, (object) onScrollListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDoubleClickListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputEventRegisterInfo<InputUIDoubleClickEvent> doubleClickListener = InputUIEventProxy.GetDoubleClickListener((DoubleClickAcceptor) objectTranslator.GetObject(L, 1, typeof (DoubleClickAcceptor)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIDoubleClickEvent>>(L, 3));
      objectTranslator.Push(L, (object) doubleClickListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnRightClickListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputButtonRightClickRegisterInfo rightClickListener = InputUIEventProxy.GetOnRightClickListener((Button) objectTranslator.GetObject(L, 1, typeof (Button)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIOnRightClickEvent>>(L, 3));
      objectTranslator.Push(L, (object) rightClickListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnUICustomButtonListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputUICustomButtonRegisterInfo customButtonListener = InputUIEventProxy.GetOnUICustomButtonListener((UICustomButton) objectTranslator.GetObject(L, 1, typeof (UICustomButton)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUICustomButtonEvent>>(L, 3));
      objectTranslator.Push(L, (object) customButtonListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchOnClickEvent_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      long uiEventKey = XLua.LuaDLL.Lua.lua_toint64(L, 1);
      InputUIEventType val;
      objectTranslator.Get(L, 2, out val);
      int type = (int) val;
      InputUIEventProxy.DispatchOnClickEvent(uiEventKey, (InputUIEventType) type);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchToggleChangeEvent_xlua_st_(IntPtr L)
  {
    try
    {
      InputUIEventProxy.DispatchToggleChangeEvent(XLua.LuaDLL.Lua.lua_toint64(L, 1), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchLongPressEvent_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      long uiEventID = XLua.LuaDLL.Lua.lua_toint64(L, 1);
      InputUIEventType val;
      objectTranslator.Get(L, 2, out val);
      int type = (int) val;
      InputUIEventProxy.DispatchLongPressEvent(uiEventID, (InputUIEventType) type);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchScrollEvent_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      long uiEventID = XLua.LuaDLL.Lua.lua_toint64(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      Vector2 position = val;
      InputUIEventProxy.DispatchScrollEvent(uiEventID, position);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchDragEvent_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      long eventID = XLua.LuaDLL.Lua.lua_toint64(L, 1);
      IntPtr L1 = L;
      System.Type type = typeof (PointerEventData);
      PointerEventData data = (PointerEventData) objectTranslator.GetObject(L1, 2, type);
      InputUIEventProxy.DispatchDragEvent(eventID, data);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchInputingEvent_xlua_st_(IntPtr L)
  {
    try
    {
      InputUIEventProxy.DispatchInputingEvent(XLua.LuaDLL.Lua.lua_toint64(L, 1), XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchInputEndEvent_xlua_st_(IntPtr L)
  {
    try
    {
      InputUIEventProxy.DispatchInputEndEvent(XLua.LuaDLL.Lua.lua_toint64(L, 1), XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchInputSelectEvent_xlua_st_(IntPtr L)
  {
    try
    {
      InputUIEventProxy.DispatchInputSelectEvent(XLua.LuaDLL.Lua.lua_toint64(L, 1), XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchDropdownEvent_xlua_st_(IntPtr L)
  {
    try
    {
      InputUIEventProxy.DispatchDropdownEvent(XLua.LuaDLL.Lua.lua_toint64(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchBeginDragEvent_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      long eventID = XLua.LuaDLL.Lua.lua_toint64(L, 1);
      IntPtr L1 = L;
      System.Type type = typeof (PointerEventData);
      PointerEventData data = (PointerEventData) objectTranslator.GetObject(L1, 2, type);
      InputUIEventProxy.DispatchBeginDragEvent(eventID, data);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchMouseEvent_xlua_st_(IntPtr L)
  {
    try
    {
      InputUIEventProxy.DispatchMouseEvent(XLua.LuaDLL.Lua.lua_toint64(L, 1), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchEndDragEvent_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      long eventID = XLua.LuaDLL.Lua.lua_toint64(L, 1);
      IntPtr L1 = L;
      System.Type type = typeof (PointerEventData);
      PointerEventData data = (PointerEventData) objectTranslator.GetObject(L1, 2, type);
      InputUIEventProxy.DispatchEndDragEvent(eventID, data);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchSliderChangeEvent_xlua_st_(IntPtr L)
  {
    try
    {
      InputUIEventProxy.DispatchSliderChangeEvent(XLua.LuaDLL.Lua.lua_toint64(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchDoubleClickEvent_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      long eventID = XLua.LuaDLL.Lua.lua_toint64(L, 1);
      InputUIEventType val;
      objectTranslator.Get(L, 2, out val);
      int type = (int) val;
      InputUIEventProxy.DispatchDoubleClickEvent(eventID, (InputUIEventType) type);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchRightClickEvent_xlua_st_(IntPtr L)
  {
    try
    {
      InputUIEventProxy.DispatchRightClickEvent(XLua.LuaDLL.Lua.lua_toint64(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchUICustomButtonEvent_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      long uiEventKey = XLua.LuaDLL.Lua.lua_toint64(L, 1);
      InputUIEventType val;
      objectTranslator.Get(L, 2, out val);
      int type = (int) val;
      InputUIEventProxy.DispatchUICustomButtonEvent(uiEventKey, (InputUIEventType) type);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHexPanelButtonOnClickListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputUIEventProxy.InputPanelButtonClickRegisterInfo buttonOnClickListener = InputUIEventProxy.GetHexPanelButtonOnClickListener((PanelButton) objectTranslator.GetObject(L, 1, typeof (PanelButton)), XLua.LuaDLL.Lua.lua_toint64(L, 2), XLua.LuaDLL.Lua.lua_toboolean(L, 3), objectTranslator.GetDelegate<InputEventHandle<InputUIOnClickEvent>>(L, 4));
      objectTranslator.Push(L, (object) buttonOnClickListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHexButtonManagerOnClickListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputUIEventProxy.InputButtonManagerClickRegisterInfo managerOnClickListener = InputUIEventProxy.GetHexButtonManagerOnClickListener((ButtonManager) objectTranslator.GetObject(L, 1, typeof (ButtonManager)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIOnClickEvent>>(L, 3));
      objectTranslator.Push(L, (object) managerOnClickListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHexShopButtonManagerOnClickListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputUIEventProxy.InputShopButtonManagerClickRegisterInfo managerOnClickListener = InputUIEventProxy.GetHexShopButtonManagerOnClickListener((ShopButtonManager) objectTranslator.GetObject(L, 1, typeof (ShopButtonManager)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIOnClickEvent>>(L, 3));
      objectTranslator.Push(L, (object) managerOnClickListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHexDropdownListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputUIEventProxy.InputHexDropDownRegisterInfo dropdownListener = InputUIEventProxy.GetHexDropdownListener((HexDropdown) objectTranslator.GetObject(L, 1, typeof (HexDropdown)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIDropDownEvent>>(L, 3));
      objectTranslator.Push(L, (object) dropdownListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHexHorizontalSelectorListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputUIEventProxy.InputHexHorizontalSelectorRegisterInfo selectorListener = InputUIEventProxy.GetHexHorizontalSelectorListener((HorizontalSelector) objectTranslator.GetObject(L, 1, typeof (HorizontalSelector)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIHorizontalSelectorEvent>>(L, 3));
      objectTranslator.Push(L, (object) selectorListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHexSwitchManagerListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputUIEventProxy.InpuHextSwitchManagerRegisterInfo switchManagerListener = InputUIEventProxy.GetHexSwitchManagerListener((SwitchManager) objectTranslator.GetObject(L, 1, typeof (SwitchManager)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIToggleChangeEvent>>(L, 3));
      objectTranslator.Push(L, (object) switchManagerListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHexSpotButtonManagerListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputUIEventProxy.InputSpotButtonManagerClickRegisterInfo buttonManagerListener = InputUIEventProxy.GetHexSpotButtonManagerListener((SpotButtonManager) objectTranslator.GetObject(L, 1, typeof (SpotButtonManager)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIOnClickEvent>>(L, 3));
      objectTranslator.Push(L, (object) buttonManagerListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHexNewsSliderListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputUIEventProxy.InputHexNewsSliderRegisterInfo newsSliderListener = InputUIEventProxy.GetHexNewsSliderListener((NewsSlider) objectTranslator.GetObject(L, 1, typeof (NewsSlider)), XLua.LuaDLL.Lua.lua_toint64(L, 2), objectTranslator.GetDelegate<InputEventHandle<InputUIDropDownEvent>>(L, 3));
      objectTranslator.Push(L, (object) newsSliderListener);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchHorizontalSelectorEvent_xlua_st_(IntPtr L)
  {
    try
    {
      InputUIEventProxy.DispatchHorizontalSelectorEvent(XLua.LuaDLL.Lua.lua_toint64(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsUIActive(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, InputUIEventProxy.IsUIActive);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IsUIActive(IntPtr L)
  {
    try
    {
      InputUIEventProxy.IsUIActive = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
