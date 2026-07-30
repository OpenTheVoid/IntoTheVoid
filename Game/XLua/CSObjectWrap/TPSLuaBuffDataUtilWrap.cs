// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaBuffDataUtilWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaBuffDataUtilWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (BuffDataUtil);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 2, 2);
    Utils.RegisterFunc(L, -2, "buffFlag", new lua_CSFunction(TPSLuaBuffDataUtilWrap._g_get_buffFlag));
    Utils.RegisterFunc(L, -2, "buffUtil", new lua_CSFunction(TPSLuaBuffDataUtilWrap._g_get_buffUtil));
    Utils.RegisterFunc(L, -1, "buffFlag", new lua_CSFunction(TPSLuaBuffDataUtilWrap._s_set_buffFlag));
    Utils.RegisterFunc(L, -1, "buffUtil", new lua_CSFunction(TPSLuaBuffDataUtilWrap._s_set_buffUtil));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaBuffDataUtilWrap.__CreateInstance), 1, 0, 0);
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
        BuffDataUtil o = new BuffDataUtil();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.BuffDataUtil constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_buffFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffDataUtil csObj = (BuffDataUtil) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSLuaBuffFlagEnum(L, csObj.buffFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_buffUtil(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffDataUtil csObj = (BuffDataUtil) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.buffUtil);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_buffFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffDataUtil csObj = (BuffDataUtil) objectTranslator.FastGetCSObj(L, 1);
      BuffFlagEnum val;
      objectTranslator.Get(L, 2, out val);
      csObj.buffFlag = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_buffUtil(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffDataUtil) objectTranslator.FastGetCSObj(L, 1)).buffUtil = (BuffUnit) objectTranslator.GetObject(L, 2, typeof (BuffUnit));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
