// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineAnimationCurveWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineAnimationCurveWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (AnimationCurve);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 4, 3);
    Utils.RegisterFunc(L, -3, "Evaluate", new lua_CSFunction(UnityEngineAnimationCurveWrap._m_Evaluate));
    Utils.RegisterFunc(L, -3, "AddKey", new lua_CSFunction(UnityEngineAnimationCurveWrap._m_AddKey));
    Utils.RegisterFunc(L, -3, "MoveKey", new lua_CSFunction(UnityEngineAnimationCurveWrap._m_MoveKey));
    Utils.RegisterFunc(L, -3, "RemoveKey", new lua_CSFunction(UnityEngineAnimationCurveWrap._m_RemoveKey));
    Utils.RegisterFunc(L, -3, "SmoothTangents", new lua_CSFunction(UnityEngineAnimationCurveWrap._m_SmoothTangents));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(UnityEngineAnimationCurveWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(UnityEngineAnimationCurveWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -2, "keys", new lua_CSFunction(UnityEngineAnimationCurveWrap._g_get_keys));
    Utils.RegisterFunc(L, -2, "length", new lua_CSFunction(UnityEngineAnimationCurveWrap._g_get_length));
    Utils.RegisterFunc(L, -2, "preWrapMode", new lua_CSFunction(UnityEngineAnimationCurveWrap._g_get_preWrapMode));
    Utils.RegisterFunc(L, -2, "postWrapMode", new lua_CSFunction(UnityEngineAnimationCurveWrap._g_get_postWrapMode));
    Utils.RegisterFunc(L, -1, "keys", new lua_CSFunction(UnityEngineAnimationCurveWrap._s_set_keys));
    Utils.RegisterFunc(L, -1, "preWrapMode", new lua_CSFunction(UnityEngineAnimationCurveWrap._s_set_preWrapMode));
    Utils.RegisterFunc(L, -1, "postWrapMode", new lua_CSFunction(UnityEngineAnimationCurveWrap._s_set_postWrapMode));
    Utils.EndObjectRegister(type, L, translator, new lua_CSFunction(UnityEngineAnimationCurveWrap.__CSIndexer), (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineAnimationCurveWrap.__CreateInstance), 4, 0, 0);
    Utils.RegisterFunc(L, -4, "Constant", new lua_CSFunction(UnityEngineAnimationCurveWrap._m_Constant_xlua_st_));
    Utils.RegisterFunc(L, -4, "Linear", new lua_CSFunction(UnityEngineAnimationCurveWrap._m_Linear_xlua_st_));
    Utils.RegisterFunc(L, -4, "EaseInOut", new lua_CSFunction(UnityEngineAnimationCurveWrap._m_EaseInOut_xlua_st_));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) >= 1 && (LuaTypes.LUA_TNONE == XLua.LuaDLL.Lua.lua_type(L, 2) || objectTranslator.Assignable<Keyframe>(L, 2)))
      {
        AnimationCurve o = new AnimationCurve(objectTranslator.GetParams<Keyframe>(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        AnimationCurve o = new AnimationCurve();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.AnimationCurve constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int __CSIndexer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<AnimationCurve>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          AnimationCurve csObj = (AnimationCurve) objectTranslator.FastGetCSObj(L, 1);
          int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, true);
          objectTranslator.Push(L, (object) csObj[index]);
          return 2;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.lua_pushboolean(L, false);
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Evaluate(IntPtr L)
  {
    try
    {
      float stackPos = ((AnimationCurve) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Evaluate((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddKey(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimationCurve csObj = (AnimationCurve) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        float time = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int num3 = csObj.AddKey(time, num2);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
      if (num1 == 2)
      {
        if (objectTranslator.Assignable<Keyframe>(L, 2))
        {
          Keyframe v;
          objectTranslator.Get<Keyframe>(L, 2, out v);
          int num4 = csObj.AddKey(v);
          XLua.LuaDLL.Lua.xlua_pushinteger(L, num4);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.AnimationCurve.AddKey!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MoveKey(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimationCurve csObj = (AnimationCurve) objectTranslator.FastGetCSObj(L, 1);
      int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      Keyframe v;
      objectTranslator.Get<Keyframe>(L, 3, out v);
      int num = csObj.MoveKey(index, v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveKey(IntPtr L)
  {
    try
    {
      ((AnimationCurve) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveKey(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SmoothTangents(IntPtr L)
  {
    try
    {
      AnimationCurve csObj = (AnimationCurve) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      int index = num1;
      double weight = (double) num2;
      csObj.SmoothTangents(index, (float) weight);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Constant_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      double timeStart = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double timeEnd = (double) num1;
      double num3 = (double) num2;
      AnimationCurve animationCurve = AnimationCurve.Constant((float) timeStart, (float) timeEnd, (float) num3);
      IntPtr L1 = L;
      AnimationCurve o = animationCurve;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Linear_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      double timeStart = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      double valueStart = (double) num1;
      double timeEnd = (double) num2;
      double valueEnd = (double) num3;
      AnimationCurve animationCurve = AnimationCurve.Linear((float) timeStart, (float) valueStart, (float) timeEnd, (float) valueEnd);
      IntPtr L1 = L;
      AnimationCurve o = animationCurve;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EaseInOut_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      double timeStart = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      double valueStart = (double) num1;
      double timeEnd = (double) num2;
      double valueEnd = (double) num3;
      AnimationCurve animationCurve = AnimationCurve.EaseInOut((float) timeStart, (float) valueStart, (float) timeEnd, (float) valueEnd);
      IntPtr L1 = L;
      AnimationCurve o = animationCurve;
      objectTranslator.Push(L1, (object) o);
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
      AnimationCurve csObj = (AnimationCurve) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<AnimationCurve>(L, 2))
        {
          AnimationCurve other = (AnimationCurve) objectTranslator.GetObject(L, 2, typeof (AnimationCurve));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.AnimationCurve.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((AnimationCurve) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hashCode);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_keys(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimationCurve csObj = (AnimationCurve) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.keys);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_length(IntPtr L)
  {
    try
    {
      AnimationCurve csObj = (AnimationCurve) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.length);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_preWrapMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimationCurve csObj = (AnimationCurve) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.preWrapMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_postWrapMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimationCurve csObj = (AnimationCurve) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.postWrapMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_keys(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimationCurve) objectTranslator.FastGetCSObj(L, 1)).keys = (Keyframe[]) objectTranslator.GetObject(L, 2, typeof (Keyframe[]));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_preWrapMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimationCurve csObj = (AnimationCurve) objectTranslator.FastGetCSObj(L, 1);
      WrapMode v;
      objectTranslator.Get<WrapMode>(L, 2, out v);
      csObj.preWrapMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_postWrapMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimationCurve csObj = (AnimationCurve) objectTranslator.FastGetCSObj(L, 1);
      WrapMode v;
      objectTranslator.Get<WrapMode>(L, 2, out v);
      csObj.postWrapMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
