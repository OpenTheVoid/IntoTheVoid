// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataWeaponShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataWeaponShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (WeaponSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 151, 0);
    Utils.RegisterFunc(L, -3, "GetShowNameLg", new lua_CSFunction(TPSDataWeaponShtWrap._m_GetShowNameLg));
    Utils.RegisterFunc(L, -3, "GetDescribeLg", new lua_CSFunction(TPSDataWeaponShtWrap._m_GetDescribeLg));
    Utils.RegisterFunc(L, -3, "GetStoryLg", new lua_CSFunction(TPSDataWeaponShtWrap._m_GetStoryLg));
    Utils.RegisterFunc(L, -3, "GetBPColorTypeDescLg", new lua_CSFunction(TPSDataWeaponShtWrap._m_GetBPColorTypeDescLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataWeaponShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -3, "GetWeaponLanguageDes", new lua_CSFunction(TPSDataWeaponShtWrap._m_GetWeaponLanguageDes));
    Utils.RegisterFunc(L, -3, "GetBPWeaponLanguageDes", new lua_CSFunction(TPSDataWeaponShtWrap._m_GetBPWeaponLanguageDes));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "ItemId", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ItemId));
    Utils.RegisterFunc(L, -2, "WeaponElementFlag", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponElementFlag));
    Utils.RegisterFunc(L, -2, "WeaponElementFlagDmg", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponElementFlagDmg));
    Utils.RegisterFunc(L, -2, "WeaponElementFlagDmgFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponElementFlagDmgFix));
    Utils.RegisterFunc(L, -2, "WeaponElementFlagDmg0", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponElementFlagDmg0));
    Utils.RegisterFunc(L, -2, "WeaponElementFlagDmg1", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponElementFlagDmg1));
    Utils.RegisterFunc(L, -2, "WeaponElementFlagDmg2", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponElementFlagDmg2));
    Utils.RegisterFunc(L, -2, "WeaponElementFlagDmg3", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponElementFlagDmg3));
    Utils.RegisterFunc(L, -2, "WeaponElementFlagDmg4", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponElementFlagDmg4));
    Utils.RegisterFunc(L, -2, "WeaponElementFlagDmg5", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponElementFlagDmg5));
    Utils.RegisterFunc(L, -2, "WeaponElementFlagDmg6", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponElementFlagDmg6));
    Utils.RegisterFunc(L, -2, "WeaponElementFlagDmg7", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponElementFlagDmg7));
    Utils.RegisterFunc(L, -2, "WeaponElementFlagDmg8", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponElementFlagDmg8));
    Utils.RegisterFunc(L, -2, "WeaponElementFlagDmg9", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponElementFlagDmg9));
    Utils.RegisterFunc(L, -2, "WeaponElementFlagDmg10", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponElementFlagDmg10));
    Utils.RegisterFunc(L, -2, "RangeElementFlagDmg0", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RangeElementFlagDmg0));
    Utils.RegisterFunc(L, -2, "RangeElementFlagDmg1", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RangeElementFlagDmg1));
    Utils.RegisterFunc(L, -2, "RangeElementFlagDmg2", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RangeElementFlagDmg2));
    Utils.RegisterFunc(L, -2, "RangeElementFlagDmg3", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RangeElementFlagDmg3));
    Utils.RegisterFunc(L, -2, "RangeElementFlagDmg4", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RangeElementFlagDmg4));
    Utils.RegisterFunc(L, -2, "RangeElementFlagDmg5", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RangeElementFlagDmg5));
    Utils.RegisterFunc(L, -2, "RangeElementFlagDmg6", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RangeElementFlagDmg6));
    Utils.RegisterFunc(L, -2, "RangeElementFlagDmg7", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RangeElementFlagDmg7));
    Utils.RegisterFunc(L, -2, "RangeElementFlagDmg8", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RangeElementFlagDmg8));
    Utils.RegisterFunc(L, -2, "RangeElementFlagDmg9", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RangeElementFlagDmg9));
    Utils.RegisterFunc(L, -2, "RangeElementFlagDmg10", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RangeElementFlagDmg10));
    Utils.RegisterFunc(L, -2, "ChargeWeaponElementFlagDmgFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ChargeWeaponElementFlagDmgFix));
    Utils.RegisterFunc(L, -2, "RangeWeaponElementFlagDmgFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RangeWeaponElementFlagDmgFix));
    Utils.RegisterFunc(L, -2, "DotDuration", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_DotDuration));
    Utils.RegisterFunc(L, -2, "ComboDuration", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ComboDuration));
    Utils.RegisterFunc(L, -2, "MeleeComboTime", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_MeleeComboTime));
    Utils.RegisterFunc(L, -2, "ComboAtkFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ComboAtkFix));
    Utils.RegisterFunc(L, -2, "AddComboChance", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_AddComboChance));
    Utils.RegisterFunc(L, -2, "InitialCombo", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_InitialCombo));
    Utils.RegisterFunc(L, -2, "HAEfficiency", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_HAEfficiency));
    Utils.RegisterFunc(L, -2, "HADmgFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_HADmgFix));
    Utils.RegisterFunc(L, -2, "SlamDmgFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_SlamDmgFix));
    Utils.RegisterFunc(L, -2, "HeavySlamDmgFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_HeavySlamDmgFix));
    Utils.RegisterFunc(L, -2, "SwordWaveRange", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_SwordWaveRange));
    Utils.RegisterFunc(L, -2, "SwordWaveDmgFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_SwordWaveDmgFix));
    Utils.RegisterFunc(L, -2, "WeaponBrand", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponBrand));
    Utils.RegisterFunc(L, -2, "WeaponPolarity", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponPolarity));
    Utils.RegisterFunc(L, -2, "ExtraSlot", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ExtraSlot));
    Utils.RegisterFunc(L, -2, "Character", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_Character));
    Utils.RegisterFunc(L, -2, "Frame", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_Frame));
    Utils.RegisterFunc(L, -2, "UnlockMR", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_UnlockMR));
    Utils.RegisterFunc(L, -2, "RivenType", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RivenType));
    Utils.RegisterFunc(L, -2, "Rare", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_Rare));
    Utils.RegisterFunc(L, -2, "ModType", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ModType));
    Utils.RegisterFunc(L, -2, "WeaponAudioType", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponAudioType));
    Utils.RegisterFunc(L, -2, "WeaponType", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponType));
    Utils.RegisterFunc(L, -2, "WeaponType2", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponType2));
    Utils.RegisterFunc(L, -2, "Attack", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_Attack));
    Utils.RegisterFunc(L, -2, "AttackFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_AttackFix));
    Utils.RegisterFunc(L, -2, "AtkFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_AtkFix));
    Utils.RegisterFunc(L, -2, "HpDamageAttackFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_HpDamageAttackFix));
    Utils.RegisterFunc(L, -2, "ShieldDamageAttackFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ShieldDamageAttackFix));
    Utils.RegisterFunc(L, -2, "RealWeaponDmg", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RealWeaponDmg));
    Utils.RegisterFunc(L, -2, "RealCrossHair", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RealCrossHair));
    Utils.RegisterFunc(L, -2, "DmgRange", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_DmgRange));
    Utils.RegisterFunc(L, -2, "ChargeDmgRangeFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ChargeDmgRangeFix));
    Utils.RegisterFunc(L, -2, "RangeDmgRangeFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RangeDmgRangeFix));
    Utils.RegisterFunc(L, -2, "HitRecoveryPower", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_HitRecoveryPower));
    Utils.RegisterFunc(L, -2, "AttackRigidity", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_AttackRigidity));
    Utils.RegisterFunc(L, -2, "BulletSpeed", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_BulletSpeed));
    Utils.RegisterFunc(L, -2, "MinAtkSpd", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_MinAtkSpd));
    Utils.RegisterFunc(L, -2, "AtkSpd", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_AtkSpd));
    Utils.RegisterFunc(L, -2, "MaxAtkSpd", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_MaxAtkSpd));
    Utils.RegisterFunc(L, -2, "PierceRate", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_PierceRate));
    Utils.RegisterFunc(L, -2, "Pierce", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_Pierce));
    Utils.RegisterFunc(L, -2, "ExtraAttachFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ExtraAttachFix));
    Utils.RegisterFunc(L, -2, "FireMode", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_FireMode));
    Utils.RegisterFunc(L, -2, "TriggerRate", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_TriggerRate));
    Utils.RegisterFunc(L, -2, "ChargeTriggerRateFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ChargeTriggerRateFix));
    Utils.RegisterFunc(L, -2, "RangeTriggerRateFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RangeTriggerRateFix));
    Utils.RegisterFunc(L, -2, "Crit", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_Crit));
    Utils.RegisterFunc(L, -2, "CritMult", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_CritMult));
    Utils.RegisterFunc(L, -2, "ChargeCritFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ChargeCritFix));
    Utils.RegisterFunc(L, -2, "ChargeCritMultFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ChargeCritMultFix));
    Utils.RegisterFunc(L, -2, "RangeCritFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RangeCritFix));
    Utils.RegisterFunc(L, -2, "RangeCritMultFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RangeCritMultFix));
    Utils.RegisterFunc(L, -2, "SpecialAtk1", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_SpecialAtk1));
    Utils.RegisterFunc(L, -2, "SpecialAtk2", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_SpecialAtk2));
    Utils.RegisterFunc(L, -2, "SpecialAtk3", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_SpecialAtk3));
    Utils.RegisterFunc(L, -2, "SpecialAtk4", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_SpecialAtk4));
    Utils.RegisterFunc(L, -2, "AttackDistance", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_AttackDistance));
    Utils.RegisterFunc(L, -2, "AutoFireDistance", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_AutoFireDistance));
    Utils.RegisterFunc(L, -2, "OutOfDistance", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_OutOfDistance));
    Utils.RegisterFunc(L, -2, "OptimalRange", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_OptimalRange));
    Utils.RegisterFunc(L, -2, "MaxAttenuationRange", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_MaxAttenuationRange));
    Utils.RegisterFunc(L, -2, "AttenuationFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_AttenuationFix));
    Utils.RegisterFunc(L, -2, "MAXAttenuationFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_MAXAttenuationFix));
    Utils.RegisterFunc(L, -2, "AARange", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_AARange));
    Utils.RegisterFunc(L, -2, "AimAssistAngle", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_AimAssistAngle));
    Utils.RegisterFunc(L, -2, "MaxAimAssistAngle", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_MaxAimAssistAngle));
    Utils.RegisterFunc(L, -2, "VertRecoilFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_VertRecoilFix));
    Utils.RegisterFunc(L, -2, "HoriRecoilFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_HoriRecoilFix));
    Utils.RegisterFunc(L, -2, "CrosshairRange", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_CrosshairRange));
    Utils.RegisterFunc(L, -2, "VertRecoil", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_VertRecoil));
    Utils.RegisterFunc(L, -2, "HoriRecoil", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_HoriRecoil));
    Utils.RegisterFunc(L, -2, "WPFrontMultiplier", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WPFrontMultiplier));
    Utils.RegisterFunc(L, -2, "WPBackCirtMultiplier", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WPBackCirtMultiplier));
    Utils.RegisterFunc(L, -2, "TriggerEffect", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_TriggerEffect));
    Utils.RegisterFunc(L, -2, "MinAmmo", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_MinAmmo));
    Utils.RegisterFunc(L, -2, "MaxAmmo", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_MaxAmmo));
    Utils.RegisterFunc(L, -2, "AmmoLimit", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_AmmoLimit));
    Utils.RegisterFunc(L, -2, "Shrapnel", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_Shrapnel));
    Utils.RegisterFunc(L, -2, "Refire", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_Refire));
    Utils.RegisterFunc(L, -2, "ReloadTime", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ReloadTime));
    Utils.RegisterFunc(L, -2, "ChargeTime", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ChargeTime));
    Utils.RegisterFunc(L, -2, "SkillN1", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_SkillN1));
    Utils.RegisterFunc(L, -2, "SkillN2", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_SkillN2));
    Utils.RegisterFunc(L, -2, "SkillNList", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_SkillNList));
    Utils.RegisterFunc(L, -2, "Skill_AC", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_Skill_AC));
    Utils.RegisterFunc(L, -2, "WPElementDmgFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WPElementDmgFix));
    Utils.RegisterFunc(L, -2, "AimUISize", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_AimUISize));
    Utils.RegisterFunc(L, -2, "Model", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_Model));
    Utils.RegisterFunc(L, -2, "ShowModel", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ShowModel));
    Utils.RegisterFunc(L, -2, "ModelGroup", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ModelGroup));
    Utils.RegisterFunc(L, -2, "AimUI", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_AimUI));
    Utils.RegisterFunc(L, -2, "AimFocusUI", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_AimFocusUI));
    Utils.RegisterFunc(L, -2, "OpticalMagnification", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_OpticalMagnification));
    Utils.RegisterFunc(L, -2, "CurGear", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_CurGear));
    Utils.RegisterFunc(L, -2, "RealReloadRatio", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_RealReloadRatio));
    Utils.RegisterFunc(L, -2, "ReloadUI", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ReloadUI));
    Utils.RegisterFunc(L, -2, "HitMarker", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_HitMarker));
    Utils.RegisterFunc(L, -2, "HitMarkerWeak", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_HitMarkerWeak));
    Utils.RegisterFunc(L, -2, "HitMarkerKill", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_HitMarkerKill));
    Utils.RegisterFunc(L, -2, "HitMarkerWeakKill", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_HitMarkerWeakKill));
    Utils.RegisterFunc(L, -2, "AddEnergy", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_AddEnergy));
    Utils.RegisterFunc(L, -2, "WeaponSketchUI", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponSketchUI));
    Utils.RegisterFunc(L, -2, "Craft", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_Craft));
    Utils.RegisterFunc(L, -2, "CraftQuest", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_CraftQuest));
    Utils.RegisterFunc(L, -2, "ResistMod", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ResistMod));
    Utils.RegisterFunc(L, -2, "Icon", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_Icon));
    Utils.RegisterFunc(L, -2, "TendencyFix", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_TendencyFix));
    Utils.RegisterFunc(L, -2, "ShopItemID", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ShopItemID));
    Utils.RegisterFunc(L, -2, "DamageTextMaxExitCount", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_DamageTextMaxExitCount));
    Utils.RegisterFunc(L, -2, "WeaponRare", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponRare));
    Utils.RegisterFunc(L, -2, "ModWildOfferPoolID", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ModWildOfferPoolID));
    Utils.RegisterFunc(L, -2, "FocusIcon", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_FocusIcon));
    Utils.RegisterFunc(L, -2, "WeaponSkin", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponSkin));
    Utils.RegisterFunc(L, -2, "WeaponInscription", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponInscription));
    Utils.RegisterFunc(L, -2, "ShowName", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ShowName));
    Utils.RegisterFunc(L, -2, "Describe", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_Describe));
    Utils.RegisterFunc(L, -2, "Story", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_Story));
    Utils.RegisterFunc(L, -2, "BPColorTypeDesc", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_BPColorTypeDesc));
    Utils.RegisterFunc(L, -2, "WeaponValueApply", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_WeaponValueApply));
    Utils.RegisterFunc(L, -2, "ResearchPoint", new lua_CSFunction(TPSDataWeaponShtWrap._g_get_ResearchPoint));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataWeaponShtWrap.__CreateInstance), 1, 0, 0);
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
        WeaponSht o = new WeaponSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.WeaponSht constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showNameLg = ((WeaponSht) objectTranslator.FastGetCSObj(L, 1)).GetShowNameLg(objectTranslator.GetParams<string>(L, 2));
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
      string describeLg = ((WeaponSht) objectTranslator.FastGetCSObj(L, 1)).GetDescribeLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, describeLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetStoryLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string storyLg = ((WeaponSht) objectTranslator.FastGetCSObj(L, 1)).GetStoryLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, storyLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBPColorTypeDescLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string bpColorTypeDescLg = ((WeaponSht) objectTranslator.FastGetCSObj(L, 1)).GetBPColorTypeDescLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, bpColorTypeDescLg);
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
  private static int _m_GetWeaponLanguageDes(IntPtr L)
  {
    try
    {
      string weaponLanguageDes = ((WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetWeaponLanguageDes(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, weaponLanguageDes);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBPWeaponLanguageDes(IntPtr L)
  {
    try
    {
      string weaponLanguageDes = ((WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetBPWeaponLanguageDes(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, weaponLanguageDes);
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
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemId(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponElementFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponElementFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponElementFlagDmg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponElementFlagDmg);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponElementFlagDmgFix(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.WeaponElementFlagDmgFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponElementFlagDmg0(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponElementFlagDmg0);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponElementFlagDmg1(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponElementFlagDmg1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponElementFlagDmg2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponElementFlagDmg2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponElementFlagDmg3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponElementFlagDmg3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponElementFlagDmg4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponElementFlagDmg4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponElementFlagDmg5(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponElementFlagDmg5);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponElementFlagDmg6(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponElementFlagDmg6);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponElementFlagDmg7(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponElementFlagDmg7);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponElementFlagDmg8(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponElementFlagDmg8);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponElementFlagDmg9(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponElementFlagDmg9);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponElementFlagDmg10(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponElementFlagDmg10);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeElementFlagDmg0(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RangeElementFlagDmg0);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeElementFlagDmg1(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RangeElementFlagDmg1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeElementFlagDmg2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RangeElementFlagDmg2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeElementFlagDmg3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RangeElementFlagDmg3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeElementFlagDmg4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RangeElementFlagDmg4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeElementFlagDmg5(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RangeElementFlagDmg5);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeElementFlagDmg6(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RangeElementFlagDmg6);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeElementFlagDmg7(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RangeElementFlagDmg7);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeElementFlagDmg8(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RangeElementFlagDmg8);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeElementFlagDmg9(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RangeElementFlagDmg9);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeElementFlagDmg10(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RangeElementFlagDmg10);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChargeWeaponElementFlagDmgFix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ChargeWeaponElementFlagDmgFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeWeaponElementFlagDmgFix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RangeWeaponElementFlagDmgFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DotDuration(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DotDuration);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ComboDuration(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ComboDuration);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MeleeComboTime(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MeleeComboTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ComboAtkFix(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ComboAtkFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AddComboChance(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AddComboChance);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InitialCombo(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.InitialCombo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HAEfficiency(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HAEfficiency);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HADmgFix(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HADmgFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SlamDmgFix(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SlamDmgFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HeavySlamDmgFix(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HeavySlamDmgFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SwordWaveRange(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SwordWaveRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SwordWaveDmgFix(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SwordWaveDmgFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponBrand(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataBrandType(L, csObj.WeaponBrand);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponPolarity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponPolarity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ExtraSlot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ExtraSlot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Character(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Character);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Frame(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Frame);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UnlockMR(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.UnlockMR);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RivenType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataRivenType(L, csObj.RivenType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Rare(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Rare);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponAudioType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataModType(L, csObj.WeaponAudioType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponType2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponType2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Attack(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Attack);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttackFix(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AttackFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AtkFix(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AtkFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HpDamageAttackFix(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HpDamageAttackFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShieldDamageAttackFix(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ShieldDamageAttackFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RealWeaponDmg(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.RealWeaponDmg);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RealCrossHair(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.RealCrossHair);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DmgRange(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DmgRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChargeDmgRangeFix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ChargeDmgRangeFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeDmgRangeFix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RangeDmgRangeFix);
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
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HitRecoveryPower);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttackRigidity(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AttackRigidity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BulletSpeed(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.BulletSpeed);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MinAtkSpd(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MinAtkSpd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AtkSpd(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AtkSpd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxAtkSpd(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MaxAtkSpd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PierceRate(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.PierceRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pierce(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Pierce);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ExtraAttachFix(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ExtraAttachFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FireMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataFireMode(L, csObj.FireMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TriggerRate(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.TriggerRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChargeTriggerRateFix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ChargeTriggerRateFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeTriggerRateFix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RangeTriggerRateFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Crit(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Crit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CritMult(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CritMult);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChargeCritFix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ChargeCritFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChargeCritMultFix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ChargeCritMultFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeCritFix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RangeCritFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RangeCritMultFix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RangeCritMultFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpecialAtk1(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SpecialAtk1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpecialAtk2(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SpecialAtk2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpecialAtk3(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SpecialAtk3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpecialAtk4(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SpecialAtk4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttackDistance(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AttackDistance);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AutoFireDistance(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AutoFireDistance);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OutOfDistance(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.OutOfDistance);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OptimalRange(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.OptimalRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxAttenuationRange(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MaxAttenuationRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttenuationFix(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AttenuationFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MAXAttenuationFix(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MAXAttenuationFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AARange(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AARange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AimAssistAngle(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AimAssistAngle);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxAimAssistAngle(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MaxAimAssistAngle);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_VertRecoilFix(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.VertRecoilFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HoriRecoilFix(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HoriRecoilFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CrosshairRange(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CrosshairRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_VertRecoil(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.VertRecoil);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HoriRecoil(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HoriRecoil);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WPFrontMultiplier(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.WPFrontMultiplier);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WPBackCirtMultiplier(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.WPBackCirtMultiplier);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TriggerEffect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TriggerEffect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MinAmmo(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MinAmmo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxAmmo(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MaxAmmo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AmmoLimit(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AmmoLimit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Shrapnel(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Shrapnel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Refire(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Refire);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ReloadTime(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ReloadTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChargeTime(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ChargeTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillN1(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SkillN1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillN2(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SkillN2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillNList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SkillNList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skill_AC(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Skill_AC);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WPElementDmgFix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WPElementDmgFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AimUISize(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AimUISize);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Model(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Model);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowModel(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowModel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModelGroup(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModelGroup);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AimUI(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AimUI);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AimFocusUI(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AimFocusUI);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OpticalMagnification(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.OpticalMagnification);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CurGear(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CurGear);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RealReloadRatio(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.RealReloadRatio);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ReloadUI(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ReloadUI);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HitMarker(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.HitMarker);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HitMarkerWeak(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.HitMarkerWeak);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HitMarkerKill(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.HitMarkerKill);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HitMarkerWeakKill(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.HitMarkerWeakKill);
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
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AddEnergy);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponSketchUI(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WeaponSketchUI);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Craft(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Craft);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CraftQuest(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CraftQuest);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ResistMod(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ResistMod);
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
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Icon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TendencyFix(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.TendencyFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShopItemID(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShopItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DamageTextMaxExitCount(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DamageTextMaxExitCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponRare(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WeaponRare);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModWildOfferPoolID(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModWildOfferPoolID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FocusIcon(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FocusIcon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponSkin(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WeaponSkin);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponInscription(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WeaponInscription);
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
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Describe);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Story(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Story);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BPColorTypeDesc(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.BPColorTypeDesc);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponValueApply(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht csObj = (WeaponSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponValueApply);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ResearchPoint(IntPtr L)
  {
    try
    {
      WeaponSht csObj = (WeaponSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ResearchPoint);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
