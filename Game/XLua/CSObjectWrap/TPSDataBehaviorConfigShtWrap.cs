// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataBehaviorConfigShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataBehaviorConfigShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (BehaviorConfigSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 11, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataBehaviorConfigShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataBehaviorConfigShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataBehaviorConfigShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "BehaviorTemp", new lua_CSFunction(TPSDataBehaviorConfigShtWrap._g_get_BehaviorTemp));
    Utils.RegisterFunc(L, -2, "PortalRange", new lua_CSFunction(TPSDataBehaviorConfigShtWrap._g_get_PortalRange));
    Utils.RegisterFunc(L, -2, "PortalSpeed", new lua_CSFunction(TPSDataBehaviorConfigShtWrap._g_get_PortalSpeed));
    Utils.RegisterFunc(L, -2, "NoTokenBehavior", new lua_CSFunction(TPSDataBehaviorConfigShtWrap._g_get_NoTokenBehavior));
    Utils.RegisterFunc(L, -2, "NoTokenMinDis", new lua_CSFunction(TPSDataBehaviorConfigShtWrap._g_get_NoTokenMinDis));
    Utils.RegisterFunc(L, -2, "NoTokenMaxDis", new lua_CSFunction(TPSDataBehaviorConfigShtWrap._g_get_NoTokenMaxDis));
    Utils.RegisterFunc(L, -2, "AimFlyBehavior", new lua_CSFunction(TPSDataBehaviorConfigShtWrap._g_get_AimFlyBehavior));
    Utils.RegisterFunc(L, -2, "LinkJumpHeight", new lua_CSFunction(TPSDataBehaviorConfigShtWrap._g_get_LinkJumpHeight));
    Utils.RegisterFunc(L, -2, "LinkJumpGravity", new lua_CSFunction(TPSDataBehaviorConfigShtWrap._g_get_LinkJumpGravity));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataBehaviorConfigShtWrap.__CreateInstance), 1, 0, 0);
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
        BehaviorConfigSht o = new BehaviorConfigSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.BehaviorConfigSht constructor!");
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
      BehaviorConfigSht csObj = (BehaviorConfigSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      BehaviorConfigSht csObj = (BehaviorConfigSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BehaviorTemp(IntPtr L)
  {
    try
    {
      BehaviorConfigSht csObj = (BehaviorConfigSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BehaviorTemp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PortalRange(IntPtr L)
  {
    try
    {
      BehaviorConfigSht csObj = (BehaviorConfigSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.PortalRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PortalSpeed(IntPtr L)
  {
    try
    {
      BehaviorConfigSht csObj = (BehaviorConfigSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.PortalSpeed);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NoTokenBehavior(IntPtr L)
  {
    try
    {
      BehaviorConfigSht csObj = (BehaviorConfigSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.NoTokenBehavior);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NoTokenMinDis(IntPtr L)
  {
    try
    {
      BehaviorConfigSht csObj = (BehaviorConfigSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.NoTokenMinDis);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NoTokenMaxDis(IntPtr L)
  {
    try
    {
      BehaviorConfigSht csObj = (BehaviorConfigSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.NoTokenMaxDis);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AimFlyBehavior(IntPtr L)
  {
    try
    {
      BehaviorConfigSht csObj = (BehaviorConfigSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AimFlyBehavior);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkJumpHeight(IntPtr L)
  {
    try
    {
      BehaviorConfigSht csObj = (BehaviorConfigSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.LinkJumpHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkJumpGravity(IntPtr L)
  {
    try
    {
      BehaviorConfigSht csObj = (BehaviorConfigSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.LinkJumpGravity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
