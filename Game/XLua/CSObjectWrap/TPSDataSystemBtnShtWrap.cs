// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSystemBtnShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSystemBtnShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (SystemBtnSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 4, 14, 0);
    Utils.RegisterFunc(L, -3, "GetSystemNameLg", new lua_CSFunction(TPSDataSystemBtnShtWrap._m_GetSystemNameLg));
    Utils.RegisterFunc(L, -3, "GetDescribeLg", new lua_CSFunction(TPSDataSystemBtnShtWrap._m_GetDescribeLg));
    Utils.RegisterFunc(L, -3, "GetUnlockTipLg", new lua_CSFunction(TPSDataSystemBtnShtWrap._m_GetUnlockTipLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataSystemBtnShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataSystemBtnShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataSystemBtnShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "RoadSRank", new lua_CSFunction(TPSDataSystemBtnShtWrap._g_get_RoadSRank));
    Utils.RegisterFunc(L, -2, "LinkQuest", new lua_CSFunction(TPSDataSystemBtnShtWrap._g_get_LinkQuest));
    Utils.RegisterFunc(L, -2, "LockUIType", new lua_CSFunction(TPSDataSystemBtnShtWrap._g_get_LockUIType));
    Utils.RegisterFunc(L, -2, "Icon2", new lua_CSFunction(TPSDataSystemBtnShtWrap._g_get_Icon2));
    Utils.RegisterFunc(L, -2, "Icon", new lua_CSFunction(TPSDataSystemBtnShtWrap._g_get_Icon));
    Utils.RegisterFunc(L, -2, "SystemName", new lua_CSFunction(TPSDataSystemBtnShtWrap._g_get_SystemName));
    Utils.RegisterFunc(L, -2, "Describe", new lua_CSFunction(TPSDataSystemBtnShtWrap._g_get_Describe));
    Utils.RegisterFunc(L, -2, "UnlockTip", new lua_CSFunction(TPSDataSystemBtnShtWrap._g_get_UnlockTip));
    Utils.RegisterFunc(L, -2, "SystemUnitID", new lua_CSFunction(TPSDataSystemBtnShtWrap._g_get_SystemUnitID));
    Utils.RegisterFunc(L, -2, "ShowTip", new lua_CSFunction(TPSDataSystemBtnShtWrap._g_get_ShowTip));
    Utils.RegisterFunc(L, -2, "LinkRoadsRank", new lua_CSFunction(TPSDataSystemBtnShtWrap._g_get_LinkRoadsRank));
    Utils.RegisterFunc(L, -2, "DisableSystem", new lua_CSFunction(TPSDataSystemBtnShtWrap._g_get_DisableSystem));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataSystemBtnShtWrap.__CreateInstance), 1, 0, 0);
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
        SystemBtnSht o = new SystemBtnSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.SystemBtnSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSystemNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string systemNameLg = ((SystemBtnSht) objectTranslator.FastGetCSObj(L, 1)).GetSystemNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, systemNameLg);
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
      string describeLg = ((SystemBtnSht) objectTranslator.FastGetCSObj(L, 1)).GetDescribeLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, describeLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnlockTipLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string unlockTipLg = ((SystemBtnSht) objectTranslator.FastGetCSObj(L, 1)).GetUnlockTipLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, unlockTipLg);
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
      SystemBtnSht csObj = (SystemBtnSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      SystemBtnSht csObj = (SystemBtnSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoadSRank(IntPtr L)
  {
    try
    {
      SystemBtnSht csObj = (SystemBtnSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RoadSRank);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkQuest(IntPtr L)
  {
    try
    {
      SystemBtnSht csObj = (SystemBtnSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkQuest);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LockUIType(IntPtr L)
  {
    try
    {
      SystemBtnSht csObj = (SystemBtnSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LockUIType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Icon2(IntPtr L)
  {
    try
    {
      SystemBtnSht csObj = (SystemBtnSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Icon2);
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
      SystemBtnSht csObj = (SystemBtnSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Icon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SystemName(IntPtr L)
  {
    try
    {
      SystemBtnSht csObj = (SystemBtnSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.SystemName);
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
      SystemBtnSht csObj = (SystemBtnSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Describe);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UnlockTip(IntPtr L)
  {
    try
    {
      SystemBtnSht csObj = (SystemBtnSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.UnlockTip);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SystemUnitID(IntPtr L)
  {
    try
    {
      SystemBtnSht csObj = (SystemBtnSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SystemUnitID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowTip(IntPtr L)
  {
    try
    {
      SystemBtnSht csObj = (SystemBtnSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowTip);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkRoadsRank(IntPtr L)
  {
    try
    {
      SystemBtnSht csObj = (SystemBtnSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkRoadsRank);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DisableSystem(IntPtr L)
  {
    try
    {
      SystemBtnSht csObj = (SystemBtnSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DisableSystem);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
