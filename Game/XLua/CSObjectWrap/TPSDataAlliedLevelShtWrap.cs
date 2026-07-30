// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataAlliedLevelShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataAlliedLevelShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (AlliedLevelSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 51, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataAlliedLevelShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "AlliedID", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_AlliedID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "Camp", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_Camp));
    Utils.RegisterFunc(L, -2, "ThreatType", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_ThreatType));
    Utils.RegisterFunc(L, -2, "DefaultPolarity", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_DefaultPolarity));
    Utils.RegisterFunc(L, -2, "AlliedLevel", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_AlliedLevel));
    Utils.RegisterFunc(L, -2, "InitialElementFlag", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_InitialElementFlag));
    Utils.RegisterFunc(L, -2, "InitialElementDmg", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_InitialElementDmg));
    Utils.RegisterFunc(L, -2, "DroppingAbsorb", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_DroppingAbsorb));
    Utils.RegisterFunc(L, -2, "SkillRDmg", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_SkillRDmg));
    Utils.RegisterFunc(L, -2, "SkillRDuration", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_SkillRDuration));
    Utils.RegisterFunc(L, -2, "SkillRRange", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_SkillRRange));
    Utils.RegisterFunc(L, -2, "MaxHp", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_MaxHp));
    Utils.RegisterFunc(L, -2, "AtkSpd", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_AtkSpd));
    Utils.RegisterFunc(L, -2, "Attack", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_Attack));
    Utils.RegisterFunc(L, -2, "AtkFix", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_AtkFix));
    Utils.RegisterFunc(L, -2, "Armor", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_Armor));
    Utils.RegisterFunc(L, -2, "Crit", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_Crit));
    Utils.RegisterFunc(L, -2, "CritMult", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_CritMult));
    Utils.RegisterFunc(L, -2, "Shrapnel", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_Shrapnel));
    Utils.RegisterFunc(L, -2, "TriggerRate", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_TriggerRate));
    Utils.RegisterFunc(L, -2, "MaxShd", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_MaxShd));
    Utils.RegisterFunc(L, -2, "ShdReg", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_ShdReg));
    Utils.RegisterFunc(L, -2, "ShieldChargingDelay", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_ShieldChargingDelay));
    Utils.RegisterFunc(L, -2, "MoveSpd", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_MoveSpd));
    Utils.RegisterFunc(L, -2, "HpUI", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_HpUI));
    Utils.RegisterFunc(L, -2, "HpUIPrefab", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_HpUIPrefab));
    Utils.RegisterFunc(L, -2, "ResurgenceTime", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_ResurgenceTime));
    Utils.RegisterFunc(L, -2, "DroneRange", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_DroneRange));
    Utils.RegisterFunc(L, -2, "AttackSpd", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_AttackSpd));
    Utils.RegisterFunc(L, -2, "TauntedLevel", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_TauntedLevel));
    Utils.RegisterFunc(L, -2, "ExtraThreat", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_ExtraThreat));
    Utils.RegisterFunc(L, -2, "DmgRange", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_DmgRange));
    Utils.RegisterFunc(L, -2, "DefFix", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_DefFix));
    Utils.RegisterFunc(L, -2, "ExtraDmg", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_ExtraDmg));
    Utils.RegisterFunc(L, -2, "DotDuration", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_DotDuration));
    Utils.RegisterFunc(L, -2, "HpDamageAttackFix", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_HpDamageAttackFix));
    Utils.RegisterFunc(L, -2, "ShieldDamageAttackFix", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_ShieldDamageAttackFix));
    Utils.RegisterFunc(L, -2, "HpDamageDefFix", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_HpDamageDefFix));
    Utils.RegisterFunc(L, -2, "ShieldDamageDefFix", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_ShieldDamageDefFix));
    Utils.RegisterFunc(L, -2, "FleeRange", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_FleeRange));
    Utils.RegisterFunc(L, -2, "Fly", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_Fly));
    Utils.RegisterFunc(L, -2, "GroundHeight", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_GroundHeight));
    Utils.RegisterFunc(L, -2, "Gradient", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_Gradient));
    Utils.RegisterFunc(L, -2, "ProjectileSpd", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_ProjectileSpd));
    Utils.RegisterFunc(L, -2, "BattleSupStartTime", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_BattleSupStartTime));
    Utils.RegisterFunc(L, -2, "BattleSupDuration", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_BattleSupDuration));
    Utils.RegisterFunc(L, -2, "BattleSupCoolDown", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_BattleSupCoolDown));
    Utils.RegisterFunc(L, -2, "SkillPs", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_SkillPs));
    Utils.RegisterFunc(L, -2, "BehaviorID", new lua_CSFunction(TPSDataAlliedLevelShtWrap._g_get_BehaviorID));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataAlliedLevelShtWrap.__CreateInstance), 1, 0, 0);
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
        AlliedLevelSht o = new AlliedLevelSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.AlliedLevelSht constructor!");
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AlliedID);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      AlliedLevelSht csObj = (AlliedLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataThreatType(L, csObj.ThreatType);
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
      AlliedLevelSht csObj = (AlliedLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.DefaultPolarity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AlliedLevel(IntPtr L)
  {
    try
    {
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AlliedLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InitialElementFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AlliedLevelSht csObj = (AlliedLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataElementFlag(L, csObj.InitialElementFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InitialElementDmg(IntPtr L)
  {
    try
    {
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.InitialElementDmg);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DroppingAbsorb);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SkillRRange);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MaxHp);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AtkSpd);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Attack);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AtkFix(IntPtr L)
  {
    try
    {
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AtkFix);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Armor);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CritMult);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Shrapnel(IntPtr L)
  {
    try
    {
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Shrapnel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TriggerRate(IntPtr L)
  {
    try
    {
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.TriggerRate);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MaxShd);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ShieldChargingDelay);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MoveSpd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HpUI(IntPtr L)
  {
    try
    {
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.HpUI);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HpUIPrefab(IntPtr L)
  {
    try
    {
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.HpUIPrefab);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ResurgenceTime(IntPtr L)
  {
    try
    {
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ResurgenceTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DroneRange(IntPtr L)
  {
    try
    {
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DroneRange);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AttackSpd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TauntedLevel(IntPtr L)
  {
    try
    {
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.TauntedLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ExtraThreat(IntPtr L)
  {
    try
    {
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ExtraThreat);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DmgRange(IntPtr L)
  {
    try
    {
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DmgRange);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DefFix);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ExtraDmg);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DotDuration);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ShieldDamageDefFix);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FleeRange);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Fly);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.GroundHeight);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ProjectileSpd);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.BattleSupCoolDown);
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
      AlliedLevelSht csObj = (AlliedLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SkillPs);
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
      AlliedLevelSht csObj = (AlliedLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BehaviorID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
