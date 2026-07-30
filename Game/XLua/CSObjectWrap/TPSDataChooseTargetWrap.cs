// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataChooseTargetWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataChooseTargetWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ChooseTarget), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ChooseTarget), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ChooseTarget), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ChooseTarget.Null);
    Utils.RegisterObject(L, translator, -4, "PlayerTarget", (object) ChooseTarget.PlayerTarget);
    Utils.RegisterObject(L, translator, -4, "AttackTarget", (object) ChooseTarget.AttackTarget);
    Utils.RegisterObject(L, translator, -4, "Self", (object) ChooseTarget.Self);
    Utils.RegisterObject(L, translator, -4, "Custom", (object) ChooseTarget.Custom);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ChooseTarget.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataChooseTargetWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ChooseTarget), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataChooseTarget(L, (ChooseTarget) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataChooseTarget(L, ChooseTarget.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PlayerTarget"))
        {
          objectTranslator.PushTPSDataChooseTarget(L, ChooseTarget.PlayerTarget);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AttackTarget"))
        {
          objectTranslator.PushTPSDataChooseTarget(L, ChooseTarget.AttackTarget);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Self"))
        {
          objectTranslator.PushTPSDataChooseTarget(L, ChooseTarget.Self);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Custom"))
        {
          objectTranslator.PushTPSDataChooseTarget(L, ChooseTarget.Custom);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ChooseTarget!");
        objectTranslator.PushTPSDataChooseTarget(L, ChooseTarget.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ChooseTarget! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
