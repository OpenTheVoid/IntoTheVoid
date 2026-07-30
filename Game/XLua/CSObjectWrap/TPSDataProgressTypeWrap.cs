// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataProgressTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataProgressTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ProgressType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ProgressType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ProgressType), L, (lua_CSFunction) null, 18, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ProgressType.Null);
    Utils.RegisterObject(L, translator, -4, "None", (object) ProgressType.None);
    Utils.RegisterObject(L, translator, -4, "State", (object) ProgressType.State);
    Utils.RegisterObject(L, translator, -4, "Count", (object) ProgressType.Count);
    Utils.RegisterObject(L, translator, -4, "Time", (object) ProgressType.Time);
    Utils.RegisterObject(L, translator, -4, "Percentage", (object) ProgressType.Percentage);
    Utils.RegisterObject(L, translator, -4, "Hp", (object) ProgressType.Hp);
    Utils.RegisterObject(L, translator, -4, "Countdown", (object) ProgressType.Countdown);
    Utils.RegisterObject(L, translator, -4, "Distance", (object) ProgressType.Distance);
    Utils.RegisterObject(L, translator, -4, "Score", (object) ProgressType.Score);
    Utils.RegisterObject(L, translator, -4, "ShortCountdown", (object) ProgressType.ShortCountdown);
    Utils.RegisterObject(L, translator, -4, "TagProgress", (object) ProgressType.TagProgress);
    Utils.RegisterObject(L, translator, -4, "AdaptiveProgress", (object) ProgressType.AdaptiveProgress);
    Utils.RegisterObject(L, translator, -4, "InteractionScore", (object) ProgressType.InteractionScore);
    Utils.RegisterObject(L, translator, -4, "ArchwingPercentagePlayer", (object) ProgressType.ArchwingPercentagePlayer);
    Utils.RegisterObject(L, translator, -4, "ArchwingPercentageEnemy", (object) ProgressType.ArchwingPercentageEnemy);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ProgressType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataProgressTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ProgressType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataProgressType(L, (ProgressType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataProgressType(L, ProgressType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "None"))
        {
          objectTranslator.PushTPSDataProgressType(L, ProgressType.None);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "State"))
        {
          objectTranslator.PushTPSDataProgressType(L, ProgressType.State);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Count"))
        {
          objectTranslator.PushTPSDataProgressType(L, ProgressType.Count);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Time"))
        {
          objectTranslator.PushTPSDataProgressType(L, ProgressType.Time);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Percentage"))
        {
          objectTranslator.PushTPSDataProgressType(L, ProgressType.Percentage);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Hp"))
        {
          objectTranslator.PushTPSDataProgressType(L, ProgressType.Hp);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Countdown"))
        {
          objectTranslator.PushTPSDataProgressType(L, ProgressType.Countdown);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Distance"))
        {
          objectTranslator.PushTPSDataProgressType(L, ProgressType.Distance);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Score"))
        {
          objectTranslator.PushTPSDataProgressType(L, ProgressType.Score);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ShortCountdown"))
        {
          objectTranslator.PushTPSDataProgressType(L, ProgressType.ShortCountdown);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TagProgress"))
        {
          objectTranslator.PushTPSDataProgressType(L, ProgressType.TagProgress);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AdaptiveProgress"))
        {
          objectTranslator.PushTPSDataProgressType(L, ProgressType.AdaptiveProgress);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "InteractionScore"))
        {
          objectTranslator.PushTPSDataProgressType(L, ProgressType.InteractionScore);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ArchwingPercentagePlayer"))
        {
          objectTranslator.PushTPSDataProgressType(L, ProgressType.ArchwingPercentagePlayer);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ArchwingPercentageEnemy"))
        {
          objectTranslator.PushTPSDataProgressType(L, ProgressType.ArchwingPercentageEnemy);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ProgressType!");
        objectTranslator.PushTPSDataProgressType(L, ProgressType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ProgressType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
