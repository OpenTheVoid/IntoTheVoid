// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineParticleSystemWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineParticleSystemWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (ParticleSystem);
    Utils.BeginObjectRegister(type, L, translator, 0, 19, 32 /*0x20*/, 3);
    Utils.RegisterFunc(L, -3, "SetParticles", new lua_CSFunction(UnityEngineParticleSystemWrap._m_SetParticles));
    Utils.RegisterFunc(L, -3, "GetParticles", new lua_CSFunction(UnityEngineParticleSystemWrap._m_GetParticles));
    Utils.RegisterFunc(L, -3, "SetCustomParticleData", new lua_CSFunction(UnityEngineParticleSystemWrap._m_SetCustomParticleData));
    Utils.RegisterFunc(L, -3, "GetCustomParticleData", new lua_CSFunction(UnityEngineParticleSystemWrap._m_GetCustomParticleData));
    Utils.RegisterFunc(L, -3, "GetPlaybackState", new lua_CSFunction(UnityEngineParticleSystemWrap._m_GetPlaybackState));
    Utils.RegisterFunc(L, -3, "SetPlaybackState", new lua_CSFunction(UnityEngineParticleSystemWrap._m_SetPlaybackState));
    Utils.RegisterFunc(L, -3, "GetTrails", new lua_CSFunction(UnityEngineParticleSystemWrap._m_GetTrails));
    Utils.RegisterFunc(L, -3, "SetTrails", new lua_CSFunction(UnityEngineParticleSystemWrap._m_SetTrails));
    Utils.RegisterFunc(L, -3, "Simulate", new lua_CSFunction(UnityEngineParticleSystemWrap._m_Simulate));
    Utils.RegisterFunc(L, -3, "Play", new lua_CSFunction(UnityEngineParticleSystemWrap._m_Play));
    Utils.RegisterFunc(L, -3, "Pause", new lua_CSFunction(UnityEngineParticleSystemWrap._m_Pause));
    Utils.RegisterFunc(L, -3, "Stop", new lua_CSFunction(UnityEngineParticleSystemWrap._m_Stop));
    Utils.RegisterFunc(L, -3, "Clear", new lua_CSFunction(UnityEngineParticleSystemWrap._m_Clear));
    Utils.RegisterFunc(L, -3, "IsAlive", new lua_CSFunction(UnityEngineParticleSystemWrap._m_IsAlive));
    Utils.RegisterFunc(L, -3, "Emit", new lua_CSFunction(UnityEngineParticleSystemWrap._m_Emit));
    Utils.RegisterFunc(L, -3, "TriggerSubEmitter", new lua_CSFunction(UnityEngineParticleSystemWrap._m_TriggerSubEmitter));
    Utils.RegisterFunc(L, -3, "AllocateAxisOfRotationAttribute", new lua_CSFunction(UnityEngineParticleSystemWrap._m_AllocateAxisOfRotationAttribute));
    Utils.RegisterFunc(L, -3, "AllocateMeshIndexAttribute", new lua_CSFunction(UnityEngineParticleSystemWrap._m_AllocateMeshIndexAttribute));
    Utils.RegisterFunc(L, -3, "AllocateCustomDataAttribute", new lua_CSFunction(UnityEngineParticleSystemWrap._m_AllocateCustomDataAttribute));
    Utils.RegisterFunc(L, -2, "isPlaying", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_isPlaying));
    Utils.RegisterFunc(L, -2, "isEmitting", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_isEmitting));
    Utils.RegisterFunc(L, -2, "isStopped", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_isStopped));
    Utils.RegisterFunc(L, -2, "isPaused", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_isPaused));
    Utils.RegisterFunc(L, -2, "particleCount", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_particleCount));
    Utils.RegisterFunc(L, -2, "time", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_time));
    Utils.RegisterFunc(L, -2, "randomSeed", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_randomSeed));
    Utils.RegisterFunc(L, -2, "useAutoRandomSeed", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_useAutoRandomSeed));
    Utils.RegisterFunc(L, -2, "proceduralSimulationSupported", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_proceduralSimulationSupported));
    Utils.RegisterFunc(L, -2, "main", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_main));
    Utils.RegisterFunc(L, -2, "emission", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_emission));
    Utils.RegisterFunc(L, -2, "shape", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_shape));
    Utils.RegisterFunc(L, -2, "velocityOverLifetime", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_velocityOverLifetime));
    Utils.RegisterFunc(L, -2, "limitVelocityOverLifetime", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_limitVelocityOverLifetime));
    Utils.RegisterFunc(L, -2, "inheritVelocity", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_inheritVelocity));
    Utils.RegisterFunc(L, -2, "lifetimeByEmitterSpeed", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_lifetimeByEmitterSpeed));
    Utils.RegisterFunc(L, -2, "forceOverLifetime", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_forceOverLifetime));
    Utils.RegisterFunc(L, -2, "colorOverLifetime", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_colorOverLifetime));
    Utils.RegisterFunc(L, -2, "colorBySpeed", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_colorBySpeed));
    Utils.RegisterFunc(L, -2, "sizeOverLifetime", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_sizeOverLifetime));
    Utils.RegisterFunc(L, -2, "sizeBySpeed", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_sizeBySpeed));
    Utils.RegisterFunc(L, -2, "rotationOverLifetime", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_rotationOverLifetime));
    Utils.RegisterFunc(L, -2, "rotationBySpeed", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_rotationBySpeed));
    Utils.RegisterFunc(L, -2, "externalForces", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_externalForces));
    Utils.RegisterFunc(L, -2, "noise", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_noise));
    Utils.RegisterFunc(L, -2, "collision", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_collision));
    Utils.RegisterFunc(L, -2, "trigger", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_trigger));
    Utils.RegisterFunc(L, -2, "subEmitters", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_subEmitters));
    Utils.RegisterFunc(L, -2, "textureSheetAnimation", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_textureSheetAnimation));
    Utils.RegisterFunc(L, -2, "lights", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_lights));
    Utils.RegisterFunc(L, -2, "trails", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_trails));
    Utils.RegisterFunc(L, -2, "customData", new lua_CSFunction(UnityEngineParticleSystemWrap._g_get_customData));
    Utils.RegisterFunc(L, -1, "time", new lua_CSFunction(UnityEngineParticleSystemWrap._s_set_time));
    Utils.RegisterFunc(L, -1, "randomSeed", new lua_CSFunction(UnityEngineParticleSystemWrap._s_set_randomSeed));
    Utils.RegisterFunc(L, -1, "useAutoRandomSeed", new lua_CSFunction(UnityEngineParticleSystemWrap._s_set_useAutoRandomSeed));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineParticleSystemWrap.__CreateInstance), 3, 0, 0);
    Utils.RegisterFunc(L, -4, "ResetPreMappedBufferMemory", new lua_CSFunction(UnityEngineParticleSystemWrap._m_ResetPreMappedBufferMemory_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetMaximumPreMappedBufferCounts", new lua_CSFunction(UnityEngineParticleSystemWrap._m_SetMaximumPreMappedBufferCounts_xlua_st_));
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
        ParticleSystem o = new ParticleSystem();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetParticles(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && objectTranslator.Assignable<ParticleSystem.Particle[]>(L, 2))
      {
        ParticleSystem.Particle[] particleArray = (ParticleSystem.Particle[]) objectTranslator.GetObject(L, 2, typeof (ParticleSystem.Particle[]));
        csObj.SetParticles(particleArray);
        return 1;
      }
      if (num1 == 2 && objectTranslator.Assignable<NativeArray<ParticleSystem.Particle>>(L, 2))
      {
        NativeArray<ParticleSystem.Particle> v;
        objectTranslator.Get<NativeArray<ParticleSystem.Particle>>(L, 2, out v);
        csObj.SetParticles(v);
        return 1;
      }
      if (num1 == 3 && objectTranslator.Assignable<ParticleSystem.Particle[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        ParticleSystem.Particle[] particleArray = (ParticleSystem.Particle[]) objectTranslator.GetObject(L, 2, typeof (ParticleSystem.Particle[]));
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        csObj.SetParticles(particleArray, num2);
        return 1;
      }
      if (num1 == 3 && objectTranslator.Assignable<NativeArray<ParticleSystem.Particle>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        NativeArray<ParticleSystem.Particle> v;
        objectTranslator.Get<NativeArray<ParticleSystem.Particle>>(L, 2, out v);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        csObj.SetParticles(v, num3);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<ParticleSystem.Particle[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        ParticleSystem.Particle[] particleArray = (ParticleSystem.Particle[]) objectTranslator.GetObject(L, 2, typeof (ParticleSystem.Particle[]));
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int num5 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        csObj.SetParticles(particleArray, num4, num5);
        return 1;
      }
      if (num1 == 4)
      {
        if (objectTranslator.Assignable<NativeArray<ParticleSystem.Particle>>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              NativeArray<ParticleSystem.Particle> v;
              objectTranslator.Get<NativeArray<ParticleSystem.Particle>>(L, 2, out v);
              int num6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              int num7 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
              csObj.SetParticles(v, num6, num7);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.SetParticles!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetParticles(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && objectTranslator.Assignable<ParticleSystem.Particle[]>(L, 2))
      {
        ParticleSystem.Particle[] particleArray = (ParticleSystem.Particle[]) objectTranslator.GetObject(L, 2, typeof (ParticleSystem.Particle[]));
        int particles = csObj.GetParticles(particleArray);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, particles);
        return 2;
      }
      if (num1 == 2 && objectTranslator.Assignable<NativeArray<ParticleSystem.Particle>>(L, 2))
      {
        NativeArray<ParticleSystem.Particle> v;
        objectTranslator.Get<NativeArray<ParticleSystem.Particle>>(L, 2, out v);
        int particles = csObj.GetParticles(v);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, particles);
        return 2;
      }
      if (num1 == 3 && objectTranslator.Assignable<ParticleSystem.Particle[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        ParticleSystem.Particle[] particleArray = (ParticleSystem.Particle[]) objectTranslator.GetObject(L, 2, typeof (ParticleSystem.Particle[]));
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int particles = csObj.GetParticles(particleArray, num2);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, particles);
        return 2;
      }
      if (num1 == 3 && objectTranslator.Assignable<NativeArray<ParticleSystem.Particle>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        NativeArray<ParticleSystem.Particle> v;
        objectTranslator.Get<NativeArray<ParticleSystem.Particle>>(L, 2, out v);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int particles = csObj.GetParticles(v, num3);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, particles);
        return 2;
      }
      if (num1 == 4 && objectTranslator.Assignable<ParticleSystem.Particle[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        ParticleSystem.Particle[] particleArray = (ParticleSystem.Particle[]) objectTranslator.GetObject(L, 2, typeof (ParticleSystem.Particle[]));
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int num5 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int particles = csObj.GetParticles(particleArray, num4, num5);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, particles);
        return 2;
      }
      if (num1 == 4)
      {
        if (objectTranslator.Assignable<NativeArray<ParticleSystem.Particle>>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              NativeArray<ParticleSystem.Particle> v;
              objectTranslator.Get<NativeArray<ParticleSystem.Particle>>(L, 2, out v);
              int num6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              int num7 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
              int particles = csObj.GetParticles(v, num6, num7);
              XLua.LuaDLL.Lua.xlua_pushinteger(L, particles);
              return 2;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.GetParticles!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCustomParticleData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      List<Vector4> vector4List = (List<Vector4>) objectTranslator.GetObject(L, 2, typeof (List<Vector4>));
      ParticleSystemCustomData v;
      objectTranslator.Get<ParticleSystemCustomData>(L, 3, out v);
      csObj.SetCustomParticleData(vector4List, v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCustomParticleData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      List<Vector4> vector4List = (List<Vector4>) objectTranslator.GetObject(L, 2, typeof (List<Vector4>));
      ParticleSystemCustomData v;
      objectTranslator.Get<ParticleSystemCustomData>(L, 3, out v);
      int customParticleData = csObj.GetCustomParticleData(vector4List, v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, customParticleData);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPlaybackState(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem.PlaybackState playbackState = ((ParticleSystem) objectTranslator.FastGetCSObj(L, 1)).GetPlaybackState();
      objectTranslator.Push(L, (object) playbackState);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPlaybackState(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      ParticleSystem.PlaybackState v;
      objectTranslator.Get<ParticleSystem.PlaybackState>(L, 2, out v);
      csObj.SetPlaybackState(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTrails(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          ParticleSystem.Trails trails1 = csObj.GetTrails();
          objectTranslator.Push(L, (object) trails1);
          return 1;
        case 2:
          if (objectTranslator.Assignable<ParticleSystem.Trails>(L, 2))
          {
            ParticleSystem.Trails v;
            objectTranslator.Get<ParticleSystem.Trails>(L, 2, out v);
            int trails2 = csObj.GetTrails(ref v);
            XLua.LuaDLL.Lua.xlua_pushinteger(L, trails2);
            objectTranslator.Push(L, (object) v);
            objectTranslator.Update(L, 2, (object) v);
            return 2;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.GetTrails!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTrails(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      ParticleSystem.Trails v;
      objectTranslator.Get<ParticleSystem.Trails>(L, 2, out v);
      csObj.SetTrails(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Simulate(IntPtr L)
  {
    try
    {
      ParticleSystem csObj = (ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        csObj.Simulate(num2);
        return 0;
      }
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        csObj.Simulate(num3, flag);
        return 0;
      }
      if (num1 == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        csObj.Simulate(num4, flag1, flag2);
        return 0;
      }
      if (num1 == 5)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
                bool flag3 = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
                bool flag4 = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
                bool flag5 = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
                csObj.Simulate(num5, flag3, flag4, flag5);
                return 0;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.Simulate!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Play(IntPtr L)
  {
    try
    {
      ParticleSystem csObj = (ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          csObj.Play();
          return 0;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            csObj.Play(flag);
            return 0;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.Play!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Pause(IntPtr L)
  {
    try
    {
      ParticleSystem csObj = (ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          csObj.Pause();
          return 0;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            csObj.Pause(flag);
            return 0;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.Pause!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Stop(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1)
      {
        csObj.Stop();
        return 0;
      }
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        csObj.Stop(flag);
        return 0;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<ParticleSystemStopBehavior>(L, 3))
          {
            bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            ParticleSystemStopBehavior v;
            objectTranslator.Get<ParticleSystemStopBehavior>(L, 3, out v);
            csObj.Stop(flag, v);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.Stop!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clear(IntPtr L)
  {
    try
    {
      ParticleSystem csObj = (ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          csObj.Clear();
          return 0;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            csObj.Clear(flag);
            return 0;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.Clear!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsAlive(IntPtr L)
  {
    try
    {
      ParticleSystem csObj = (ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          bool stackPos1 = csObj.IsAlive();
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            bool stackPos2 = csObj.IsAlive(flag);
            XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos2);
            return 1;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.IsAlive!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Emit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        csObj.Emit(num2);
        return 0;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<ParticleSystem.EmitParams>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            ParticleSystem.EmitParams v;
            objectTranslator.Get<ParticleSystem.EmitParams>(L, 2, out v);
            int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
            csObj.Emit(v, num3);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.Emit!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TriggerSubEmitter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        csObj.TriggerSubEmitter(num2);
        return 0;
      }
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<ParticleSystem.Particle>(L, 3))
      {
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        ParticleSystem.Particle v;
        objectTranslator.Get<ParticleSystem.Particle>(L, 3, out v);
        csObj.TriggerSubEmitter(num3, ref v);
        objectTranslator.Push(L, (object) v);
        objectTranslator.Update(L, 3, (object) v);
        return 1;
      }
      if (num1 == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<List<ParticleSystem.Particle>>(L, 3))
          {
            int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
            List<ParticleSystem.Particle> particleList = (List<ParticleSystem.Particle>) objectTranslator.GetObject(L, 3, typeof (List<ParticleSystem.Particle>));
            csObj.TriggerSubEmitter(num4, particleList);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.TriggerSubEmitter!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetPreMappedBufferMemory_xlua_st_(IntPtr L)
  {
    try
    {
      ParticleSystem.ResetPreMappedBufferMemory();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetMaximumPreMappedBufferCounts_xlua_st_(IntPtr L)
  {
    try
    {
      ParticleSystem.SetMaximumPreMappedBufferCounts(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AllocateAxisOfRotationAttribute(IntPtr L)
  {
    try
    {
      ((ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AllocateAxisOfRotationAttribute();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AllocateMeshIndexAttribute(IntPtr L)
  {
    try
    {
      ((ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AllocateMeshIndexAttribute();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AllocateCustomDataAttribute(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      ParticleSystemCustomData v;
      objectTranslator.Get<ParticleSystemCustomData>(L, 2, out v);
      csObj.AllocateCustomDataAttribute(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isPlaying(IntPtr L)
  {
    try
    {
      ParticleSystem csObj = (ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isPlaying);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isEmitting(IntPtr L)
  {
    try
    {
      ParticleSystem csObj = (ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isEmitting);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isStopped(IntPtr L)
  {
    try
    {
      ParticleSystem csObj = (ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isStopped);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isPaused(IntPtr L)
  {
    try
    {
      ParticleSystem csObj = (ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isPaused);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_particleCount(IntPtr L)
  {
    try
    {
      ParticleSystem csObj = (ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.particleCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_time(IntPtr L)
  {
    try
    {
      ParticleSystem csObj = (ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.time);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_randomSeed(IntPtr L)
  {
    try
    {
      ParticleSystem csObj = (ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushuint(L, csObj.randomSeed);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_useAutoRandomSeed(IntPtr L)
  {
    try
    {
      ParticleSystem csObj = (ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.useAutoRandomSeed);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_proceduralSimulationSupported(IntPtr L)
  {
    try
    {
      ParticleSystem csObj = (ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.proceduralSimulationSupported);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_main(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.main);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_emission(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.emission);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_shape(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.shape);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_velocityOverLifetime(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.velocityOverLifetime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_limitVelocityOverLifetime(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.limitVelocityOverLifetime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_inheritVelocity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.inheritVelocity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_lifetimeByEmitterSpeed(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.lifetimeByEmitterSpeed);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_forceOverLifetime(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.forceOverLifetime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_colorOverLifetime(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.colorOverLifetime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_colorBySpeed(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.colorBySpeed);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sizeOverLifetime(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.sizeOverLifetime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sizeBySpeed(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.sizeBySpeed);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rotationOverLifetime(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.rotationOverLifetime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rotationBySpeed(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.rotationBySpeed);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_externalForces(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.externalForces);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_noise(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.noise);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_collision(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.collision);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_trigger(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.trigger);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_subEmitters(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.subEmitters);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_textureSheetAnimation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.textureSheetAnimation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_lights(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.lights);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_trails(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.trails);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_customData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ParticleSystem csObj = (ParticleSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.customData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_time(IntPtr L)
  {
    try
    {
      ((ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).time = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_randomSeed(IntPtr L)
  {
    try
    {
      ((ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).randomSeed = XLua.LuaDLL.Lua.xlua_touint(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_useAutoRandomSeed(IntPtr L)
  {
    try
    {
      ((ParticleSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useAutoRandomSeed = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
