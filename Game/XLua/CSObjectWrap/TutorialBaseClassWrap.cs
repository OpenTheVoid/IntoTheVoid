// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TutorialBaseClassWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using Tutorial;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TutorialBaseClassWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (BaseClass);
    Utils.BeginObjectRegister(type, L, translator, 0, 2, 1, 1);
    Utils.RegisterFunc(L, -3, "BMFunc", new lua_CSFunction(TutorialBaseClassWrap._m_BMFunc));
    Utils.RegisterFunc(L, -3, "GetSomeBaseData", new lua_CSFunction(TutorialBaseClassWrap._m_GetSomeBaseData));
    Utils.RegisterFunc(L, -2, "BMF", new lua_CSFunction(TutorialBaseClassWrap._g_get_BMF));
    Utils.RegisterFunc(L, -1, "BMF", new lua_CSFunction(TutorialBaseClassWrap._s_set_BMF));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TutorialBaseClassWrap.__CreateInstance), 2, 1, 1);
    Utils.RegisterFunc(L, -4, "BSFunc", new lua_CSFunction(TutorialBaseClassWrap._m_BSFunc_xlua_st_));
    Utils.RegisterFunc(L, -2, "BSF", new lua_CSFunction(TutorialBaseClassWrap._g_get_BSF));
    Utils.RegisterFunc(L, -1, "BSF", new lua_CSFunction(TutorialBaseClassWrap._s_set_BSF));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        BaseClass o = new BaseClass();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Tutorial.BaseClass constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BSFunc_xlua_st_(IntPtr L)
  {
    try
    {
      BaseClass.BSFunc();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BMFunc(IntPtr L)
  {
    try
    {
      ((BaseClass) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BMFunc();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSomeBaseData(IntPtr L)
  {
    try
    {
      int someBaseData = ((BaseClass) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetSomeBaseData();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, someBaseData);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BMF(IntPtr L)
  {
    try
    {
      BaseClass csObj = (BaseClass) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BMF);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BSF(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, BaseClass.BSF);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_BMF(IntPtr L)
  {
    try
    {
      ((BaseClass) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BMF = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_BSF(IntPtr L)
  {
    try
    {
      BaseClass.BSF = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
