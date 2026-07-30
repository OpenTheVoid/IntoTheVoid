// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosHitFlyAdsorbedDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosHitFlyAdsorbedDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (HitFlyAdsorbedData);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 11, 11);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "Velocity", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._g_get_Velocity));
    Utils.RegisterFunc(L, -2, "Duration", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._g_get_Duration));
    Utils.RegisterFunc(L, -2, "StopLayer", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._g_get_StopLayer));
    Utils.RegisterFunc(L, -2, "StuckLayer", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._g_get_StuckLayer));
    Utils.RegisterFunc(L, -2, "Force", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._g_get_Force));
    Utils.RegisterFunc(L, -2, "FollowTargetNid", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._g_get_FollowTargetNid));
    Utils.RegisterFunc(L, -2, "StickOnGround", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._g_get_StickOnGround));
    Utils.RegisterFunc(L, -2, "HitFlyDuration", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._g_get_HitFlyDuration));
    Utils.RegisterFunc(L, -2, "AdsorptionInterval", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._g_get_AdsorptionInterval));
    Utils.RegisterFunc(L, -2, "AdsorbMoveDuration", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._g_get_AdsorbMoveDuration));
    Utils.RegisterFunc(L, -2, "UseRealtimeTarget", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._g_get_UseRealtimeTarget));
    Utils.RegisterFunc(L, -1, "Velocity", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._s_set_Velocity));
    Utils.RegisterFunc(L, -1, "Duration", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._s_set_Duration));
    Utils.RegisterFunc(L, -1, "StopLayer", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._s_set_StopLayer));
    Utils.RegisterFunc(L, -1, "StuckLayer", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._s_set_StuckLayer));
    Utils.RegisterFunc(L, -1, "Force", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._s_set_Force));
    Utils.RegisterFunc(L, -1, "FollowTargetNid", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._s_set_FollowTargetNid));
    Utils.RegisterFunc(L, -1, "StickOnGround", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._s_set_StickOnGround));
    Utils.RegisterFunc(L, -1, "HitFlyDuration", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._s_set_HitFlyDuration));
    Utils.RegisterFunc(L, -1, "AdsorptionInterval", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._s_set_AdsorptionInterval));
    Utils.RegisterFunc(L, -1, "AdsorbMoveDuration", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._s_set_AdsorbMoveDuration));
    Utils.RegisterFunc(L, -1, "UseRealtimeTarget", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._s_set_UseRealtimeTarget));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap.__CreateInstance), 12, 2, 0);
    Utils.RegisterObject(L, translator, -4, "VelocityFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "DurationFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "StopLayerFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "StuckLayerFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "ForceFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "FollowTargetNidFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "StickOnGroundFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "HitFlyDurationFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "AdsorptionIntervalFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "AdsorbMoveDurationFieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "UseRealtimeTargetFieldNumber", (object) 11);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosHitFlyAdsorbedDataWrap._g_get_Descriptor));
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
        HitFlyAdsorbedData o = new HitFlyAdsorbedData();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<HitFlyAdsorbedData>(L, 2))
        {
          HitFlyAdsorbedData o = new HitFlyAdsorbedData((HitFlyAdsorbedData) objectTranslator.GetObject(L, 2, typeof (HitFlyAdsorbedData)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.HitFlyAdsorbedData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HitFlyAdsorbedData o = ((HitFlyAdsorbedData) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      HitFlyAdsorbedData csObj = (HitFlyAdsorbedData) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<HitFlyAdsorbedData>(L, 2))
        {
          HitFlyAdsorbedData other = (HitFlyAdsorbedData) objectTranslator.GetObject(L, 2, typeof (HitFlyAdsorbedData));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.HitFlyAdsorbedData.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((HitFlyAdsorbedData) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      HitFlyAdsorbedData csObj = (HitFlyAdsorbedData) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<HitFlyAdsorbedData>(L, 2))
      {
        HitFlyAdsorbedData other = (HitFlyAdsorbedData) objectTranslator.GetObject(L, 2, typeof (HitFlyAdsorbedData));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.HitFlyAdsorbedData.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) HitFlyAdsorbedData.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) HitFlyAdsorbedData.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Velocity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HitFlyAdsorbedData csObj = (HitFlyAdsorbedData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Velocity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Duration(IntPtr L)
  {
    try
    {
      HitFlyAdsorbedData csObj = (HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Duration);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StopLayer(IntPtr L)
  {
    try
    {
      HitFlyAdsorbedData csObj = (HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.StopLayer);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StuckLayer(IntPtr L)
  {
    try
    {
      HitFlyAdsorbedData csObj = (HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.StuckLayer);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Force(IntPtr L)
  {
    try
    {
      HitFlyAdsorbedData csObj = (HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Force);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FollowTargetNid(IntPtr L)
  {
    try
    {
      HitFlyAdsorbedData csObj = (HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FollowTargetNid);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StickOnGround(IntPtr L)
  {
    try
    {
      HitFlyAdsorbedData csObj = (HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.StickOnGround);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HitFlyDuration(IntPtr L)
  {
    try
    {
      HitFlyAdsorbedData csObj = (HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.HitFlyDuration);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AdsorptionInterval(IntPtr L)
  {
    try
    {
      HitFlyAdsorbedData csObj = (HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AdsorptionInterval);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AdsorbMoveDuration(IntPtr L)
  {
    try
    {
      HitFlyAdsorbedData csObj = (HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AdsorbMoveDuration);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UseRealtimeTarget(IntPtr L)
  {
    try
    {
      HitFlyAdsorbedData csObj = (HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.UseRealtimeTarget);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Velocity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((HitFlyAdsorbedData) objectTranslator.FastGetCSObj(L, 1)).Velocity = (v3) objectTranslator.GetObject(L, 2, typeof (v3));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Duration(IntPtr L)
  {
    try
    {
      ((HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Duration = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_StopLayer(IntPtr L)
  {
    try
    {
      ((HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopLayer = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_StuckLayer(IntPtr L)
  {
    try
    {
      ((HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StuckLayer = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Force(IntPtr L)
  {
    try
    {
      ((HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Force = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_FollowTargetNid(IntPtr L)
  {
    try
    {
      ((HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FollowTargetNid = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_StickOnGround(IntPtr L)
  {
    try
    {
      ((HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StickOnGround = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_HitFlyDuration(IntPtr L)
  {
    try
    {
      ((HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HitFlyDuration = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AdsorptionInterval(IntPtr L)
  {
    try
    {
      ((HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AdsorptionInterval = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AdsorbMoveDuration(IntPtr L)
  {
    try
    {
      ((HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AdsorbMoveDuration = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UseRealtimeTarget(IntPtr L)
  {
    try
    {
      ((HitFlyAdsorbedData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UseRealtimeTarget = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
