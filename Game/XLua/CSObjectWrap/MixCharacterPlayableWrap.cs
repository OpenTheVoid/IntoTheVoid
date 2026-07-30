// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.MixCharacterPlayableWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class MixCharacterPlayableWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (MixCharacterPlayable);
    Utils.BeginObjectRegister(type, L, translator, 0, 25, 3, 0);
    Utils.RegisterFunc(L, -3, "LoadConfiguration", new lua_CSFunction(MixCharacterPlayableWrap._m_LoadConfiguration));
    Utils.RegisterFunc(L, -3, "SetCameraParameter", new lua_CSFunction(MixCharacterPlayableWrap._m_SetCameraParameter));
    Utils.RegisterFunc(L, -3, "SetParameter", new lua_CSFunction(MixCharacterPlayableWrap._m_SetParameter));
    Utils.RegisterFunc(L, -3, "SetState", new lua_CSFunction(MixCharacterPlayableWrap._m_SetState));
    Utils.RegisterFunc(L, -3, "SetStateInLayer", new lua_CSFunction(MixCharacterPlayableWrap._m_SetStateInLayer));
    Utils.RegisterFunc(L, -3, "Log", new lua_CSFunction(MixCharacterPlayableWrap._m_Log));
    Utils.RegisterFunc(L, -3, "LogWarning", new lua_CSFunction(MixCharacterPlayableWrap._m_LogWarning));
    Utils.RegisterFunc(L, -3, "LogError", new lua_CSFunction(MixCharacterPlayableWrap._m_LogError));
    Utils.RegisterFunc(L, -3, "SetLayerWeight", new lua_CSFunction(MixCharacterPlayableWrap._m_SetLayerWeight));
    Utils.RegisterFunc(L, -3, "GetParameter", new lua_CSFunction(MixCharacterPlayableWrap._m_GetParameter));
    Utils.RegisterFunc(L, -3, "IsLayerTransitioning", new lua_CSFunction(MixCharacterPlayableWrap._m_IsLayerTransitioning));
    Utils.RegisterFunc(L, -3, "GetLayerCurrentState", new lua_CSFunction(MixCharacterPlayableWrap._m_GetLayerCurrentState));
    Utils.RegisterFunc(L, -3, "StopLayerTransitions", new lua_CSFunction(MixCharacterPlayableWrap._m_StopLayerTransitions));
    Utils.RegisterFunc(L, -3, "ResetDefaultState", new lua_CSFunction(MixCharacterPlayableWrap._m_ResetDefaultState));
    Utils.RegisterFunc(L, -3, "ForceSetDefaultState", new lua_CSFunction(MixCharacterPlayableWrap._m_ForceSetDefaultState));
    Utils.RegisterFunc(L, -3, "Update", new lua_CSFunction(MixCharacterPlayableWrap._m_Update));
    Utils.RegisterFunc(L, -3, "Play", new lua_CSFunction(MixCharacterPlayableWrap._m_Play));
    Utils.RegisterFunc(L, -3, "Stop", new lua_CSFunction(MixCharacterPlayableWrap._m_Stop));
    Utils.RegisterFunc(L, -3, "OnDestroy", new lua_CSFunction(MixCharacterPlayableWrap._m_OnDestroy));
    Utils.RegisterFunc(L, -3, "SaveCurrentState", new lua_CSFunction(MixCharacterPlayableWrap._m_SaveCurrentState));
    Utils.RegisterFunc(L, -3, "RestoreState", new lua_CSFunction(MixCharacterPlayableWrap._m_RestoreState));
    Utils.RegisterFunc(L, -3, "OnStateChanged", new lua_CSFunction(MixCharacterPlayableWrap._e_OnStateChanged));
    Utils.RegisterFunc(L, -3, "OnTransitionStarted", new lua_CSFunction(MixCharacterPlayableWrap._e_OnTransitionStarted));
    Utils.RegisterFunc(L, -3, "OnAllClipsLoaded", new lua_CSFunction(MixCharacterPlayableWrap._e_OnAllClipsLoaded));
    Utils.RegisterFunc(L, -3, "OnClipLoadError", new lua_CSFunction(MixCharacterPlayableWrap._e_OnClipLoadError));
    Utils.RegisterFunc(L, -2, "IsPlaying", new lua_CSFunction(MixCharacterPlayableWrap._g_get_IsPlaying));
    Utils.RegisterFunc(L, -2, "IsInitialized", new lua_CSFunction(MixCharacterPlayableWrap._g_get_IsInitialized));
    Utils.RegisterFunc(L, -2, "CurrentState", new lua_CSFunction(MixCharacterPlayableWrap._g_get_CurrentState));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(MixCharacterPlayableWrap.__CreateInstance), 2, 0, 0);
    Utils.RegisterObject(L, translator, -4, "BaseLayer", (object) "Base Layer");
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && objectTranslator.Assignable<Animator>(L, 2) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
      {
        MixCharacterPlayable o = new MixCharacterPlayable((Animator) objectTranslator.GetObject(L, 2, typeof (Animator)), XLua.LuaDLL.Lua.lua_tostring(L, 3));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<Animator>(L, 2))
        {
          MixCharacterPlayable o = new MixCharacterPlayable((Animator) objectTranslator.GetObject(L, 2, typeof (Animator)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MixCharacterPlayable constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadConfiguration(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MixCharacterPlayable csObj = (MixCharacterPlayable) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<MixAnimationConfig>(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        MixAnimationConfig config = (MixAnimationConfig) objectTranslator.GetObject(L, 3, typeof (MixAnimationConfig));
        bool preserveState = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        Action switchEndCallback = objectTranslator.GetDelegate<Action>(L, 5);
        csObj.LoadConfiguration(resID, config, preserveState, switchEndCallback);
        return 0;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<MixAnimationConfig>(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        MixAnimationConfig config = (MixAnimationConfig) objectTranslator.GetObject(L, 3, typeof (MixAnimationConfig));
        bool preserveState = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        csObj.LoadConfiguration(resID, config, preserveState);
        return 0;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<MixAnimationConfig>(L, 3))
          {
            int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
            MixAnimationConfig config = (MixAnimationConfig) objectTranslator.GetObject(L, 3, typeof (MixAnimationConfig));
            csObj.LoadConfiguration(resID, config);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MixCharacterPlayable.LoadConfiguration!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCameraParameter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MixCharacterPlayable) objectTranslator.FastGetCSObj(L, 1)).SetCameraParameter(XLua.LuaDLL.Lua.lua_tostring(L, 2), objectTranslator.GetObject(L, 3, typeof (object)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetParameter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MixCharacterPlayable) objectTranslator.FastGetCSObj(L, 1)).SetParameter(XLua.LuaDLL.Lua.lua_tostring(L, 2), objectTranslator.GetObject(L, 3, typeof (object)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetState(IntPtr L)
  {
    try
    {
      MixCharacterPlayable csObj = (MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool immediate = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        csObj.SetState(stateName, immediate);
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.SetState(stateName);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MixCharacterPlayable.SetState!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetStateInLayer(IntPtr L)
  {
    try
    {
      MixCharacterPlayable csObj = (MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        string layerName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        bool immediate = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        csObj.SetStateInLayer(layerName, stateName, immediate);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        string layerName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        csObj.SetStateInLayer(layerName, stateName);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MixCharacterPlayable.SetStateInLayer!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Log(IntPtr L)
  {
    try
    {
      ((MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Log(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LogWarning(IntPtr L)
  {
    try
    {
      ((MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LogWarning(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LogError(IntPtr L)
  {
    try
    {
      ((MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LogError(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLayerWeight(IntPtr L)
  {
    try
    {
      MixCharacterPlayable csObj = (MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      string layerName = str;
      double weight = (double) num;
      csObj.SetLayerWeight(layerName, (float) weight);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetParameter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      object parameter = ((MixCharacterPlayable) objectTranslator.FastGetCSObj(L, 1)).GetParameter(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.PushAny(L, parameter);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsLayerTransitioning(IntPtr L)
  {
    try
    {
      bool stackPos = ((MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsLayerTransitioning(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLayerCurrentState(IntPtr L)
  {
    try
    {
      string layerCurrentState = ((MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetLayerCurrentState(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, layerCurrentState);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StopLayerTransitions(IntPtr L)
  {
    try
    {
      ((MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopLayerTransitions(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetDefaultState(IntPtr L)
  {
    try
    {
      ((MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetDefaultState();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ForceSetDefaultState(IntPtr L)
  {
    try
    {
      MixCharacterPlayable csObj = (MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.ForceSetDefaultState(stateName);
        return 0;
      }
      if (num == 1)
      {
        csObj.ForceSetDefaultState();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MixCharacterPlayable.ForceSetDefaultState!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Update(IntPtr L)
  {
    try
    {
      ((MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Play(IntPtr L)
  {
    try
    {
      ((MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Play();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Stop(IntPtr L)
  {
    try
    {
      ((MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Stop();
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
      ((MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDestroy();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SaveCurrentState(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MixCharacterPlayable.AnimationStateSnapshot o = ((MixCharacterPlayable) objectTranslator.FastGetCSObj(L, 1)).SaveCurrentState();
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RestoreState(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MixCharacterPlayable csObj = (MixCharacterPlayable) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<MixCharacterPlayable.AnimationStateSnapshot>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        MixCharacterPlayable.AnimationStateSnapshot snapshot = (MixCharacterPlayable.AnimationStateSnapshot) objectTranslator.GetObject(L, 2, typeof (MixCharacterPlayable.AnimationStateSnapshot));
        bool preserveParameters = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        csObj.RestoreState(snapshot, preserveParameters);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<MixCharacterPlayable.AnimationStateSnapshot>(L, 2))
        {
          MixCharacterPlayable.AnimationStateSnapshot snapshot = (MixCharacterPlayable.AnimationStateSnapshot) objectTranslator.GetObject(L, 2, typeof (MixCharacterPlayable.AnimationStateSnapshot));
          csObj.RestoreState(snapshot);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MixCharacterPlayable.RestoreState!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsPlaying(IntPtr L)
  {
    try
    {
      MixCharacterPlayable csObj = (MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsPlaying);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsInitialized(IntPtr L)
  {
    try
    {
      MixCharacterPlayable csObj = (MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsInitialized);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CurrentState(IntPtr L)
  {
    try
    {
      MixCharacterPlayable csObj = (MixCharacterPlayable) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.CurrentState);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_OnStateChanged(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      MixCharacterPlayable csObj = (MixCharacterPlayable) objectTranslator.FastGetCSObj(L, 1);
      Action<string> action = objectTranslator.GetDelegate<Action<string>>(L, 3);
      if (action == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#3 need System.Action<string>!");
      if (num == 3)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "+"))
        {
          csObj.OnStateChanged += action;
          return 0;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "-"))
        {
          csObj.OnStateChanged -= action;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MixCharacterPlayable.OnStateChanged!");
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_OnTransitionStarted(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      MixCharacterPlayable csObj = (MixCharacterPlayable) objectTranslator.FastGetCSObj(L, 1);
      Action<string, string> action = objectTranslator.GetDelegate<Action<string, string>>(L, 3);
      if (action == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#3 need System.Action<string, string>!");
      if (num == 3)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "+"))
        {
          csObj.OnTransitionStarted += action;
          return 0;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "-"))
        {
          csObj.OnTransitionStarted -= action;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MixCharacterPlayable.OnTransitionStarted!");
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_OnAllClipsLoaded(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      MixCharacterPlayable csObj = (MixCharacterPlayable) objectTranslator.FastGetCSObj(L, 1);
      Action action = objectTranslator.GetDelegate<Action>(L, 3);
      if (action == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#3 need System.Action!");
      if (num == 3)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "+"))
        {
          csObj.OnAllClipsLoaded += action;
          return 0;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "-"))
        {
          csObj.OnAllClipsLoaded -= action;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MixCharacterPlayable.OnAllClipsLoaded!");
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_OnClipLoadError(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      MixCharacterPlayable csObj = (MixCharacterPlayable) objectTranslator.FastGetCSObj(L, 1);
      Action<string> action = objectTranslator.GetDelegate<Action<string>>(L, 3);
      if (action == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#3 need System.Action<string>!");
      if (num == 3)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "+"))
        {
          csObj.OnClipLoadError += action;
          return 0;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "-"))
        {
          csObj.OnClipLoadError -= action;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to MixCharacterPlayable.OnClipLoadError!");
    return 0;
  }
}
