// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSortKeyWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSortKeyWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (SortKey), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (SortKey), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (SortKey), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) SortKey.Null);
    Utils.RegisterObject(L, translator, -4, "Price", (object) SortKey.Price);
    Utils.RegisterObject(L, translator, -4, "Attribute", (object) SortKey.Attribute);
    Utils.RegisterObject(L, translator, -4, "PowerConsume", (object) SortKey.PowerConsume);
    Utils.RegisterObject(L, translator, -4, "ModLevel", (object) SortKey.ModLevel);
    Utils.RegisterObject(L, translator, -4, "ModPhase", (object) SortKey.ModPhase);
    Utils.RegisterObject(L, translator, -4, "ModRare", (object) SortKey.ModRare);
    Utils.RegisterObject(L, translator, -4, "ModCastCount", (object) SortKey.ModCastCount);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) SortKey.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataSortKeyWrap.__CastFrom));
    Utils.EndClassRegister(typeof (SortKey), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataSortKey(L, (SortKey) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataSortKey(L, SortKey.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Price"))
        {
          objectTranslator.PushTPSDataSortKey(L, SortKey.Price);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Attribute"))
        {
          objectTranslator.PushTPSDataSortKey(L, SortKey.Attribute);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PowerConsume"))
        {
          objectTranslator.PushTPSDataSortKey(L, SortKey.PowerConsume);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ModLevel"))
        {
          objectTranslator.PushTPSDataSortKey(L, SortKey.ModLevel);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ModPhase"))
        {
          objectTranslator.PushTPSDataSortKey(L, SortKey.ModPhase);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ModRare"))
        {
          objectTranslator.PushTPSDataSortKey(L, SortKey.ModRare);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ModCastCount"))
        {
          objectTranslator.PushTPSDataSortKey(L, SortKey.ModCastCount);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.SortKey!");
        objectTranslator.PushTPSDataSortKey(L, SortKey.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.SortKey! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
