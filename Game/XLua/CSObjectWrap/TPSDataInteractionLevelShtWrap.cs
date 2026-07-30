// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataInteractionLevelShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataInteractionLevelShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (InteractionLevelSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 6, 59, 0);
    Utils.RegisterFunc(L, -3, "GetInteractTextLanIDLg", new lua_CSFunction(TPSDataInteractionLevelShtWrap._m_GetInteractTextLanIDLg));
    Utils.RegisterFunc(L, -3, "GetNormalInteractiveNameLg", new lua_CSFunction(TPSDataInteractionLevelShtWrap._m_GetNormalInteractiveNameLg));
    Utils.RegisterFunc(L, -3, "GetNPCNameDescLg", new lua_CSFunction(TPSDataInteractionLevelShtWrap._m_GetNPCNameDescLg));
    Utils.RegisterFunc(L, -3, "GetPushpinNameLg", new lua_CSFunction(TPSDataInteractionLevelShtWrap._m_GetPushpinNameLg));
    Utils.RegisterFunc(L, -3, "GetPushpinDescriptionLg", new lua_CSFunction(TPSDataInteractionLevelShtWrap._m_GetPushpinDescriptionLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataInteractionLevelShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "InteractionID", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_InteractionID));
    Utils.RegisterFunc(L, -2, "NAME", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_NAME));
    Utils.RegisterFunc(L, -2, "CustomerName", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_CustomerName));
    Utils.RegisterFunc(L, -2, "Camp", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_Camp));
    Utils.RegisterFunc(L, -2, "IsHitboxModifiedByCamp", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_IsHitboxModifiedByCamp));
    Utils.RegisterFunc(L, -2, "ThreatType", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_ThreatType));
    Utils.RegisterFunc(L, -2, "MaxHp", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_MaxHp));
    Utils.RegisterFunc(L, -2, "HpReg", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_HpReg));
    Utils.RegisterFunc(L, -2, "MoveSpd", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_MoveSpd));
    Utils.RegisterFunc(L, -2, "Attack", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_Attack));
    Utils.RegisterFunc(L, -2, "Armor", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_Armor));
    Utils.RegisterFunc(L, -2, "MaxShd", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_MaxShd));
    Utils.RegisterFunc(L, -2, "ShdReg", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_ShdReg));
    Utils.RegisterFunc(L, -2, "ShdReInterval", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_ShdReInterval));
    Utils.RegisterFunc(L, -2, "HpDamageAttackFix", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_HpDamageAttackFix));
    Utils.RegisterFunc(L, -2, "ShieldDamageAttackFix", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_ShieldDamageAttackFix));
    Utils.RegisterFunc(L, -2, "HpDamageDefFix", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_HpDamageDefFix));
    Utils.RegisterFunc(L, -2, "ShieldDamageDefFix", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_ShieldDamageDefFix));
    Utils.RegisterFunc(L, -2, "DefFix", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_DefFix));
    Utils.RegisterFunc(L, -2, "DmgIncrease", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_DmgIncrease));
    Utils.RegisterFunc(L, -2, "EnmMaterial", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_EnmMaterial));
    Utils.RegisterFunc(L, -2, "DmgRange", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_DmgRange));
    Utils.RegisterFunc(L, -2, "BeThreatedRange", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_BeThreatedRange));
    Utils.RegisterFunc(L, -2, "HasLevelFixHp", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_HasLevelFixHp));
    Utils.RegisterFunc(L, -2, "HasLevelFixAttack", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_HasLevelFixAttack));
    Utils.RegisterFunc(L, -2, "HasLevelFixShd", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_HasLevelFixShd));
    Utils.RegisterFunc(L, -2, "IsAutoAttackable", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_IsAutoAttackable));
    Utils.RegisterFunc(L, -2, "SkillPs", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_SkillPs));
    Utils.RegisterFunc(L, -2, "LinkEntity", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_LinkEntity));
    Utils.RegisterFunc(L, -2, "IsLinkEntityInjurious", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_IsLinkEntityInjurious));
    Utils.RegisterFunc(L, -2, "IsLoot", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_IsLoot));
    Utils.RegisterFunc(L, -2, "DropEntityAmount", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_DropEntityAmount));
    Utils.RegisterFunc(L, -2, "DropEntityAmountRate", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_DropEntityAmountRate));
    Utils.RegisterFunc(L, -2, "DropEntityPool", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_DropEntityPool));
    Utils.RegisterFunc(L, -2, "DropEntityPoolRate", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_DropEntityPoolRate));
    Utils.RegisterFunc(L, -2, "DropItemPool", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_DropItemPool));
    Utils.RegisterFunc(L, -2, "DropRate", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_DropRate));
    Utils.RegisterFunc(L, -2, "DropAmount", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_DropAmount));
    Utils.RegisterFunc(L, -2, "InteractTime", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_InteractTime));
    Utils.RegisterFunc(L, -2, "InteractTextLanID", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_InteractTextLanID));
    Utils.RegisterFunc(L, -2, "InteractIconResID", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_InteractIconResID));
    Utils.RegisterFunc(L, -2, "HasNormalInteractiveName", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_HasNormalInteractiveName));
    Utils.RegisterFunc(L, -2, "NormalInteractiveName", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_NormalInteractiveName));
    Utils.RegisterFunc(L, -2, "NPCNameDesc", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_NPCNameDesc));
    Utils.RegisterFunc(L, -2, "NormalInteractiveIcon", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_NormalInteractiveIcon));
    Utils.RegisterFunc(L, -2, "NPCAvatarResID", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_NPCAvatarResID));
    Utils.RegisterFunc(L, -2, "Projecting", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_Projecting));
    Utils.RegisterFunc(L, -2, "IsRequiredBehaviour", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_IsRequiredBehaviour));
    Utils.RegisterFunc(L, -2, "BehaviorID", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_BehaviorID));
    Utils.RegisterFunc(L, -2, "BHConfigID", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_BHConfigID));
    Utils.RegisterFunc(L, -2, "LinkGuildRoom", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_LinkGuildRoom));
    Utils.RegisterFunc(L, -2, "IsFlightEnabled", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_IsFlightEnabled));
    Utils.RegisterFunc(L, -2, "PushpinName", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_PushpinName));
    Utils.RegisterFunc(L, -2, "PushpinDescription", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_PushpinDescription));
    Utils.RegisterFunc(L, -2, "PushpinType", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_PushpinType));
    Utils.RegisterFunc(L, -2, "DotDuration", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_DotDuration));
    Utils.RegisterFunc(L, -2, "ShowInLevelUI", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_ShowInLevelUI));
    Utils.RegisterFunc(L, -2, "LinkEvent", new lua_CSFunction(TPSDataInteractionLevelShtWrap._g_get_LinkEvent));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataInteractionLevelShtWrap.__CreateInstance), 1, 0, 0);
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
        InteractionLevelSht o = new InteractionLevelSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.InteractionLevelSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetInteractTextLanIDLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string interactTextLanIdLg = ((InteractionLevelSht) objectTranslator.FastGetCSObj(L, 1)).GetInteractTextLanIDLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, interactTextLanIdLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetNormalInteractiveNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string interactiveNameLg = ((InteractionLevelSht) objectTranslator.FastGetCSObj(L, 1)).GetNormalInteractiveNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, interactiveNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetNPCNameDescLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string npcNameDescLg = ((InteractionLevelSht) objectTranslator.FastGetCSObj(L, 1)).GetNPCNameDescLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, npcNameDescLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPushpinNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string pushpinNameLg = ((InteractionLevelSht) objectTranslator.FastGetCSObj(L, 1)).GetPushpinNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, pushpinNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPushpinDescriptionLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string pushpinDescriptionLg = ((InteractionLevelSht) objectTranslator.FastGetCSObj(L, 1)).GetPushpinDescriptionLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, pushpinDescriptionLg);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InteractionID(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.InteractionID);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NAME);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CustomerName(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.CustomerName);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Camp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsHitboxModifiedByCamp(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.IsHitboxModifiedByCamp);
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
      InteractionLevelSht csObj = (InteractionLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataThreatType(L, csObj.ThreatType);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MaxHp);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.HpReg);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MoveSpd);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Attack);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Armor);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ShdReInterval);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ShieldDamageDefFix);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DmgIncrease);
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
      InteractionLevelSht csObj = (InteractionLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataMaterialType(L, csObj.EnmMaterial);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DmgRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BeThreatedRange(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BeThreatedRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HasLevelFixHp(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.HasLevelFixHp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HasLevelFixAttack(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.HasLevelFixAttack);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HasLevelFixShd(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.HasLevelFixShd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsAutoAttackable(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsAutoAttackable);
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
      InteractionLevelSht csObj = (InteractionLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SkillPs);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkEntity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InteractionLevelSht csObj = (InteractionLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.LinkEntity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsLinkEntityInjurious(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsLinkEntityInjurious);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsLoot(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsLoot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DropEntityAmount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InteractionLevelSht csObj = (InteractionLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.DropEntityAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DropEntityAmountRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InteractionLevelSht csObj = (InteractionLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.DropEntityAmountRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DropEntityPool(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InteractionLevelSht csObj = (InteractionLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.DropEntityPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DropEntityPoolRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InteractionLevelSht csObj = (InteractionLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.DropEntityPoolRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DropItemPool(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DropItemPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DropRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InteractionLevelSht csObj = (InteractionLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.DropRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DropAmount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InteractionLevelSht csObj = (InteractionLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.DropAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InteractTime(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.InteractTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InteractTextLanID(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.InteractTextLanID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InteractIconResID(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.InteractIconResID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HasNormalInteractiveName(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.HasNormalInteractiveName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NormalInteractiveName(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NormalInteractiveName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NPCNameDesc(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NPCNameDesc);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NormalInteractiveIcon(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.NormalInteractiveIcon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NPCAvatarResID(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.NPCAvatarResID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Projecting(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Projecting);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsRequiredBehaviour(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.IsRequiredBehaviour);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BHConfigID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkGuildRoom(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkGuildRoom);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsFlightEnabled(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsFlightEnabled);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PushpinName(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.PushpinName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PushpinDescription(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.PushpinDescription);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PushpinType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InteractionLevelSht csObj = (InteractionLevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataPushpinType(L, csObj.PushpinType);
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
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DotDuration);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowInLevelUI(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.ShowInLevelUI);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkEvent(IntPtr L)
  {
    try
    {
      InteractionLevelSht csObj = (InteractionLevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkEvent);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
