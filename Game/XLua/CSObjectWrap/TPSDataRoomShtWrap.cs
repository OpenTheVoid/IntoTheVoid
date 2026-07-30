// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataRoomShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataRoomShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (RoomSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 46, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataRoomShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataRoomShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataRoomShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "nRoomFlag", new lua_CSFunction(TPSDataRoomShtWrap._g_get_nRoomFlag));
    Utils.RegisterFunc(L, -2, "RoomType", new lua_CSFunction(TPSDataRoomShtWrap._g_get_RoomType));
    Utils.RegisterFunc(L, -2, "StateIcon", new lua_CSFunction(TPSDataRoomShtWrap._g_get_StateIcon));
    Utils.RegisterFunc(L, -2, "AmbientSounds", new lua_CSFunction(TPSDataRoomShtWrap._g_get_AmbientSounds));
    Utils.RegisterFunc(L, -2, "BattleSounds", new lua_CSFunction(TPSDataRoomShtWrap._g_get_BattleSounds));
    Utils.RegisterFunc(L, -2, "PeaceSounds", new lua_CSFunction(TPSDataRoomShtWrap._g_get_PeaceSounds));
    Utils.RegisterFunc(L, -2, "GateGroup", new lua_CSFunction(TPSDataRoomShtWrap._g_get_GateGroup));
    Utils.RegisterFunc(L, -2, "MinPeaceGate", new lua_CSFunction(TPSDataRoomShtWrap._g_get_MinPeaceGate));
    Utils.RegisterFunc(L, -2, "MinBattleGate", new lua_CSFunction(TPSDataRoomShtWrap._g_get_MinBattleGate));
    Utils.RegisterFunc(L, -2, "GatetoFlag", new lua_CSFunction(TPSDataRoomShtWrap._g_get_GatetoFlag));
    Utils.RegisterFunc(L, -2, "PointCost", new lua_CSFunction(TPSDataRoomShtWrap._g_get_PointCost));
    Utils.RegisterFunc(L, -2, "RoomNodeFix", new lua_CSFunction(TPSDataRoomShtWrap._g_get_RoomNodeFix));
    Utils.RegisterFunc(L, -2, "BaseRTPC", new lua_CSFunction(TPSDataRoomShtWrap._g_get_BaseRTPC));
    Utils.RegisterFunc(L, -2, "MainCameraFar", new lua_CSFunction(TPSDataRoomShtWrap._g_get_MainCameraFar));
    Utils.RegisterFunc(L, -2, "PCLightMap", new lua_CSFunction(TPSDataRoomShtWrap._g_get_PCLightMap));
    Utils.RegisterFunc(L, -2, "MobileLightMap", new lua_CSFunction(TPSDataRoomShtWrap._g_get_MobileLightMap));
    Utils.RegisterFunc(L, -2, "RoomRes", new lua_CSFunction(TPSDataRoomShtWrap._g_get_RoomRes));
    Utils.RegisterFunc(L, -2, "RootPick", new lua_CSFunction(TPSDataRoomShtWrap._g_get_RootPick));
    Utils.RegisterFunc(L, -2, "EnemyGroup", new lua_CSFunction(TPSDataRoomShtWrap._g_get_EnemyGroup));
    Utils.RegisterFunc(L, -2, "InteractionGroup", new lua_CSFunction(TPSDataRoomShtWrap._g_get_InteractionGroup));
    Utils.RegisterFunc(L, -2, "DefaultAddSpawner", new lua_CSFunction(TPSDataRoomShtWrap._g_get_DefaultAddSpawner));
    Utils.RegisterFunc(L, -2, "AirNavmesh", new lua_CSFunction(TPSDataRoomShtWrap._g_get_AirNavmesh));
    Utils.RegisterFunc(L, -2, "MultipleNavmeshAmount", new lua_CSFunction(TPSDataRoomShtWrap._g_get_MultipleNavmeshAmount));
    Utils.RegisterFunc(L, -2, "MultipleAirNavmeshCount", new lua_CSFunction(TPSDataRoomShtWrap._g_get_MultipleAirNavmeshCount));
    Utils.RegisterFunc(L, -2, "EnemyLevel", new lua_CSFunction(TPSDataRoomShtWrap._g_get_EnemyLevel));
    Utils.RegisterFunc(L, -2, "EnemySpawner", new lua_CSFunction(TPSDataRoomShtWrap._g_get_EnemySpawner));
    Utils.RegisterFunc(L, -2, "EnemySet", new lua_CSFunction(TPSDataRoomShtWrap._g_get_EnemySet));
    Utils.RegisterFunc(L, -2, "InteractionSpawner", new lua_CSFunction(TPSDataRoomShtWrap._g_get_InteractionSpawner));
    Utils.RegisterFunc(L, -2, "InteractionPool", new lua_CSFunction(TPSDataRoomShtWrap._g_get_InteractionPool));
    Utils.RegisterFunc(L, -2, "TrashSpawner", new lua_CSFunction(TPSDataRoomShtWrap._g_get_TrashSpawner));
    Utils.RegisterFunc(L, -2, "EntitySpawner", new lua_CSFunction(TPSDataRoomShtWrap._g_get_EntitySpawner));
    Utils.RegisterFunc(L, -2, "EntityPool", new lua_CSFunction(TPSDataRoomShtWrap._g_get_EntityPool));
    Utils.RegisterFunc(L, -2, "TrapPool", new lua_CSFunction(TPSDataRoomShtWrap._g_get_TrapPool));
    Utils.RegisterFunc(L, -2, "TrapSpawner", new lua_CSFunction(TPSDataRoomShtWrap._g_get_TrapSpawner));
    Utils.RegisterFunc(L, -2, "PosShifting", new lua_CSFunction(TPSDataRoomShtWrap._g_get_PosShifting));
    Utils.RegisterFunc(L, -2, "NotEnemyShowVoc", new lua_CSFunction(TPSDataRoomShtWrap._g_get_NotEnemyShowVoc));
    Utils.RegisterFunc(L, -2, "MiniMapLink", new lua_CSFunction(TPSDataRoomShtWrap._g_get_MiniMapLink));
    Utils.RegisterFunc(L, -2, "PowerUpPool", new lua_CSFunction(TPSDataRoomShtWrap._g_get_PowerUpPool));
    Utils.RegisterFunc(L, -2, "PowerUpPoolRate", new lua_CSFunction(TPSDataRoomShtWrap._g_get_PowerUpPoolRate));
    Utils.RegisterFunc(L, -2, "RogueRoomType", new lua_CSFunction(TPSDataRoomShtWrap._g_get_RogueRoomType));
    Utils.RegisterFunc(L, -2, "CityMaxMapScale", new lua_CSFunction(TPSDataRoomShtWrap._g_get_CityMaxMapScale));
    Utils.RegisterFunc(L, -2, "BattleMinimapScale", new lua_CSFunction(TPSDataRoomShtWrap._g_get_BattleMinimapScale));
    Utils.RegisterFunc(L, -2, "FrameRadarRangeScaleControl", new lua_CSFunction(TPSDataRoomShtWrap._g_get_FrameRadarRangeScaleControl));
    Utils.RegisterFunc(L, -2, "Backable", new lua_CSFunction(TPSDataRoomShtWrap._g_get_Backable));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataRoomShtWrap.__CreateInstance), 1, 0, 0);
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
        RoomSht o = new RoomSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.RoomSht constructor!");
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
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_nRoomFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDatanRoomFlag(L, csObj.nRoomFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoomType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataRoomType(L, csObj.RoomType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StateIcon(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.StateIcon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AmbientSounds(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AmbientSounds);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BattleSounds(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BattleSounds);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PeaceSounds(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PeaceSounds);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GateGroup(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GateGroup);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MinPeaceGate(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MinPeaceGate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MinBattleGate(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MinBattleGate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GatetoFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.GatetoFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PointCost(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataPointCost(L, csObj.PointCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoomNodeFix(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.RoomNodeFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BaseRTPC(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BaseRTPC);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MainCameraFar(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MainCameraFar);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PCLightMap(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PCLightMap);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MobileLightMap(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MobileLightMap);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoomRes(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RoomRes);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RootPick(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RootPick);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnemyGroup(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EnemyGroup);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InteractionGroup(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.InteractionGroup);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DefaultAddSpawner(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DefaultAddSpawner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AirNavmesh(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AirNavmesh);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MultipleNavmeshAmount(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MultipleNavmeshAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MultipleAirNavmeshCount(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MultipleAirNavmeshCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnemyLevel(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EnemyLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnemySpawner(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EnemySpawner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnemySet(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EnemySet);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InteractionSpawner(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.InteractionSpawner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InteractionPool(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.InteractionPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TrashSpawner(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TrashSpawner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EntitySpawner(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EntitySpawner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EntityPool(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EntityPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TrapPool(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TrapPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TrapSpawner(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TrapSpawner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PosShifting(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PosShifting);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NotEnemyShowVoc(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.NotEnemyShowVoc);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MiniMapLink(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.MiniMapLink);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PowerUpPool(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PowerUpPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PowerUpPoolRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PowerUpPoolRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RogueRoomType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht csObj = (RoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataRogueRoomType(L, csObj.RogueRoomType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CityMaxMapScale(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CityMaxMapScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BattleMinimapScale(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.BattleMinimapScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameRadarRangeScaleControl(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.FrameRadarRangeScaleControl);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Backable(IntPtr L)
  {
    try
    {
      RoomSht csObj = (RoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.Backable);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
