// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UIThreeDimensionalUIObject3DBaseWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UI.ThreeDimensional;
using UnityEngine;
using UnityEngine.Events;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UIThreeDimensionalUIObject3DBaseWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (UIObject3DBase);
    Utils.BeginObjectRegister(type, L, translator, 0, 22, 31 /*0x1F*/, 21);
    Utils.RegisterFunc(L, -3, "UpdateDisplay", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_UpdateDisplay));
    Utils.RegisterFunc(L, -3, "HardUpdateDisplay", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_HardUpdateDisplay));
    Utils.RegisterFunc(L, -3, "SetStarted", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_SetStarted));
    Utils.RegisterFunc(L, -3, "SetObjectByID", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_SetObjectByID));
    Utils.RegisterFunc(L, -3, "AddCameraAnimator", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_AddCameraAnimator));
    Utils.RegisterFunc(L, -3, "SetCameraAnimationParameter", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_SetCameraAnimationParameter));
    Utils.RegisterFunc(L, -3, "SetCameraAnimationState", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_SetCameraAnimationState));
    Utils.RegisterFunc(L, -3, "LoadAssetEnd", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_LoadAssetEnd));
    Utils.RegisterFunc(L, -3, "SetAlphaTween", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_SetAlphaTween));
    Utils.RegisterFunc(L, -3, "SetAnimatorParam", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_SetAnimatorParam));
    Utils.RegisterFunc(L, -3, "UpdateCamera", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_UpdateCamera));
    Utils.RegisterFunc(L, -3, "Update", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_Update));
    Utils.RegisterFunc(L, -3, "Cleanup", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_Cleanup));
    Utils.RegisterFunc(L, -3, "Reset", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_Reset));
    Utils.RegisterFunc(L, -3, "RefreshRTQuality", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_RefreshRTQuality));
    Utils.RegisterFunc(L, -3, "SetObjectActive", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_SetObjectActive));
    Utils.RegisterFunc(L, -3, "Release", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_Release));
    Utils.RegisterFunc(L, -3, "SetLightRot", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_SetLightRot));
    Utils.RegisterFunc(L, -3, "SetZoomState", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_SetZoomState));
    Utils.RegisterFunc(L, -3, "ResetCameraFov2", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_ResetCameraFov2));
    Utils.RegisterFunc(L, -3, "SetYOffset", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_SetYOffset));
    Utils.RegisterFunc(L, -3, "RecordExistLightState", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._m_RecordExistLightState));
    Utils.RegisterFunc(L, -2, "TextureSize", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_TextureSize));
    Utils.RegisterFunc(L, -2, "renderTexture", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_renderTexture));
    Utils.RegisterFunc(L, -2, "ObjectPrefab", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_ObjectPrefab));
    Utils.RegisterFunc(L, -2, "TargetRotation", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_TargetRotation));
    Utils.RegisterFunc(L, -2, "TargetOffset", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_TargetOffset));
    Utils.RegisterFunc(L, -2, "OverrideCalculatedTargetScale", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_OverrideCalculatedTargetScale));
    Utils.RegisterFunc(L, -2, "CalculatedTargetScaleOverride", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_CalculatedTargetScaleOverride));
    Utils.RegisterFunc(L, -2, "CameraFOV", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_CameraFOV));
    Utils.RegisterFunc(L, -2, "CameraDistance", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_CameraDistance));
    Utils.RegisterFunc(L, -2, "AlwaysLookAtTarget", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_AlwaysLookAtTarget));
    Utils.RegisterFunc(L, -2, "LightColor", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_LightColor));
    Utils.RegisterFunc(L, -2, "LightIntensity", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_LightIntensity));
    Utils.RegisterFunc(L, -2, "target", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_target));
    Utils.RegisterFunc(L, -2, "rotationCenter", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_rotationCenter));
    Utils.RegisterFunc(L, -2, "AnimatorControl", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_AnimatorControl));
    Utils.RegisterFunc(L, -2, "targetCamera", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_targetCamera));
    Utils.RegisterFunc(L, -2, "PrefabIsModel", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_PrefabIsModel));
    Utils.RegisterFunc(L, -2, "PauseRender", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_PauseRender));
    Utils.RegisterFunc(L, -2, "imgGraphic", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_imgGraphic));
    Utils.RegisterFunc(L, -2, "SharedCameraMixCharacterPlayable", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_SharedCameraMixCharacterPlayable));
    Utils.RegisterFunc(L, -2, "sizeType", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_sizeType));
    Utils.RegisterFunc(L, -2, "useTargetRotation", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_useTargetRotation));
    Utils.RegisterFunc(L, -2, "minCameraDistance", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_minCameraDistance));
    Utils.RegisterFunc(L, -2, "maxCameraDis", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_maxCameraDis));
    Utils.RegisterFunc(L, -2, "minYMove", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_minYMove));
    Utils.RegisterFunc(L, -2, "maxYMove", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_maxYMove));
    Utils.RegisterFunc(L, -2, "limitFrameRate", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_limitFrameRate));
    Utils.RegisterFunc(L, -2, "frameRateLimit", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_frameRateLimit));
    Utils.RegisterFunc(L, -2, "renderConstantly", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_renderConstantly));
    Utils.RegisterFunc(L, -2, "onUpdateTarget", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_onUpdateTarget));
    Utils.RegisterFunc(L, -2, "bZoomValid", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._g_get_bZoomValid));
    Utils.RegisterFunc(L, -1, "TargetRotation", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_TargetRotation));
    Utils.RegisterFunc(L, -1, "TargetOffset", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_TargetOffset));
    Utils.RegisterFunc(L, -1, "OverrideCalculatedTargetScale", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_OverrideCalculatedTargetScale));
    Utils.RegisterFunc(L, -1, "CalculatedTargetScaleOverride", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_CalculatedTargetScaleOverride));
    Utils.RegisterFunc(L, -1, "CameraFOV", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_CameraFOV));
    Utils.RegisterFunc(L, -1, "CameraDistance", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_CameraDistance));
    Utils.RegisterFunc(L, -1, "AlwaysLookAtTarget", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_AlwaysLookAtTarget));
    Utils.RegisterFunc(L, -1, "LightColor", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_LightColor));
    Utils.RegisterFunc(L, -1, "LightIntensity", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_LightIntensity));
    Utils.RegisterFunc(L, -1, "PauseRender", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_PauseRender));
    Utils.RegisterFunc(L, -1, "sizeType", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_sizeType));
    Utils.RegisterFunc(L, -1, "useTargetRotation", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_useTargetRotation));
    Utils.RegisterFunc(L, -1, "minCameraDistance", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_minCameraDistance));
    Utils.RegisterFunc(L, -1, "maxCameraDis", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_maxCameraDis));
    Utils.RegisterFunc(L, -1, "minYMove", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_minYMove));
    Utils.RegisterFunc(L, -1, "maxYMove", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_maxYMove));
    Utils.RegisterFunc(L, -1, "limitFrameRate", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_limitFrameRate));
    Utils.RegisterFunc(L, -1, "frameRateLimit", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_frameRateLimit));
    Utils.RegisterFunc(L, -1, "renderConstantly", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_renderConstantly));
    Utils.RegisterFunc(L, -1, "onUpdateTarget", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_onUpdateTarget));
    Utils.RegisterFunc(L, -1, "bZoomValid", new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap._s_set_bZoomValid));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UIThreeDimensionalUIObject3DBaseWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UI.ThreeDimensional.UIObject3DBase does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdateDisplay(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool instantRender = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        csObj.UpdateDisplay(instantRender);
        return 0;
      }
      if (num == 1)
      {
        csObj.UpdateDisplay();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UI.ThreeDimensional.UIObject3DBase.UpdateDisplay!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HardUpdateDisplay(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HardUpdateDisplay();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetStarted(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetStarted();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetObjectByID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3?>(L, 3) && objectTranslator.Assignable<IUIObject3DAnimInter>(L, 4) && objectTranslator.Assignable<I3DOtherLoadInfo>(L, 5) && objectTranslator.Assignable<Action<GameObject>>(L, 6))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 3, out v);
        IUIObject3DAnimInter animData = (IUIObject3DAnimInter) objectTranslator.GetObject(L, 4, typeof (IUIObject3DAnimInter));
        I3DOtherLoadInfo otherLoadInfo = (I3DOtherLoadInfo) objectTranslator.GetObject(L, 5, typeof (I3DOtherLoadInfo));
        Action<GameObject> callBack = objectTranslator.GetDelegate<Action<GameObject>>(L, 6);
        csObj.SetObjectByID(resID, v, animData, otherLoadInfo, callBack);
        return 0;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3?>(L, 3) && objectTranslator.Assignable<IUIObject3DAnimInter>(L, 4) && objectTranslator.Assignable<I3DOtherLoadInfo>(L, 5))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 3, out v);
        IUIObject3DAnimInter animData = (IUIObject3DAnimInter) objectTranslator.GetObject(L, 4, typeof (IUIObject3DAnimInter));
        I3DOtherLoadInfo otherLoadInfo = (I3DOtherLoadInfo) objectTranslator.GetObject(L, 5, typeof (I3DOtherLoadInfo));
        csObj.SetObjectByID(resID, v, animData, otherLoadInfo);
        return 0;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3?>(L, 3) && objectTranslator.Assignable<IUIObject3DAnimInter>(L, 4))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 3, out v);
        IUIObject3DAnimInter animData = (IUIObject3DAnimInter) objectTranslator.GetObject(L, 4, typeof (IUIObject3DAnimInter));
        csObj.SetObjectByID(resID, v, animData);
        return 0;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3?>(L, 3))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 3, out v);
        csObj.SetObjectByID(resID, v);
        return 0;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          csObj.SetObjectByID(resID);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UI.ThreeDimensional.UIObject3DBase.SetObjectByID!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddCameraAnimator(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action<Animator>>(L, 3))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Action<Animator> callBack = objectTranslator.GetDelegate<Action<Animator>>(L, 3);
        csObj.AddCameraAnimator(resID, callBack);
        return 0;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          csObj.AddCameraAnimator(resID);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UI.ThreeDimensional.UIObject3DBase.AddCameraAnimator!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCameraAnimationParameter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((UIObject3DBase) objectTranslator.FastGetCSObj(L, 1)).SetCameraAnimationParameter(XLua.LuaDLL.Lua.lua_tostring(L, 2), objectTranslator.GetObject(L, 3, typeof (object)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCameraAnimationState(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string stateName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool immediate = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        csObj.SetCameraAnimationState(stateName, immediate);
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
        csObj.SetCameraAnimationState(stateName);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UI.ThreeDimensional.UIObject3DBase.SetCameraAnimationState!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadAssetEnd(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((UIObject3DBase) objectTranslator.FastGetCSObj(L, 1)).LoadAssetEnd((IObject3DLoad) objectTranslator.GetObject(L, 2, typeof (IObject3DLoad)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAlphaTween(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetAlphaTween((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAnimatorParam(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      int hashID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      AnimatorControllerParameterType val;
      objectTranslator.Get(L, 3, out val);
      csObj.SetAnimatorParam(hashID, val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdateCamera(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateCamera();
      return 0;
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
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Cleanup(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Cleanup();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Reset(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        float targetDis = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        csObj.Reset(targetDis);
        return 0;
      }
      if (num == 1)
      {
        csObj.Reset();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UI.ThreeDimensional.UIObject3DBase.Reset!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RefreshRTQuality(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshRTQuality();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetObjectActive(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetObjectActive(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Release(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Release();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLightRot(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int frameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        csObj.SetLightRot(frameID, index);
        return 0;
      }
      if (num == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              float x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
              float y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
              float z = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
              csObj.SetLightRot(x, y, z);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UI.ThreeDimensional.UIObject3DBase.SetLightRot!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetZoomState(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetZoomState(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetCameraFov2(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetCameraFov2();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetYOffset(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        float offset = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        bool isReset = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        csObj.SetYOffset(offset, isReset);
        return 0;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          float offset = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
          csObj.SetYOffset(offset);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UI.ThreeDimensional.UIObject3DBase.SetYOffset!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RecordExistLightState(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RecordExistLightState();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TextureSize(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.TextureSize);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_renderTexture(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.renderTexture);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ObjectPrefab(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ObjectPrefab);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TargetRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.TargetRotation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TargetOffset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.TargetOffset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OverrideCalculatedTargetScale(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.OverrideCalculatedTargetScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CalculatedTargetScaleOverride(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CalculatedTargetScaleOverride);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CameraFOV(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CameraFOV);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CameraDistance(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CameraDistance);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AlwaysLookAtTarget(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.AlwaysLookAtTarget);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LightColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineColor(L, csObj.LightColor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LightIntensity(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.LightIntensity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_target(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.target);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rotationCenter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.rotationCenter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AnimatorControl(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AnimatorControl);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_targetCamera(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.targetCamera);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PrefabIsModel(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.PrefabIsModel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PauseRender(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.PauseRender);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_imgGraphic(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.imgGraphic);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SharedCameraMixCharacterPlayable(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SharedCameraMixCharacterPlayable);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sizeType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.sizeType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_useTargetRotation(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.useTargetRotation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_minCameraDistance(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.minCameraDistance);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_maxCameraDis(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.maxCameraDis);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_minYMove(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.minYMove);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_maxYMove(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.maxYMove);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_limitFrameRate(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.limitFrameRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_frameRateLimit(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.frameRateLimit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_renderConstantly(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.renderConstantly);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onUpdateTarget(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onUpdateTarget);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_bZoomValid(IntPtr L)
  {
    try
    {
      UIObject3DBase csObj = (UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.bZoomValid);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TargetRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.TargetRotation = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TargetOffset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.TargetOffset = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_OverrideCalculatedTargetScale(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OverrideCalculatedTargetScale = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CalculatedTargetScaleOverride(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculatedTargetScaleOverride = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CameraFOV(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CameraFOV = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CameraDistance(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CameraDistance = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AlwaysLookAtTarget(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AlwaysLookAtTarget = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LightColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      csObj.LightColor = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LightIntensity(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LightIntensity = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PauseRender(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PauseRender = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_sizeType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase csObj = (UIObject3DBase) objectTranslator.FastGetCSObj(L, 1);
      Object3DSizeType v;
      objectTranslator.Get<Object3DSizeType>(L, 2, out v);
      csObj.sizeType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_useTargetRotation(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useTargetRotation = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_minCameraDistance(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).minCameraDistance = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_maxCameraDis(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).maxCameraDis = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_minYMove(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).minYMove = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_maxYMove(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).maxYMove = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_limitFrameRate(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).limitFrameRate = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_frameRateLimit(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).frameRateLimit = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_renderConstantly(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).renderConstantly = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onUpdateTarget(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((UIObject3DBase) objectTranslator.FastGetCSObj(L, 1)).onUpdateTarget = (UnityEvent) objectTranslator.GetObject(L, 2, typeof (UnityEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_bZoomValid(IntPtr L)
  {
    try
    {
      ((UIObject3DBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).bZoomValid = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
