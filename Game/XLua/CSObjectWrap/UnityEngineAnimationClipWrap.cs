// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineAnimationClipWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineAnimationClipWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (AnimationClip);
    Utils.BeginObjectRegister(type, L, translator, 0, 5, 12, 5);
    Utils.RegisterFunc(L, -3, "SampleAnimation", new lua_CSFunction(UnityEngineAnimationClipWrap._m_SampleAnimation));
    Utils.RegisterFunc(L, -3, "SetCurve", new lua_CSFunction(UnityEngineAnimationClipWrap._m_SetCurve));
    Utils.RegisterFunc(L, -3, "EnsureQuaternionContinuity", new lua_CSFunction(UnityEngineAnimationClipWrap._m_EnsureQuaternionContinuity));
    Utils.RegisterFunc(L, -3, "ClearCurves", new lua_CSFunction(UnityEngineAnimationClipWrap._m_ClearCurves));
    Utils.RegisterFunc(L, -3, "AddEvent", new lua_CSFunction(UnityEngineAnimationClipWrap._m_AddEvent));
    Utils.RegisterFunc(L, -2, "length", new lua_CSFunction(UnityEngineAnimationClipWrap._g_get_length));
    Utils.RegisterFunc(L, -2, "frameRate", new lua_CSFunction(UnityEngineAnimationClipWrap._g_get_frameRate));
    Utils.RegisterFunc(L, -2, "wrapMode", new lua_CSFunction(UnityEngineAnimationClipWrap._g_get_wrapMode));
    Utils.RegisterFunc(L, -2, "localBounds", new lua_CSFunction(UnityEngineAnimationClipWrap._g_get_localBounds));
    Utils.RegisterFunc(L, -2, "legacy", new lua_CSFunction(UnityEngineAnimationClipWrap._g_get_legacy));
    Utils.RegisterFunc(L, -2, "humanMotion", new lua_CSFunction(UnityEngineAnimationClipWrap._g_get_humanMotion));
    Utils.RegisterFunc(L, -2, "empty", new lua_CSFunction(UnityEngineAnimationClipWrap._g_get_empty));
    Utils.RegisterFunc(L, -2, "hasGenericRootTransform", new lua_CSFunction(UnityEngineAnimationClipWrap._g_get_hasGenericRootTransform));
    Utils.RegisterFunc(L, -2, "hasMotionFloatCurves", new lua_CSFunction(UnityEngineAnimationClipWrap._g_get_hasMotionFloatCurves));
    Utils.RegisterFunc(L, -2, "hasMotionCurves", new lua_CSFunction(UnityEngineAnimationClipWrap._g_get_hasMotionCurves));
    Utils.RegisterFunc(L, -2, "hasRootCurves", new lua_CSFunction(UnityEngineAnimationClipWrap._g_get_hasRootCurves));
    Utils.RegisterFunc(L, -2, "events", new lua_CSFunction(UnityEngineAnimationClipWrap._g_get_events));
    Utils.RegisterFunc(L, -1, "frameRate", new lua_CSFunction(UnityEngineAnimationClipWrap._s_set_frameRate));
    Utils.RegisterFunc(L, -1, "wrapMode", new lua_CSFunction(UnityEngineAnimationClipWrap._s_set_wrapMode));
    Utils.RegisterFunc(L, -1, "localBounds", new lua_CSFunction(UnityEngineAnimationClipWrap._s_set_localBounds));
    Utils.RegisterFunc(L, -1, "legacy", new lua_CSFunction(UnityEngineAnimationClipWrap._s_set_legacy));
    Utils.RegisterFunc(L, -1, "events", new lua_CSFunction(UnityEngineAnimationClipWrap._s_set_events));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineAnimationClipWrap.__CreateInstance), 1, 0, 0);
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
        AnimationClip o = new AnimationClip();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.AnimationClip constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SampleAnimation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimationClip) objectTranslator.FastGetCSObj(L, 1)).SampleAnimation((GameObject) objectTranslator.GetObject(L, 2, typeof (GameObject)), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCurve(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimationClip) objectTranslator.FastGetCSObj(L, 1)).SetCurve(XLua.LuaDLL.Lua.lua_tostring(L, 2), (System.Type) objectTranslator.GetObject(L, 3, typeof (System.Type)), XLua.LuaDLL.Lua.lua_tostring(L, 4), (AnimationCurve) objectTranslator.GetObject(L, 5, typeof (AnimationCurve)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnsureQuaternionContinuity(IntPtr L)
  {
    try
    {
      ((AnimationClip) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnsureQuaternionContinuity();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearCurves(IntPtr L)
  {
    try
    {
      ((AnimationClip) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearCurves();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimationClip) objectTranslator.FastGetCSObj(L, 1)).AddEvent((AnimationEvent) objectTranslator.GetObject(L, 2, typeof (AnimationEvent)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_length(IntPtr L)
  {
    try
    {
      AnimationClip csObj = (AnimationClip) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.length);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_frameRate(IntPtr L)
  {
    try
    {
      AnimationClip csObj = (AnimationClip) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.frameRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_wrapMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimationClip csObj = (AnimationClip) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.wrapMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_localBounds(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimationClip csObj = (AnimationClip) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineBounds(L, csObj.localBounds);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_legacy(IntPtr L)
  {
    try
    {
      AnimationClip csObj = (AnimationClip) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.legacy);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_humanMotion(IntPtr L)
  {
    try
    {
      AnimationClip csObj = (AnimationClip) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.humanMotion);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_empty(IntPtr L)
  {
    try
    {
      AnimationClip csObj = (AnimationClip) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.empty);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hasGenericRootTransform(IntPtr L)
  {
    try
    {
      AnimationClip csObj = (AnimationClip) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.hasGenericRootTransform);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hasMotionFloatCurves(IntPtr L)
  {
    try
    {
      AnimationClip csObj = (AnimationClip) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.hasMotionFloatCurves);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hasMotionCurves(IntPtr L)
  {
    try
    {
      AnimationClip csObj = (AnimationClip) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.hasMotionCurves);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hasRootCurves(IntPtr L)
  {
    try
    {
      AnimationClip csObj = (AnimationClip) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.hasRootCurves);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_events(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimationClip csObj = (AnimationClip) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.events);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_frameRate(IntPtr L)
  {
    try
    {
      ((AnimationClip) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).frameRate = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_wrapMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimationClip csObj = (AnimationClip) objectTranslator.FastGetCSObj(L, 1);
      WrapMode v;
      objectTranslator.Get<WrapMode>(L, 2, out v);
      csObj.wrapMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_localBounds(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimationClip csObj = (AnimationClip) objectTranslator.FastGetCSObj(L, 1);
      Bounds val;
      objectTranslator.Get(L, 2, out val);
      csObj.localBounds = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_legacy(IntPtr L)
  {
    try
    {
      ((AnimationClip) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).legacy = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_events(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimationClip) objectTranslator.FastGetCSObj(L, 1)).events = (AnimationEvent[]) objectTranslator.GetObject(L, 2, typeof (AnimationEvent[]));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
