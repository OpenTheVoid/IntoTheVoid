// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataGetShadowWayTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataGetShadowWayTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (GetShadowWayType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (GetShadowWayType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (GetShadowWayType), L, (lua_CSFunction) null, 20, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) GetShadowWayType.Null);
    Utils.RegisterObject(L, translator, -4, "PDABtn", (object) GetShadowWayType.PDABtn);
    Utils.RegisterObject(L, translator, -4, "Roads_Rank", (object) GetShadowWayType.Roads_Rank);
    Utils.RegisterObject(L, translator, -4, "Roads_Rank_Btn", (object) GetShadowWayType.Roads_Rank_Btn);
    Utils.RegisterObject(L, translator, -4, "Roads_BreakQuest", (object) GetShadowWayType.Roads_BreakQuest);
    Utils.RegisterObject(L, translator, -4, "Roads_BreakQuest_Btn", (object) GetShadowWayType.Roads_BreakQuest_Btn);
    Utils.RegisterObject(L, translator, -4, "GetStageInfo", (object) GetShadowWayType.GetStageInfo);
    Utils.RegisterObject(L, translator, -4, "GetJunctionInfo", (object) GetShadowWayType.GetJunctionInfo);
    Utils.RegisterObject(L, translator, -4, "ScrollViewFirstElement", (object) GetShadowWayType.ScrollViewFirstElement);
    Utils.RegisterObject(L, translator, -4, "ResearchSysItemLink_BtnOn", (object) GetShadowWayType.ResearchSysItemLink_BtnOn);
    Utils.RegisterObject(L, translator, -4, "ResearchSysItemLink_BtnOff", (object) GetShadowWayType.ResearchSysItemLink_BtnOff);
    Utils.RegisterObject(L, translator, -4, "GetTechRRTabItem", (object) GetShadowWayType.GetTechRRTabItem);
    Utils.RegisterObject(L, translator, -4, "GetTechTreeNodeItem", (object) GetShadowWayType.GetTechTreeNodeItem);
    Utils.RegisterObject(L, translator, -4, "GetTechGuideCostItem", (object) GetShadowWayType.GetTechGuideCostItem);
    Utils.RegisterObject(L, translator, -4, "GetTreeTabGuideItem", (object) GetShadowWayType.GetTreeTabGuideItem);
    Utils.RegisterObject(L, translator, -4, "GetLoopItem_ShadowWay", (object) GetShadowWayType.GetLoopItem_ShadowWay);
    Utils.RegisterObject(L, translator, -4, "GetNode_ShadowWay", (object) GetShadowWayType.GetNode_ShadowWay);
    Utils.RegisterObject(L, translator, -4, "GetAuraSlot_ShadowWay", (object) GetShadowWayType.GetAuraSlot_ShadowWay);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) GetShadowWayType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataGetShadowWayTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (GetShadowWayType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataGetShadowWayType(L, (GetShadowWayType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PDABtn"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.PDABtn);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Roads_Rank"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.Roads_Rank);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Roads_Rank_Btn"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.Roads_Rank_Btn);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Roads_BreakQuest"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.Roads_BreakQuest);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Roads_BreakQuest_Btn"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.Roads_BreakQuest_Btn);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GetStageInfo"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.GetStageInfo);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GetJunctionInfo"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.GetJunctionInfo);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ScrollViewFirstElement"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.ScrollViewFirstElement);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ResearchSysItemLink_BtnOn"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.ResearchSysItemLink_BtnOn);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ResearchSysItemLink_BtnOff"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.ResearchSysItemLink_BtnOff);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GetTechRRTabItem"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.GetTechRRTabItem);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GetTechTreeNodeItem"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.GetTechTreeNodeItem);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GetTechGuideCostItem"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.GetTechGuideCostItem);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GetTreeTabGuideItem"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.GetTreeTabGuideItem);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GetLoopItem_ShadowWay"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.GetLoopItem_ShadowWay);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GetNode_ShadowWay"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.GetNode_ShadowWay);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GetAuraSlot_ShadowWay"))
        {
          objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.GetAuraSlot_ShadowWay);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.GetShadowWayType!");
        objectTranslator.PushTPSDataGetShadowWayType(L, GetShadowWayType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.GetShadowWayType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
