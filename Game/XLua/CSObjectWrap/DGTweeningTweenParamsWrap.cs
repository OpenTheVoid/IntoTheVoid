// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningTweenParamsWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningTweenParamsWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (TweenParams);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 19, 0, 0);
    XLua.Utils.RegisterFunc(L, -3, "Clear", new lua_CSFunction(DGTweeningTweenParamsWrap._m_Clear));
    XLua.Utils.RegisterFunc(L, -3, "SetAutoKill", new lua_CSFunction(DGTweeningTweenParamsWrap._m_SetAutoKill));
    XLua.Utils.RegisterFunc(L, -3, "SetId", new lua_CSFunction(DGTweeningTweenParamsWrap._m_SetId));
    XLua.Utils.RegisterFunc(L, -3, "SetTarget", new lua_CSFunction(DGTweeningTweenParamsWrap._m_SetTarget));
    XLua.Utils.RegisterFunc(L, -3, "SetLoops", new lua_CSFunction(DGTweeningTweenParamsWrap._m_SetLoops));
    XLua.Utils.RegisterFunc(L, -3, "SetEase", new lua_CSFunction(DGTweeningTweenParamsWrap._m_SetEase));
    XLua.Utils.RegisterFunc(L, -3, "SetRecyclable", new lua_CSFunction(DGTweeningTweenParamsWrap._m_SetRecyclable));
    XLua.Utils.RegisterFunc(L, -3, "SetUpdate", new lua_CSFunction(DGTweeningTweenParamsWrap._m_SetUpdate));
    XLua.Utils.RegisterFunc(L, -3, "OnStart", new lua_CSFunction(DGTweeningTweenParamsWrap._m_OnStart));
    XLua.Utils.RegisterFunc(L, -3, "OnPlay", new lua_CSFunction(DGTweeningTweenParamsWrap._m_OnPlay));
    XLua.Utils.RegisterFunc(L, -3, "OnRewind", new lua_CSFunction(DGTweeningTweenParamsWrap._m_OnRewind));
    XLua.Utils.RegisterFunc(L, -3, "OnUpdate", new lua_CSFunction(DGTweeningTweenParamsWrap._m_OnUpdate));
    XLua.Utils.RegisterFunc(L, -3, "OnStepComplete", new lua_CSFunction(DGTweeningTweenParamsWrap._m_OnStepComplete));
    XLua.Utils.RegisterFunc(L, -3, "OnComplete", new lua_CSFunction(DGTweeningTweenParamsWrap._m_OnComplete));
    XLua.Utils.RegisterFunc(L, -3, "OnKill", new lua_CSFunction(DGTweeningTweenParamsWrap._m_OnKill));
    XLua.Utils.RegisterFunc(L, -3, "OnWaypointChange", new lua_CSFunction(DGTweeningTweenParamsWrap._m_OnWaypointChange));
    XLua.Utils.RegisterFunc(L, -3, "SetDelay", new lua_CSFunction(DGTweeningTweenParamsWrap._m_SetDelay));
    XLua.Utils.RegisterFunc(L, -3, "SetRelative", new lua_CSFunction(DGTweeningTweenParamsWrap._m_SetRelative));
    XLua.Utils.RegisterFunc(L, -3, "SetSpeedBased", new lua_CSFunction(DGTweeningTweenParamsWrap._m_SetSpeedBased));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(DGTweeningTweenParamsWrap.__CreateInstance), 2, 0, 0);
    XLua.Utils.RegisterObject(L, translator, -4, "Params", (object) TweenParams.Params);
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        TweenParams o = new TweenParams();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.TweenParams constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clear(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams o = ((TweenParams) objectTranslator.FastGetCSObj(L, 1)).Clear();
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAutoKill(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams csObj = (TweenParams) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool autoKillOnCompletion = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        TweenParams o = csObj.SetAutoKill(autoKillOnCompletion);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 1)
      {
        TweenParams o = csObj.SetAutoKill();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.TweenParams.SetAutoKill!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetId(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams o = ((TweenParams) objectTranslator.FastGetCSObj(L, 1)).SetId(objectTranslator.GetObject(L, 2, typeof (object)));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTarget(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams o = ((TweenParams) objectTranslator.FastGetCSObj(L, 1)).SetTarget(objectTranslator.GetObject(L, 2, typeof (object)));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLoops(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams csObj = (TweenParams) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<LoopType?>(L, 3))
      {
        int loops = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        LoopType? v;
        objectTranslator.Get<LoopType?>(L, 3, out v);
        TweenParams o = csObj.SetLoops(loops, v);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          int loops = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          TweenParams o = csObj.SetLoops(loops);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.TweenParams.SetLoops!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetEase(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams csObj = (TweenParams) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<AnimationCurve>(L, 2))
      {
        AnimationCurve animCurve = (AnimationCurve) objectTranslator.GetObject(L, 2, typeof (AnimationCurve));
        TweenParams o = csObj.SetEase(animCurve);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<EaseFunction>(L, 2))
      {
        EaseFunction customEase = objectTranslator.GetDelegate<EaseFunction>(L, 2);
        TweenParams o = csObj.SetEase(customEase);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && objectTranslator.Assignable<Ease>(L, 2) && objectTranslator.Assignable<float?>(L, 3) && objectTranslator.Assignable<float?>(L, 4))
      {
        Ease val;
        objectTranslator.Get(L, 2, out val);
        float? v1;
        objectTranslator.Get<float?>(L, 3, out v1);
        float? v2;
        objectTranslator.Get<float?>(L, 4, out v2);
        TweenParams o = csObj.SetEase(val, v1, v2);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && objectTranslator.Assignable<Ease>(L, 2) && objectTranslator.Assignable<float?>(L, 3))
      {
        Ease val;
        objectTranslator.Get(L, 2, out val);
        float? v;
        objectTranslator.Get<float?>(L, 3, out v);
        TweenParams o = csObj.SetEase(val, v);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Ease>(L, 2))
        {
          Ease val;
          objectTranslator.Get(L, 2, out val);
          TweenParams o = csObj.SetEase(val);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.TweenParams.SetEase!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRecyclable(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams csObj = (TweenParams) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool recyclable = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        TweenParams o = csObj.SetRecyclable(recyclable);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 1)
      {
        TweenParams o = csObj.SetRecyclable();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.TweenParams.SetRecyclable!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetUpdate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams csObj = (TweenParams) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool isIndependentUpdate = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        TweenParams o = csObj.SetUpdate(isIndependentUpdate);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && objectTranslator.Assignable<UpdateType>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        UpdateType val;
        objectTranslator.Get(L, 2, out val);
        bool isIndependentUpdate = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        TweenParams o = csObj.SetUpdate(val, isIndependentUpdate);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<UpdateType>(L, 2))
        {
          UpdateType val;
          objectTranslator.Get(L, 2, out val);
          TweenParams o = csObj.SetUpdate(val);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.TweenParams.SetUpdate!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnStart(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams o = ((TweenParams) objectTranslator.FastGetCSObj(L, 1)).OnStart(objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPlay(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams o = ((TweenParams) objectTranslator.FastGetCSObj(L, 1)).OnPlay(objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnRewind(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams o = ((TweenParams) objectTranslator.FastGetCSObj(L, 1)).OnRewind(objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnUpdate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams o = ((TweenParams) objectTranslator.FastGetCSObj(L, 1)).OnUpdate(objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnStepComplete(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams o = ((TweenParams) objectTranslator.FastGetCSObj(L, 1)).OnStepComplete(objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnComplete(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams o = ((TweenParams) objectTranslator.FastGetCSObj(L, 1)).OnComplete(objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnKill(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams o = ((TweenParams) objectTranslator.FastGetCSObj(L, 1)).OnKill(objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnWaypointChange(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams o = ((TweenParams) objectTranslator.FastGetCSObj(L, 1)).OnWaypointChange(objectTranslator.GetDelegate<TweenCallback<int>>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetDelay(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams o = ((TweenParams) objectTranslator.FastGetCSObj(L, 1)).SetDelay((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRelative(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams csObj = (TweenParams) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool isRelative = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        TweenParams o = csObj.SetRelative(isRelative);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 1)
      {
        TweenParams o = csObj.SetRelative();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.TweenParams.SetRelative!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSpeedBased(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenParams csObj = (TweenParams) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool isSpeedBased = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        TweenParams o = csObj.SetSpeedBased(isSpeedBased);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 1)
      {
        TweenParams o = csObj.SetSpeedBased();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.TweenParams.SetSpeedBased!");
  }
}
