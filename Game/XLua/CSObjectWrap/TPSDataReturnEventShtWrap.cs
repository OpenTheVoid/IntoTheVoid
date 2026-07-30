// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataReturnEventShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataReturnEventShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ReturnEventSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 13, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataReturnEventShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataReturnEventShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "ReturnTimeType", new lua_CSFunction(TPSDataReturnEventShtWrap._g_get_ReturnTimeType));
    Utils.RegisterFunc(L, -2, "TimeVal", new lua_CSFunction(TPSDataReturnEventShtWrap._g_get_TimeVal));
    Utils.RegisterFunc(L, -2, "TimeType", new lua_CSFunction(TPSDataReturnEventShtWrap._g_get_TimeType));
    Utils.RegisterFunc(L, -2, "LastTime", new lua_CSFunction(TPSDataReturnEventShtWrap._g_get_LastTime));
    Utils.RegisterFunc(L, -2, "LastTimeType", new lua_CSFunction(TPSDataReturnEventShtWrap._g_get_LastTimeType));
    Utils.RegisterFunc(L, -2, "OnceReward", new lua_CSFunction(TPSDataReturnEventShtWrap._g_get_OnceReward));
    Utils.RegisterFunc(L, -2, "Amount", new lua_CSFunction(TPSDataReturnEventShtWrap._g_get_Amount));
    Utils.RegisterFunc(L, -2, "HaveReturnCheck", new lua_CSFunction(TPSDataReturnEventShtWrap._g_get_HaveReturnCheck));
    Utils.RegisterFunc(L, -2, "HaveReturnMission", new lua_CSFunction(TPSDataReturnEventShtWrap._g_get_HaveReturnMission));
    Utils.RegisterFunc(L, -2, "HaveReturnShop", new lua_CSFunction(TPSDataReturnEventShtWrap._g_get_HaveReturnShop));
    Utils.RegisterFunc(L, -2, "ShopCategoryType", new lua_CSFunction(TPSDataReturnEventShtWrap._g_get_ShopCategoryType));
    Utils.RegisterFunc(L, -2, "HaveReturnWelFare", new lua_CSFunction(TPSDataReturnEventShtWrap._g_get_HaveReturnWelFare));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataReturnEventShtWrap.__CreateInstance), 1, 0, 0);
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
        ReturnEventSht o = new ReturnEventSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.ReturnEventSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnAfterSerialized(IntPtr L)
  {
    try
    {
      ((EERowData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnAfterSerialized();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ID(IntPtr L)
  {
    try
    {
      ReturnEventSht csObj = (ReturnEventSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ReturnTimeType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReturnEventSht csObj = (ReturnEventSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataReturnTimeType(L, csObj.ReturnTimeType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TimeVal(IntPtr L)
  {
    try
    {
      ReturnEventSht csObj = (ReturnEventSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TimeVal);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TimeType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReturnEventSht csObj = (ReturnEventSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataTimeType(L, csObj.TimeType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LastTime(IntPtr L)
  {
    try
    {
      ReturnEventSht csObj = (ReturnEventSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LastTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LastTimeType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReturnEventSht csObj = (ReturnEventSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataTimeType(L, csObj.LastTimeType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OnceReward(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReturnEventSht csObj = (ReturnEventSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.OnceReward);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Amount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReturnEventSht csObj = (ReturnEventSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Amount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HaveReturnCheck(IntPtr L)
  {
    try
    {
      ReturnEventSht csObj = (ReturnEventSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.HaveReturnCheck);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HaveReturnMission(IntPtr L)
  {
    try
    {
      ReturnEventSht csObj = (ReturnEventSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.HaveReturnMission);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HaveReturnShop(IntPtr L)
  {
    try
    {
      ReturnEventSht csObj = (ReturnEventSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.HaveReturnShop);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShopCategoryType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReturnEventSht csObj = (ReturnEventSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataShopCategoryType(L, csObj.ShopCategoryType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HaveReturnWelFare(IntPtr L)
  {
    try
    {
      ReturnEventSht csObj = (ReturnEventSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.HaveReturnWelFare);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
