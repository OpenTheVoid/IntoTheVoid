// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.MECTimingWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using System.Collections.Generic;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class MECTimingWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Timing);
    Utils.BeginObjectRegister(type, L, translator, 0, 11, 9, 8);
    Utils.RegisterFunc(L, -3, "ArrayIsOutIndex", new lua_CSFunction(MECTimingWrap._m_ArrayIsOutIndex));
    Utils.RegisterFunc(L, -3, "RunCoroutineOnInstance", new lua_CSFunction(MECTimingWrap._m_RunCoroutineOnInstance));
    Utils.RegisterFunc(L, -3, "KillCoroutinesOnInstance", new lua_CSFunction(MECTimingWrap._m_KillCoroutinesOnInstance));
    Utils.RegisterFunc(L, -3, "PauseCoroutinesOnInstance", new lua_CSFunction(MECTimingWrap._m_PauseCoroutinesOnInstance));
    Utils.RegisterFunc(L, -3, "ResumeCoroutinesOnInstance", new lua_CSFunction(MECTimingWrap._m_ResumeCoroutinesOnInstance));
    Utils.RegisterFunc(L, -3, "WaitForSecondsOnInstance", new lua_CSFunction(MECTimingWrap._m_WaitForSecondsOnInstance));
    Utils.RegisterFunc(L, -3, "LockCoroutine", new lua_CSFunction(MECTimingWrap._m_LockCoroutine));
    Utils.RegisterFunc(L, -3, "UnlockCoroutine", new lua_CSFunction(MECTimingWrap._m_UnlockCoroutine));
    Utils.RegisterFunc(L, -3, "CallDelayedOnInstance", new lua_CSFunction(MECTimingWrap._m_CallDelayedOnInstance));
    Utils.RegisterFunc(L, -3, "CallPeriodicallyOnInstance", new lua_CSFunction(MECTimingWrap._m_CallPeriodicallyOnInstance));
    Utils.RegisterFunc(L, -3, "CallContinuouslyOnInstance", new lua_CSFunction(MECTimingWrap._m_CallContinuouslyOnInstance));
    Utils.RegisterFunc(L, -2, "currentCoroutine", new lua_CSFunction(MECTimingWrap._g_get_currentCoroutine));
    Utils.RegisterFunc(L, -2, "TimeBetweenSlowUpdateCalls", new lua_CSFunction(MECTimingWrap._g_get_TimeBetweenSlowUpdateCalls));
    Utils.RegisterFunc(L, -2, "ProfilerDebugAmount", new lua_CSFunction(MECTimingWrap._g_get_ProfilerDebugAmount));
    Utils.RegisterFunc(L, -2, "UpdateCoroutines", new lua_CSFunction(MECTimingWrap._g_get_UpdateCoroutines));
    Utils.RegisterFunc(L, -2, "FixedUpdateCoroutines", new lua_CSFunction(MECTimingWrap._g_get_FixedUpdateCoroutines));
    Utils.RegisterFunc(L, -2, "LateUpdateCoroutines", new lua_CSFunction(MECTimingWrap._g_get_LateUpdateCoroutines));
    Utils.RegisterFunc(L, -2, "SlowUpdateCoroutines", new lua_CSFunction(MECTimingWrap._g_get_SlowUpdateCoroutines));
    Utils.RegisterFunc(L, -2, "localTime", new lua_CSFunction(MECTimingWrap._g_get_localTime));
    Utils.RegisterFunc(L, -2, "deltaTime", new lua_CSFunction(MECTimingWrap._g_get_deltaTime));
    Utils.RegisterFunc(L, -1, "TimeBetweenSlowUpdateCalls", new lua_CSFunction(MECTimingWrap._s_set_TimeBetweenSlowUpdateCalls));
    Utils.RegisterFunc(L, -1, "ProfilerDebugAmount", new lua_CSFunction(MECTimingWrap._s_set_ProfilerDebugAmount));
    Utils.RegisterFunc(L, -1, "UpdateCoroutines", new lua_CSFunction(MECTimingWrap._s_set_UpdateCoroutines));
    Utils.RegisterFunc(L, -1, "FixedUpdateCoroutines", new lua_CSFunction(MECTimingWrap._s_set_FixedUpdateCoroutines));
    Utils.RegisterFunc(L, -1, "LateUpdateCoroutines", new lua_CSFunction(MECTimingWrap._s_set_LateUpdateCoroutines));
    Utils.RegisterFunc(L, -1, "SlowUpdateCoroutines", new lua_CSFunction(MECTimingWrap._s_set_SlowUpdateCoroutines));
    Utils.RegisterFunc(L, -1, "localTime", new lua_CSFunction(MECTimingWrap._s_set_localTime));
    Utils.RegisterFunc(L, -1, "deltaTime", new lua_CSFunction(MECTimingWrap._s_set_deltaTime));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(MECTimingWrap.__CreateInstance), 17, 6, 2);
    Utils.RegisterFunc(L, -4, "RunCoroutine", new lua_CSFunction(MECTimingWrap._m_RunCoroutine_xlua_st_));
    Utils.RegisterFunc(L, -4, "KillCoroutines", new lua_CSFunction(MECTimingWrap._m_KillCoroutines_xlua_st_));
    Utils.RegisterFunc(L, -4, "PauseCoroutines", new lua_CSFunction(MECTimingWrap._m_PauseCoroutines_xlua_st_));
    Utils.RegisterFunc(L, -4, "ResumeCoroutines", new lua_CSFunction(MECTimingWrap._m_ResumeCoroutines_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetInstance", new lua_CSFunction(MECTimingWrap._m_GetInstance_xlua_st_));
    Utils.RegisterFunc(L, -4, "WaitForSeconds", new lua_CSFunction(MECTimingWrap._m_WaitForSeconds_xlua_st_));
    Utils.RegisterFunc(L, -4, "WaitUntilDone", new lua_CSFunction(MECTimingWrap._m_WaitUntilDone_xlua_st_));
    Utils.RegisterFunc(L, -4, "CallDelayed", new lua_CSFunction(MECTimingWrap._m_CallDelayed_xlua_st_));
    Utils.RegisterFunc(L, -4, "CallPeriodically", new lua_CSFunction(MECTimingWrap._m_CallPeriodically_xlua_st_));
    Utils.RegisterFunc(L, -4, "CallPeriodicallyUpdate", new lua_CSFunction(MECTimingWrap._m_CallPeriodicallyUpdate_xlua_st_));
    Utils.RegisterFunc(L, -4, "CallPeriodicallyFixedUpdate", new lua_CSFunction(MECTimingWrap._m_CallPeriodicallyFixedUpdate_xlua_st_));
    Utils.RegisterFunc(L, -4, "CallPeriodicallyAwake", new lua_CSFunction(MECTimingWrap._m_CallPeriodicallyAwake_xlua_st_));
    Utils.RegisterFunc(L, -4, "CallPeriodicallyAwakeWithPrewarm", new lua_CSFunction(MECTimingWrap._m_CallPeriodicallyAwakeWithPrewarm_xlua_st_));
    Utils.RegisterFunc(L, -4, "CallContinuously", new lua_CSFunction(MECTimingWrap._m_CallContinuously_xlua_st_));
    Utils.RegisterFunc(L, -4, "OnPreExecute", new lua_CSFunction(MECTimingWrap._e_OnPreExecute));
    Utils.RegisterObject(L, translator, -4, "WaitForOneFrame", (object) float.NegativeInfinity);
    Utils.RegisterFunc(L, -2, "LocalTime", new lua_CSFunction(MECTimingWrap._g_get_LocalTime));
    Utils.RegisterFunc(L, -2, "DeltaTime", new lua_CSFunction(MECTimingWrap._g_get_DeltaTime));
    Utils.RegisterFunc(L, -2, "MainThread", new lua_CSFunction(MECTimingWrap._g_get_MainThread));
    Utils.RegisterFunc(L, -2, "CurrentCoroutine", new lua_CSFunction(MECTimingWrap._g_get_CurrentCoroutine));
    Utils.RegisterFunc(L, -2, "Instance", new lua_CSFunction(MECTimingWrap._g_get_Instance));
    Utils.RegisterFunc(L, -2, "ReplacementFunction", new lua_CSFunction(MECTimingWrap._g_get_ReplacementFunction));
    Utils.RegisterFunc(L, -1, "Instance", new lua_CSFunction(MECTimingWrap._s_set_Instance));
    Utils.RegisterFunc(L, -1, "ReplacementFunction", new lua_CSFunction(MECTimingWrap._s_set_ReplacementFunction));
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
        Timing o = new Timing();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ArrayIsOutIndex(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool stackPos = ((Timing) objectTranslator.FastGetCSObj(L, 1)).ArrayIsOutIndex((bool[]) objectTranslator.GetObject(L, 2, typeof (bool[])), XLua.LuaDLL.Lua.xlua_tointeger(L, 3));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RunCoroutine_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && objectTranslator.Assignable<IEnumerator<float>>(L, 1))
      {
        CoroutineHandle o = Timing.RunCoroutine((IEnumerator<float>) objectTranslator.GetObject(L, 1, typeof (IEnumerator<float>)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 2 && objectTranslator.Assignable<IEnumerator<float>>(L, 1) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        CoroutineHandle o = Timing.RunCoroutine((IEnumerator<float>) objectTranslator.GetObject(L, 1, typeof (IEnumerator<float>)), XLua.LuaDLL.Lua.lua_tostring(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 2 && objectTranslator.Assignable<IEnumerator<float>>(L, 1) && objectTranslator.Assignable<Segment>(L, 2))
      {
        IEnumerator<float> coroutine = (IEnumerator<float>) objectTranslator.GetObject(L, 1, typeof (IEnumerator<float>));
        Segment v;
        objectTranslator.Get<Segment>(L, 2, out v);
        int num2 = (int) v;
        CoroutineHandle o = Timing.RunCoroutine(coroutine, (Segment) num2);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<IEnumerator<float>>(L, 1))
        {
          if (objectTranslator.Assignable<Segment>(L, 2))
          {
            if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
            {
              if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
                goto label_13;
            }
            IEnumerator<float> coroutine = (IEnumerator<float>) objectTranslator.GetObject(L, 1, typeof (IEnumerator<float>));
            Segment v;
            objectTranslator.Get<Segment>(L, 2, out v);
            string str = XLua.LuaDLL.Lua.lua_tostring(L, 3);
            int num3 = (int) v;
            string tag = str;
            CoroutineHandle o = Timing.RunCoroutine(coroutine, (Segment) num3, tag);
            objectTranslator.Push(L, (object) o);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_13:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.RunCoroutine!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RunCoroutineOnInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Timing csObj = (Timing) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<IEnumerator<float>>(L, 2))
      {
        IEnumerator<float> coroutine = (IEnumerator<float>) objectTranslator.GetObject(L, 2, typeof (IEnumerator<float>));
        CoroutineHandle o = csObj.RunCoroutineOnInstance(coroutine);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && objectTranslator.Assignable<IEnumerator<float>>(L, 2) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
      {
        IEnumerator<float> coroutine = (IEnumerator<float>) objectTranslator.GetObject(L, 2, typeof (IEnumerator<float>));
        string tag = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        CoroutineHandle o = csObj.RunCoroutineOnInstance(coroutine, tag);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && objectTranslator.Assignable<IEnumerator<float>>(L, 2) && objectTranslator.Assignable<Segment>(L, 3))
      {
        IEnumerator<float> coroutine = (IEnumerator<float>) objectTranslator.GetObject(L, 2, typeof (IEnumerator<float>));
        Segment v;
        objectTranslator.Get<Segment>(L, 3, out v);
        CoroutineHandle o = csObj.RunCoroutineOnInstance(coroutine, v);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4)
      {
        if (objectTranslator.Assignable<IEnumerator<float>>(L, 2))
        {
          if (objectTranslator.Assignable<Segment>(L, 3))
          {
            if (!XLua.LuaDLL.Lua.lua_isnil(L, 4))
            {
              if (XLua.LuaDLL.Lua.lua_type(L, 4) != LuaTypes.LUA_TSTRING)
                goto label_13;
            }
            IEnumerator<float> coroutine = (IEnumerator<float>) objectTranslator.GetObject(L, 2, typeof (IEnumerator<float>));
            Segment v;
            objectTranslator.Get<Segment>(L, 3, out v);
            string tag = XLua.LuaDLL.Lua.lua_tostring(L, 4);
            CoroutineHandle o = csObj.RunCoroutineOnInstance(coroutine, v, tag);
            objectTranslator.Push(L, (object) o);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_13:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.RunCoroutineOnInstance!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_KillCoroutines_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 0)
      {
        int num2 = Timing.KillCoroutines();
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 1 && objectTranslator.Assignable<CoroutineHandle>(L, 1))
      {
        CoroutineHandle v;
        objectTranslator.Get<CoroutineHandle>(L, 1, out v);
        int num3 = Timing.KillCoroutines(v);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
      if (num1 == 1)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        int num4 = Timing.KillCoroutines(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num4);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.KillCoroutines!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_KillCoroutinesOnInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Timing csObj = (Timing) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1)
      {
        int num2 = csObj.KillCoroutinesOnInstance();
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 2 && objectTranslator.Assignable<CoroutineHandle>(L, 2))
      {
        CoroutineHandle v;
        objectTranslator.Get<CoroutineHandle>(L, 2, out v);
        int num3 = csObj.KillCoroutinesOnInstance(v);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
      if (num1 == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        string tag = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        int num4 = csObj.KillCoroutinesOnInstance(tag);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num4);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.KillCoroutinesOnInstance!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PauseCoroutines_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 0)
      {
        int num2 = Timing.PauseCoroutines();
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 1 && objectTranslator.Assignable<CoroutineHandle>(L, 1))
      {
        CoroutineHandle v;
        objectTranslator.Get<CoroutineHandle>(L, 1, out v);
        int num3 = Timing.PauseCoroutines(v);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
      if (num1 == 1)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        int num4 = Timing.PauseCoroutines(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num4);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.PauseCoroutines!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PauseCoroutinesOnInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Timing csObj = (Timing) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1)
      {
        int num2 = csObj.PauseCoroutinesOnInstance();
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 2 && objectTranslator.Assignable<CoroutineHandle>(L, 2))
      {
        CoroutineHandle v;
        objectTranslator.Get<CoroutineHandle>(L, 2, out v);
        int num3 = csObj.PauseCoroutinesOnInstance(v);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
      if (num1 == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        string tag = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        int num4 = csObj.PauseCoroutinesOnInstance(tag);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num4);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.PauseCoroutinesOnInstance!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResumeCoroutines_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 0)
      {
        int num2 = Timing.ResumeCoroutines();
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 1 && objectTranslator.Assignable<CoroutineHandle>(L, 1))
      {
        CoroutineHandle v;
        objectTranslator.Get<CoroutineHandle>(L, 1, out v);
        int num3 = Timing.ResumeCoroutines(v);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
      if (num1 == 1)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        int num4 = Timing.ResumeCoroutines(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num4);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.ResumeCoroutines!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResumeCoroutinesOnInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Timing csObj = (Timing) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1)
      {
        int num2 = csObj.ResumeCoroutinesOnInstance();
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 2 && objectTranslator.Assignable<CoroutineHandle>(L, 2))
      {
        CoroutineHandle v;
        objectTranslator.Get<CoroutineHandle>(L, 2, out v);
        int num3 = csObj.ResumeCoroutinesOnInstance(v);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
      if (num1 == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        string tag = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        int num4 = csObj.ResumeCoroutinesOnInstance(tag);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num4);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.ResumeCoroutinesOnInstance!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetInstance_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Timing instance = Timing.GetInstance((byte) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      IntPtr L1 = L;
      Timing o = instance;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WaitForSeconds_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = Timing.WaitForSeconds((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WaitForSecondsOnInstance(IntPtr L)
  {
    try
    {
      float stackPos = ((Timing) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).WaitForSecondsOnInstance((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WaitUntilDone_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<CoroutineHandle>(L, 1))
      {
        CoroutineHandle v;
        objectTranslator.Get<CoroutineHandle>(L, 1, out v);
        float stackPos = Timing.WaitUntilDone(v);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<AsyncOperation>(L, 1))
      {
        float stackPos = Timing.WaitUntilDone((AsyncOperation) objectTranslator.GetObject(L, 1, typeof (AsyncOperation)));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<CustomYieldInstruction>(L, 1))
      {
        float stackPos = Timing.WaitUntilDone((CustomYieldInstruction) objectTranslator.GetObject(L, 1, typeof (CustomYieldInstruction)));
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<CoroutineHandle>(L, 1))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            CoroutineHandle v;
            objectTranslator.Get<CoroutineHandle>(L, 1, out v);
            bool warnOnIssue = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            float stackPos = Timing.WaitUntilDone(v, warnOnIssue);
            XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.WaitUntilDone!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LockCoroutine(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Timing csObj = (Timing) objectTranslator.FastGetCSObj(L, 1);
      CoroutineHandle v1;
      objectTranslator.Get<CoroutineHandle>(L, 2, out v1);
      CoroutineHandle v2;
      objectTranslator.Get<CoroutineHandle>(L, 3, out v2);
      bool stackPos = csObj.LockCoroutine(v1, v2);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnlockCoroutine(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Timing csObj = (Timing) objectTranslator.FastGetCSObj(L, 1);
      CoroutineHandle v1;
      objectTranslator.Get<CoroutineHandle>(L, 2, out v1);
      CoroutineHandle v2;
      objectTranslator.Get<CoroutineHandle>(L, 3, out v2);
      bool stackPos = csObj.UnlockCoroutine(v1, v2);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CallDelayed_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<Action>(L, 2))
      {
        CoroutineHandle o = Timing.CallDelayed((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), objectTranslator.GetDelegate<Action>(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<Action>(L, 2) && objectTranslator.Assignable<GameObject>(L, 3))
      {
        double delay = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        Action action1 = objectTranslator.GetDelegate<Action>(L, 2);
        GameObject gameObject = (GameObject) objectTranslator.GetObject(L, 3, typeof (GameObject));
        Action action2 = action1;
        GameObject cancelWith = gameObject;
        CoroutineHandle o = Timing.CallDelayed((float) delay, action2, cancelWith);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<Segment>(L, 2) && objectTranslator.Assignable<Action>(L, 3))
      {
        double delay = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        Segment v;
        objectTranslator.Get<Segment>(L, 2, out v);
        Action action3 = objectTranslator.GetDelegate<Action>(L, 3);
        int num2 = (int) v;
        Action action4 = action3;
        CoroutineHandle o = Timing.CallDelayed((float) delay, (Segment) num2, action4);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (objectTranslator.Assignable<Segment>(L, 2))
          {
            if (objectTranslator.Assignable<Action>(L, 3))
            {
              if (objectTranslator.Assignable<GameObject>(L, 4))
              {
                double delay = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
                Segment v;
                objectTranslator.Get<Segment>(L, 2, out v);
                Action action5 = objectTranslator.GetDelegate<Action>(L, 3);
                GameObject gameObject1 = (GameObject) objectTranslator.GetObject(L, 4, typeof (GameObject));
                int num3 = (int) v;
                Action action6 = action5;
                GameObject gameObject2 = gameObject1;
                CoroutineHandle o = Timing.CallDelayed((float) delay, (Segment) num3, action6, gameObject2);
                objectTranslator.Push(L, (object) o);
                return 1;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.CallDelayed!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CallDelayedOnInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Timing csObj = (Timing) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
      {
        float delay = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Action action = objectTranslator.GetDelegate<Action>(L, 3);
        CoroutineHandle o = csObj.CallDelayedOnInstance(delay, action);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<GameObject>(L, 4))
      {
        float delay = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Action action = objectTranslator.GetDelegate<Action>(L, 3);
        GameObject cancelWith = (GameObject) objectTranslator.GetObject(L, 4, typeof (GameObject));
        CoroutineHandle o = csObj.CallDelayedOnInstance(delay, action, cancelWith);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Segment>(L, 3) && objectTranslator.Assignable<Action>(L, 4))
      {
        float delay = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Segment v;
        objectTranslator.Get<Segment>(L, 3, out v);
        Action action = objectTranslator.GetDelegate<Action>(L, 4);
        CoroutineHandle o = csObj.CallDelayedOnInstance(delay, v, action);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<Segment>(L, 3))
          {
            if (objectTranslator.Assignable<Action>(L, 4))
            {
              if (objectTranslator.Assignable<GameObject>(L, 5))
              {
                float delay = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
                Segment v;
                objectTranslator.Get<Segment>(L, 3, out v);
                Action action = objectTranslator.GetDelegate<Action>(L, 4);
                GameObject gameObject = (GameObject) objectTranslator.GetObject(L, 5, typeof (GameObject));
                CoroutineHandle o = csObj.CallDelayedOnInstance(delay, v, action, gameObject);
                objectTranslator.Push(L, (object) o);
                return 1;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.CallDelayedOnInstance!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CallPeriodically_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<Action>(L, 4))
      {
        double timeframe = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Action action1 = objectTranslator.GetDelegate<Action>(L, 3);
        Action action2 = objectTranslator.GetDelegate<Action>(L, 4);
        double period = (double) num2;
        Action action3 = action1;
        Action onDone = action2;
        CoroutineHandle o = Timing.CallPeriodically((float) timeframe, (float) period, action3, onDone);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
      {
        double timeframe = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Action action4 = objectTranslator.GetDelegate<Action>(L, 3);
        double period = (double) num3;
        Action action5 = action4;
        CoroutineHandle o = Timing.CallPeriodically((float) timeframe, (float) period, action5);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<Segment>(L, 4) && objectTranslator.Assignable<Action>(L, 5))
      {
        double timeframe = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Action action6 = objectTranslator.GetDelegate<Action>(L, 3);
        Segment v;
        objectTranslator.Get<Segment>(L, 4, out v);
        Action action7 = objectTranslator.GetDelegate<Action>(L, 5);
        double period = (double) num4;
        Action action8 = action6;
        int num5 = (int) v;
        Action onDone = action7;
        CoroutineHandle o = Timing.CallPeriodically((float) timeframe, (float) period, action8, (Segment) num5, onDone);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<Segment>(L, 4))
      {
        double timeframe = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num6 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Action action9 = objectTranslator.GetDelegate<Action>(L, 3);
        Segment v;
        objectTranslator.Get<Segment>(L, 4, out v);
        double period = (double) num6;
        Action action10 = action9;
        int num7 = (int) v;
        CoroutineHandle o = Timing.CallPeriodically((float) timeframe, (float) period, action10, (Segment) num7);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<GameObject>(L, 4) && objectTranslator.Assignable<Segment>(L, 5) && objectTranslator.Assignable<Action>(L, 6))
      {
        double timeframe = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Action action11 = objectTranslator.GetDelegate<Action>(L, 3);
        GameObject gameObject = (GameObject) objectTranslator.GetObject(L, 4, typeof (GameObject));
        Segment v;
        objectTranslator.Get<Segment>(L, 5, out v);
        Action action12 = objectTranslator.GetDelegate<Action>(L, 6);
        double period = (double) num8;
        Action action13 = action11;
        GameObject cancelWith = gameObject;
        int num9 = (int) v;
        Action onDone = action12;
        CoroutineHandle o = Timing.CallPeriodically((float) timeframe, (float) period, action13, cancelWith, (Segment) num9, onDone);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (objectTranslator.Assignable<Action>(L, 3))
            {
              if (objectTranslator.Assignable<GameObject>(L, 4))
              {
                if (objectTranslator.Assignable<Segment>(L, 5))
                {
                  double timeframe = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
                  float num10 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
                  Action action14 = objectTranslator.GetDelegate<Action>(L, 3);
                  GameObject gameObject = (GameObject) objectTranslator.GetObject(L, 4, typeof (GameObject));
                  Segment v;
                  objectTranslator.Get<Segment>(L, 5, out v);
                  double period = (double) num10;
                  Action action15 = action14;
                  GameObject cancelWith = gameObject;
                  int num11 = (int) v;
                  CoroutineHandle o = Timing.CallPeriodically((float) timeframe, (float) period, action15, cancelWith, (Segment) num11);
                  objectTranslator.Push(L, (object) o);
                  return 1;
                }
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.CallPeriodically!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CallPeriodicallyOnInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Timing csObj = (Timing) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action>(L, 5))
      {
        float timeframe = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float period = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Action action = objectTranslator.GetDelegate<Action>(L, 4);
        Action onDone = objectTranslator.GetDelegate<Action>(L, 5);
        CoroutineHandle o = csObj.CallPeriodicallyOnInstance(timeframe, period, action, onDone);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
      {
        float timeframe = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float period = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Action action = objectTranslator.GetDelegate<Action>(L, 4);
        CoroutineHandle o = csObj.CallPeriodicallyOnInstance(timeframe, period, action);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Segment>(L, 5) && objectTranslator.Assignable<Action>(L, 6))
      {
        float timeframe = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float period = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Action action = objectTranslator.GetDelegate<Action>(L, 4);
        Segment v;
        objectTranslator.Get<Segment>(L, 5, out v);
        Action onDone = objectTranslator.GetDelegate<Action>(L, 6);
        CoroutineHandle o = csObj.CallPeriodicallyOnInstance(timeframe, period, action, v, onDone);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Segment>(L, 5))
      {
        float timeframe = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float period = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Action action = objectTranslator.GetDelegate<Action>(L, 4);
        Segment v;
        objectTranslator.Get<Segment>(L, 5, out v);
        CoroutineHandle o = csObj.CallPeriodicallyOnInstance(timeframe, period, action, v);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 7 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<GameObject>(L, 5) && objectTranslator.Assignable<Segment>(L, 6) && objectTranslator.Assignable<Action>(L, 7))
      {
        float timeframe = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float period = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Action action = objectTranslator.GetDelegate<Action>(L, 4);
        GameObject cancelWith = (GameObject) objectTranslator.GetObject(L, 5, typeof (GameObject));
        Segment v;
        objectTranslator.Get<Segment>(L, 6, out v);
        Action onDone = objectTranslator.GetDelegate<Action>(L, 7);
        CoroutineHandle o = csObj.CallPeriodicallyOnInstance(timeframe, period, action, cancelWith, v, onDone);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 6)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (objectTranslator.Assignable<Action>(L, 4))
            {
              if (objectTranslator.Assignable<GameObject>(L, 5))
              {
                if (objectTranslator.Assignable<Segment>(L, 6))
                {
                  float timeframe = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
                  float period = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                  Action action = objectTranslator.GetDelegate<Action>(L, 4);
                  GameObject cancelWith = (GameObject) objectTranslator.GetObject(L, 5, typeof (GameObject));
                  Segment v;
                  objectTranslator.Get<Segment>(L, 6, out v);
                  CoroutineHandle o = csObj.CallPeriodicallyOnInstance(timeframe, period, action, cancelWith, v);
                  objectTranslator.Push(L, (object) o);
                  return 1;
                }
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.CallPeriodicallyOnInstance!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CallPeriodicallyUpdate_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
      {
        double period = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        Action action1 = objectTranslator.GetDelegate<Action>(L, 2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        Action action2 = objectTranslator.GetDelegate<Action>(L, 4);
        Action action3 = action1;
        int num2 = flag ? 1 : 0;
        Action onDone = action2;
        CoroutineHandle o = Timing.CallPeriodicallyUpdate((float) period, action3, num2 != 0, onDone);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        double period = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        Action action4 = objectTranslator.GetDelegate<Action>(L, 2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        Action action5 = action4;
        int num3 = flag ? 1 : 0;
        CoroutineHandle o = Timing.CallPeriodicallyUpdate((float) period, action5, num3 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action>(L, 5))
      {
        double timeFrame = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        Action action6 = objectTranslator.GetDelegate<Action>(L, 4);
        Action action7 = objectTranslator.GetDelegate<Action>(L, 5);
        double period = (double) num4;
        int num5 = flag ? 1 : 0;
        Action action8 = action6;
        Action onDone = action7;
        CoroutineHandle o = Timing.CallPeriodicallyUpdate((float) timeFrame, (float) period, num5 != 0, action8, onDone);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              if (objectTranslator.Assignable<Action>(L, 4))
              {
                double timeFrame = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
                float num6 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
                bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
                Action action9 = objectTranslator.GetDelegate<Action>(L, 4);
                double period = (double) num6;
                int num7 = flag ? 1 : 0;
                Action action10 = action9;
                CoroutineHandle o = Timing.CallPeriodicallyUpdate((float) timeFrame, (float) period, num7 != 0, action10);
                objectTranslator.Push(L, (object) o);
                return 1;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.CallPeriodicallyUpdate!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CallPeriodicallyFixedUpdate_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
      {
        double period = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        Action action1 = objectTranslator.GetDelegate<Action>(L, 2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        Action action2 = objectTranslator.GetDelegate<Action>(L, 4);
        Action action3 = action1;
        int num2 = flag ? 1 : 0;
        Action onDone = action2;
        CoroutineHandle o = Timing.CallPeriodicallyFixedUpdate((float) period, action3, num2 != 0, onDone);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (objectTranslator.Assignable<Action>(L, 2))
          {
            if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              double period = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
              Action action4 = objectTranslator.GetDelegate<Action>(L, 2);
              bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
              Action action5 = action4;
              int num3 = flag ? 1 : 0;
              CoroutineHandle o = Timing.CallPeriodicallyFixedUpdate((float) period, action5, num3 != 0);
              objectTranslator.Push(L, (object) o);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.CallPeriodicallyFixedUpdate!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CallPeriodicallyAwake_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Segment>(L, 5))
      {
        double timeframe = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Action action1 = objectTranslator.GetDelegate<Action>(L, 3);
        Action action2 = objectTranslator.GetDelegate<Action>(L, 4);
        Segment v;
        objectTranslator.Get<Segment>(L, 5, out v);
        double period = (double) num2;
        Action action3 = action1;
        Action onDone = action2;
        int segmen = (int) v;
        CoroutineHandle o = Timing.CallPeriodicallyAwake((float) timeframe, (float) period, action3, onDone, (Segment) segmen);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<Action>(L, 4))
      {
        double timeframe = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Action action4 = objectTranslator.GetDelegate<Action>(L, 3);
        Action action5 = objectTranslator.GetDelegate<Action>(L, 4);
        double period = (double) num3;
        Action action6 = action4;
        Action onDone = action5;
        CoroutineHandle o = Timing.CallPeriodicallyAwake((float) timeframe, (float) period, action6, onDone);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (objectTranslator.Assignable<Action>(L, 3))
            {
              double timeframe = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
              float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
              Action action7 = objectTranslator.GetDelegate<Action>(L, 3);
              double period = (double) num4;
              Action action8 = action7;
              CoroutineHandle o = Timing.CallPeriodicallyAwake((float) timeframe, (float) period, action8);
              objectTranslator.Push(L, (object) o);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.CallPeriodicallyAwake!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CallPeriodicallyAwakeWithPrewarm_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action<CoroutineHandle>>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action>(L, 5) && objectTranslator.Assignable<Segment>(L, 6))
      {
        double timeframe = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Action<CoroutineHandle> action1 = objectTranslator.GetDelegate<Action<CoroutineHandle>>(L, 3);
        Action action2 = objectTranslator.GetDelegate<Action>(L, 4);
        Action action3 = objectTranslator.GetDelegate<Action>(L, 5);
        Segment v;
        objectTranslator.Get<Segment>(L, 6, out v);
        double period = (double) num2;
        Action<CoroutineHandle> handleCallBack = action1;
        Action action4 = action2;
        Action onDone = action3;
        int segmen = (int) v;
        Timing.CallPeriodicallyAwakeWithPrewarm((float) timeframe, (float) period, handleCallBack, action4, onDone, (Segment) segmen);
        return 0;
      }
      if (num1 == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action<CoroutineHandle>>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action>(L, 5))
      {
        double timeframe = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Action<CoroutineHandle> action5 = objectTranslator.GetDelegate<Action<CoroutineHandle>>(L, 3);
        Action action6 = objectTranslator.GetDelegate<Action>(L, 4);
        Action action7 = objectTranslator.GetDelegate<Action>(L, 5);
        double period = (double) num3;
        Action<CoroutineHandle> handleCallBack = action5;
        Action action8 = action6;
        Action onDone = action7;
        Timing.CallPeriodicallyAwakeWithPrewarm((float) timeframe, (float) period, handleCallBack, action8, onDone);
        return 0;
      }
      if (num1 == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (objectTranslator.Assignable<Action<CoroutineHandle>>(L, 3))
            {
              if (objectTranslator.Assignable<Action>(L, 4))
              {
                double timeframe = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
                float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
                Action<CoroutineHandle> action9 = objectTranslator.GetDelegate<Action<CoroutineHandle>>(L, 3);
                Action action10 = objectTranslator.GetDelegate<Action>(L, 4);
                double period = (double) num4;
                Action<CoroutineHandle> handleCallBack = action9;
                Action action11 = action10;
                Timing.CallPeriodicallyAwakeWithPrewarm((float) timeframe, (float) period, handleCallBack, action11);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.CallPeriodicallyAwakeWithPrewarm!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CallContinuously_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<Action>(L, 2) && objectTranslator.Assignable<Action>(L, 3))
      {
        double timeframe = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        Action action1 = objectTranslator.GetDelegate<Action>(L, 2);
        Action action2 = objectTranslator.GetDelegate<Action>(L, 3);
        Action action3 = action1;
        Action onDone = action2;
        CoroutineHandle o = Timing.CallContinuously((float) timeframe, action3, onDone);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<Action>(L, 2))
      {
        CoroutineHandle o = Timing.CallContinuously((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), objectTranslator.GetDelegate<Action>(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<Action>(L, 2) && objectTranslator.Assignable<Segment>(L, 3) && objectTranslator.Assignable<Action>(L, 4))
      {
        double timeframe = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        Action action4 = objectTranslator.GetDelegate<Action>(L, 2);
        Segment v;
        objectTranslator.Get<Segment>(L, 3, out v);
        Action action5 = objectTranslator.GetDelegate<Action>(L, 4);
        Action action6 = action4;
        int timing = (int) v;
        Action onDone = action5;
        CoroutineHandle o = Timing.CallContinuously((float) timeframe, action6, (Segment) timing, onDone);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (objectTranslator.Assignable<Action>(L, 2))
          {
            if (objectTranslator.Assignable<Segment>(L, 3))
            {
              double timeframe = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
              Action action7 = objectTranslator.GetDelegate<Action>(L, 2);
              Segment v;
              objectTranslator.Get<Segment>(L, 3, out v);
              Action action8 = action7;
              int timing = (int) v;
              CoroutineHandle o = Timing.CallContinuously((float) timeframe, action8, (Segment) timing);
              objectTranslator.Push(L, (object) o);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.CallContinuously!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CallContinuouslyOnInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Timing csObj = (Timing) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<Action>(L, 4))
      {
        float timeframe = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Action action = objectTranslator.GetDelegate<Action>(L, 3);
        Action onDone = objectTranslator.GetDelegate<Action>(L, 4);
        CoroutineHandle o = csObj.CallContinuouslyOnInstance(timeframe, action, onDone);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
      {
        float timeframe = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Action action = objectTranslator.GetDelegate<Action>(L, 3);
        CoroutineHandle o = csObj.CallContinuouslyOnInstance(timeframe, action);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<Segment>(L, 4) && objectTranslator.Assignable<Action>(L, 5))
      {
        float timeframe = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Action action = objectTranslator.GetDelegate<Action>(L, 3);
        Segment v;
        objectTranslator.Get<Segment>(L, 4, out v);
        Action onDone = objectTranslator.GetDelegate<Action>(L, 5);
        CoroutineHandle o = csObj.CallContinuouslyOnInstance(timeframe, action, v, onDone);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<Action>(L, 3))
          {
            if (objectTranslator.Assignable<Segment>(L, 4))
            {
              float timeframe = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
              Action action = objectTranslator.GetDelegate<Action>(L, 3);
              Segment v;
              objectTranslator.Get<Segment>(L, 4, out v);
              CoroutineHandle o = csObj.CallContinuouslyOnInstance(timeframe, action, v);
              objectTranslator.Push(L, (object) o);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.CallContinuouslyOnInstance!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LocalTime(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Timing.LocalTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DeltaTime(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Timing.DeltaTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MainThread(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Timing.MainThread);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CurrentCoroutine(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Timing.CurrentCoroutine);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_currentCoroutine(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Timing csObj = (Timing) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.currentCoroutine);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Instance(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Timing.Instance);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TimeBetweenSlowUpdateCalls(IntPtr L)
  {
    try
    {
      Timing csObj = (Timing) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.TimeBetweenSlowUpdateCalls);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ProfilerDebugAmount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Timing csObj = (Timing) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ProfilerDebugAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UpdateCoroutines(IntPtr L)
  {
    try
    {
      Timing csObj = (Timing) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.UpdateCoroutines);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FixedUpdateCoroutines(IntPtr L)
  {
    try
    {
      Timing csObj = (Timing) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FixedUpdateCoroutines);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LateUpdateCoroutines(IntPtr L)
  {
    try
    {
      Timing csObj = (Timing) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LateUpdateCoroutines);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SlowUpdateCoroutines(IntPtr L)
  {
    try
    {
      Timing csObj = (Timing) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SlowUpdateCoroutines);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_localTime(IntPtr L)
  {
    try
    {
      Timing csObj = (Timing) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.localTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_deltaTime(IntPtr L)
  {
    try
    {
      Timing csObj = (Timing) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.deltaTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ReplacementFunction(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Timing.ReplacementFunction);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Instance(IntPtr L)
  {
    try
    {
      Timing.Instance = (Timing) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (Timing));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TimeBetweenSlowUpdateCalls(IntPtr L)
  {
    try
    {
      ((Timing) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TimeBetweenSlowUpdateCalls = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ProfilerDebugAmount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Timing csObj = (Timing) objectTranslator.FastGetCSObj(L, 1);
      DebugInfoType v;
      objectTranslator.Get<DebugInfoType>(L, 2, out v);
      csObj.ProfilerDebugAmount = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UpdateCoroutines(IntPtr L)
  {
    try
    {
      ((Timing) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateCoroutines = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_FixedUpdateCoroutines(IntPtr L)
  {
    try
    {
      ((Timing) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FixedUpdateCoroutines = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LateUpdateCoroutines(IntPtr L)
  {
    try
    {
      ((Timing) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateUpdateCoroutines = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SlowUpdateCoroutines(IntPtr L)
  {
    try
    {
      ((Timing) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SlowUpdateCoroutines = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_localTime(IntPtr L)
  {
    try
    {
      ((Timing) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).localTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_deltaTime(IntPtr L)
  {
    try
    {
      ((Timing) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).deltaTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ReplacementFunction(IntPtr L)
  {
    try
    {
      Timing.ReplacementFunction = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Func<IEnumerator<float>, CoroutineHandle, IEnumerator<float>>>(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_OnPreExecute(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      IntPtr L1 = L;
      Action action = objectTranslator.GetDelegate<Action>(L1, 2);
      if (action == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#2 need System.Action!");
      if (num == 2 && XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "+"))
      {
        Timing.OnPreExecute += action;
        return 0;
      }
      if (num == 2)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "-"))
        {
          Timing.OnPreExecute -= action;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MEC.Timing.OnPreExecute!");
  }
}
