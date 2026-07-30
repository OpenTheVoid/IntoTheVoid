// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.WindowNamesContextWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class WindowNamesContextWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (WindowNamesContext);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 1, 1);
    Utils.RegisterFunc(L, -3, "IsContextActive", new lua_CSFunction(WindowNamesContextWrap._m_IsContextActive));
    Utils.RegisterFunc(L, -2, "Priority", new lua_CSFunction(WindowNamesContextWrap._g_get_Priority));
    Utils.RegisterFunc(L, -1, "Priority", new lua_CSFunction(WindowNamesContextWrap._s_set_Priority));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(WindowNamesContextWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && objectTranslator.Assignable<List<int>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        WindowNamesContext o = new WindowNamesContext((List<int>) objectTranslator.GetObject(L, 2, typeof (List<int>)), XLua.LuaDLL.Lua.xlua_tointeger(L, 3));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<List<int>>(L, 2))
        {
          WindowNamesContext o = new WindowNamesContext((List<int>) objectTranslator.GetObject(L, 2, typeof (List<int>)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to WindowNamesContext constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsContextActive(IntPtr L)
  {
    try
    {
      bool stackPos = ((WindowNamesContext) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsContextActive();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Priority(IntPtr L)
  {
    try
    {
      WindowNamesContext csObj = (WindowNamesContext) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Priority);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Priority(IntPtr L)
  {
    try
    {
      ((WindowNamesContext) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Priority = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
