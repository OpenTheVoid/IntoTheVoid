// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.SystemDateTimeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Globalization;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class SystemDateTimeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (DateTime);
    Utils.BeginObjectRegister(type, L, translator, 5, 27, 13, 0);
    Utils.RegisterFunc(L, -4, "__add", new lua_CSFunction(SystemDateTimeWrap.__AddMeta));
    Utils.RegisterFunc(L, -4, "__sub", new lua_CSFunction(SystemDateTimeWrap.__SubMeta));
    Utils.RegisterFunc(L, -4, "__eq", new lua_CSFunction(SystemDateTimeWrap.__EqMeta));
    Utils.RegisterFunc(L, -4, "__lt", new lua_CSFunction(SystemDateTimeWrap.__LTMeta));
    Utils.RegisterFunc(L, -4, "__le", new lua_CSFunction(SystemDateTimeWrap.__LEMeta));
    Utils.RegisterFunc(L, -3, "Add", new lua_CSFunction(SystemDateTimeWrap._m_Add));
    Utils.RegisterFunc(L, -3, "AddDays", new lua_CSFunction(SystemDateTimeWrap._m_AddDays));
    Utils.RegisterFunc(L, -3, "AddHours", new lua_CSFunction(SystemDateTimeWrap._m_AddHours));
    Utils.RegisterFunc(L, -3, "AddMilliseconds", new lua_CSFunction(SystemDateTimeWrap._m_AddMilliseconds));
    Utils.RegisterFunc(L, -3, "AddMinutes", new lua_CSFunction(SystemDateTimeWrap._m_AddMinutes));
    Utils.RegisterFunc(L, -3, "AddMonths", new lua_CSFunction(SystemDateTimeWrap._m_AddMonths));
    Utils.RegisterFunc(L, -3, "AddSeconds", new lua_CSFunction(SystemDateTimeWrap._m_AddSeconds));
    Utils.RegisterFunc(L, -3, "AddTicks", new lua_CSFunction(SystemDateTimeWrap._m_AddTicks));
    Utils.RegisterFunc(L, -3, "AddYears", new lua_CSFunction(SystemDateTimeWrap._m_AddYears));
    Utils.RegisterFunc(L, -3, "CompareTo", new lua_CSFunction(SystemDateTimeWrap._m_CompareTo));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(SystemDateTimeWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "IsDaylightSavingTime", new lua_CSFunction(SystemDateTimeWrap._m_IsDaylightSavingTime));
    Utils.RegisterFunc(L, -3, "ToBinary", new lua_CSFunction(SystemDateTimeWrap._m_ToBinary));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(SystemDateTimeWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "Subtract", new lua_CSFunction(SystemDateTimeWrap._m_Subtract));
    Utils.RegisterFunc(L, -3, "ToOADate", new lua_CSFunction(SystemDateTimeWrap._m_ToOADate));
    Utils.RegisterFunc(L, -3, "ToFileTime", new lua_CSFunction(SystemDateTimeWrap._m_ToFileTime));
    Utils.RegisterFunc(L, -3, "ToFileTimeUtc", new lua_CSFunction(SystemDateTimeWrap._m_ToFileTimeUtc));
    Utils.RegisterFunc(L, -3, "ToLocalTime", new lua_CSFunction(SystemDateTimeWrap._m_ToLocalTime));
    Utils.RegisterFunc(L, -3, "ToLongDateString", new lua_CSFunction(SystemDateTimeWrap._m_ToLongDateString));
    Utils.RegisterFunc(L, -3, "ToLongTimeString", new lua_CSFunction(SystemDateTimeWrap._m_ToLongTimeString));
    Utils.RegisterFunc(L, -3, "ToShortDateString", new lua_CSFunction(SystemDateTimeWrap._m_ToShortDateString));
    Utils.RegisterFunc(L, -3, "ToShortTimeString", new lua_CSFunction(SystemDateTimeWrap._m_ToShortTimeString));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(SystemDateTimeWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "ToUniversalTime", new lua_CSFunction(SystemDateTimeWrap._m_ToUniversalTime));
    Utils.RegisterFunc(L, -3, "GetDateTimeFormats", new lua_CSFunction(SystemDateTimeWrap._m_GetDateTimeFormats));
    Utils.RegisterFunc(L, -3, "GetTypeCode", new lua_CSFunction(SystemDateTimeWrap._m_GetTypeCode));
    Utils.RegisterFunc(L, -2, "Date", new lua_CSFunction(SystemDateTimeWrap._g_get_Date));
    Utils.RegisterFunc(L, -2, "Day", new lua_CSFunction(SystemDateTimeWrap._g_get_Day));
    Utils.RegisterFunc(L, -2, "DayOfWeek", new lua_CSFunction(SystemDateTimeWrap._g_get_DayOfWeek));
    Utils.RegisterFunc(L, -2, "DayOfYear", new lua_CSFunction(SystemDateTimeWrap._g_get_DayOfYear));
    Utils.RegisterFunc(L, -2, "Hour", new lua_CSFunction(SystemDateTimeWrap._g_get_Hour));
    Utils.RegisterFunc(L, -2, "Kind", new lua_CSFunction(SystemDateTimeWrap._g_get_Kind));
    Utils.RegisterFunc(L, -2, "Millisecond", new lua_CSFunction(SystemDateTimeWrap._g_get_Millisecond));
    Utils.RegisterFunc(L, -2, "Minute", new lua_CSFunction(SystemDateTimeWrap._g_get_Minute));
    Utils.RegisterFunc(L, -2, "Month", new lua_CSFunction(SystemDateTimeWrap._g_get_Month));
    Utils.RegisterFunc(L, -2, "Second", new lua_CSFunction(SystemDateTimeWrap._g_get_Second));
    Utils.RegisterFunc(L, -2, "Ticks", new lua_CSFunction(SystemDateTimeWrap._g_get_Ticks));
    Utils.RegisterFunc(L, -2, "TimeOfDay", new lua_CSFunction(SystemDateTimeWrap._g_get_TimeOfDay));
    Utils.RegisterFunc(L, -2, "Year", new lua_CSFunction(SystemDateTimeWrap._g_get_Year));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(SystemDateTimeWrap.__CreateInstance), 17, 3, 0);
    Utils.RegisterFunc(L, -4, "Compare", new lua_CSFunction(SystemDateTimeWrap._m_Compare_xlua_st_));
    Utils.RegisterFunc(L, -4, "DaysInMonth", new lua_CSFunction(SystemDateTimeWrap._m_DaysInMonth_xlua_st_));
    Utils.RegisterFunc(L, -4, "Equals", new lua_CSFunction(SystemDateTimeWrap._m_Equals_xlua_st_));
    Utils.RegisterFunc(L, -4, "FromBinary", new lua_CSFunction(SystemDateTimeWrap._m_FromBinary_xlua_st_));
    Utils.RegisterFunc(L, -4, "FromFileTime", new lua_CSFunction(SystemDateTimeWrap._m_FromFileTime_xlua_st_));
    Utils.RegisterFunc(L, -4, "FromFileTimeUtc", new lua_CSFunction(SystemDateTimeWrap._m_FromFileTimeUtc_xlua_st_));
    Utils.RegisterFunc(L, -4, "FromOADate", new lua_CSFunction(SystemDateTimeWrap._m_FromOADate_xlua_st_));
    Utils.RegisterFunc(L, -4, "SpecifyKind", new lua_CSFunction(SystemDateTimeWrap._m_SpecifyKind_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsLeapYear", new lua_CSFunction(SystemDateTimeWrap._m_IsLeapYear_xlua_st_));
    Utils.RegisterFunc(L, -4, "Parse", new lua_CSFunction(SystemDateTimeWrap._m_Parse_xlua_st_));
    Utils.RegisterFunc(L, -4, "ParseExact", new lua_CSFunction(SystemDateTimeWrap._m_ParseExact_xlua_st_));
    Utils.RegisterFunc(L, -4, "TryParse", new lua_CSFunction(SystemDateTimeWrap._m_TryParse_xlua_st_));
    Utils.RegisterFunc(L, -4, "TryParseExact", new lua_CSFunction(SystemDateTimeWrap._m_TryParseExact_xlua_st_));
    Utils.RegisterObject(L, translator, -4, "MinValue", (object) DateTime.MinValue);
    Utils.RegisterObject(L, translator, -4, "MaxValue", (object) DateTime.MaxValue);
    Utils.RegisterObject(L, translator, -4, "UnixEpoch", (object) DateTime.UnixEpoch);
    Utils.RegisterFunc(L, -2, "Now", new lua_CSFunction(SystemDateTimeWrap._g_get_Now));
    Utils.RegisterFunc(L, -2, "Today", new lua_CSFunction(SystemDateTimeWrap._g_get_Today));
    Utils.RegisterFunc(L, -2, "UtcNow", new lua_CSFunction(SystemDateTimeWrap._g_get_UtcNow));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) || XLua.LuaDLL.Lua.lua_isint64(L, 2)))
      {
        DateTime o = new DateTime(XLua.LuaDLL.Lua.lua_toint64(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) || XLua.LuaDLL.Lua.lua_isint64(L, 2)) && objectTranslator.Assignable<DateTimeKind>(L, 3))
      {
        long ticks = XLua.LuaDLL.Lua.lua_toint64(L, 2);
        DateTimeKind v;
        objectTranslator.Get<DateTimeKind>(L, 3, out v);
        DateTime o = new DateTime(ticks, v);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        DateTime o = new DateTime(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), XLua.LuaDLL.Lua.xlua_tointeger(L, 3), XLua.LuaDLL.Lua.xlua_tointeger(L, 4));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<Calendar>(L, 5))
      {
        DateTime o = new DateTime(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), XLua.LuaDLL.Lua.xlua_tointeger(L, 3), XLua.LuaDLL.Lua.xlua_tointeger(L, 4), (Calendar) objectTranslator.GetObject(L, 5, typeof (Calendar)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 7 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        DateTime o = new DateTime(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), XLua.LuaDLL.Lua.xlua_tointeger(L, 3), XLua.LuaDLL.Lua.xlua_tointeger(L, 4), XLua.LuaDLL.Lua.xlua_tointeger(L, 5), XLua.LuaDLL.Lua.xlua_tointeger(L, 6), XLua.LuaDLL.Lua.xlua_tointeger(L, 7));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 8 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7) && objectTranslator.Assignable<DateTimeKind>(L, 8))
      {
        int year = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int month = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int day = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int hour = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        int minute = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
        int second = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
        DateTimeKind v;
        objectTranslator.Get<DateTimeKind>(L, 8, out v);
        DateTime o = new DateTime(year, month, day, hour, minute, second, v);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 8 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7) && objectTranslator.Assignable<Calendar>(L, 8))
      {
        DateTime o = new DateTime(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), XLua.LuaDLL.Lua.xlua_tointeger(L, 3), XLua.LuaDLL.Lua.xlua_tointeger(L, 4), XLua.LuaDLL.Lua.xlua_tointeger(L, 5), XLua.LuaDLL.Lua.xlua_tointeger(L, 6), XLua.LuaDLL.Lua.xlua_tointeger(L, 7), (Calendar) objectTranslator.GetObject(L, 8, typeof (Calendar)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 8 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 8))
      {
        DateTime o = new DateTime(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), XLua.LuaDLL.Lua.xlua_tointeger(L, 3), XLua.LuaDLL.Lua.xlua_tointeger(L, 4), XLua.LuaDLL.Lua.xlua_tointeger(L, 5), XLua.LuaDLL.Lua.xlua_tointeger(L, 6), XLua.LuaDLL.Lua.xlua_tointeger(L, 7), XLua.LuaDLL.Lua.xlua_tointeger(L, 8));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 9 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 8) && objectTranslator.Assignable<DateTimeKind>(L, 9))
      {
        int year = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int month = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int day = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int hour = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        int minute = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
        int second = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
        int millisecond = XLua.LuaDLL.Lua.xlua_tointeger(L, 8);
        DateTimeKind v;
        objectTranslator.Get<DateTimeKind>(L, 9, out v);
        DateTime o = new DateTime(year, month, day, hour, minute, second, millisecond, v);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 9 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 8) && objectTranslator.Assignable<Calendar>(L, 9))
      {
        DateTime o = new DateTime(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), XLua.LuaDLL.Lua.xlua_tointeger(L, 3), XLua.LuaDLL.Lua.xlua_tointeger(L, 4), XLua.LuaDLL.Lua.xlua_tointeger(L, 5), XLua.LuaDLL.Lua.xlua_tointeger(L, 6), XLua.LuaDLL.Lua.xlua_tointeger(L, 7), XLua.LuaDLL.Lua.xlua_tointeger(L, 8), (Calendar) objectTranslator.GetObject(L, 9, typeof (Calendar)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 10 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 8) && objectTranslator.Assignable<Calendar>(L, 9) && objectTranslator.Assignable<DateTimeKind>(L, 10))
      {
        int year = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int month = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int day = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int hour = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        int minute = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
        int second = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
        int millisecond = XLua.LuaDLL.Lua.xlua_tointeger(L, 8);
        Calendar calendar = (Calendar) objectTranslator.GetObject(L, 9, typeof (Calendar));
        DateTimeKind v;
        objectTranslator.Get<DateTimeKind>(L, 10, out v);
        DateTime o = new DateTime(year, month, day, hour, minute, second, millisecond, calendar, v);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        objectTranslator.Push(L, (object) new DateTime());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.DateTime constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __AddMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<DateTime>(L, 1))
      {
        if (objectTranslator.Assignable<TimeSpan>(L, 2))
        {
          DateTime v1;
          objectTranslator.Get<DateTime>(L, 1, out v1);
          TimeSpan v2;
          objectTranslator.Get<TimeSpan>(L, 2, out v2);
          objectTranslator.Push(L, (object) (v1 + v2));
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of + operator, need System.DateTime!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __SubMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<DateTime>(L, 1) && objectTranslator.Assignable<TimeSpan>(L, 2))
      {
        DateTime v1;
        objectTranslator.Get<DateTime>(L, 1, out v1);
        TimeSpan v2;
        objectTranslator.Get<TimeSpan>(L, 2, out v2);
        objectTranslator.Push(L, (object) (v1 - v2));
        return 1;
      }
      if (objectTranslator.Assignable<DateTime>(L, 1))
      {
        if (objectTranslator.Assignable<DateTime>(L, 2))
        {
          DateTime v3;
          objectTranslator.Get<DateTime>(L, 1, out v3);
          DateTime v4;
          objectTranslator.Get<DateTime>(L, 2, out v4);
          objectTranslator.Push(L, (object) (v3 - v4));
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of - operator, need System.DateTime!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __EqMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<DateTime>(L, 1))
      {
        if (objectTranslator.Assignable<DateTime>(L, 2))
        {
          DateTime v1;
          objectTranslator.Get<DateTime>(L, 1, out v1);
          DateTime v2;
          objectTranslator.Get<DateTime>(L, 2, out v2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, v1 == v2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of == operator, need System.DateTime!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __LTMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<DateTime>(L, 1))
      {
        if (objectTranslator.Assignable<DateTime>(L, 2))
        {
          DateTime v1;
          objectTranslator.Get<DateTime>(L, 1, out v1);
          DateTime v2;
          objectTranslator.Get<DateTime>(L, 2, out v2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, v1 < v2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of < operator, need System.DateTime!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __LEMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<DateTime>(L, 1))
      {
        if (objectTranslator.Assignable<DateTime>(L, 2))
        {
          DateTime v1;
          objectTranslator.Get<DateTime>(L, 1, out v1);
          DateTime v2;
          objectTranslator.Get<DateTime>(L, 2, out v2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, v1 <= v2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of <= operator, need System.DateTime!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Add(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v1;
      objectTranslator.Get<DateTime>(L, 1, out v1);
      TimeSpan v2;
      objectTranslator.Get<TimeSpan>(L, 2, out v2);
      DateTime o = v1.Add(v2);
      objectTranslator.Push(L, (object) o);
      objectTranslator.Update(L, 1, (object) v1);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddDays(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      double num = XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      DateTime o = v.AddDays(num);
      objectTranslator.Push(L, (object) o);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddHours(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      double num = XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      DateTime o = v.AddHours(num);
      objectTranslator.Push(L, (object) o);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddMilliseconds(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      double num = XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      DateTime o = v.AddMilliseconds(num);
      objectTranslator.Push(L, (object) o);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddMinutes(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      double num = XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      DateTime o = v.AddMinutes(num);
      objectTranslator.Push(L, (object) o);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddMonths(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      int months = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      DateTime o = v.AddMonths(months);
      objectTranslator.Push(L, (object) o);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddSeconds(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      double num = XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      DateTime o = v.AddSeconds(num);
      objectTranslator.Push(L, (object) o);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddTicks(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      long num = XLua.LuaDLL.Lua.lua_toint64(L, 2);
      DateTime o = v.AddTicks(num);
      objectTranslator.Push(L, (object) o);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddYears(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      int num = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      DateTime o = v.AddYears(num);
      objectTranslator.Push(L, (object) o);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Compare_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v1;
      objectTranslator.Get<DateTime>(L, 1, out v1);
      DateTime v2;
      objectTranslator.Get<DateTime>(L, 2, out v2);
      int num = DateTime.Compare(v1, v2);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CompareTo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v1;
      objectTranslator.Get<DateTime>(L, 1, out v1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object obj = objectTranslator.GetObject(L, 2, typeof (object));
        int num2 = v1.CompareTo(obj);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        objectTranslator.Update(L, 1, (object) v1);
        return 1;
      }
      if (num1 == 2)
      {
        if (objectTranslator.Assignable<DateTime>(L, 2))
        {
          DateTime v2;
          objectTranslator.Get<DateTime>(L, 2, out v2);
          int num3 = v1.CompareTo(v2);
          XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
          objectTranslator.Update(L, 1, (object) v1);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.DateTime.CompareTo!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DaysInMonth_xlua_st_(IntPtr L)
  {
    try
    {
      int num = DateTime.DaysInMonth(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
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
      DateTime v1;
      objectTranslator.Get<DateTime>(L, 1, out v1);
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
        if (objectTranslator.Assignable<DateTime>(L, 2))
        {
          DateTime v2;
          objectTranslator.Get<DateTime>(L, 2, out v2);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.DateTime.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Equals_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v1;
      objectTranslator.Get<DateTime>(L, 1, out v1);
      DateTime v2;
      objectTranslator.Get<DateTime>(L, 2, out v2);
      bool stackPos = DateTime.Equals(v1, v2);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FromBinary_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime dateTime = DateTime.FromBinary(XLua.LuaDLL.Lua.lua_toint64(L, 1));
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) dateTime;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FromFileTime_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime dateTime = DateTime.FromFileTime(XLua.LuaDLL.Lua.lua_toint64(L, 1));
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) dateTime;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FromFileTimeUtc_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime dateTime = DateTime.FromFileTimeUtc(XLua.LuaDLL.Lua.lua_toint64(L, 1));
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) dateTime;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FromOADate_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime dateTime = DateTime.FromOADate(XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) dateTime;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsDaylightSavingTime(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      bool stackPos = v.IsDaylightSavingTime();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SpecifyKind_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v1;
      objectTranslator.Get<DateTime>(L, 1, out v1);
      DateTimeKind v2;
      objectTranslator.Get<DateTimeKind>(L, 2, out v2);
      DateTime o = DateTime.SpecifyKind(v1, v2);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToBinary(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      long binary = v.ToBinary();
      XLua.LuaDLL.Lua.lua_pushint64(L, binary);
      objectTranslator.Update(L, 1, (object) v);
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
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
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
  private static int _m_IsLeapYear_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = DateTime.IsLeapYear(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Parse_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        DateTime o = DateTime.Parse(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        DateTime o = DateTime.Parse(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_11;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          if (objectTranslator.Assignable<DateTimeStyles>(L, 3))
          {
            string s = XLua.LuaDLL.Lua.lua_tostring(L, 1);
            IFormatProvider formatProvider = (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider));
            DateTimeStyles v;
            objectTranslator.Get<DateTimeStyles>(L, 3, out v);
            IFormatProvider provider = formatProvider;
            int styles = (int) v;
            DateTime o = DateTime.Parse(s, provider, (DateTimeStyles) styles);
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
label_11:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.DateTime.Parse!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ParseExact_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IFormatProvider>(L, 3))
      {
        string s = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        IFormatProvider formatProvider = (IFormatProvider) objectTranslator.GetObject(L, 3, typeof (IFormatProvider));
        string format = str;
        IFormatProvider provider = formatProvider;
        DateTime exact = DateTime.ParseExact(s, format, provider);
        objectTranslator.Push(L, (object) exact);
        return 1;
      }
      if (num == 4 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IFormatProvider>(L, 3) && objectTranslator.Assignable<DateTimeStyles>(L, 4))
      {
        string s = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        IFormatProvider formatProvider = (IFormatProvider) objectTranslator.GetObject(L, 3, typeof (IFormatProvider));
        DateTimeStyles v;
        objectTranslator.Get<DateTimeStyles>(L, 4, out v);
        string format = str;
        IFormatProvider provider = formatProvider;
        int style = (int) v;
        DateTime exact = DateTime.ParseExact(s, format, provider, (DateTimeStyles) style);
        objectTranslator.Push(L, (object) exact);
        return 1;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (objectTranslator.Assignable<string[]>(L, 2))
        {
          if (objectTranslator.Assignable<IFormatProvider>(L, 3))
          {
            if (objectTranslator.Assignable<DateTimeStyles>(L, 4))
            {
              string s = XLua.LuaDLL.Lua.lua_tostring(L, 1);
              string[] strArray = (string[]) objectTranslator.GetObject(L, 2, typeof (string[]));
              IFormatProvider formatProvider = (IFormatProvider) objectTranslator.GetObject(L, 3, typeof (IFormatProvider));
              DateTimeStyles v;
              objectTranslator.Get<DateTimeStyles>(L, 4, out v);
              string[] formats = strArray;
              IFormatProvider provider = formatProvider;
              int style = (int) v;
              DateTime exact = DateTime.ParseExact(s, formats, provider, (DateTimeStyles) style);
              objectTranslator.Push(L, (object) exact);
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
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.DateTime.ParseExact!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Subtract(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v1;
      objectTranslator.Get<DateTime>(L, 1, out v1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<DateTime>(L, 2))
      {
        DateTime v2;
        objectTranslator.Get<DateTime>(L, 2, out v2);
        TimeSpan o = v1.Subtract(v2);
        objectTranslator.Push(L, (object) o);
        objectTranslator.Update(L, 1, (object) v1);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<TimeSpan>(L, 2))
        {
          TimeSpan v3;
          objectTranslator.Get<TimeSpan>(L, 2, out v3);
          DateTime o = v1.Subtract(v3);
          objectTranslator.Push(L, (object) o);
          objectTranslator.Update(L, 1, (object) v1);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.DateTime.Subtract!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToOADate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      double oaDate = v.ToOADate();
      XLua.LuaDLL.Lua.lua_pushnumber(L, oaDate);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToFileTime(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      long fileTime = v.ToFileTime();
      XLua.LuaDLL.Lua.lua_pushint64(L, fileTime);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToFileTimeUtc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      long fileTimeUtc = v.ToFileTimeUtc();
      XLua.LuaDLL.Lua.lua_pushint64(L, fileTimeUtc);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToLocalTime(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      DateTime localTime = v.ToLocalTime();
      objectTranslator.Push(L, (object) localTime);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToLongDateString(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      string longDateString = v.ToLongDateString();
      XLua.LuaDLL.Lua.lua_pushstring(L, longDateString);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToLongTimeString(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      string longTimeString = v.ToLongTimeString();
      XLua.LuaDLL.Lua.lua_pushstring(L, longTimeString);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToShortDateString(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      string shortDateString = v.ToShortDateString();
      XLua.LuaDLL.Lua.lua_pushstring(L, shortDateString);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToShortTimeString(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      string shortTimeString = v.ToShortTimeString();
      XLua.LuaDLL.Lua.lua_pushstring(L, shortTimeString);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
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
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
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
      if (num == 2 && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        IFormatProvider provider = (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider));
        string str = v.ToString(provider);
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.Update(L, 1, (object) v);
        return 1;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 3))
        {
          string format = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          IFormatProvider provider = (IFormatProvider) objectTranslator.GetObject(L, 3, typeof (IFormatProvider));
          string str = v.ToString(format, provider);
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
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.DateTime.ToString!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToUniversalTime(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      DateTime universalTime = v.ToUniversalTime();
      objectTranslator.Push(L, (object) universalTime);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TryParse_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        DateTime result;
        bool stackPos = DateTime.TryParse(XLua.LuaDLL.Lua.lua_tostring(L, 1), out result);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        objectTranslator.Push(L, (object) result);
        return 2;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 2))
        {
          if (objectTranslator.Assignable<DateTimeStyles>(L, 3))
          {
            string s = XLua.LuaDLL.Lua.lua_tostring(L, 1);
            IFormatProvider formatProvider = (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider));
            DateTimeStyles v;
            objectTranslator.Get<DateTimeStyles>(L, 3, out v);
            IFormatProvider provider = formatProvider;
            int styles = (int) v;
            DateTime o = default;
            ref DateTime local = ref o;
            bool stackPos = DateTime.TryParse(s, provider, (DateTimeStyles) styles, out local);
            XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
            objectTranslator.Push(L, (object) o);
            return 2;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.DateTime.TryParse!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TryParseExact_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IFormatProvider>(L, 3) && objectTranslator.Assignable<DateTimeStyles>(L, 4))
      {
        string s = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        IFormatProvider formatProvider = (IFormatProvider) objectTranslator.GetObject(L, 3, typeof (IFormatProvider));
        DateTimeStyles v;
        objectTranslator.Get<DateTimeStyles>(L, 4, out v);
        string format = str;
        IFormatProvider provider = formatProvider;
        int style = (int) v;
        DateTime o = default;
        ref DateTime local = ref o;
        bool exact = DateTime.TryParseExact(s, format, provider, (DateTimeStyles) style, out local);
        XLua.LuaDLL.Lua.lua_pushboolean(L, exact);
        objectTranslator.Push(L, (object) o);
        return 2;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_10;
        }
        if (objectTranslator.Assignable<string[]>(L, 2))
        {
          if (objectTranslator.Assignable<IFormatProvider>(L, 3))
          {
            if (objectTranslator.Assignable<DateTimeStyles>(L, 4))
            {
              string s = XLua.LuaDLL.Lua.lua_tostring(L, 1);
              string[] strArray = (string[]) objectTranslator.GetObject(L, 2, typeof (string[]));
              IFormatProvider formatProvider = (IFormatProvider) objectTranslator.GetObject(L, 3, typeof (IFormatProvider));
              DateTimeStyles v;
              objectTranslator.Get<DateTimeStyles>(L, 4, out v);
              string[] formats = strArray;
              IFormatProvider provider = formatProvider;
              int style = (int) v;
              DateTime o = default;
              ref DateTime local = ref o;
              bool exact = DateTime.TryParseExact(s, formats, provider, (DateTimeStyles) style, out local);
              XLua.LuaDLL.Lua.lua_pushboolean(L, exact);
              objectTranslator.Push(L, (object) o);
              return 2;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.DateTime.TryParseExact!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDateTimeFormats(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1)
      {
        string[] dateTimeFormats = v.GetDateTimeFormats();
        objectTranslator.Push(L, (object) dateTimeFormats);
        objectTranslator.Update(L, 1, (object) v);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        char format = (char) XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        string[] dateTimeFormats = v.GetDateTimeFormats(format);
        objectTranslator.Push(L, (object) dateTimeFormats);
        objectTranslator.Update(L, 1, (object) v);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<IFormatProvider>(L, 2))
      {
        IFormatProvider provider = (IFormatProvider) objectTranslator.GetObject(L, 2, typeof (IFormatProvider));
        string[] dateTimeFormats = v.GetDateTimeFormats(provider);
        objectTranslator.Push(L, (object) dateTimeFormats);
        objectTranslator.Update(L, 1, (object) v);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<IFormatProvider>(L, 3))
          {
            char format = (char) XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
            IFormatProvider provider = (IFormatProvider) objectTranslator.GetObject(L, 3, typeof (IFormatProvider));
            string[] dateTimeFormats = v.GetDateTimeFormats(format, provider);
            objectTranslator.Push(L, (object) dateTimeFormats);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.DateTime.GetDateTimeFormats!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTypeCode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      TypeCode typeCode = v.GetTypeCode();
      objectTranslator.Push(L, (object) typeCode);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Date(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      objectTranslator.Push(L, (object) v.Date);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Day(IntPtr L)
  {
    try
    {
      DateTime v;
      ObjectTranslatorPool.Instance.Find(L).Get<DateTime>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.Day);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DayOfWeek(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      objectTranslator.Push(L, (object) v.DayOfWeek);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DayOfYear(IntPtr L)
  {
    try
    {
      DateTime v;
      ObjectTranslatorPool.Instance.Find(L).Get<DateTime>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.DayOfYear);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Hour(IntPtr L)
  {
    try
    {
      DateTime v;
      ObjectTranslatorPool.Instance.Find(L).Get<DateTime>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.Hour);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Kind(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      objectTranslator.Push(L, (object) v.Kind);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Millisecond(IntPtr L)
  {
    try
    {
      DateTime v;
      ObjectTranslatorPool.Instance.Find(L).Get<DateTime>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.Millisecond);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Minute(IntPtr L)
  {
    try
    {
      DateTime v;
      ObjectTranslatorPool.Instance.Find(L).Get<DateTime>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.Minute);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Month(IntPtr L)
  {
    try
    {
      DateTime v;
      ObjectTranslatorPool.Instance.Find(L).Get<DateTime>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.Month);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Now(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) DateTime.Now);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Second(IntPtr L)
  {
    try
    {
      DateTime v;
      ObjectTranslatorPool.Instance.Find(L).Get<DateTime>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.Second);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Ticks(IntPtr L)
  {
    try
    {
      DateTime v;
      ObjectTranslatorPool.Instance.Find(L).Get<DateTime>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushint64(L, v.Ticks);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TimeOfDay(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime v;
      objectTranslator.Get<DateTime>(L, 1, out v);
      objectTranslator.Push(L, (object) v.TimeOfDay);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Today(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) DateTime.Today);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Year(IntPtr L)
  {
    try
    {
      DateTime v;
      ObjectTranslatorPool.Instance.Find(L).Get<DateTime>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.Year);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UtcNow(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) DateTime.UtcNow);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
