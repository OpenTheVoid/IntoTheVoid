// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.InputUIEventProxyInputHexDropDownRegisterInfoWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Michsky.UI.Hex;
using System;
using UnityEngine.Events;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class InputUIEventProxyInputHexDropDownRegisterInfoWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (InputUIEventProxy.InputHexDropDownRegisterInfo);
    Utils.BeginObjectRegister(type, L, translator, 0, 2, 2, 2);
    Utils.RegisterFunc(L, -3, "RemoveListener", new lua_CSFunction(InputUIEventProxyInputHexDropDownRegisterInfoWrap._m_RemoveListener));
    Utils.RegisterFunc(L, -3, "AddListener", new lua_CSFunction(InputUIEventProxyInputHexDropDownRegisterInfoWrap._m_AddListener));
    Utils.RegisterFunc(L, -2, "m_dropdown", new lua_CSFunction(InputUIEventProxyInputHexDropDownRegisterInfoWrap._g_get_m_dropdown));
    Utils.RegisterFunc(L, -2, "m_dropChange", new lua_CSFunction(InputUIEventProxyInputHexDropDownRegisterInfoWrap._g_get_m_dropChange));
    Utils.RegisterFunc(L, -1, "m_dropdown", new lua_CSFunction(InputUIEventProxyInputHexDropDownRegisterInfoWrap._s_set_m_dropdown));
    Utils.RegisterFunc(L, -1, "m_dropChange", new lua_CSFunction(InputUIEventProxyInputHexDropDownRegisterInfoWrap._s_set_m_dropChange));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(InputUIEventProxyInputHexDropDownRegisterInfoWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        InputUIEventProxy.InputHexDropDownRegisterInfo o = new InputUIEventProxy.InputHexDropDownRegisterInfo();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to InputUIEventProxy.InputHexDropDownRegisterInfo constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveListener(IntPtr L)
  {
    try
    {
      ((InputEventRegisterInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveListener();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddListener(IntPtr L)
  {
    try
    {
      ((InputEventRegisterInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AddListener();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_dropdown(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputUIEventProxy.InputHexDropDownRegisterInfo csObj = (InputUIEventProxy.InputHexDropDownRegisterInfo) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_dropdown);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_dropChange(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputUIEventProxy.InputHexDropDownRegisterInfo csObj = (InputUIEventProxy.InputHexDropDownRegisterInfo) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_dropChange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_dropdown(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputUIEventProxy.InputHexDropDownRegisterInfo) objectTranslator.FastGetCSObj(L, 1)).m_dropdown = (HexDropdown) objectTranslator.GetObject(L, 2, typeof (HexDropdown));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_dropChange(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputUIEventProxy.InputHexDropDownRegisterInfo) objectTranslator.FastGetCSObj(L, 1)).m_dropChange = objectTranslator.GetDelegate<UnityAction<int>>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
