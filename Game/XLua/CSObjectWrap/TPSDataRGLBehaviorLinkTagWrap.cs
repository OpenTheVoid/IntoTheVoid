// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataRGLBehaviorLinkTagWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataRGLBehaviorLinkTagWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (RGLBehaviorLinkTag), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (RGLBehaviorLinkTag), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (RGLBehaviorLinkTag), L, (lua_CSFunction) null, 18, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) RGLBehaviorLinkTag.Null);
    Utils.RegisterObject(L, translator, -4, "GameTime", (object) RGLBehaviorLinkTag.GameTime);
    Utils.RegisterObject(L, translator, -4, "PlayerKill", (object) RGLBehaviorLinkTag.PlayerKill);
    Utils.RegisterObject(L, translator, -4, "ServantKill", (object) RGLBehaviorLinkTag.ServantKill);
    Utils.RegisterObject(L, translator, -4, "PlayerDamage", (object) RGLBehaviorLinkTag.PlayerDamage);
    Utils.RegisterObject(L, translator, -4, "ServantDamage", (object) RGLBehaviorLinkTag.ServantDamage);
    Utils.RegisterObject(L, translator, -4, "TopDamage", (object) RGLBehaviorLinkTag.TopDamage);
    Utils.RegisterObject(L, translator, -4, "MaxLevel", (object) RGLBehaviorLinkTag.MaxLevel);
    Utils.RegisterObject(L, translator, -4, "PassMap", (object) RGLBehaviorLinkTag.PassMap);
    Utils.RegisterObject(L, translator, -4, "OpenBox", (object) RGLBehaviorLinkTag.OpenBox);
    Utils.RegisterObject(L, translator, -4, "CollectCoin", (object) RGLBehaviorLinkTag.CollectCoin);
    Utils.RegisterObject(L, translator, -4, "Purchase", (object) RGLBehaviorLinkTag.Purchase);
    Utils.RegisterObject(L, translator, -4, "MechaNum", (object) RGLBehaviorLinkTag.MechaNum);
    Utils.RegisterObject(L, translator, -4, "TowerNum", (object) RGLBehaviorLinkTag.TowerNum);
    Utils.RegisterObject(L, translator, -4, "MODNum", (object) RGLBehaviorLinkTag.MODNum);
    Utils.RegisterObject(L, translator, -4, "BlessNum", (object) RGLBehaviorLinkTag.BlessNum);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) RGLBehaviorLinkTag.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataRGLBehaviorLinkTagWrap.__CastFrom));
    Utils.EndClassRegister(typeof (RGLBehaviorLinkTag), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, (RGLBehaviorLinkTag) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GameTime"))
        {
          objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.GameTime);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PlayerKill"))
        {
          objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.PlayerKill);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ServantKill"))
        {
          objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.ServantKill);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PlayerDamage"))
        {
          objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.PlayerDamage);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ServantDamage"))
        {
          objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.ServantDamage);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TopDamage"))
        {
          objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.TopDamage);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxLevel"))
        {
          objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.MaxLevel);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PassMap"))
        {
          objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.PassMap);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OpenBox"))
        {
          objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.OpenBox);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CollectCoin"))
        {
          objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.CollectCoin);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Purchase"))
        {
          objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.Purchase);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MechaNum"))
        {
          objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.MechaNum);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TowerNum"))
        {
          objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.TowerNum);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MODNum"))
        {
          objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.MODNum);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BlessNum"))
        {
          objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.BlessNum);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.RGLBehaviorLinkTag!");
        objectTranslator.PushTPSDataRGLBehaviorLinkTag(L, RGLBehaviorLinkTag.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.RGLBehaviorLinkTag! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
