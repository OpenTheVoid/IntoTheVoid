// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataAllSkillShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataAllSkillShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (AllSkillSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 9, 69, 0);
    Utils.RegisterFunc(L, -3, "GetShowNameLg", new lua_CSFunction(TPSDataAllSkillShtWrap._m_GetShowNameLg));
    Utils.RegisterFunc(L, -3, "GetDescribeLg", new lua_CSFunction(TPSDataAllSkillShtWrap._m_GetDescribeLg));
    Utils.RegisterFunc(L, -3, "GetSubDescribeLg", new lua_CSFunction(TPSDataAllSkillShtWrap._m_GetSubDescribeLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataAllSkillShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -3, "GetUnitSkillLanguageDes", new lua_CSFunction(TPSDataAllSkillShtWrap._m_GetUnitSkillLanguageDes));
    Utils.RegisterFunc(L, -3, "GetUnitCompSkillLanguageDes", new lua_CSFunction(TPSDataAllSkillShtWrap._m_GetUnitCompSkillLanguageDes));
    Utils.RegisterFunc(L, -3, "GetUnitSkillLanguageDesByTable", new lua_CSFunction(TPSDataAllSkillShtWrap._m_GetUnitSkillLanguageDesByTable));
    Utils.RegisterFunc(L, -3, "GetUnitCompSkillLanguageDesByTable", new lua_CSFunction(TPSDataAllSkillShtWrap._m_GetUnitCompSkillLanguageDesByTable));
    Utils.RegisterFunc(L, -3, "GetSkillLvByFrame", new lua_CSFunction(TPSDataAllSkillShtWrap._m_GetSkillLvByFrame));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "CharacterSkill", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_CharacterSkill));
    Utils.RegisterFunc(L, -2, "EditorPath", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_EditorPath));
    Utils.RegisterFunc(L, -2, "Module", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_Module));
    Utils.RegisterFunc(L, -2, "LinkCharacter", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_LinkCharacter));
    Utils.RegisterFunc(L, -2, "SkillTag", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SkillTag));
    Utils.RegisterFunc(L, -2, "DmgTag", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_DmgTag));
    Utils.RegisterFunc(L, -2, "SkillMult", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SkillMult));
    Utils.RegisterFunc(L, -2, "Interactive", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_Interactive));
    Utils.RegisterFunc(L, -2, "CoolDown", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_CoolDown));
    Utils.RegisterFunc(L, -2, "ProtectCD", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_ProtectCD));
    Utils.RegisterFunc(L, -2, "IgnoreCD", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_IgnoreCD));
    Utils.RegisterFunc(L, -2, "Stack", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_Stack));
    Utils.RegisterFunc(L, -2, "Tier", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_Tier));
    Utils.RegisterFunc(L, -2, "ChildAnimationValue", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_ChildAnimationValue));
    Utils.RegisterFunc(L, -2, "ChildAnimationName", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_ChildAnimationName));
    Utils.RegisterFunc(L, -2, "UiValue", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_UiValue));
    Utils.RegisterFunc(L, -2, "CostType", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_CostType));
    Utils.RegisterFunc(L, -2, "TimeCostEnergy", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_TimeCostEnergy));
    Utils.RegisterFunc(L, -2, "TimeEnterCD", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_TimeEnterCD));
    Utils.RegisterFunc(L, -2, "AnimationType", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_AnimationType));
    Utils.RegisterFunc(L, -2, "Reentry", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_Reentry));
    Utils.RegisterFunc(L, -2, "SkillAnimationType", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SkillAnimationType));
    Utils.RegisterFunc(L, -2, "SkillSpeedType", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SkillSpeedType));
    Utils.RegisterFunc(L, -2, "SendOnSkillStart", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SendOnSkillStart));
    Utils.RegisterFunc(L, -2, "IntoFocus", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_IntoFocus));
    Utils.RegisterFunc(L, -2, "ExitFocus", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_ExitFocus));
    Utils.RegisterFunc(L, -2, "HitSuspend", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_HitSuspend));
    Utils.RegisterFunc(L, -2, "CostValue", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_CostValue));
    Utils.RegisterFunc(L, -2, "WeakSkill", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_WeakSkill));
    Utils.RegisterFunc(L, -2, "WeakSkillTime", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_WeakSkillTime));
    Utils.RegisterFunc(L, -2, "SkillSwitchGroup", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SkillSwitchGroup));
    Utils.RegisterFunc(L, -2, "SkillSwitchTime", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SkillSwitchTime));
    Utils.RegisterFunc(L, -2, "QteEnergyExpireTime", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_QteEnergyExpireTime));
    Utils.RegisterFunc(L, -2, "QteEnergyMax", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_QteEnergyMax));
    Utils.RegisterFunc(L, -2, "AISkillRange", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_AISkillRange));
    Utils.RegisterFunc(L, -2, "SkillSpeed", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SkillSpeed));
    Utils.RegisterFunc(L, -2, "Range", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_Range));
    Utils.RegisterFunc(L, -2, "Duration", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_Duration));
    Utils.RegisterFunc(L, -2, "Dmg", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_Dmg));
    Utils.RegisterFunc(L, -2, "IntervalTime", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_IntervalTime));
    Utils.RegisterFunc(L, -2, "RangeFix", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_RangeFix));
    Utils.RegisterFunc(L, -2, "DurationFix", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_DurationFix));
    Utils.RegisterFunc(L, -2, "DmgFix", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_DmgFix));
    Utils.RegisterFunc(L, -2, "IntervalTimeFix", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_IntervalTimeFix));
    Utils.RegisterFunc(L, -2, "SkillCrit", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SkillCrit));
    Utils.RegisterFunc(L, -2, "SkillCritMult", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SkillCritMult));
    Utils.RegisterFunc(L, -2, "SkillWeaponMult", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SkillWeaponMult));
    Utils.RegisterFunc(L, -2, "SkillTriggerRate", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SkillTriggerRate));
    Utils.RegisterFunc(L, -2, "Cards", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_Cards));
    Utils.RegisterFunc(L, -2, "TriggerFix", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_TriggerFix));
    Utils.RegisterFunc(L, -2, "DisableState", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_DisableState));
    Utils.RegisterFunc(L, -2, "AddEnergy", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_AddEnergy));
    Utils.RegisterFunc(L, -2, "HitRecoveryPower", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_HitRecoveryPower));
    Utils.RegisterFunc(L, -2, "SkillValueMultApply", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SkillValueMultApply));
    Utils.RegisterFunc(L, -2, "Icon", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_Icon));
    Utils.RegisterFunc(L, -2, "ShowName", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_ShowName));
    Utils.RegisterFunc(L, -2, "Describe", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_Describe));
    Utils.RegisterFunc(L, -2, "SubDescribe", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SubDescribe));
    Utils.RegisterFunc(L, -2, "SkillLabelGroup", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SkillLabelGroup));
    Utils.RegisterFunc(L, -2, "SkillVideo", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SkillVideo));
    Utils.RegisterFunc(L, -2, "SkillVocIndex", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_SkillVocIndex));
    Utils.RegisterFunc(L, -2, "OnAddBuffChangeSkill", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_OnAddBuffChangeSkill));
    Utils.RegisterFunc(L, -2, "CombatState", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_CombatState));
    Utils.RegisterFunc(L, -2, "StackMult_R", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_StackMult_R));
    Utils.RegisterFunc(L, -2, "StackMult_D", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_StackMult_D));
    Utils.RegisterFunc(L, -2, "StackMult_Dmg", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_StackMult_Dmg));
    Utils.RegisterFunc(L, -2, "StackMult_IntervalTime", new lua_CSFunction(TPSDataAllSkillShtWrap._g_get_StackMult_IntervalTime));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataAllSkillShtWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        AllSkillSht o = new AllSkillSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.AllSkillSht constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showNameLg = ((AllSkillSht) objectTranslator.FastGetCSObj(L, 1)).GetShowNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, showNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDescribeLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string describeLg = ((AllSkillSht) objectTranslator.FastGetCSObj(L, 1)).GetDescribeLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, describeLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSubDescribeLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string subDescribeLg = ((AllSkillSht) objectTranslator.FastGetCSObj(L, 1)).GetSubDescribeLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, subDescribeLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnAfterSerialized(IntPtr L)
  {
    try
    {
      ((EERowData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnAfterSerialized();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitSkillLanguageDes(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 5 && objectTranslator.Assignable<FriendCampUnitType>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<ItemData>(L, 4) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        FriendCampUnitType val;
        objectTranslator.Get(L, 2, out val);
        int lv = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        ItemData itemData = (ItemData) objectTranslator.GetObject(L, 4, typeof (ItemData));
        bool detailInfo = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
        string skillLanguageDes = csObj.GetUnitSkillLanguageDes(val, lv, itemData, detailInfo);
        XLua.LuaDLL.Lua.lua_pushstring(L, skillLanguageDes);
        return 1;
      }
      if (num == 4)
      {
        if (objectTranslator.Assignable<FriendCampUnitType>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (objectTranslator.Assignable<ItemData>(L, 4))
            {
              FriendCampUnitType val;
              objectTranslator.Get(L, 2, out val);
              int lv = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              ItemData itemData = (ItemData) objectTranslator.GetObject(L, 4, typeof (ItemData));
              string skillLanguageDes = csObj.GetUnitSkillLanguageDes(val, lv, itemData);
              XLua.LuaDLL.Lua.lua_pushstring(L, skillLanguageDes);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.AllSkillSht.GetUnitSkillLanguageDes!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitCompSkillLanguageDes(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 6 && objectTranslator.Assignable<FriendCampUnitType>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<ItemData>(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        FriendCampUnitType val;
        objectTranslator.Get(L, 2, out val);
        int lv = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int compLv = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        ItemData itemData = (ItemData) objectTranslator.GetObject(L, 5, typeof (ItemData));
        bool detailInfo = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        string skillLanguageDes = csObj.GetUnitCompSkillLanguageDes(val, lv, compLv, itemData, detailInfo);
        XLua.LuaDLL.Lua.lua_pushstring(L, skillLanguageDes);
        return 1;
      }
      if (num == 5)
      {
        if (objectTranslator.Assignable<FriendCampUnitType>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (objectTranslator.Assignable<ItemData>(L, 5))
              {
                FriendCampUnitType val;
                objectTranslator.Get(L, 2, out val);
                int lv = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
                int compLv = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                ItemData itemData = (ItemData) objectTranslator.GetObject(L, 5, typeof (ItemData));
                string skillLanguageDes = csObj.GetUnitCompSkillLanguageDes(val, lv, compLv, itemData);
                XLua.LuaDLL.Lua.lua_pushstring(L, skillLanguageDes);
                return 1;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.AllSkillSht.GetUnitCompSkillLanguageDes!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitSkillLanguageDesByTable(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 5 && objectTranslator.Assignable<FriendCampUnitType>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && (XLua.LuaDLL.Lua.lua_isnil(L, 4) || XLua.LuaDLL.Lua.lua_type(L, 4) == LuaTypes.LUA_TTABLE) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        FriendCampUnitType val;
        objectTranslator.Get(L, 2, out val);
        int lv = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        LuaTable luaTable = (LuaTable) objectTranslator.GetObject(L, 4, typeof (LuaTable));
        bool detailInfo = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
        string languageDesByTable = csObj.GetUnitSkillLanguageDesByTable(val, lv, luaTable, detailInfo);
        XLua.LuaDLL.Lua.lua_pushstring(L, languageDesByTable);
        return 1;
      }
      if (num == 4)
      {
        if (objectTranslator.Assignable<FriendCampUnitType>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (!XLua.LuaDLL.Lua.lua_isnil(L, 4))
            {
              if (XLua.LuaDLL.Lua.lua_type(L, 4) != LuaTypes.LUA_TTABLE)
                goto label_9;
            }
            FriendCampUnitType val;
            objectTranslator.Get(L, 2, out val);
            int lv = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
            LuaTable luaTable = (LuaTable) objectTranslator.GetObject(L, 4, typeof (LuaTable));
            string languageDesByTable = csObj.GetUnitSkillLanguageDesByTable(val, lv, luaTable);
            XLua.LuaDLL.Lua.lua_pushstring(L, languageDesByTable);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.AllSkillSht.GetUnitSkillLanguageDesByTable!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitCompSkillLanguageDesByTable(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 6 && objectTranslator.Assignable<FriendCampUnitType>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && (XLua.LuaDLL.Lua.lua_isnil(L, 5) || XLua.LuaDLL.Lua.lua_type(L, 5) == LuaTypes.LUA_TTABLE) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        FriendCampUnitType val;
        objectTranslator.Get(L, 2, out val);
        int lv = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int compLv = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        LuaTable luaTable = (LuaTable) objectTranslator.GetObject(L, 5, typeof (LuaTable));
        bool detailInfo = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        string languageDesByTable = csObj.GetUnitCompSkillLanguageDesByTable(val, lv, compLv, luaTable, detailInfo);
        XLua.LuaDLL.Lua.lua_pushstring(L, languageDesByTable);
        return 1;
      }
      if (num == 5)
      {
        if (objectTranslator.Assignable<FriendCampUnitType>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (!XLua.LuaDLL.Lua.lua_isnil(L, 5))
              {
                if (XLua.LuaDLL.Lua.lua_type(L, 5) != LuaTypes.LUA_TTABLE)
                  goto label_10;
              }
              FriendCampUnitType val;
              objectTranslator.Get(L, 2, out val);
              int lv = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              int compLv = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
              LuaTable luaTable = (LuaTable) objectTranslator.GetObject(L, 5, typeof (LuaTable));
              string languageDesByTable = csObj.GetUnitCompSkillLanguageDesByTable(val, lv, compLv, luaTable);
              XLua.LuaDLL.Lua.lua_pushstring(L, languageDesByTable);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.AllSkillSht.GetUnitCompSkillLanguageDesByTable!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSkillLvByFrame(IntPtr L)
  {
    try
    {
      int skillLvByFrame = ((AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetSkillLvByFrame(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, skillLvByFrame);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ID(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Name(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CharacterSkill(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CharacterSkill);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EditorPath(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.EditorPath);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Module(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataSkillModule(L, csObj.Module);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkCharacter(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkCharacter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillTag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataSkillTag(L, csObj.SkillTag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DmgTag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.DmgTag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillMult(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SkillMult);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Interactive(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataSkillInteractive(L, csObj.Interactive);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CoolDown(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CoolDown);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ProtectCD(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ProtectCD);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IgnoreCD(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IgnoreCD);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Stack(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Stack);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Tier(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Tier);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChildAnimationValue(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ChildAnimationValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChildAnimationName(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ChildAnimationName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UiValue(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.UiValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CostType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataSkillCost(L, csObj.CostType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TimeCostEnergy(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataTimeCostEnergy(L, csObj.TimeCostEnergy);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TimeEnterCD(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataTimeEnterCD(L, csObj.TimeEnterCD);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AnimationType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataAnimationType(L, csObj.AnimationType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Reentry(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.Reentry);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillAnimationType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataSkillAnimationType(L, csObj.SkillAnimationType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillSpeedType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataSkillSpeedType(L, csObj.SkillSpeedType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SendOnSkillStart(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.SendOnSkillStart);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IntoFocus(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IntoFocus);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ExitFocus(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.ExitFocus);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HitSuspend(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.HitSuspend);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CostValue(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CostValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeakSkill(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WeakSkill);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeakSkillTime(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WeakSkillTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillSwitchGroup(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SkillSwitchGroup);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillSwitchTime(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SkillSwitchTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_QteEnergyExpireTime(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.QteEnergyExpireTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_QteEnergyMax(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.QteEnergyMax);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AISkillRange(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AISkillRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillSpeed(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SkillSpeed);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Range(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Range);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Duration(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Duration);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Dmg(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Dmg);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IntervalTime(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.IntervalTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeFix(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.RangeFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DurationFix(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DurationFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DmgFix(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DmgFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IntervalTimeFix(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.IntervalTimeFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillCrit(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SkillCrit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillCritMult(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SkillCritMult);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillWeaponMult(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SkillWeaponMult);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillTriggerRate(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SkillTriggerRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Cards(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Cards);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TriggerFix(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.TriggerFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DisableState(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataDisableState(L, csObj.DisableState);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AddEnergy(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AddEnergy);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HitRecoveryPower(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HitRecoveryPower);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillValueMultApply(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SkillValueMultApply);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Icon(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Icon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowName(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Describe(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Describe);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SubDescribe(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.SubDescribe);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillLabelGroup(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SkillLabelGroup);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillVideo(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SkillVideo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillVocIndex(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SkillVocIndex);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OnAddBuffChangeSkill(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.OnAddBuffChangeSkill);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CombatState(IntPtr L)
  {
    try
    {
      AllSkillSht csObj = (AllSkillSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CombatState);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StackMult_R(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.StackMult_R);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StackMult_D(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.StackMult_D);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StackMult_Dmg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.StackMult_Dmg);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StackMult_IntervalTime(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht csObj = (AllSkillSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.StackMult_IntervalTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
