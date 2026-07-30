// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineVector2Wrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineVector2Wrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Vector2);
    Utils.BeginObjectRegister(type, L, translator, 6, 7, 5, 2);
    Utils.RegisterFunc(L, -4, "__add", new lua_CSFunction(UnityEngineVector2Wrap.__AddMeta));
    Utils.RegisterFunc(L, -4, "__sub", new lua_CSFunction(UnityEngineVector2Wrap.__SubMeta));
    Utils.RegisterFunc(L, -4, "__mul", new lua_CSFunction(UnityEngineVector2Wrap.__MulMeta));
    Utils.RegisterFunc(L, -4, "__div", new lua_CSFunction(UnityEngineVector2Wrap.__DivMeta));
    Utils.RegisterFunc(L, -4, "__unm", new lua_CSFunction(UnityEngineVector2Wrap.__UnmMeta));
    Utils.RegisterFunc(L, -4, "__eq", new lua_CSFunction(UnityEngineVector2Wrap.__EqMeta));
    Utils.RegisterFunc(L, -3, "Set", new lua_CSFunction(UnityEngineVector2Wrap._m_Set));
    Utils.RegisterFunc(L, -3, "Scale", new lua_CSFunction(UnityEngineVector2Wrap._m_Scale));
    Utils.RegisterFunc(L, -3, "Normalize", new lua_CSFunction(UnityEngineVector2Wrap._m_Normalize));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(UnityEngineVector2Wrap._m_ToString));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(UnityEngineVector2Wrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(UnityEngineVector2Wrap._m_Equals));
    Utils.RegisterFunc(L, -3, "SqrMagnitude", new lua_CSFunction(UnityEngineVector2Wrap._m_SqrMagnitude));
    Utils.RegisterFunc(L, -2, "normalized", new lua_CSFunction(UnityEngineVector2Wrap._g_get_normalized));
    Utils.RegisterFunc(L, -2, "magnitude", new lua_CSFunction(UnityEngineVector2Wrap._g_get_magnitude));
    Utils.RegisterFunc(L, -2, "sqrMagnitude", new lua_CSFunction(UnityEngineVector2Wrap._g_get_sqrMagnitude));
    Utils.RegisterFunc(L, -2, "x", new lua_CSFunction(UnityEngineVector2Wrap._g_get_x));
    Utils.RegisterFunc(L, -2, "y", new lua_CSFunction(UnityEngineVector2Wrap._g_get_y));
    Utils.RegisterFunc(L, -1, "x", new lua_CSFunction(UnityEngineVector2Wrap._s_set_x));
    Utils.RegisterFunc(L, -1, "y", new lua_CSFunction(UnityEngineVector2Wrap._s_set_y));
    Utils.EndObjectRegister(type, L, translator, new lua_CSFunction(UnityEngineVector2Wrap.__CSIndexer), new lua_CSFunction(UnityEngineVector2Wrap.__NewIndexer), (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineVector2Wrap.__CreateInstance), 18, 8, 0);
    Utils.RegisterFunc(L, -4, "Lerp", new lua_CSFunction(UnityEngineVector2Wrap._m_Lerp_xlua_st_));
    Utils.RegisterFunc(L, -4, "LerpUnclamped", new lua_CSFunction(UnityEngineVector2Wrap._m_LerpUnclamped_xlua_st_));
    Utils.RegisterFunc(L, -4, "MoveTowards", new lua_CSFunction(UnityEngineVector2Wrap._m_MoveTowards_xlua_st_));
    Utils.RegisterFunc(L, -4, "Scale", new lua_CSFunction(UnityEngineVector2Wrap._m_Scale_xlua_st_));
    Utils.RegisterFunc(L, -4, "Reflect", new lua_CSFunction(UnityEngineVector2Wrap._m_Reflect_xlua_st_));
    Utils.RegisterFunc(L, -4, "Perpendicular", new lua_CSFunction(UnityEngineVector2Wrap._m_Perpendicular_xlua_st_));
    Utils.RegisterFunc(L, -4, "Dot", new lua_CSFunction(UnityEngineVector2Wrap._m_Dot_xlua_st_));
    Utils.RegisterFunc(L, -4, "Angle", new lua_CSFunction(UnityEngineVector2Wrap._m_Angle_xlua_st_));
    Utils.RegisterFunc(L, -4, "SignedAngle", new lua_CSFunction(UnityEngineVector2Wrap._m_SignedAngle_xlua_st_));
    Utils.RegisterFunc(L, -4, "Distance", new lua_CSFunction(UnityEngineVector2Wrap._m_Distance_xlua_st_));
    Utils.RegisterFunc(L, -4, "ClampMagnitude", new lua_CSFunction(UnityEngineVector2Wrap._m_ClampMagnitude_xlua_st_));
    Utils.RegisterFunc(L, -4, "SqrMagnitude", new lua_CSFunction(UnityEngineVector2Wrap._m_SqrMagnitude_xlua_st_));
    Utils.RegisterFunc(L, -4, "Min", new lua_CSFunction(UnityEngineVector2Wrap._m_Min_xlua_st_));
    Utils.RegisterFunc(L, -4, "Max", new lua_CSFunction(UnityEngineVector2Wrap._m_Max_xlua_st_));
    Utils.RegisterFunc(L, -4, "SmoothDamp", new lua_CSFunction(UnityEngineVector2Wrap._m_SmoothDamp_xlua_st_));
    Utils.RegisterObject(L, translator, -4, "kEpsilon", (object) 1E-05f);
    Utils.RegisterObject(L, translator, -4, "kEpsilonNormalSqrt", (object) 1E-15f);
    Utils.RegisterFunc(L, -2, "zero", new lua_CSFunction(UnityEngineVector2Wrap._g_get_zero));
    Utils.RegisterFunc(L, -2, "one", new lua_CSFunction(UnityEngineVector2Wrap._g_get_one));
    Utils.RegisterFunc(L, -2, "up", new lua_CSFunction(UnityEngineVector2Wrap._g_get_up));
    Utils.RegisterFunc(L, -2, "down", new lua_CSFunction(UnityEngineVector2Wrap._g_get_down));
    Utils.RegisterFunc(L, -2, "left", new lua_CSFunction(UnityEngineVector2Wrap._g_get_left));
    Utils.RegisterFunc(L, -2, "right", new lua_CSFunction(UnityEngineVector2Wrap._g_get_right));
    Utils.RegisterFunc(L, -2, "positiveInfinity", new lua_CSFunction(UnityEngineVector2Wrap._g_get_positiveInfinity));
    Utils.RegisterFunc(L, -2, "negativeInfinity", new lua_CSFunction(UnityEngineVector2Wrap._g_get_negativeInfinity));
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
        Vector2 val = new Vector2((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3));
        objectTranslator.PushUnityEngineVector2(L, val);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        objectTranslator.PushUnityEngineVector2(L, new Vector2());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Vector2 constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int __CSIndexer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector2>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          Vector2 val;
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
      if (objectTranslator.Assignable<Vector2>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Vector2 val;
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
  private static int __AddMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector2>(L, 1))
      {
        if (objectTranslator.Assignable<Vector2>(L, 2))
        {
          Vector2 val1;
          objectTranslator.Get(L, 1, out val1);
          Vector2 val2;
          objectTranslator.Get(L, 2, out val2);
          objectTranslator.PushUnityEngineVector2(L, val1 + val2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of + operator, need UnityEngine.Vector2!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __SubMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector2>(L, 1))
      {
        if (objectTranslator.Assignable<Vector2>(L, 2))
        {
          Vector2 val1;
          objectTranslator.Get(L, 1, out val1);
          Vector2 val2;
          objectTranslator.Get(L, 2, out val2);
          objectTranslator.PushUnityEngineVector2(L, val1 - val2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of - operator, need UnityEngine.Vector2!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __MulMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2))
      {
        Vector2 val1;
        objectTranslator.Get(L, 1, out val1);
        Vector2 val2;
        objectTranslator.Get(L, 2, out val2);
        objectTranslator.PushUnityEngineVector2(L, val1 * val2);
        return 1;
      }
      if (objectTranslator.Assignable<Vector2>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        Vector2 val;
        objectTranslator.Get(L, 1, out val);
        float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        objectTranslator.PushUnityEngineVector2(L, val * num);
        return 1;
      }
      if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        if (objectTranslator.Assignable<Vector2>(L, 2))
        {
          float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
          Vector2 val;
          objectTranslator.Get(L, 2, out val);
          objectTranslator.PushUnityEngineVector2(L, num * val);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of * operator, need UnityEngine.Vector2!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __DivMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2))
      {
        Vector2 val1;
        objectTranslator.Get(L, 1, out val1);
        Vector2 val2;
        objectTranslator.Get(L, 2, out val2);
        objectTranslator.PushUnityEngineVector2(L, val1 / val2);
        return 1;
      }
      if (objectTranslator.Assignable<Vector2>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          Vector2 val;
          objectTranslator.Get(L, 1, out val);
          float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
          objectTranslator.PushUnityEngineVector2(L, val / num);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of / operator, need UnityEngine.Vector2!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __UnmMeta(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    try
    {
      Vector2 val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushUnityEngineVector2(L, -val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __EqMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector2>(L, 1))
      {
        if (objectTranslator.Assignable<Vector2>(L, 2))
        {
          Vector2 val1;
          objectTranslator.Get(L, 1, out val1);
          Vector2 val2;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of == operator, need UnityEngine.Vector2!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Set(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val;
      objectTranslator.Get(L, 1, out val);
      float newX = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float newY = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      val.Set(newX, newY);
      objectTranslator.UpdateUnityEngineVector2(L, 1, val);
      return 0;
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
      Vector2 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector2 val2;
      objectTranslator.Get(L, 2, out val2);
      float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Vector2 val3 = Vector2.Lerp(val1, val2, t);
      objectTranslator.PushUnityEngineVector2(L, val3);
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
      Vector2 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector2 val2;
      objectTranslator.Get(L, 2, out val2);
      float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Vector2 val3 = Vector2.LerpUnclamped(val1, val2, t);
      objectTranslator.PushUnityEngineVector2(L, val3);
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
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector2 val2;
      objectTranslator.Get(L, 2, out val2);
      float maxDistanceDelta = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Vector2 val3 = Vector2.MoveTowards(val1, val2, maxDistanceDelta);
      objectTranslator.PushUnityEngineVector2(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Scale_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector2 val2;
      objectTranslator.Get(L, 2, out val2);
      Vector2 val3 = Vector2.Scale(val1, val2);
      objectTranslator.PushUnityEngineVector2(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Scale(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector2 val2;
      objectTranslator.Get(L, 2, out val2);
      val1.Scale(val2);
      objectTranslator.UpdateUnityEngineVector2(L, 1, val1);
      return 0;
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
      Vector2 val;
      objectTranslator.Get(L, 1, out val);
      val.Normalize();
      objectTranslator.UpdateUnityEngineVector2(L, 1, val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToString(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val;
      objectTranslator.Get(L, 1, out val);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1)
      {
        string str = val.ToString();
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.UpdateUnityEngineVector2(L, 1, val);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string format = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string str = val.ToString(format);
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.UpdateUnityEngineVector2(L, 1, val);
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
          objectTranslator.UpdateUnityEngineVector2(L, 1, val);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Vector2.ToString!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val;
      objectTranslator.Get(L, 1, out val);
      int hashCode = val.GetHashCode();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hashCode);
      objectTranslator.UpdateUnityEngineVector2(L, 1, val);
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
      Vector2 val1;
      objectTranslator.Get(L, 1, out val1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object obj = objectTranslator.GetObject(L, 2, typeof (object));
        bool stackPos = val1.Equals(obj);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        objectTranslator.UpdateUnityEngineVector2(L, 1, val1);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Vector2>(L, 2))
        {
          Vector2 val2;
          objectTranslator.Get(L, 2, out val2);
          bool stackPos = val1.Equals(val2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          objectTranslator.UpdateUnityEngineVector2(L, 1, val1);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Vector2.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Reflect_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector2 val2;
      objectTranslator.Get(L, 2, out val2);
      Vector2 val3 = Vector2.Reflect(val1, val2);
      objectTranslator.PushUnityEngineVector2(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Perpendicular_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector2 val2 = Vector2.Perpendicular(val1);
      objectTranslator.PushUnityEngineVector2(L, val2);
      return 1;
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
      Vector2 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector2 val2;
      objectTranslator.Get(L, 2, out val2);
      float stackPos = Vector2.Dot(val1, val2);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Angle_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector2 val2;
      objectTranslator.Get(L, 2, out val2);
      float stackPos = Vector2.Angle(val1, val2);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SignedAngle_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector2 val2;
      objectTranslator.Get(L, 2, out val2);
      float stackPos = Vector2.SignedAngle(val1, val2);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Distance_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector2 val2;
      objectTranslator.Get(L, 2, out val2);
      float stackPos = Vector2.Distance(val1, val2);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClampMagnitude_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val1;
      objectTranslator.Get(L, 1, out val1);
      float maxLength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      Vector2 val2 = Vector2.ClampMagnitude(val1, maxLength);
      objectTranslator.PushUnityEngineVector2(L, val2);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SqrMagnitude_xlua_st_(IntPtr L)
  {
    try
    {
      Vector2 val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      float stackPos = Vector2.SqrMagnitude(val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SqrMagnitude(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val;
      objectTranslator.Get(L, 1, out val);
      float stackPos = val.SqrMagnitude();
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      objectTranslator.UpdateUnityEngineVector2(L, 1, val);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Min_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector2 val2;
      objectTranslator.Get(L, 2, out val2);
      Vector2 val3 = Vector2.Min(val1, val2);
      objectTranslator.PushUnityEngineVector2(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Max_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector2 val2;
      objectTranslator.Get(L, 2, out val2);
      Vector2 val3 = Vector2.Max(val1, val2);
      objectTranslator.PushUnityEngineVector2(L, val3);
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
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector2 val1;
        objectTranslator.Get(L, 1, out val1);
        Vector2 val2;
        objectTranslator.Get(L, 2, out val2);
        Vector2 val3;
        objectTranslator.Get(L, 3, out val3);
        float smoothTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector2 val4 = Vector2.SmoothDamp(val1, val2, ref val3, smoothTime);
        objectTranslator.PushUnityEngineVector2(L, val4);
        objectTranslator.PushUnityEngineVector2(L, val3);
        objectTranslator.UpdateUnityEngineVector2(L, 3, val3);
        return 2;
      }
      if (num == 5 && objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Vector2 val5;
        objectTranslator.Get(L, 1, out val5);
        Vector2 val6;
        objectTranslator.Get(L, 2, out val6);
        Vector2 val7;
        objectTranslator.Get(L, 3, out val7);
        float smoothTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float maxSpeed = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Vector2 val8 = Vector2.SmoothDamp(val5, val6, ref val7, smoothTime, maxSpeed);
        objectTranslator.PushUnityEngineVector2(L, val8);
        objectTranslator.PushUnityEngineVector2(L, val7);
        objectTranslator.UpdateUnityEngineVector2(L, 3, val7);
        return 2;
      }
      if (num == 6)
      {
        if (objectTranslator.Assignable<Vector2>(L, 1))
        {
          if (objectTranslator.Assignable<Vector2>(L, 2))
          {
            if (objectTranslator.Assignable<Vector2>(L, 3))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
                {
                  if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
                  {
                    Vector2 val9;
                    objectTranslator.Get(L, 1, out val9);
                    Vector2 val10;
                    objectTranslator.Get(L, 2, out val10);
                    Vector2 val11;
                    objectTranslator.Get(L, 3, out val11);
                    float smoothTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                    float maxSpeed = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                    float deltaTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
                    Vector2 val12 = Vector2.SmoothDamp(val9, val10, ref val11, smoothTime, maxSpeed, deltaTime);
                    objectTranslator.PushUnityEngineVector2(L, val12);
                    objectTranslator.PushUnityEngineVector2(L, val11);
                    objectTranslator.UpdateUnityEngineVector2(L, 3, val11);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Vector2.SmoothDamp!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_normalized(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushUnityEngineVector2(L, val.normalized);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_magnitude(IntPtr L)
  {
    try
    {
      Vector2 val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.magnitude);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sqrMagnitude(IntPtr L)
  {
    try
    {
      Vector2 val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.sqrMagnitude);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_zero(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector2(L, Vector2.zero);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_one(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector2(L, Vector2.one);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_up(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector2(L, Vector2.up);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_down(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector2(L, Vector2.down);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_left(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector2(L, Vector2.left);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_right(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector2(L, Vector2.right);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_positiveInfinity(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector2(L, Vector2.positiveInfinity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_negativeInfinity(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector2(L, Vector2.negativeInfinity);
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
      Vector2 val;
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
      Vector2 val;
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
  private static int _s_set_x(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 val;
      objectTranslator.Get(L, 1, out val);
      val.x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateUnityEngineVector2(L, 1, val);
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
      Vector2 val;
      objectTranslator.Get(L, 1, out val);
      val.y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateUnityEngineVector2(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
