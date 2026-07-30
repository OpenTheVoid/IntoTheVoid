// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DragUIInputWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.EventSystems;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DragUIInputWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (DragUIInput);
    Utils.BeginObjectRegister(type, L, translator, 0, 12, 6, 5);
    Utils.RegisterFunc(L, -3, "InitEvent", new lua_CSFunction(DragUIInputWrap._m_InitEvent));
    Utils.RegisterFunc(L, -3, "RemoveListener", new lua_CSFunction(DragUIInputWrap._m_RemoveListener));
    Utils.RegisterFunc(L, -3, "OnBeginDrag", new lua_CSFunction(DragUIInputWrap._m_OnBeginDrag));
    Utils.RegisterFunc(L, -3, "OnDrag", new lua_CSFunction(DragUIInputWrap._m_OnDrag));
    Utils.RegisterFunc(L, -3, "OnEndDrag", new lua_CSFunction(DragUIInputWrap._m_OnEndDrag));
    Utils.RegisterFunc(L, -3, "OnPointerDown", new lua_CSFunction(DragUIInputWrap._m_OnPointerDown));
    Utils.RegisterFunc(L, -3, "OnPointerUp", new lua_CSFunction(DragUIInputWrap._m_OnPointerUp));
    Utils.RegisterFunc(L, -3, "OnMouseDownEvent", new lua_CSFunction(DragUIInputWrap._m_OnMouseDownEvent));
    Utils.RegisterFunc(L, -3, "OnMouseUpEvent", new lua_CSFunction(DragUIInputWrap._m_OnMouseUpEvent));
    Utils.RegisterFunc(L, -3, "OnEndDragEvent", new lua_CSFunction(DragUIInputWrap._m_OnEndDragEvent));
    Utils.RegisterFunc(L, -3, "OnDragEvent", new lua_CSFunction(DragUIInputWrap._m_OnDragEvent));
    Utils.RegisterFunc(L, -3, "OnBeginDragEvent", new lua_CSFunction(DragUIInputWrap._m_OnBeginDragEvent));
    Utils.RegisterFunc(L, -2, "triggerNum", new lua_CSFunction(DragUIInputWrap._g_get_triggerNum));
    Utils.RegisterFunc(L, -2, "m_begionDrag", new lua_CSFunction(DragUIInputWrap._g_get_m_begionDrag));
    Utils.RegisterFunc(L, -2, "m_onDrag", new lua_CSFunction(DragUIInputWrap._g_get_m_onDrag));
    Utils.RegisterFunc(L, -2, "m_endDrag", new lua_CSFunction(DragUIInputWrap._g_get_m_endDrag));
    Utils.RegisterFunc(L, -2, "inputUIOnMouseEventDown", new lua_CSFunction(DragUIInputWrap._g_get_inputUIOnMouseEventDown));
    Utils.RegisterFunc(L, -2, "inputUIOnMouseEventUp", new lua_CSFunction(DragUIInputWrap._g_get_inputUIOnMouseEventUp));
    Utils.RegisterFunc(L, -1, "m_begionDrag", new lua_CSFunction(DragUIInputWrap._s_set_m_begionDrag));
    Utils.RegisterFunc(L, -1, "m_onDrag", new lua_CSFunction(DragUIInputWrap._s_set_m_onDrag));
    Utils.RegisterFunc(L, -1, "m_endDrag", new lua_CSFunction(DragUIInputWrap._s_set_m_endDrag));
    Utils.RegisterFunc(L, -1, "inputUIOnMouseEventDown", new lua_CSFunction(DragUIInputWrap._s_set_inputUIOnMouseEventDown));
    Utils.RegisterFunc(L, -1, "inputUIOnMouseEventUp", new lua_CSFunction(DragUIInputWrap._s_set_inputUIOnMouseEventUp));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(DragUIInputWrap.__CreateInstance), 1, 0, 0);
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
        DragUIInput o = new DragUIInput();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DragUIInput constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InitEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragUIInput csObj = (DragUIInput) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 5 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) || XLua.LuaDLL.Lua.lua_isint64(L, 2)) && objectTranslator.Assignable<InputDragHandleEvent>(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<Action<bool>>(L, 5))
      {
        long uIEventKey = XLua.LuaDLL.Lua.lua_toint64(L, 2);
        InputDragHandleEvent dragEvent = objectTranslator.GetDelegate<InputDragHandleEvent>(L, 3);
        bool checkOverlap = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        Action<bool> triggerEve = objectTranslator.GetDelegate<Action<bool>>(L, 5);
        csObj.InitEvent(uIEventKey, dragEvent, checkOverlap, triggerEve);
        return 0;
      }
      if (num == 4 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) || XLua.LuaDLL.Lua.lua_isint64(L, 2)) && objectTranslator.Assignable<InputDragHandleEvent>(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        long uIEventKey = XLua.LuaDLL.Lua.lua_toint64(L, 2);
        InputDragHandleEvent dragEvent = objectTranslator.GetDelegate<InputDragHandleEvent>(L, 3);
        bool checkOverlap = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        csObj.InitEvent(uIEventKey, dragEvent, checkOverlap);
        return 0;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER != XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (!XLua.LuaDLL.Lua.lua_isint64(L, 2))
            goto label_10;
        }
        if (objectTranslator.Assignable<InputDragHandleEvent>(L, 3))
        {
          long uIEventKey = XLua.LuaDLL.Lua.lua_toint64(L, 2);
          InputDragHandleEvent dragEvent = objectTranslator.GetDelegate<InputDragHandleEvent>(L, 3);
          csObj.InitEvent(uIEventKey, dragEvent);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DragUIInput.InitEvent!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveListener(IntPtr L)
  {
    try
    {
      ((DragUIInput) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveListener();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBeginDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragUIInput) objectTranslator.FastGetCSObj(L, 1)).OnBeginDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragUIInput) objectTranslator.FastGetCSObj(L, 1)).OnDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnEndDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragUIInput) objectTranslator.FastGetCSObj(L, 1)).OnEndDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPointerDown(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragUIInput) objectTranslator.FastGetCSObj(L, 1)).OnPointerDown((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPointerUp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragUIInput) objectTranslator.FastGetCSObj(L, 1)).OnPointerUp((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnMouseDownEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragUIInput) objectTranslator.FastGetCSObj(L, 1)).OnMouseDownEvent((InputUIOnMouseEvent) objectTranslator.GetObject(L, 2, typeof (InputUIOnMouseEvent)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnMouseUpEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragUIInput) objectTranslator.FastGetCSObj(L, 1)).OnMouseUpEvent((InputUIOnMouseEvent) objectTranslator.GetObject(L, 2, typeof (InputUIOnMouseEvent)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnEndDragEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragUIInput) objectTranslator.FastGetCSObj(L, 1)).OnEndDragEvent((InputUIOnEndDragEvent) objectTranslator.GetObject(L, 2, typeof (InputUIOnEndDragEvent)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnDragEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragUIInput) objectTranslator.FastGetCSObj(L, 1)).OnDragEvent((InputUIOnDragEvent) objectTranslator.GetObject(L, 2, typeof (InputUIOnDragEvent)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBeginDragEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragUIInput) objectTranslator.FastGetCSObj(L, 1)).OnBeginDragEvent((InputUIOnBeginDragEvent) objectTranslator.GetObject(L, 2, typeof (InputUIOnBeginDragEvent)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_triggerNum(IntPtr L)
  {
    try
    {
      DragUIInput csObj = (DragUIInput) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.triggerNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_begionDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragUIInput csObj = (DragUIInput) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_begionDrag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_onDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragUIInput csObj = (DragUIInput) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_onDrag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_endDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragUIInput csObj = (DragUIInput) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_endDrag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_inputUIOnMouseEventDown(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragUIInput csObj = (DragUIInput) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.inputUIOnMouseEventDown);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_inputUIOnMouseEventUp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragUIInput csObj = (DragUIInput) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.inputUIOnMouseEventUp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_begionDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragUIInput) objectTranslator.FastGetCSObj(L, 1)).m_begionDrag = (InputEventRegisterInfo<InputUIOnBeginDragEvent>) objectTranslator.GetObject(L, 2, typeof (InputEventRegisterInfo<InputUIOnBeginDragEvent>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_onDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragUIInput) objectTranslator.FastGetCSObj(L, 1)).m_onDrag = (InputEventRegisterInfo<InputUIOnDragEvent>) objectTranslator.GetObject(L, 2, typeof (InputEventRegisterInfo<InputUIOnDragEvent>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_endDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragUIInput) objectTranslator.FastGetCSObj(L, 1)).m_endDrag = (InputEventRegisterInfo<InputUIOnEndDragEvent>) objectTranslator.GetObject(L, 2, typeof (InputEventRegisterInfo<InputUIOnEndDragEvent>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_inputUIOnMouseEventDown(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragUIInput) objectTranslator.FastGetCSObj(L, 1)).inputUIOnMouseEventDown = (InputEventRegisterInfo<InputUIOnMouseEvent>) objectTranslator.GetObject(L, 2, typeof (InputEventRegisterInfo<InputUIOnMouseEvent>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_inputUIOnMouseEventUp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragUIInput) objectTranslator.FastGetCSObj(L, 1)).inputUIOnMouseEventUp = (InputEventRegisterInfo<InputUIOnMouseEvent>) objectTranslator.GetObject(L, 2, typeof (InputEventRegisterInfo<InputUIOnMouseEvent>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
