// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineBoundsWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineBoundsWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Bounds);
    Utils.BeginObjectRegister(type, L, translator, 1, 11, 5, 5);
    Utils.RegisterFunc(L, -4, "__eq", new lua_CSFunction(UnityEngineBoundsWrap.__EqMeta));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(UnityEngineBoundsWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(UnityEngineBoundsWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "SetMinMax", new lua_CSFunction(UnityEngineBoundsWrap._m_SetMinMax));
    Utils.RegisterFunc(L, -3, "Encapsulate", new lua_CSFunction(UnityEngineBoundsWrap._m_Encapsulate));
    Utils.RegisterFunc(L, -3, "Expand", new lua_CSFunction(UnityEngineBoundsWrap._m_Expand));
    Utils.RegisterFunc(L, -3, "Intersects", new lua_CSFunction(UnityEngineBoundsWrap._m_Intersects));
    Utils.RegisterFunc(L, -3, "IntersectRay", new lua_CSFunction(UnityEngineBoundsWrap._m_IntersectRay));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(UnityEngineBoundsWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "Contains", new lua_CSFunction(UnityEngineBoundsWrap._m_Contains));
    Utils.RegisterFunc(L, -3, "SqrDistance", new lua_CSFunction(UnityEngineBoundsWrap._m_SqrDistance));
    Utils.RegisterFunc(L, -3, "ClosestPoint", new lua_CSFunction(UnityEngineBoundsWrap._m_ClosestPoint));
    Utils.RegisterFunc(L, -2, "center", new lua_CSFunction(UnityEngineBoundsWrap._g_get_center));
    Utils.RegisterFunc(L, -2, "size", new lua_CSFunction(UnityEngineBoundsWrap._g_get_size));
    Utils.RegisterFunc(L, -2, "extents", new lua_CSFunction(UnityEngineBoundsWrap._g_get_extents));
    Utils.RegisterFunc(L, -2, "min", new lua_CSFunction(UnityEngineBoundsWrap._g_get_min));
    Utils.RegisterFunc(L, -2, "max", new lua_CSFunction(UnityEngineBoundsWrap._g_get_max));
    Utils.RegisterFunc(L, -1, "center", new lua_CSFunction(UnityEngineBoundsWrap._s_set_center));
    Utils.RegisterFunc(L, -1, "size", new lua_CSFunction(UnityEngineBoundsWrap._s_set_size));
    Utils.RegisterFunc(L, -1, "extents", new lua_CSFunction(UnityEngineBoundsWrap._s_set_extents));
    Utils.RegisterFunc(L, -1, "min", new lua_CSFunction(UnityEngineBoundsWrap._s_set_min));
    Utils.RegisterFunc(L, -1, "max", new lua_CSFunction(UnityEngineBoundsWrap._s_set_max));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineBoundsWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3))
      {
        Vector3 val1;
        objectTranslator.Get(L, 2, out val1);
        Vector3 val2;
        objectTranslator.Get(L, 3, out val2);
        Bounds val3 = new Bounds(val1, val2);
        objectTranslator.PushUnityEngineBounds(L, val3);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        objectTranslator.PushUnityEngineBounds(L, new Bounds());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Bounds constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __EqMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Bounds>(L, 1))
      {
        if (objectTranslator.Assignable<Bounds>(L, 2))
        {
          Bounds val1;
          objectTranslator.Get(L, 1, out val1);
          Bounds val2;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of == operator, need UnityEngine.Bounds!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val;
      objectTranslator.Get(L, 1, out val);
      int hashCode = val.GetHashCode();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hashCode);
      objectTranslator.UpdateUnityEngineBounds(L, 1, val);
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
      Bounds val1;
      objectTranslator.Get(L, 1, out val1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object obj = objectTranslator.GetObject(L, 2, typeof (object));
        bool stackPos = val1.Equals(obj);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Bounds>(L, 2))
        {
          Bounds val2;
          objectTranslator.Get(L, 2, out val2);
          bool stackPos = val1.Equals(val2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Bounds.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetMinMax(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      Vector3 val3;
      objectTranslator.Get(L, 3, out val3);
      val1.SetMinMax(val2, val3);
      objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Encapsulate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val1;
      objectTranslator.Get(L, 1, out val1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
      {
        Vector3 val2;
        objectTranslator.Get(L, 2, out val2);
        val1.Encapsulate(val2);
        objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Bounds>(L, 2))
        {
          Bounds val3;
          objectTranslator.Get(L, 2, out val3);
          val1.Encapsulate(val3);
          objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Bounds.Encapsulate!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Expand(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val1;
      objectTranslator.Get(L, 1, out val1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        float amount = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        val1.Expand(amount);
        objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          Vector3 val2;
          objectTranslator.Get(L, 2, out val2);
          val1.Expand(val2);
          objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Bounds.Expand!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Intersects(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val1;
      objectTranslator.Get(L, 1, out val1);
      Bounds val2;
      objectTranslator.Get(L, 2, out val2);
      bool stackPos = val1.Intersects(val2);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IntersectRay(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val1;
      objectTranslator.Get(L, 1, out val1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Ray>(L, 2))
      {
        Ray val2;
        objectTranslator.Get(L, 2, out val2);
        bool stackPos = val1.IntersectRay(val2);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Ray>(L, 2))
        {
          Ray val3;
          objectTranslator.Get(L, 2, out val3);
          float distance;
          bool stackPos = val1.IntersectRay(val3, out distance);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          XLua.LuaDLL.Lua.lua_pushnumber(L, (double) distance);
          objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
          return 2;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Bounds.IntersectRay!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToString(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val;
      objectTranslator.Get(L, 1, out val);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1)
      {
        string str = val.ToString();
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.UpdateUnityEngineBounds(L, 1, val);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string format = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string str = val.ToString(format);
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.UpdateUnityEngineBounds(L, 1, val);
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
          objectTranslator.UpdateUnityEngineBounds(L, 1, val);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Bounds.ToString!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Contains(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      bool stackPos = val1.Contains(val2);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SqrDistance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      float stackPos = val1.SqrDistance(val2);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClosestPoint(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      Vector3 val3 = val1.ClosestPoint(val2);
      objectTranslator.PushUnityEngineVector3(L, val3);
      objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_center(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushUnityEngineVector3(L, val.center);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_size(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushUnityEngineVector3(L, val.size);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_extents(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushUnityEngineVector3(L, val.extents);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_min(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushUnityEngineVector3(L, val.min);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_max(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushUnityEngineVector3(L, val.max);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_center(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      val1.center = val2;
      objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_size(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      val1.size = val2;
      objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_extents(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      val1.extents = val2;
      objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_min(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      val1.min = val2;
      objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_max(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Bounds val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      val1.max = val2;
      objectTranslator.UpdateUnityEngineBounds(L, 1, val1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
