// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataPadButtonLogicShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataPadButtonLogicShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (PadButtonLogicSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 10, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataPadButtonLogicShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataPadButtonLogicShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataPadButtonLogicShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "SystemBtnID", new lua_CSFunction(TPSDataPadButtonLogicShtWrap._g_get_SystemBtnID));
    Utils.RegisterFunc(L, -2, "Enabled", new lua_CSFunction(TPSDataPadButtonLogicShtWrap._g_get_Enabled));
    Utils.RegisterFunc(L, -2, "PdaSystemBtnType", new lua_CSFunction(TPSDataPadButtonLogicShtWrap._g_get_PdaSystemBtnType));
    Utils.RegisterFunc(L, -2, "PdaBtnName_PC", new lua_CSFunction(TPSDataPadButtonLogicShtWrap._g_get_PdaBtnName_PC));
    Utils.RegisterFunc(L, -2, "PdaBtnName_M", new lua_CSFunction(TPSDataPadButtonLogicShtWrap._g_get_PdaBtnName_M));
    Utils.RegisterFunc(L, -2, "GoWindowID", new lua_CSFunction(TPSDataPadButtonLogicShtWrap._g_get_GoWindowID));
    Utils.RegisterFunc(L, -2, "GoWindowName", new lua_CSFunction(TPSDataPadButtonLogicShtWrap._g_get_GoWindowName));
    Utils.RegisterFunc(L, -2, "ForbiddenInCity", new lua_CSFunction(TPSDataPadButtonLogicShtWrap._g_get_ForbiddenInCity));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataPadButtonLogicShtWrap.__CreateInstance), 1, 0, 0);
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
        PadButtonLogicSht o = new PadButtonLogicSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.PadButtonLogicSht constructor!");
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
      PadButtonLogicSht csObj = (PadButtonLogicSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      PadButtonLogicSht csObj = (PadButtonLogicSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SystemBtnID(IntPtr L)
  {
    try
    {
      PadButtonLogicSht csObj = (PadButtonLogicSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SystemBtnID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enabled(IntPtr L)
  {
    try
    {
      PadButtonLogicSht csObj = (PadButtonLogicSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Enabled);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PdaSystemBtnType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      PadButtonLogicSht csObj = (PadButtonLogicSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataPdaSystemBtnType(L, csObj.PdaSystemBtnType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PdaBtnName_PC(IntPtr L)
  {
    try
    {
      PadButtonLogicSht csObj = (PadButtonLogicSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.PdaBtnName_PC);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PdaBtnName_M(IntPtr L)
  {
    try
    {
      PadButtonLogicSht csObj = (PadButtonLogicSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.PdaBtnName_M);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GoWindowID(IntPtr L)
  {
    try
    {
      PadButtonLogicSht csObj = (PadButtonLogicSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GoWindowID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GoWindowName(IntPtr L)
  {
    try
    {
      PadButtonLogicSht csObj = (PadButtonLogicSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.GoWindowName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ForbiddenInCity(IntPtr L)
  {
    try
    {
      PadButtonLogicSht csObj = (PadButtonLogicSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ForbiddenInCity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
