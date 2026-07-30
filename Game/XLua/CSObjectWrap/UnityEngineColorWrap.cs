// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineColorWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineColorWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Color);
    Utils.BeginObjectRegister(type, L, translator, 5, 3, 8, 4);
    Utils.RegisterFunc(L, -4, "__add", new lua_CSFunction(UnityEngineColorWrap.__AddMeta));
    Utils.RegisterFunc(L, -4, "__sub", new lua_CSFunction(UnityEngineColorWrap.__SubMeta));
    Utils.RegisterFunc(L, -4, "__mul", new lua_CSFunction(UnityEngineColorWrap.__MulMeta));
    Utils.RegisterFunc(L, -4, "__div", new lua_CSFunction(UnityEngineColorWrap.__DivMeta));
    Utils.RegisterFunc(L, -4, "__eq", new lua_CSFunction(UnityEngineColorWrap.__EqMeta));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(UnityEngineColorWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(UnityEngineColorWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(UnityEngineColorWrap._m_Equals));
    Utils.RegisterFunc(L, -2, "grayscale", new lua_CSFunction(UnityEngineColorWrap._g_get_grayscale));
    Utils.RegisterFunc(L, -2, "linear", new lua_CSFunction(UnityEngineColorWrap._g_get_linear));
    Utils.RegisterFunc(L, -2, "gamma", new lua_CSFunction(UnityEngineColorWrap._g_get_gamma));
    Utils.RegisterFunc(L, -2, "maxColorComponent", new lua_CSFunction(UnityEngineColorWrap._g_get_maxColorComponent));
    Utils.RegisterFunc(L, -2, "r", new lua_CSFunction(UnityEngineColorWrap._g_get_r));
    Utils.RegisterFunc(L, -2, "g", new lua_CSFunction(UnityEngineColorWrap._g_get_g));
    Utils.RegisterFunc(L, -2, "b", new lua_CSFunction(UnityEngineColorWrap._g_get_b));
    Utils.RegisterFunc(L, -2, "a", new lua_CSFunction(UnityEngineColorWrap._g_get_a));
    Utils.RegisterFunc(L, -1, "r", new lua_CSFunction(UnityEngineColorWrap._s_set_r));
    Utils.RegisterFunc(L, -1, "g", new lua_CSFunction(UnityEngineColorWrap._s_set_g));
    Utils.RegisterFunc(L, -1, "b", new lua_CSFunction(UnityEngineColorWrap._s_set_b));
    Utils.RegisterFunc(L, -1, "a", new lua_CSFunction(UnityEngineColorWrap._s_set_a));
    Utils.EndObjectRegister(type, L, translator, new lua_CSFunction(UnityEngineColorWrap.__CSIndexer), new lua_CSFunction(UnityEngineColorWrap.__NewIndexer), (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineColorWrap.__CreateInstance), 5, 11, 0);
    Utils.RegisterFunc(L, -4, "Lerp", new lua_CSFunction(UnityEngineColorWrap._m_Lerp_xlua_st_));
    Utils.RegisterFunc(L, -4, "LerpUnclamped", new lua_CSFunction(UnityEngineColorWrap._m_LerpUnclamped_xlua_st_));
    Utils.RegisterFunc(L, -4, "RGBToHSV", new lua_CSFunction(UnityEngineColorWrap._m_RGBToHSV_xlua_st_));
    Utils.RegisterFunc(L, -4, "HSVToRGB", new lua_CSFunction(UnityEngineColorWrap._m_HSVToRGB_xlua_st_));
    Utils.RegisterFunc(L, -2, "red", new lua_CSFunction(UnityEngineColorWrap._g_get_red));
    Utils.RegisterFunc(L, -2, "green", new lua_CSFunction(UnityEngineColorWrap._g_get_green));
    Utils.RegisterFunc(L, -2, "blue", new lua_CSFunction(UnityEngineColorWrap._g_get_blue));
    Utils.RegisterFunc(L, -2, "white", new lua_CSFunction(UnityEngineColorWrap._g_get_white));
    Utils.RegisterFunc(L, -2, "black", new lua_CSFunction(UnityEngineColorWrap._g_get_black));
    Utils.RegisterFunc(L, -2, "yellow", new lua_CSFunction(UnityEngineColorWrap._g_get_yellow));
    Utils.RegisterFunc(L, -2, "cyan", new lua_CSFunction(UnityEngineColorWrap._g_get_cyan));
    Utils.RegisterFunc(L, -2, "magenta", new lua_CSFunction(UnityEngineColorWrap._g_get_magenta));
    Utils.RegisterFunc(L, -2, "gray", new lua_CSFunction(UnityEngineColorWrap._g_get_gray));
    Utils.RegisterFunc(L, -2, "grey", new lua_CSFunction(UnityEngineColorWrap._g_get_grey));
    Utils.RegisterFunc(L, -2, "clear", new lua_CSFunction(UnityEngineColorWrap._g_get_clear));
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
        Color val = new Color((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5));
        objectTranslator.PushUnityEngineColor(L, val);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Color val = new Color((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4));
        objectTranslator.PushUnityEngineColor(L, val);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        objectTranslator.PushUnityEngineColor(L, new Color());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Color constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int __CSIndexer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Color>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          Color val;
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
      if (objectTranslator.Assignable<Color>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Color val;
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
      if (objectTranslator.Assignable<Color>(L, 1))
      {
        if (objectTranslator.Assignable<Color>(L, 2))
        {
          Color val1;
          objectTranslator.Get(L, 1, out val1);
          Color val2;
          objectTranslator.Get(L, 2, out val2);
          objectTranslator.PushUnityEngineColor(L, val1 + val2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of + operator, need UnityEngine.Color!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __SubMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Color>(L, 1))
      {
        if (objectTranslator.Assignable<Color>(L, 2))
        {
          Color val1;
          objectTranslator.Get(L, 1, out val1);
          Color val2;
          objectTranslator.Get(L, 2, out val2);
          objectTranslator.PushUnityEngineColor(L, val1 - val2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of - operator, need UnityEngine.Color!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __MulMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Color>(L, 1) && objectTranslator.Assignable<Color>(L, 2))
      {
        Color val1;
        objectTranslator.Get(L, 1, out val1);
        Color val2;
        objectTranslator.Get(L, 2, out val2);
        objectTranslator.PushUnityEngineColor(L, val1 * val2);
        return 1;
      }
      if (objectTranslator.Assignable<Color>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        Color val;
        objectTranslator.Get(L, 1, out val);
        float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        objectTranslator.PushUnityEngineColor(L, val * num);
        return 1;
      }
      if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        if (objectTranslator.Assignable<Color>(L, 2))
        {
          float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
          Color val;
          objectTranslator.Get(L, 2, out val);
          objectTranslator.PushUnityEngineColor(L, num * val);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of * operator, need UnityEngine.Color!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __DivMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Color>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          Color val;
          objectTranslator.Get(L, 1, out val);
          float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
          objectTranslator.PushUnityEngineColor(L, val / num);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of / operator, need UnityEngine.Color!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __EqMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Color>(L, 1))
      {
        if (objectTranslator.Assignable<Color>(L, 2))
        {
          Color val1;
          objectTranslator.Get(L, 1, out val1);
          Color val2;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of == operator, need UnityEngine.Color!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToString(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Color val;
      objectTranslator.Get(L, 1, out val);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1)
      {
        string str = val.ToString();
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.UpdateUnityEngineColor(L, 1, val);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string format = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string str = val.ToString(format);
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.UpdateUnityEngineColor(L, 1, val);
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
          objectTranslator.UpdateUnityEngineColor(L, 1, val);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Color.ToString!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Color val;
      objectTranslator.Get(L, 1, out val);
      int hashCode = val.GetHashCode();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hashCode);
      objectTranslator.UpdateUnityEngineColor(L, 1, val);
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
      Color val1;
      objectTranslator.Get(L, 1, out val1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object obj = objectTranslator.GetObject(L, 2, typeof (object));
        bool stackPos = val1.Equals(obj);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        objectTranslator.UpdateUnityEngineColor(L, 1, val1);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Color>(L, 2))
        {
          Color val2;
          objectTranslator.Get(L, 2, out val2);
          bool stackPos = val1.Equals(val2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          objectTranslator.UpdateUnityEngineColor(L, 1, val1);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Color.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Lerp_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Color val1;
      objectTranslator.Get(L, 1, out val1);
      Color val2;
      objectTranslator.Get(L, 2, out val2);
      float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Color val3 = Color.Lerp(val1, val2, t);
      objectTranslator.PushUnityEngineColor(L, val3);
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
      Color val1;
      objectTranslator.Get(L, 1, out val1);
      Color val2;
      objectTranslator.Get(L, 2, out val2);
      float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Color val3 = Color.LerpUnclamped(val1, val2, t);
      objectTranslator.PushUnityEngineColor(L, val3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RGBToHSV_xlua_st_(IntPtr L)
  {
    try
    {
      Color val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      float H;
      float S;
      float V;
      Color.RGBToHSV(val, out H, out S, out V);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) H);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) S);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) V);
      return 3;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HSVToRGB_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        double H = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        double S = (double) num2;
        double V = (double) num3;
        Color rgb = Color.HSVToRGB((float) H, (float) S, (float) V);
        objectTranslator.PushUnityEngineColor(L, rgb);
        return 1;
      }
      if (num1 == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                double H = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
                float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
                float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
                double S = (double) num4;
                double V = (double) num5;
                int num6 = flag ? 1 : 0;
                Color rgb = Color.HSVToRGB((float) H, (float) S, (float) V, num6 != 0);
                objectTranslator.PushUnityEngineColor(L, rgb);
                return 1;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Color.HSVToRGB!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_red(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineColor(L, Color.red);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_green(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineColor(L, Color.green);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_blue(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineColor(L, Color.blue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_white(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineColor(L, Color.white);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_black(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineColor(L, Color.black);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_yellow(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineColor(L, Color.yellow);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_cyan(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineColor(L, Color.cyan);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_magenta(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineColor(L, Color.magenta);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_gray(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineColor(L, Color.gray);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_grey(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineColor(L, Color.grey);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_clear(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineColor(L, Color.clear);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_grayscale(IntPtr L)
  {
    try
    {
      Color val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.grayscale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_linear(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Color val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushUnityEngineColor(L, val.linear);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_gamma(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Color val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushUnityEngineColor(L, val.gamma);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_maxColorComponent(IntPtr L)
  {
    try
    {
      Color val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.maxColorComponent);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_r(IntPtr L)
  {
    try
    {
      Color val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.r);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_g(IntPtr L)
  {
    try
    {
      Color val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.g);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_b(IntPtr L)
  {
    try
    {
      Color val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.b);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_a(IntPtr L)
  {
    try
    {
      Color val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.a);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_r(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Color val;
      objectTranslator.Get(L, 1, out val);
      val.r = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateUnityEngineColor(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_g(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Color val;
      objectTranslator.Get(L, 1, out val);
      val.g = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateUnityEngineColor(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_b(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Color val;
      objectTranslator.Get(L, 1, out val);
      val.b = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateUnityEngineColor(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_a(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Color val;
      objectTranslator.Get(L, 1, out val);
      val.a = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateUnityEngineColor(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
