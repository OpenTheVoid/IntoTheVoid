// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeBeUnitWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeBeUnitWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (BeUnit);
    Utils.BeginObjectRegister(type, L, translator, 0, 106, 28, 16 /*0x10*/);
    Utils.RegisterFunc(L, -3, "AddBeforeCreateEntityModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_AddBeforeCreateEntityModifier));
    Utils.RegisterFunc(L, -3, "AddBeforeAddBuffModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_AddBeforeAddBuffModifier));
    Utils.RegisterFunc(L, -3, "AddBeforeCalculateDamageModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_AddBeforeCalculateDamageModifier));
    Utils.RegisterFunc(L, -3, "AddAfterCalculateDamageModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_AddAfterCalculateDamageModifier));
    Utils.RegisterFunc(L, -3, "AddAfterBeCalculateDamageModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_AddAfterBeCalculateDamageModifier));
    Utils.RegisterFunc(L, -3, "AddBeforeBeCalculateDamageModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_AddBeforeBeCalculateDamageModifier));
    Utils.RegisterFunc(L, -3, "RemoveBeforeCreateEntityModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_RemoveBeforeCreateEntityModifier));
    Utils.RegisterFunc(L, -3, "RemoveBeforeAddBuffModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_RemoveBeforeAddBuffModifier));
    Utils.RegisterFunc(L, -3, "RemoveBeforeCalculateDamageModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_RemoveBeforeCalculateDamageModifier));
    Utils.RegisterFunc(L, -3, "RemoveBeforeBeCalculateDamageModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_RemoveBeforeBeCalculateDamageModifier));
    Utils.RegisterFunc(L, -3, "RemoveAfterCalculateDamageModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_RemoveAfterCalculateDamageModifier));
    Utils.RegisterFunc(L, -3, "RemoveAfterBeCalculateDamageModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_RemoveAfterBeCalculateDamageModifier));
    Utils.RegisterFunc(L, -3, "SetBeUnitCamp", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_SetBeUnitCamp));
    Utils.RegisterFunc(L, -3, "SetBeUnitCampNotNormal", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_SetBeUnitCampNotNormal));
    Utils.RegisterFunc(L, -3, "OnShowCallBack", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_OnShowCallBack));
    Utils.RegisterFunc(L, -3, "OnInit", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_OnInit));
    Utils.RegisterFunc(L, -3, "AfterLoadClip", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_AfterLoadClip));
    Utils.RegisterFunc(L, -3, "OnCreate", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_OnCreate));
    Utils.RegisterFunc(L, -3, "Invalid", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_Invalid));
    Utils.RegisterFunc(L, -3, "ModifyState", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_ModifyState));
    Utils.RegisterFunc(L, -3, "OnDestroy", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_OnDestroy));
    Utils.RegisterFunc(L, -3, "SnapTargetShot", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_SnapTargetShot));
    Utils.RegisterFunc(L, -3, "SetAimSwitchTime", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_SetAimSwitchTime));
    Utils.RegisterFunc(L, -3, "SetStateMachine", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_SetStateMachine));
    Utils.RegisterFunc(L, -3, "GetState", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetState));
    Utils.RegisterFunc(L, -3, "IsActiveState", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_IsActiveState));
    Utils.RegisterFunc(L, -3, "InvokeOnBeforeAddBuffModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_InvokeOnBeforeAddBuffModifier));
    Utils.RegisterFunc(L, -3, "InvokeOnBeforeCreateEntityModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_InvokeOnBeforeCreateEntityModifier));
    Utils.RegisterFunc(L, -3, "InvokeOnBeforeCalculateDamageModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_InvokeOnBeforeCalculateDamageModifier));
    Utils.RegisterFunc(L, -3, "InvokeOnBeforeBeCalculateDamageModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_InvokeOnBeforeBeCalculateDamageModifier));
    Utils.RegisterFunc(L, -3, "InvokeOnAfterCalculateDamageModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_InvokeOnAfterCalculateDamageModifier));
    Utils.RegisterFunc(L, -3, "InvokeOnAfterBeCalculateDamageModifier", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_InvokeOnAfterBeCalculateDamageModifier));
    Utils.RegisterFunc(L, -3, "InternalSetVisible", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_InternalSetVisible));
    Utils.RegisterFunc(L, -3, "GetDestroyTimer", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetDestroyTimer));
    Utils.RegisterFunc(L, -3, "AddLuaDirty", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_AddLuaDirty));
    Utils.RegisterFunc(L, -3, "CanAutoFire", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_CanAutoFire));
    Utils.RegisterFunc(L, -3, "CanBeAutoFire", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_CanBeAutoFire));
    Utils.RegisterFunc(L, -3, "GetThreatSwitch", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetThreatSwitch));
    Utils.RegisterFunc(L, -3, "GetIgnoreAnimatorTimeScale", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetIgnoreAnimatorTimeScale));
    Utils.RegisterFunc(L, -3, "BeHit", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_BeHit));
    Utils.RegisterFunc(L, -3, "PerformanceHitAttachPoint", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_PerformanceHitAttachPoint));
    Utils.RegisterFunc(L, -3, "CheckCamp", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_CheckCamp));
    Utils.RegisterFunc(L, -3, "Resurrect", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_Resurrect));
    Utils.RegisterFunc(L, -3, "SetDemiDead", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_SetDemiDead));
    Utils.RegisterFunc(L, -3, "SetDead", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_SetDead));
    Utils.RegisterFunc(L, -3, "DeadProgress", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_DeadProgress));
    Utils.RegisterFunc(L, -3, "TryGetShieldMaterialType", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_TryGetShieldMaterialType));
    Utils.RegisterFunc(L, -3, "DispatchUpdateLuaEvent", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_DispatchUpdateLuaEvent));
    Utils.RegisterFunc(L, -3, "DispatchDeadLuaEvent", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_DispatchDeadLuaEvent));
    Utils.RegisterFunc(L, -3, "DispatchInitialLuaEvent", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_DispatchInitialLuaEvent));
    Utils.RegisterFunc(L, -3, "GetLuaTargetEnum", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetLuaTargetEnum));
    Utils.RegisterFunc(L, -3, "AddStateFlagByStateType", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_AddStateFlagByStateType));
    Utils.RegisterFunc(L, -3, "RemoveStateFlagByStateType", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_RemoveStateFlagByStateType));
    Utils.RegisterFunc(L, -3, "BuffModifyState", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_BuffModifyState));
    Utils.RegisterFunc(L, -3, "AddTag", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_AddTag));
    Utils.RegisterFunc(L, -3, "HasTag", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_HasTag));
    Utils.RegisterFunc(L, -3, "RemoveTag", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_RemoveTag));
    Utils.RegisterFunc(L, -3, "InitAttr", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_InitAttr));
    Utils.RegisterFunc(L, -3, "GetAllSkillID", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetAllSkillID));
    Utils.RegisterFunc(L, -3, "CheckSkillID", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_CheckSkillID));
    Utils.RegisterFunc(L, -3, "CheckFrameID", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_CheckFrameID));
    Utils.RegisterFunc(L, -3, "Update", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_Update));
    Utils.RegisterFunc(L, -3, "LateUpdate", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_LateUpdate));
    Utils.RegisterFunc(L, -3, "BlockAttr", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_BlockAttr));
    Utils.RegisterFunc(L, -3, "RemoveBlockAttr", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_RemoveBlockAttr));
    Utils.RegisterFunc(L, -3, "GetAttrValue", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetAttrValue));
    Utils.RegisterFunc(L, -3, "GetRawValue", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetRawValue));
    Utils.RegisterFunc(L, -3, "AddAttrValue", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_AddAttrValue));
    Utils.RegisterFunc(L, -3, "SetAttrValue", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_SetAttrValue));
    Utils.RegisterFunc(L, -3, "SetAttrBaseValue", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_SetAttrBaseValue));
    Utils.RegisterFunc(L, -3, "MultAttrValue", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_MultAttrValue));
    Utils.RegisterFunc(L, -3, "MultMultAttrValue", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_MultMultAttrValue));
    Utils.RegisterFunc(L, -3, "RestoreDefaultValue", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_RestoreDefaultValue));
    Utils.RegisterFunc(L, -3, "BuffMultValue", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_BuffMultValue));
    Utils.RegisterFunc(L, -3, "BuffMultAddValue", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_BuffMultAddValue));
    Utils.RegisterFunc(L, -3, "BuffMultMultValue", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_BuffMultMultValue));
    Utils.RegisterFunc(L, -3, "BeginRootMotion", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_BeginRootMotion));
    Utils.RegisterFunc(L, -3, "ResetRootMotion", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_ResetRootMotion));
    Utils.RegisterFunc(L, -3, "EndRootMotion", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_EndRootMotion));
    Utils.RegisterFunc(L, -3, "Move", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_Move));
    Utils.RegisterFunc(L, -3, "CheckCollision", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_CheckCollision));
    Utils.RegisterFunc(L, -3, "GetSkillCoolDown", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetSkillCoolDown));
    Utils.RegisterFunc(L, -3, "GetSkillRange", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetSkillRange));
    Utils.RegisterFunc(L, -3, "GetSkillCoolDownByID", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetSkillCoolDownByID));
    Utils.RegisterFunc(L, -3, "GetWeaponSkillExcelID", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetWeaponSkillExcelID));
    Utils.RegisterFunc(L, -3, "GetSkillUnit", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetSkillUnit));
    Utils.RegisterFunc(L, -3, "GetAllSkillAttr", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetAllSkillAttr));
    Utils.RegisterFunc(L, -3, "AddSkillAttr", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_AddSkillAttr));
    Utils.RegisterFunc(L, -3, "AddFireAttr", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_AddFireAttr));
    Utils.RegisterFunc(L, -3, "HasSkillGraph", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_HasSkillGraph));
    Utils.RegisterFunc(L, -3, "AddSkillGraph", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_AddSkillGraph));
    Utils.RegisterFunc(L, -3, "GetRunSpd", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetRunSpd));
    Utils.RegisterFunc(L, -3, "HasSkill", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_HasSkill));
    Utils.RegisterFunc(L, -3, "GetSkillAttrsArray", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetSkillAttrsArray));
    Utils.RegisterFunc(L, -3, "GetSkillAttr", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetSkillAttr));
    Utils.RegisterFunc(L, -3, "GetSkillAttrBase", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetSkillAttrBase));
    Utils.RegisterFunc(L, -3, "GetSkillBaseAttr", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_GetSkillBaseAttr));
    Utils.RegisterFunc(L, -3, "AddSkillAttrValue", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_AddSkillAttrValue));
    Utils.RegisterFunc(L, -3, "SetSkillAttrValue", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_SetSkillAttrValue));
    Utils.RegisterFunc(L, -3, "BuffAddSkillAttrValue", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_BuffAddSkillAttrValue));
    Utils.RegisterFunc(L, -3, "BuffMultSkillAttrValue", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_BuffMultSkillAttrValue));
    Utils.RegisterFunc(L, -3, "SelfRelease", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_SelfRelease));
    Utils.RegisterFunc(L, -3, "AddSkillBuff", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_AddSkillBuff));
    Utils.RegisterFunc(L, -3, "RemoveSkillBuff", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_RemoveSkillBuff));
    Utils.RegisterFunc(L, -3, "IsCharacterCamp", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_IsCharacterCamp));
    Utils.RegisterFunc(L, -3, "UISkillUpdateCoolDown", new lua_CSFunction(TPSRunTimeBeUnitWrap._m_UISkillUpdateCoolDown));
    Utils.RegisterFunc(L, -2, "ComMult", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_ComMult));
    Utils.RegisterFunc(L, -2, "SkillMult", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_SkillMult));
    Utils.RegisterFunc(L, -2, "beObject", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_beObject));
    Utils.RegisterFunc(L, -2, "SuccessCallBack", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_SuccessCallBack));
    Utils.RegisterFunc(L, -2, "SuccessLoadObjectCallBack", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_SuccessLoadObjectCallBack));
    Utils.RegisterFunc(L, -2, "LastDamageInfo", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_LastDamageInfo));
    Utils.RegisterFunc(L, -2, "CanBeHurt", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_CanBeHurt));
    Utils.RegisterFunc(L, -2, "Camp", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_Camp));
    Utils.RegisterFunc(L, -2, "BeUnitCamp", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_BeUnitCamp));
    Utils.RegisterFunc(L, -2, "threatType", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_threatType));
    Utils.RegisterFunc(L, -2, "EntityReleased", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_EntityReleased));
    Utils.RegisterFunc(L, -2, "EffectVisible", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_EffectVisible));
    Utils.RegisterFunc(L, -2, "TimeScale", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_TimeScale));
    Utils.RegisterFunc(L, -2, "SkillFlagGroup", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_SkillFlagGroup));
    Utils.RegisterFunc(L, -2, "PFlag", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_PFlag));
    Utils.RegisterFunc(L, -2, "LFlag", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_LFlag));
    Utils.RegisterFunc(L, -2, "BFlag", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_BFlag));
    Utils.RegisterFunc(L, -2, "BTagFlag", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_BTagFlag));
    Utils.RegisterFunc(L, -2, "SystemFlag", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_SystemFlag));
    Utils.RegisterFunc(L, -2, "ServerMarkDead", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_ServerMarkDead));
    Utils.RegisterFunc(L, -2, "ServerMarkDemiDead", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_ServerMarkDemiDead));
    Utils.RegisterFunc(L, -2, "IsDead", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_IsDead));
    Utils.RegisterFunc(L, -2, "IsDemiDead", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_IsDemiDead));
    Utils.RegisterFunc(L, -2, "IgnoreAnimatorTimeScale", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_IgnoreAnimatorTimeScale));
    Utils.RegisterFunc(L, -2, "ImmuneFlag", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_ImmuneFlag));
    Utils.RegisterFunc(L, -2, "BuffTagDic", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_BuffTagDic));
    Utils.RegisterFunc(L, -2, "ImmuneTagDic", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_ImmuneTagDic));
    Utils.RegisterFunc(L, -2, "Attr", new lua_CSFunction(TPSRunTimeBeUnitWrap._g_get_Attr));
    Utils.RegisterFunc(L, -1, "ComMult", new lua_CSFunction(TPSRunTimeBeUnitWrap._s_set_ComMult));
    Utils.RegisterFunc(L, -1, "SkillMult", new lua_CSFunction(TPSRunTimeBeUnitWrap._s_set_SkillMult));
    Utils.RegisterFunc(L, -1, "beObject", new lua_CSFunction(TPSRunTimeBeUnitWrap._s_set_beObject));
    Utils.RegisterFunc(L, -1, "SuccessCallBack", new lua_CSFunction(TPSRunTimeBeUnitWrap._s_set_SuccessCallBack));
    Utils.RegisterFunc(L, -1, "SuccessLoadObjectCallBack", new lua_CSFunction(TPSRunTimeBeUnitWrap._s_set_SuccessLoadObjectCallBack));
    Utils.RegisterFunc(L, -1, "CanBeHurt", new lua_CSFunction(TPSRunTimeBeUnitWrap._s_set_CanBeHurt));
    Utils.RegisterFunc(L, -1, "SkillFlagGroup", new lua_CSFunction(TPSRunTimeBeUnitWrap._s_set_SkillFlagGroup));
    Utils.RegisterFunc(L, -1, "PFlag", new lua_CSFunction(TPSRunTimeBeUnitWrap._s_set_PFlag));
    Utils.RegisterFunc(L, -1, "LFlag", new lua_CSFunction(TPSRunTimeBeUnitWrap._s_set_LFlag));
    Utils.RegisterFunc(L, -1, "BFlag", new lua_CSFunction(TPSRunTimeBeUnitWrap._s_set_BFlag));
    Utils.RegisterFunc(L, -1, "BTagFlag", new lua_CSFunction(TPSRunTimeBeUnitWrap._s_set_BTagFlag));
    Utils.RegisterFunc(L, -1, "SystemFlag", new lua_CSFunction(TPSRunTimeBeUnitWrap._s_set_SystemFlag));
    Utils.RegisterFunc(L, -1, "ServerMarkDead", new lua_CSFunction(TPSRunTimeBeUnitWrap._s_set_ServerMarkDead));
    Utils.RegisterFunc(L, -1, "ServerMarkDemiDead", new lua_CSFunction(TPSRunTimeBeUnitWrap._s_set_ServerMarkDemiDead));
    Utils.RegisterFunc(L, -1, "ImmuneFlag", new lua_CSFunction(TPSRunTimeBeUnitWrap._s_set_ImmuneFlag));
    Utils.RegisterFunc(L, -1, "ImmuneTagDic", new lua_CSFunction(TPSRunTimeBeUnitWrap._s_set_ImmuneTagDic));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSRunTimeBeUnitWrap.__CreateInstance), 1, 0, 0);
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
        BeUnit o = new BeUnit();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.BeUnit constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddBeforeCreateEntityModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).AddBeforeCreateEntityModifier(objectTranslator.GetDelegate<ActionRef<EntityMetaInfo, EntityComposer>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddBeforeAddBuffModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).AddBeforeAddBuffModifier(objectTranslator.GetDelegate<Action<BuffUnit>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddBeforeCalculateDamageModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).AddBeforeCalculateDamageModifier(objectTranslator.GetDelegate<Action<DamageProcessInfo>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddAfterCalculateDamageModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).AddAfterCalculateDamageModifier(objectTranslator.GetDelegate<Action<DamageProcessInfo>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddAfterBeCalculateDamageModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).AddAfterBeCalculateDamageModifier(objectTranslator.GetDelegate<Action<DamageProcessInfo>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddBeforeBeCalculateDamageModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).AddBeforeBeCalculateDamageModifier(objectTranslator.GetDelegate<Action<DamageProcessInfo>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveBeforeCreateEntityModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).RemoveBeforeCreateEntityModifier(objectTranslator.GetDelegate<ActionRef<EntityMetaInfo, EntityComposer>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveBeforeAddBuffModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).RemoveBeforeAddBuffModifier(objectTranslator.GetDelegate<Action<BuffUnit>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveBeforeCalculateDamageModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).RemoveBeforeCalculateDamageModifier(objectTranslator.GetDelegate<Action<DamageProcessInfo>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveBeforeBeCalculateDamageModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).RemoveBeforeBeCalculateDamageModifier(objectTranslator.GetDelegate<Action<DamageProcessInfo>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveAfterCalculateDamageModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).RemoveAfterCalculateDamageModifier(objectTranslator.GetDelegate<Action<DamageProcessInfo>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveAfterBeCalculateDamageModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).RemoveAfterBeCalculateDamageModifier(objectTranslator.GetDelegate<Action<DamageProcessInfo>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetBeUnitCamp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      BeUnitCamp v;
      objectTranslator.Get<BeUnitCamp>(L, 2, out v);
      csObj.SetBeUnitCamp(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetBeUnitCampNotNormal(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      BeUnitCamp v;
      objectTranslator.Get<BeUnitCamp>(L, 2, out v);
      csObj.SetBeUnitCampNotNormal(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnShowCallBack(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).OnShowCallBack((BeObject) objectTranslator.GetObject(L, 2, typeof (BeObject)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnInit(IntPtr L)
  {
    try
    {
      ((BaseUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnInit();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AfterLoadClip(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AfterLoadClip();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnCreate(IntPtr L)
  {
    try
    {
      ((BaseUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnCreate();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Invalid(IntPtr L)
  {
    try
    {
      bool stackPos = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Invalid();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ModifyState(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ModifyState();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnDestroy(IntPtr L)
  {
    try
    {
      ((BaseUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDestroy();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SnapTargetShot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject o = ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).SnapTargetShot();
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAimSwitchTime(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetAimSwitchTime((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetStateMachine(IntPtr L)
  {
    try
    {
      BeUnit csObj = (BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool forceInstantly = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        csObj.SetStateMachine(name, forceInstantly);
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.SetStateMachine(name);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.BeUnit.SetStateMachine!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetState(IntPtr L)
  {
    try
    {
      string state = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetState();
      XLua.LuaDLL.Lua.lua_pushstring(L, state);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsActiveState(IntPtr L)
  {
    try
    {
      bool stackPos = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsActiveState(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InvokeOnBeforeAddBuffModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).InvokeOnBeforeAddBuffModifier((BuffUnit) objectTranslator.GetObject(L, 2, typeof (BuffUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InvokeOnBeforeCreateEntityModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).InvokeOnBeforeCreateEntityModifier((EntityMetaInfo) objectTranslator.GetObject(L, 2, typeof (EntityMetaInfo)), (EntityComposer) objectTranslator.GetObject(L, 3, typeof (EntityComposer)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InvokeOnBeforeCalculateDamageModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).InvokeOnBeforeCalculateDamageModifier((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InvokeOnBeforeBeCalculateDamageModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).InvokeOnBeforeBeCalculateDamageModifier((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InvokeOnAfterCalculateDamageModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).InvokeOnAfterCalculateDamageModifier((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InvokeOnAfterBeCalculateDamageModifier(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).InvokeOnAfterBeCalculateDamageModifier((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InternalSetVisible(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InternalSetVisible(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDestroyTimer(IntPtr L)
  {
    try
    {
      float destroyTimer = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetDestroyTimer();
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) destroyTimer);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddLuaDirty(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      LuaDirty val;
      objectTranslator.Get(L, 2, out val);
      csObj.AddLuaDirty(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CanAutoFire(IntPtr L)
  {
    try
    {
      bool stackPos = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanAutoFire();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CanBeAutoFire(IntPtr L)
  {
    try
    {
      bool stackPos = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanBeAutoFire();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetThreatSwitch(IntPtr L)
  {
    try
    {
      float threatSwitch = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetThreatSwitch();
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) threatSwitch);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIgnoreAnimatorTimeScale(IntPtr L)
  {
    try
    {
      bool animatorTimeScale = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIgnoreAnimatorTimeScale();
      XLua.LuaDLL.Lua.lua_pushboolean(L, animatorTimeScale);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BeHit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).BeHit((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PerformanceHitAttachPoint(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).PerformanceHitAttachPoint((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CheckCamp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<EntityUnit>(L, 2) && objectTranslator.Assignable<BeUnitCampRelation>(L, 3))
      {
        EntityUnit originalEntity = (EntityUnit) objectTranslator.GetObject(L, 2, typeof (EntityUnit));
        BeUnitCampRelation v;
        objectTranslator.Get<BeUnitCampRelation>(L, 3, out v);
        bool stackPos = csObj.CheckCamp(originalEntity, v);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<BeUnit>(L, 2))
        {
          if (objectTranslator.Assignable<BeUnitCampRelation>(L, 3))
          {
            BeUnit originalCreator = (BeUnit) objectTranslator.GetObject(L, 2, typeof (BeUnit));
            BeUnitCampRelation v;
            objectTranslator.Get<BeUnitCampRelation>(L, 3, out v);
            bool stackPos = csObj.CheckCamp(originalCreator, v);
            XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.BeUnit.CheckCamp!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Resurrect(IntPtr L)
  {
    try
    {
      bool stackPos = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Resurrect();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetDemiDead(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetDemiDead();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetDead(IntPtr L)
  {
    try
    {
      BeUnit csObj = (BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool needDemiDead = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        csObj.SetDead(needDemiDead);
        return 0;
      }
      if (num == 1)
      {
        csObj.SetDead();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.BeUnit.SetDead!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DeadProgress(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DeadProgress();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TryGetShieldMaterialType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MaterialType materialType;
      bool shieldMaterialType = ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).TryGetShieldMaterialType(out materialType);
      XLua.LuaDLL.Lua.lua_pushboolean(L, shieldMaterialType);
      objectTranslator.PushTPSDataMaterialType(L, materialType);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchUpdateLuaEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<LuaDirty>(L, 2) && objectTranslator.Assignable<BuffDataUtil>(L, 3))
      {
        LuaDirty val;
        objectTranslator.Get(L, 2, out val);
        BuffDataUtil buffDataUtil = (BuffDataUtil) objectTranslator.GetObject(L, 3, typeof (BuffDataUtil));
        csObj.DispatchUpdateLuaEvent(val, buffDataUtil);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<LuaDirty>(L, 2))
        {
          LuaDirty val;
          objectTranslator.Get(L, 2, out val);
          csObj.DispatchUpdateLuaEvent(val);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.BeUnit.DispatchUpdateLuaEvent!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchDeadLuaEvent(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DispatchDeadLuaEvent();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchInitialLuaEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).DispatchInitialLuaEvent((BattleUtilInitialData) objectTranslator.GetObject(L, 2, typeof (BattleUtilInitialData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLuaTargetEnum(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LuaBattleTargetEnum luaTargetEnum = ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).GetLuaTargetEnum();
      objectTranslator.PushTPSLuaLuaBattleTargetEnum(L, luaTargetEnum);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddStateFlagByStateType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      StateType val;
      objectTranslator.Get(L, 2, out val);
      csObj.AddStateFlagByStateType(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveStateFlagByStateType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      StateType val;
      objectTranslator.Get(L, 2, out val);
      csObj.RemoveStateFlagByStateType(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BuffModifyState(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BuffModifyState();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddTag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      BuffTag val;
      objectTranslator.Get(L, 2, out val);
      csObj.AddTag(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasTag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      BuffTag val;
      objectTranslator.Get(L, 2, out val);
      bool stackPos = csObj.HasTag(val);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveTag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      BuffTag val;
      objectTranslator.Get(L, 2, out val);
      csObj.RemoveTag(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InitAttr(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InitAttr();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAllSkillID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HashSet<int> allSkillId = ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).GetAllSkillID();
      objectTranslator.Push(L, (object) allSkillId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CheckSkillID(IntPtr L)
  {
    try
    {
      bool stackPos = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckSkillID(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CheckFrameID(IntPtr L)
  {
    try
    {
      bool stackPos = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckFrameID(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Update(IntPtr L)
  {
    try
    {
      ((BaseUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LateUpdate(IntPtr L)
  {
    try
    {
      ((BaseUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateUpdate((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BlockAttr(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      AttributeType val1;
      objectTranslator.Get(L, 2, out val1);
      AttributeStateType val2;
      objectTranslator.Get(L, 3, out val2);
      int num = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
      csObj.BlockAttr(val1, val2, num);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveBlockAttr(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      AttributeType val1;
      objectTranslator.Get(L, 2, out val1);
      AttributeStateType val2;
      objectTranslator.Get(L, 3, out val2);
      csObj.RemoveBlockAttr(val1, val2);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAttrValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<AttributeType>(L, 2) && objectTranslator.Assignable<AttributeStateType>(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        AttributeType val1;
        objectTranslator.Get(L, 2, out val1);
        AttributeStateType val2;
        objectTranslator.Get(L, 3, out val2);
        bool ignoreBlock = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        float attrValue = csObj.GetAttrValue(val1, val2, ignoreBlock);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) attrValue);
        return 1;
      }
      if (num == 3 && objectTranslator.Assignable<AttributeType>(L, 2) && objectTranslator.Assignable<AttributeStateType>(L, 3))
      {
        AttributeType val3;
        objectTranslator.Get(L, 2, out val3);
        AttributeStateType val4;
        objectTranslator.Get(L, 3, out val4);
        float attrValue = csObj.GetAttrValue(val3, val4, false);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) attrValue);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<AttributeType>(L, 2))
        {
          AttributeType val;
          objectTranslator.Get(L, 2, out val);
          float attrValue = csObj.GetAttrValue(val, AttributeStateType.Final, false);
          XLua.LuaDLL.Lua.lua_pushnumber(L, (double) attrValue);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.BeUnit.GetAttrValue!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRawValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      AttributeType val;
      objectTranslator.Get(L, 2, out val);
      float rawValue = csObj.GetRawValue(val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) rawValue);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddAttrValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      AttributeType val;
      objectTranslator.Get(L, 2, out val);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      csObj.AddAttrValue(val, num);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAttrValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      AttributeType val;
      objectTranslator.Get(L, 2, out val);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      csObj.SetAttrValue(val, num);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAttrBaseValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      AttributeType val;
      objectTranslator.Get(L, 2, out val);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      csObj.SetAttrBaseValue(val, num);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MultAttrValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      AttributeType val;
      objectTranslator.Get(L, 2, out val);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      csObj.MultAttrValue(val, num);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MultMultAttrValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      AttributeType val;
      objectTranslator.Get(L, 2, out val);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      csObj.MultMultAttrValue(val, num);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RestoreDefaultValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      AttributeType val;
      objectTranslator.Get(L, 2, out val);
      csObj.RestoreDefaultValue(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BuffMultValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      AttributeType val;
      objectTranslator.Get(L, 2, out val);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      bool isRemoveBuff = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
      csObj.BuffMultValue(val, num, isRemoveBuff);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BuffMultAddValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      AttributeType val;
      objectTranslator.Get(L, 2, out val);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      bool isRemoveBuff = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
      csObj.BuffMultAddValue(val, num, isRemoveBuff);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BuffMultMultValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      AttributeType val;
      objectTranslator.Get(L, 2, out val);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      bool isRemoveBuff = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
      csObj.BuffMultMultValue(val, num, isRemoveBuff);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BeginRootMotion(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      SkillRootMotion v;
      objectTranslator.Get<SkillRootMotion>(L, 2, out v);
      csObj.BeginRootMotion(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetRootMotion(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      SkillRootMotion v;
      objectTranslator.Get<SkillRootMotion>(L, 2, out v);
      csObj.ResetRootMotion(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EndRootMotion(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      SkillRootMotion v;
      objectTranslator.Get<SkillRootMotion>(L, 2, out v);
      csObj.EndRootMotion(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Move(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      SkillRootMotion v;
      objectTranslator.Get<SkillRootMotion>(L, 2, out v);
      csObj.Move(ref v);
      objectTranslator.Push(L, (object) v);
      objectTranslator.Update(L, 2, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CheckCollision(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      SkillRootMotion v;
      objectTranslator.Get<SkillRootMotion>(L, 2, out v);
      bool stackPos = csObj.CheckCollision(v);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSkillCoolDown(IntPtr L)
  {
    try
    {
      float skillCoolDown = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetSkillCoolDown(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) skillCoolDown);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSkillRange(IntPtr L)
  {
    try
    {
      float skillRange = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetSkillRange(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) skillRange);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSkillCoolDownByID(IntPtr L)
  {
    try
    {
      float skillCoolDownById = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetSkillCoolDownByID(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) skillCoolDownById);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetWeaponSkillExcelID(IntPtr L)
  {
    try
    {
      int weaponSkillExcelId = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetWeaponSkillExcelID();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, weaponSkillExcelId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSkillUnit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SkillUnitBase skillUnit = ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).GetSkillUnit(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.Push(L, (object) skillUnit);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAllSkillAttr(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, ISkillAttr> allSkillAttr = ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).GetAllSkillAttr();
      objectTranslator.Push(L, (object) allSkillAttr);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddSkillAttr(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AddSkillAttr(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddFireAttr(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AddFireAttr(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasSkillGraph(IntPtr L)
  {
    try
    {
      bool stackPos = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HasSkillGraph(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddSkillGraph(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AddSkillGraph(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRunSpd(IntPtr L)
  {
    try
    {
      float runSpd = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetRunSpd(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) runSpd);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasSkill(IntPtr L)
  {
    try
    {
      bool stackPos = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HasSkill(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSkillAttrsArray(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool skillAttrsArray = ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).GetSkillAttrsArray(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), (SkillAttr.AttrType[]) objectTranslator.GetObject(L, 3, typeof (SkillAttr.AttrType[])), (float[]) objectTranslator.GetObject(L, 4, typeof (float[])));
      XLua.LuaDLL.Lua.lua_pushboolean(L, skillAttrsArray);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSkillAttr(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      int skillID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      SkillAttr.AttrType v;
      objectTranslator.Get<SkillAttr.AttrType>(L, 3, out v);
      float skillAttr = csObj.GetSkillAttr(skillID, v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) skillAttr);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSkillAttrBase(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      int skillID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      SkillAttr.AttrType v;
      objectTranslator.Get<SkillAttr.AttrType>(L, 3, out v);
      float skillAttrBase = csObj.GetSkillAttrBase(skillID, v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) skillAttrBase);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSkillBaseAttr(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      int skillID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      SkillAttr.AttrType v;
      objectTranslator.Get<SkillAttr.AttrType>(L, 3, out v);
      float skillBaseAttr = csObj.GetSkillBaseAttr(skillID, v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) skillBaseAttr);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddSkillAttrValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      int skillID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      SkillAttr.AttrType v;
      objectTranslator.Get<SkillAttr.AttrType>(L, 3, out v);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      csObj.AddSkillAttrValue(skillID, v, num);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSkillAttrValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      int skillID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      SkillAttr.AttrType v;
      objectTranslator.Get<SkillAttr.AttrType>(L, 3, out v);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      csObj.SetSkillAttrValue(skillID, v, num);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BuffAddSkillAttrValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      int skillID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      SkillAttr.AttrType v;
      objectTranslator.Get<SkillAttr.AttrType>(L, 3, out v);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      csObj.BuffAddSkillAttrValue(skillID, v, num);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BuffMultSkillAttrValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      int skillID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      SkillAttr.AttrType v;
      objectTranslator.Get<SkillAttr.AttrType>(L, 3, out v);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      csObj.BuffMultSkillAttrValue(skillID, v, num);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SelfRelease(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SelfRelease();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddSkillBuff(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).AddSkillBuff((int[]) objectTranslator.GetObject(L, 2, typeof (int[])));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveSkillBuff(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).RemoveSkillBuff((int[]) objectTranslator.GetObject(L, 2, typeof (int[])));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsCharacterCamp(IntPtr L)
  {
    try
    {
      bool stackPos = ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsCharacterCamp();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UISkillUpdateCoolDown(IntPtr L)
  {
    try
    {
      BeUnit csObj = (BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
      int skillID = num1;
      int curCd = num2;
      int maxCd = num3;
      csObj.UISkillUpdateCoolDown(skillID, curCd, maxCd);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ComMult(IntPtr L)
  {
    try
    {
      BeUnit csObj = (BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ComMult);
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
      BeUnit csObj = (BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SkillMult);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_beObject(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.beObject);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SuccessCallBack(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SuccessCallBack);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SuccessLoadObjectCallBack(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SuccessLoadObjectCallBack);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LastDamageInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.LastDamageInfo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CanBeHurt(IntPtr L)
  {
    try
    {
      BeUnit csObj = (BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.CanBeHurt);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Camp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataCampType(L, csObj.Camp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BeUnitCamp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BeUnitCamp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_threatType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataThreatType(L, csObj.threatType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EntityReleased(IntPtr L)
  {
    try
    {
      BeUnit csObj = (BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.EntityReleased);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EffectVisible(IntPtr L)
  {
    try
    {
      BeUnit csObj = (BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.EffectVisible);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TimeScale(IntPtr L)
  {
    try
    {
      BeUnit csObj = (BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.TimeScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillFlagGroup(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SkillFlagGroup);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.LFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BTagFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BTagFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SystemFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SystemFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ServerMarkDead(IntPtr L)
  {
    try
    {
      BeUnit csObj = (BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.ServerMarkDead);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ServerMarkDemiDead(IntPtr L)
  {
    try
    {
      BeUnit csObj = (BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.ServerMarkDemiDead);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsDead(IntPtr L)
  {
    try
    {
      BeUnit csObj = (BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsDead);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsDemiDead(IntPtr L)
  {
    try
    {
      BeUnit csObj = (BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsDemiDead);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IgnoreAnimatorTimeScale(IntPtr L)
  {
    try
    {
      BeUnit csObj = (BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IgnoreAnimatorTimeScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ImmuneFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ImmuneFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BuffTagDic(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BuffTagDic);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ImmuneTagDic(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ImmuneTagDic);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Attr(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushAny(L, (object) csObj.Attr);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ComMult(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ComMult = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SkillMult(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SkillMult = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_beObject(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).beObject = (BeObject) objectTranslator.GetObject(L, 2, typeof (BeObject));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SuccessCallBack(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).SuccessCallBack = objectTranslator.GetDelegate<CreateBeObjectSuccessCallback>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SuccessLoadObjectCallBack(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).SuccessLoadObjectCallBack = objectTranslator.GetDelegate<CreateBeObjectSuccessCallback>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CanBeHurt(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanBeHurt = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SkillFlagGroup(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).SkillFlagGroup = (HashSet<ISkillFlag>) objectTranslator.GetObject(L, 2, typeof (HashSet<ISkillFlag>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      PerformFlag v;
      objectTranslator.Get<PerformFlag>(L, 2, out v);
      csObj.PFlag = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      StateFlag v;
      objectTranslator.Get<StateFlag>(L, 2, out v);
      csObj.LFlag = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_BFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      StateFlag v;
      objectTranslator.Get<StateFlag>(L, 2, out v);
      csObj.BFlag = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_BTagFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).BTagFlag = (Dictionary<StateFlag, int>) objectTranslator.GetObject(L, 2, typeof (Dictionary<StateFlag, int>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SystemFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      StateFlag v;
      objectTranslator.Get<StateFlag>(L, 2, out v);
      csObj.SystemFlag = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ServerMarkDead(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ServerMarkDead = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ServerMarkDemiDead(IntPtr L)
  {
    try
    {
      ((BeUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ServerMarkDemiDead = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ImmuneFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit csObj = (BeUnit) objectTranslator.FastGetCSObj(L, 1);
      InfinityFlags<BuffFlag> v;
      objectTranslator.Get<InfinityFlags<BuffFlag>>(L, 2, out v);
      csObj.ImmuneFlag = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ImmuneTagDic(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BeUnit) objectTranslator.FastGetCSObj(L, 1)).ImmuneTagDic = (Dictionary<BuffTag, int>) objectTranslator.GetObject(L, 2, typeof (Dictionary<BuffTag, int>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
