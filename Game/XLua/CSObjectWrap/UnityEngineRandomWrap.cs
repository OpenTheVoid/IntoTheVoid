// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineRandomWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineRandomWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (UnityEngine.Random);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineRandomWrap.__CreateInstance), 4, 7, 1);
    Utils.RegisterFunc(L, -4, "InitState", new lua_CSFunction(UnityEngineRandomWrap._m_InitState_xlua_st_));
    Utils.RegisterFunc(L, -4, "Range", new lua_CSFunction(UnityEngineRandomWrap._m_Range_xlua_st_));
    Utils.RegisterFunc(L, -4, "ColorHSV", new lua_CSFunction(UnityEngineRandomWrap._m_ColorHSV_xlua_st_));
    Utils.RegisterFunc(L, -2, "state", new lua_CSFunction(UnityEngineRandomWrap._g_get_state));
    Utils.RegisterFunc(L, -2, "value", new lua_CSFunction(UnityEngineRandomWrap._g_get_value));
    Utils.RegisterFunc(L, -2, "insideUnitSphere", new lua_CSFunction(UnityEngineRandomWrap._g_get_insideUnitSphere));
    Utils.RegisterFunc(L, -2, "insideUnitCircle", new lua_CSFunction(UnityEngineRandomWrap._g_get_insideUnitCircle));
    Utils.RegisterFunc(L, -2, "onUnitSphere", new lua_CSFunction(UnityEngineRandomWrap._g_get_onUnitSphere));
    Utils.RegisterFunc(L, -2, "rotation", new lua_CSFunction(UnityEngineRandomWrap._g_get_rotation));
    Utils.RegisterFunc(L, -2, "rotationUniform", new lua_CSFunction(UnityEngineRandomWrap._g_get_rotationUniform));
    Utils.RegisterFunc(L, -1, "state", new lua_CSFunction(UnityEngineRandomWrap._s_set_state));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.Random does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InitState_xlua_st_(IntPtr L)
  {
    try
    {
      UnityEngine.Random.InitState(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Range_xlua_st_(IntPtr L)
  {
    try
    {
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        float stackPos = UnityEngine.Random.Range((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num1 == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            int num2 = UnityEngine.Random.Range(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
            XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Random.Range!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ColorHSV_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 0)
      {
        Color val = UnityEngine.Random.ColorHSV();
        objectTranslator.PushUnityEngineColor(L, val);
        return 1;
      }
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        Color val = UnityEngine.Random.ColorHSV((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
        objectTranslator.PushUnityEngineColor(L, val);
        return 1;
      }
      if (num1 == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        double hueMin = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        double hueMax = (double) num2;
        double saturationMin = (double) num3;
        double saturationMax = (double) num4;
        Color val = UnityEngine.Random.ColorHSV((float) hueMin, (float) hueMax, (float) saturationMin, (float) saturationMax);
        objectTranslator.PushUnityEngineColor(L, val);
        return 1;
      }
      if (num1 == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        double hueMin = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num6 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        double hueMax = (double) num5;
        double saturationMin = (double) num6;
        double saturationMax = (double) num7;
        double valueMin = (double) num8;
        double valueMax = (double) num9;
        Color val = UnityEngine.Random.ColorHSV((float) hueMin, (float) hueMax, (float) saturationMin, (float) saturationMax, (float) valueMin, (float) valueMax);
        objectTranslator.PushUnityEngineColor(L, val);
        return 1;
      }
      if (num1 == 8)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
                {
                  if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
                  {
                    if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7))
                    {
                      if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 8))
                      {
                        double hueMin = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
                        float num10 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
                        float num11 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                        float num12 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                        float num13 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
                        float num15 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 7);
                        float num16 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 8);
                        double hueMax = (double) num10;
                        double saturationMin = (double) num11;
                        double saturationMax = (double) num12;
                        double valueMin = (double) num13;
                        double valueMax = (double) num14;
                        double alphaMin = (double) num15;
                        double alphaMax = (double) num16;
                        Color val = UnityEngine.Random.ColorHSV((float) hueMin, (float) hueMax, (float) saturationMin, (float) saturationMax, (float) valueMin, (float) valueMax, (float) alphaMin, (float) alphaMax);
                        objectTranslator.PushUnityEngineColor(L, val);
                        return 1;
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Random.ColorHSV!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_state(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) UnityEngine.Random.state);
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
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) UnityEngine.Random.value);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_insideUnitSphere(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector3(L, UnityEngine.Random.insideUnitSphere);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_insideUnitCircle(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector2(L, UnityEngine.Random.insideUnitCircle);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onUnitSphere(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector3(L, UnityEngine.Random.onUnitSphere);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rotation(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineQuaternion(L, UnityEngine.Random.rotation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rotationUniform(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineQuaternion(L, UnityEngine.Random.rotationUniform);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_state(IntPtr L)
  {
    try
    {
      UnityEngine.Random.State v;
      ObjectTranslatorPool.Instance.Find(L).Get<UnityEngine.Random.State>(L, 1, out v);
      UnityEngine.Random.state = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
