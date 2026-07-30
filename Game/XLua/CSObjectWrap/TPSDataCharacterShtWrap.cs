// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataCharacterShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataCharacterShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (CharacterSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 4, 89, 0);
    Utils.RegisterFunc(L, -3, "GetShowNameLg", new lua_CSFunction(TPSDataCharacterShtWrap._m_GetShowNameLg));
    Utils.RegisterFunc(L, -3, "GetShowName2Lg", new lua_CSFunction(TPSDataCharacterShtWrap._m_GetShowName2Lg));
    Utils.RegisterFunc(L, -3, "GetDescribeLg", new lua_CSFunction(TPSDataCharacterShtWrap._m_GetDescribeLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataCharacterShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "NAME", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_NAME));
    Utils.RegisterFunc(L, -2, "OriginChar", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_OriginChar));
    Utils.RegisterFunc(L, -2, "CampType", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_CampType));
    Utils.RegisterFunc(L, -2, "Rare", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Rare));
    Utils.RegisterFunc(L, -2, "MaxHp", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_MaxHp));
    Utils.RegisterFunc(L, -2, "CharecterElementFlag", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_CharecterElementFlag));
    Utils.RegisterFunc(L, -2, "HpReg", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_HpReg));
    Utils.RegisterFunc(L, -2, "MaxEnergy", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_MaxEnergy));
    Utils.RegisterFunc(L, -2, "MaxEnergyT1", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_MaxEnergyT1));
    Utils.RegisterFunc(L, -2, "MaxEnergyT2", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_MaxEnergyT2));
    Utils.RegisterFunc(L, -2, "EnergyReg", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_EnergyReg));
    Utils.RegisterFunc(L, -2, "EnergyRegPrepare", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_EnergyRegPrepare));
    Utils.RegisterFunc(L, -2, "Attack", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Attack));
    Utils.RegisterFunc(L, -2, "AttackDistance", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_AttackDistance));
    Utils.RegisterFunc(L, -2, "AtkSpdFix", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_AtkSpdFix));
    Utils.RegisterFunc(L, -2, "AtkSpd", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_AtkSpd));
    Utils.RegisterFunc(L, -2, "Armor", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Armor));
    Utils.RegisterFunc(L, -2, "OutsideMoveSpd", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_OutsideMoveSpd));
    Utils.RegisterFunc(L, -2, "MoveSpdChange", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_MoveSpdChange));
    Utils.RegisterFunc(L, -2, "RunScale", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_RunScale));
    Utils.RegisterFunc(L, -2, "RunSpdChange", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_RunSpdChange));
    Utils.RegisterFunc(L, -2, "FocusSpdChange", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_FocusSpdChange));
    Utils.RegisterFunc(L, -2, "JumpHeight", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_JumpHeight));
    Utils.RegisterFunc(L, -2, "JumpAddNumber", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_JumpAddNumber));
    Utils.RegisterFunc(L, -2, "FalterAdd", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_FalterAdd));
    Utils.RegisterFunc(L, -2, "Crit", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Crit));
    Utils.RegisterFunc(L, -2, "CritMult", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_CritMult));
    Utils.RegisterFunc(L, -2, "AimAttackAdd", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_AimAttackAdd));
    Utils.RegisterFunc(L, -2, "ExtraDmg", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_ExtraDmg));
    Utils.RegisterFunc(L, -2, "CDReduce", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_CDReduce));
    Utils.RegisterFunc(L, -2, "Luck", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Luck));
    Utils.RegisterFunc(L, -2, "AttenuationFix", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_AttenuationFix));
    Utils.RegisterFunc(L, -2, "MAXAttenuationFix", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_MAXAttenuationFix));
    Utils.RegisterFunc(L, -2, "CrosshairRange", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_CrosshairRange));
    Utils.RegisterFunc(L, -2, "FocusScale", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_FocusScale));
    Utils.RegisterFunc(L, -2, "DefaultSkin", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_DefaultSkin));
    Utils.RegisterFunc(L, -2, "SkinList", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_SkinList));
    Utils.RegisterFunc(L, -2, "Prefab", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Prefab));
    Utils.RegisterFunc(L, -2, "PrefabShow", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_PrefabShow));
    Utils.RegisterFunc(L, -2, "PrefabList", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_PrefabList));
    Utils.RegisterFunc(L, -2, "PrefabShowList", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_PrefabShowList));
    Utils.RegisterFunc(L, -2, "HitSkeleton", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_HitSkeleton));
    Utils.RegisterFunc(L, -2, "ProjectileSpd", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_ProjectileSpd));
    Utils.RegisterFunc(L, -2, "Skill_T_Qte", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Skill_T_Qte));
    Utils.RegisterFunc(L, -2, "Skill_R", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Skill_R));
    Utils.RegisterFunc(L, -2, "Skill_A1", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Skill_A1));
    Utils.RegisterFunc(L, -2, "Skill_A2", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Skill_A2));
    Utils.RegisterFunc(L, -2, "Skill_T1", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Skill_T1));
    Utils.RegisterFunc(L, -2, "Skill_A4", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Skill_A4));
    Utils.RegisterFunc(L, -2, "DefaultPolarity", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_DefaultPolarity));
    Utils.RegisterFunc(L, -2, "Skill_A5", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Skill_A5));
    Utils.RegisterFunc(L, -2, "Skill_J", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Skill_J));
    Utils.RegisterFunc(L, -2, "Skill_Reserve", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Skill_Reserve));
    Utils.RegisterFunc(L, -2, "Skill_KillReplace", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Skill_KillReplace));
    Utils.RegisterFunc(L, -2, "Skill_Replace", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Skill_Replace));
    Utils.RegisterFunc(L, -2, "Skill_P1", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Skill_P1));
    Utils.RegisterFunc(L, -2, "Skill_P2", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Skill_P2));
    Utils.RegisterFunc(L, -2, "Skill_P3", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Skill_P3));
    Utils.RegisterFunc(L, -2, "ComboBuff", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_ComboBuff));
    Utils.RegisterFunc(L, -2, "UpgradeByTalent", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_UpgradeByTalent));
    Utils.RegisterFunc(L, -2, "UpgradeByLevel", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_UpgradeByLevel));
    Utils.RegisterFunc(L, -2, "TalentLine", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_TalentLine));
    Utils.RegisterFunc(L, -2, "UpAttribute", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_UpAttribute));
    Utils.RegisterFunc(L, -2, "WeaponType", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_WeaponType));
    Utils.RegisterFunc(L, -2, "DefaultWeapon", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_DefaultWeapon));
    Utils.RegisterFunc(L, -2, "TempWeaponList", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_TempWeaponList));
    Utils.RegisterFunc(L, -2, "ShowWeaponList", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_ShowWeaponList));
    Utils.RegisterFunc(L, -2, "WeaponList", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_WeaponList));
    Utils.RegisterFunc(L, -2, "DefaultFrame", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_DefaultFrame));
    Utils.RegisterFunc(L, -2, "TempFrameList", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_TempFrameList));
    Utils.RegisterFunc(L, -2, "ShowFrameList", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_ShowFrameList));
    Utils.RegisterFunc(L, -2, "FrameList", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_FrameList));
    Utils.RegisterFunc(L, -2, "Alignment", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Alignment));
    Utils.RegisterFunc(L, -2, "Threat", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Threat));
    Utils.RegisterFunc(L, -2, "ShowName", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_ShowName));
    Utils.RegisterFunc(L, -2, "ShowName2", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_ShowName2));
    Utils.RegisterFunc(L, -2, "Describe", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Describe));
    Utils.RegisterFunc(L, -2, "CharIcon", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_CharIcon));
    Utils.RegisterFunc(L, -2, "CharCardIcon", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_CharCardIcon));
    Utils.RegisterFunc(L, -2, "CharacterUI", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_CharacterUI));
    Utils.RegisterFunc(L, -2, "DoorIcon", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_DoorIcon));
    Utils.RegisterFunc(L, -2, "DoorIcon2", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_DoorIcon2));
    Utils.RegisterFunc(L, -2, "ModType", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_ModType));
    Utils.RegisterFunc(L, -2, "UnlockMR", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_UnlockMR));
    Utils.RegisterFunc(L, -2, "Craft", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_Craft));
    Utils.RegisterFunc(L, -2, "CraftQuest", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_CraftQuest));
    Utils.RegisterFunc(L, -2, "PlayerNum", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_PlayerNum));
    Utils.RegisterFunc(L, -2, "ShopItemID", new lua_CSFunction(TPSDataCharacterShtWrap._g_get_ShopItemID));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataCharacterShtWrap.__CreateInstance), 1, 0, 0);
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
        CharacterSht o = new CharacterSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.CharacterSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showNameLg = ((CharacterSht) objectTranslator.FastGetCSObj(L, 1)).GetShowNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, showNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowName2Lg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showName2Lg = ((CharacterSht) objectTranslator.FastGetCSObj(L, 1)).GetShowName2Lg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, showName2Lg);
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
      string describeLg = ((CharacterSht) objectTranslator.FastGetCSObj(L, 1)).GetDescribeLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, describeLg);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NAME(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NAME);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OriginChar(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.OriginChar);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CampType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataCampType(L, csObj.CampType);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MaxHp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CharecterElementFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataElementFlag(L, csObj.CharecterElementFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HpReg(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HpReg);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MaxEnergy);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxEnergyT1(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MaxEnergyT1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxEnergyT2(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MaxEnergyT2);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.EnergyRegPrepare);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Attack(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Attack);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttackDistance(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AttackDistance);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AtkSpdFix(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AtkSpdFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AtkSpd(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AtkSpd);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Armor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OutsideMoveSpd(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.OutsideMoveSpd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MoveSpdChange(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MoveSpdChange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RunScale(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.RunScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RunSpdChange(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.RunSpdChange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FocusSpdChange(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.FocusSpdChange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_JumpHeight(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.JumpHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_JumpAddNumber(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.JumpAddNumber);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FalterAdd(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.FalterAdd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Crit(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Crit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CritMult(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CritMult);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AimAttackAdd(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AimAttackAdd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ExtraDmg(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ExtraDmg);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CDReduce);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Luck);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttenuationFix(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AttenuationFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MAXAttenuationFix(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MAXAttenuationFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CrosshairRange(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CrosshairRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FocusScale(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.FocusScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DefaultSkin(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DefaultSkin);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkinList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SkinList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Prefab(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Prefab);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PrefabShow(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PrefabShow);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PrefabList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PrefabList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PrefabShowList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PrefabShowList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HitSkeleton(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataPointType(L, csObj.HitSkeleton);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ProjectileSpd(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ProjectileSpd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_T_Qte(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Skill_T_Qte);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_R(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Skill_R);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_A1(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Skill_A1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_A2(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Skill_A2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_T1(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Skill_T1);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Skill_A4);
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
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.DefaultPolarity);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Skill_A5);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_J(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Skill_J);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_Reserve(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Skill_Reserve);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_KillReplace(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Skill_KillReplace);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_Replace(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Skill_Replace);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Skill_P1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_P2(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Skill_P2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_P3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Skill_P3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ComboBuff(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ComboBuff);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UpgradeByTalent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UpgradeByTalent);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UpgradeByLevel(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UpgradeByLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TalentLine(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TalentLine);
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
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UpAttribute);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataModType(L, csObj.WeaponType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DefaultWeapon(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DefaultWeapon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TempWeaponList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TempWeaponList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowWeaponList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ShowWeaponList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DefaultFrame(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DefaultFrame);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TempFrameList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TempFrameList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowFrameList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ShowFrameList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FrameList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Alignment(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataBrandType(L, csObj.Alignment);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Threat(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Threat);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowName2(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowName2);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Describe);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CharIcon(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CharIcon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CharCardIcon(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CharCardIcon);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CharacterUI);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DoorIcon(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DoorIcon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DoorIcon2(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DoorIcon2);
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
      CharacterSht csObj = (CharacterSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModType);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.UnlockMR);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CraftQuest);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PlayerNum(IntPtr L)
  {
    try
    {
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.PlayerNum);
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
      CharacterSht csObj = (CharacterSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShopItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
