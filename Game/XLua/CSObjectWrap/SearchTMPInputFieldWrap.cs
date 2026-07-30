// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.SearchTMPInputFieldWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class SearchTMPInputFieldWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (SearchTMPInputField);
    Utils.BeginObjectRegister(type, L, translator, 0, 5, 3, 2);
    Utils.RegisterFunc(L, -3, "InitListener", new lua_CSFunction(SearchTMPInputFieldWrap._m_InitListener));
    Utils.RegisterFunc(L, -3, "RemoveListener", new lua_CSFunction(SearchTMPInputFieldWrap._m_RemoveListener));
    Utils.RegisterFunc(L, -3, "RequestSearch", new lua_CSFunction(SearchTMPInputFieldWrap._m_RequestSearch));
    Utils.RegisterFunc(L, -3, "ClearLastQuery", new lua_CSFunction(SearchTMPInputFieldWrap._m_ClearLastQuery));
    Utils.RegisterFunc(L, -3, "SetTextAndSearch", new lua_CSFunction(SearchTMPInputFieldWrap._m_SetTextAndSearch));
    Utils.RegisterFunc(L, -2, "text", new lua_CSFunction(SearchTMPInputFieldWrap._g_get_text));
    Utils.RegisterFunc(L, -2, "LastQuery", new lua_CSFunction(SearchTMPInputFieldWrap._g_get_LastQuery));
    Utils.RegisterFunc(L, -2, "onSearchRequested", new lua_CSFunction(SearchTMPInputFieldWrap._g_get_onSearchRequested));
    Utils.RegisterFunc(L, -1, "text", new lua_CSFunction(SearchTMPInputFieldWrap._s_set_text));
    Utils.RegisterFunc(L, -1, "onSearchRequested", new lua_CSFunction(SearchTMPInputFieldWrap._s_set_onSearchRequested));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(SearchTMPInputFieldWrap.__CreateInstance), 1, 0, 0);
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
        SearchTMPInputField o = new SearchTMPInputField();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to SearchTMPInputField constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InitListener(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SearchTMPInputField) objectTranslator.FastGetCSObj(L, 1)).InitListener(objectTranslator.GetDelegate<Action<string>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveListener(IntPtr L)
  {
    try
    {
      ((SearchTMPInputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveListener();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RequestSearch(IntPtr L)
  {
    try
    {
      ((SearchTMPInputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RequestSearch(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearLastQuery(IntPtr L)
  {
    try
    {
      ((SearchTMPInputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearLastQuery();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTextAndSearch(IntPtr L)
  {
    try
    {
      SearchTMPInputField csObj = (SearchTMPInputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool force = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        csObj.SetTextAndSearch(str, force);
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.SetTextAndSearch(str);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to SearchTMPInputField.SetTextAndSearch!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_text(IntPtr L)
  {
    try
    {
      SearchTMPInputField csObj = (SearchTMPInputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.text);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LastQuery(IntPtr L)
  {
    try
    {
      SearchTMPInputField csObj = (SearchTMPInputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.LastQuery);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onSearchRequested(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SearchTMPInputField csObj = (SearchTMPInputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onSearchRequested);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_text(IntPtr L)
  {
    try
    {
      ((SearchTMPInputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).text = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onSearchRequested(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SearchTMPInputField) objectTranslator.FastGetCSObj(L, 1)).onSearchRequested = objectTranslator.GetDelegate<Action<string>>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
