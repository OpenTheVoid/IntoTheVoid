// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataReputationRankShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataReputationRankShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ReputationRankSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 3, 15, 0);
    Utils.RegisterFunc(L, -3, "GetShowNameLg", new lua_CSFunction(TPSDataReputationRankShtWrap._m_GetShowNameLg));
    Utils.RegisterFunc(L, -3, "GetDescribeLg", new lua_CSFunction(TPSDataReputationRankShtWrap._m_GetDescribeLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataReputationRankShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataReputationRankShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "ReputationType", new lua_CSFunction(TPSDataReputationRankShtWrap._g_get_ReputationType));
    Utils.RegisterFunc(L, -2, "ReputationRank", new lua_CSFunction(TPSDataReputationRankShtWrap._g_get_ReputationRank));
    Utils.RegisterFunc(L, -2, "ReputationExp", new lua_CSFunction(TPSDataReputationRankShtWrap._g_get_ReputationExp));
    Utils.RegisterFunc(L, -2, "NeedGold", new lua_CSFunction(TPSDataReputationRankShtWrap._g_get_NeedGold));
    Utils.RegisterFunc(L, -2, "NeedItem", new lua_CSFunction(TPSDataReputationRankShtWrap._g_get_NeedItem));
    Utils.RegisterFunc(L, -2, "NeedAmount", new lua_CSFunction(TPSDataReputationRankShtWrap._g_get_NeedAmount));
    Utils.RegisterFunc(L, -2, "MaxDailyReputationBase", new lua_CSFunction(TPSDataReputationRankShtWrap._g_get_MaxDailyReputationBase));
    Utils.RegisterFunc(L, -2, "Reward", new lua_CSFunction(TPSDataReputationRankShtWrap._g_get_Reward));
    Utils.RegisterFunc(L, -2, "RewardAmount", new lua_CSFunction(TPSDataReputationRankShtWrap._g_get_RewardAmount));
    Utils.RegisterFunc(L, -2, "ShowName", new lua_CSFunction(TPSDataReputationRankShtWrap._g_get_ShowName));
    Utils.RegisterFunc(L, -2, "Describe", new lua_CSFunction(TPSDataReputationRankShtWrap._g_get_Describe));
    Utils.RegisterFunc(L, -2, "BGIcon", new lua_CSFunction(TPSDataReputationRankShtWrap._g_get_BGIcon));
    Utils.RegisterFunc(L, -2, "Icon", new lua_CSFunction(TPSDataReputationRankShtWrap._g_get_Icon));
    Utils.RegisterFunc(L, -2, "City", new lua_CSFunction(TPSDataReputationRankShtWrap._g_get_City));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataReputationRankShtWrap.__CreateInstance), 1, 0, 0);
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
        ReputationRankSht o = new ReputationRankSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.ReputationRankSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showNameLg = ((ReputationRankSht) objectTranslator.FastGetCSObj(L, 1)).GetShowNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, showNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDescribeLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string describeLg = ((ReputationRankSht) objectTranslator.FastGetCSObj(L, 1)).GetDescribeLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, describeLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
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
      ReputationRankSht csObj = (ReputationRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ReputationType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReputationRankSht csObj = (ReputationRankSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataReputationType(L, csObj.ReputationType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ReputationRank(IntPtr L)
  {
    try
    {
      ReputationRankSht csObj = (ReputationRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ReputationRank);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ReputationExp(IntPtr L)
  {
    try
    {
      ReputationRankSht csObj = (ReputationRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ReputationExp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NeedGold(IntPtr L)
  {
    try
    {
      ReputationRankSht csObj = (ReputationRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.NeedGold);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NeedItem(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReputationRankSht csObj = (ReputationRankSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.NeedItem);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NeedAmount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReputationRankSht csObj = (ReputationRankSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.NeedAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxDailyReputationBase(IntPtr L)
  {
    try
    {
      ReputationRankSht csObj = (ReputationRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MaxDailyReputationBase);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Reward(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReputationRankSht csObj = (ReputationRankSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Reward);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RewardAmount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReputationRankSht csObj = (ReputationRankSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RewardAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowName(IntPtr L)
  {
    try
    {
      ReputationRankSht csObj = (ReputationRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Describe(IntPtr L)
  {
    try
    {
      ReputationRankSht csObj = (ReputationRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Describe);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BGIcon(IntPtr L)
  {
    try
    {
      ReputationRankSht csObj = (ReputationRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BGIcon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Icon(IntPtr L)
  {
    try
    {
      ReputationRankSht csObj = (ReputationRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Icon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_City(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReputationRankSht csObj = (ReputationRankSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.City);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
