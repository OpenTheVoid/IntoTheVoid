// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineVector3Wrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineVector3Wrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Vector3);
    Utils.BeginObjectRegister(type, L, translator, 6, 7, 6, 3);
    Utils.RegisterFunc(L, -4, "__add", new lua_CSFunction(UnityEngineVector3Wrap.__AddMeta));
    Utils.RegisterFunc(L, -4, "__sub", new lua_CSFunction(UnityEngineVector3Wrap.__SubMeta));
    Utils.RegisterFunc(L, -4, "__unm", new lua_CSFunction(UnityEngineVector3Wrap.__UnmMeta));
    Utils.RegisterFunc(L, -4, "__mul", new lua_CSFunction(UnityEngineVector3Wrap.__MulMeta));
    Utils.RegisterFunc(L, -4, "__div", new lua_CSFunction(UnityEngineVector3Wrap.__DivMeta));
    Utils.RegisterFunc(L, -4, "__eq", new lua_CSFunction(UnityEngineVector3Wrap.__EqMeta));
    Utils.RegisterFunc(L, -3, "Set", new lua_CSFunction(UnityEngineVector3Wrap._m_Set));
    Utils.RegisterFunc(L, -3, "Scale", new lua_CSFunction(UnityEngineVector3Wrap._m_Scale));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(UnityEngineVector3Wrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(UnityEngineVector3Wrap._m_Equals));
    Utils.RegisterFunc(L, -3, "Normalize", new lua_CSFunction(UnityEngineVector3Wrap._m_Normalize));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(UnityEngineVector3Wrap._m_ToString));
    Utils.RegisterFunc(L, -3, "GetAtan2Angle", new lua_CSFunction(UnityEngineVector3Wrap._m_GetAtan2Angle));
    Utils.RegisterFunc(L, -2, "normalized", new lua_CSFunction(UnityEngineVector3Wrap._g_get_normalized));
    Utils.RegisterFunc(L, -2, "magnitude", new lua_CSFunction(UnityEngineVector3Wrap._g_get_magnitude));
    Utils.RegisterFunc(L, -2, "sqrMagnitude", new lua_CSFunction(UnityEngineVector3Wrap._g_get_sqrMagnitude));
    Utils.RegisterFunc(L, -2, "x", new lua_CSFunction(UnityEngineVector3Wrap._g_get_x));
    Utils.RegisterFunc(L, -2, "y", new lua_CSFunction(UnityEngineVector3Wrap._g_get_y));
    Utils.RegisterFunc(L, -2, "z", new lua_CSFunction(UnityEngineVector3Wrap._g_get_z));
    Utils.RegisterFunc(L, -1, "x", new lua_CSFunction(UnityEngineVector3Wrap._s_set_x));
    Utils.RegisterFunc(L, -1, "y", new lua_CSFunction(UnityEngineVector3Wrap._s_set_y));
    Utils.RegisterFunc(L, -1, "z", new lua_CSFunction(UnityEngineVector3Wrap._s_set_z));
    Utils.EndObjectRegister(type, L, translator, new lua_CSFunction(UnityEngineVector3Wrap.__CSIndexer), new lua_CSFunction(UnityEngineVector3Wrap.__NewIndexer), (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineVector3Wrap.__CreateInstance), 26, 10, 0);
    Utils.RegisterFunc(L, -4, "Slerp", new lua_CSFunction(UnityEngineVector3Wrap._m_Slerp_xlua_st_));
    Utils.RegisterFunc(L, -4, "SlerpUnclamped", new lua_CSFunction(UnityEngineVector3Wrap._m_SlerpUnclamped_xlua_st_));
    Utils.RegisterFunc(L, -4, "OrthoNormalize", new lua_CSFunction(UnityEngineVector3Wrap._m_OrthoNormalize_xlua_st_));
    Utils.RegisterFunc(L, -4, "RotateTowards", new lua_CSFunction(UnityEngineVector3Wrap._m_RotateTowards_xlua_st_));
    Utils.RegisterFunc(L, -4, "Lerp", new lua_CSFunction(UnityEngineVector3Wrap._m_Lerp_xlua_st_));
    Utils.RegisterFunc(L, -4, "LerpUnclamped", new lua_CSFunction(UnityEngineVector3Wrap._m_LerpUnclamped_xlua_st_));
    Utils.RegisterFunc(L, -4, "MoveTowards", new lua_CSFunction(UnityEngineVector3Wrap._m_MoveTowards_xlua_st_));
    Utils.RegisterFunc(L, -4, "SmoothDamp", new lua_CSFunction(UnityEngineVector3Wrap._m_SmoothDamp_xlua_st_));
    Utils.RegisterFunc(L, -4, "Scale", new lua_CSFunction(UnityEngineVector3Wrap._m_Scale_xlua_st_));
    Utils.RegisterFunc(L, -4, "Cross", new lua_CSFunction(UnityEngineVector3Wrap._m_Cross_xlua_st_));
    Utils.RegisterFunc(L, -4, "Reflect", new lua_CSFunction(UnityEngineVector3Wrap._m_Reflect_xlua_st_));
    Utils.RegisterFunc(L, -4, "Normalize", new lua_CSFunction(UnityEngineVector3Wrap._m_Normalize_xlua_st_));
    Utils.RegisterFunc(L, -4, "Dot", new lua_CSFunction(UnityEngineVector3Wrap._m_Dot_xlua_st_));
    Utils.RegisterFunc(L, -4, "Project", new lua_CSFunction(UnityEngineVector3Wrap._m_Project_xlua_st_));
    Utils.RegisterFunc(L, -4, "ProjectOnPlane", new lua_CSFunction(UnityEngineVector3Wrap._m_ProjectOnPlane_xlua_st_));
    Utils.RegisterFunc(L, -4, "Angle", new lua_CSFunction(UnityEngineVector3Wrap._m_Angle_xlua_st_));
    Utils.RegisterFunc(L, -4, "SignedAngle", new lua_CSFunction(UnityEngineVector3Wrap._m_SignedAngle_xlua_st_));
    Utils.RegisterFunc(L, -4, "Distance", new lua_CSFunction(UnityEngineVector3Wrap._m_Distance_xlua_st_));
    Utils.RegisterFunc(L, -4, "ClampMagnitude", new lua_CSFunction(UnityEngineVector3Wrap._m_ClampMagnitude_xlua_st_));
    Utils.RegisterFunc(L, -4, "Magnitude", new lua_CSFunction(UnityEngineVector3Wrap._m_Magnitude_xlua_st_));
    Utils.RegisterFunc(L, -4, "SqrMagnitude", new lua_CSFunction(UnityEngineVector3Wrap._m_SqrMagnitude_xlua_st_));
    Utils.RegisterFunc(L, -4, "Min", new lua_CSFunction(UnityEngineVector3Wrap._m_Min_xlua_st_));
    Utils.RegisterFunc(L, -4, "Max", new lua_CSFunction(UnityEngineVector3Wrap._m_Max_xlua_st_));
    Utils.RegisterObject(L, translator, -4, "kEpsilon", (object) 1E-05f);
    Utils.RegisterObject(L, translator, -4, "kEpsilonNormalSqrt", (object) 1E-15f);
    Utils.RegisterFunc(L, -2, "zero", new lua_CSFunction(UnityEngineVector3Wrap._g_get_zero));
    Utils.RegisterFunc(L, -2, "one", new lua_CSFunction(UnityEngineVector3Wrap._g_get_one));
    Utils.RegisterFunc(L, -2, "forward", new lua_CSFunction(UnityEngineVector3Wrap._g_get_forward));
    Utils.RegisterFunc(L, -2, "back", new lua_CSFunction(UnityEngineVector3Wrap._g_get_back));
    Utils.RegisterFunc(L, -2, "up", new lua_CSFunction(UnityEngineVector3Wrap._g_get_up));
    Utils.RegisterFunc(L, -2, "down", new lua_CSFunction(UnityEngineVector3Wrap._g_get_down));
    Utils.RegisterFunc(L, -2, "left", new lua_CSFunction(UnityEngineVector3Wrap._g_get_left));
    Utils.RegisterFunc(L, -2, "right", new lua_CSFunction(UnityEngineVector3Wrap._g_get_right));
    Utils.RegisterFunc(L, -2, "positiveInfinity", new lua_CSFunction(UnityEngineVector3Wrap._g_get_positiveInfinity));
    Utils.RegisterFunc(L, -2, "negativeInfinity", new lua_CSFunction(UnityEngineVector3Wrap._g_get_negativeInfinity));
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector3 val = new Vector3((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4));
        objectTranslator.PushUnityEngineVector3(L, val);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Vector3 val = new Vector3((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3));
        objectTranslator.PushUnityEngineVector3(L, val);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        objectTranslator.PushUnityEngineVector3(L, new Vector3());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Vector3 constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int __CSIndexer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector3>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          Vector3 val;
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

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int __NewIndexer(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    try
    {
      if (objectTranslator.Assignable<Vector3>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Vector3 val;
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

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __AddMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector3>(L, 1))
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          Vector3 val1;
          objectTranslator.Get(L, 1, out val1);
          Vector3 val2;
          objectTranslator.Get(L, 2, out val2);
          objectTranslator.PushUnityEngineVector3(L, val1 + val2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of + operator, need UnityEngine.Vector3!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __SubMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector3>(L, 1))
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          Vector3 val1;
          objectTranslator.Get(L, 1, out val1);
          Vector3 val2;
          objectTranslator.Get(L, 2, out val2);
          objectTranslator.PushUnityEngineVector3(L, val1 - val2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of - operator, need UnityEngine.Vector3!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __UnmMeta(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    try
    {
      Vector3 val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushUnityEngineVector3(L, -val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __MulMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        Vector3 val;
        objectTranslator.Get(L, 1, out val);
        float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        objectTranslator.PushUnityEngineVector3(L, val * num);
        return 1;
      }
      if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
          Vector3 val;
          objectTranslator.Get(L, 2, out val);
          objectTranslator.PushUnityEngineVector3(L, num * val);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of * operator, need UnityEngine.Vector3!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __DivMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector3>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          Vector3 val;
          objectTranslator.Get(L, 1, out val);
          float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
          objectTranslator.PushUnityEngineVector3(L, val / num);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of / operator, need UnityEngine.Vector3!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __EqMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector3>(L, 1))
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          Vector3 val1;
          objectTranslator.Get(L, 1, out val1);
          Vector3 val2;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of == operator, need UnityEngine.Vector3!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Slerp_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Vector3 val3 = Vector3.Slerp(val1, val2, t);
      objectTranslator.PushUnityEngineVector3(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SlerpUnclamped_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Vector3 val3 = Vector3.SlerpUnclamped(val1, val2, t);
      objectTranslator.PushUnityEngineVector3(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OrthoNormalize_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2))
      {
        Vector3 val1;
        objectTranslator.Get(L, 1, out val1);
        Vector3 val2;
        objectTranslator.Get(L, 2, out val2);
        Vector3.OrthoNormalize(ref val1, ref val2);
        objectTranslator.PushUnityEngineVector3(L, val1);
        objectTranslator.UpdateUnityEngineVector3(L, 1, val1);
        objectTranslator.PushUnityEngineVector3(L, val2);
        objectTranslator.UpdateUnityEngineVector3(L, 2, val2);
        return 2;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector3>(L, 1))
        {
          if (objectTranslator.Assignable<Vector3>(L, 2))
          {
            if (objectTranslator.Assignable<Vector3>(L, 3))
            {
              Vector3 val3;
              objectTranslator.Get(L, 1, out val3);
              Vector3 val4;
              objectTranslator.Get(L, 2, out val4);
              Vector3 val5;
              objectTranslator.Get(L, 3, out val5);
              Vector3.OrthoNormalize(ref val3, ref val4, ref val5);
              objectTranslator.PushUnityEngineVector3(L, val3);
              objectTranslator.UpdateUnityEngineVector3(L, 1, val3);
              objectTranslator.PushUnityEngineVector3(L, val4);
              objectTranslator.UpdateUnityEngineVector3(L, 2, val4);
              objectTranslator.PushUnityEngineVector3(L, val5);
              objectTranslator.UpdateUnityEngineVector3(L, 3, val5);
              return 3;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Vector3.OrthoNormalize!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RotateTowards_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      float maxRadiansDelta = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float maxMagnitudeDelta = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      Vector3 val3 = Vector3.RotateTowards(val1, val2, maxRadiansDelta, maxMagnitudeDelta);
      objectTranslator.PushUnityEngineVector3(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Lerp_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Vector3 val3 = Vector3.Lerp(val1, val2, t);
      objectTranslator.PushUnityEngineVector3(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LerpUnclamped_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Vector3 val3 = Vector3.LerpUnclamped(val1, val2, t);
      objectTranslator.PushUnityEngineVector3(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MoveTowards_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      float maxDistanceDelta = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Vector3 val3 = Vector3.MoveTowards(val1, val2, maxDistanceDelta);
      objectTranslator.PushUnityEngineVector3(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SmoothDamp_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector3 val1;
        objectTranslator.Get(L, 1, out val1);
        Vector3 val2;
        objectTranslator.Get(L, 2, out val2);
        Vector3 val3;
        objectTranslator.Get(L, 3, out val3);
        float smoothTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector3 val4 = Vector3.SmoothDamp(val1, val2, ref val3, smoothTime);
        objectTranslator.PushUnityEngineVector3(L, val4);
        objectTranslator.PushUnityEngineVector3(L, val3);
        objectTranslator.UpdateUnityEngineVector3(L, 3, val3);
        return 2;
      }
      if (num == 5 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Vector3 val5;
        objectTranslator.Get(L, 1, out val5);
        Vector3 val6;
        objectTranslator.Get(L, 2, out val6);
        Vector3 val7;
        objectTranslator.Get(L, 3, out val7);
        float smoothTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float maxSpeed = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Vector3 val8 = Vector3.SmoothDamp(val5, val6, ref val7, smoothTime, maxSpeed);
        objectTranslator.PushUnityEngineVector3(L, val8);
        objectTranslator.PushUnityEngineVector3(L, val7);
        objectTranslator.UpdateUnityEngineVector3(L, 3, val7);
        return 2;
      }
      if (num == 6)
      {
        if (objectTranslator.Assignable<Vector3>(L, 1))
        {
          if (objectTranslator.Assignable<Vector3>(L, 2))
          {
            if (objectTranslator.Assignable<Vector3>(L, 3))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
                {
                  if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
                  {
                    Vector3 val9;
                    objectTranslator.Get(L, 1, out val9);
                    Vector3 val10;
                    objectTranslator.Get(L, 2, out val10);
                    Vector3 val11;
                    objectTranslator.Get(L, 3, out val11);
                    float smoothTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                    float maxSpeed = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                    float deltaTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
                    Vector3 val12 = Vector3.SmoothDamp(val9, val10, ref val11, smoothTime, maxSpeed, deltaTime);
                    objectTranslator.PushUnityEngineVector3(L, val12);
                    objectTranslator.PushUnityEngineVector3(L, val11);
                    objectTranslator.UpdateUnityEngineVector3(L, 3, val11);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Vector3.SmoothDamp!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Set(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val;
      objectTranslator.Get(L, 1, out val);
      float newX = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float newY = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float newZ = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      val.Set(newX, newY, newZ);
      objectTranslator.UpdateUnityEngineVector3(L, 1, val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Scale_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      Vector3 val3 = Vector3.Scale(val1, val2);
      objectTranslator.PushUnityEngineVector3(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Scale(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      val1.Scale(val2);
      objectTranslator.UpdateUnityEngineVector3(L, 1, val1);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Cross_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      Vector3 val3 = Vector3.Cross(val1, val2);
      objectTranslator.PushUnityEngineVector3(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val;
      objectTranslator.Get(L, 1, out val);
      int hashCode = val.GetHashCode();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hashCode);
      objectTranslator.UpdateUnityEngineVector3(L, 1, val);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Equals(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object obj = objectTranslator.GetObject(L, 2, typeof (object));
        bool stackPos = val1.Equals(obj);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        objectTranslator.UpdateUnityEngineVector3(L, 1, val1);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          Vector3 val2;
          objectTranslator.Get(L, 2, out val2);
          bool stackPos = val1.Equals(val2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          objectTranslator.UpdateUnityEngineVector3(L, 1, val1);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Vector3.Equals!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Reflect_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      Vector3 val3 = Vector3.Reflect(val1, val2);
      objectTranslator.PushUnityEngineVector3(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Normalize_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2 = Vector3.Normalize(val1);
      objectTranslator.PushUnityEngineVector3(L, val2);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Normalize(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val;
      objectTranslator.Get(L, 1, out val);
      val.Normalize();
      objectTranslator.UpdateUnityEngineVector3(L, 1, val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Dot_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      float stackPos = Vector3.Dot(val1, val2);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Project_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      Vector3 val3 = Vector3.Project(val1, val2);
      objectTranslator.PushUnityEngineVector3(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ProjectOnPlane_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      Vector3 val3 = Vector3.ProjectOnPlane(val1, val2);
      objectTranslator.PushUnityEngineVector3(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Angle_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      float stackPos = Vector3.Angle(val1, val2);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SignedAngle_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      Vector3 val3;
      objectTranslator.Get(L, 3, out val3);
      float stackPos = Vector3.SignedAngle(val1, val2, val3);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Distance_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      float stackPos = Vector3.Distance(val1, val2);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClampMagnitude_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      float maxLength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      Vector3 val2 = Vector3.ClampMagnitude(val1, maxLength);
      objectTranslator.PushUnityEngineVector3(L, val2);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Magnitude_xlua_st_(IntPtr L)
  {
    try
    {
      Vector3 val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      float stackPos = Vector3.Magnitude(val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SqrMagnitude_xlua_st_(IntPtr L)
  {
    try
    {
      Vector3 val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      float stackPos = Vector3.SqrMagnitude(val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Min_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      Vector3 val3 = Vector3.Min(val1, val2);
      objectTranslator.PushUnityEngineVector3(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Max_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      Vector3 val3 = Vector3.Max(val1, val2);
      objectTranslator.PushUnityEngineVector3(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToString(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val;
      objectTranslator.Get(L, 1, out val);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1)
      {
        string str = val.ToString();
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.UpdateUnityEngineVector3(L, 1, val);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string format = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string str = val.ToString(format);
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.UpdateUnityEngineVector3(L, 1, val);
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
          objectTranslator.UpdateUnityEngineVector3(L, 1, val);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Vector3.ToString!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAtan2Angle(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      Quaternion atan2Angle = val1.GetAtan2Angle(val2);
      objectTranslator.PushUnityEngineQuaternion(L, atan2Angle);
      objectTranslator.UpdateUnityEngineVector3(L, 1, val1);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_normalized(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushUnityEngineVector3(L, val.normalized);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_magnitude(IntPtr L)
  {
    try
    {
      Vector3 val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.magnitude);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sqrMagnitude(IntPtr L)
  {
    try
    {
      Vector3 val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.sqrMagnitude);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_zero(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector3(L, Vector3.zero);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_one(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector3(L, Vector3.one);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_forward(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector3(L, Vector3.forward);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_back(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector3(L, Vector3.back);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_up(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector3(L, Vector3.up);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_down(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector3(L, Vector3.down);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_left(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector3(L, Vector3.left);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_right(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector3(L, Vector3.right);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_positiveInfinity(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector3(L, Vector3.positiveInfinity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_negativeInfinity(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector3(L, Vector3.negativeInfinity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_x(IntPtr L)
  {
    try
    {
      Vector3 val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.x);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_y(IntPtr L)
  {
    try
    {
      Vector3 val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.y);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_z(IntPtr L)
  {
    try
    {
      Vector3 val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.z);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_x(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val;
      objectTranslator.Get(L, 1, out val);
      val.x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateUnityEngineVector3(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_y(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val;
      objectTranslator.Get(L, 1, out val);
      val.y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateUnityEngineVector3(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_z(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val;
      objectTranslator.Get(L, 1, out val);
      val.z = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateUnityEngineVector3(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
