// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineQuaternionWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineQuaternionWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Quaternion);
    Utils.BeginObjectRegister(type, L, translator, 2, 8, 6, 5);
    Utils.RegisterFunc(L, -4, "__mul", new lua_CSFunction(UnityEngineQuaternionWrap.__MulMeta));
    Utils.RegisterFunc(L, -4, "__eq", new lua_CSFunction(UnityEngineQuaternionWrap.__EqMeta));
    Utils.RegisterFunc(L, -3, "Set", new lua_CSFunction(UnityEngineQuaternionWrap._m_Set));
    Utils.RegisterFunc(L, -3, "SetLookRotation", new lua_CSFunction(UnityEngineQuaternionWrap._m_SetLookRotation));
    Utils.RegisterFunc(L, -3, "ToAngleAxis", new lua_CSFunction(UnityEngineQuaternionWrap._m_ToAngleAxis));
    Utils.RegisterFunc(L, -3, "SetFromToRotation", new lua_CSFunction(UnityEngineQuaternionWrap._m_SetFromToRotation));
    Utils.RegisterFunc(L, -3, "Normalize", new lua_CSFunction(UnityEngineQuaternionWrap._m_Normalize));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(UnityEngineQuaternionWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(UnityEngineQuaternionWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(UnityEngineQuaternionWrap._m_ToString));
    Utils.RegisterFunc(L, -2, "eulerAngles", new lua_CSFunction(UnityEngineQuaternionWrap._g_get_eulerAngles));
    Utils.RegisterFunc(L, -2, "normalized", new lua_CSFunction(UnityEngineQuaternionWrap._g_get_normalized));
    Utils.RegisterFunc(L, -2, "x", new lua_CSFunction(UnityEngineQuaternionWrap._g_get_x));
    Utils.RegisterFunc(L, -2, "y", new lua_CSFunction(UnityEngineQuaternionWrap._g_get_y));
    Utils.RegisterFunc(L, -2, "z", new lua_CSFunction(UnityEngineQuaternionWrap._g_get_z));
    Utils.RegisterFunc(L, -2, "w", new lua_CSFunction(UnityEngineQuaternionWrap._g_get_w));
    Utils.RegisterFunc(L, -1, "eulerAngles", new lua_CSFunction(UnityEngineQuaternionWrap._s_set_eulerAngles));
    Utils.RegisterFunc(L, -1, "x", new lua_CSFunction(UnityEngineQuaternionWrap._s_set_x));
    Utils.RegisterFunc(L, -1, "y", new lua_CSFunction(UnityEngineQuaternionWrap._s_set_y));
    Utils.RegisterFunc(L, -1, "z", new lua_CSFunction(UnityEngineQuaternionWrap._s_set_z));
    Utils.RegisterFunc(L, -1, "w", new lua_CSFunction(UnityEngineQuaternionWrap._s_set_w));
    Utils.EndObjectRegister(type, L, translator, new lua_CSFunction(UnityEngineQuaternionWrap.__CSIndexer), new lua_CSFunction(UnityEngineQuaternionWrap.__NewIndexer), (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineQuaternionWrap.__CreateInstance), 15, 1, 0);
    Utils.RegisterFunc(L, -4, "FromToRotation", new lua_CSFunction(UnityEngineQuaternionWrap._m_FromToRotation_xlua_st_));
    Utils.RegisterFunc(L, -4, "Inverse", new lua_CSFunction(UnityEngineQuaternionWrap._m_Inverse_xlua_st_));
    Utils.RegisterFunc(L, -4, "Slerp", new lua_CSFunction(UnityEngineQuaternionWrap._m_Slerp_xlua_st_));
    Utils.RegisterFunc(L, -4, "SlerpUnclamped", new lua_CSFunction(UnityEngineQuaternionWrap._m_SlerpUnclamped_xlua_st_));
    Utils.RegisterFunc(L, -4, "Lerp", new lua_CSFunction(UnityEngineQuaternionWrap._m_Lerp_xlua_st_));
    Utils.RegisterFunc(L, -4, "LerpUnclamped", new lua_CSFunction(UnityEngineQuaternionWrap._m_LerpUnclamped_xlua_st_));
    Utils.RegisterFunc(L, -4, "AngleAxis", new lua_CSFunction(UnityEngineQuaternionWrap._m_AngleAxis_xlua_st_));
    Utils.RegisterFunc(L, -4, "LookRotation", new lua_CSFunction(UnityEngineQuaternionWrap._m_LookRotation_xlua_st_));
    Utils.RegisterFunc(L, -4, "Dot", new lua_CSFunction(UnityEngineQuaternionWrap._m_Dot_xlua_st_));
    Utils.RegisterFunc(L, -4, "Angle", new lua_CSFunction(UnityEngineQuaternionWrap._m_Angle_xlua_st_));
    Utils.RegisterFunc(L, -4, "Euler", new lua_CSFunction(UnityEngineQuaternionWrap._m_Euler_xlua_st_));
    Utils.RegisterFunc(L, -4, "RotateTowards", new lua_CSFunction(UnityEngineQuaternionWrap._m_RotateTowards_xlua_st_));
    Utils.RegisterFunc(L, -4, "Normalize", new lua_CSFunction(UnityEngineQuaternionWrap._m_Normalize_xlua_st_));
    Utils.RegisterObject(L, translator, -4, "kEpsilon", (object) 1E-06f);
    Utils.RegisterFunc(L, -2, "identity", new lua_CSFunction(UnityEngineQuaternionWrap._g_get_identity));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Quaternion val = new Quaternion((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5));
        objectTranslator.PushUnityEngineQuaternion(L, val);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        objectTranslator.PushUnityEngineQuaternion(L, new Quaternion());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Quaternion constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int __CSIndexer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Quaternion>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          Quaternion val;
          objectTranslator.Get(L, 1, out val);
          int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, true);
          XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val[index]);
          return 2;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.lua_pushboolean(L, false);
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int __NewIndexer(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    try
    {
      if (objectTranslator.Assignable<Quaternion>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Quaternion val;
            objectTranslator.Get(L, 1, out val);
            int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
            val[index] = (float) XLua.LuaDLL.Lua.lua_tonumber(L, (3));
            XLua.LuaDLL.Lua.lua_pushboolean(L, true);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.lua_pushboolean(L, false);
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __MulMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Quaternion>(L, 1) && objectTranslator.Assignable<Quaternion>(L, 2))
      {
        Quaternion val1;
        objectTranslator.Get(L, 1, out val1);
        Quaternion val2;
        objectTranslator.Get(L, 2, out val2);
        objectTranslator.PushUnityEngineQuaternion(L, val1 * val2);
        return 1;
      }
      if (objectTranslator.Assignable<Quaternion>(L, 1))
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          Quaternion val3;
          objectTranslator.Get(L, 1, out val3);
          Vector3 val4;
          objectTranslator.Get(L, 2, out val4);
          objectTranslator.PushUnityEngineVector3(L, val3 * val4);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of * operator, need UnityEngine.Quaternion!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __EqMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Quaternion>(L, 1))
      {
        if (objectTranslator.Assignable<Quaternion>(L, 2))
        {
          Quaternion val1;
          objectTranslator.Get(L, 1, out val1);
          Quaternion val2;
          objectTranslator.Get(L, 2, out val2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, val1 == val2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of == operator, need UnityEngine.Quaternion!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FromToRotation_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      Quaternion rotation = Quaternion.FromToRotation(val1, val2);
      objectTranslator.PushUnityEngineQuaternion(L, rotation);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Inverse_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val1;
      objectTranslator.Get(L, 1, out val1);
      Quaternion val2 = Quaternion.Inverse(val1);
      objectTranslator.PushUnityEngineQuaternion(L, val2);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Slerp_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val1;
      objectTranslator.Get(L, 1, out val1);
      Quaternion val2;
      objectTranslator.Get(L, 2, out val2);
      float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Quaternion val3 = Quaternion.Slerp(val1, val2, t);
      objectTranslator.PushUnityEngineQuaternion(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SlerpUnclamped_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val1;
      objectTranslator.Get(L, 1, out val1);
      Quaternion val2;
      objectTranslator.Get(L, 2, out val2);
      float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Quaternion val3 = Quaternion.SlerpUnclamped(val1, val2, t);
      objectTranslator.PushUnityEngineQuaternion(L, val3);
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
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val1;
      objectTranslator.Get(L, 1, out val1);
      Quaternion val2;
      objectTranslator.Get(L, 2, out val2);
      float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Quaternion val3 = Quaternion.Lerp(val1, val2, t);
      objectTranslator.PushUnityEngineQuaternion(L, val3);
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
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val1;
      objectTranslator.Get(L, 1, out val1);
      Quaternion val2;
      objectTranslator.Get(L, 2, out val2);
      float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Quaternion val3 = Quaternion.LerpUnclamped(val1, val2, t);
      objectTranslator.PushUnityEngineQuaternion(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AngleAxis_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      double angle = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
      Vector3 val1;
      objectTranslator.Get(L, 2, out val1);
      Vector3 axis = val1;
      Quaternion val2 = Quaternion.AngleAxis((float) angle, axis);
      objectTranslator.PushUnityEngineQuaternion(L, val2);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LookRotation_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<Vector3>(L, 1))
      {
        Vector3 val1;
        objectTranslator.Get(L, 1, out val1);
        Quaternion val2 = Quaternion.LookRotation(val1);
        objectTranslator.PushUnityEngineQuaternion(L, val2);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Vector3>(L, 1))
        {
          if (objectTranslator.Assignable<Vector3>(L, 2))
          {
            Vector3 val3;
            objectTranslator.Get(L, 1, out val3);
            Vector3 val4;
            objectTranslator.Get(L, 2, out val4);
            Quaternion val5 = Quaternion.LookRotation(val3, val4);
            objectTranslator.PushUnityEngineQuaternion(L, val5);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Quaternion.LookRotation!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Set(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val;
      objectTranslator.Get(L, 1, out val);
      float newX = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float newY = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float newZ = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float newW = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      val.Set(newX, newY, newZ, newW);
      objectTranslator.UpdateUnityEngineQuaternion(L, 1, val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Dot_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val1;
      objectTranslator.Get(L, 1, out val1);
      Quaternion val2;
      objectTranslator.Get(L, 2, out val2);
      float stackPos = Quaternion.Dot(val1, val2);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLookRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val1;
      objectTranslator.Get(L, 1, out val1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
      {
        Vector3 val2;
        objectTranslator.Get(L, 2, out val2);
        val1.SetLookRotation(val2);
        objectTranslator.UpdateUnityEngineQuaternion(L, 1, val1);
        return 0;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          if (objectTranslator.Assignable<Vector3>(L, 3))
          {
            Vector3 val3;
            objectTranslator.Get(L, 2, out val3);
            Vector3 val4;
            objectTranslator.Get(L, 3, out val4);
            val1.SetLookRotation(val3, val4);
            objectTranslator.UpdateUnityEngineQuaternion(L, 1, val1);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Quaternion.SetLookRotation!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Angle_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val1;
      objectTranslator.Get(L, 1, out val1);
      Quaternion val2;
      objectTranslator.Get(L, 2, out val2);
      float stackPos = Quaternion.Angle(val1, val2);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Euler_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        double x = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        double y = (double) num2;
        double z = (double) num3;
        Quaternion val = Quaternion.Euler((float) x, (float) y, (float) z);
        objectTranslator.PushUnityEngineQuaternion(L, val);
        return 1;
      }
      if (num1 == 1)
      {
        if (objectTranslator.Assignable<Vector3>(L, 1))
        {
          Vector3 val1;
          objectTranslator.Get(L, 1, out val1);
          Quaternion val2 = Quaternion.Euler(val1);
          objectTranslator.PushUnityEngineQuaternion(L, val2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Quaternion.Euler!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToAngleAxis(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val;
      objectTranslator.Get(L, 1, out val);
      float angle;
      Vector3 axis;
      val.ToAngleAxis(out angle, out axis);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) angle);
      objectTranslator.PushUnityEngineVector3(L, axis);
      objectTranslator.UpdateUnityEngineQuaternion(L, 1, val);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetFromToRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      Vector3 val3;
      objectTranslator.Get(L, 3, out val3);
      val1.SetFromToRotation(val2, val3);
      objectTranslator.UpdateUnityEngineQuaternion(L, 1, val1);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RotateTowards_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val1;
      objectTranslator.Get(L, 1, out val1);
      Quaternion val2;
      objectTranslator.Get(L, 2, out val2);
      float maxDegreesDelta = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Quaternion val3 = Quaternion.RotateTowards(val1, val2, maxDegreesDelta);
      objectTranslator.PushUnityEngineQuaternion(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Normalize_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val1;
      objectTranslator.Get(L, 1, out val1);
      Quaternion val2 = Quaternion.Normalize(val1);
      objectTranslator.PushUnityEngineQuaternion(L, val2);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Normalize(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val;
      objectTranslator.Get(L, 1, out val);
      val.Normalize();
      objectTranslator.UpdateUnityEngineQuaternion(L, 1, val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val;
      objectTranslator.Get(L, 1, out val);
      int hashCode = val.GetHashCode();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hashCode);
      objectTranslator.UpdateUnityEngineQuaternion(L, 1, val);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Equals(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val1;
      objectTranslator.Get(L, 1, out val1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object obj = objectTranslator.GetObject(L, 2, typeof (object));
        bool stackPos = val1.Equals(obj);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        objectTranslator.UpdateUnityEngineQuaternion(L, 1, val1);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Quaternion>(L, 2))
        {
          Quaternion val2;
          objectTranslator.Get(L, 2, out val2);
          bool stackPos = val1.Equals(val2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          objectTranslator.UpdateUnityEngineQuaternion(L, 1, val1);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Quaternion.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToString(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val;
      objectTranslator.Get(L, 1, out val);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1)
      {
        string str = val.ToString();
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.UpdateUnityEngineQuaternion(L, 1, val);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string format = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string str = val.ToString(format);
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.UpdateUnityEngineQuaternion(L, 1, val);
        return 1;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_10;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 3))
        {
          string format = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          IFormatProvider formatProvider = (IFormatProvider) objectTranslator.GetObject(L, 3, typeof (IFormatProvider));
          string str = val.ToString(format, formatProvider);
          XLua.LuaDLL.Lua.lua_pushstring(L, str);
          objectTranslator.UpdateUnityEngineQuaternion(L, 1, val);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Quaternion.ToString!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_identity(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineQuaternion(L, Quaternion.identity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_eulerAngles(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushUnityEngineVector3(L, val.eulerAngles);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_normalized(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushUnityEngineQuaternion(L, val.normalized);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_x(IntPtr L)
  {
    try
    {
      Quaternion val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.x);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_y(IntPtr L)
  {
    try
    {
      Quaternion val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.y);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_z(IntPtr L)
  {
    try
    {
      Quaternion val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.z);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_w(IntPtr L)
  {
    try
    {
      Quaternion val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.w);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_eulerAngles(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      val1.eulerAngles = val2;
      objectTranslator.UpdateUnityEngineQuaternion(L, 1, val1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_x(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val;
      objectTranslator.Get(L, 1, out val);
      val.x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateUnityEngineQuaternion(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_y(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val;
      objectTranslator.Get(L, 1, out val);
      val.y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateUnityEngineQuaternion(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_z(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val;
      objectTranslator.Get(L, 1, out val);
      val.z = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateUnityEngineQuaternion(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_w(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Quaternion val;
      objectTranslator.Get(L, 1, out val);
      val.w = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateUnityEngineQuaternion(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
