// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataCustomizeTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataCustomizeTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (CustomizeType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (CustomizeType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (CustomizeType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) CustomizeType.Null);
    Utils.RegisterObject(L, translator, -4, "Avatar", (object) CustomizeType.Avatar);
    Utils.RegisterObject(L, translator, -4, "AvatarFrame", (object) CustomizeType.AvatarFrame);
    Utils.RegisterObject(L, translator, -4, "TopicBg", (object) CustomizeType.TopicBg);
    Utils.RegisterObject(L, translator, -4, "PlayerTitle", (object) CustomizeType.PlayerTitle);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) CustomizeType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataCustomizeTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (CustomizeType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataCustomizeType(L, (CustomizeType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataCustomizeType(L, CustomizeType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Avatar"))
        {
          objectTranslator.PushTPSDataCustomizeType(L, CustomizeType.Avatar);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AvatarFrame"))
        {
          objectTranslator.PushTPSDataCustomizeType(L, CustomizeType.AvatarFrame);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TopicBg"))
        {
          objectTranslator.PushTPSDataCustomizeType(L, CustomizeType.TopicBg);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PlayerTitle"))
        {
          objectTranslator.PushTPSDataCustomizeType(L, CustomizeType.PlayerTitle);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.CustomizeType!");
        objectTranslator.PushTPSDataCustomizeType(L, CustomizeType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.CustomizeType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
