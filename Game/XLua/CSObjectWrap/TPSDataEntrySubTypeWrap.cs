// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataEntrySubTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataEntrySubTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (EntrySubType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (EntrySubType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (EntrySubType), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) EntrySubType.Null);
    Utils.RegisterObject(L, translator, -4, "AddBuff", (object) EntrySubType.AddBuff);
    Utils.RegisterObject(L, translator, -4, "KillSelf", (object) EntrySubType.KillSelf);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) EntrySubType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataEntrySubTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (EntrySubType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataEntrySubType(L, (EntrySubType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataEntrySubType(L, EntrySubType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AddBuff"))
        {
          objectTranslator.PushTPSDataEntrySubType(L, EntrySubType.AddBuff);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "KillSelf"))
        {
          objectTranslator.PushTPSDataEntrySubType(L, EntrySubType.KillSelf);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.EntrySubType!");
        objectTranslator.PushTPSDataEntrySubType(L, EntrySubType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.EntrySubType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
