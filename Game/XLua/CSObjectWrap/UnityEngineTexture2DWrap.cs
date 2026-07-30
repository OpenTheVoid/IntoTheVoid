// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineTexture2DWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineTexture2DWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Texture2D);
    Utils.BeginObjectRegister(type, L, translator, 0, 23, 12, 3);
    Utils.RegisterFunc(L, -3, "Compress", new lua_CSFunction(UnityEngineTexture2DWrap._m_Compress));
    Utils.RegisterFunc(L, -3, "ClearRequestedMipmapLevel", new lua_CSFunction(UnityEngineTexture2DWrap._m_ClearRequestedMipmapLevel));
    Utils.RegisterFunc(L, -3, "IsRequestedMipmapLevelLoaded", new lua_CSFunction(UnityEngineTexture2DWrap._m_IsRequestedMipmapLevelLoaded));
    Utils.RegisterFunc(L, -3, "ClearMinimumMipmapLevel", new lua_CSFunction(UnityEngineTexture2DWrap._m_ClearMinimumMipmapLevel));
    Utils.RegisterFunc(L, -3, "UpdateExternalTexture", new lua_CSFunction(UnityEngineTexture2DWrap._m_UpdateExternalTexture));
    Utils.RegisterFunc(L, -3, "GetRawTextureData", new lua_CSFunction(UnityEngineTexture2DWrap._m_GetRawTextureData));
    Utils.RegisterFunc(L, -3, "GetPixels", new lua_CSFunction(UnityEngineTexture2DWrap._m_GetPixels));
    Utils.RegisterFunc(L, -3, "GetPixels32", new lua_CSFunction(UnityEngineTexture2DWrap._m_GetPixels32));
    Utils.RegisterFunc(L, -3, "PackTextures", new lua_CSFunction(UnityEngineTexture2DWrap._m_PackTextures));
    Utils.RegisterFunc(L, -3, "SetPixel", new lua_CSFunction(UnityEngineTexture2DWrap._m_SetPixel));
    Utils.RegisterFunc(L, -3, "SetPixels", new lua_CSFunction(UnityEngineTexture2DWrap._m_SetPixels));
    Utils.RegisterFunc(L, -3, "GetPixel", new lua_CSFunction(UnityEngineTexture2DWrap._m_GetPixel));
    Utils.RegisterFunc(L, -3, "GetPixelBilinear", new lua_CSFunction(UnityEngineTexture2DWrap._m_GetPixelBilinear));
    Utils.RegisterFunc(L, -3, "LoadRawTextureData", new lua_CSFunction(UnityEngineTexture2DWrap._m_LoadRawTextureData));
    Utils.RegisterFunc(L, -3, "Apply", new lua_CSFunction(UnityEngineTexture2DWrap._m_Apply));
    Utils.RegisterFunc(L, -3, "Reinitialize", new lua_CSFunction(UnityEngineTexture2DWrap._m_Reinitialize));
    Utils.RegisterFunc(L, -3, "ReadPixels", new lua_CSFunction(UnityEngineTexture2DWrap._m_ReadPixels));
    Utils.RegisterFunc(L, -3, "SetPixels32", new lua_CSFunction(UnityEngineTexture2DWrap._m_SetPixels32));
    Utils.RegisterFunc(L, -3, "EncodeToTGA", new lua_CSFunction(UnityEngineTexture2DWrap._m_EncodeToTGA));
    Utils.RegisterFunc(L, -3, "EncodeToPNG", new lua_CSFunction(UnityEngineTexture2DWrap._m_EncodeToPNG));
    Utils.RegisterFunc(L, -3, "EncodeToJPG", new lua_CSFunction(UnityEngineTexture2DWrap._m_EncodeToJPG));
    Utils.RegisterFunc(L, -3, "EncodeToEXR", new lua_CSFunction(UnityEngineTexture2DWrap._m_EncodeToEXR));
    Utils.RegisterFunc(L, -3, "LoadImage", new lua_CSFunction(UnityEngineTexture2DWrap._m_LoadImage));
    Utils.RegisterFunc(L, -2, "format", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_format));
    Utils.RegisterFunc(L, -2, "ignoreMipmapLimit", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_ignoreMipmapLimit));
    Utils.RegisterFunc(L, -2, "isReadable", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_isReadable));
    Utils.RegisterFunc(L, -2, "vtOnly", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_vtOnly));
    Utils.RegisterFunc(L, -2, "streamingMipmaps", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_streamingMipmaps));
    Utils.RegisterFunc(L, -2, "streamingMipmapsPriority", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_streamingMipmapsPriority));
    Utils.RegisterFunc(L, -2, "requestedMipmapLevel", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_requestedMipmapLevel));
    Utils.RegisterFunc(L, -2, "minimumMipmapLevel", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_minimumMipmapLevel));
    Utils.RegisterFunc(L, -2, "calculatedMipmapLevel", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_calculatedMipmapLevel));
    Utils.RegisterFunc(L, -2, "desiredMipmapLevel", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_desiredMipmapLevel));
    Utils.RegisterFunc(L, -2, "loadingMipmapLevel", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_loadingMipmapLevel));
    Utils.RegisterFunc(L, -2, "loadedMipmapLevel", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_loadedMipmapLevel));
    Utils.RegisterFunc(L, -1, "ignoreMipmapLimit", new lua_CSFunction(UnityEngineTexture2DWrap._s_set_ignoreMipmapLimit));
    Utils.RegisterFunc(L, -1, "requestedMipmapLevel", new lua_CSFunction(UnityEngineTexture2DWrap._s_set_requestedMipmapLevel));
    Utils.RegisterFunc(L, -1, "minimumMipmapLevel", new lua_CSFunction(UnityEngineTexture2DWrap._s_set_minimumMipmapLevel));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineTexture2DWrap.__CreateInstance), 3, 6, 0);
    Utils.RegisterFunc(L, -4, "CreateExternalTexture", new lua_CSFunction(UnityEngineTexture2DWrap._m_CreateExternalTexture_xlua_st_));
    Utils.RegisterFunc(L, -4, "GenerateAtlas", new lua_CSFunction(UnityEngineTexture2DWrap._m_GenerateAtlas_xlua_st_));
    Utils.RegisterFunc(L, -2, "whiteTexture", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_whiteTexture));
    Utils.RegisterFunc(L, -2, "blackTexture", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_blackTexture));
    Utils.RegisterFunc(L, -2, "redTexture", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_redTexture));
    Utils.RegisterFunc(L, -2, "grayTexture", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_grayTexture));
    Utils.RegisterFunc(L, -2, "linearGrayTexture", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_linearGrayTexture));
    Utils.RegisterFunc(L, -2, "normalTexture", new lua_CSFunction(UnityEngineTexture2DWrap._g_get_normalTexture));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<DefaultFormat>(L, 4) && objectTranslator.Assignable<TextureCreationFlags>(L, 5))
      {
        int width = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        DefaultFormat v1;
        objectTranslator.Get<DefaultFormat>(L, 4, out v1);
        TextureCreationFlags v2;
        objectTranslator.Get<TextureCreationFlags>(L, 5, out v2);
        int height = num;
        int format = (int) v1;
        int flags = (int) v2;
        Texture2D o = new Texture2D(width, height, (DefaultFormat) format, (TextureCreationFlags) flags);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<GraphicsFormat>(L, 4) && objectTranslator.Assignable<TextureCreationFlags>(L, 5))
      {
        int width = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        GraphicsFormat v3;
        objectTranslator.Get<GraphicsFormat>(L, 4, out v3);
        TextureCreationFlags v4;
        objectTranslator.Get<TextureCreationFlags>(L, 5, out v4);
        int height = num;
        int format = (int) v3;
        int flags = (int) v4;
        Texture2D o = new Texture2D(width, height, (GraphicsFormat) format, (TextureCreationFlags) flags);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<GraphicsFormat>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<TextureCreationFlags>(L, 6))
      {
        int width = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        GraphicsFormat v5;
        objectTranslator.Get<GraphicsFormat>(L, 4, out v5);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        TextureCreationFlags v6;
        objectTranslator.Get<TextureCreationFlags>(L, 6, out v6);
        int height = num1;
        int format = (int) v5;
        int mipCount = num2;
        int flags = (int) v6;
        Texture2D o = new Texture2D(width, height, (GraphicsFormat) format, mipCount, (TextureCreationFlags) flags);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<TextureFormat>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        int width = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        TextureFormat v;
        objectTranslator.Get<TextureFormat>(L, 4, out v);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        int height = num3;
        int num5 = (int) v;
        int mipCount = num4;
        int num6 = flag ? 1 : 0;
        Texture2D o = new Texture2D(width, height, (TextureFormat) num5, mipCount, num6 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<TextureFormat>(L, 4) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        int width = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num7 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        TextureFormat v;
        objectTranslator.Get<TextureFormat>(L, 4, out v);
        bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
        bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        int height = num7;
        int num8 = (int) v;
        int num9 = flag1 ? 1 : 0;
        int num10 = flag2 ? 1 : 0;
        Texture2D o = new Texture2D(width, height, (TextureFormat) num8, num9 != 0, num10 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<TextureFormat>(L, 4) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        int width = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num11 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        TextureFormat v;
        objectTranslator.Get<TextureFormat>(L, 4, out v);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
        int height = num11;
        int num12 = (int) v;
        int num13 = flag ? 1 : 0;
        Texture2D o = new Texture2D(width, height, (TextureFormat) num12, num13 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Texture2D o = new Texture2D(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), XLua.LuaDLL.Lua.xlua_tointeger(L, 3));
            objectTranslator.Push(L, (object) o);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Compress(IntPtr L)
  {
    try
    {
      ((Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Compress(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearRequestedMipmapLevel(IntPtr L)
  {
    try
    {
      ((Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearRequestedMipmapLevel();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsRequestedMipmapLevelLoaded(IntPtr L)
  {
    try
    {
      bool stackPos = ((Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsRequestedMipmapLevelLoaded();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearMinimumMipmapLevel(IntPtr L)
  {
    try
    {
      ((Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearMinimumMipmapLevel();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdateExternalTexture(IntPtr L)
  {
    try
    {
      ((Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateExternalTexture(XLua.LuaDLL.Lua.lua_touserdata(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRawTextureData(IntPtr L)
  {
    try
    {
      byte[] rawTextureData = ((Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetRawTextureData();
      XLua.LuaDLL.Lua.lua_pushstring(L, rawTextureData);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPixels(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Texture2D csObj = (Texture2D) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1)
      {
        Color[] pixels = csObj.GetPixels();
        objectTranslator.Push(L, (object) pixels);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int miplevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Color[] pixels = csObj.GetPixels(miplevel);
        objectTranslator.Push(L, (object) pixels);
        return 1;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        int x = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int y = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int blockWidth = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int blockHeight = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        Color[] pixels = csObj.GetPixels(x, y, blockWidth, blockHeight);
        objectTranslator.Push(L, (object) pixels);
        return 1;
      }
      if (num == 6)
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
                  int x = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
                  int y = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
                  int blockWidth = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                  int blockHeight = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
                  int miplevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
                  Color[] pixels = csObj.GetPixels(x, y, blockWidth, blockHeight, miplevel);
                  objectTranslator.Push(L, (object) pixels);
                  return 1;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.GetPixels!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPixels32(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Texture2D csObj = (Texture2D) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          Color32[] pixels32_1 = csObj.GetPixels32();
          objectTranslator.Push(L, (object) pixels32_1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            int miplevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
            Color32[] pixels32_2 = csObj.GetPixels32(miplevel);
            objectTranslator.Push(L, (object) pixels32_2);
            return 1;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.GetPixels32!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PackTextures(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Texture2D csObj = (Texture2D) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<Texture2D[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Texture2D[] textures = (Texture2D[]) objectTranslator.GetObject(L, 2, typeof (Texture2D[]));
        int padding = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        Rect[] o = csObj.PackTextures(textures, padding);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && objectTranslator.Assignable<Texture2D[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Texture2D[] textures = (Texture2D[]) objectTranslator.GetObject(L, 2, typeof (Texture2D[]));
        int padding = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int maximumAtlasSize = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        Rect[] o = csObj.PackTextures(textures, padding, maximumAtlasSize);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5)
      {
        if (objectTranslator.Assignable<Texture2D[]>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                Texture2D[] textures = (Texture2D[]) objectTranslator.GetObject(L, 2, typeof (Texture2D[]));
                int padding = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
                int maximumAtlasSize = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                bool makeNoLongerReadable = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
                Rect[] o = csObj.PackTextures(textures, padding, maximumAtlasSize, makeNoLongerReadable);
                objectTranslator.Push(L, (object) o);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.PackTextures!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CreateExternalTexture_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int width = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      int height = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      TextureFormat v;
      objectTranslator.Get<TextureFormat>(L, 3, out v);
      bool mipChain = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
      bool linear = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
      IntPtr nativeTex = XLua.LuaDLL.Lua.lua_touserdata(L, 6);
      Texture2D externalTexture = Texture2D.CreateExternalTexture(width, height, v, mipChain, linear, nativeTex);
      objectTranslator.Push(L, (object) externalTexture);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPixel(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Texture2D csObj = (Texture2D) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<Color>(L, 4))
      {
        int x = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int y = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        Color val;
        objectTranslator.Get(L, 4, out val);
        csObj.SetPixel(x, y, val);
        return 0;
      }
      if (num == 5)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (objectTranslator.Assignable<Color>(L, 4))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                int x = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
                int y = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
                Color val;
                objectTranslator.Get(L, 4, out val);
                int mipLevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
                csObj.SetPixel(x, y, val, mipLevel);
                return 0;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.SetPixel!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPixels(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Texture2D csObj = (Texture2D) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Color[]>(L, 2))
      {
        Color[] colors = (Color[]) objectTranslator.GetObject(L, 2, typeof (Color[]));
        csObj.SetPixels(colors);
        return 0;
      }
      if (num == 3 && objectTranslator.Assignable<Color[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Color[] colors = (Color[]) objectTranslator.GetObject(L, 2, typeof (Color[]));
        int miplevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        csObj.SetPixels(colors, miplevel);
        return 0;
      }
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<Color[]>(L, 6))
      {
        int x = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int y = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int blockWidth = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int blockHeight = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        Color[] colors = (Color[]) objectTranslator.GetObject(L, 6, typeof (Color[]));
        csObj.SetPixels(x, y, blockWidth, blockHeight, colors);
        return 0;
      }
      if (num == 7)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                if (objectTranslator.Assignable<Color[]>(L, 6))
                {
                  if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7))
                  {
                    int x = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
                    int y = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
                    int blockWidth = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                    int blockHeight = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
                    Color[] colors = (Color[]) objectTranslator.GetObject(L, 6, typeof (Color[]));
                    int miplevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
                    csObj.SetPixels(x, y, blockWidth, blockHeight, colors, miplevel);
                    return 0;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.SetPixels!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPixel(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Texture2D csObj = (Texture2D) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int x = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int y = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        Color pixel = csObj.GetPixel(x, y);
        objectTranslator.PushUnityEngineColor(L, pixel);
        return 1;
      }
      if (num == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              int x = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
              int y = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              int mipLevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
              Color pixel = csObj.GetPixel(x, y, mipLevel);
              objectTranslator.PushUnityEngineColor(L, pixel);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.GetPixel!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPixelBilinear(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Texture2D csObj = (Texture2D) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        float u = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float v = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Color pixelBilinear = csObj.GetPixelBilinear(u, v);
        objectTranslator.PushUnityEngineColor(L, pixelBilinear);
        return 1;
      }
      if (num == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              float u = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
              float v = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
              int mipLevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
              Color pixelBilinear = csObj.GetPixelBilinear(u, v, mipLevel);
              objectTranslator.PushUnityEngineColor(L, pixelBilinear);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.GetPixelBilinear!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadRawTextureData(IntPtr L)
  {
    try
    {
      Texture2D csObj = (Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TLIGHTUSERDATA == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        IntPtr data = XLua.LuaDLL.Lua.lua_touserdata(L, 2);
        int size = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        csObj.LoadRawTextureData(data, size);
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        byte[] data = XLua.LuaDLL.Lua.lua_tobytes(L, 2);
        csObj.LoadRawTextureData(data);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.LoadRawTextureData!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Apply(IntPtr L)
  {
    try
    {
      Texture2D csObj = (Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1)
      {
        csObj.Apply();
        return 0;
      }
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool updateMipmaps = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        csObj.Apply(updateMipmaps);
        return 0;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            bool updateMipmaps = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            bool makeNoLongerReadable = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            csObj.Apply(updateMipmaps, makeNoLongerReadable);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.Apply!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Reinitialize(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Texture2D csObj = (Texture2D) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int width = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int height = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        bool stackPos = csObj.Reinitialize(width, height);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<TextureFormat>(L, 4) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        int width = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int height = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        TextureFormat v;
        objectTranslator.Get<TextureFormat>(L, 4, out v);
        bool hasMipMap = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
        bool stackPos = csObj.Reinitialize(width, height, v, hasMipMap);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 5)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (objectTranslator.Assignable<GraphicsFormat>(L, 4))
            {
              if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                int width = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
                int height = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
                GraphicsFormat v;
                objectTranslator.Get<GraphicsFormat>(L, 4, out v);
                bool hasMipMap = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
                bool stackPos = csObj.Reinitialize(width, height, v, hasMipMap);
                XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.Reinitialize!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReadPixels(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Texture2D csObj = (Texture2D) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Rect>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Rect v;
        objectTranslator.Get<Rect>(L, 2, out v);
        int destX = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int destY = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        csObj.ReadPixels(v, destX, destY);
        return 0;
      }
      if (num == 5)
      {
        if (objectTranslator.Assignable<Rect>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                Rect v;
                objectTranslator.Get<Rect>(L, 2, out v);
                int destX = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
                int destY = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                bool recalculateMipMaps = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
                csObj.ReadPixels(v, destX, destY, recalculateMipMaps);
                return 0;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.ReadPixels!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GenerateAtlas_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool atlas = Texture2D.GenerateAtlas((Vector2[]) objectTranslator.GetObject(L, 1, typeof (Vector2[])), XLua.LuaDLL.Lua.xlua_tointeger(L, 2), XLua.LuaDLL.Lua.xlua_tointeger(L, 3), (List<Rect>) objectTranslator.GetObject(L, 4, typeof (List<Rect>)));
      XLua.LuaDLL.Lua.lua_pushboolean(L, atlas);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPixels32(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Texture2D csObj = (Texture2D) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Color32[]>(L, 2))
      {
        Color32[] colors = (Color32[]) objectTranslator.GetObject(L, 2, typeof (Color32[]));
        csObj.SetPixels32(colors);
        return 0;
      }
      if (num == 3 && objectTranslator.Assignable<Color32[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Color32[] colors = (Color32[]) objectTranslator.GetObject(L, 2, typeof (Color32[]));
        int miplevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        csObj.SetPixels32(colors, miplevel);
        return 0;
      }
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<Color32[]>(L, 6))
      {
        int x = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int y = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int blockWidth = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int blockHeight = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        Color32[] colors = (Color32[]) objectTranslator.GetObject(L, 6, typeof (Color32[]));
        csObj.SetPixels32(x, y, blockWidth, blockHeight, colors);
        return 0;
      }
      if (num == 7)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                if (objectTranslator.Assignable<Color32[]>(L, 6))
                {
                  if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7))
                  {
                    int x = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
                    int y = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
                    int blockWidth = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                    int blockHeight = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
                    Color32[] colors = (Color32[]) objectTranslator.GetObject(L, 6, typeof (Color32[]));
                    int miplevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
                    csObj.SetPixels32(x, y, blockWidth, blockHeight, colors, miplevel);
                    return 0;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.SetPixels32!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EncodeToTGA(IntPtr L)
  {
    try
    {
      byte[] tga = ImageConversion.EncodeToTGA((Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.lua_pushstring(L, tga);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EncodeToPNG(IntPtr L)
  {
    try
    {
      byte[] png = ImageConversion.EncodeToPNG((Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.lua_pushstring(L, png);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EncodeToJPG(IntPtr L)
  {
    try
    {
      Texture2D csObj = (Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          byte[] jpg1 = ImageConversion.EncodeToJPG(csObj);
          XLua.LuaDLL.Lua.lua_pushstring(L, jpg1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            int quality = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
            byte[] jpg2 = ImageConversion.EncodeToJPG(csObj, quality);
            XLua.LuaDLL.Lua.lua_pushstring(L, jpg2);
            return 1;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.EncodeToJPG!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EncodeToEXR(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Texture2D csObj = (Texture2D) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          byte[] exr1 = ImageConversion.EncodeToEXR(csObj);
          XLua.LuaDLL.Lua.lua_pushstring(L, exr1);
          return 1;
        case 2:
          if (objectTranslator.Assignable<Texture2D.EXRFlags>(L, 2))
          {
            Texture2D.EXRFlags v;
            objectTranslator.Get<Texture2D.EXRFlags>(L, 2, out v);
            byte[] exr2 = ImageConversion.EncodeToEXR(csObj, v);
            XLua.LuaDLL.Lua.lua_pushstring(L, exr2);
            return 1;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.EncodeToEXR!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadImage(IntPtr L)
  {
    try
    {
      Texture2D csObj = (Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        byte[] data = XLua.LuaDLL.Lua.lua_tobytes(L, 2);
        bool stackPos = ImageConversion.LoadImage(csObj, data);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          byte[] data = XLua.LuaDLL.Lua.lua_tobytes(L, 2);
          bool markNonReadable = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
          bool stackPos = ImageConversion.LoadImage(csObj, data, markNonReadable);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.LoadImage!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_format(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Texture2D csObj = (Texture2D) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.format);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ignoreMipmapLimit(IntPtr L)
  {
    try
    {
      Texture2D csObj = (Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.ignoreMipmapLimit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_whiteTexture(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Texture2D.whiteTexture);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_blackTexture(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Texture2D.blackTexture);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_redTexture(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Texture2D.redTexture);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_grayTexture(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Texture2D.grayTexture);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_linearGrayTexture(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Texture2D.linearGrayTexture);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_normalTexture(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Texture2D.normalTexture);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isReadable(IntPtr L)
  {
    try
    {
      Texture2D csObj = (Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isReadable);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_vtOnly(IntPtr L)
  {
    try
    {
      Texture2D csObj = (Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.vtOnly);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_streamingMipmaps(IntPtr L)
  {
    try
    {
      Texture2D csObj = (Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.streamingMipmaps);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_streamingMipmapsPriority(IntPtr L)
  {
    try
    {
      Texture2D csObj = (Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.streamingMipmapsPriority);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_requestedMipmapLevel(IntPtr L)
  {
    try
    {
      Texture2D csObj = (Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.requestedMipmapLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_minimumMipmapLevel(IntPtr L)
  {
    try
    {
      Texture2D csObj = (Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.minimumMipmapLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_calculatedMipmapLevel(IntPtr L)
  {
    try
    {
      Texture2D csObj = (Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.calculatedMipmapLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_desiredMipmapLevel(IntPtr L)
  {
    try
    {
      Texture2D csObj = (Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.desiredMipmapLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_loadingMipmapLevel(IntPtr L)
  {
    try
    {
      Texture2D csObj = (Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.loadingMipmapLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_loadedMipmapLevel(IntPtr L)
  {
    try
    {
      Texture2D csObj = (Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.loadedMipmapLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ignoreMipmapLimit(IntPtr L)
  {
    try
    {
      ((Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ignoreMipmapLimit = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_requestedMipmapLevel(IntPtr L)
  {
    try
    {
      ((Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).requestedMipmapLevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_minimumMipmapLevel(IntPtr L)
  {
    try
    {
      ((Texture2D) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).minimumMipmapLevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
