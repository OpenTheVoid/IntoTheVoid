// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSceneTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSceneTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (SceneType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (SceneType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (SceneType), L, (lua_CSFunction) null, 8, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) SceneType.Null);
    Utils.RegisterObject(L, translator, -4, "GoLevel", (object) SceneType.GoLevel);
    Utils.RegisterObject(L, translator, -4, "StepLine", (object) SceneType.StepLine);
    Utils.RegisterObject(L, translator, -4, "Calculate", (object) SceneType.Calculate);
    Utils.RegisterObject(L, translator, -4, "KillElite", (object) SceneType.KillElite);
    Utils.RegisterObject(L, translator, -4, "Craft", (object) SceneType.Craft);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) SceneType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataSceneTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (SceneType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataSceneType(L, (SceneType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataSceneType(L, SceneType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GoLevel"))
        {
          objectTranslator.PushTPSDataSceneType(L, SceneType.GoLevel);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "StepLine"))
        {
          objectTranslator.PushTPSDataSceneType(L, SceneType.StepLine);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Calculate"))
        {
          objectTranslator.PushTPSDataSceneType(L, SceneType.Calculate);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "KillElite"))
        {
          objectTranslator.PushTPSDataSceneType(L, SceneType.KillElite);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Craft"))
        {
          objectTranslator.PushTPSDataSceneType(L, SceneType.Craft);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.SceneType!");
        objectTranslator.PushTPSDataSceneType(L, SceneType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.SceneType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
