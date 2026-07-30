// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataLevelRewardShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataLevelRewardShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (LevelRewardSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 6, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataLevelRewardShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataLevelRewardShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataLevelRewardShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "RewardRequirement", new lua_CSFunction(TPSDataLevelRewardShtWrap._g_get_RewardRequirement));
    Utils.RegisterFunc(L, -2, "RewardShow", new lua_CSFunction(TPSDataLevelRewardShtWrap._g_get_RewardShow));
    Utils.RegisterFunc(L, -2, "FirstReward", new lua_CSFunction(TPSDataLevelRewardShtWrap._g_get_FirstReward));
    Utils.RegisterFunc(L, -2, "FollowingReward", new lua_CSFunction(TPSDataLevelRewardShtWrap._g_get_FollowingReward));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataLevelRewardShtWrap.__CreateInstance), 1, 0, 0);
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
        LevelRewardSht o = new LevelRewardSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.LevelRewardSht constructor!");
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
      LevelRewardSht csObj = (LevelRewardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Name(IntPtr L)
  {
    try
    {
      LevelRewardSht csObj = (LevelRewardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RewardRequirement(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelRewardSht csObj = (LevelRewardSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RewardRequirement);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RewardShow(IntPtr L)
  {
    try
    {
      LevelRewardSht csObj = (LevelRewardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RewardShow);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FirstReward(IntPtr L)
  {
    try
    {
      LevelRewardSht csObj = (LevelRewardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FirstReward);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FollowingReward(IntPtr L)
  {
    try
    {
      LevelRewardSht csObj = (LevelRewardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FollowingReward);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
