// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineImageConversionWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineImageConversionWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (ImageConversion);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineImageConversionWrap.__CreateInstance), 5, 1, 1);
    Utils.RegisterFunc(L, -4, "EncodeArrayToTGA", new lua_CSFunction(UnityEngineImageConversionWrap._m_EncodeArrayToTGA_xlua_st_));
    Utils.RegisterFunc(L, -4, "EncodeArrayToPNG", new lua_CSFunction(UnityEngineImageConversionWrap._m_EncodeArrayToPNG_xlua_st_));
    Utils.RegisterFunc(L, -4, "EncodeArrayToJPG", new lua_CSFunction(UnityEngineImageConversionWrap._m_EncodeArrayToJPG_xlua_st_));
    Utils.RegisterFunc(L, -4, "EncodeArrayToEXR", new lua_CSFunction(UnityEngineImageConversionWrap._m_EncodeArrayToEXR_xlua_st_));
    Utils.RegisterFunc(L, -2, "EnableLegacyPngGammaRuntimeLoadBehavior", new lua_CSFunction(UnityEngineImageConversionWrap._g_get_EnableLegacyPngGammaRuntimeLoadBehavior));
    Utils.RegisterFunc(L, -1, "EnableLegacyPngGammaRuntimeLoadBehavior", new lua_CSFunction(UnityEngineImageConversionWrap._s_set_EnableLegacyPngGammaRuntimeLoadBehavior));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.ImageConversion does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EncodeArrayToTGA_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 5 && objectTranslator.Assignable<Array>(L, 1) && objectTranslator.Assignable<GraphicsFormat>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Array array = (Array) objectTranslator.GetObject(L, 1, typeof (Array));
        GraphicsFormat v;
        objectTranslator.Get<GraphicsFormat>(L, 2, out v);
        uint num2 = XLua.LuaDLL.Lua.xlua_touint(L, 3);
        uint num3 = XLua.LuaDLL.Lua.xlua_touint(L, 4);
        uint num4 = XLua.LuaDLL.Lua.xlua_touint(L, 5);
        int format = (int) v;
        int width = (int) num2;
        int height = (int) num3;
        int rowBytes = (int) num4;
        byte[] tga = ImageConversion.EncodeArrayToTGA(array, (GraphicsFormat) format, (uint) width, (uint) height, (uint) rowBytes);
        XLua.LuaDLL.Lua.lua_pushstring(L, tga);
        return 1;
      }
      if (num1 == 4)
      {
        if (objectTranslator.Assignable<Array>(L, 1))
        {
          if (objectTranslator.Assignable<GraphicsFormat>(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                Array array = (Array) objectTranslator.GetObject(L, 1, typeof (Array));
                GraphicsFormat v;
                objectTranslator.Get<GraphicsFormat>(L, 2, out v);
                uint num5 = XLua.LuaDLL.Lua.xlua_touint(L, 3);
                uint num6 = XLua.LuaDLL.Lua.xlua_touint(L, 4);
                int format = (int) v;
                int width = (int) num5;
                int height = (int) num6;
                byte[] tga = ImageConversion.EncodeArrayToTGA(array, (GraphicsFormat) format, (uint) width, (uint) height);
                XLua.LuaDLL.Lua.lua_pushstring(L, tga);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.ImageConversion.EncodeArrayToTGA!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EncodeArrayToPNG_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 5 && objectTranslator.Assignable<Array>(L, 1) && objectTranslator.Assignable<GraphicsFormat>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Array array = (Array) objectTranslator.GetObject(L, 1, typeof (Array));
        GraphicsFormat v;
        objectTranslator.Get<GraphicsFormat>(L, 2, out v);
        uint num2 = XLua.LuaDLL.Lua.xlua_touint(L, 3);
        uint num3 = XLua.LuaDLL.Lua.xlua_touint(L, 4);
        uint num4 = XLua.LuaDLL.Lua.xlua_touint(L, 5);
        int format = (int) v;
        int width = (int) num2;
        int height = (int) num3;
        int rowBytes = (int) num4;
        byte[] png = ImageConversion.EncodeArrayToPNG(array, (GraphicsFormat) format, (uint) width, (uint) height, (uint) rowBytes);
        XLua.LuaDLL.Lua.lua_pushstring(L, png);
        return 1;
      }
      if (num1 == 4)
      {
        if (objectTranslator.Assignable<Array>(L, 1))
        {
          if (objectTranslator.Assignable<GraphicsFormat>(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                Array array = (Array) objectTranslator.GetObject(L, 1, typeof (Array));
                GraphicsFormat v;
                objectTranslator.Get<GraphicsFormat>(L, 2, out v);
                uint num5 = XLua.LuaDLL.Lua.xlua_touint(L, 3);
                uint num6 = XLua.LuaDLL.Lua.xlua_touint(L, 4);
                int format = (int) v;
                int width = (int) num5;
                int height = (int) num6;
                byte[] png = ImageConversion.EncodeArrayToPNG(array, (GraphicsFormat) format, (uint) width, (uint) height);
                XLua.LuaDLL.Lua.lua_pushstring(L, png);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.ImageConversion.EncodeArrayToPNG!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EncodeArrayToJPG_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 6 && objectTranslator.Assignable<Array>(L, 1) && objectTranslator.Assignable<GraphicsFormat>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        Array array = (Array) objectTranslator.GetObject(L, 1, typeof (Array));
        GraphicsFormat v;
        objectTranslator.Get<GraphicsFormat>(L, 2, out v);
        uint num2 = XLua.LuaDLL.Lua.xlua_touint(L, 3);
        uint num3 = XLua.LuaDLL.Lua.xlua_touint(L, 4);
        uint num4 = XLua.LuaDLL.Lua.xlua_touint(L, 5);
        int num5 = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
        int format = (int) v;
        int width = (int) num2;
        int height = (int) num3;
        int rowBytes = (int) num4;
        int quality = num5;
        byte[] jpg = ImageConversion.EncodeArrayToJPG(array, (GraphicsFormat) format, (uint) width, (uint) height, (uint) rowBytes, quality);
        XLua.LuaDLL.Lua.lua_pushstring(L, jpg);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<Array>(L, 1) && objectTranslator.Assignable<GraphicsFormat>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Array array = (Array) objectTranslator.GetObject(L, 1, typeof (Array));
        GraphicsFormat v;
        objectTranslator.Get<GraphicsFormat>(L, 2, out v);
        uint num6 = XLua.LuaDLL.Lua.xlua_touint(L, 3);
        uint num7 = XLua.LuaDLL.Lua.xlua_touint(L, 4);
        uint num8 = XLua.LuaDLL.Lua.xlua_touint(L, 5);
        int format = (int) v;
        int width = (int) num6;
        int height = (int) num7;
        int rowBytes = (int) num8;
        byte[] jpg = ImageConversion.EncodeArrayToJPG(array, (GraphicsFormat) format, (uint) width, (uint) height, (uint) rowBytes);
        XLua.LuaDLL.Lua.lua_pushstring(L, jpg);
        return 1;
      }
      if (num1 == 4)
      {
        if (objectTranslator.Assignable<Array>(L, 1))
        {
          if (objectTranslator.Assignable<GraphicsFormat>(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                Array array = (Array) objectTranslator.GetObject(L, 1, typeof (Array));
                GraphicsFormat v;
                objectTranslator.Get<GraphicsFormat>(L, 2, out v);
                uint num9 = XLua.LuaDLL.Lua.xlua_touint(L, 3);
                uint num10 = XLua.LuaDLL.Lua.xlua_touint(L, 4);
                int format = (int) v;
                int width = (int) num9;
                int height = (int) num10;
                byte[] jpg = ImageConversion.EncodeArrayToJPG(array, (GraphicsFormat) format, (uint) width, (uint) height);
                XLua.LuaDLL.Lua.lua_pushstring(L, jpg);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.ImageConversion.EncodeArrayToJPG!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EncodeArrayToEXR_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 6 && objectTranslator.Assignable<Array>(L, 1) && objectTranslator.Assignable<GraphicsFormat>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<Texture2D.EXRFlags>(L, 6))
      {
        Array array = (Array) objectTranslator.GetObject(L, 1, typeof (Array));
        GraphicsFormat v1;
        objectTranslator.Get<GraphicsFormat>(L, 2, out v1);
        uint num2 = XLua.LuaDLL.Lua.xlua_touint(L, 3);
        uint num3 = XLua.LuaDLL.Lua.xlua_touint(L, 4);
        uint num4 = XLua.LuaDLL.Lua.xlua_touint(L, 5);
        Texture2D.EXRFlags v2;
        objectTranslator.Get<Texture2D.EXRFlags>(L, 6, out v2);
        int format = (int) v1;
        int width = (int) num2;
        int height = (int) num3;
        int rowBytes = (int) num4;
        int flags = (int) v2;
        byte[] exr = ImageConversion.EncodeArrayToEXR(array, (GraphicsFormat) format, (uint) width, (uint) height, (uint) rowBytes, (Texture2D.EXRFlags) flags);
        XLua.LuaDLL.Lua.lua_pushstring(L, exr);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<Array>(L, 1) && objectTranslator.Assignable<GraphicsFormat>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Array array = (Array) objectTranslator.GetObject(L, 1, typeof (Array));
        GraphicsFormat v;
        objectTranslator.Get<GraphicsFormat>(L, 2, out v);
        uint num5 = XLua.LuaDLL.Lua.xlua_touint(L, 3);
        uint num6 = XLua.LuaDLL.Lua.xlua_touint(L, 4);
        uint num7 = XLua.LuaDLL.Lua.xlua_touint(L, 5);
        int format = (int) v;
        int width = (int) num5;
        int height = (int) num6;
        int rowBytes = (int) num7;
        byte[] exr = ImageConversion.EncodeArrayToEXR(array, (GraphicsFormat) format, (uint) width, (uint) height, (uint) rowBytes);
        XLua.LuaDLL.Lua.lua_pushstring(L, exr);
        return 1;
      }
      if (num1 == 4)
      {
        if (objectTranslator.Assignable<Array>(L, 1))
        {
          if (objectTranslator.Assignable<GraphicsFormat>(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                Array array = (Array) objectTranslator.GetObject(L, 1, typeof (Array));
                GraphicsFormat v;
                objectTranslator.Get<GraphicsFormat>(L, 2, out v);
                uint num8 = XLua.LuaDLL.Lua.xlua_touint(L, 3);
                uint num9 = XLua.LuaDLL.Lua.xlua_touint(L, 4);
                int format = (int) v;
                int width = (int) num8;
                int height = (int) num9;
                byte[] exr = ImageConversion.EncodeArrayToEXR(array, (GraphicsFormat) format, (uint) width, (uint) height);
                XLua.LuaDLL.Lua.lua_pushstring(L, exr);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.ImageConversion.EncodeArrayToEXR!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnableLegacyPngGammaRuntimeLoadBehavior(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, ImageConversion.EnableLegacyPngGammaRuntimeLoadBehavior);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EnableLegacyPngGammaRuntimeLoadBehavior(IntPtr L)
  {
    try
    {
      ImageConversion.EnableLegacyPngGammaRuntimeLoadBehavior = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
