// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataEnemyLevelShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataEnemyLevelShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (EnemyLevelSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 84, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataEnemyLevelShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "EnemyID", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_EnemyID));
    Utils.RegisterFunc(L, -2, "FormalName", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_FormalName));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "EnmType", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_EnmType));
    Utils.RegisterFunc(L, -2, "FactionType", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_FactionType));
    Utils.RegisterFunc(L, -2, "TokenType", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_TokenType));
    Utils.RegisterFunc(L, -2, "EnmMaterial", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_EnmMaterial));
    Utils.RegisterFunc(L, -2, "Camp", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_Camp));
    Utils.RegisterFunc(L, -2, "ThreatType", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ThreatType));
    Utils.RegisterFunc(L, -2, "BaseLevel", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_BaseLevel));
    Utils.RegisterFunc(L, -2, "DropExp", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_DropExp));
    Utils.RegisterFunc(L, -2, "BaseHp", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_BaseHp));
    Utils.RegisterFunc(L, -2, "BaseShield", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_BaseShield));
    Utils.RegisterFunc(L, -2, "BaseAttack", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_BaseAttack));
    Utils.RegisterFunc(L, -2, "BaseArmor", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_BaseArmor));
    Utils.RegisterFunc(L, -2, "DmgIncrease", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_DmgIncrease));
    Utils.RegisterFunc(L, -2, "DotDuration", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_DotDuration));
    Utils.RegisterFunc(L, -2, "DefFix", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_DefFix));
    Utils.RegisterFunc(L, -2, "Precision", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_Precision));
    Utils.RegisterFunc(L, -2, "Toughness", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_Toughness));
    Utils.RegisterFunc(L, -2, "HpDamageAttackFix", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_HpDamageAttackFix));
    Utils.RegisterFunc(L, -2, "ShieldDamageAttackFix", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ShieldDamageAttackFix));
    Utils.RegisterFunc(L, -2, "HpDamageDefFix", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_HpDamageDefFix));
    Utils.RegisterFunc(L, -2, "ShieldDamageDefFix", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ShieldDamageDefFix));
    Utils.RegisterFunc(L, -2, "CritFix", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_CritFix));
    Utils.RegisterFunc(L, -2, "CritMultFix", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_CritMultFix));
    Utils.RegisterFunc(L, -2, "BonusRate", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_BonusRate));
    Utils.RegisterFunc(L, -2, "HpReg", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_HpReg));
    Utils.RegisterFunc(L, -2, "ShdType", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ShdType));
    Utils.RegisterFunc(L, -2, "ShdMaterial", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ShdMaterial));
    Utils.RegisterFunc(L, -2, "ShdReg", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ShdReg));
    Utils.RegisterFunc(L, -2, "ShdReInterval", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ShdReInterval));
    Utils.RegisterFunc(L, -2, "AttackSpd", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_AttackSpd));
    Utils.RegisterFunc(L, -2, "Seek", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_Seek));
    Utils.RegisterFunc(L, -2, "IdealRange", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_IdealRange));
    Utils.RegisterFunc(L, -2, "MoveSection", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_MoveSection));
    Utils.RegisterFunc(L, -2, "SkillEnergy", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_SkillEnergy));
    Utils.RegisterFunc(L, -2, "Gold", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_Gold));
    Utils.RegisterFunc(L, -2, "Exp", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_Exp));
    Utils.RegisterFunc(L, -2, "FalterClock", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_FalterClock));
    Utils.RegisterFunc(L, -2, "MaxFalter", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_MaxFalter));
    Utils.RegisterFunc(L, -2, "FalterTime", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_FalterTime));
    Utils.RegisterFunc(L, -2, "FalterCD", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_FalterCD));
    Utils.RegisterFunc(L, -2, "ExtraDmg", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ExtraDmg));
    Utils.RegisterFunc(L, -2, "FleeRange", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_FleeRange));
    Utils.RegisterFunc(L, -2, "GroundHeight", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_GroundHeight));
    Utils.RegisterFunc(L, -2, "Jump", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_Jump));
    Utils.RegisterFunc(L, -2, "JumpHeight", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_JumpHeight));
    Utils.RegisterFunc(L, -2, "Gradient", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_Gradient));
    Utils.RegisterFunc(L, -2, "ProjectileSpd", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ProjectileSpd));
    Utils.RegisterFunc(L, -2, "SkillPs", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_SkillPs));
    Utils.RegisterFunc(L, -2, "Size", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_Size));
    Utils.RegisterFunc(L, -2, "Fly", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_Fly));
    Utils.RegisterFunc(L, -2, "BehaviorID", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_BehaviorID));
    Utils.RegisterFunc(L, -2, "BHConfigID", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_BHConfigID));
    Utils.RegisterFunc(L, -2, "BaseThreat", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_BaseThreat));
    Utils.RegisterFunc(L, -2, "Threat", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_Threat));
    Utils.RegisterFunc(L, -2, "MoveSpd", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_MoveSpd));
    Utils.RegisterFunc(L, -2, "PatrolRange", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_PatrolRange));
    Utils.RegisterFunc(L, -2, "BHSpd", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_BHSpd));
    Utils.RegisterFunc(L, -2, "Range", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_Range));
    Utils.RegisterFunc(L, -2, "ThreatRange", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ThreatRange));
    Utils.RegisterFunc(L, -2, "Volume", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_Volume));
    Utils.RegisterFunc(L, -2, "HPUI", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_HPUI));
    Utils.RegisterFunc(L, -2, "EpicHPType", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_EpicHPType));
    Utils.RegisterFunc(L, -2, "MiniMapIcon", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_MiniMapIcon));
    Utils.RegisterFunc(L, -2, "EnergyDropRate", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_EnergyDropRate));
    Utils.RegisterFunc(L, -2, "EnergyDropAmount", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_EnergyDropAmount));
    Utils.RegisterFunc(L, -2, "HealthDropRate", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_HealthDropRate));
    Utils.RegisterFunc(L, -2, "HealthDropAmount", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_HealthDropAmount));
    Utils.RegisterFunc(L, -2, "ConsumableDropRate", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ConsumableDropRate));
    Utils.RegisterFunc(L, -2, "ConsumableExecuteRate", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ConsumableExecuteRate));
    Utils.RegisterFunc(L, -2, "ConsumableDropPool", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ConsumableDropPool));
    Utils.RegisterFunc(L, -2, "ConsumableDropAmount", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ConsumableDropAmount));
    Utils.RegisterFunc(L, -2, "FuelAmount", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_FuelAmount));
    Utils.RegisterFunc(L, -2, "ModDropAmount", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ModDropAmount));
    Utils.RegisterFunc(L, -2, "ModDropRate", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_ModDropRate));
    Utils.RegisterFunc(L, -2, "DropRelicRate", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_DropRelicRate));
    Utils.RegisterFunc(L, -2, "EliteRate", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_EliteRate));
    Utils.RegisterFunc(L, -2, "EnemyGetGold", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_EnemyGetGold));
    Utils.RegisterFunc(L, -2, "Cost", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_Cost));
    Utils.RegisterFunc(L, -2, "IsSummoned", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_IsSummoned));
    Utils.RegisterFunc(L, -2, "EntityMiniMapIconType", new lua_CSFunction(TPSDataEnemyLevelShtWrap._g_get_EntityMiniMapIconType));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataEnemyLevelShtWrap.__CreateInstance), 1, 0, 0);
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
        EnemyLevelSht o = new EnemyLevelSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.EnemyLevelSht constructor!");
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
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnemyID(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EnemyID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FormalName(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.FormalName);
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
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnmType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataEnmType(L, csObj.EnmType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FactionType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataFactionType(L, csObj.FactionType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TokenType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataTokenType(L, csObj.TokenType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnmMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataMaterialType(L, csObj.EnmMaterial);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Camp(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Camp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ThreatType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataThreatType(L, csObj.ThreatType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BaseLevel(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BaseLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DropExp(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DropExp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BaseHp(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BaseHp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BaseShield(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BaseShield);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BaseAttack(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BaseAttack);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BaseArmor(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BaseArmor);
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
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DmgIncrease);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DotDuration(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DotDuration);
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
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DefFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Precision(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Precision);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Toughness(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Toughness);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HpDamageAttackFix(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HpDamageAttackFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShieldDamageAttackFix(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ShieldDamageAttackFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HpDamageDefFix(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HpDamageDefFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShieldDamageDefFix(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ShieldDamageDefFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CritFix(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CritFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CritMultFix(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CritMultFix);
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
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.BonusRate);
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
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.HpReg);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShdType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataShdType(L, csObj.ShdType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShdMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataMaterialType(L, csObj.ShdMaterial);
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
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ShdReg);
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
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ShdReInterval);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttackSpd(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AttackSpd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Seek(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Seek);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IdealRange(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.IdealRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MoveSection(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MoveSection);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillEnergy(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SkillEnergy);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Gold(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Gold);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Exp(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Exp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FalterClock(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.FalterClock);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxFalter(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MaxFalter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FalterTime(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.FalterTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FalterCD(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.FalterCD);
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
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ExtraDmg);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FleeRange(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FleeRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GroundHeight(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.GroundHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Jump(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Jump);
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
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.JumpHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Gradient(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Gradient);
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
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ProjectileSpd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillPs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SkillPs);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Size(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Size);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Fly(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Fly);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BehaviorID(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BehaviorID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BHConfigID(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BHConfigID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BaseThreat(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BaseThreat);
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
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Threat);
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
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MoveSpd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PatrolRange(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.PatrolRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BHSpd(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BHSpd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Range(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Range);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ThreatRange(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ThreatRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Volume(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Volume);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HPUI(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.HPUI);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EpicHPType(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EpicHPType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MiniMapIcon(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MiniMapIcon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnergyDropRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EnergyDropRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnergyDropAmount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EnergyDropAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HealthDropRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.HealthDropRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HealthDropAmount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.HealthDropAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ConsumableDropRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ConsumableDropRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ConsumableExecuteRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ConsumableExecuteRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ConsumableDropPool(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ConsumableDropPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ConsumableDropAmount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ConsumableDropAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FuelAmount(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.FuelAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModDropAmount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModDropAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModDropRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModDropRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DropRelicRate(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DropRelicRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EliteRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EliteRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnemyGetGold(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyLevelSht csObj = (EnemyLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataEnemyGetGold(L, csObj.EnemyGetGold);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Cost(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Cost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsSummoned(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.IsSummoned);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EntityMiniMapIconType(IntPtr L)
  {
    try
    {
      EnemyLevelSht csObj = (EnemyLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EntityMiniMapIconType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
