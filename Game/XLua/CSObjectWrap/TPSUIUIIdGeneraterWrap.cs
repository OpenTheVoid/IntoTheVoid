// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSUIUIIdGeneraterWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSUIUIIdGeneraterWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (UIIdGenerater);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSUIUIIdGeneraterWrap.__CreateInstance), 7, 0, 0);
    Utils.RegisterFunc(L, -4, "GetSerialID", new lua_CSFunction(TPSUIUIIdGeneraterWrap._m_GetSerialID_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetItemScriptID", new lua_CSFunction(TPSUIUIIdGeneraterWrap._m_GetItemScriptID_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetUIComponentID", new lua_CSFunction(TPSUIUIIdGeneraterWrap._m_GetUIComponentID_xlua_st_));
    Utils.RegisterFunc(L, -4, "AnalysisID", new lua_CSFunction(TPSUIUIIdGeneraterWrap._m_AnalysisID_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToString", new lua_CSFunction(TPSUIUIIdGeneraterWrap._m_ToString_xlua_st_));
    Utils.RegisterObject(L, translator, -4, "MinSerialID", (object) UIIdGenerater.MinSerialID);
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
        UIIdGenerater o = new UIIdGenerater();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UIIdGenerater constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSerialID_xlua_st_(IntPtr L)
  {
    try
    {
      uint serialId = UIIdGenerater.GetSerialID();
      XLua.LuaDLL.Lua.xlua_pushuint(L, serialId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetItemScriptID_xlua_st_(IntPtr L)
  {
    try
    {
      long itemScriptId = UIIdGenerater.GetItemScriptID(XLua.LuaDLL.Lua.xlua_touint(L, 1), XLua.LuaDLL.Lua.xlua_touint(L, 2));
      XLua.LuaDLL.Lua.lua_pushint64(L, itemScriptId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUIComponentID_xlua_st_(IntPtr L)
  {
    try
    {
      long uiComponentId = UIIdGenerater.GetUIComponentID(XLua.LuaDLL.Lua.lua_toint64(L, 1));
      XLua.LuaDLL.Lua.lua_pushint64(L, uiComponentId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AnalysisID_xlua_st_(IntPtr L)
  {
    try
    {
      uint winID;
      uint serID;
      uint valID;
      UIIdGenerater.AnalysisID(XLua.LuaDLL.Lua.lua_toint64(L, 1), out winID, out serID, out valID);
      XLua.LuaDLL.Lua.xlua_pushuint(L, winID);
      XLua.LuaDLL.Lua.xlua_pushuint(L, serID);
      XLua.LuaDLL.Lua.xlua_pushuint(L, valID);
      return 3;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToString_xlua_st_(IntPtr L)
  {
    try
    {
      UIIdGenerater.ToString(XLua.LuaDLL.Lua.lua_toint64(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
