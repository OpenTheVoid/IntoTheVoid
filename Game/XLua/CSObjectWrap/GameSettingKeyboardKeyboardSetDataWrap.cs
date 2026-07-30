// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.GameSettingKeyboardKeyboardSetDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class GameSettingKeyboardKeyboardSetDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (GameSettingKeyboard.KeyboardSetData);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 6, 6);
    Utils.RegisterFunc(L, -2, "index", new lua_CSFunction(GameSettingKeyboardKeyboardSetDataWrap._g_get_index));
    Utils.RegisterFunc(L, -2, "canSetStartType", new lua_CSFunction(GameSettingKeyboardKeyboardSetDataWrap._g_get_canSetStartType));
    Utils.RegisterFunc(L, -2, "startType", new lua_CSFunction(GameSettingKeyboardKeyboardSetDataWrap._g_get_startType));
    Utils.RegisterFunc(L, -2, "lockCustom", new lua_CSFunction(GameSettingKeyboardKeyboardSetDataWrap._g_get_lockCustom));
    Utils.RegisterFunc(L, -2, "key1", new lua_CSFunction(GameSettingKeyboardKeyboardSetDataWrap._g_get_key1));
    Utils.RegisterFunc(L, -2, "key2", new lua_CSFunction(GameSettingKeyboardKeyboardSetDataWrap._g_get_key2));
    Utils.RegisterFunc(L, -1, "index", new lua_CSFunction(GameSettingKeyboardKeyboardSetDataWrap._s_set_index));
    Utils.RegisterFunc(L, -1, "canSetStartType", new lua_CSFunction(GameSettingKeyboardKeyboardSetDataWrap._s_set_canSetStartType));
    Utils.RegisterFunc(L, -1, "startType", new lua_CSFunction(GameSettingKeyboardKeyboardSetDataWrap._s_set_startType));
    Utils.RegisterFunc(L, -1, "lockCustom", new lua_CSFunction(GameSettingKeyboardKeyboardSetDataWrap._s_set_lockCustom));
    Utils.RegisterFunc(L, -1, "key1", new lua_CSFunction(GameSettingKeyboardKeyboardSetDataWrap._s_set_key1));
    Utils.RegisterFunc(L, -1, "key2", new lua_CSFunction(GameSettingKeyboardKeyboardSetDataWrap._s_set_key2));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(GameSettingKeyboardKeyboardSetDataWrap.__CreateInstance), 1, 0, 0);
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
        objectTranslator.Push(L, (object) new GameSettingKeyboard.KeyboardSetData());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to GameSettingKeyboard.KeyboardSetData constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_index(IntPtr L)
  {
    try
    {
      GameSettingKeyboard.KeyboardSetData v;
      ObjectTranslatorPool.Instance.Find(L).Get<GameSettingKeyboard.KeyboardSetData>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.index);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_canSetStartType(IntPtr L)
  {
    try
    {
      GameSettingKeyboard.KeyboardSetData v;
      ObjectTranslatorPool.Instance.Find(L).Get<GameSettingKeyboard.KeyboardSetData>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushboolean(L, v.canSetStartType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_startType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingKeyboard.KeyboardSetData v;
      objectTranslator.Get<GameSettingKeyboard.KeyboardSetData>(L, 1, out v);
      objectTranslator.Push(L, (object) v.startType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_lockCustom(IntPtr L)
  {
    try
    {
      GameSettingKeyboard.KeyboardSetData v;
      ObjectTranslatorPool.Instance.Find(L).Get<GameSettingKeyboard.KeyboardSetData>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushboolean(L, v.lockCustom);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_key1(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingKeyboard.KeyboardSetData v;
      objectTranslator.Get<GameSettingKeyboard.KeyboardSetData>(L, 1, out v);
      objectTranslator.Push(L, (object) v.key1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_key2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingKeyboard.KeyboardSetData v;
      objectTranslator.Get<GameSettingKeyboard.KeyboardSetData>(L, 1, out v);
      objectTranslator.Push(L, (object) v.key2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_index(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingKeyboard.KeyboardSetData v;
      objectTranslator.Get<GameSettingKeyboard.KeyboardSetData>(L, 1, out v);
      v.index = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_canSetStartType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingKeyboard.KeyboardSetData v;
      objectTranslator.Get<GameSettingKeyboard.KeyboardSetData>(L, 1, out v);
      v.canSetStartType = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_startType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingKeyboard.KeyboardSetData v1;
      objectTranslator.Get<GameSettingKeyboard.KeyboardSetData>(L, 1, out v1);
      GameSettingKeyboard.MyStartType v2;
      objectTranslator.Get<GameSettingKeyboard.MyStartType>(L, 2, out v2);
      v1.startType = v2;
      objectTranslator.Update(L, 1, (object) v1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_lockCustom(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingKeyboard.KeyboardSetData v;
      objectTranslator.Get<GameSettingKeyboard.KeyboardSetData>(L, 1, out v);
      v.lockCustom = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_key1(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingKeyboard.KeyboardSetData v1;
      objectTranslator.Get<GameSettingKeyboard.KeyboardSetData>(L, 1, out v1);
      KeyCode v2;
      objectTranslator.Get<KeyCode>(L, 2, out v2);
      v1.key1 = v2;
      objectTranslator.Update(L, 1, (object) v1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_key2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingKeyboard.KeyboardSetData v1;
      objectTranslator.Get<GameSettingKeyboard.KeyboardSetData>(L, 1, out v1);
      KeyCode v2;
      objectTranslator.Get<KeyCode>(L, 2, out v2);
      v1.key2 = v2;
      objectTranslator.Update(L, 1, (object) v1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
