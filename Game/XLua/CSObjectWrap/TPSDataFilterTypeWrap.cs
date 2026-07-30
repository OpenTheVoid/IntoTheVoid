// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataFilterTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataFilterTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (FilterType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (FilterType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (FilterType), L, (lua_CSFunction) null, 14, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) FilterType.Null);
    Utils.RegisterObject(L, translator, -4, "Filter_WeaponType", (object) FilterType.Filter_WeaponType);
    Utils.RegisterObject(L, translator, -4, "Filter_Rare", (object) FilterType.Filter_Rare);
    Utils.RegisterObject(L, translator, -4, "Filter_MaxRank", (object) FilterType.Filter_MaxRank);
    Utils.RegisterObject(L, translator, -4, "Filter_Owned", (object) FilterType.Filter_Owned);
    Utils.RegisterObject(L, translator, -4, "Filter_PolarityType", (object) FilterType.Filter_PolarityType);
    Utils.RegisterObject(L, translator, -4, "Filter_Character", (object) FilterType.Filter_Character);
    Utils.RegisterObject(L, translator, -4, "Filter_ItemCategory", (object) FilterType.Filter_ItemCategory);
    Utils.RegisterObject(L, translator, -4, "Filter_SupportGroup", (object) FilterType.Filter_SupportGroup);
    Utils.RegisterObject(L, translator, -4, "Filter_CurrentChest", (object) FilterType.Filter_CurrentChest);
    Utils.RegisterObject(L, translator, -4, "Filter_ChestFilter", (object) FilterType.Filter_ChestFilter);
    Utils.RegisterObject(L, translator, -4, "Filter_ModCategory", (object) FilterType.Filter_ModCategory);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) FilterType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataFilterTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (FilterType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataFilterType(L, (FilterType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataFilterType(L, FilterType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Filter_WeaponType"))
        {
          objectTranslator.PushTPSDataFilterType(L, FilterType.Filter_WeaponType);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Filter_Rare"))
        {
          objectTranslator.PushTPSDataFilterType(L, FilterType.Filter_Rare);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Filter_MaxRank"))
        {
          objectTranslator.PushTPSDataFilterType(L, FilterType.Filter_MaxRank);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Filter_Owned"))
        {
          objectTranslator.PushTPSDataFilterType(L, FilterType.Filter_Owned);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Filter_PolarityType"))
        {
          objectTranslator.PushTPSDataFilterType(L, FilterType.Filter_PolarityType);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Filter_Character"))
        {
          objectTranslator.PushTPSDataFilterType(L, FilterType.Filter_Character);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Filter_ItemCategory"))
        {
          objectTranslator.PushTPSDataFilterType(L, FilterType.Filter_ItemCategory);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Filter_SupportGroup"))
        {
          objectTranslator.PushTPSDataFilterType(L, FilterType.Filter_SupportGroup);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Filter_CurrentChest"))
        {
          objectTranslator.PushTPSDataFilterType(L, FilterType.Filter_CurrentChest);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Filter_ChestFilter"))
        {
          objectTranslator.PushTPSDataFilterType(L, FilterType.Filter_ChestFilter);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Filter_ModCategory"))
        {
          objectTranslator.PushTPSDataFilterType(L, FilterType.Filter_ModCategory);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.FilterType!");
        objectTranslator.PushTPSDataFilterType(L, FilterType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.FilterType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
