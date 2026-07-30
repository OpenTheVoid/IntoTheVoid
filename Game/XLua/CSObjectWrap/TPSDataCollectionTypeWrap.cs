// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataCollectionTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataCollectionTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (CollectionType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (CollectionType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (CollectionType), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) CollectionType.Null);
    Utils.RegisterObject(L, translator, -4, "Type0", (object) CollectionType.Type0);
    Utils.RegisterObject(L, translator, -4, "Type1", (object) CollectionType.Type1);
    Utils.RegisterObject(L, translator, -4, "Type2", (object) CollectionType.Type2);
    Utils.RegisterObject(L, translator, -4, "Type3", (object) CollectionType.Type3);
    Utils.RegisterObject(L, translator, -4, "Type4", (object) CollectionType.Type4);
    Utils.RegisterObject(L, translator, -4, "Type5", (object) CollectionType.Type5);
    Utils.RegisterObject(L, translator, -4, "Type6", (object) CollectionType.Type6);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) CollectionType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataCollectionTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (CollectionType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataCollectionType(L, (CollectionType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataCollectionType(L, CollectionType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Type0"))
        {
          objectTranslator.PushTPSDataCollectionType(L, CollectionType.Type0);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Type1"))
        {
          objectTranslator.PushTPSDataCollectionType(L, CollectionType.Type1);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Type2"))
        {
          objectTranslator.PushTPSDataCollectionType(L, CollectionType.Type2);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Type3"))
        {
          objectTranslator.PushTPSDataCollectionType(L, CollectionType.Type3);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Type4"))
        {
          objectTranslator.PushTPSDataCollectionType(L, CollectionType.Type4);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Type5"))
        {
          objectTranslator.PushTPSDataCollectionType(L, CollectionType.Type5);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Type6"))
        {
          objectTranslator.PushTPSDataCollectionType(L, CollectionType.Type6);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.CollectionType!");
        objectTranslator.PushTPSDataCollectionType(L, CollectionType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.CollectionType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
