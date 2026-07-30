// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.MyScrollRectWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class MyScrollRectWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (MyScrollRect);
    Utils.BeginObjectRegister(type, L, translator, 0, 12, 0, 0);
    Utils.RegisterFunc(L, -3, "AddBeginDragEvent", new lua_CSFunction(MyScrollRectWrap._m_AddBeginDragEvent));
    Utils.RegisterFunc(L, -3, "AddOnDragEvent", new lua_CSFunction(MyScrollRectWrap._m_AddOnDragEvent));
    Utils.RegisterFunc(L, -3, "AddEndDragEvent", new lua_CSFunction(MyScrollRectWrap._m_AddEndDragEvent));
    Utils.RegisterFunc(L, -3, "AddEndMoveEvent", new lua_CSFunction(MyScrollRectWrap._m_AddEndMoveEvent));
    Utils.RegisterFunc(L, -3, "RemoveBeginDragEvent", new lua_CSFunction(MyScrollRectWrap._m_RemoveBeginDragEvent));
    Utils.RegisterFunc(L, -3, "RemoveOnDragEvent", new lua_CSFunction(MyScrollRectWrap._m_RemoveOnDragEvent));
    Utils.RegisterFunc(L, -3, "RemoveEndDragEvent", new lua_CSFunction(MyScrollRectWrap._m_RemoveEndDragEvent));
    Utils.RegisterFunc(L, -3, "RemoveEndMoveEvent", new lua_CSFunction(MyScrollRectWrap._m_RemoveEndMoveEvent));
    Utils.RegisterFunc(L, -3, "RemoveAllDragEvent", new lua_CSFunction(MyScrollRectWrap._m_RemoveAllDragEvent));
    Utils.RegisterFunc(L, -3, "OnBeginDrag", new lua_CSFunction(MyScrollRectWrap._m_OnBeginDrag));
    Utils.RegisterFunc(L, -3, "OnDrag", new lua_CSFunction(MyScrollRectWrap._m_OnDrag));
    Utils.RegisterFunc(L, -3, "OnEndDrag", new lua_CSFunction(MyScrollRectWrap._m_OnEndDrag));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(MyScrollRectWrap.__CreateInstance), 1, 0, 0);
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
        MyScrollRect o = new MyScrollRect();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MyScrollRect constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddBeginDragEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MyScrollRect) objectTranslator.FastGetCSObj(L, 1)).AddBeginDragEvent(objectTranslator.GetDelegate<Action>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddOnDragEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MyScrollRect) objectTranslator.FastGetCSObj(L, 1)).AddOnDragEvent(objectTranslator.GetDelegate<Action>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddEndDragEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MyScrollRect) objectTranslator.FastGetCSObj(L, 1)).AddEndDragEvent(objectTranslator.GetDelegate<Action>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddEndMoveEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MyScrollRect) objectTranslator.FastGetCSObj(L, 1)).AddEndMoveEvent(objectTranslator.GetDelegate<Action>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveBeginDragEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MyScrollRect) objectTranslator.FastGetCSObj(L, 1)).RemoveBeginDragEvent(objectTranslator.GetDelegate<Action>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveOnDragEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MyScrollRect) objectTranslator.FastGetCSObj(L, 1)).RemoveOnDragEvent(objectTranslator.GetDelegate<Action>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveEndDragEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MyScrollRect) objectTranslator.FastGetCSObj(L, 1)).RemoveEndDragEvent(objectTranslator.GetDelegate<Action>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveEndMoveEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MyScrollRect) objectTranslator.FastGetCSObj(L, 1)).RemoveEndMoveEvent(objectTranslator.GetDelegate<Action>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveAllDragEvent(IntPtr L)
  {
    try
    {
      ((MyScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveAllDragEvent();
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
      ((ScrollRect) objectTranslator.FastGetCSObj(L, 1)).OnBeginDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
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
      ((ScrollRect) objectTranslator.FastGetCSObj(L, 1)).OnDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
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
      ((ScrollRect) objectTranslator.FastGetCSObj(L, 1)).OnEndDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
