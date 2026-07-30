// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.GameSettingControlWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.GameEvent;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class GameSettingControlWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (GameSettingControl);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 47, 47);
    Utils.RegisterFunc(L, -2, "JoystickType", new lua_CSFunction(GameSettingControlWrap._g_get_JoystickType));
    Utils.RegisterFunc(L, -2, "GlobalSensitivity", new lua_CSFunction(GameSettingControlWrap._g_get_GlobalSensitivity));
    Utils.RegisterFunc(L, -2, "VerticalSensitiveScale", new lua_CSFunction(GameSettingControlWrap._g_get_VerticalSensitiveScale));
    Utils.RegisterFunc(L, -2, "CameraSensitive", new lua_CSFunction(GameSettingControlWrap._g_get_CameraSensitive));
    Utils.RegisterFunc(L, -2, "CameraSensitiveFocus", new lua_CSFunction(GameSettingControlWrap._g_get_CameraSensitiveFocus));
    Utils.RegisterFunc(L, -2, "CameraSensitiveSniperFocus2half", new lua_CSFunction(GameSettingControlWrap._g_get_CameraSensitiveSniperFocus2half));
    Utils.RegisterFunc(L, -2, "CameraSensitiveSniperFocus3", new lua_CSFunction(GameSettingControlWrap._g_get_CameraSensitiveSniperFocus3));
    Utils.RegisterFunc(L, -2, "CameraSensitiveSniperFocus4", new lua_CSFunction(GameSettingControlWrap._g_get_CameraSensitiveSniperFocus4));
    Utils.RegisterFunc(L, -2, "CameraSensitiveSniperFocus6", new lua_CSFunction(GameSettingControlWrap._g_get_CameraSensitiveSniperFocus6));
    Utils.RegisterFunc(L, -2, "FireSensitive", new lua_CSFunction(GameSettingControlWrap._g_get_FireSensitive));
    Utils.RegisterFunc(L, -2, "FireSensitiveFocus", new lua_CSFunction(GameSettingControlWrap._g_get_FireSensitiveFocus));
    Utils.RegisterFunc(L, -2, "SniperFireSensitiveFocus2half", new lua_CSFunction(GameSettingControlWrap._g_get_SniperFireSensitiveFocus2half));
    Utils.RegisterFunc(L, -2, "SniperFireSensitiveFocus3", new lua_CSFunction(GameSettingControlWrap._g_get_SniperFireSensitiveFocus3));
    Utils.RegisterFunc(L, -2, "SniperFireSensitiveFocus4", new lua_CSFunction(GameSettingControlWrap._g_get_SniperFireSensitiveFocus4));
    Utils.RegisterFunc(L, -2, "SniperFireSensitiveFocus6", new lua_CSFunction(GameSettingControlWrap._g_get_SniperFireSensitiveFocus6));
    Utils.RegisterFunc(L, -2, "AccelerateType", new lua_CSFunction(GameSettingControlWrap._g_get_AccelerateType));
    Utils.RegisterFunc(L, -2, "HorizontalAccAmplitude", new lua_CSFunction(GameSettingControlWrap._g_get_HorizontalAccAmplitude));
    Utils.RegisterFunc(L, -2, "GyroOpen", new lua_CSFunction(GameSettingControlWrap._g_get_GyroOpen));
    Utils.RegisterFunc(L, -2, "GyroHorizontalReverse", new lua_CSFunction(GameSettingControlWrap._g_get_GyroHorizontalReverse));
    Utils.RegisterFunc(L, -2, "GyroVerticalReverse", new lua_CSFunction(GameSettingControlWrap._g_get_GyroVerticalReverse));
    Utils.RegisterFunc(L, -2, "GyroSensitive", new lua_CSFunction(GameSettingControlWrap._g_get_GyroSensitive));
    Utils.RegisterFunc(L, -2, "GyroSensitiveFocus", new lua_CSFunction(GameSettingControlWrap._g_get_GyroSensitiveFocus));
    Utils.RegisterFunc(L, -2, "GyroSensitiveSniperFocus2half", new lua_CSFunction(GameSettingControlWrap._g_get_GyroSensitiveSniperFocus2half));
    Utils.RegisterFunc(L, -2, "GyroSensitiveSniperFocus3", new lua_CSFunction(GameSettingControlWrap._g_get_GyroSensitiveSniperFocus3));
    Utils.RegisterFunc(L, -2, "GyroSensitiveSniperFocus4", new lua_CSFunction(GameSettingControlWrap._g_get_GyroSensitiveSniperFocus4));
    Utils.RegisterFunc(L, -2, "GyroSensitiveSniperFocus6", new lua_CSFunction(GameSettingControlWrap._g_get_GyroSensitiveSniperFocus6));
    Utils.RegisterFunc(L, -2, "GyroFireSensitive", new lua_CSFunction(GameSettingControlWrap._g_get_GyroFireSensitive));
    Utils.RegisterFunc(L, -2, "GyroFireSensitiveFocus", new lua_CSFunction(GameSettingControlWrap._g_get_GyroFireSensitiveFocus));
    Utils.RegisterFunc(L, -2, "GyroFireSensitiveSniperFocus2half", new lua_CSFunction(GameSettingControlWrap._g_get_GyroFireSensitiveSniperFocus2half));
    Utils.RegisterFunc(L, -2, "GyroFireSensitiveSniperFocus3", new lua_CSFunction(GameSettingControlWrap._g_get_GyroFireSensitiveSniperFocus3));
    Utils.RegisterFunc(L, -2, "GyroFireSensitiveSniperFocus4", new lua_CSFunction(GameSettingControlWrap._g_get_GyroFireSensitiveSniperFocus4));
    Utils.RegisterFunc(L, -2, "GyroFireSensitiveSniperFocus6", new lua_CSFunction(GameSettingControlWrap._g_get_GyroFireSensitiveSniperFocus6));
    Utils.RegisterFunc(L, -2, "GyroVerticalSensitiveScale", new lua_CSFunction(GameSettingControlWrap._g_get_GyroVerticalSensitiveScale));
    Utils.RegisterFunc(L, -2, "ClickFocus", new lua_CSFunction(GameSettingControlWrap._g_get_ClickFocus));
    Utils.RegisterFunc(L, -2, "AutoExitFocusBySkill", new lua_CSFunction(GameSettingControlWrap._g_get_AutoExitFocusBySkill));
    Utils.RegisterFunc(L, -2, "AutoExitFocusBySniper", new lua_CSFunction(GameSettingControlWrap._g_get_AutoExitFocusBySniper));
    Utils.RegisterFunc(L, -2, "ChargeType", new lua_CSFunction(GameSettingControlWrap._g_get_ChargeType));
    Utils.RegisterFunc(L, -2, "ClickFocusMobileType", new lua_CSFunction(GameSettingControlWrap._g_get_ClickFocusMobileType));
    Utils.RegisterFunc(L, -2, "ClickFocusMobileMode", new lua_CSFunction(GameSettingControlWrap._g_get_ClickFocusMobileMode));
    Utils.RegisterFunc(L, -2, "AutoFire", new lua_CSFunction(GameSettingControlWrap._g_get_AutoFire));
    Utils.RegisterFunc(L, -2, "InteractionAutoFire", new lua_CSFunction(GameSettingControlWrap._g_get_InteractionAutoFire));
    Utils.RegisterFunc(L, -2, "FocusStateAutoFire", new lua_CSFunction(GameSettingControlWrap._g_get_FocusStateAutoFire));
    Utils.RegisterFunc(L, -2, "SniperFocusStateAutoFire", new lua_CSFunction(GameSettingControlWrap._g_get_SniperFocusStateAutoFire));
    Utils.RegisterFunc(L, -2, "ChargeShootAutoFire", new lua_CSFunction(GameSettingControlWrap._g_get_ChargeShootAutoFire));
    Utils.RegisterFunc(L, -2, "AimAssistType", new lua_CSFunction(GameSettingControlWrap._g_get_AimAssistType));
    Utils.RegisterFunc(L, -2, "AimAssistDampType", new lua_CSFunction(GameSettingControlWrap._g_get_AimAssistDampType));
    Utils.RegisterFunc(L, -2, "AimAssistFireAdsorbType", new lua_CSFunction(GameSettingControlWrap._g_get_AimAssistFireAdsorbType));
    Utils.RegisterFunc(L, -1, "JoystickType", new lua_CSFunction(GameSettingControlWrap._s_set_JoystickType));
    Utils.RegisterFunc(L, -1, "GlobalSensitivity", new lua_CSFunction(GameSettingControlWrap._s_set_GlobalSensitivity));
    Utils.RegisterFunc(L, -1, "VerticalSensitiveScale", new lua_CSFunction(GameSettingControlWrap._s_set_VerticalSensitiveScale));
    Utils.RegisterFunc(L, -1, "CameraSensitive", new lua_CSFunction(GameSettingControlWrap._s_set_CameraSensitive));
    Utils.RegisterFunc(L, -1, "CameraSensitiveFocus", new lua_CSFunction(GameSettingControlWrap._s_set_CameraSensitiveFocus));
    Utils.RegisterFunc(L, -1, "CameraSensitiveSniperFocus2half", new lua_CSFunction(GameSettingControlWrap._s_set_CameraSensitiveSniperFocus2half));
    Utils.RegisterFunc(L, -1, "CameraSensitiveSniperFocus3", new lua_CSFunction(GameSettingControlWrap._s_set_CameraSensitiveSniperFocus3));
    Utils.RegisterFunc(L, -1, "CameraSensitiveSniperFocus4", new lua_CSFunction(GameSettingControlWrap._s_set_CameraSensitiveSniperFocus4));
    Utils.RegisterFunc(L, -1, "CameraSensitiveSniperFocus6", new lua_CSFunction(GameSettingControlWrap._s_set_CameraSensitiveSniperFocus6));
    Utils.RegisterFunc(L, -1, "FireSensitive", new lua_CSFunction(GameSettingControlWrap._s_set_FireSensitive));
    Utils.RegisterFunc(L, -1, "FireSensitiveFocus", new lua_CSFunction(GameSettingControlWrap._s_set_FireSensitiveFocus));
    Utils.RegisterFunc(L, -1, "SniperFireSensitiveFocus2half", new lua_CSFunction(GameSettingControlWrap._s_set_SniperFireSensitiveFocus2half));
    Utils.RegisterFunc(L, -1, "SniperFireSensitiveFocus3", new lua_CSFunction(GameSettingControlWrap._s_set_SniperFireSensitiveFocus3));
    Utils.RegisterFunc(L, -1, "SniperFireSensitiveFocus4", new lua_CSFunction(GameSettingControlWrap._s_set_SniperFireSensitiveFocus4));
    Utils.RegisterFunc(L, -1, "SniperFireSensitiveFocus6", new lua_CSFunction(GameSettingControlWrap._s_set_SniperFireSensitiveFocus6));
    Utils.RegisterFunc(L, -1, "AccelerateType", new lua_CSFunction(GameSettingControlWrap._s_set_AccelerateType));
    Utils.RegisterFunc(L, -1, "HorizontalAccAmplitude", new lua_CSFunction(GameSettingControlWrap._s_set_HorizontalAccAmplitude));
    Utils.RegisterFunc(L, -1, "GyroOpen", new lua_CSFunction(GameSettingControlWrap._s_set_GyroOpen));
    Utils.RegisterFunc(L, -1, "GyroHorizontalReverse", new lua_CSFunction(GameSettingControlWrap._s_set_GyroHorizontalReverse));
    Utils.RegisterFunc(L, -1, "GyroVerticalReverse", new lua_CSFunction(GameSettingControlWrap._s_set_GyroVerticalReverse));
    Utils.RegisterFunc(L, -1, "GyroSensitive", new lua_CSFunction(GameSettingControlWrap._s_set_GyroSensitive));
    Utils.RegisterFunc(L, -1, "GyroSensitiveFocus", new lua_CSFunction(GameSettingControlWrap._s_set_GyroSensitiveFocus));
    Utils.RegisterFunc(L, -1, "GyroSensitiveSniperFocus2half", new lua_CSFunction(GameSettingControlWrap._s_set_GyroSensitiveSniperFocus2half));
    Utils.RegisterFunc(L, -1, "GyroSensitiveSniperFocus3", new lua_CSFunction(GameSettingControlWrap._s_set_GyroSensitiveSniperFocus3));
    Utils.RegisterFunc(L, -1, "GyroSensitiveSniperFocus4", new lua_CSFunction(GameSettingControlWrap._s_set_GyroSensitiveSniperFocus4));
    Utils.RegisterFunc(L, -1, "GyroSensitiveSniperFocus6", new lua_CSFunction(GameSettingControlWrap._s_set_GyroSensitiveSniperFocus6));
    Utils.RegisterFunc(L, -1, "GyroFireSensitive", new lua_CSFunction(GameSettingControlWrap._s_set_GyroFireSensitive));
    Utils.RegisterFunc(L, -1, "GyroFireSensitiveFocus", new lua_CSFunction(GameSettingControlWrap._s_set_GyroFireSensitiveFocus));
    Utils.RegisterFunc(L, -1, "GyroFireSensitiveSniperFocus2half", new lua_CSFunction(GameSettingControlWrap._s_set_GyroFireSensitiveSniperFocus2half));
    Utils.RegisterFunc(L, -1, "GyroFireSensitiveSniperFocus3", new lua_CSFunction(GameSettingControlWrap._s_set_GyroFireSensitiveSniperFocus3));
    Utils.RegisterFunc(L, -1, "GyroFireSensitiveSniperFocus4", new lua_CSFunction(GameSettingControlWrap._s_set_GyroFireSensitiveSniperFocus4));
    Utils.RegisterFunc(L, -1, "GyroFireSensitiveSniperFocus6", new lua_CSFunction(GameSettingControlWrap._s_set_GyroFireSensitiveSniperFocus6));
    Utils.RegisterFunc(L, -1, "GyroVerticalSensitiveScale", new lua_CSFunction(GameSettingControlWrap._s_set_GyroVerticalSensitiveScale));
    Utils.RegisterFunc(L, -1, "ClickFocus", new lua_CSFunction(GameSettingControlWrap._s_set_ClickFocus));
    Utils.RegisterFunc(L, -1, "AutoExitFocusBySkill", new lua_CSFunction(GameSettingControlWrap._s_set_AutoExitFocusBySkill));
    Utils.RegisterFunc(L, -1, "AutoExitFocusBySniper", new lua_CSFunction(GameSettingControlWrap._s_set_AutoExitFocusBySniper));
    Utils.RegisterFunc(L, -1, "ChargeType", new lua_CSFunction(GameSettingControlWrap._s_set_ChargeType));
    Utils.RegisterFunc(L, -1, "ClickFocusMobileType", new lua_CSFunction(GameSettingControlWrap._s_set_ClickFocusMobileType));
    Utils.RegisterFunc(L, -1, "ClickFocusMobileMode", new lua_CSFunction(GameSettingControlWrap._s_set_ClickFocusMobileMode));
    Utils.RegisterFunc(L, -1, "AutoFire", new lua_CSFunction(GameSettingControlWrap._s_set_AutoFire));
    Utils.RegisterFunc(L, -1, "InteractionAutoFire", new lua_CSFunction(GameSettingControlWrap._s_set_InteractionAutoFire));
    Utils.RegisterFunc(L, -1, "FocusStateAutoFire", new lua_CSFunction(GameSettingControlWrap._s_set_FocusStateAutoFire));
    Utils.RegisterFunc(L, -1, "SniperFocusStateAutoFire", new lua_CSFunction(GameSettingControlWrap._s_set_SniperFocusStateAutoFire));
    Utils.RegisterFunc(L, -1, "ChargeShootAutoFire", new lua_CSFunction(GameSettingControlWrap._s_set_ChargeShootAutoFire));
    Utils.RegisterFunc(L, -1, "AimAssistType", new lua_CSFunction(GameSettingControlWrap._s_set_AimAssistType));
    Utils.RegisterFunc(L, -1, "AimAssistDampType", new lua_CSFunction(GameSettingControlWrap._s_set_AimAssistDampType));
    Utils.RegisterFunc(L, -1, "AimAssistFireAdsorbType", new lua_CSFunction(GameSettingControlWrap._s_set_AimAssistFireAdsorbType));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(GameSettingControlWrap.__CreateInstance), 1, 0, 0);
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
        GameSettingControl o = new GameSettingControl();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to GameSettingControl constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_JoystickType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.JoystickType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GlobalSensitivity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSRunTimeGameEventGlobalSensitiveType(L, csObj.GlobalSensitivity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_VerticalSensitiveScale(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.VerticalSensitiveScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CameraSensitive(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CameraSensitive);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CameraSensitiveFocus(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CameraSensitiveFocus);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CameraSensitiveSniperFocus2half(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CameraSensitiveSniperFocus2half);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CameraSensitiveSniperFocus3(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CameraSensitiveSniperFocus3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CameraSensitiveSniperFocus4(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CameraSensitiveSniperFocus4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CameraSensitiveSniperFocus6(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CameraSensitiveSniperFocus6);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FireSensitive(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FireSensitive);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FireSensitiveFocus(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FireSensitiveFocus);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SniperFireSensitiveFocus2half(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SniperFireSensitiveFocus2half);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SniperFireSensitiveFocus3(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SniperFireSensitiveFocus3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SniperFireSensitiveFocus4(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SniperFireSensitiveFocus4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SniperFireSensitiveFocus6(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SniperFireSensitiveFocus6);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AccelerateType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AccelerateType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HorizontalAccAmplitude(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.HorizontalAccAmplitude);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GyroOpen(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.GyroOpen);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GyroHorizontalReverse(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.GyroHorizontalReverse);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GyroVerticalReverse(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.GyroVerticalReverse);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GyroSensitive(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GyroSensitive);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GyroSensitiveFocus(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GyroSensitiveFocus);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GyroSensitiveSniperFocus2half(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GyroSensitiveSniperFocus2half);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GyroSensitiveSniperFocus3(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GyroSensitiveSniperFocus3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GyroSensitiveSniperFocus4(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GyroSensitiveSniperFocus4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GyroSensitiveSniperFocus6(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GyroSensitiveSniperFocus6);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GyroFireSensitive(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GyroFireSensitive);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GyroFireSensitiveFocus(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GyroFireSensitiveFocus);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GyroFireSensitiveSniperFocus2half(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GyroFireSensitiveSniperFocus2half);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GyroFireSensitiveSniperFocus3(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GyroFireSensitiveSniperFocus3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GyroFireSensitiveSniperFocus4(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GyroFireSensitiveSniperFocus4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GyroFireSensitiveSniperFocus6(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GyroFireSensitiveSniperFocus6);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GyroVerticalSensitiveScale(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GyroVerticalSensitiveScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ClickFocus(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.ClickFocus);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AutoExitFocusBySkill(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.AutoExitFocusBySkill);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AutoExitFocusBySniper(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.AutoExitFocusBySniper);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChargeType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ChargeType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ClickFocusMobileType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ClickFocusMobileType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ClickFocusMobileMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ClickFocusMobileMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AutoFire(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.AutoFire);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InteractionAutoFire(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.InteractionAutoFire);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FocusStateAutoFire(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.FocusStateAutoFire);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SniperFocusStateAutoFire(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.SniperFocusStateAutoFire);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChargeShootAutoFire(IntPtr L)
  {
    try
    {
      GameSettingControl csObj = (GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.ChargeShootAutoFire);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AimAssistType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AimAssistType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AimAssistDampType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AimAssistDampType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AimAssistFireAdsorbType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AimAssistFireAdsorbType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_JoystickType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      JoystickType v;
      objectTranslator.Get<JoystickType>(L, 2, out v);
      csObj.JoystickType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GlobalSensitivity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      GlobalSensitiveType val;
      objectTranslator.Get(L, 2, out val);
      csObj.GlobalSensitivity = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_VerticalSensitiveScale(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).VerticalSensitiveScale = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CameraSensitive(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CameraSensitive = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CameraSensitiveFocus(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CameraSensitiveFocus = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CameraSensitiveSniperFocus2half(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CameraSensitiveSniperFocus2half = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CameraSensitiveSniperFocus3(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CameraSensitiveSniperFocus3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CameraSensitiveSniperFocus4(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CameraSensitiveSniperFocus4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CameraSensitiveSniperFocus6(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CameraSensitiveSniperFocus6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_FireSensitive(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FireSensitive = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_FireSensitiveFocus(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FireSensitiveFocus = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SniperFireSensitiveFocus2half(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SniperFireSensitiveFocus2half = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SniperFireSensitiveFocus3(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SniperFireSensitiveFocus3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SniperFireSensitiveFocus4(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SniperFireSensitiveFocus4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SniperFireSensitiveFocus6(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SniperFireSensitiveFocus6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AccelerateType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      AccelerateType v;
      objectTranslator.Get<AccelerateType>(L, 2, out v);
      csObj.AccelerateType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_HorizontalAccAmplitude(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HorizontalAccAmplitude = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GyroOpen(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GyroOpen = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GyroHorizontalReverse(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GyroHorizontalReverse = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GyroVerticalReverse(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GyroVerticalReverse = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GyroSensitive(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GyroSensitive = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GyroSensitiveFocus(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GyroSensitiveFocus = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GyroSensitiveSniperFocus2half(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GyroSensitiveSniperFocus2half = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GyroSensitiveSniperFocus3(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GyroSensitiveSniperFocus3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GyroSensitiveSniperFocus4(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GyroSensitiveSniperFocus4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GyroSensitiveSniperFocus6(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GyroSensitiveSniperFocus6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GyroFireSensitive(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GyroFireSensitive = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GyroFireSensitiveFocus(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GyroFireSensitiveFocus = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GyroFireSensitiveSniperFocus2half(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GyroFireSensitiveSniperFocus2half = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GyroFireSensitiveSniperFocus3(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GyroFireSensitiveSniperFocus3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GyroFireSensitiveSniperFocus4(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GyroFireSensitiveSniperFocus4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GyroFireSensitiveSniperFocus6(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GyroFireSensitiveSniperFocus6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GyroVerticalSensitiveScale(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GyroVerticalSensitiveScale = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ClickFocus(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClickFocus = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AutoExitFocusBySkill(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AutoExitFocusBySkill = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AutoExitFocusBySniper(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AutoExitFocusBySniper = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ChargeType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      ChargeType v;
      objectTranslator.Get<ChargeType>(L, 2, out v);
      csObj.ChargeType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ClickFocusMobileType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      ClickFocusMobileType v;
      objectTranslator.Get<ClickFocusMobileType>(L, 2, out v);
      csObj.ClickFocusMobileType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ClickFocusMobileMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      ClickFocusMobileMode v;
      objectTranslator.Get<ClickFocusMobileMode>(L, 2, out v);
      csObj.ClickFocusMobileMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AutoFire(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AutoFire = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_InteractionAutoFire(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InteractionAutoFire = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_FocusStateAutoFire(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FocusStateAutoFire = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SniperFocusStateAutoFire(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SniperFocusStateAutoFire = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ChargeShootAutoFire(IntPtr L)
  {
    try
    {
      ((GameSettingControl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ChargeShootAutoFire = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AimAssistType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      AimAssistType v;
      objectTranslator.Get<AimAssistType>(L, 2, out v);
      csObj.AimAssistType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AimAssistDampType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      AimAssistDampType v;
      objectTranslator.Get<AimAssistDampType>(L, 2, out v);
      csObj.AimAssistDampType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AimAssistFireAdsorbType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl csObj = (GameSettingControl) objectTranslator.FastGetCSObj(L, 1);
      AimAssistFireAdsorbType v;
      objectTranslator.Get<AimAssistFireAdsorbType>(L, 2, out v);
      csObj.AimAssistFireAdsorbType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
