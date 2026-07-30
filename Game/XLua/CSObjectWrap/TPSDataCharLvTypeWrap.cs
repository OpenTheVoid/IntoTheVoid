// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataCharLvTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataCharLvTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (CharLvType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (CharLvType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (CharLvType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) CharLvType.Null);
    Utils.RegisterObject(L, translator, -4, "Level", (object) CharLvType.Level);
    Utils.RegisterObject(L, translator, -4, "Ascend", (object) CharLvType.Ascend);
    Utils.RegisterObject(L, translator, -4, "Rank", (object) CharLvType.Rank);
    Utils.RegisterObject(L, translator, -4, "Account", (object) CharLvType.Account);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) CharLvType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataCharLvTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (CharLvType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataCharLvType(L, (CharLvType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataCharLvType(L, CharLvType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Level"))
        {
          objectTranslator.PushTPSDataCharLvType(L, CharLvType.Level);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Ascend"))
        {
          objectTranslator.PushTPSDataCharLvType(L, CharLvType.Ascend);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Rank"))
        {
          objectTranslator.PushTPSDataCharLvType(L, CharLvType.Rank);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Account"))
        {
          objectTranslator.PushTPSDataCharLvType(L, CharLvType.Account);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.CharLvType!");
        objectTranslator.PushTPSDataCharLvType(L, CharLvType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.CharLvType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
