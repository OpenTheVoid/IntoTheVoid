// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataInteractorTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataInteractorTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (InteractorType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (InteractorType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (InteractorType), L, (lua_CSFunction) null, 14, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) InteractorType.Null);
    Utils.RegisterObject(L, translator, -4, "Normal", (object) InteractorType.Normal);
    Utils.RegisterObject(L, translator, -4, "Complex", (object) InteractorType.Complex);
    Utils.RegisterObject(L, translator, -4, "Pickup", (object) InteractorType.Pickup);
    Utils.RegisterObject(L, translator, -4, "Npc", (object) InteractorType.Npc);
    Utils.RegisterObject(L, translator, -4, "Chestling", (object) InteractorType.Chestling);
    Utils.RegisterObject(L, translator, -4, "Misc", (object) InteractorType.Misc);
    Utils.RegisterObject(L, translator, -4, "WangCai", (object) InteractorType.WangCai);
    Utils.RegisterObject(L, translator, -4, "Chest", (object) InteractorType.Chest);
    Utils.RegisterObject(L, translator, -4, "InfoDisplay", (object) InteractorType.InfoDisplay);
    Utils.RegisterObject(L, translator, -4, "SpecialReward", (object) InteractorType.SpecialReward);
    Utils.RegisterObject(L, translator, -4, "TeleportPoint", (object) InteractorType.TeleportPoint);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) InteractorType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataInteractorTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (InteractorType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataInteractorType(L, (InteractorType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataInteractorType(L, InteractorType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Normal"))
        {
          objectTranslator.PushTPSDataInteractorType(L, InteractorType.Normal);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Complex"))
        {
          objectTranslator.PushTPSDataInteractorType(L, InteractorType.Complex);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Pickup"))
        {
          objectTranslator.PushTPSDataInteractorType(L, InteractorType.Pickup);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Npc"))
        {
          objectTranslator.PushTPSDataInteractorType(L, InteractorType.Npc);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Chestling"))
        {
          objectTranslator.PushTPSDataInteractorType(L, InteractorType.Chestling);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Misc"))
        {
          objectTranslator.PushTPSDataInteractorType(L, InteractorType.Misc);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WangCai"))
        {
          objectTranslator.PushTPSDataInteractorType(L, InteractorType.WangCai);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Chest"))
        {
          objectTranslator.PushTPSDataInteractorType(L, InteractorType.Chest);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "InfoDisplay"))
        {
          objectTranslator.PushTPSDataInteractorType(L, InteractorType.InfoDisplay);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SpecialReward"))
        {
          objectTranslator.PushTPSDataInteractorType(L, InteractorType.SpecialReward);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TeleportPoint"))
        {
          objectTranslator.PushTPSDataInteractorType(L, InteractorType.TeleportPoint);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.InteractorType!");
        objectTranslator.PushTPSDataInteractorType(L, InteractorType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.InteractorType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
