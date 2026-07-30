// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DragAcceptorWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DragAcceptorWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (DragAcceptor);
    Utils.BeginObjectRegister(type, L, translator, 0, 9, 9, 9);
    Utils.RegisterFunc(L, -3, "SetDragParent", new lua_CSFunction(DragAcceptorWrap._m_SetDragParent));
    Utils.RegisterFunc(L, -3, "OnBeginDrag", new lua_CSFunction(DragAcceptorWrap._m_OnBeginDrag));
    Utils.RegisterFunc(L, -3, "OnDrag", new lua_CSFunction(DragAcceptorWrap._m_OnDrag));
    Utils.RegisterFunc(L, -3, "OnEndDrag", new lua_CSFunction(DragAcceptorWrap._m_OnEndDrag));
    Utils.RegisterFunc(L, -3, "OnPointerDown", new lua_CSFunction(DragAcceptorWrap._m_OnPointerDown));
    Utils.RegisterFunc(L, -3, "OnPointerUp", new lua_CSFunction(DragAcceptorWrap._m_OnPointerUp));
    Utils.RegisterFunc(L, -3, "OnPointerClick", new lua_CSFunction(DragAcceptorWrap._m_OnPointerClick));
    Utils.RegisterFunc(L, -3, "OnPointerEnter", new lua_CSFunction(DragAcceptorWrap._m_OnPointerEnter));
    Utils.RegisterFunc(L, -3, "OnPointerExit", new lua_CSFunction(DragAcceptorWrap._m_OnPointerExit));
    Utils.RegisterFunc(L, -2, "m_OnBeginDrag", new lua_CSFunction(DragAcceptorWrap._g_get_m_OnBeginDrag));
    Utils.RegisterFunc(L, -2, "m_OnDrag", new lua_CSFunction(DragAcceptorWrap._g_get_m_OnDrag));
    Utils.RegisterFunc(L, -2, "m_OnEndDrag", new lua_CSFunction(DragAcceptorWrap._g_get_m_OnEndDrag));
    Utils.RegisterFunc(L, -2, "m_MouseDown", new lua_CSFunction(DragAcceptorWrap._g_get_m_MouseDown));
    Utils.RegisterFunc(L, -2, "m_MouseUp", new lua_CSFunction(DragAcceptorWrap._g_get_m_MouseUp));
    Utils.RegisterFunc(L, -2, "m_MouseEnter", new lua_CSFunction(DragAcceptorWrap._g_get_m_MouseEnter));
    Utils.RegisterFunc(L, -2, "m_MouseExist", new lua_CSFunction(DragAcceptorWrap._g_get_m_MouseExist));
    Utils.RegisterFunc(L, -2, "m_OnClick", new lua_CSFunction(DragAcceptorWrap._g_get_m_OnClick));
    Utils.RegisterFunc(L, -2, "DragRefuseClick", new lua_CSFunction(DragAcceptorWrap._g_get_DragRefuseClick));
    Utils.RegisterFunc(L, -1, "m_OnBeginDrag", new lua_CSFunction(DragAcceptorWrap._s_set_m_OnBeginDrag));
    Utils.RegisterFunc(L, -1, "m_OnDrag", new lua_CSFunction(DragAcceptorWrap._s_set_m_OnDrag));
    Utils.RegisterFunc(L, -1, "m_OnEndDrag", new lua_CSFunction(DragAcceptorWrap._s_set_m_OnEndDrag));
    Utils.RegisterFunc(L, -1, "m_MouseDown", new lua_CSFunction(DragAcceptorWrap._s_set_m_MouseDown));
    Utils.RegisterFunc(L, -1, "m_MouseUp", new lua_CSFunction(DragAcceptorWrap._s_set_m_MouseUp));
    Utils.RegisterFunc(L, -1, "m_MouseEnter", new lua_CSFunction(DragAcceptorWrap._s_set_m_MouseEnter));
    Utils.RegisterFunc(L, -1, "m_MouseExist", new lua_CSFunction(DragAcceptorWrap._s_set_m_MouseExist));
    Utils.RegisterFunc(L, -1, "m_OnClick", new lua_CSFunction(DragAcceptorWrap._s_set_m_OnClick));
    Utils.RegisterFunc(L, -1, "DragRefuseClick", new lua_CSFunction(DragAcceptorWrap._s_set_DragRefuseClick));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(DragAcceptorWrap.__CreateInstance), 1, 0, 0);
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
        DragAcceptor o = new DragAcceptor();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DragAcceptor constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetDragParent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).SetDragParent((GameObject) objectTranslator.GetObject(L, 2, typeof (GameObject)));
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
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).OnBeginDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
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
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).OnDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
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
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).OnEndDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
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
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).OnPointerDown((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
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
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).OnPointerUp((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPointerClick(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).OnPointerClick((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPointerEnter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).OnPointerEnter((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPointerExit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).OnPointerExit((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_OnBeginDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragAcceptor csObj = (DragAcceptor) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_OnBeginDrag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_OnDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragAcceptor csObj = (DragAcceptor) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_OnDrag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_OnEndDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragAcceptor csObj = (DragAcceptor) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_OnEndDrag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_MouseDown(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragAcceptor csObj = (DragAcceptor) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_MouseDown);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_MouseUp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragAcceptor csObj = (DragAcceptor) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_MouseUp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_MouseEnter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragAcceptor csObj = (DragAcceptor) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_MouseEnter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_MouseExist(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragAcceptor csObj = (DragAcceptor) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_MouseExist);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_OnClick(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragAcceptor csObj = (DragAcceptor) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_OnClick);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DragRefuseClick(IntPtr L)
  {
    try
    {
      DragAcceptor csObj = (DragAcceptor) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.DragRefuseClick);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_OnBeginDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).m_OnBeginDrag = objectTranslator.GetDelegate<InputUIEventDragCallBack>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_OnDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).m_OnDrag = objectTranslator.GetDelegate<InputUIEventDragCallBack>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_OnEndDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).m_OnEndDrag = objectTranslator.GetDelegate<InputUIEventDragCallBack>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_MouseDown(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).m_MouseDown = objectTranslator.GetDelegate<InputUIEventMouseCallBack>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_MouseUp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).m_MouseUp = objectTranslator.GetDelegate<InputUIEventMouseCallBack>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_MouseEnter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).m_MouseEnter = objectTranslator.GetDelegate<InputUIEventMouseCallBack>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_MouseExist(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).m_MouseExist = objectTranslator.GetDelegate<InputUIEventMouseCallBack>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_OnClick(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragAcceptor) objectTranslator.FastGetCSObj(L, 1)).m_OnClick = objectTranslator.GetDelegate<InputUIEventDragCallBack>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_DragRefuseClick(IntPtr L)
  {
    try
    {
      ((DragAcceptor) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DragRefuseClick = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
