// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.SystemTextEncodingWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Text;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class SystemTextEncodingWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (Encoding);
    Utils.BeginObjectRegister(type, L, translator, 0, 14, 14, 2);
    Utils.RegisterFunc(L, -3, "GetPreamble", new lua_CSFunction(SystemTextEncodingWrap._m_GetPreamble));
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(SystemTextEncodingWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "GetByteCount", new lua_CSFunction(SystemTextEncodingWrap._m_GetByteCount));
    Utils.RegisterFunc(L, -3, "GetBytes", new lua_CSFunction(SystemTextEncodingWrap._m_GetBytes));
    Utils.RegisterFunc(L, -3, "GetCharCount", new lua_CSFunction(SystemTextEncodingWrap._m_GetCharCount));
    Utils.RegisterFunc(L, -3, "GetChars", new lua_CSFunction(SystemTextEncodingWrap._m_GetChars));
    Utils.RegisterFunc(L, -3, "IsAlwaysNormalized", new lua_CSFunction(SystemTextEncodingWrap._m_IsAlwaysNormalized));
    Utils.RegisterFunc(L, -3, "GetDecoder", new lua_CSFunction(SystemTextEncodingWrap._m_GetDecoder));
    Utils.RegisterFunc(L, -3, "GetEncoder", new lua_CSFunction(SystemTextEncodingWrap._m_GetEncoder));
    Utils.RegisterFunc(L, -3, "GetMaxByteCount", new lua_CSFunction(SystemTextEncodingWrap._m_GetMaxByteCount));
    Utils.RegisterFunc(L, -3, "GetMaxCharCount", new lua_CSFunction(SystemTextEncodingWrap._m_GetMaxCharCount));
    Utils.RegisterFunc(L, -3, "GetString", new lua_CSFunction(SystemTextEncodingWrap._m_GetString));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(SystemTextEncodingWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(SystemTextEncodingWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -2, "BodyName", new lua_CSFunction(SystemTextEncodingWrap._g_get_BodyName));
    Utils.RegisterFunc(L, -2, "EncodingName", new lua_CSFunction(SystemTextEncodingWrap._g_get_EncodingName));
    Utils.RegisterFunc(L, -2, "HeaderName", new lua_CSFunction(SystemTextEncodingWrap._g_get_HeaderName));
    Utils.RegisterFunc(L, -2, "WebName", new lua_CSFunction(SystemTextEncodingWrap._g_get_WebName));
    Utils.RegisterFunc(L, -2, "WindowsCodePage", new lua_CSFunction(SystemTextEncodingWrap._g_get_WindowsCodePage));
    Utils.RegisterFunc(L, -2, "IsBrowserDisplay", new lua_CSFunction(SystemTextEncodingWrap._g_get_IsBrowserDisplay));
    Utils.RegisterFunc(L, -2, "IsBrowserSave", new lua_CSFunction(SystemTextEncodingWrap._g_get_IsBrowserSave));
    Utils.RegisterFunc(L, -2, "IsMailNewsDisplay", new lua_CSFunction(SystemTextEncodingWrap._g_get_IsMailNewsDisplay));
    Utils.RegisterFunc(L, -2, "IsMailNewsSave", new lua_CSFunction(SystemTextEncodingWrap._g_get_IsMailNewsSave));
    Utils.RegisterFunc(L, -2, "IsSingleByte", new lua_CSFunction(SystemTextEncodingWrap._g_get_IsSingleByte));
    Utils.RegisterFunc(L, -2, "EncoderFallback", new lua_CSFunction(SystemTextEncodingWrap._g_get_EncoderFallback));
    Utils.RegisterFunc(L, -2, "DecoderFallback", new lua_CSFunction(SystemTextEncodingWrap._g_get_DecoderFallback));
    Utils.RegisterFunc(L, -2, "IsReadOnly", new lua_CSFunction(SystemTextEncodingWrap._g_get_IsReadOnly));
    Utils.RegisterFunc(L, -2, "CodePage", new lua_CSFunction(SystemTextEncodingWrap._g_get_CodePage));
    Utils.RegisterFunc(L, -1, "EncoderFallback", new lua_CSFunction(SystemTextEncodingWrap._s_set_EncoderFallback));
    Utils.RegisterFunc(L, -1, "DecoderFallback", new lua_CSFunction(SystemTextEncodingWrap._s_set_DecoderFallback));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(SystemTextEncodingWrap.__CreateInstance), 5, 7, 0);
    Utils.RegisterFunc(L, -4, "Convert", new lua_CSFunction(SystemTextEncodingWrap._m_Convert_xlua_st_));
    Utils.RegisterFunc(L, -4, "RegisterProvider", new lua_CSFunction(SystemTextEncodingWrap._m_RegisterProvider_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetEncoding", new lua_CSFunction(SystemTextEncodingWrap._m_GetEncoding_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetEncodings", new lua_CSFunction(SystemTextEncodingWrap._m_GetEncodings_xlua_st_));
    Utils.RegisterFunc(L, -2, "ASCII", new lua_CSFunction(SystemTextEncodingWrap._g_get_ASCII));
    Utils.RegisterFunc(L, -2, "Default", new lua_CSFunction(SystemTextEncodingWrap._g_get_Default));
    Utils.RegisterFunc(L, -2, "Unicode", new lua_CSFunction(SystemTextEncodingWrap._g_get_Unicode));
    Utils.RegisterFunc(L, -2, "BigEndianUnicode", new lua_CSFunction(SystemTextEncodingWrap._g_get_BigEndianUnicode));
    Utils.RegisterFunc(L, -2, "UTF7", new lua_CSFunction(SystemTextEncodingWrap._g_get_UTF7));
    Utils.RegisterFunc(L, -2, "UTF8", new lua_CSFunction(SystemTextEncodingWrap._g_get_UTF8));
    Utils.RegisterFunc(L, -2, "UTF32", new lua_CSFunction(SystemTextEncodingWrap._g_get_UTF32));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "System.Text.Encoding does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Convert_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && objectTranslator.Assignable<Encoding>(L, 1) && objectTranslator.Assignable<Encoding>(L, 2) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
      {
        Encoding srcEncoding = (Encoding) objectTranslator.GetObject(L, 1, typeof (Encoding));
        Encoding encoding = (Encoding) objectTranslator.GetObject(L, 2, typeof (Encoding));
        byte[] numArray = XLua.LuaDLL.Lua.lua_tobytes(L, 3);
        Encoding dstEncoding = encoding;
        byte[] bytes = numArray;
        byte[] str = Encoding.Convert(srcEncoding, dstEncoding, bytes);
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num1 == 5)
      {
        if (objectTranslator.Assignable<Encoding>(L, 1))
        {
          if (objectTranslator.Assignable<Encoding>(L, 2))
          {
            if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
            {
              if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
                goto label_11;
            }
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                Encoding srcEncoding = (Encoding) objectTranslator.GetObject(L, 1, typeof (Encoding));
                Encoding encoding = (Encoding) objectTranslator.GetObject(L, 2, typeof (Encoding));
                byte[] numArray = XLua.LuaDLL.Lua.lua_tobytes(L, 3);
                int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
                Encoding dstEncoding = encoding;
                byte[] bytes = numArray;
                int index = num2;
                int count = num3;
                byte[] str = Encoding.Convert(srcEncoding, dstEncoding, bytes, index, count);
                XLua.LuaDLL.Lua.lua_pushstring(L, str);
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
label_11:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Text.Encoding.Convert!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RegisterProvider_xlua_st_(IntPtr L)
  {
    try
    {
      Encoding.RegisterProvider((EncodingProvider) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (EncodingProvider)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetEncoding_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        Encoding encoding = Encoding.GetEncoding(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.Push(L, (object) encoding);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        Encoding encoding = Encoding.GetEncoding(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        objectTranslator.Push(L, (object) encoding);
        return 1;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<EncoderFallback>(L, 2) && objectTranslator.Assignable<DecoderFallback>(L, 3))
      {
        int codepage = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        EncoderFallback encoderFallback1 = (EncoderFallback) objectTranslator.GetObject(L, 2, typeof (EncoderFallback));
        DecoderFallback decoderFallback1 = (DecoderFallback) objectTranslator.GetObject(L, 3, typeof (DecoderFallback));
        EncoderFallback encoderFallback2 = encoderFallback1;
        DecoderFallback decoderFallback2 = decoderFallback1;
        Encoding encoding = Encoding.GetEncoding(codepage, encoderFallback2, decoderFallback2);
        objectTranslator.Push(L, (object) encoding);
        return 1;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_13;
        }
        if (objectTranslator.Assignable<EncoderFallback>(L, 2))
        {
          if (objectTranslator.Assignable<DecoderFallback>(L, 3))
          {
            string name = XLua.LuaDLL.Lua.lua_tostring(L, 1);
            EncoderFallback encoderFallback3 = (EncoderFallback) objectTranslator.GetObject(L, 2, typeof (EncoderFallback));
            DecoderFallback decoderFallback3 = (DecoderFallback) objectTranslator.GetObject(L, 3, typeof (DecoderFallback));
            EncoderFallback encoderFallback4 = encoderFallback3;
            DecoderFallback decoderFallback4 = decoderFallback3;
            Encoding encoding = Encoding.GetEncoding(name, encoderFallback4, decoderFallback4);
            objectTranslator.Push(L, (object) encoding);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_13:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Text.Encoding.GetEncoding!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetEncodings_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EncodingInfo[] encodings = Encoding.GetEncodings();
      IntPtr L1 = L;
      EncodingInfo[] o = encodings;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPreamble(IntPtr L)
  {
    try
    {
      byte[] preamble = ((Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPreamble();
      XLua.LuaDLL.Lua.lua_pushstring(L, preamble);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      object o = ((Encoding) objectTranslator.FastGetCSObj(L, 1)).Clone();
      objectTranslator.PushAny(L, o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetByteCount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Encoding csObj = (Encoding) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && objectTranslator.Assignable<char[]>(L, 2))
      {
        char[] chars = (char[]) objectTranslator.GetObject(L, 2, typeof (char[]));
        int byteCount = csObj.GetByteCount(chars);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, byteCount);
        return 1;
      }
      if (num1 == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string s = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        int byteCount = csObj.GetByteCount(s);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, byteCount);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<char[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        char[] chars = (char[]) objectTranslator.GetObject(L, 2, typeof (char[]));
        int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int count = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int byteCount = csObj.GetByteCount(chars, index, count);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, byteCount);
        return 1;
      }
      if (num1 == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_13;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
            int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
            int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
            int byteCount = csObj.GetByteCount(str, num2, num3);
            XLua.LuaDLL.Lua.xlua_pushinteger(L, byteCount);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_13:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Text.Encoding.GetByteCount!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBytes(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Encoding csObj = (Encoding) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && objectTranslator.Assignable<char[]>(L, 2))
      {
        char[] chars = (char[]) objectTranslator.GetObject(L, 2, typeof (char[]));
        byte[] bytes = csObj.GetBytes(chars);
        XLua.LuaDLL.Lua.lua_pushstring(L, bytes);
        return 1;
      }
      if (num1 == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string s = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        byte[] bytes = csObj.GetBytes(s);
        XLua.LuaDLL.Lua.lua_pushstring(L, bytes);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<char[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        char[] chars = (char[]) objectTranslator.GetObject(L, 2, typeof (char[]));
        int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int count = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        byte[] bytes = csObj.GetBytes(chars, index, count);
        XLua.LuaDLL.Lua.lua_pushstring(L, bytes);
        return 1;
      }
      if (num1 == 4 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        byte[] bytes = csObj.GetBytes(str, num2, num3);
        XLua.LuaDLL.Lua.lua_pushstring(L, bytes);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<char[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && (XLua.LuaDLL.Lua.lua_isnil(L, 5) || XLua.LuaDLL.Lua.lua_type(L, 5) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        char[] chars = (char[]) objectTranslator.GetObject(L, 2, typeof (char[]));
        int charIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int charCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        byte[] bytes1 = XLua.LuaDLL.Lua.lua_tobytes(L, 5);
        int byteIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
        int bytes2 = csObj.GetBytes(chars, charIndex, charCount, bytes1, byteIndex);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, bytes2);
        return 1;
      }
      if (num1 == 6)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_20;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            if (!XLua.LuaDLL.Lua.lua_isnil(L, 5))
            {
              if (XLua.LuaDLL.Lua.lua_type(L, 5) != LuaTypes.LUA_TSTRING)
                goto label_20;
            }
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
            {
              string s = XLua.LuaDLL.Lua.lua_tostring(L, 2);
              int charIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              int charCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
              byte[] bytes3 = XLua.LuaDLL.Lua.lua_tobytes(L, 5);
              int byteIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
              int bytes4 = csObj.GetBytes(s, charIndex, charCount, bytes3, byteIndex);
              XLua.LuaDLL.Lua.xlua_pushinteger(L, bytes4);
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
label_20:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Text.Encoding.GetBytes!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCharCount(IntPtr L)
  {
    try
    {
      Encoding csObj = (Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        byte[] bytes = XLua.LuaDLL.Lua.lua_tobytes(L, 2);
        int charCount = csObj.GetCharCount(bytes);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, charCount);
        return 1;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            byte[] bytes = XLua.LuaDLL.Lua.lua_tobytes(L, 2);
            int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
            int count = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
            int charCount = csObj.GetCharCount(bytes, index, count);
            XLua.LuaDLL.Lua.xlua_pushinteger(L, charCount);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Text.Encoding.GetCharCount!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetChars(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Encoding csObj = (Encoding) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        byte[] bytes = XLua.LuaDLL.Lua.lua_tobytes(L, 2);
        char[] chars = csObj.GetChars(bytes);
        objectTranslator.Push(L, (object) chars);
        return 1;
      }
      if (num == 4 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        byte[] bytes = XLua.LuaDLL.Lua.lua_tobytes(L, 2);
        int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int count = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        char[] chars = csObj.GetChars(bytes, index, count);
        objectTranslator.Push(L, (object) chars);
        return 1;
      }
      if (num == 6)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_13;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            if (objectTranslator.Assignable<char[]>(L, 5))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
              {
                byte[] bytes = XLua.LuaDLL.Lua.lua_tobytes(L, 2);
                int byteIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
                int byteCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                char[] chars1 = (char[]) objectTranslator.GetObject(L, 5, typeof (char[]));
                int charIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
                int chars2 = csObj.GetChars(bytes, byteIndex, byteCount, chars1, charIndex);
                XLua.LuaDLL.Lua.xlua_pushinteger(L, chars2);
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
label_13:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Text.Encoding.GetChars!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsAlwaysNormalized(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Encoding csObj = (Encoding) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          bool stackPos1 = csObj.IsAlwaysNormalized();
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos1);
          return 1;
        case 2:
          if (objectTranslator.Assignable<NormalizationForm>(L, 2))
          {
            NormalizationForm v;
            objectTranslator.Get<NormalizationForm>(L, 2, out v);
            bool stackPos2 = csObj.IsAlwaysNormalized(v);
            XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos2);
            return 1;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Text.Encoding.IsAlwaysNormalized!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDecoder(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Decoder decoder = ((Encoding) objectTranslator.FastGetCSObj(L, 1)).GetDecoder();
      objectTranslator.Push(L, (object) decoder);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetEncoder(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Encoder encoder = ((Encoding) objectTranslator.FastGetCSObj(L, 1)).GetEncoder();
      objectTranslator.Push(L, (object) encoder);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMaxByteCount(IntPtr L)
  {
    try
    {
      int maxByteCount = ((Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMaxByteCount(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, maxByteCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMaxCharCount(IntPtr L)
  {
    try
    {
      int maxCharCount = ((Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMaxCharCount(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, maxCharCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetString(IntPtr L)
  {
    try
    {
      Encoding csObj = (Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        byte[] bytes = XLua.LuaDLL.Lua.lua_tobytes(L, 2);
        string str = csObj.GetString(bytes);
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            byte[] bytes = XLua.LuaDLL.Lua.lua_tobytes(L, 2);
            int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
            int count = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
            string str = csObj.GetString(bytes, index, count);
            XLua.LuaDLL.Lua.lua_pushstring(L, str);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Text.Encoding.GetString!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Equals(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool stackPos = ((Encoding) objectTranslator.FastGetCSObj(L, 1)).Equals(objectTranslator.GetObject(L, 2, typeof (object)));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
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
      int hashCode = ((Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hashCode);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BodyName(IntPtr L)
  {
    try
    {
      Encoding csObj = (Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.BodyName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EncodingName(IntPtr L)
  {
    try
    {
      Encoding csObj = (Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.EncodingName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HeaderName(IntPtr L)
  {
    try
    {
      Encoding csObj = (Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.HeaderName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WebName(IntPtr L)
  {
    try
    {
      Encoding csObj = (Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.WebName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WindowsCodePage(IntPtr L)
  {
    try
    {
      Encoding csObj = (Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WindowsCodePage);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsBrowserDisplay(IntPtr L)
  {
    try
    {
      Encoding csObj = (Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsBrowserDisplay);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsBrowserSave(IntPtr L)
  {
    try
    {
      Encoding csObj = (Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsBrowserSave);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsMailNewsDisplay(IntPtr L)
  {
    try
    {
      Encoding csObj = (Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsMailNewsDisplay);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsMailNewsSave(IntPtr L)
  {
    try
    {
      Encoding csObj = (Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsMailNewsSave);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsSingleByte(IntPtr L)
  {
    try
    {
      Encoding csObj = (Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsSingleByte);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EncoderFallback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Encoding csObj = (Encoding) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EncoderFallback);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DecoderFallback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Encoding csObj = (Encoding) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.DecoderFallback);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsReadOnly(IntPtr L)
  {
    try
    {
      Encoding csObj = (Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsReadOnly);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ASCII(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Encoding.ASCII);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CodePage(IntPtr L)
  {
    try
    {
      Encoding csObj = (Encoding) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CodePage);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Default(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Encoding.Default);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Unicode(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Encoding.Unicode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BigEndianUnicode(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Encoding.BigEndianUnicode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UTF7(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Encoding.UTF7);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UTF8(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Encoding.UTF8);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UTF32(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Encoding.UTF32);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EncoderFallback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Encoding) objectTranslator.FastGetCSObj(L, 1)).EncoderFallback = (EncoderFallback) objectTranslator.GetObject(L, 2, typeof (EncoderFallback));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_DecoderFallback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Encoding) objectTranslator.FastGetCSObj(L, 1)).DecoderFallback = (DecoderFallback) objectTranslator.GetObject(L, 2, typeof (DecoderFallback));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
