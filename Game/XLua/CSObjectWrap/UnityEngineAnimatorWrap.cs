// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineAnimatorWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineAnimatorWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Animator);
    Utils.BeginObjectRegister(type, L, translator, 0, 55, 44, 20);
    Utils.RegisterFunc(L, -3, "GetFloat", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetFloat));
    Utils.RegisterFunc(L, -3, "SetFloat", new lua_CSFunction(UnityEngineAnimatorWrap._m_SetFloat));
    Utils.RegisterFunc(L, -3, "GetBool", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetBool));
    Utils.RegisterFunc(L, -3, "SetBool", new lua_CSFunction(UnityEngineAnimatorWrap._m_SetBool));
    Utils.RegisterFunc(L, -3, "GetInteger", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetInteger));
    Utils.RegisterFunc(L, -3, "SetInteger", new lua_CSFunction(UnityEngineAnimatorWrap._m_SetInteger));
    Utils.RegisterFunc(L, -3, "SetTrigger", new lua_CSFunction(UnityEngineAnimatorWrap._m_SetTrigger));
    Utils.RegisterFunc(L, -3, "ResetTrigger", new lua_CSFunction(UnityEngineAnimatorWrap._m_ResetTrigger));
    Utils.RegisterFunc(L, -3, "IsParameterControlledByCurve", new lua_CSFunction(UnityEngineAnimatorWrap._m_IsParameterControlledByCurve));
    Utils.RegisterFunc(L, -3, "GetIKPosition", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetIKPosition));
    Utils.RegisterFunc(L, -3, "SetIKPosition", new lua_CSFunction(UnityEngineAnimatorWrap._m_SetIKPosition));
    Utils.RegisterFunc(L, -3, "GetIKRotation", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetIKRotation));
    Utils.RegisterFunc(L, -3, "SetIKRotation", new lua_CSFunction(UnityEngineAnimatorWrap._m_SetIKRotation));
    Utils.RegisterFunc(L, -3, "GetIKPositionWeight", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetIKPositionWeight));
    Utils.RegisterFunc(L, -3, "SetIKPositionWeight", new lua_CSFunction(UnityEngineAnimatorWrap._m_SetIKPositionWeight));
    Utils.RegisterFunc(L, -3, "GetIKRotationWeight", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetIKRotationWeight));
    Utils.RegisterFunc(L, -3, "SetIKRotationWeight", new lua_CSFunction(UnityEngineAnimatorWrap._m_SetIKRotationWeight));
    Utils.RegisterFunc(L, -3, "GetIKHintPosition", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetIKHintPosition));
    Utils.RegisterFunc(L, -3, "SetIKHintPosition", new lua_CSFunction(UnityEngineAnimatorWrap._m_SetIKHintPosition));
    Utils.RegisterFunc(L, -3, "GetIKHintPositionWeight", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetIKHintPositionWeight));
    Utils.RegisterFunc(L, -3, "SetIKHintPositionWeight", new lua_CSFunction(UnityEngineAnimatorWrap._m_SetIKHintPositionWeight));
    Utils.RegisterFunc(L, -3, "SetLookAtPosition", new lua_CSFunction(UnityEngineAnimatorWrap._m_SetLookAtPosition));
    Utils.RegisterFunc(L, -3, "SetLookAtWeight", new lua_CSFunction(UnityEngineAnimatorWrap._m_SetLookAtWeight));
    Utils.RegisterFunc(L, -3, "SetBoneLocalRotation", new lua_CSFunction(UnityEngineAnimatorWrap._m_SetBoneLocalRotation));
    Utils.RegisterFunc(L, -3, "GetBehaviours", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetBehaviours));
    Utils.RegisterFunc(L, -3, "GetLayerName", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetLayerName));
    Utils.RegisterFunc(L, -3, "GetLayerIndex", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetLayerIndex));
    Utils.RegisterFunc(L, -3, "GetLayerWeight", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetLayerWeight));
    Utils.RegisterFunc(L, -3, "SetLayerWeight", new lua_CSFunction(UnityEngineAnimatorWrap._m_SetLayerWeight));
    Utils.RegisterFunc(L, -3, "GetCurrentAnimatorStateInfo", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetCurrentAnimatorStateInfo));
    Utils.RegisterFunc(L, -3, "GetNextAnimatorStateInfo", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetNextAnimatorStateInfo));
    Utils.RegisterFunc(L, -3, "GetAnimatorTransitionInfo", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetAnimatorTransitionInfo));
    Utils.RegisterFunc(L, -3, "GetCurrentAnimatorClipInfoCount", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetCurrentAnimatorClipInfoCount));
    Utils.RegisterFunc(L, -3, "GetNextAnimatorClipInfoCount", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetNextAnimatorClipInfoCount));
    Utils.RegisterFunc(L, -3, "GetCurrentAnimatorClipInfo", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetCurrentAnimatorClipInfo));
    Utils.RegisterFunc(L, -3, "GetNextAnimatorClipInfo", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetNextAnimatorClipInfo));
    Utils.RegisterFunc(L, -3, "IsInTransition", new lua_CSFunction(UnityEngineAnimatorWrap._m_IsInTransition));
    Utils.RegisterFunc(L, -3, "GetParameter", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetParameter));
    Utils.RegisterFunc(L, -3, "MatchTarget", new lua_CSFunction(UnityEngineAnimatorWrap._m_MatchTarget));
    Utils.RegisterFunc(L, -3, "InterruptMatchTarget", new lua_CSFunction(UnityEngineAnimatorWrap._m_InterruptMatchTarget));
    Utils.RegisterFunc(L, -3, "CrossFadeInFixedTime", new lua_CSFunction(UnityEngineAnimatorWrap._m_CrossFadeInFixedTime));
    Utils.RegisterFunc(L, -3, "WriteDefaultValues", new lua_CSFunction(UnityEngineAnimatorWrap._m_WriteDefaultValues));
    Utils.RegisterFunc(L, -3, "CrossFade", new lua_CSFunction(UnityEngineAnimatorWrap._m_CrossFade));
    Utils.RegisterFunc(L, -3, "PlayInFixedTime", new lua_CSFunction(UnityEngineAnimatorWrap._m_PlayInFixedTime));
    Utils.RegisterFunc(L, -3, "Play", new lua_CSFunction(UnityEngineAnimatorWrap._m_Play));
    Utils.RegisterFunc(L, -3, "SetTarget", new lua_CSFunction(UnityEngineAnimatorWrap._m_SetTarget));
    Utils.RegisterFunc(L, -3, "GetBoneTransform", new lua_CSFunction(UnityEngineAnimatorWrap._m_GetBoneTransform));
    Utils.RegisterFunc(L, -3, "StartPlayback", new lua_CSFunction(UnityEngineAnimatorWrap._m_StartPlayback));
    Utils.RegisterFunc(L, -3, "StopPlayback", new lua_CSFunction(UnityEngineAnimatorWrap._m_StopPlayback));
    Utils.RegisterFunc(L, -3, "StartRecording", new lua_CSFunction(UnityEngineAnimatorWrap._m_StartRecording));
    Utils.RegisterFunc(L, -3, "StopRecording", new lua_CSFunction(UnityEngineAnimatorWrap._m_StopRecording));
    Utils.RegisterFunc(L, -3, "HasState", new lua_CSFunction(UnityEngineAnimatorWrap._m_HasState));
    Utils.RegisterFunc(L, -3, "Update", new lua_CSFunction(UnityEngineAnimatorWrap._m_Update));
    Utils.RegisterFunc(L, -3, "Rebind", new lua_CSFunction(UnityEngineAnimatorWrap._m_Rebind));
    Utils.RegisterFunc(L, -3, "ApplyBuiltinRootMotion", new lua_CSFunction(UnityEngineAnimatorWrap._m_ApplyBuiltinRootMotion));
    Utils.RegisterFunc(L, -2, "isOptimizable", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_isOptimizable));
    Utils.RegisterFunc(L, -2, "isHuman", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_isHuman));
    Utils.RegisterFunc(L, -2, "hasRootMotion", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_hasRootMotion));
    Utils.RegisterFunc(L, -2, "humanScale", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_humanScale));
    Utils.RegisterFunc(L, -2, "isInitialized", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_isInitialized));
    Utils.RegisterFunc(L, -2, "deltaPosition", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_deltaPosition));
    Utils.RegisterFunc(L, -2, "deltaRotation", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_deltaRotation));
    Utils.RegisterFunc(L, -2, "velocity", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_velocity));
    Utils.RegisterFunc(L, -2, "angularVelocity", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_angularVelocity));
    Utils.RegisterFunc(L, -2, "rootPosition", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_rootPosition));
    Utils.RegisterFunc(L, -2, "rootRotation", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_rootRotation));
    Utils.RegisterFunc(L, -2, "applyRootMotion", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_applyRootMotion));
    Utils.RegisterFunc(L, -2, "updateMode", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_updateMode));
    Utils.RegisterFunc(L, -2, "hasTransformHierarchy", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_hasTransformHierarchy));
    Utils.RegisterFunc(L, -2, "gravityWeight", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_gravityWeight));
    Utils.RegisterFunc(L, -2, "bodyPosition", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_bodyPosition));
    Utils.RegisterFunc(L, -2, "bodyRotation", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_bodyRotation));
    Utils.RegisterFunc(L, -2, "stabilizeFeet", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_stabilizeFeet));
    Utils.RegisterFunc(L, -2, "layerCount", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_layerCount));
    Utils.RegisterFunc(L, -2, "parameters", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_parameters));
    Utils.RegisterFunc(L, -2, "parameterCount", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_parameterCount));
    Utils.RegisterFunc(L, -2, "feetPivotActive", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_feetPivotActive));
    Utils.RegisterFunc(L, -2, "pivotWeight", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_pivotWeight));
    Utils.RegisterFunc(L, -2, "pivotPosition", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_pivotPosition));
    Utils.RegisterFunc(L, -2, "isMatchingTarget", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_isMatchingTarget));
    Utils.RegisterFunc(L, -2, "speed", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_speed));
    Utils.RegisterFunc(L, -2, "targetPosition", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_targetPosition));
    Utils.RegisterFunc(L, -2, "targetRotation", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_targetRotation));
    Utils.RegisterFunc(L, -2, "cullingMode", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_cullingMode));
    Utils.RegisterFunc(L, -2, "playbackTime", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_playbackTime));
    Utils.RegisterFunc(L, -2, "recorderStartTime", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_recorderStartTime));
    Utils.RegisterFunc(L, -2, "recorderStopTime", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_recorderStopTime));
    Utils.RegisterFunc(L, -2, "recorderMode", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_recorderMode));
    Utils.RegisterFunc(L, -2, "runtimeAnimatorController", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_runtimeAnimatorController));
    Utils.RegisterFunc(L, -2, "hasBoundPlayables", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_hasBoundPlayables));
    Utils.RegisterFunc(L, -2, "avatar", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_avatar));
    Utils.RegisterFunc(L, -2, "playableGraph", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_playableGraph));
    Utils.RegisterFunc(L, -2, "layersAffectMassCenter", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_layersAffectMassCenter));
    Utils.RegisterFunc(L, -2, "leftFeetBottomHeight", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_leftFeetBottomHeight));
    Utils.RegisterFunc(L, -2, "rightFeetBottomHeight", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_rightFeetBottomHeight));
    Utils.RegisterFunc(L, -2, "logWarnings", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_logWarnings));
    Utils.RegisterFunc(L, -2, "fireEvents", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_fireEvents));
    Utils.RegisterFunc(L, -2, "keepAnimatorStateOnDisable", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_keepAnimatorStateOnDisable));
    Utils.RegisterFunc(L, -2, "writeDefaultValuesOnDisable", new lua_CSFunction(UnityEngineAnimatorWrap._g_get_writeDefaultValuesOnDisable));
    Utils.RegisterFunc(L, -1, "rootPosition", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_rootPosition));
    Utils.RegisterFunc(L, -1, "rootRotation", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_rootRotation));
    Utils.RegisterFunc(L, -1, "applyRootMotion", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_applyRootMotion));
    Utils.RegisterFunc(L, -1, "updateMode", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_updateMode));
    Utils.RegisterFunc(L, -1, "bodyPosition", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_bodyPosition));
    Utils.RegisterFunc(L, -1, "bodyRotation", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_bodyRotation));
    Utils.RegisterFunc(L, -1, "stabilizeFeet", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_stabilizeFeet));
    Utils.RegisterFunc(L, -1, "feetPivotActive", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_feetPivotActive));
    Utils.RegisterFunc(L, -1, "speed", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_speed));
    Utils.RegisterFunc(L, -1, "cullingMode", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_cullingMode));
    Utils.RegisterFunc(L, -1, "playbackTime", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_playbackTime));
    Utils.RegisterFunc(L, -1, "recorderStartTime", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_recorderStartTime));
    Utils.RegisterFunc(L, -1, "recorderStopTime", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_recorderStopTime));
    Utils.RegisterFunc(L, -1, "runtimeAnimatorController", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_runtimeAnimatorController));
    Utils.RegisterFunc(L, -1, "avatar", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_avatar));
    Utils.RegisterFunc(L, -1, "layersAffectMassCenter", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_layersAffectMassCenter));
    Utils.RegisterFunc(L, -1, "logWarnings", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_logWarnings));
    Utils.RegisterFunc(L, -1, "fireEvents", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_fireEvents));
    Utils.RegisterFunc(L, -1, "keepAnimatorStateOnDisable", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_keepAnimatorStateOnDisable));
    Utils.RegisterFunc(L, -1, "writeDefaultValuesOnDisable", new lua_CSFunction(UnityEngineAnimatorWrap._s_set_writeDefaultValuesOnDisable));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineAnimatorWrap.__CreateInstance), 2, 0, 0);
    Utils.RegisterFunc(L, -4, "StringToHash", new lua_CSFunction(UnityEngineAnimatorWrap._m_StringToHash_xlua_st_));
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
        Animator o = new Animator();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetFloat(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int id = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float stackPos = csObj.GetFloat(id);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float stackPos = csObj.GetFloat(name);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.GetFloat!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetFloat(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int id = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        csObj.SetFloat(id, num2);
        return 0;
      }
      if (num1 == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        int id = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float dampTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float deltaTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        csObj.SetFloat(id, num3, dampTime, deltaTime);
        return 0;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        csObj.SetFloat(name, num4);
        return 0;
      }
      if (num1 == 5)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_14;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
            {
              string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
              float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
              float dampTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
              float deltaTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
              csObj.SetFloat(name, num5, dampTime, deltaTime);
              return 0;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_14:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.SetFloat!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBool(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int id = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        bool stackPos = csObj.GetBool(id);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool stackPos = csObj.GetBool(name);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.GetBool!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetBool(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int id = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        csObj.SetBool(id, flag);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
          csObj.SetBool(name, flag);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.SetBool!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetInteger(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int id = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int integer = csObj.GetInteger(id);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, integer);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        int integer = csObj.GetInteger(name);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, integer);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.GetInteger!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetInteger(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int id = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        csObj.SetInteger(id, num2);
        return 0;
      }
      if (num1 == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
          csObj.SetInteger(name, num3);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.SetInteger!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTrigger(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int id = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        csObj.SetTrigger(id);
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.SetTrigger(name);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.SetTrigger!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetTrigger(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int id = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        csObj.ResetTrigger(id);
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.ResetTrigger(name);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.ResetTrigger!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsParameterControlledByCurve(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int id = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        bool stackPos = csObj.IsParameterControlledByCurve(id);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool stackPos = csObj.IsParameterControlledByCurve(name);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.IsParameterControlledByCurve!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIKPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      AvatarIKGoal v;
      objectTranslator.Get<AvatarIKGoal>(L, 2, out v);
      Vector3 ikPosition = csObj.GetIKPosition(v);
      objectTranslator.PushUnityEngineVector3(L, ikPosition);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetIKPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      AvatarIKGoal v;
      objectTranslator.Get<AvatarIKGoal>(L, 2, out v);
      Vector3 val;
      objectTranslator.Get(L, 3, out val);
      csObj.SetIKPosition(v, val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIKRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      AvatarIKGoal v;
      objectTranslator.Get<AvatarIKGoal>(L, 2, out v);
      Quaternion ikRotation = csObj.GetIKRotation(v);
      objectTranslator.PushUnityEngineQuaternion(L, ikRotation);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetIKRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      AvatarIKGoal v;
      objectTranslator.Get<AvatarIKGoal>(L, 2, out v);
      Quaternion val;
      objectTranslator.Get(L, 3, out val);
      csObj.SetIKRotation(v, val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIKPositionWeight(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      AvatarIKGoal v;
      objectTranslator.Get<AvatarIKGoal>(L, 2, out v);
      float ikPositionWeight = csObj.GetIKPositionWeight(v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) ikPositionWeight);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetIKPositionWeight(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      AvatarIKGoal v;
      objectTranslator.Get<AvatarIKGoal>(L, 2, out v);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      csObj.SetIKPositionWeight(v, num);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIKRotationWeight(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      AvatarIKGoal v;
      objectTranslator.Get<AvatarIKGoal>(L, 2, out v);
      float ikRotationWeight = csObj.GetIKRotationWeight(v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) ikRotationWeight);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetIKRotationWeight(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      AvatarIKGoal v;
      objectTranslator.Get<AvatarIKGoal>(L, 2, out v);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      csObj.SetIKRotationWeight(v, num);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIKHintPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      AvatarIKHint v;
      objectTranslator.Get<AvatarIKHint>(L, 2, out v);
      Vector3 ikHintPosition = csObj.GetIKHintPosition(v);
      objectTranslator.PushUnityEngineVector3(L, ikHintPosition);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetIKHintPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      AvatarIKHint v;
      objectTranslator.Get<AvatarIKHint>(L, 2, out v);
      Vector3 val;
      objectTranslator.Get(L, 3, out val);
      csObj.SetIKHintPosition(v, val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIKHintPositionWeight(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      AvatarIKHint v;
      objectTranslator.Get<AvatarIKHint>(L, 2, out v);
      float hintPositionWeight = csObj.GetIKHintPositionWeight(v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) hintPositionWeight);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetIKHintPositionWeight(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      AvatarIKHint v;
      objectTranslator.Get<AvatarIKHint>(L, 2, out v);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      csObj.SetIKHintPositionWeight(v, num);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLookAtPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.SetLookAtPosition(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLookAtWeight(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        float weight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        csObj.SetLookAtWeight(weight);
        return 0;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        float weight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float bodyWeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        csObj.SetLookAtWeight(weight, bodyWeight);
        return 0;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float weight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float bodyWeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float headWeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        csObj.SetLookAtWeight(weight, bodyWeight, headWeight);
        return 0;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        float weight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float bodyWeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float headWeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float eyesWeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        csObj.SetLookAtWeight(weight, bodyWeight, headWeight, eyesWeight);
        return 0;
      }
      if (num == 6)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
                {
                  float weight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
                  float bodyWeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                  float headWeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                  float eyesWeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                  float clampWeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
                  csObj.SetLookAtWeight(weight, bodyWeight, headWeight, eyesWeight, clampWeight);
                  return 0;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.SetLookAtWeight!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetBoneLocalRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      HumanBodyBones v;
      objectTranslator.Get<HumanBodyBones>(L, 2, out v);
      Quaternion val;
      objectTranslator.Get(L, 3, out val);
      csObj.SetBoneLocalRotation(v, val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBehaviours(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int fullPathHash = num1;
      int layerIndex = num2;
      StateMachineBehaviour[] behaviours = csObj.GetBehaviours(fullPathHash, layerIndex);
      objectTranslator.Push(L, (object) behaviours);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLayerName(IntPtr L)
  {
    try
    {
      string layerName = ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetLayerName(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, layerName);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLayerIndex(IntPtr L)
  {
    try
    {
      int layerIndex = ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetLayerIndex(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, layerIndex);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLayerWeight(IntPtr L)
  {
    try
    {
      float layerWeight = ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetLayerWeight(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) layerWeight);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLayerWeight(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      int layerIndex = num1;
      double weight = (double) num2;
      csObj.SetLayerWeight(layerIndex, (float) weight);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCurrentAnimatorStateInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimatorStateInfo animatorStateInfo = ((Animator) objectTranslator.FastGetCSObj(L, 1)).GetCurrentAnimatorStateInfo(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.Push(L, (object) animatorStateInfo);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetNextAnimatorStateInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimatorStateInfo animatorStateInfo = ((Animator) objectTranslator.FastGetCSObj(L, 1)).GetNextAnimatorStateInfo(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.Push(L, (object) animatorStateInfo);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAnimatorTransitionInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimatorTransitionInfo animatorTransitionInfo = ((Animator) objectTranslator.FastGetCSObj(L, 1)).GetAnimatorTransitionInfo(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.Push(L, (object) animatorTransitionInfo);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCurrentAnimatorClipInfoCount(IntPtr L)
  {
    try
    {
      int animatorClipInfoCount = ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentAnimatorClipInfoCount(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, animatorClipInfoCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetNextAnimatorClipInfoCount(IntPtr L)
  {
    try
    {
      int animatorClipInfoCount = ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetNextAnimatorClipInfoCount(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, animatorClipInfoCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCurrentAnimatorClipInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int layerIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        AnimatorClipInfo[] animatorClipInfo = csObj.GetCurrentAnimatorClipInfo(layerIndex);
        objectTranslator.Push(L, (object) animatorClipInfo);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<List<AnimatorClipInfo>>(L, 3))
          {
            int layerIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
            List<AnimatorClipInfo> clips = (List<AnimatorClipInfo>) objectTranslator.GetObject(L, 3, typeof (List<AnimatorClipInfo>));
            csObj.GetCurrentAnimatorClipInfo(layerIndex, clips);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.GetCurrentAnimatorClipInfo!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetNextAnimatorClipInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int layerIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        AnimatorClipInfo[] animatorClipInfo = csObj.GetNextAnimatorClipInfo(layerIndex);
        objectTranslator.Push(L, (object) animatorClipInfo);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<List<AnimatorClipInfo>>(L, 3))
          {
            int layerIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
            List<AnimatorClipInfo> clips = (List<AnimatorClipInfo>) objectTranslator.GetObject(L, 3, typeof (List<AnimatorClipInfo>));
            csObj.GetNextAnimatorClipInfo(layerIndex, clips);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.GetNextAnimatorClipInfo!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsInTransition(IntPtr L)
  {
    try
    {
      bool stackPos = ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInTransition(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetParameter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimatorControllerParameter parameter = ((Animator) objectTranslator.FastGetCSObj(L, 1)).GetParameter(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.Push(L, (object) parameter);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MatchTarget(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 6 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3) && objectTranslator.Assignable<AvatarTarget>(L, 4) && objectTranslator.Assignable<MatchTargetWeightMask>(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        Vector3 val1;
        objectTranslator.Get(L, 2, out val1);
        Quaternion val2;
        objectTranslator.Get(L, 3, out val2);
        AvatarTarget v1;
        objectTranslator.Get<AvatarTarget>(L, 4, out v1);
        MatchTargetWeightMask v2;
        objectTranslator.Get<MatchTargetWeightMask>(L, 5, out v2);
        float startNormalizedTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        csObj.MatchTarget(val1, val2, v1, v2, startNormalizedTime);
        return 0;
      }
      if (num == 7 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3) && objectTranslator.Assignable<AvatarTarget>(L, 4) && objectTranslator.Assignable<MatchTargetWeightMask>(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        Vector3 val3;
        objectTranslator.Get(L, 2, out val3);
        Quaternion val4;
        objectTranslator.Get(L, 3, out val4);
        AvatarTarget v3;
        objectTranslator.Get<AvatarTarget>(L, 4, out v3);
        MatchTargetWeightMask v4;
        objectTranslator.Get<MatchTargetWeightMask>(L, 5, out v4);
        float startNormalizedTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        float targetNormalizedTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 7);
        csObj.MatchTarget(val3, val4, v3, v4, startNormalizedTime, targetNormalizedTime);
        return 0;
      }
      if (num == 8)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          if (objectTranslator.Assignable<Quaternion>(L, 3))
          {
            if (objectTranslator.Assignable<AvatarTarget>(L, 4))
            {
              if (objectTranslator.Assignable<MatchTargetWeightMask>(L, 5))
              {
                if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
                {
                  if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7))
                  {
                    if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 8))
                    {
                      Vector3 val5;
                      objectTranslator.Get(L, 2, out val5);
                      Quaternion val6;
                      objectTranslator.Get(L, 3, out val6);
                      AvatarTarget v5;
                      objectTranslator.Get<AvatarTarget>(L, 4, out v5);
                      MatchTargetWeightMask v6;
                      objectTranslator.Get<MatchTargetWeightMask>(L, 5, out v6);
                      float startNormalizedTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
                      float targetNormalizedTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 7);
                      bool completeMatch = XLua.LuaDLL.Lua.lua_toboolean(L, 8);
                      csObj.MatchTarget(val5, val6, v5, v6, startNormalizedTime, targetNormalizedTime, completeMatch);
                      return 0;
                    }
                  }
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.MatchTarget!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InterruptMatchTarget(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          csObj.InterruptMatchTarget();
          return 0;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool completeMatch = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            csObj.InterruptMatchTarget(completeMatch);
            return 0;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.InterruptMatchTarget!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CrossFadeInFixedTime(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int stateHashName = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float fixedTransitionDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        csObj.CrossFadeInFixedTime(stateHashName, fixedTransitionDuration);
        return 0;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        int stateHashName = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float fixedTransitionDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        csObj.CrossFadeInFixedTime(stateHashName, fixedTransitionDuration, layer);
        return 0;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        int stateHashName = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float fixedTransitionDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float fixedTimeOffset = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        csObj.CrossFadeInFixedTime(stateHashName, fixedTransitionDuration, layer, fixedTimeOffset);
        return 0;
      }
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        int stateHashName = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float fixedTransitionDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float fixedTimeOffset = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float normalizedTransitionTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        csObj.CrossFadeInFixedTime(stateHashName, fixedTransitionDuration, layer, fixedTimeOffset, normalizedTransitionTime);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float fixedTransitionDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        csObj.CrossFadeInFixedTime(stateName, fixedTransitionDuration);
        return 0;
      }
      if (num == 4 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float fixedTransitionDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        csObj.CrossFadeInFixedTime(stateName, fixedTransitionDuration, layer);
        return 0;
      }
      if (num == 5 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float fixedTransitionDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float fixedTimeOffset = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        csObj.CrossFadeInFixedTime(stateName, fixedTransitionDuration, layer, fixedTimeOffset);
        return 0;
      }
      if (num == 6)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_23;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
              {
                string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
                float fixedTransitionDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                float fixedTimeOffset = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                float normalizedTransitionTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
                csObj.CrossFadeInFixedTime(stateName, fixedTransitionDuration, layer, fixedTimeOffset, normalizedTransitionTime);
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
label_23:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.CrossFadeInFixedTime!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WriteDefaultValues(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).WriteDefaultValues();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CrossFade(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int stateHashName = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float normalizedTransitionDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        csObj.CrossFade(stateHashName, normalizedTransitionDuration);
        return 0;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        int stateHashName = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float normalizedTransitionDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        csObj.CrossFade(stateHashName, normalizedTransitionDuration, layer);
        return 0;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        int stateHashName = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float normalizedTransitionDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float normalizedTimeOffset = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        csObj.CrossFade(stateHashName, normalizedTransitionDuration, layer, normalizedTimeOffset);
        return 0;
      }
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        int stateHashName = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float normalizedTransitionDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float normalizedTimeOffset = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float normalizedTransitionTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        csObj.CrossFade(stateHashName, normalizedTransitionDuration, layer, normalizedTimeOffset, normalizedTransitionTime);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float normalizedTransitionDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        csObj.CrossFade(stateName, normalizedTransitionDuration);
        return 0;
      }
      if (num == 4 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float normalizedTransitionDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        csObj.CrossFade(stateName, normalizedTransitionDuration, layer);
        return 0;
      }
      if (num == 5 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float normalizedTransitionDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float normalizedTimeOffset = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        csObj.CrossFade(stateName, normalizedTransitionDuration, layer, normalizedTimeOffset);
        return 0;
      }
      if (num == 6)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_23;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
              {
                string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
                float normalizedTransitionDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                float normalizedTimeOffset = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                float normalizedTransitionTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
                csObj.CrossFade(stateName, normalizedTransitionDuration, layer, normalizedTimeOffset, normalizedTransitionTime);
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
label_23:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.CrossFade!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayInFixedTime(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int stateNameHash = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        csObj.PlayInFixedTime(stateNameHash);
        return 0;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int stateNameHash = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        csObj.PlayInFixedTime(stateNameHash, layer);
        return 0;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        int stateNameHash = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        float fixedTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        csObj.PlayInFixedTime(stateNameHash, layer, fixedTime);
        return 0;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.PlayInFixedTime(stateName);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        csObj.PlayInFixedTime(stateName, layer);
        return 0;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_17;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
            int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
            float fixedTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
            csObj.PlayInFixedTime(stateName, layer, fixedTime);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_17:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.PlayInFixedTime!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Play(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int stateNameHash = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        csObj.Play(stateNameHash);
        return 0;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int stateNameHash = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        csObj.Play(stateNameHash, layer);
        return 0;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        int stateNameHash = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        float normalizedTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        csObj.Play(stateNameHash, layer, normalizedTime);
        return 0;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.Play(stateName);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        csObj.Play(stateName, layer);
        return 0;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_17;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
            int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
            float normalizedTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
            csObj.Play(stateName, layer, normalizedTime);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_17:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animator.Play!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTarget(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      AvatarTarget v;
      objectTranslator.Get<AvatarTarget>(L, 2, out v);
      float targetNormalizedTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      csObj.SetTarget(v, targetNormalizedTime);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBoneTransform(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      HumanBodyBones v;
      objectTranslator.Get<HumanBodyBones>(L, 2, out v);
      Transform boneTransform = csObj.GetBoneTransform(v);
      objectTranslator.Push(L, (object) boneTransform);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StartPlayback(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StartPlayback();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StopPlayback(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopPlayback();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StartRecording(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StartRecording(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StopRecording(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopRecording();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasState(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int layerIndex = num1;
      int stateID = num2;
      bool stackPos = csObj.HasState(layerIndex, stateID);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StringToHash_xlua_st_(IntPtr L)
  {
    try
    {
      int hash = Animator.StringToHash(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hash);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Update(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Rebind(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Rebind();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ApplyBuiltinRootMotion(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ApplyBuiltinRootMotion();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isOptimizable(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isOptimizable);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isHuman(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isHuman);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hasRootMotion(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.hasRootMotion);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_humanScale(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.humanScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isInitialized(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isInitialized);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_deltaPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.deltaPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_deltaRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineQuaternion(L, csObj.deltaRotation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_velocity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.velocity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_angularVelocity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.angularVelocity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rootPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.rootPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rootRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineQuaternion(L, csObj.rootRotation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_applyRootMotion(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.applyRootMotion);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_updateMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.updateMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hasTransformHierarchy(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.hasTransformHierarchy);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_gravityWeight(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.gravityWeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_bodyPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.bodyPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_bodyRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineQuaternion(L, csObj.bodyRotation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_stabilizeFeet(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.stabilizeFeet);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_layerCount(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.layerCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_parameters(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.parameters);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_parameterCount(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.parameterCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_feetPivotActive(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.feetPivotActive);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_pivotWeight(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.pivotWeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_pivotPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.pivotPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isMatchingTarget(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isMatchingTarget);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_speed(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.speed);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_targetPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.targetPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_targetRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineQuaternion(L, csObj.targetRotation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_cullingMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.cullingMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_playbackTime(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.playbackTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_recorderStartTime(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.recorderStartTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_recorderStopTime(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.recorderStopTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_recorderMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.recorderMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_runtimeAnimatorController(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.runtimeAnimatorController);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hasBoundPlayables(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.hasBoundPlayables);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_avatar(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.avatar);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_playableGraph(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.playableGraph);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_layersAffectMassCenter(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.layersAffectMassCenter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_leftFeetBottomHeight(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.leftFeetBottomHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rightFeetBottomHeight(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.rightFeetBottomHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_logWarnings(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.logWarnings);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fireEvents(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.fireEvents);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_keepAnimatorStateOnDisable(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.keepAnimatorStateOnDisable);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_writeDefaultValuesOnDisable(IntPtr L)
  {
    try
    {
      Animator csObj = (Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.writeDefaultValuesOnDisable);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_rootPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.rootPosition = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_rootRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      Quaternion val;
      objectTranslator.Get(L, 2, out val);
      csObj.rootRotation = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_applyRootMotion(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).applyRootMotion = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_updateMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      AnimatorUpdateMode v;
      objectTranslator.Get<AnimatorUpdateMode>(L, 2, out v);
      csObj.updateMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_bodyPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.bodyPosition = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_bodyRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      Quaternion val;
      objectTranslator.Get(L, 2, out val);
      csObj.bodyRotation = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_stabilizeFeet(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).stabilizeFeet = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_feetPivotActive(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).feetPivotActive = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_speed(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).speed = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_cullingMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animator csObj = (Animator) objectTranslator.FastGetCSObj(L, 1);
      AnimatorCullingMode v;
      objectTranslator.Get<AnimatorCullingMode>(L, 2, out v);
      csObj.cullingMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_playbackTime(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).playbackTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_recorderStartTime(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).recorderStartTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_recorderStopTime(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).recorderStopTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_runtimeAnimatorController(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Animator) objectTranslator.FastGetCSObj(L, 1)).runtimeAnimatorController = (RuntimeAnimatorController) objectTranslator.GetObject(L, 2, typeof (RuntimeAnimatorController));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_avatar(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Animator) objectTranslator.FastGetCSObj(L, 1)).avatar = (Avatar) objectTranslator.GetObject(L, 2, typeof (Avatar));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_layersAffectMassCenter(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).layersAffectMassCenter = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_logWarnings(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).logWarnings = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fireEvents(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fireEvents = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_keepAnimatorStateOnDisable(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).keepAnimatorStateOnDisable = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_writeDefaultValuesOnDisable(IntPtr L)
  {
    try
    {
      ((Animator) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).writeDefaultValuesOnDisable = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
