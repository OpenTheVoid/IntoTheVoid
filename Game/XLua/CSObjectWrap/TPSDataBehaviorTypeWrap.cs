// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataBehaviorTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataBehaviorTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (BehaviorType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (BehaviorType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (BehaviorType), L, (lua_CSFunction) null, 8, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) BehaviorType.Null);
    Utils.RegisterObject(L, translator, -4, "RGLTime", (object) BehaviorType.RGLTime);
    Utils.RegisterObject(L, translator, -4, "KillEnemy", (object) BehaviorType.KillEnemy);
    Utils.RegisterObject(L, translator, -4, "Damage", (object) BehaviorType.Damage);
    Utils.RegisterObject(L, translator, -4, "LevelPerform", (object) BehaviorType.LevelPerform);
    Utils.RegisterObject(L, translator, -4, "Exploration", (object) BehaviorType.Exploration);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) BehaviorType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataBehaviorTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (BehaviorType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataBehaviorType(L, (BehaviorType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataBehaviorType(L, BehaviorType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RGLTime"))
        {
          objectTranslator.PushTPSDataBehaviorType(L, BehaviorType.RGLTime);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "KillEnemy"))
        {
          objectTranslator.PushTPSDataBehaviorType(L, BehaviorType.KillEnemy);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Damage"))
        {
          objectTranslator.PushTPSDataBehaviorType(L, BehaviorType.Damage);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LevelPerform"))
        {
          objectTranslator.PushTPSDataBehaviorType(L, BehaviorType.LevelPerform);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Exploration"))
        {
          objectTranslator.PushTPSDataBehaviorType(L, BehaviorType.Exploration);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.BehaviorType!");
        objectTranslator.PushTPSDataBehaviorType(L, BehaviorType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.BehaviorType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
