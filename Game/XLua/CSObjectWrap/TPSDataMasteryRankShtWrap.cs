// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataMasteryRankShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataMasteryRankShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (MasteryRankSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 3, 36, 0);
    Utils.RegisterFunc(L, -3, "GetShowNameLg", new lua_CSFunction(TPSDataMasteryRankShtWrap._m_GetShowNameLg));
    Utils.RegisterFunc(L, -3, "GetDescribeLg", new lua_CSFunction(TPSDataMasteryRankShtWrap._m_GetDescribeLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataMasteryRankShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "MasteryRank", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_MasteryRank));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "Mastery", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_Mastery));
    Utils.RegisterFunc(L, -2, "TotalMastery", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_TotalMastery));
    Utils.RegisterFunc(L, -2, "Examination", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_Examination));
    Utils.RegisterFunc(L, -2, "ExamBG", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_ExamBG));
    Utils.RegisterFunc(L, -2, "UnlockQuest", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_UnlockQuest));
    Utils.RegisterFunc(L, -2, "UnlockServant", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_UnlockServant));
    Utils.RegisterFunc(L, -2, "UnlockMecha", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_UnlockMecha));
    Utils.RegisterFunc(L, -2, "UnlockTower", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_UnlockTower));
    Utils.RegisterFunc(L, -2, "UnlockEquip", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_UnlockEquip));
    Utils.RegisterFunc(L, -2, "UnlockWeapon", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_UnlockWeapon));
    Utils.RegisterFunc(L, -2, "MiniElectricity", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_MiniElectricity));
    Utils.RegisterFunc(L, -2, "WeaponSlotNum", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_WeaponSlotNum));
    Utils.RegisterFunc(L, -2, "MechaSlotNum", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_MechaSlotNum));
    Utils.RegisterFunc(L, -2, "ServantSlotNum", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_ServantSlotNum));
    Utils.RegisterFunc(L, -2, "FrameSlotNum", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_FrameSlotNum));
    Utils.RegisterFunc(L, -2, "TowerSlotNum", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_TowerSlotNum));
    Utils.RegisterFunc(L, -2, "SquadTowerSlot", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_SquadTowerSlot));
    Utils.RegisterFunc(L, -2, "RivenModSlotNum", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_RivenModSlotNum));
    Utils.RegisterFunc(L, -2, "RivenModSlotLimit", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_RivenModSlotLimit));
    Utils.RegisterFunc(L, -2, "PetSlotNum", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_PetSlotNum));
    Utils.RegisterFunc(L, -2, "PetSliceSlotNum", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_PetSliceSlotNum));
    Utils.RegisterFunc(L, -2, "FurnitureSlotNum", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_FurnitureSlotNum));
    Utils.RegisterFunc(L, -2, "MaxModLv", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_MaxModLv));
    Utils.RegisterFunc(L, -2, "OrderDealNum", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_OrderDealNum));
    Utils.RegisterFunc(L, -2, "AuctionDealNum", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_AuctionDealNum));
    Utils.RegisterFunc(L, -2, "MarketCount", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_MarketCount));
    Utils.RegisterFunc(L, -2, "BGGroup", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_BGGroup));
    Utils.RegisterFunc(L, -2, "CrystalImage", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_CrystalImage));
    Utils.RegisterFunc(L, -2, "MRNumberImage", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_MRNumberImage));
    Utils.RegisterFunc(L, -2, "ShowName", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_ShowName));
    Utils.RegisterFunc(L, -2, "Describe", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_Describe));
    Utils.RegisterFunc(L, -2, "ShowFrontPage", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_ShowFrontPage));
    Utils.RegisterFunc(L, -2, "ShowIcon", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_ShowIcon));
    Utils.RegisterFunc(L, -2, "ExamCD", new lua_CSFunction(TPSDataMasteryRankShtWrap._g_get_ExamCD));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataMasteryRankShtWrap.__CreateInstance), 1, 0, 0);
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
        MasteryRankSht o = new MasteryRankSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.MasteryRankSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showNameLg = ((MasteryRankSht) objectTranslator.FastGetCSObj(L, 1)).GetShowNameLg(objectTranslator.GetParams<string>(L, 2));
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
      string describeLg = ((MasteryRankSht) objectTranslator.FastGetCSObj(L, 1)).GetDescribeLg(objectTranslator.GetParams<string>(L, 2));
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
  private static int _g_get_MasteryRank(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MasteryRank);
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
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Mastery(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Mastery);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TotalMastery(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TotalMastery);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Examination(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Examination);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ExamBG(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ExamBG);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UnlockQuest(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MasteryRankSht csObj = (MasteryRankSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UnlockQuest);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UnlockServant(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MasteryRankSht csObj = (MasteryRankSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UnlockServant);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UnlockMecha(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MasteryRankSht csObj = (MasteryRankSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UnlockMecha);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UnlockTower(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MasteryRankSht csObj = (MasteryRankSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UnlockTower);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UnlockEquip(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MasteryRankSht csObj = (MasteryRankSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UnlockEquip);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UnlockWeapon(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MasteryRankSht csObj = (MasteryRankSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UnlockWeapon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MiniElectricity(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MiniElectricity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponSlotNum(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WeaponSlotNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MechaSlotNum(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MechaSlotNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ServantSlotNum(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ServantSlotNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameSlotNum(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FrameSlotNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TowerSlotNum(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TowerSlotNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SquadTowerSlot(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SquadTowerSlot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RivenModSlotNum(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RivenModSlotNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RivenModSlotLimit(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RivenModSlotLimit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PetSlotNum(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PetSlotNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PetSliceSlotNum(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PetSliceSlotNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FurnitureSlotNum(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FurnitureSlotNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxModLv(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MaxModLv);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OrderDealNum(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.OrderDealNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AuctionDealNum(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AuctionDealNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MarketCount(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MarketCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BGGroup(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BGGroup);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CrystalImage(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CrystalImage);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MRNumberImage(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MRNumberImage);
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
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowName);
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
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Describe);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowFrontPage(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowFrontPage);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowIcon(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowIcon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ExamCD(IntPtr L)
  {
    try
    {
      MasteryRankSht csObj = (MasteryRankSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ExamCD);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
