// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineRectWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineRectWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Rect);
    Utils.BeginObjectRegister(type, L, translator, 1, 6, 13, 13);
    Utils.RegisterFunc(L, -4, "__eq", new lua_CSFunction(UnityEngineRectWrap.__EqMeta));
    Utils.RegisterFunc(L, -3, "Set", new lua_CSFunction(UnityEngineRectWrap._m_Set));
    Utils.RegisterFunc(L, -3, "Contains", new lua_CSFunction(UnityEngineRectWrap._m_Contains));
    Utils.RegisterFunc(L, -3, "Overlaps", new lua_CSFunction(UnityEngineRectWrap._m_Overlaps));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(UnityEngineRectWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(UnityEngineRectWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(UnityEngineRectWrap._m_ToString));
    Utils.RegisterFunc(L, -2, "x", new lua_CSFunction(UnityEngineRectWrap._g_get_x));
    Utils.RegisterFunc(L, -2, "y", new lua_CSFunction(UnityEngineRectWrap._g_get_y));
    Utils.RegisterFunc(L, -2, "position", new lua_CSFunction(UnityEngineRectWrap._g_get_position));
    Utils.RegisterFunc(L, -2, "center", new lua_CSFunction(UnityEngineRectWrap._g_get_center));
    Utils.RegisterFunc(L, -2, "min", new lua_CSFunction(UnityEngineRectWrap._g_get_min));
    Utils.RegisterFunc(L, -2, "max", new lua_CSFunction(UnityEngineRectWrap._g_get_max));
    Utils.RegisterFunc(L, -2, "width", new lua_CSFunction(UnityEngineRectWrap._g_get_width));
    Utils.RegisterFunc(L, -2, "height", new lua_CSFunction(UnityEngineRectWrap._g_get_height));
    Utils.RegisterFunc(L, -2, "size", new lua_CSFunction(UnityEngineRectWrap._g_get_size));
    Utils.RegisterFunc(L, -2, "xMin", new lua_CSFunction(UnityEngineRectWrap._g_get_xMin));
    Utils.RegisterFunc(L, -2, "yMin", new lua_CSFunction(UnityEngineRectWrap._g_get_yMin));
    Utils.RegisterFunc(L, -2, "xMax", new lua_CSFunction(UnityEngineRectWrap._g_get_xMax));
    Utils.RegisterFunc(L, -2, "yMax", new lua_CSFunction(UnityEngineRectWrap._g_get_yMax));
    Utils.RegisterFunc(L, -1, "x", new lua_CSFunction(UnityEngineRectWrap._s_set_x));
    Utils.RegisterFunc(L, -1, "y", new lua_CSFunction(UnityEngineRectWrap._s_set_y));
    Utils.RegisterFunc(L, -1, "position", new lua_CSFunction(UnityEngineRectWrap._s_set_position));
    Utils.RegisterFunc(L, -1, "center", new lua_CSFunction(UnityEngineRectWrap._s_set_center));
    Utils.RegisterFunc(L, -1, "min", new lua_CSFunction(UnityEngineRectWrap._s_set_min));
    Utils.RegisterFunc(L, -1, "max", new lua_CSFunction(UnityEngineRectWrap._s_set_max));
    Utils.RegisterFunc(L, -1, "width", new lua_CSFunction(UnityEngineRectWrap._s_set_width));
    Utils.RegisterFunc(L, -1, "height", new lua_CSFunction(UnityEngineRectWrap._s_set_height));
    Utils.RegisterFunc(L, -1, "size", new lua_CSFunction(UnityEngineRectWrap._s_set_size));
    Utils.RegisterFunc(L, -1, "xMin", new lua_CSFunction(UnityEngineRectWrap._s_set_xMin));
    Utils.RegisterFunc(L, -1, "yMin", new lua_CSFunction(UnityEngineRectWrap._s_set_yMin));
    Utils.RegisterFunc(L, -1, "xMax", new lua_CSFunction(UnityEngineRectWrap._s_set_xMax));
    Utils.RegisterFunc(L, -1, "yMax", new lua_CSFunction(UnityEngineRectWrap._s_set_yMax));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineRectWrap.__CreateInstance), 4, 1, 0);
    Utils.RegisterFunc(L, -4, "MinMaxRect", new lua_CSFunction(UnityEngineRectWrap._m_MinMaxRect_xlua_st_));
    Utils.RegisterFunc(L, -4, "NormalizedToPoint", new lua_CSFunction(UnityEngineRectWrap._m_NormalizedToPoint_xlua_st_));
    Utils.RegisterFunc(L, -4, "PointToNormalized", new lua_CSFunction(UnityEngineRectWrap._m_PointToNormalized_xlua_st_));
    Utils.RegisterFunc(L, -2, "zero", new lua_CSFunction(UnityEngineRectWrap._g_get_zero));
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
        Rect o = new Rect((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3))
      {
        Vector2 val1;
        objectTranslator.Get(L, 2, out val1);
        Vector2 val2;
        objectTranslator.Get(L, 3, out val2);
        Rect o = new Rect(val1, val2);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2 && objectTranslator.Assignable<Rect>(L, 2))
      {
        Rect v;
        objectTranslator.Get<Rect>(L, 2, out v);
        Rect o = new Rect(v);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        objectTranslator.Push(L, (object) new Rect());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Rect constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __EqMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Rect>(L, 1))
      {
        if (objectTranslator.Assignable<Rect>(L, 2))
        {
          Rect v1;
          objectTranslator.Get<Rect>(L, 1, out v1);
          Rect v2;
          objectTranslator.Get<Rect>(L, 2, out v2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, v1 == v2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of == operator, need UnityEngine.Rect!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MinMaxRect_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      double xmin = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      double ymin = (double) num1;
      double xmax = (double) num2;
      double ymax = (double) num3;
      Rect rect = Rect.MinMaxRect((float) xmin, (float) ymin, (float) xmax, (float) ymax);
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) rect;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Set(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      float x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float width = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float height = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      v.Set(x, y, width, height);
      objectTranslator.Update(L, 1, (object) v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Contains(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Vector2>(L, 2))
      {
        Vector2 val;
        objectTranslator.Get(L, 2, out val);
        bool stackPos = v.Contains(val);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        objectTranslator.Update(L, 1, (object) v);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        bool stackPos = v.Contains(val);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        objectTranslator.Update(L, 1, (object) v);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Vector3 val;
            objectTranslator.Get(L, 2, out val);
            bool allowInverse = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            bool stackPos = v.Contains(val, allowInverse);
            XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
            objectTranslator.Update(L, 1, (object) v);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Rect.Contains!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Overlaps(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect v1;
      objectTranslator.Get<Rect>(L, 1, out v1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Rect>(L, 2))
      {
        Rect v2;
        objectTranslator.Get<Rect>(L, 2, out v2);
        bool stackPos = v1.Overlaps(v2);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        objectTranslator.Update(L, 1, (object) v1);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Rect>(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Rect v3;
            objectTranslator.Get<Rect>(L, 2, out v3);
            bool allowInverse = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            bool stackPos = v1.Overlaps(v3, allowInverse);
            XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
            objectTranslator.Update(L, 1, (object) v1);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Rect.Overlaps!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_NormalizedToPoint_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      Vector2 point = Rect.NormalizedToPoint(v, val);
      objectTranslator.PushUnityEngineVector2(L, point);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PointToNormalized_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      Vector2 normalized = Rect.PointToNormalized(v, val);
      objectTranslator.PushUnityEngineVector2(L, normalized);
      return 1;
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
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      int hashCode = v.GetHashCode();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hashCode);
      objectTranslator.Update(L, 1, (object) v);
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
      Rect v1;
      objectTranslator.Get<Rect>(L, 1, out v1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object obj = objectTranslator.GetObject(L, 2, typeof (object));
        bool stackPos = v1.Equals(obj);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        objectTranslator.Update(L, 1, (object) v1);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Rect>(L, 2))
        {
          Rect v2;
          objectTranslator.Get<Rect>(L, 2, out v2);
          bool stackPos = v1.Equals(v2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          objectTranslator.Update(L, 1, (object) v1);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Rect.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToString(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1)
      {
        string str = v.ToString();
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.Update(L, 1, (object) v);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string format = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string str = v.ToString(format);
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.Update(L, 1, (object) v);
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
          string str = v.ToString(format, formatProvider);
          XLua.LuaDLL.Lua.lua_pushstring(L, str);
          objectTranslator.Update(L, 1, (object) v);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Rect.ToString!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_zero(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Rect.zero);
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
      Rect v;
      ObjectTranslatorPool.Instance.Find(L).Get<Rect>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) v.x);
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
      Rect v;
      ObjectTranslatorPool.Instance.Find(L).Get<Rect>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) v.y);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_position(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      objectTranslator.PushUnityEngineVector2(L, v.position);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_center(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      objectTranslator.PushUnityEngineVector2(L, v.center);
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
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      objectTranslator.PushUnityEngineVector2(L, v.min);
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
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      objectTranslator.PushUnityEngineVector2(L, v.max);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_width(IntPtr L)
  {
    try
    {
      Rect v;
      ObjectTranslatorPool.Instance.Find(L).Get<Rect>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) v.width);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_height(IntPtr L)
  {
    try
    {
      Rect v;
      ObjectTranslatorPool.Instance.Find(L).Get<Rect>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) v.height);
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
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      objectTranslator.PushUnityEngineVector2(L, v.size);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_xMin(IntPtr L)
  {
    try
    {
      Rect v;
      ObjectTranslatorPool.Instance.Find(L).Get<Rect>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) v.xMin);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_yMin(IntPtr L)
  {
    try
    {
      Rect v;
      ObjectTranslatorPool.Instance.Find(L).Get<Rect>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) v.yMin);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_xMax(IntPtr L)
  {
    try
    {
      Rect v;
      ObjectTranslatorPool.Instance.Find(L).Get<Rect>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) v.xMax);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_yMax(IntPtr L)
  {
    try
    {
      Rect v;
      ObjectTranslatorPool.Instance.Find(L).Get<Rect>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) v.yMax);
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
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      v.x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.Update(L, 1, (object) v);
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
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      v.y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_position(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      v.position = val;
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_center(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      v.center = val;
      objectTranslator.Update(L, 1, (object) v);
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
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      v.min = val;
      objectTranslator.Update(L, 1, (object) v);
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
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      v.max = val;
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_width(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      v.width = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_height(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      v.height = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.Update(L, 1, (object) v);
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
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      v.size = val;
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_xMin(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      v.xMin = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_yMin(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      v.yMin = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_xMax(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      v.xMax = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_yMax(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect v;
      objectTranslator.Get<Rect>(L, 1, out v);
      v.yMax = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
