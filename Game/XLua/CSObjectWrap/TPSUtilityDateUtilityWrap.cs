// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSUtilityDateUtilityWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Utility;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSUtilityDateUtilityWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (DateUtility);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSUtilityDateUtilityWrap.__CreateInstance), 21, 0, 0);
    Utils.RegisterFunc(L, -4, "SetServerTime", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_SetServerTime_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetServerTime", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_GetServerTime_xlua_st_));
    Utils.RegisterFunc(L, -4, "DateTimeNow", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_DateTimeNow_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetTimeNow", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_GetTimeNow_xlua_st_));
    Utils.RegisterFunc(L, -4, "DateStringFrom", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_DateStringFrom_xlua_st_));
    Utils.RegisterFunc(L, -4, "DateStringFromNow", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_DateStringFromNow_xlua_st_));
    Utils.RegisterFunc(L, -4, "ConvertJavaTime", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_ConvertJavaTime_xlua_st_));
    Utils.RegisterFunc(L, -4, "ConvertDataTimeLong", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_ConvertDataTimeLong_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetDataDiffDes", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_GetDataDiffDes_xlua_st_));
    Utils.RegisterFunc(L, -4, "DateDiffByLong", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_DateDiffByLong_xlua_st_));
    Utils.RegisterFunc(L, -4, "DateDes", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_DateDes_xlua_st_));
    Utils.RegisterFunc(L, -4, "DateDiff", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_DateDiff_xlua_st_));
    Utils.RegisterFunc(L, -4, "DateDuration", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_DateDuration_xlua_st_));
    Utils.RegisterFunc(L, -4, "NowAfterDate", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_NowAfterDate_xlua_st_));
    Utils.RegisterFunc(L, -4, "NowBeforeDate", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_NowBeforeDate_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetTimeMillis", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_GetTimeMillis_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetMonthOffsetWithNow", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_GetMonthOffsetWithNow_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetHour", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_GetHour_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetMinute", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_GetMinute_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSecond", new lua_CSFunction(TPSUtilityDateUtilityWrap._m_GetSecond_xlua_st_));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        DateUtility o = new DateUtility();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Utility.DateUtility constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetServerTime_xlua_st_(IntPtr L)
  {
    try
    {
      DateUtility.SetServerTime(XLua.LuaDLL.Lua.lua_toint64(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetServerTime_xlua_st_(IntPtr L)
  {
    try
    {
      long serverTime = DateUtility.GetServerTime();
      XLua.LuaDLL.Lua.lua_pushint64(L, serverTime);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DateTimeNow_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime dateTime = DateUtility.DateTimeNow();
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
  private static int _m_GetTimeNow_xlua_st_(IntPtr L)
  {
    try
    {
      string timeNow = DateUtility.GetTimeNow();
      XLua.LuaDLL.Lua.lua_pushstring(L, timeNow);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DateStringFrom_xlua_st_(IntPtr L)
  {
    try
    {
      string str = DateUtility.DateStringFrom(XLua.LuaDLL.Lua.lua_toint64(L, 1), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DateStringFromNow_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<DateTime>(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        bool userHour = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        string str = DateUtility.DateStringFromNow(v, userHour);
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 1)
      {
        if (objectTranslator.Assignable<DateTime>(L, 1))
        {
          DateTime v;
          objectTranslator.Get<DateTime>(L, 1, out v);
          string str = DateUtility.DateStringFromNow(v);
          XLua.LuaDLL.Lua.lua_pushstring(L, str);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Utility.DateUtility.DateStringFromNow!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ConvertJavaTime_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DateTime dateTime = DateUtility.ConvertJavaTime(XLua.LuaDLL.Lua.lua_toint64(L, 1));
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
  private static int _m_ConvertDataTimeLong_xlua_st_(IntPtr L)
  {
    try
    {
      long n = DateUtility.ConvertDataTimeLong();
      XLua.LuaDLL.Lua.lua_pushint64(L, n);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDataDiffDes_xlua_st_(IntPtr L)
  {
    try
    {
      string dataDiffDes = DateUtility.GetDataDiffDes(XLua.LuaDLL.Lua.lua_toint64(L, 1), XLua.LuaDLL.Lua.lua_toint64(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, dataDiffDes);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DateDiffByLong_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TimeDuration timeDuration = DateUtility.DateDiffByLong(XLua.LuaDLL.Lua.lua_toint64(L, 1), XLua.LuaDLL.Lua.lua_toint64(L, 2));
      IntPtr L1 = L;
      TimeDuration o = timeDuration;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DateDes_xlua_st_(IntPtr L)
  {
    try
    {
      string str = DateUtility.DateDes((TimeDuration) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (TimeDuration)));
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DateDiff_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        TimeDuration o = DateUtility.DateDiff(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<DateTime>(L, 1))
        {
          if (objectTranslator.Assignable<DateTime>(L, 2))
          {
            DateTime v1;
            objectTranslator.Get<DateTime>(L, 1, out v1);
            DateTime v2;
            objectTranslator.Get<DateTime>(L, 2, out v2);
            TimeDuration o = DateUtility.DateDiff(v1, v2);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Utility.DateUtility.DateDiff!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DateDuration_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        int num2 = DateUtility.DateDuration(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 1 && objectTranslator.Assignable<DateTime>(L, 1))
      {
        DateTime v;
        objectTranslator.Get<DateTime>(L, 1, out v);
        int num3 = DateUtility.DateDuration(v);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
      if (num1 == 2)
      {
        if (objectTranslator.Assignable<DateTime>(L, 1))
        {
          if (objectTranslator.Assignable<DateTime>(L, 2))
          {
            DateTime v1;
            objectTranslator.Get<DateTime>(L, 1, out v1);
            DateTime v2;
            objectTranslator.Get<DateTime>(L, 2, out v2);
            int num4 = DateUtility.DateDuration(v1, v2);
            XLua.LuaDLL.Lua.xlua_pushinteger(L, num4);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Utility.DateUtility.DateDuration!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_NowAfterDate_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        bool stackPos = DateUtility.NowAfterDate(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 1)
      {
        if (objectTranslator.Assignable<DateTime>(L, 1))
        {
          DateTime v;
          objectTranslator.Get<DateTime>(L, 1, out v);
          bool stackPos = DateUtility.NowAfterDate(v);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Utility.DateUtility.NowAfterDate!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_NowBeforeDate_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) || XLua.LuaDLL.Lua.lua_isint64(L, 1)))
      {
        bool stackPos = DateUtility.NowBeforeDate(XLua.LuaDLL.Lua.lua_toint64(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 1)
      {
        if (objectTranslator.Assignable<DateTime>(L, 1))
        {
          DateTime v;
          objectTranslator.Get<DateTime>(L, 1, out v);
          bool stackPos = DateUtility.NowBeforeDate(v);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Utility.DateUtility.NowBeforeDate!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTimeMillis_xlua_st_(IntPtr L)
  {
    try
    {
      DateTime v;
      ObjectTranslatorPool.Instance.Find(L).Get<DateTime>(L, 1, out v);
      long timeMillis = DateUtility.GetTimeMillis(v);
      XLua.LuaDLL.Lua.lua_pushint64(L, timeMillis);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMonthOffsetWithNow_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TimeDuration monthOffsetWithNow = DateUtility.GetMonthOffsetWithNow();
      IntPtr L1 = L;
      TimeDuration o = monthOffsetWithNow;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHour_xlua_st_(IntPtr L)
  {
    try
    {
      int hour = DateUtility.GetHour((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hour);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMinute_xlua_st_(IntPtr L)
  {
    try
    {
      int minute = DateUtility.GetMinute((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, minute);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSecond_xlua_st_(IntPtr L)
  {
    try
    {
      int second = DateUtility.GetSecond((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, second);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
