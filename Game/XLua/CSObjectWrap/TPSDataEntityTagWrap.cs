// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataEntityTagWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataEntityTagWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (EntityTag), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (EntityTag), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (EntityTag), L, (lua_CSFunction) null, 12, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) EntityTag.Null);
    Utils.RegisterObject(L, translator, -4, "Anti00473", (object) EntityTag.Anti00473);
    Utils.RegisterObject(L, translator, -4, "LaserN", (object) EntityTag.LaserN);
    Utils.RegisterObject(L, translator, -4, "PowerUp", (object) EntityTag.PowerUp);
    Utils.RegisterObject(L, translator, -4, "LaserR", (object) EntityTag.LaserR);
    Utils.RegisterObject(L, translator, -4, "Eternal", (object) EntityTag.Eternal);
    Utils.RegisterObject(L, translator, -4, "LotteryMachine", (object) EntityTag.LotteryMachine);
    Utils.RegisterObject(L, translator, -4, "Singularity", (object) EntityTag.Singularity);
    Utils.RegisterObject(L, translator, -4, "RestoreEnergy", (object) EntityTag.RestoreEnergy);
    Utils.RegisterObject(L, translator, -4, "RestoreHealth", (object) EntityTag.RestoreHealth);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) EntityTag.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataEntityTagWrap.__CastFrom));
    Utils.EndClassRegister(typeof (EntityTag), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataEntityTag(L, (EntityTag) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataEntityTag(L, EntityTag.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Anti00473"))
        {
          objectTranslator.PushTPSDataEntityTag(L, EntityTag.Anti00473);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LaserN"))
        {
          objectTranslator.PushTPSDataEntityTag(L, EntityTag.LaserN);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PowerUp"))
        {
          objectTranslator.PushTPSDataEntityTag(L, EntityTag.PowerUp);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LaserR"))
        {
          objectTranslator.PushTPSDataEntityTag(L, EntityTag.LaserR);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Eternal"))
        {
          objectTranslator.PushTPSDataEntityTag(L, EntityTag.Eternal);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LotteryMachine"))
        {
          objectTranslator.PushTPSDataEntityTag(L, EntityTag.LotteryMachine);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Singularity"))
        {
          objectTranslator.PushTPSDataEntityTag(L, EntityTag.Singularity);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RestoreEnergy"))
        {
          objectTranslator.PushTPSDataEntityTag(L, EntityTag.RestoreEnergy);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RestoreHealth"))
        {
          objectTranslator.PushTPSDataEntityTag(L, EntityTag.RestoreHealth);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.EntityTag!");
        objectTranslator.PushTPSDataEntityTag(L, EntityTag.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.EntityTag! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
