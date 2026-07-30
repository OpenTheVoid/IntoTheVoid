// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaTeamUnitDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using UI.ThreeDimensional;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaTeamUnitDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (TeamUnitData);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 5, 5);
    Utils.RegisterFunc(L, -2, "resID", new lua_CSFunction(TPSLuaTeamUnitDataWrap._g_get_resID));
    Utils.RegisterFunc(L, -2, "posIndex", new lua_CSFunction(TPSLuaTeamUnitDataWrap._g_get_posIndex));
    Utils.RegisterFunc(L, -2, "animData", new lua_CSFunction(TPSLuaTeamUnitDataWrap._g_get_animData));
    Utils.RegisterFunc(L, -2, "asyncData", new lua_CSFunction(TPSLuaTeamUnitDataWrap._g_get_asyncData));
    Utils.RegisterFunc(L, -2, "callBack", new lua_CSFunction(TPSLuaTeamUnitDataWrap._g_get_callBack));
    Utils.RegisterFunc(L, -1, "resID", new lua_CSFunction(TPSLuaTeamUnitDataWrap._s_set_resID));
    Utils.RegisterFunc(L, -1, "posIndex", new lua_CSFunction(TPSLuaTeamUnitDataWrap._s_set_posIndex));
    Utils.RegisterFunc(L, -1, "animData", new lua_CSFunction(TPSLuaTeamUnitDataWrap._s_set_animData));
    Utils.RegisterFunc(L, -1, "asyncData", new lua_CSFunction(TPSLuaTeamUnitDataWrap._s_set_asyncData));
    Utils.RegisterFunc(L, -1, "callBack", new lua_CSFunction(TPSLuaTeamUnitDataWrap._s_set_callBack));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaTeamUnitDataWrap.__CreateInstance), 1, 0, 0);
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
        objectTranslator.Push(L, (object) new TeamUnitData());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.TeamUnitData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_resID(IntPtr L)
  {
    try
    {
      TeamUnitData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.resID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_posIndex(IntPtr L)
  {
    try
    {
      TeamUnitData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.posIndex);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_animData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TeamUnitData val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.Push(L, (object) val.animData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_asyncData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TeamUnitData val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushAny(L, (object) val.asyncData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_callBack(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TeamUnitData val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.Push(L, (object) val.callBack);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_resID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TeamUnitData val;
      objectTranslator.Get(L, 1, out val);
      val.resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_posIndex(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TeamUnitData val;
      objectTranslator.Get(L, 1, out val);
      val.posIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_animData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TeamUnitData val;
      objectTranslator.Get(L, 1, out val);
      Object3DAniData v;
      objectTranslator.Get<Object3DAniData>(L, 2, out v);
      val.animData = v;
      objectTranslator.Update(L, 1, (object) val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_asyncData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TeamUnitData val;
      objectTranslator.Get(L, 1, out val);
      val.asyncData = (I3DOtherLoadInfo) objectTranslator.GetObject(L, 2, typeof (I3DOtherLoadInfo));
      objectTranslator.Update(L, 1, (object) val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_callBack(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TeamUnitData val;
      objectTranslator.Get(L, 1, out val);
      val.callBack = objectTranslator.GetDelegate<Action<GameObject>>(L, 2);
      objectTranslator.Update(L, 1, (object) val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
