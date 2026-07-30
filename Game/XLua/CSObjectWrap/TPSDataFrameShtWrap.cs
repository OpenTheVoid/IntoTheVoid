// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataFrameShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataFrameShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (FrameSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 4, 114, 0);
    Utils.RegisterFunc(L, -3, "GetShowNameLg", new lua_CSFunction(TPSDataFrameShtWrap._m_GetShowNameLg));
    Utils.RegisterFunc(L, -3, "GetDescribeLg", new lua_CSFunction(TPSDataFrameShtWrap._m_GetDescribeLg));
    Utils.RegisterFunc(L, -3, "GetStoryLg", new lua_CSFunction(TPSDataFrameShtWrap._m_GetStoryLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataFrameShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "VersionControl", new lua_CSFunction(TPSDataFrameShtWrap._g_get_VersionControl));
    Utils.RegisterFunc(L, -2, "Rare", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Rare));
    Utils.RegisterFunc(L, -2, "MaxHp", new lua_CSFunction(TPSDataFrameShtWrap._g_get_MaxHp));
    Utils.RegisterFunc(L, -2, "Armor", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Armor));
    Utils.RegisterFunc(L, -2, "CurEnergy", new lua_CSFunction(TPSDataFrameShtWrap._g_get_CurEnergy));
    Utils.RegisterFunc(L, -2, "MaxEnergy", new lua_CSFunction(TPSDataFrameShtWrap._g_get_MaxEnergy));
    Utils.RegisterFunc(L, -2, "MoveSpd", new lua_CSFunction(TPSDataFrameShtWrap._g_get_MoveSpd));
    Utils.RegisterFunc(L, -2, "DroppingAbsorb", new lua_CSFunction(TPSDataFrameShtWrap._g_get_DroppingAbsorb));
    Utils.RegisterFunc(L, -2, "Luck", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Luck));
    Utils.RegisterFunc(L, -2, "UnlockMR", new lua_CSFunction(TPSDataFrameShtWrap._g_get_UnlockMR));
    Utils.RegisterFunc(L, -2, "DefaultPolarity", new lua_CSFunction(TPSDataFrameShtWrap._g_get_DefaultPolarity));
    Utils.RegisterFunc(L, -2, "FrameElementFlag", new lua_CSFunction(TPSDataFrameShtWrap._g_get_FrameElementFlag));
    Utils.RegisterFunc(L, -2, "FrameBrand", new lua_CSFunction(TPSDataFrameShtWrap._g_get_FrameBrand));
    Utils.RegisterFunc(L, -2, "ShowTeam", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ShowTeam));
    Utils.RegisterFunc(L, -2, "LabelGroup", new lua_CSFunction(TPSDataFrameShtWrap._g_get_LabelGroup));
    Utils.RegisterFunc(L, -2, "ModType", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ModType));
    Utils.RegisterFunc(L, -2, "RivenType", new lua_CSFunction(TPSDataFrameShtWrap._g_get_RivenType));
    Utils.RegisterFunc(L, -2, "UpAttribute", new lua_CSFunction(TPSDataFrameShtWrap._g_get_UpAttribute));
    Utils.RegisterFunc(L, -2, "MaxStamina", new lua_CSFunction(TPSDataFrameShtWrap._g_get_MaxStamina));
    Utils.RegisterFunc(L, -2, "StaminaReg", new lua_CSFunction(TPSDataFrameShtWrap._g_get_StaminaReg));
    Utils.RegisterFunc(L, -2, "MaxShd", new lua_CSFunction(TPSDataFrameShtWrap._g_get_MaxShd));
    Utils.RegisterFunc(L, -2, "CDReduce", new lua_CSFunction(TPSDataFrameShtWrap._g_get_CDReduce));
    Utils.RegisterFunc(L, -2, "SkillRDmg", new lua_CSFunction(TPSDataFrameShtWrap._g_get_SkillRDmg));
    Utils.RegisterFunc(L, -2, "SkillRDuration", new lua_CSFunction(TPSDataFrameShtWrap._g_get_SkillRDuration));
    Utils.RegisterFunc(L, -2, "SkillRRange", new lua_CSFunction(TPSDataFrameShtWrap._g_get_SkillRRange));
    Utils.RegisterFunc(L, -2, "FrameShrapnelFix", new lua_CSFunction(TPSDataFrameShtWrap._g_get_FrameShrapnelFix));
    Utils.RegisterFunc(L, -2, "FrameCirt", new lua_CSFunction(TPSDataFrameShtWrap._g_get_FrameCirt));
    Utils.RegisterFunc(L, -2, "FrameCirtMult", new lua_CSFunction(TPSDataFrameShtWrap._g_get_FrameCirtMult));
    Utils.RegisterFunc(L, -2, "FrameTriggerRate", new lua_CSFunction(TPSDataFrameShtWrap._g_get_FrameTriggerRate));
    Utils.RegisterFunc(L, -2, "SpellRigidity", new lua_CSFunction(TPSDataFrameShtWrap._g_get_SpellRigidity));
    Utils.RegisterFunc(L, -2, "SelfDebuffTime", new lua_CSFunction(TPSDataFrameShtWrap._g_get_SelfDebuffTime));
    Utils.RegisterFunc(L, -2, "EnemyDebuffTime", new lua_CSFunction(TPSDataFrameShtWrap._g_get_EnemyDebuffTime));
    Utils.RegisterFunc(L, -2, "GravityCorrectionFix", new lua_CSFunction(TPSDataFrameShtWrap._g_get_GravityCorrectionFix));
    Utils.RegisterFunc(L, -2, "SkillRCost", new lua_CSFunction(TPSDataFrameShtWrap._g_get_SkillRCost));
    Utils.RegisterFunc(L, -2, "SkillIntervalTime", new lua_CSFunction(TPSDataFrameShtWrap._g_get_SkillIntervalTime));
    Utils.RegisterFunc(L, -2, "MovementSpeed", new lua_CSFunction(TPSDataFrameShtWrap._g_get_MovementSpeed));
    Utils.RegisterFunc(L, -2, "DefFix", new lua_CSFunction(TPSDataFrameShtWrap._g_get_DefFix));
    Utils.RegisterFunc(L, -2, "DmgIncrease", new lua_CSFunction(TPSDataFrameShtWrap._g_get_DmgIncrease));
    Utils.RegisterFunc(L, -2, "InsideWEFDmgFix", new lua_CSFunction(TPSDataFrameShtWrap._g_get_InsideWEFDmgFix));
    Utils.RegisterFunc(L, -2, "LootEffect", new lua_CSFunction(TPSDataFrameShtWrap._g_get_LootEffect));
    Utils.RegisterFunc(L, -2, "HpRegPerSec", new lua_CSFunction(TPSDataFrameShtWrap._g_get_HpRegPerSec));
    Utils.RegisterFunc(L, -2, "BonusRate", new lua_CSFunction(TPSDataFrameShtWrap._g_get_BonusRate));
    Utils.RegisterFunc(L, -2, "ShdReg", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ShdReg));
    Utils.RegisterFunc(L, -2, "ShieldChargingDelay", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ShieldChargingDelay));
    Utils.RegisterFunc(L, -2, "ShieldGatingTiming", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ShieldGatingTiming));
    Utils.RegisterFunc(L, -2, "ShdReInterval", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ShdReInterval));
    Utils.RegisterFunc(L, -2, "EnergyRegPerSec", new lua_CSFunction(TPSDataFrameShtWrap._g_get_EnergyRegPerSec));
    Utils.RegisterFunc(L, -2, "EnergyReg", new lua_CSFunction(TPSDataFrameShtWrap._g_get_EnergyReg));
    Utils.RegisterFunc(L, -2, "EnergyRegPrepare", new lua_CSFunction(TPSDataFrameShtWrap._g_get_EnergyRegPrepare));
    Utils.RegisterFunc(L, -2, "HenshinFuel", new lua_CSFunction(TPSDataFrameShtWrap._g_get_HenshinFuel));
    Utils.RegisterFunc(L, -2, "MaxFuel", new lua_CSFunction(TPSDataFrameShtWrap._g_get_MaxFuel));
    Utils.RegisterFunc(L, -2, "FuelCost", new lua_CSFunction(TPSDataFrameShtWrap._g_get_FuelCost));
    Utils.RegisterFunc(L, -2, "FuelRegenerate", new lua_CSFunction(TPSDataFrameShtWrap._g_get_FuelRegenerate));
    Utils.RegisterFunc(L, -2, "CancelMechaFuelCost", new lua_CSFunction(TPSDataFrameShtWrap._g_get_CancelMechaFuelCost));
    Utils.RegisterFunc(L, -2, "BattleSupStartTime", new lua_CSFunction(TPSDataFrameShtWrap._g_get_BattleSupStartTime));
    Utils.RegisterFunc(L, -2, "BattleSupDuration", new lua_CSFunction(TPSDataFrameShtWrap._g_get_BattleSupDuration));
    Utils.RegisterFunc(L, -2, "BattleSupCoolDown", new lua_CSFunction(TPSDataFrameShtWrap._g_get_BattleSupCoolDown));
    Utils.RegisterFunc(L, -2, "FMElementDmgFix", new lua_CSFunction(TPSDataFrameShtWrap._g_get_FMElementDmgFix));
    Utils.RegisterFunc(L, -2, "Character", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Character));
    Utils.RegisterFunc(L, -2, "CharacterUI", new lua_CSFunction(TPSDataFrameShtWrap._g_get_CharacterUI));
    Utils.RegisterFunc(L, -2, "DefSkill_A", new lua_CSFunction(TPSDataFrameShtWrap._g_get_DefSkill_A));
    Utils.RegisterFunc(L, -2, "Skill_A_List", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Skill_A_List));
    Utils.RegisterFunc(L, -2, "DefSkill_R", new lua_CSFunction(TPSDataFrameShtWrap._g_get_DefSkill_R));
    Utils.RegisterFunc(L, -2, "Skill_R_List", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Skill_R_List));
    Utils.RegisterFunc(L, -2, "DefSkill_P", new lua_CSFunction(TPSDataFrameShtWrap._g_get_DefSkill_P));
    Utils.RegisterFunc(L, -2, "Skill_P_List", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Skill_P_List));
    Utils.RegisterFunc(L, -2, "DefSkill_A5", new lua_CSFunction(TPSDataFrameShtWrap._g_get_DefSkill_A5));
    Utils.RegisterFunc(L, -2, "Skill_A5_List", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Skill_A5_List));
    Utils.RegisterFunc(L, -2, "Skill_A4", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Skill_A4));
    Utils.RegisterFunc(L, -2, "Skill_A5", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Skill_A5));
    Utils.RegisterFunc(L, -2, "FrameASkill", new lua_CSFunction(TPSDataFrameShtWrap._g_get_FrameASkill));
    Utils.RegisterFunc(L, -2, "FrameRSkill", new lua_CSFunction(TPSDataFrameShtWrap._g_get_FrameRSkill));
    Utils.RegisterFunc(L, -2, "Skill_P1", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Skill_P1));
    Utils.RegisterFunc(L, -2, "Skill_P4", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Skill_P4));
    Utils.RegisterFunc(L, -2, "FrameSkin", new lua_CSFunction(TPSDataFrameShtWrap._g_get_FrameSkin));
    Utils.RegisterFunc(L, -2, "DefaultSuit", new lua_CSFunction(TPSDataFrameShtWrap._g_get_DefaultSuit));
    Utils.RegisterFunc(L, -2, "FrameSuit", new lua_CSFunction(TPSDataFrameShtWrap._g_get_FrameSuit));
    Utils.RegisterFunc(L, -2, "DoublJumpSkill", new lua_CSFunction(TPSDataFrameShtWrap._g_get_DoublJumpSkill));
    Utils.RegisterFunc(L, -2, "ChargeJump", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ChargeJump));
    Utils.RegisterFunc(L, -2, "ChargeJumpTime", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ChargeJumpTime));
    Utils.RegisterFunc(L, -2, "ExecuteQTE", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ExecuteQTE));
    Utils.RegisterFunc(L, -2, "QutHenshin", new lua_CSFunction(TPSDataFrameShtWrap._g_get_QutHenshin));
    Utils.RegisterFunc(L, -2, "Switch_Skill_N", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Switch_Skill_N));
    Utils.RegisterFunc(L, -2, "SkillVideoIndex", new lua_CSFunction(TPSDataFrameShtWrap._g_get_SkillVideoIndex));
    Utils.RegisterFunc(L, -2, "DisableFocus", new lua_CSFunction(TPSDataFrameShtWrap._g_get_DisableFocus));
    Utils.RegisterFunc(L, -2, "DisableReload", new lua_CSFunction(TPSDataFrameShtWrap._g_get_DisableReload));
    Utils.RegisterFunc(L, -2, "CityBuff", new lua_CSFunction(TPSDataFrameShtWrap._g_get_CityBuff));
    Utils.RegisterFunc(L, -2, "Model", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Model));
    Utils.RegisterFunc(L, -2, "ShowModel", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ShowModel));
    Utils.RegisterFunc(L, -2, "FrameUI", new lua_CSFunction(TPSDataFrameShtWrap._g_get_FrameUI));
    Utils.RegisterFunc(L, -2, "ShowName", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ShowName));
    Utils.RegisterFunc(L, -2, "AlliedID", new lua_CSFunction(TPSDataFrameShtWrap._g_get_AlliedID));
    Utils.RegisterFunc(L, -2, "PlayerNameHeight", new lua_CSFunction(TPSDataFrameShtWrap._g_get_PlayerNameHeight));
    Utils.RegisterFunc(L, -2, "Describe", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Describe));
    Utils.RegisterFunc(L, -2, "Story", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Story));
    Utils.RegisterFunc(L, -2, "ActionGroup", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ActionGroup));
    Utils.RegisterFunc(L, -2, "ActionZoom", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ActionZoom));
    Utils.RegisterFunc(L, -2, "FreeAvatarItem", new lua_CSFunction(TPSDataFrameShtWrap._g_get_FreeAvatarItem));
    Utils.RegisterFunc(L, -2, "Craft", new lua_CSFunction(TPSDataFrameShtWrap._g_get_Craft));
    Utils.RegisterFunc(L, -2, "CraftQuest", new lua_CSFunction(TPSDataFrameShtWrap._g_get_CraftQuest));
    Utils.RegisterFunc(L, -2, "LinkItemID", new lua_CSFunction(TPSDataFrameShtWrap._g_get_LinkItemID));
    Utils.RegisterFunc(L, -2, "ShopItemID", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ShopItemID));
    Utils.RegisterFunc(L, -2, "ModWildOfferPoolID", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ModWildOfferPoolID));
    Utils.RegisterFunc(L, -2, "GunPoint", new lua_CSFunction(TPSDataFrameShtWrap._g_get_GunPoint));
    Utils.RegisterFunc(L, -2, "GunTail", new lua_CSFunction(TPSDataFrameShtWrap._g_get_GunTail));
    Utils.RegisterFunc(L, -2, "ExtraSlot", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ExtraSlot));
    Utils.RegisterFunc(L, -2, "ExtraBaseSlot", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ExtraBaseSlot));
    Utils.RegisterFunc(L, -2, "MonsterRadarRange", new lua_CSFunction(TPSDataFrameShtWrap._g_get_MonsterRadarRange));
    Utils.RegisterFunc(L, -2, "DropsRadarRange", new lua_CSFunction(TPSDataFrameShtWrap._g_get_DropsRadarRange));
    Utils.RegisterFunc(L, -2, "ResearchPoint", new lua_CSFunction(TPSDataFrameShtWrap._g_get_ResearchPoint));
    Utils.RegisterFunc(L, -2, "LevelUpResearchPoint", new lua_CSFunction(TPSDataFrameShtWrap._g_get_LevelUpResearchPoint));
    Utils.RegisterFunc(L, -2, "FrameTendencyFix", new lua_CSFunction(TPSDataFrameShtWrap._g_get_FrameTendencyFix));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataFrameShtWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        FrameSht o = new FrameSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.FrameSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showNameLg = ((FrameSht) objectTranslator.FastGetCSObj(L, 1)).GetShowNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, showNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDescribeLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string describeLg = ((FrameSht) objectTranslator.FastGetCSObj(L, 1)).GetDescribeLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, describeLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetStoryLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string storyLg = ((FrameSht) objectTranslator.FastGetCSObj(L, 1)).GetStoryLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, storyLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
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

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ID(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Name(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_VersionControl(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.VersionControl);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Rare(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Rare);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxHp(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MaxHp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Armor(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Armor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CurEnergy(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CurEnergy);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxEnergy(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MaxEnergy);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MoveSpd(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MoveSpd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DroppingAbsorb(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DroppingAbsorb);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Luck(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Luck);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UnlockMR(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.UnlockMR);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DefaultPolarity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.DefaultPolarity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameElementFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FrameElementFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameBrand(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataBrandType(L, csObj.FrameBrand);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowTeam(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowTeam);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LabelGroup(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.LabelGroup);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RivenType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataRivenType(L, csObj.RivenType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UpAttribute(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UpAttribute);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxStamina(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MaxStamina);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StaminaReg(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.StaminaReg);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxShd(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MaxShd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CDReduce(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CDReduce);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillRDmg(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SkillRDmg);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillRDuration(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SkillRDuration);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillRRange(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SkillRRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameShrapnelFix(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.FrameShrapnelFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameCirt(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.FrameCirt);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameCirtMult(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.FrameCirtMult);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameTriggerRate(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.FrameTriggerRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpellRigidity(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SpellRigidity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SelfDebuffTime(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SelfDebuffTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnemyDebuffTime(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.EnemyDebuffTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GravityCorrectionFix(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.GravityCorrectionFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillRCost(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SkillRCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillIntervalTime(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SkillIntervalTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MovementSpeed(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MovementSpeed);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DefFix(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DefFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DmgIncrease(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DmgIncrease);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InsideWEFDmgFix(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.InsideWEFDmgFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LootEffect(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.LootEffect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HpRegPerSec(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HpRegPerSec);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BonusRate(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.BonusRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShdReg(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ShdReg);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShieldChargingDelay(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ShieldChargingDelay);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShieldGatingTiming(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ShieldGatingTiming);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShdReInterval(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ShdReInterval);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnergyRegPerSec(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.EnergyRegPerSec);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnergyReg(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.EnergyReg);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnergyRegPrepare(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.EnergyRegPrepare);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HenshinFuel(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HenshinFuel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxFuel(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MaxFuel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FuelCost(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.FuelCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FuelRegenerate(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.FuelRegenerate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CancelMechaFuelCost(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CancelMechaFuelCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BattleSupStartTime(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.BattleSupStartTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BattleSupDuration(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.BattleSupDuration);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BattleSupCoolDown(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.BattleSupCoolDown);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FMElementDmgFix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FMElementDmgFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Character(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Character);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CharacterUI(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CharacterUI);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DefSkill_A(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DefSkill_A);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_A_List(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Skill_A_List);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DefSkill_R(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DefSkill_R);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_R_List(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Skill_R_List);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DefSkill_P(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DefSkill_P);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_P_List(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Skill_P_List);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DefSkill_A5(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DefSkill_A5);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_A5_List(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Skill_A5_List);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_A4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Skill_A4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_A5(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Skill_A5);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameASkill(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FrameASkill);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameRSkill(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FrameRSkill);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_P1(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Skill_P1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_P4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Skill_P4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameSkin(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FrameSkin);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DefaultSuit(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DefaultSuit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameSuit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FrameSuit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DoublJumpSkill(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DoublJumpSkill);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChargeJump(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ChargeJump);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChargeJumpTime(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ChargeJumpTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ExecuteQTE(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ExecuteQTE);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_QutHenshin(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.QutHenshin);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Switch_Skill_N(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Switch_Skill_N);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillVideoIndex(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SkillVideoIndex);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DisableFocus(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.DisableFocus);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DisableReload(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.DisableReload);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CityBuff(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CityBuff);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Model(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Model);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowModel(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowModel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameUI(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FrameUI);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowName(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AlliedID(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AlliedID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PlayerNameHeight(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.PlayerNameHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Describe(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Describe);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Story(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Story);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ActionGroup(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ActionGroup);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ActionZoom(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ActionZoom);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FreeAvatarItem(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FreeAvatarItem);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Craft(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Craft);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CraftQuest(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CraftQuest);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkItemID(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShopItemID(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShopItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModWildOfferPoolID(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModWildOfferPoolID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GunPoint(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.GunPoint);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GunTail(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.GunTail);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ExtraSlot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ExtraSlot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ExtraBaseSlot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSht csObj = (FrameSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ExtraBaseSlot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MonsterRadarRange(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MonsterRadarRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DropsRadarRange(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DropsRadarRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ResearchPoint(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ResearchPoint);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LevelUpResearchPoint(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LevelUpResearchPoint);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameTendencyFix(IntPtr L)
  {
    try
    {
      FrameSht csObj = (FrameSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.FrameTendencyFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
