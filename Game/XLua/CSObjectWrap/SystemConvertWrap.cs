// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.SystemConvertWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class SystemConvertWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (Convert);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(SystemConvertWrap.__CreateInstance), 24, 0, 0);
    Utils.RegisterFunc(L, -4, "GetTypeCode", new lua_CSFunction(SystemConvertWrap._m_GetTypeCode_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsDBNull", new lua_CSFunction(SystemConvertWrap._m_IsDBNull_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeType", new lua_CSFunction(SystemConvertWrap._m_ChangeType_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToBoolean", new lua_CSFunction(SystemConvertWrap._m_ToBoolean_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToChar", new lua_CSFunction(SystemConvertWrap._m_ToChar_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToSByte", new lua_CSFunction(SystemConvertWrap._m_ToSByte_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToByte", new lua_CSFunction(SystemConvertWrap._m_ToByte_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToInt16", new lua_CSFunction(SystemConvertWrap._m_ToInt16_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToUInt16", new lua_CSFunction(SystemConvertWrap._m_ToUInt16_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToInt32", new lua_CSFunction(SystemConvertWrap._m_ToInt32_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToUInt32", new lua_CSFunction(SystemConvertWrap._m_ToUInt32_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToInt64", new lua_CSFunction(SystemConvertWrap._m_ToInt64_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToUInt64", new lua_CSFunction(SystemConvertWrap._m_ToUInt64_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToSingle", new lua_CSFunction(SystemConvertWrap._m_ToSingle_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToDouble", new lua_CSFunction(SystemConvertWrap._m_ToDouble_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToDecimal", new lua_CSFunction(SystemConvertWrap._m_ToDecimal_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToDateTime", new lua_CSFunction(SystemConvertWrap._m_ToDateTime_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToString", new lua_CSFunction(SystemConvertWrap._m_ToString_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToBase64String", new lua_CSFunction(SystemConvertWrap._m_ToBase64String_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToBase64CharArray", new lua_CSFunction(SystemConvertWrap._m_ToBase64CharArray_xlua_st_));
    Utils.RegisterFunc(L, -4, "FromBase64String", new lua_CSFunction(SystemConvertWrap._m_FromBase64String_xlua_st_));
    Utils.RegisterFunc(L, -4, "FromBase64CharArray", new lua_CSFunction(SystemConvertWrap._m_FromBase64CharArray_xlua_st_));
    Utils.RegisterObject(L, translator, -4, "DBNull", Convert.DBNull);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "System.Convert does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTypeCode_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TypeCode typeCode = Convert.GetTypeCode(objectTranslator.GetObject(L, 1, typeof (object)));
      objectTranslator.Push(L, (object) typeCode);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsDBNull_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = Convert.IsDBNull(ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (object)));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeType_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<TypeCode>(L, 2))
      {
        object obj = objectTranslator.GetObject(L, 1, typeof (object));
        TypeCode v;
        objectTranslator.Get<TypeCode>(L, 2, out v);
        int num2 = (int) v;
        object o = Convert.ChangeType(obj, (TypeCode) num2);
        objectTranslator.PushAny(L, o);
        return 1;
      }
      if (num1 == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<Type>(L, 2))
      {
        object o = Convert.ChangeType(objectTranslator.GetObject(L, 1, typeof (object)), (Type) objectTranslator.GetObject(L, 2, typeof (Type)));
        objectTranslator.PushAny(L, o);
        return 1;
      }
      if (num1 == 3 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<TypeCode>(L, 2) && objectTranslator.Assignable<IFormatProvider>(L, 3))
      {
        object obj = objectTranslator.GetObject(L, 1, typeof (object));
        TypeCode v;
        objectTranslator.Get<TypeCode>(L, 2, out v);
        IFormatProvider formatProvider = (IFormatProvider) objectTranslator.GetObject(L, 3, typeof (IFormatProvider));
        int num3 = (int) v;
        IFormatProvider provider = formatProvider;
        object o = Convert.ChangeType(obj, (TypeCode) num3, provider);
        objectTranslator.PushAny(L, o);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<object>(L, 1))
        {
          if (objectTranslator.Assignable<Type>(L, 2))
          {
            if (objectTranslator.Assignable<IFormatProvider>(L, 3))
            {
              object obj = objectTranslator.GetObject(L, 1, typeof (object));
              Type type = (Type) objectTranslator.GetObject(L, 2, typeof (Type));
              IFormatProvider formatProvider = (IFormatProvider) objectTranslator.GetObject(L, 3, typeof (IFormatProvider));
              Type conversionType = type;
              IFormatProvider provider = formatProvider;
              object o = Convert.ChangeType(obj, conversionType, provider);
              objectTranslator.PushAny(L, o);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ChangeType!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToBoolean_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        bool boolean = Convert.ToBoolean(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        bool boolean = Convert.ToBoolean((sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        bool boolean = Convert.ToBoolean((char) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        bool boolean = Convert.ToBoolean((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        bool boolean = Convert.ToBoolean((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        bool boolean = Convert.ToBoolean((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        bool boolean = Convert.ToBoolean(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        bool boolean = Convert.ToBoolean(XLua.LuaDLL.Lua.xlua_touint(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        bool boolean = Convert.ToBoolean(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isuint64(L, 1)))
      {
        bool boolean = Convert.ToBoolean(XLua.LuaDLL.Lua.lua_touint64(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        bool boolean = Convert.ToBoolean((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        bool boolean = Convert.ToBoolean(XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        bool boolean = Convert.ToBoolean(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        bool boolean = Convert.ToBoolean(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || objectTranslator.IsDecimal(L, 1)))
      {
        Decimal val;
        objectTranslator.Get(L, 1, out val);
        bool boolean = Convert.ToBoolean(val);
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<DateTime>(L, 1))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        bool boolean = Convert.ToBoolean(v);
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        bool boolean = Convert.ToBoolean(objectTranslator.GetObject(L, 1, typeof (object)), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_40;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          bool boolean = Convert.ToBoolean(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
          XLua.LuaDLL.Lua.lua_pushboolean(L, boolean);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_40:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToBoolean!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToChar_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        char ch = Convert.ToChar(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        char ch = Convert.ToChar((char) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        char ch = Convert.ToChar((sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        char ch = Convert.ToChar((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        char ch = Convert.ToChar((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        char ch = Convert.ToChar((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        char ch = Convert.ToChar(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        char ch = Convert.ToChar(XLua.LuaDLL.Lua.xlua_touint(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        char ch = Convert.ToChar(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isuint64(L, 1)))
      {
        char ch = Convert.ToChar(XLua.LuaDLL.Lua.lua_touint64(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        char ch = Convert.ToChar((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        char ch = Convert.ToChar(XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        char ch = Convert.ToChar(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        char ch = Convert.ToChar(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || objectTranslator.IsDecimal(L, 1)))
      {
        Decimal val;
        objectTranslator.Get(L, 1, out val);
        char ch = Convert.ToChar(val);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<DateTime>(L, 1))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        char ch = Convert.ToChar(v);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        char ch = Convert.ToChar(objectTranslator.GetObject(L, 1, typeof (object)), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_40;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          char ch = Convert.ToChar(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
          XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_40:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToChar!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToSByte_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        sbyte num2 = Convert.ToSByte(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num2);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        sbyte num3 = Convert.ToSByte((sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num3);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        sbyte num4 = Convert.ToSByte((char) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num4);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        sbyte num5 = Convert.ToSByte((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num5);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        sbyte num6 = Convert.ToSByte((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num6);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        sbyte num7 = Convert.ToSByte((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num7);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        sbyte num8 = Convert.ToSByte(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num8);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        sbyte num9 = Convert.ToSByte(XLua.LuaDLL.Lua.xlua_touint(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num9);
        return 1;
      }
      if (num1 == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        sbyte num10 = Convert.ToSByte(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num10);
        return 1;
      }
      if (num1 == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isuint64(L, 1)))
      {
        sbyte num11 = Convert.ToSByte(XLua.LuaDLL.Lua.lua_touint64(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num11);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        sbyte num12 = Convert.ToSByte((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num12);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        sbyte num13 = Convert.ToSByte(XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num13);
        return 1;
      }
      if (num1 == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        sbyte num14 = Convert.ToSByte(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num14);
        return 1;
      }
      if (num1 == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || objectTranslator.IsDecimal(L, 1)))
      {
        Decimal val;
        objectTranslator.Get(L, 1, out val);
        sbyte num15 = Convert.ToSByte(val);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num15);
        return 1;
      }
      if (num1 == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        sbyte num16 = Convert.ToSByte(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num16);
        return 1;
      }
      if (num1 == 1 && objectTranslator.Assignable<DateTime>(L, 1))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        sbyte num17 = Convert.ToSByte(v);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num17);
        return 1;
      }
      if (num1 == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        sbyte num18 = Convert.ToSByte(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num18);
        return 1;
      }
      if (num1 == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        sbyte num19 = Convert.ToSByte(objectTranslator.GetObject(L, 1, typeof (object)), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num19);
        return 1;
      }
      if (num1 == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_42;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          sbyte num20 = Convert.ToSByte(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
          XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num20);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_42:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToSByte!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToByte_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        byte num2 = Convert.ToByte(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num2);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        byte num3 = Convert.ToByte((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num3);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        byte num4 = Convert.ToByte((char) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num4);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        byte num5 = Convert.ToByte((sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num5);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        byte num6 = Convert.ToByte((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num6);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        byte num7 = Convert.ToByte((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num7);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        byte num8 = Convert.ToByte(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num8);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        byte num9 = Convert.ToByte(XLua.LuaDLL.Lua.xlua_touint(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num9);
        return 1;
      }
      if (num1 == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        byte num10 = Convert.ToByte(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num10);
        return 1;
      }
      if (num1 == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isuint64(L, 1)))
      {
        byte num11 = Convert.ToByte(XLua.LuaDLL.Lua.lua_touint64(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num11);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        byte num12 = Convert.ToByte((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num12);
        return 1;
      }
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        byte num13 = Convert.ToByte(XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num13);
        return 1;
      }
      if (num1 == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        byte num14 = Convert.ToByte(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num14);
        return 1;
      }
      if (num1 == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || objectTranslator.IsDecimal(L, 1)))
      {
        Decimal val;
        objectTranslator.Get(L, 1, out val);
        byte num15 = Convert.ToByte(val);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num15);
        return 1;
      }
      if (num1 == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        byte num16 = Convert.ToByte(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num16);
        return 1;
      }
      if (num1 == 1 && objectTranslator.Assignable<DateTime>(L, 1))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        byte num17 = Convert.ToByte(v);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num17);
        return 1;
      }
      if (num1 == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        byte num18 = Convert.ToByte(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num18);
        return 1;
      }
      if (num1 == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        byte num19 = Convert.ToByte(objectTranslator.GetObject(L, 1, typeof (object)), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num19);
        return 1;
      }
      if (num1 == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_42;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          byte num20 = Convert.ToByte(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
          XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) num20);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_42:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToByte!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToInt16_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        short int16 = Convert.ToInt16(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        short int16 = Convert.ToInt16((char) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        short int16 = Convert.ToInt16((sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        short int16 = Convert.ToInt16((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        short int16 = Convert.ToInt16((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        short int16 = Convert.ToInt16(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        short int16 = Convert.ToInt16(XLua.LuaDLL.Lua.xlua_touint(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        short int16 = Convert.ToInt16((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        short int16 = Convert.ToInt16(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isuint64(L, 1)))
      {
        short int16 = Convert.ToInt16(XLua.LuaDLL.Lua.lua_touint64(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        short int16 = Convert.ToInt16((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        short int16 = Convert.ToInt16(XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        short int16 = Convert.ToInt16(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || objectTranslator.IsDecimal(L, 1)))
      {
        Decimal val;
        objectTranslator.Get(L, 1, out val);
        short int16 = Convert.ToInt16(val);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        short int16 = Convert.ToInt16(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<DateTime>(L, 1))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        short int16 = Convert.ToInt16(v);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        short int16 = Convert.ToInt16(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        short int16 = Convert.ToInt16(objectTranslator.GetObject(L, 1, typeof (object)), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_42;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          short int16 = Convert.ToInt16(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
          XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) int16);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_42:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToInt16!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToUInt16_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ushort uint16 = Convert.ToUInt16(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ushort uint16 = Convert.ToUInt16((char) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ushort uint16 = Convert.ToUInt16((sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ushort uint16 = Convert.ToUInt16((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ushort uint16 = Convert.ToUInt16((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ushort uint16 = Convert.ToUInt16(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ushort uint16 = Convert.ToUInt16((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ushort uint16 = Convert.ToUInt16(XLua.LuaDLL.Lua.xlua_touint(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        ushort uint16 = Convert.ToUInt16(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isuint64(L, 1)))
      {
        ushort uint16 = Convert.ToUInt16(XLua.LuaDLL.Lua.lua_touint64(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ushort uint16 = Convert.ToUInt16((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ushort uint16 = Convert.ToUInt16(XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        ushort uint16 = Convert.ToUInt16(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || objectTranslator.IsDecimal(L, 1)))
      {
        Decimal val;
        objectTranslator.Get(L, 1, out val);
        ushort uint16 = Convert.ToUInt16(val);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        ushort uint16 = Convert.ToUInt16(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<DateTime>(L, 1))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        ushort uint16 = Convert.ToUInt16(v);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        ushort uint16 = Convert.ToUInt16(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        ushort uint16 = Convert.ToUInt16(objectTranslator.GetObject(L, 1, typeof (object)), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_42;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          ushort uint16 = Convert.ToUInt16(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
          XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) uint16);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_42:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToUInt16!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToInt32_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        int int32 = Convert.ToInt32(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        int int32 = Convert.ToInt32((char) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        int int32 = Convert.ToInt32((sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        int int32 = Convert.ToInt32((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        int int32 = Convert.ToInt32((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        int int32 = Convert.ToInt32((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        int int32 = Convert.ToInt32(XLua.LuaDLL.Lua.xlua_touint(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        int int32 = Convert.ToInt32(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        int int32 = Convert.ToInt32(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isuint64(L, 1)))
      {
        int int32 = Convert.ToInt32(XLua.LuaDLL.Lua.lua_touint64(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        int int32 = Convert.ToInt32((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        int int32 = Convert.ToInt32(XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        int int32 = Convert.ToInt32(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || objectTranslator.IsDecimal(L, 1)))
      {
        Decimal val;
        objectTranslator.Get(L, 1, out val);
        int int32 = Convert.ToInt32(val);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        int int32 = Convert.ToInt32(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<DateTime>(L, 1))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        int int32 = Convert.ToInt32(v);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int int32 = Convert.ToInt32(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        int int32 = Convert.ToInt32(objectTranslator.GetObject(L, 1, typeof (object)), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_42;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          int int32 = Convert.ToInt32(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
          XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_42:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToInt32!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToUInt32_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        uint uint32 = Convert.ToUInt32(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        uint uint32 = Convert.ToUInt32((char) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        uint uint32 = Convert.ToUInt32((sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        uint uint32 = Convert.ToUInt32((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        uint uint32 = Convert.ToUInt32((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        uint uint32 = Convert.ToUInt32((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        uint uint32 = Convert.ToUInt32(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        uint uint32 = Convert.ToUInt32(XLua.LuaDLL.Lua.xlua_touint(L, 1));
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        uint uint32 = Convert.ToUInt32(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isuint64(L, 1)))
      {
        uint uint32 = Convert.ToUInt32(XLua.LuaDLL.Lua.lua_touint64(L, 1));
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        uint uint32 = Convert.ToUInt32((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        uint uint32 = Convert.ToUInt32(XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        uint uint32 = Convert.ToUInt32(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || objectTranslator.IsDecimal(L, 1)))
      {
        Decimal val;
        objectTranslator.Get(L, 1, out val);
        uint uint32 = Convert.ToUInt32(val);
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        uint uint32 = Convert.ToUInt32(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<DateTime>(L, 1))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        uint uint32 = Convert.ToUInt32(v);
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        uint uint32 = Convert.ToUInt32(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        uint uint32 = Convert.ToUInt32(objectTranslator.GetObject(L, 1, typeof (object)), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_42;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          uint uint32 = Convert.ToUInt32(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
          XLua.LuaDLL.Lua.xlua_pushuint(L, uint32);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_42:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToUInt32!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToInt64_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        long int64 = Convert.ToInt64(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        long int64 = Convert.ToInt64((char) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        long int64 = Convert.ToInt64((sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        long int64 = Convert.ToInt64((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        long int64 = Convert.ToInt64((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        long int64 = Convert.ToInt64((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        long int64 = Convert.ToInt64(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        long int64 = Convert.ToInt64(XLua.LuaDLL.Lua.xlua_touint(L, 1));
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isuint64(L, 1)))
      {
        long int64 = Convert.ToInt64(XLua.LuaDLL.Lua.lua_touint64(L, 1));
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        long int64 = Convert.ToInt64(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        long int64 = Convert.ToInt64((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        long int64 = Convert.ToInt64(XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        long int64 = Convert.ToInt64(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || objectTranslator.IsDecimal(L, 1)))
      {
        Decimal val;
        objectTranslator.Get(L, 1, out val);
        long int64 = Convert.ToInt64(val);
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        long int64 = Convert.ToInt64(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<DateTime>(L, 1))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        long int64 = Convert.ToInt64(v);
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        long int64 = Convert.ToInt64(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        long int64 = Convert.ToInt64(objectTranslator.GetObject(L, 1, typeof (object)), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushint64(L, int64);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_42;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          long int64 = Convert.ToInt64(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
          XLua.LuaDLL.Lua.lua_pushint64(L, int64);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_42:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToInt64!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToUInt64_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ulong uint64 = Convert.ToUInt64(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ulong uint64 = Convert.ToUInt64((char) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ulong uint64 = Convert.ToUInt64((sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ulong uint64 = Convert.ToUInt64((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ulong uint64 = Convert.ToUInt64((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ulong uint64 = Convert.ToUInt64((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ulong uint64 = Convert.ToUInt64(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ulong uint64 = Convert.ToUInt64(XLua.LuaDLL.Lua.xlua_touint(L, 1));
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        ulong uint64 = Convert.ToUInt64(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isuint64(L, 1)))
      {
        ulong uint64 = Convert.ToUInt64(XLua.LuaDLL.Lua.lua_touint64(L, 1));
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ulong uint64 = Convert.ToUInt64((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        ulong uint64 = Convert.ToUInt64(XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        ulong uint64 = Convert.ToUInt64(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || objectTranslator.IsDecimal(L, 1)))
      {
        Decimal val;
        objectTranslator.Get(L, 1, out val);
        ulong uint64 = Convert.ToUInt64(val);
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        ulong uint64 = Convert.ToUInt64(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<DateTime>(L, 1))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        ulong uint64 = Convert.ToUInt64(v);
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        ulong uint64 = Convert.ToUInt64(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        ulong uint64 = Convert.ToUInt64(objectTranslator.GetObject(L, 1, typeof (object)), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_42;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          ulong uint64 = Convert.ToUInt64(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
          XLua.LuaDLL.Lua.lua_pushuint64(L, uint64);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_42:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToUInt64!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToSingle_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        float single = Convert.ToSingle((sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        float single = Convert.ToSingle((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        float single = Convert.ToSingle((char) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        float single = Convert.ToSingle((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        float single = Convert.ToSingle((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        float single = Convert.ToSingle(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        float single = Convert.ToSingle(XLua.LuaDLL.Lua.xlua_touint(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        float single = Convert.ToSingle(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isuint64(L, 1)))
      {
        float single = Convert.ToSingle(XLua.LuaDLL.Lua.lua_touint64(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        float single = Convert.ToSingle((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        float single = Convert.ToSingle(XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        float single = Convert.ToSingle(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        float single = Convert.ToSingle(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || objectTranslator.IsDecimal(L, 1)))
      {
        Decimal val;
        objectTranslator.Get(L, 1, out val);
        float single = Convert.ToSingle(val);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        float single = Convert.ToSingle(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<DateTime>(L, 1))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        float single = Convert.ToSingle(v);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        float single = Convert.ToSingle(objectTranslator.GetObject(L, 1, typeof (object)), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_40;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          float single = Convert.ToSingle(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
          XLua.LuaDLL.Lua.lua_pushnumber(L, (double) single);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_40:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToSingle!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToDouble_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        double stackPos = Convert.ToDouble((sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        double stackPos = Convert.ToDouble((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        double stackPos = Convert.ToDouble((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        double stackPos = Convert.ToDouble((char) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        double stackPos = Convert.ToDouble((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        double stackPos = Convert.ToDouble(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        double stackPos = Convert.ToDouble(XLua.LuaDLL.Lua.xlua_touint(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        double stackPos = Convert.ToDouble(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isuint64(L, 1)))
      {
        double stackPos = Convert.ToDouble(XLua.LuaDLL.Lua.lua_touint64(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        double stackPos = Convert.ToDouble((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        double stackPos = Convert.ToDouble(XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        double stackPos = Convert.ToDouble(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        double stackPos = Convert.ToDouble(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || objectTranslator.IsDecimal(L, 1)))
      {
        Decimal val;
        objectTranslator.Get(L, 1, out val);
        double stackPos = Convert.ToDouble(val);
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        double stackPos = Convert.ToDouble(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<DateTime>(L, 1))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        double stackPos = Convert.ToDouble(v);
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        double stackPos = Convert.ToDouble(objectTranslator.GetObject(L, 1, typeof (object)), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_40;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          double stackPos = Convert.ToDouble(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
          XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_40:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToDouble!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToDecimal_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        Decimal val = Convert.ToDecimal((sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.PushDecimal(L, val);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        Decimal val = Convert.ToDecimal((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.PushDecimal(L, val);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        Decimal val = Convert.ToDecimal((char) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.PushDecimal(L, val);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        Decimal val = Convert.ToDecimal((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.PushDecimal(L, val);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        Decimal val = Convert.ToDecimal((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.PushDecimal(L, val);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        Decimal val = Convert.ToDecimal(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.PushDecimal(L, val);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        Decimal val = Convert.ToDecimal(XLua.LuaDLL.Lua.xlua_touint(L, 1));
        objectTranslator.PushDecimal(L, val);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        Decimal val = Convert.ToDecimal(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        objectTranslator.PushDecimal(L, val);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isuint64(L, 1)))
      {
        Decimal val = Convert.ToDecimal(XLua.LuaDLL.Lua.lua_touint64(L, 1));
        objectTranslator.PushDecimal(L, val);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        Decimal val = Convert.ToDecimal((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        objectTranslator.PushDecimal(L, val);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        Decimal val = Convert.ToDecimal(XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        objectTranslator.PushDecimal(L, val);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        Decimal val = Convert.ToDecimal(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        objectTranslator.PushDecimal(L, val);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        Decimal val = Convert.ToDecimal(objectTranslator.GetObject(L, 1, typeof (object)));
        objectTranslator.PushDecimal(L, val);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        Decimal val = Convert.ToDecimal(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        objectTranslator.PushDecimal(L, val);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || objectTranslator.IsDecimal(L, 1)))
      {
        Decimal val1;
        objectTranslator.Get(L, 1, out val1);
        Decimal val2 = Convert.ToDecimal(val1);
        objectTranslator.PushDecimal(L, val2);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<DateTime>(L, 1))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        Decimal val = Convert.ToDecimal(v);
        objectTranslator.PushDecimal(L, val);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        Decimal val = Convert.ToDecimal(objectTranslator.GetObject(L, 1, typeof (object)), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        objectTranslator.PushDecimal(L, val);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_40;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          Decimal val = Convert.ToDecimal(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
          objectTranslator.PushDecimal(L, val);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_40:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToDecimal!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToDateTime_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        DateTime dateTime = Convert.ToDateTime((sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        DateTime dateTime = Convert.ToDateTime((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        DateTime dateTime = Convert.ToDateTime((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        DateTime dateTime = Convert.ToDateTime((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        DateTime dateTime = Convert.ToDateTime(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        DateTime dateTime = Convert.ToDateTime(XLua.LuaDLL.Lua.xlua_touint(L, 1));
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        DateTime dateTime = Convert.ToDateTime(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isuint64(L, 1)))
      {
        DateTime dateTime = Convert.ToDateTime(XLua.LuaDLL.Lua.lua_touint64(L, 1));
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        DateTime dateTime = Convert.ToDateTime(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        DateTime dateTime = Convert.ToDateTime((char) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        DateTime dateTime = Convert.ToDateTime((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        DateTime dateTime = Convert.ToDateTime(XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<DateTime>(L, 1))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        DateTime dateTime = Convert.ToDateTime(v);
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        DateTime dateTime = Convert.ToDateTime(objectTranslator.GetObject(L, 1, typeof (object)));
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        DateTime dateTime = Convert.ToDateTime(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || objectTranslator.IsDecimal(L, 1)))
      {
        Decimal val;
        objectTranslator.Get(L, 1, out val);
        DateTime dateTime = Convert.ToDateTime(val);
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        DateTime dateTime = Convert.ToDateTime(objectTranslator.GetObject(L, 1, typeof (object)), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        objectTranslator.Push(L, (object) dateTime);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_40;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          DateTime dateTime = Convert.ToDateTime(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
          objectTranslator.Push(L, (object) dateTime);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_40:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToDateTime!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToString_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        string str = Convert.ToString(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        string str = Convert.ToString((char) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        string str = Convert.ToString((sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        string str = Convert.ToString((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        string str = Convert.ToString((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        string str = Convert.ToString((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        string str = Convert.ToString(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        string str = Convert.ToString(XLua.LuaDLL.Lua.xlua_touint(L, 1));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        string str = Convert.ToString(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isuint64(L, 1)))
      {
        string str = Convert.ToString(XLua.LuaDLL.Lua.lua_touint64(L, 1));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        string str = Convert.ToString((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        string str = Convert.ToString(XLua.LuaDLL.Lua.lua_tonumber(L, 1));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        string str = Convert.ToString((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        string str = Convert.ToString((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        string str = Convert.ToString(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        string str = Convert.ToString(XLua.LuaDLL.Lua.lua_toint64(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        string str = Convert.ToString(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || objectTranslator.IsDecimal(L, 1)))
      {
        Decimal val;
        objectTranslator.Get(L, 1, out val);
        string str = Convert.ToString(val);
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<DateTime>(L, 1))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        string str = Convert.ToString(v);
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        string str = Convert.ToString(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        string str = Convert.ToString(XLua.LuaDLL.Lua.lua_toboolean(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        string str = Convert.ToString((char) XLua.LuaDLL.Lua.xlua_tointeger(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        string str = Convert.ToString((sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        string str = Convert.ToString((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        string str = Convert.ToString((short) XLua.LuaDLL.Lua.xlua_tointeger(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        string str = Convert.ToString((ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        string str = Convert.ToString(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        string str = Convert.ToString(XLua.LuaDLL.Lua.xlua_touint(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        string str = Convert.ToString(XLua.LuaDLL.Lua.lua_toint64(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isuint64(L, 1)) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        string str = Convert.ToString(XLua.LuaDLL.Lua.lua_touint64(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        string str = Convert.ToString((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        string str = Convert.ToString(XLua.LuaDLL.Lua.lua_tonumber(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        string str = Convert.ToString(objectTranslator.GetObject(L, 1, typeof (object)), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || objectTranslator.IsDecimal(L, 1)) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        Decimal val;
        objectTranslator.Get(L, 1, out val);
        IFormatProvider provider = (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider));
        string str = Convert.ToString(val, provider);
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<DateTime>(L, 1) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        IFormatProvider provider = (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider));
        string str = Convert.ToString(v, provider);
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_76;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          string str = Convert.ToString(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
          XLua.LuaDLL.Lua.lua_pushstring(L, str);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_76:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToString!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToBase64String_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        string base64String = Convert.ToBase64String(XLua.LuaDLL.Lua.lua_tobytes(L, 1));
        XLua.LuaDLL.Lua.lua_pushstring(L, base64String);
        return 1;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        byte[] inArray = XLua.LuaDLL.Lua.lua_tobytes(L, 1);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int offset = num2;
        int length = num3;
        string base64String = Convert.ToBase64String(inArray, offset, length);
        XLua.LuaDLL.Lua.lua_pushstring(L, base64String);
        return 1;
      }
      if (num1 == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Base64FormattingOptions>(L, 2))
      {
        byte[] inArray = XLua.LuaDLL.Lua.lua_tobytes(L, 1);
        Base64FormattingOptions v;
        objectTranslator.Get<Base64FormattingOptions>(L, 2, out v);
        int options = (int) v;
        string base64String = Convert.ToBase64String(inArray, (Base64FormattingOptions) options);
        XLua.LuaDLL.Lua.lua_pushstring(L, base64String);
        return 1;
      }
      if (num1 == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_14;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (objectTranslator.Assignable<Base64FormattingOptions>(L, 4))
            {
              byte[] inArray = XLua.LuaDLL.Lua.lua_tobytes(L, 1);
              int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
              int num5 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              Base64FormattingOptions v;
              objectTranslator.Get<Base64FormattingOptions>(L, 4, out v);
              int offset = num4;
              int length = num5;
              int options = (int) v;
              string base64String = Convert.ToBase64String(inArray, offset, length, (Base64FormattingOptions) options);
              XLua.LuaDLL.Lua.lua_pushstring(L, base64String);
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
label_14:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToBase64String!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToBase64CharArray_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 5 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<char[]>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        byte[] inArray = XLua.LuaDLL.Lua.lua_tobytes(L, 1);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        char[] chArray = (char[]) objectTranslator.GetObject(L, 4, typeof (char[]));
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        int offsetIn = num2;
        int length = num3;
        char[] outArray = chArray;
        int offsetOut = num4;
        int base64CharArray = Convert.ToBase64CharArray(inArray, offsetIn, length, outArray, offsetOut);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, base64CharArray);
        return 1;
      }
      if (num1 == 6)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (objectTranslator.Assignable<char[]>(L, 4))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                if (objectTranslator.Assignable<Base64FormattingOptions>(L, 6))
                {
                  byte[] inArray = XLua.LuaDLL.Lua.lua_tobytes(L, 1);
                  int num5 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
                  int num6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
                  char[] chArray = (char[]) objectTranslator.GetObject(L, 4, typeof (char[]));
                  int num7 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
                  Base64FormattingOptions v;
                  objectTranslator.Get<Base64FormattingOptions>(L, 6, out v);
                  int offsetIn = num5;
                  int length = num6;
                  char[] outArray = chArray;
                  int offsetOut = num7;
                  int options = (int) v;
                  int base64CharArray = Convert.ToBase64CharArray(inArray, offsetIn, length, outArray, offsetOut, (Base64FormattingOptions) options);
                  XLua.LuaDLL.Lua.xlua_pushinteger(L, base64CharArray);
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
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Convert.ToBase64CharArray!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FromBase64String_xlua_st_(IntPtr L)
  {
    try
    {
      byte[] str = Convert.FromBase64String(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FromBase64CharArray_xlua_st_(IntPtr L)
  {
    try
    {
      char[] inArray = (char[]) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (char[]));
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int offset = num1;
      int length = num2;
      byte[] str = Convert.FromBase64CharArray(inArray, offset, length);
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
