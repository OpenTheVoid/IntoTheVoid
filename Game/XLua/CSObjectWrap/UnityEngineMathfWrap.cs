// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineMathfWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineMathfWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Mathf);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineMathfWrap.__CreateInstance), 54, 0, 0);
    Utils.RegisterFunc(L, -4, "ClosestPowerOfTwo", new lua_CSFunction(UnityEngineMathfWrap._m_ClosestPowerOfTwo_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsPowerOfTwo", new lua_CSFunction(UnityEngineMathfWrap._m_IsPowerOfTwo_xlua_st_));
    Utils.RegisterFunc(L, -4, "NextPowerOfTwo", new lua_CSFunction(UnityEngineMathfWrap._m_NextPowerOfTwo_xlua_st_));
    Utils.RegisterFunc(L, -4, "GammaToLinearSpace", new lua_CSFunction(UnityEngineMathfWrap._m_GammaToLinearSpace_xlua_st_));
    Utils.RegisterFunc(L, -4, "LinearToGammaSpace", new lua_CSFunction(UnityEngineMathfWrap._m_LinearToGammaSpace_xlua_st_));
    Utils.RegisterFunc(L, -4, "CorrelatedColorTemperatureToRGB", new lua_CSFunction(UnityEngineMathfWrap._m_CorrelatedColorTemperatureToRGB_xlua_st_));
    Utils.RegisterFunc(L, -4, "FloatToHalf", new lua_CSFunction(UnityEngineMathfWrap._m_FloatToHalf_xlua_st_));
    Utils.RegisterFunc(L, -4, "HalfToFloat", new lua_CSFunction(UnityEngineMathfWrap._m_HalfToFloat_xlua_st_));
    Utils.RegisterFunc(L, -4, "PerlinNoise", new lua_CSFunction(UnityEngineMathfWrap._m_PerlinNoise_xlua_st_));
    Utils.RegisterFunc(L, -4, "Sin", new lua_CSFunction(UnityEngineMathfWrap._m_Sin_xlua_st_));
    Utils.RegisterFunc(L, -4, "Cos", new lua_CSFunction(UnityEngineMathfWrap._m_Cos_xlua_st_));
    Utils.RegisterFunc(L, -4, "Tan", new lua_CSFunction(UnityEngineMathfWrap._m_Tan_xlua_st_));
    Utils.RegisterFunc(L, -4, "Asin", new lua_CSFunction(UnityEngineMathfWrap._m_Asin_xlua_st_));
    Utils.RegisterFunc(L, -4, "Acos", new lua_CSFunction(UnityEngineMathfWrap._m_Acos_xlua_st_));
    Utils.RegisterFunc(L, -4, "Atan", new lua_CSFunction(UnityEngineMathfWrap._m_Atan_xlua_st_));
    Utils.RegisterFunc(L, -4, "Atan2", new lua_CSFunction(UnityEngineMathfWrap._m_Atan2_xlua_st_));
    Utils.RegisterFunc(L, -4, "Sqrt", new lua_CSFunction(UnityEngineMathfWrap._m_Sqrt_xlua_st_));
    Utils.RegisterFunc(L, -4, "Abs", new lua_CSFunction(UnityEngineMathfWrap._m_Abs_xlua_st_));
    Utils.RegisterFunc(L, -4, "Min", new lua_CSFunction(UnityEngineMathfWrap._m_Min_xlua_st_));
    Utils.RegisterFunc(L, -4, "Max", new lua_CSFunction(UnityEngineMathfWrap._m_Max_xlua_st_));
    Utils.RegisterFunc(L, -4, "Pow", new lua_CSFunction(UnityEngineMathfWrap._m_Pow_xlua_st_));
    Utils.RegisterFunc(L, -4, "Exp", new lua_CSFunction(UnityEngineMathfWrap._m_Exp_xlua_st_));
    Utils.RegisterFunc(L, -4, "Log", new lua_CSFunction(UnityEngineMathfWrap._m_Log_xlua_st_));
    Utils.RegisterFunc(L, -4, "Log10", new lua_CSFunction(UnityEngineMathfWrap._m_Log10_xlua_st_));
    Utils.RegisterFunc(L, -4, "Ceil", new lua_CSFunction(UnityEngineMathfWrap._m_Ceil_xlua_st_));
    Utils.RegisterFunc(L, -4, "Floor", new lua_CSFunction(UnityEngineMathfWrap._m_Floor_xlua_st_));
    Utils.RegisterFunc(L, -4, "Round", new lua_CSFunction(UnityEngineMathfWrap._m_Round_xlua_st_));
    Utils.RegisterFunc(L, -4, "CeilToInt", new lua_CSFunction(UnityEngineMathfWrap._m_CeilToInt_xlua_st_));
    Utils.RegisterFunc(L, -4, "FloorToInt", new lua_CSFunction(UnityEngineMathfWrap._m_FloorToInt_xlua_st_));
    Utils.RegisterFunc(L, -4, "RoundToInt", new lua_CSFunction(UnityEngineMathfWrap._m_RoundToInt_xlua_st_));
    Utils.RegisterFunc(L, -4, "Sign", new lua_CSFunction(UnityEngineMathfWrap._m_Sign_xlua_st_));
    Utils.RegisterFunc(L, -4, "Clamp", new lua_CSFunction(UnityEngineMathfWrap._m_Clamp_xlua_st_));
    Utils.RegisterFunc(L, -4, "Clamp01", new lua_CSFunction(UnityEngineMathfWrap._m_Clamp01_xlua_st_));
    Utils.RegisterFunc(L, -4, "Lerp", new lua_CSFunction(UnityEngineMathfWrap._m_Lerp_xlua_st_));
    Utils.RegisterFunc(L, -4, "LerpUnclamped", new lua_CSFunction(UnityEngineMathfWrap._m_LerpUnclamped_xlua_st_));
    Utils.RegisterFunc(L, -4, "LerpAngle", new lua_CSFunction(UnityEngineMathfWrap._m_LerpAngle_xlua_st_));
    Utils.RegisterFunc(L, -4, "MoveTowards", new lua_CSFunction(UnityEngineMathfWrap._m_MoveTowards_xlua_st_));
    Utils.RegisterFunc(L, -4, "MoveTowardsAngle", new lua_CSFunction(UnityEngineMathfWrap._m_MoveTowardsAngle_xlua_st_));
    Utils.RegisterFunc(L, -4, "SmoothStep", new lua_CSFunction(UnityEngineMathfWrap._m_SmoothStep_xlua_st_));
    Utils.RegisterFunc(L, -4, "Gamma", new lua_CSFunction(UnityEngineMathfWrap._m_Gamma_xlua_st_));
    Utils.RegisterFunc(L, -4, "Approximately", new lua_CSFunction(UnityEngineMathfWrap._m_Approximately_xlua_st_));
    Utils.RegisterFunc(L, -4, "SmoothDamp", new lua_CSFunction(UnityEngineMathfWrap._m_SmoothDamp_xlua_st_));
    Utils.RegisterFunc(L, -4, "SmoothDampAngle", new lua_CSFunction(UnityEngineMathfWrap._m_SmoothDampAngle_xlua_st_));
    Utils.RegisterFunc(L, -4, "Repeat", new lua_CSFunction(UnityEngineMathfWrap._m_Repeat_xlua_st_));
    Utils.RegisterFunc(L, -4, "PingPong", new lua_CSFunction(UnityEngineMathfWrap._m_PingPong_xlua_st_));
    Utils.RegisterFunc(L, -4, "InverseLerp", new lua_CSFunction(UnityEngineMathfWrap._m_InverseLerp_xlua_st_));
    Utils.RegisterFunc(L, -4, "DeltaAngle", new lua_CSFunction(UnityEngineMathfWrap._m_DeltaAngle_xlua_st_));
    Utils.RegisterObject(L, translator, -4, "PI", (object) 3.14159274f);
    Utils.RegisterObject(L, translator, -4, "Infinity", (object) float.PositiveInfinity);
    Utils.RegisterObject(L, translator, -4, "NegativeInfinity", (object) float.NegativeInfinity);
    Utils.RegisterObject(L, translator, -4, "Deg2Rad", (object) ((float) Math.PI / 180f));
    Utils.RegisterObject(L, translator, -4, "Rad2Deg", (object) 57.29578f);
    Utils.RegisterObject(L, translator, -4, "Epsilon", (object) Mathf.Epsilon);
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
        objectTranslator.Push(L, (object) new Mathf());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Mathf constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClosestPowerOfTwo_xlua_st_(IntPtr L)
  {
    try
    {
      int num = Mathf.ClosestPowerOfTwo(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsPowerOfTwo_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = Mathf.IsPowerOfTwo(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_NextPowerOfTwo_xlua_st_(IntPtr L)
  {
    try
    {
      int num = Mathf.NextPowerOfTwo(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GammaToLinearSpace_xlua_st_(IntPtr L)
  {
    try
    {
      float linearSpace = Mathf.GammaToLinearSpace((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) linearSpace);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LinearToGammaSpace_xlua_st_(IntPtr L)
  {
    try
    {
      float gammaSpace = Mathf.LinearToGammaSpace((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) gammaSpace);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CorrelatedColorTemperatureToRGB_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Color rgb = Mathf.CorrelatedColorTemperatureToRGB((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      IntPtr L1 = L;
      Color val = rgb;
      objectTranslator.PushUnityEngineColor(L1, val);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FloatToHalf_xlua_st_(IntPtr L)
  {
    try
    {
      ushort half = Mathf.FloatToHalf((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) half);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HalfToFloat_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.HalfToFloat((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PerlinNoise_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.PerlinNoise((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Sin_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Sin((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Cos_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Cos((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Tan_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Tan((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Asin_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Asin((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Acos_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Acos((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Atan_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Atan((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Atan2_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Atan2((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Sqrt_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Sqrt((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Abs_xlua_st_(IntPtr L)
  {
    try
    {
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        float stackPos = Mathf.Abs((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num1 == 1)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          int num2 = Mathf.Abs(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
          XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Mathf.Abs!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Min_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        float stackPos = Mathf.Min((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int num2 = Mathf.Min(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 >= 0 && (LuaTypes.LUA_TNONE == XLua.LuaDLL.Lua.lua_type(L, 1) || LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1)))
      {
        float stackPos = Mathf.Min(objectTranslator.GetParams<float>(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num1 >= 0)
      {
        if (LuaTypes.LUA_TNONE != XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER != XLua.LuaDLL.Lua.lua_type(L, 1))
            goto label_11;
        }
        int num3 = Mathf.Min(objectTranslator.GetParams<int>(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_11:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Mathf.Min!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Max_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        float stackPos = Mathf.Max((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int num2 = Mathf.Max(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 >= 0 && (LuaTypes.LUA_TNONE == XLua.LuaDLL.Lua.lua_type(L, 1) || LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1)))
      {
        float stackPos = Mathf.Max(objectTranslator.GetParams<float>(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num1 >= 0)
      {
        if (LuaTypes.LUA_TNONE != XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER != XLua.LuaDLL.Lua.lua_type(L, 1))
            goto label_11;
        }
        int num3 = Mathf.Max(objectTranslator.GetParams<int>(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_11:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Mathf.Max!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Pow_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Pow((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Exp_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Exp((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Log_xlua_st_(IntPtr L)
  {
    try
    {
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        float stackPos = Mathf.Log((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            float stackPos = Mathf.Log((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
            XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Mathf.Log!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Log10_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Log10((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Ceil_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Ceil((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Floor_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Floor((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Round_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Round((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CeilToInt_xlua_st_(IntPtr L)
  {
    try
    {
      int num = Mathf.CeilToInt((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FloorToInt_xlua_st_(IntPtr L)
  {
    try
    {
      int num = Mathf.FloorToInt((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RoundToInt_xlua_st_(IntPtr L)
  {
    try
    {
      int num = Mathf.RoundToInt((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Sign_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Sign((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clamp_xlua_st_(IntPtr L)
  {
    try
    {
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        double num2 = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        double min = (double) num3;
        double max = (double) num4;
        float stackPos = Mathf.Clamp((float) num2, (float) min, (float) max);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num1 == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              int num5 = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
              int num6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
              int num7 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              int min = num6;
              int max = num7;
              int num8 = Mathf.Clamp(num5, min, max);
              XLua.LuaDLL.Lua.xlua_pushinteger(L, num8);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Mathf.Clamp!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clamp01_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Clamp01((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Lerp_xlua_st_(IntPtr L)
  {
    try
    {
      double a = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double b = (double) num1;
      double t = (double) num2;
      float stackPos = Mathf.Lerp((float) a, (float) b, (float) t);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LerpUnclamped_xlua_st_(IntPtr L)
  {
    try
    {
      double a = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double b = (double) num1;
      double t = (double) num2;
      float stackPos = Mathf.LerpUnclamped((float) a, (float) b, (float) t);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LerpAngle_xlua_st_(IntPtr L)
  {
    try
    {
      double a = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double b = (double) num1;
      double t = (double) num2;
      float stackPos = Mathf.LerpAngle((float) a, (float) b, (float) t);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MoveTowards_xlua_st_(IntPtr L)
  {
    try
    {
      double current = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double target = (double) num1;
      double maxDelta = (double) num2;
      float stackPos = Mathf.MoveTowards((float) current, (float) target, (float) maxDelta);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MoveTowardsAngle_xlua_st_(IntPtr L)
  {
    try
    {
      double current = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double target = (double) num1;
      double maxDelta = (double) num2;
      float stackPos = Mathf.MoveTowardsAngle((float) current, (float) target, (float) maxDelta);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SmoothStep_xlua_st_(IntPtr L)
  {
    try
    {
      double from = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double to = (double) num1;
      double t = (double) num2;
      float stackPos = Mathf.SmoothStep((float) from, (float) to, (float) t);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Gamma_xlua_st_(IntPtr L)
  {
    try
    {
      double num1 = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double absmax = (double) num2;
      double gamma = (double) num3;
      float stackPos = Mathf.Gamma((float) num1, (float) absmax, (float) gamma);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Approximately_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = Mathf.Approximately((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SmoothDamp_xlua_st_(IntPtr L)
  {
    try
    {
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        double current = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float stackPos1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        double target = (double) num2;
        ref float local = ref stackPos1;
        double smoothTime = (double) num3;
        float stackPos2 = Mathf.SmoothDamp((float) current, (float) target, ref local, (float) smoothTime);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos2);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos1);
        return 2;
      }
      if (num1 == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        double current = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float stackPos3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num6 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        double target = (double) num4;
        ref float local = ref stackPos3;
        double smoothTime = (double) num5;
        double maxSpeed = (double) num6;
        float stackPos4 = Mathf.SmoothDamp((float) current, (float) target, ref local, (float) smoothTime, (float) maxSpeed);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos4);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos3);
        return 2;
      }
      if (num1 == 6)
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
                    double current = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
                    float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
                    float stackPos5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                    float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                    float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                    float num10 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
                    double target = (double) num7;
                    ref float local = ref stackPos5;
                    double smoothTime = (double) num8;
                    double maxSpeed = (double) num9;
                    double deltaTime = (double) num10;
                    float stackPos6 = Mathf.SmoothDamp((float) current, (float) target, ref local, (float) smoothTime, (float) maxSpeed, (float) deltaTime);
                    XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos6);
                    XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos5);
                    return 2;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Mathf.SmoothDamp!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SmoothDampAngle_xlua_st_(IntPtr L)
  {
    try
    {
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        double current = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float stackPos1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        double target = (double) num2;
        ref float local = ref stackPos1;
        double smoothTime = (double) num3;
        float stackPos2 = Mathf.SmoothDampAngle((float) current, (float) target, ref local, (float) smoothTime);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos2);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos1);
        return 2;
      }
      if (num1 == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        double current = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float stackPos3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num6 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        double target = (double) num4;
        ref float local = ref stackPos3;
        double smoothTime = (double) num5;
        double maxSpeed = (double) num6;
        float stackPos4 = Mathf.SmoothDampAngle((float) current, (float) target, ref local, (float) smoothTime, (float) maxSpeed);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos4);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos3);
        return 2;
      }
      if (num1 == 6)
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
                    double current = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
                    float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
                    float stackPos5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                    float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                    float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                    float num10 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
                    double target = (double) num7;
                    ref float local = ref stackPos5;
                    double smoothTime = (double) num8;
                    double maxSpeed = (double) num9;
                    double deltaTime = (double) num10;
                    float stackPos6 = Mathf.SmoothDampAngle((float) current, (float) target, ref local, (float) smoothTime, (float) maxSpeed, (float) deltaTime);
                    XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos6);
                    XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos5);
                    return 2;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Mathf.SmoothDampAngle!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Repeat_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.Repeat((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PingPong_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.PingPong((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InverseLerp_xlua_st_(IntPtr L)
  {
    try
    {
      double a = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double b = (double) num1;
      double num3 = (double) num2;
      float stackPos = Mathf.InverseLerp((float) a, (float) b, (float) num3);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DeltaAngle_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Mathf.DeltaAngle((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
