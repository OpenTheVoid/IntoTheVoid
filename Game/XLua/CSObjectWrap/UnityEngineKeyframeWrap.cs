// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineKeyframeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineKeyframeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Keyframe);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 7, 7);
    Utils.RegisterFunc(L, -2, "time", new lua_CSFunction(UnityEngineKeyframeWrap._g_get_time));
    Utils.RegisterFunc(L, -2, "value", new lua_CSFunction(UnityEngineKeyframeWrap._g_get_value));
    Utils.RegisterFunc(L, -2, "inTangent", new lua_CSFunction(UnityEngineKeyframeWrap._g_get_inTangent));
    Utils.RegisterFunc(L, -2, "outTangent", new lua_CSFunction(UnityEngineKeyframeWrap._g_get_outTangent));
    Utils.RegisterFunc(L, -2, "inWeight", new lua_CSFunction(UnityEngineKeyframeWrap._g_get_inWeight));
    Utils.RegisterFunc(L, -2, "outWeight", new lua_CSFunction(UnityEngineKeyframeWrap._g_get_outWeight));
    Utils.RegisterFunc(L, -2, "weightedMode", new lua_CSFunction(UnityEngineKeyframeWrap._g_get_weightedMode));
    Utils.RegisterFunc(L, -1, "time", new lua_CSFunction(UnityEngineKeyframeWrap._s_set_time));
    Utils.RegisterFunc(L, -1, "value", new lua_CSFunction(UnityEngineKeyframeWrap._s_set_value));
    Utils.RegisterFunc(L, -1, "inTangent", new lua_CSFunction(UnityEngineKeyframeWrap._s_set_inTangent));
    Utils.RegisterFunc(L, -1, "outTangent", new lua_CSFunction(UnityEngineKeyframeWrap._s_set_outTangent));
    Utils.RegisterFunc(L, -1, "inWeight", new lua_CSFunction(UnityEngineKeyframeWrap._s_set_inWeight));
    Utils.RegisterFunc(L, -1, "outWeight", new lua_CSFunction(UnityEngineKeyframeWrap._s_set_outWeight));
    Utils.RegisterFunc(L, -1, "weightedMode", new lua_CSFunction(UnityEngineKeyframeWrap._s_set_weightedMode));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineKeyframeWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Keyframe o = new Keyframe((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Keyframe o = new Keyframe((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 7 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        Keyframe o = new Keyframe((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 7));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        objectTranslator.Push(L, (object) new Keyframe());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Keyframe constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_time(IntPtr L)
  {
    try
    {
      Keyframe v;
      ObjectTranslatorPool.Instance.Find(L).Get<Keyframe>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) v.time);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_value(IntPtr L)
  {
    try
    {
      Keyframe v;
      ObjectTranslatorPool.Instance.Find(L).Get<Keyframe>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) v.value);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_inTangent(IntPtr L)
  {
    try
    {
      Keyframe v;
      ObjectTranslatorPool.Instance.Find(L).Get<Keyframe>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) v.inTangent);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_outTangent(IntPtr L)
  {
    try
    {
      Keyframe v;
      ObjectTranslatorPool.Instance.Find(L).Get<Keyframe>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) v.outTangent);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_inWeight(IntPtr L)
  {
    try
    {
      Keyframe v;
      ObjectTranslatorPool.Instance.Find(L).Get<Keyframe>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) v.inWeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_outWeight(IntPtr L)
  {
    try
    {
      Keyframe v;
      ObjectTranslatorPool.Instance.Find(L).Get<Keyframe>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) v.outWeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_weightedMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Keyframe v;
      objectTranslator.Get<Keyframe>(L, 1, out v);
      objectTranslator.Push(L, (object) v.weightedMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_time(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Keyframe v;
      objectTranslator.Get<Keyframe>(L, 1, out v);
      v.time = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_value(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Keyframe v;
      objectTranslator.Get<Keyframe>(L, 1, out v);
      v.value = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_inTangent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Keyframe v;
      objectTranslator.Get<Keyframe>(L, 1, out v);
      v.inTangent = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_outTangent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Keyframe v;
      objectTranslator.Get<Keyframe>(L, 1, out v);
      v.outTangent = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_inWeight(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Keyframe v;
      objectTranslator.Get<Keyframe>(L, 1, out v);
      v.inWeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_outWeight(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Keyframe v;
      objectTranslator.Get<Keyframe>(L, 1, out v);
      v.outWeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_weightedMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Keyframe v1;
      objectTranslator.Get<Keyframe>(L, 1, out v1);
      WeightedMode v2;
      objectTranslator.Get<WeightedMode>(L, 2, out v2);
      v1.weightedMode = v2;
      objectTranslator.Update(L, 1, (object) v1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
