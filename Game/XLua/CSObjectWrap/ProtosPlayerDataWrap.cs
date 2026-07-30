// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosPlayerDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosPlayerDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (PlayerData);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 33, 33);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosPlayerDataWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosPlayerDataWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosPlayerDataWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosPlayerDataWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosPlayerDataWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosPlayerDataWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosPlayerDataWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "Level", new lua_CSFunction(ProtosPlayerDataWrap._g_get_Level));
    Utils.RegisterFunc(L, -2, "Exp", new lua_CSFunction(ProtosPlayerDataWrap._g_get_Exp));
    Utils.RegisterFunc(L, -2, "NickName", new lua_CSFunction(ProtosPlayerDataWrap._g_get_NickName));
    Utils.RegisterFunc(L, -2, "ContractExp", new lua_CSFunction(ProtosPlayerDataWrap._g_get_ContractExp));
    Utils.RegisterFunc(L, -2, "ContractRefreshTimeStamp", new lua_CSFunction(ProtosPlayerDataWrap._g_get_ContractRefreshTimeStamp));
    Utils.RegisterFunc(L, -2, "FrameCatCapacity", new lua_CSFunction(ProtosPlayerDataWrap._g_get_FrameCatCapacity));
    Utils.RegisterFunc(L, -2, "MechaCatCapacity", new lua_CSFunction(ProtosPlayerDataWrap._g_get_MechaCatCapacity));
    Utils.RegisterFunc(L, -2, "ServantCatCapacity", new lua_CSFunction(ProtosPlayerDataWrap._g_get_ServantCatCapacity));
    Utils.RegisterFunc(L, -2, "TowerCatCapacity", new lua_CSFunction(ProtosPlayerDataWrap._g_get_TowerCatCapacity));
    Utils.RegisterFunc(L, -2, "RivenModCapacity", new lua_CSFunction(ProtosPlayerDataWrap._g_get_RivenModCapacity));
    Utils.RegisterFunc(L, -2, "ContractUnlock", new lua_CSFunction(ProtosPlayerDataWrap._g_get_ContractUnlock));
    Utils.RegisterFunc(L, -2, "PetCaptureRank", new lua_CSFunction(ProtosPlayerDataWrap._g_get_PetCaptureRank));
    Utils.RegisterFunc(L, -2, "PetCatCapacity", new lua_CSFunction(ProtosPlayerDataWrap._g_get_PetCatCapacity));
    Utils.RegisterFunc(L, -2, "Introduce", new lua_CSFunction(ProtosPlayerDataWrap._g_get_Introduce));
    Utils.RegisterFunc(L, -2, "WeaponCapacity", new lua_CSFunction(ProtosPlayerDataWrap._g_get_WeaponCapacity));
    Utils.RegisterFunc(L, -2, "Icon", new lua_CSFunction(ProtosPlayerDataWrap._g_get_Icon));
    Utils.RegisterFunc(L, -2, "IconFrame", new lua_CSFunction(ProtosPlayerDataWrap._g_get_IconFrame));
    Utils.RegisterFunc(L, -2, "Theme", new lua_CSFunction(ProtosPlayerDataWrap._g_get_Theme));
    Utils.RegisterFunc(L, -2, "Discount", new lua_CSFunction(ProtosPlayerDataWrap._g_get_Discount));
    Utils.RegisterFunc(L, -2, "DiscountExpireTimestamp", new lua_CSFunction(ProtosPlayerDataWrap._g_get_DiscountExpireTimestamp));
    Utils.RegisterFunc(L, -2, "ModCatCapacity", new lua_CSFunction(ProtosPlayerDataWrap._g_get_ModCatCapacity));
    Utils.RegisterFunc(L, -2, "GearCatCapacity", new lua_CSFunction(ProtosPlayerDataWrap._g_get_GearCatCapacity));
    Utils.RegisterFunc(L, -2, "RivenModCapacityLimit", new lua_CSFunction(ProtosPlayerDataWrap._g_get_RivenModCapacityLimit));
    Utils.RegisterFunc(L, -2, "TradeOrderLimit", new lua_CSFunction(ProtosPlayerDataWrap._g_get_TradeOrderLimit));
    Utils.RegisterFunc(L, -2, "AuctionOrderLimit", new lua_CSFunction(ProtosPlayerDataWrap._g_get_AuctionOrderLimit));
    Utils.RegisterFunc(L, -2, "MarketDealLimit", new lua_CSFunction(ProtosPlayerDataWrap._g_get_MarketDealLimit));
    Utils.RegisterFunc(L, -2, "FrameSkillLevelExtraMax", new lua_CSFunction(ProtosPlayerDataWrap._g_get_FrameSkillLevelExtraMax));
    Utils.RegisterFunc(L, -2, "WeaponActiveSlotExtraMax", new lua_CSFunction(ProtosPlayerDataWrap._g_get_WeaponActiveSlotExtraMax));
    Utils.RegisterFunc(L, -2, "FurnitureSlotMax", new lua_CSFunction(ProtosPlayerDataWrap._g_get_FurnitureSlotMax));
    Utils.RegisterFunc(L, -2, "Title", new lua_CSFunction(ProtosPlayerDataWrap._g_get_Title));
    Utils.RegisterFunc(L, -2, "BackID", new lua_CSFunction(ProtosPlayerDataWrap._g_get_BackID));
    Utils.RegisterFunc(L, -2, "BackLength", new lua_CSFunction(ProtosPlayerDataWrap._g_get_BackLength));
    Utils.RegisterFunc(L, -2, "SquadSlot", new lua_CSFunction(ProtosPlayerDataWrap._g_get_SquadSlot));
    Utils.RegisterFunc(L, -1, "Level", new lua_CSFunction(ProtosPlayerDataWrap._s_set_Level));
    Utils.RegisterFunc(L, -1, "Exp", new lua_CSFunction(ProtosPlayerDataWrap._s_set_Exp));
    Utils.RegisterFunc(L, -1, "NickName", new lua_CSFunction(ProtosPlayerDataWrap._s_set_NickName));
    Utils.RegisterFunc(L, -1, "ContractExp", new lua_CSFunction(ProtosPlayerDataWrap._s_set_ContractExp));
    Utils.RegisterFunc(L, -1, "ContractRefreshTimeStamp", new lua_CSFunction(ProtosPlayerDataWrap._s_set_ContractRefreshTimeStamp));
    Utils.RegisterFunc(L, -1, "FrameCatCapacity", new lua_CSFunction(ProtosPlayerDataWrap._s_set_FrameCatCapacity));
    Utils.RegisterFunc(L, -1, "MechaCatCapacity", new lua_CSFunction(ProtosPlayerDataWrap._s_set_MechaCatCapacity));
    Utils.RegisterFunc(L, -1, "ServantCatCapacity", new lua_CSFunction(ProtosPlayerDataWrap._s_set_ServantCatCapacity));
    Utils.RegisterFunc(L, -1, "TowerCatCapacity", new lua_CSFunction(ProtosPlayerDataWrap._s_set_TowerCatCapacity));
    Utils.RegisterFunc(L, -1, "RivenModCapacity", new lua_CSFunction(ProtosPlayerDataWrap._s_set_RivenModCapacity));
    Utils.RegisterFunc(L, -1, "ContractUnlock", new lua_CSFunction(ProtosPlayerDataWrap._s_set_ContractUnlock));
    Utils.RegisterFunc(L, -1, "PetCaptureRank", new lua_CSFunction(ProtosPlayerDataWrap._s_set_PetCaptureRank));
    Utils.RegisterFunc(L, -1, "PetCatCapacity", new lua_CSFunction(ProtosPlayerDataWrap._s_set_PetCatCapacity));
    Utils.RegisterFunc(L, -1, "Introduce", new lua_CSFunction(ProtosPlayerDataWrap._s_set_Introduce));
    Utils.RegisterFunc(L, -1, "WeaponCapacity", new lua_CSFunction(ProtosPlayerDataWrap._s_set_WeaponCapacity));
    Utils.RegisterFunc(L, -1, "Icon", new lua_CSFunction(ProtosPlayerDataWrap._s_set_Icon));
    Utils.RegisterFunc(L, -1, "IconFrame", new lua_CSFunction(ProtosPlayerDataWrap._s_set_IconFrame));
    Utils.RegisterFunc(L, -1, "Theme", new lua_CSFunction(ProtosPlayerDataWrap._s_set_Theme));
    Utils.RegisterFunc(L, -1, "Discount", new lua_CSFunction(ProtosPlayerDataWrap._s_set_Discount));
    Utils.RegisterFunc(L, -1, "DiscountExpireTimestamp", new lua_CSFunction(ProtosPlayerDataWrap._s_set_DiscountExpireTimestamp));
    Utils.RegisterFunc(L, -1, "ModCatCapacity", new lua_CSFunction(ProtosPlayerDataWrap._s_set_ModCatCapacity));
    Utils.RegisterFunc(L, -1, "GearCatCapacity", new lua_CSFunction(ProtosPlayerDataWrap._s_set_GearCatCapacity));
    Utils.RegisterFunc(L, -1, "RivenModCapacityLimit", new lua_CSFunction(ProtosPlayerDataWrap._s_set_RivenModCapacityLimit));
    Utils.RegisterFunc(L, -1, "TradeOrderLimit", new lua_CSFunction(ProtosPlayerDataWrap._s_set_TradeOrderLimit));
    Utils.RegisterFunc(L, -1, "AuctionOrderLimit", new lua_CSFunction(ProtosPlayerDataWrap._s_set_AuctionOrderLimit));
    Utils.RegisterFunc(L, -1, "MarketDealLimit", new lua_CSFunction(ProtosPlayerDataWrap._s_set_MarketDealLimit));
    Utils.RegisterFunc(L, -1, "FrameSkillLevelExtraMax", new lua_CSFunction(ProtosPlayerDataWrap._s_set_FrameSkillLevelExtraMax));
    Utils.RegisterFunc(L, -1, "WeaponActiveSlotExtraMax", new lua_CSFunction(ProtosPlayerDataWrap._s_set_WeaponActiveSlotExtraMax));
    Utils.RegisterFunc(L, -1, "FurnitureSlotMax", new lua_CSFunction(ProtosPlayerDataWrap._s_set_FurnitureSlotMax));
    Utils.RegisterFunc(L, -1, "Title", new lua_CSFunction(ProtosPlayerDataWrap._s_set_Title));
    Utils.RegisterFunc(L, -1, "BackID", new lua_CSFunction(ProtosPlayerDataWrap._s_set_BackID));
    Utils.RegisterFunc(L, -1, "BackLength", new lua_CSFunction(ProtosPlayerDataWrap._s_set_BackLength));
    Utils.RegisterFunc(L, -1, "SquadSlot", new lua_CSFunction(ProtosPlayerDataWrap._s_set_SquadSlot));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosPlayerDataWrap.__CreateInstance), 34, 2, 0);
    Utils.RegisterObject(L, translator, -4, "LevelFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "ExpFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "NickNameFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "ContractExpFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "ContractRefreshTimeStampFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "FrameCatCapacityFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "MechaCatCapacityFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "ServantCatCapacityFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "TowerCatCapacityFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "RivenModCapacityFieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "ContractUnlockFieldNumber", (object) 11);
    Utils.RegisterObject(L, translator, -4, "PetCaptureRankFieldNumber", (object) 12);
    Utils.RegisterObject(L, translator, -4, "PetCatCapacityFieldNumber", (object) 13);
    Utils.RegisterObject(L, translator, -4, "IntroduceFieldNumber", (object) 14);
    Utils.RegisterObject(L, translator, -4, "WeaponCapacityFieldNumber", (object) 15);
    Utils.RegisterObject(L, translator, -4, "IconFieldNumber", (object) 16 /*0x10*/);
    Utils.RegisterObject(L, translator, -4, "IconFrameFieldNumber", (object) 17);
    Utils.RegisterObject(L, translator, -4, "ThemeFieldNumber", (object) 18);
    Utils.RegisterObject(L, translator, -4, "DiscountFieldNumber", (object) 19);
    Utils.RegisterObject(L, translator, -4, "DiscountExpireTimestampFieldNumber", (object) 20);
    Utils.RegisterObject(L, translator, -4, "ModCatCapacityFieldNumber", (object) 21);
    Utils.RegisterObject(L, translator, -4, "GearCatCapacityFieldNumber", (object) 22);
    Utils.RegisterObject(L, translator, -4, "RivenModCapacityLimitFieldNumber", (object) 23);
    Utils.RegisterObject(L, translator, -4, "TradeOrderLimitFieldNumber", (object) 24);
    Utils.RegisterObject(L, translator, -4, "AuctionOrderLimitFieldNumber", (object) 25);
    Utils.RegisterObject(L, translator, -4, "MarketDealLimitFieldNumber", (object) 26);
    Utils.RegisterObject(L, translator, -4, "FrameSkillLevelExtraMaxFieldNumber", (object) 27);
    Utils.RegisterObject(L, translator, -4, "WeaponActiveSlotExtraMaxFieldNumber", (object) 28);
    Utils.RegisterObject(L, translator, -4, "FurnitureSlotMaxFieldNumber", (object) 29);
    Utils.RegisterObject(L, translator, -4, "TitleFieldNumber", (object) 30);
    Utils.RegisterObject(L, translator, -4, "BackIDFieldNumber", (object) 31 /*0x1F*/);
    Utils.RegisterObject(L, translator, -4, "BackLengthFieldNumber", (object) 32 /*0x20*/);
    Utils.RegisterObject(L, translator, -4, "SquadSlotFieldNumber", (object) 33);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosPlayerDataWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosPlayerDataWrap._g_get_Descriptor));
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
        PlayerData o = new PlayerData();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<PlayerData>(L, 2))
        {
          PlayerData o = new PlayerData((PlayerData) objectTranslator.GetObject(L, 2, typeof (PlayerData)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.PlayerData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      PlayerData o = ((PlayerData) objectTranslator.FastGetCSObj(L, 1)).Clone();
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Equals(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      PlayerData csObj = (PlayerData) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object obj = objectTranslator.GetObject(L, 2, typeof (object));
        bool stackPos = csObj.Equals(obj);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<PlayerData>(L, 2))
        {
          PlayerData other = (PlayerData) objectTranslator.GetObject(L, 2, typeof (PlayerData));
          bool stackPos = csObj.Equals(other);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.PlayerData.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hashCode);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToString(IntPtr L)
  {
    try
    {
      string str = ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WriteTo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((PlayerData) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateSize(IntPtr L)
  {
    try
    {
      int size = ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, size);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MergeFrom(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      PlayerData csObj = (PlayerData) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<PlayerData>(L, 2))
      {
        PlayerData other = (PlayerData) objectTranslator.GetObject(L, 2, typeof (PlayerData));
        csObj.MergeFrom(other);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<CodedInputStream>(L, 2))
        {
          CodedInputStream input = (CodedInputStream) objectTranslator.GetObject(L, 2, typeof (CodedInputStream));
          csObj.MergeFrom(input);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.PlayerData.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) PlayerData.Parser);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Descriptor(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) PlayerData.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Level(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Level);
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
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Exp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NickName(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NickName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ContractExp(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ContractExp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ContractRefreshTimeStamp(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.ContractRefreshTimeStamp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameCatCapacity(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FrameCatCapacity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MechaCatCapacity(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MechaCatCapacity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ServantCatCapacity(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ServantCatCapacity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TowerCatCapacity(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TowerCatCapacity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RivenModCapacity(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RivenModCapacity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ContractUnlock(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.ContractUnlock);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PetCaptureRank(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PetCaptureRank);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PetCatCapacity(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PetCatCapacity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Introduce(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Introduce);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponCapacity(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WeaponCapacity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Icon(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Icon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IconFrame(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.IconFrame);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Theme(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Theme);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Discount(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Discount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DiscountExpireTimestamp(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.DiscountExpireTimestamp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModCatCapacity(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModCatCapacity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GearCatCapacity(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GearCatCapacity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RivenModCapacityLimit(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RivenModCapacityLimit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TradeOrderLimit(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TradeOrderLimit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AuctionOrderLimit(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AuctionOrderLimit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MarketDealLimit(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MarketDealLimit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameSkillLevelExtraMax(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FrameSkillLevelExtraMax);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponActiveSlotExtraMax(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WeaponActiveSlotExtraMax);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FurnitureSlotMax(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FurnitureSlotMax);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Title(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Title);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BackID(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BackID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BackLength(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.BackLength);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SquadSlot(IntPtr L)
  {
    try
    {
      PlayerData csObj = (PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SquadSlot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Level(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Level = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Exp(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Exp = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_NickName(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).NickName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ContractExp(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ContractExp = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ContractRefreshTimeStamp(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ContractRefreshTimeStamp = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_FrameCatCapacity(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FrameCatCapacity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MechaCatCapacity(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MechaCatCapacity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ServantCatCapacity(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ServantCatCapacity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TowerCatCapacity(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TowerCatCapacity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RivenModCapacity(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RivenModCapacity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ContractUnlock(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ContractUnlock = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PetCaptureRank(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PetCaptureRank = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PetCatCapacity(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PetCatCapacity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Introduce(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Introduce = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_WeaponCapacity(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).WeaponCapacity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Icon(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Icon = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IconFrame(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IconFrame = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Theme(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Theme = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Discount(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Discount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_DiscountExpireTimestamp(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DiscountExpireTimestamp = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ModCatCapacity(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ModCatCapacity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GearCatCapacity(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GearCatCapacity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RivenModCapacityLimit(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RivenModCapacityLimit = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TradeOrderLimit(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TradeOrderLimit = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AuctionOrderLimit(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AuctionOrderLimit = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MarketDealLimit(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MarketDealLimit = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_FrameSkillLevelExtraMax(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FrameSkillLevelExtraMax = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_WeaponActiveSlotExtraMax(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).WeaponActiveSlotExtraMax = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_FurnitureSlotMax(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FurnitureSlotMax = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Title(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Title = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_BackID(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BackID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_BackLength(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BackLength = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SquadSlot(IntPtr L)
  {
    try
    {
      ((PlayerData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SquadSlot = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
