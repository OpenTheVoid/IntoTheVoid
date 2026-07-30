// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.InputButtonClickRegisterInfoWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.Events;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class InputButtonClickRegisterInfoWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (InputButtonClickRegisterInfo);
    Utils.BeginObjectRegister(type, L, translator, 0, 6, 4, 3);
    Utils.RegisterFunc(L, -3, "RemoveListener", new lua_CSFunction(InputButtonClickRegisterInfoWrap._m_RemoveListener));
    Utils.RegisterFunc(L, -3, "AddListener", new lua_CSFunction(InputButtonClickRegisterInfoWrap._m_AddListener));
    Utils.RegisterFunc(L, -3, "StartCDCalculate", new lua_CSFunction(InputButtonClickRegisterInfoWrap._m_StartCDCalculate));
    Utils.RegisterFunc(L, -3, "IsInCD", new lua_CSFunction(InputButtonClickRegisterInfoWrap._m_IsInCD));
    Utils.RegisterFunc(L, -3, "OnInit", new lua_CSFunction(InputButtonClickRegisterInfoWrap._m_OnInit));
    Utils.RegisterFunc(L, -3, "OnPop", new lua_CSFunction(InputButtonClickRegisterInfoWrap._m_OnPop));
    Utils.RegisterFunc(L, -2, "inCD", new lua_CSFunction(InputButtonClickRegisterInfoWrap._g_get_inCD));
    Utils.RegisterFunc(L, -2, "m_button", new lua_CSFunction(InputButtonClickRegisterInfoWrap._g_get_m_button));
    Utils.RegisterFunc(L, -2, "m_OnClick", new lua_CSFunction(InputButtonClickRegisterInfoWrap._g_get_m_OnClick));
    Utils.RegisterFunc(L, -2, "m_OnRightClick", new lua_CSFunction(InputButtonClickRegisterInfoWrap._g_get_m_OnRightClick));
    Utils.RegisterFunc(L, -1, "m_button", new lua_CSFunction(InputButtonClickRegisterInfoWrap._s_set_m_button));
    Utils.RegisterFunc(L, -1, "m_OnClick", new lua_CSFunction(InputButtonClickRegisterInfoWrap._s_set_m_OnClick));
    Utils.RegisterFunc(L, -1, "m_OnRightClick", new lua_CSFunction(InputButtonClickRegisterInfoWrap._s_set_m_OnRightClick));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(InputButtonClickRegisterInfoWrap.__CreateInstance), 1, 0, 0);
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
        InputButtonClickRegisterInfo o = new InputButtonClickRegisterInfo();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to InputButtonClickRegisterInfo constructor!");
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
  private static int _m_StartCDCalculate(IntPtr L)
  {
    try
    {
      ((InputButtonClickRegisterInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StartCDCalculate();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsInCD(IntPtr L)
  {
    try
    {
      bool stackPos = ((InputButtonClickRegisterInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInCD();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnInit(IntPtr L)
  {
    try
    {
      ((InputEventRegisterInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnInit();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPop(IntPtr L)
  {
    try
    {
      ((InputEventRegisterInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnPop();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_inCD(IntPtr L)
  {
    try
    {
      InputButtonClickRegisterInfo csObj = (InputButtonClickRegisterInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.inCD);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_button(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputButtonClickRegisterInfo csObj = (InputButtonClickRegisterInfo) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_button);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_OnClick(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputButtonClickRegisterInfo csObj = (InputButtonClickRegisterInfo) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_OnClick);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_OnRightClick(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputButtonClickRegisterInfo csObj = (InputButtonClickRegisterInfo) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_OnRightClick);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_button(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputButtonClickRegisterInfo) objectTranslator.FastGetCSObj(L, 1)).m_button = (Button) objectTranslator.GetObject(L, 2, typeof (Button));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_OnClick(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputButtonClickRegisterInfo) objectTranslator.FastGetCSObj(L, 1)).m_OnClick = objectTranslator.GetDelegate<UnityAction>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_OnRightClick(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputButtonClickRegisterInfo) objectTranslator.FastGetCSObj(L, 1)).m_OnRightClick = objectTranslator.GetDelegate<UnityAction>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
