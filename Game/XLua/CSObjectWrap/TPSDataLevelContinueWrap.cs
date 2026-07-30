// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataLevelContinueWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataLevelContinueWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (LevelContinue), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (LevelContinue), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (LevelContinue), L, (lua_CSFunction) null, 17, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) LevelContinue.Null);
    Utils.RegisterObject(L, translator, -4, "WinToHome", (object) LevelContinue.WinToHome);
    Utils.RegisterObject(L, translator, -4, "WinToPda", (object) LevelContinue.WinToPda);
    Utils.RegisterObject(L, translator, -4, "WinToWave", (object) LevelContinue.WinToWave);
    Utils.RegisterObject(L, translator, -4, "WinAutoContinue", (object) LevelContinue.WinAutoContinue);
    Utils.RegisterObject(L, translator, -4, "LoseToPda", (object) LevelContinue.LoseToPda);
    Utils.RegisterObject(L, translator, -4, "LoseAutoRestart", (object) LevelContinue.LoseAutoRestart);
    Utils.RegisterObject(L, translator, -4, "LoseToHome", (object) LevelContinue.LoseToHome);
    Utils.RegisterObject(L, translator, -4, "WinToPdaNoob", (object) LevelContinue.WinToPdaNoob);
    Utils.RegisterObject(L, translator, -4, "WinToMap", (object) LevelContinue.WinToMap);
    Utils.RegisterObject(L, translator, -4, "LoseToMap", (object) LevelContinue.LoseToMap);
    Utils.RegisterObject(L, translator, -4, "WinToCurCityPos", (object) LevelContinue.WinToCurCityPos);
    Utils.RegisterObject(L, translator, -4, "LoseToCurCityPos", (object) LevelContinue.LoseToCurCityPos);
    Utils.RegisterObject(L, translator, -4, "WinToNextAfkLevel", (object) LevelContinue.WinToNextAfkLevel);
    Utils.RegisterObject(L, translator, -4, "LoseToAfkLevelSelect", (object) LevelContinue.LoseToAfkLevelSelect);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) LevelContinue.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataLevelContinueWrap.__CastFrom));
    Utils.EndClassRegister(typeof (LevelContinue), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataLevelContinue(L, (LevelContinue) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataLevelContinue(L, LevelContinue.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WinToHome"))
        {
          objectTranslator.PushTPSDataLevelContinue(L, LevelContinue.WinToHome);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WinToPda"))
        {
          objectTranslator.PushTPSDataLevelContinue(L, LevelContinue.WinToPda);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WinToWave"))
        {
          objectTranslator.PushTPSDataLevelContinue(L, LevelContinue.WinToWave);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WinAutoContinue"))
        {
          objectTranslator.PushTPSDataLevelContinue(L, LevelContinue.WinAutoContinue);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LoseToPda"))
        {
          objectTranslator.PushTPSDataLevelContinue(L, LevelContinue.LoseToPda);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LoseAutoRestart"))
        {
          objectTranslator.PushTPSDataLevelContinue(L, LevelContinue.LoseAutoRestart);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LoseToHome"))
        {
          objectTranslator.PushTPSDataLevelContinue(L, LevelContinue.LoseToHome);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WinToPdaNoob"))
        {
          objectTranslator.PushTPSDataLevelContinue(L, LevelContinue.WinToPdaNoob);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WinToMap"))
        {
          objectTranslator.PushTPSDataLevelContinue(L, LevelContinue.WinToMap);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LoseToMap"))
        {
          objectTranslator.PushTPSDataLevelContinue(L, LevelContinue.LoseToMap);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WinToCurCityPos"))
        {
          objectTranslator.PushTPSDataLevelContinue(L, LevelContinue.WinToCurCityPos);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LoseToCurCityPos"))
        {
          objectTranslator.PushTPSDataLevelContinue(L, LevelContinue.LoseToCurCityPos);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WinToNextAfkLevel"))
        {
          objectTranslator.PushTPSDataLevelContinue(L, LevelContinue.WinToNextAfkLevel);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LoseToAfkLevelSelect"))
        {
          objectTranslator.PushTPSDataLevelContinue(L, LevelContinue.LoseToAfkLevelSelect);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.LevelContinue!");
        objectTranslator.PushTPSDataLevelContinue(L, LevelContinue.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.LevelContinue! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
