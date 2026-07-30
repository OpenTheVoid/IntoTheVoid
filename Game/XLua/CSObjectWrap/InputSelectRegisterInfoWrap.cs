// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.InputSelectRegisterInfoWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine.Events;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class InputSelectRegisterInfoWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (InputSelectRegisterInfo);
    Utils.BeginObjectRegister(type, L, translator, 0, 2, 2, 2);
    Utils.RegisterFunc(L, -3, "RemoveListener", new lua_CSFunction(InputSelectRegisterInfoWrap._m_RemoveListener));
    Utils.RegisterFunc(L, -3, "AddListener", new lua_CSFunction(InputSelectRegisterInfoWrap._m_AddListener));
    Utils.RegisterFunc(L, -2, "m_inputField", new lua_CSFunction(InputSelectRegisterInfoWrap._g_get_m_inputField));
    Utils.RegisterFunc(L, -2, "m_iputChange", new lua_CSFunction(InputSelectRegisterInfoWrap._g_get_m_iputChange));
    Utils.RegisterFunc(L, -1, "m_inputField", new lua_CSFunction(InputSelectRegisterInfoWrap._s_set_m_inputField));
    Utils.RegisterFunc(L, -1, "m_iputChange", new lua_CSFunction(InputSelectRegisterInfoWrap._s_set_m_iputChange));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(InputSelectRegisterInfoWrap.__CreateInstance), 1, 0, 0);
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
        InputSelectRegisterInfo o = new InputSelectRegisterInfo();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to InputSelectRegisterInfo constructor!");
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
  private static int _g_get_m_inputField(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputSelectRegisterInfo csObj = (InputSelectRegisterInfo) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_inputField);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_iputChange(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputSelectRegisterInfo csObj = (InputSelectRegisterInfo) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_iputChange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_inputField(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputSelectRegisterInfo) objectTranslator.FastGetCSObj(L, 1)).m_inputField = (TMP_InputField) objectTranslator.GetObject(L, 2, typeof (TMP_InputField));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_iputChange(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputSelectRegisterInfo) objectTranslator.FastGetCSObj(L, 1)).m_iputChange = objectTranslator.GetDelegate<UnityAction<string>>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
