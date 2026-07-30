// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningTweenerWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningTweenerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Tweener);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 27, 0, 0);
    XLua.Utils.RegisterFunc(L, -3, "ChangeStartValue", new lua_CSFunction(DGTweeningTweenerWrap._m_ChangeStartValue));
    XLua.Utils.RegisterFunc(L, -3, "ChangeEndValue", new lua_CSFunction(DGTweeningTweenerWrap._m_ChangeEndValue));
    XLua.Utils.RegisterFunc(L, -3, "ChangeValues", new lua_CSFunction(DGTweeningTweenerWrap._m_ChangeValues));
    XLua.Utils.RegisterFunc(L, -3, "Pause", new lua_CSFunction(DGTweeningTweenerWrap._m_Pause));
    XLua.Utils.RegisterFunc(L, -3, "Play", new lua_CSFunction(DGTweeningTweenerWrap._m_Play));
    XLua.Utils.RegisterFunc(L, -3, "SetAutoKill", new lua_CSFunction(DGTweeningTweenerWrap._m_SetAutoKill));
    XLua.Utils.RegisterFunc(L, -3, "SetId", new lua_CSFunction(DGTweeningTweenerWrap._m_SetId));
    XLua.Utils.RegisterFunc(L, -3, "SetLink", new lua_CSFunction(DGTweeningTweenerWrap._m_SetLink));
    XLua.Utils.RegisterFunc(L, -3, "SetTarget", new lua_CSFunction(DGTweeningTweenerWrap._m_SetTarget));
    XLua.Utils.RegisterFunc(L, -3, "SetLoops", new lua_CSFunction(DGTweeningTweenerWrap._m_SetLoops));
    XLua.Utils.RegisterFunc(L, -3, "SetEase", new lua_CSFunction(DGTweeningTweenerWrap._m_SetEase));
    XLua.Utils.RegisterFunc(L, -3, "SetRecyclable", new lua_CSFunction(DGTweeningTweenerWrap._m_SetRecyclable));
    XLua.Utils.RegisterFunc(L, -3, "SetUpdate", new lua_CSFunction(DGTweeningTweenerWrap._m_SetUpdate));
    XLua.Utils.RegisterFunc(L, -3, "OnStart", new lua_CSFunction(DGTweeningTweenerWrap._m_OnStart));
    XLua.Utils.RegisterFunc(L, -3, "OnPlay", new lua_CSFunction(DGTweeningTweenerWrap._m_OnPlay));
    XLua.Utils.RegisterFunc(L, -3, "OnPause", new lua_CSFunction(DGTweeningTweenerWrap._m_OnPause));
    XLua.Utils.RegisterFunc(L, -3, "OnRewind", new lua_CSFunction(DGTweeningTweenerWrap._m_OnRewind));
    XLua.Utils.RegisterFunc(L, -3, "OnUpdate", new lua_CSFunction(DGTweeningTweenerWrap._m_OnUpdate));
    XLua.Utils.RegisterFunc(L, -3, "OnStepComplete", new lua_CSFunction(DGTweeningTweenerWrap._m_OnStepComplete));
    XLua.Utils.RegisterFunc(L, -3, "OnComplete", new lua_CSFunction(DGTweeningTweenerWrap._m_OnComplete));
    XLua.Utils.RegisterFunc(L, -3, "OnKill", new lua_CSFunction(DGTweeningTweenerWrap._m_OnKill));
    XLua.Utils.RegisterFunc(L, -3, "OnWaypointChange", new lua_CSFunction(DGTweeningTweenerWrap._m_OnWaypointChange));
    XLua.Utils.RegisterFunc(L, -3, "SetAs", new lua_CSFunction(DGTweeningTweenerWrap._m_SetAs));
    XLua.Utils.RegisterFunc(L, -3, "From", new lua_CSFunction(DGTweeningTweenerWrap._m_From));
    XLua.Utils.RegisterFunc(L, -3, "SetDelay", new lua_CSFunction(DGTweeningTweenerWrap._m_SetDelay));
    XLua.Utils.RegisterFunc(L, -3, "SetRelative", new lua_CSFunction(DGTweeningTweenerWrap._m_SetRelative));
    XLua.Utils.RegisterFunc(L, -3, "SetSpeedBased", new lua_CSFunction(DGTweeningTweenerWrap._m_SetSpeedBased));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(DGTweeningTweenerWrap.__CreateInstance), 1, 0, 0);
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "DG.Tweening.Tweener does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeStartValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener csObj = (Tweener) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        object newStartValue = objectTranslator.GetObject(L, 2, typeof (object));
        float newDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Tweener o = csObj.ChangeStartValue(newStartValue, newDuration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<object>(L, 2))
        {
          object newStartValue = objectTranslator.GetObject(L, 2, typeof (object));
          Tweener o = csObj.ChangeStartValue(newStartValue);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tweener.ChangeStartValue!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeEndValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener csObj = (Tweener) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        object newEndValue = objectTranslator.GetObject(L, 2, typeof (object));
        bool snapStartValue = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        Tweener o = csObj.ChangeEndValue(newEndValue, snapStartValue);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        object newEndValue = objectTranslator.GetObject(L, 2, typeof (object));
        float newDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapStartValue = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        Tweener o = csObj.ChangeEndValue(newEndValue, newDuration, snapStartValue);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        object newEndValue = objectTranslator.GetObject(L, 2, typeof (object));
        float newDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Tweener o = csObj.ChangeEndValue(newEndValue, newDuration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<object>(L, 2))
        {
          object newEndValue = objectTranslator.GetObject(L, 2, typeof (object));
          Tweener o = csObj.ChangeEndValue(newEndValue);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tweener.ChangeEndValue!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeValues(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener csObj = (Tweener) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<object>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        object newStartValue = objectTranslator.GetObject(L, 2, typeof (object));
        object newEndValue = objectTranslator.GetObject(L, 3, typeof (object));
        float newDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Tweener o = csObj.ChangeValues(newStartValue, newEndValue, newDuration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<object>(L, 2))
        {
          if (objectTranslator.Assignable<object>(L, 3))
          {
            object newStartValue = objectTranslator.GetObject(L, 2, typeof (object));
            object newEndValue = objectTranslator.GetObject(L, 3, typeof (object));
            Tweener o = csObj.ChangeValues(newStartValue, newEndValue);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tweener.ChangeValues!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Pause(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener o = TweenExtensions.Pause<Tweener>((Tweener) objectTranslator.FastGetCSObj(L, 1));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Play(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener o = TweenExtensions.Play<Tweener>((Tweener) objectTranslator.FastGetCSObj(L, 1));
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
      Tweener csObj = (Tweener) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          Tweener o1 = TweenSettingsExtensions.SetAutoKill<Tweener>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool autoKillOnCompletion = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            Tweener o2 = TweenSettingsExtensions.SetAutoKill<Tweener>(csObj, autoKillOnCompletion);
            objectTranslator.Push(L, (object) o2);
            return 1;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tweener.SetAutoKill!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetId(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener csObj = (Tweener) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int intId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Tweener o = TweenSettingsExtensions.SetId<Tweener>(csObj, intId);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object objectId = objectTranslator.GetObject(L, 2, typeof (object));
        Tweener o = TweenSettingsExtensions.SetId<Tweener>(csObj, objectId);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        string stringId = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Tweener o = TweenSettingsExtensions.SetId<Tweener>(csObj, stringId);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tweener.SetId!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLink(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener csObj = (Tweener) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<GameObject>(L, 2))
      {
        GameObject gameObject = (GameObject) objectTranslator.GetObject(L, 2, typeof (GameObject));
        Tweener o = TweenSettingsExtensions.SetLink<Tweener>(csObj, gameObject);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<GameObject>(L, 2))
        {
          if (objectTranslator.Assignable<LinkBehaviour>(L, 3))
          {
            GameObject gameObject = (GameObject) objectTranslator.GetObject(L, 2, typeof (GameObject));
            LinkBehaviour v;
            objectTranslator.Get<LinkBehaviour>(L, 3, out v);
            Tweener o = TweenSettingsExtensions.SetLink<Tweener>(csObj, gameObject, v);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tweener.SetLink!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTarget(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener o = TweenSettingsExtensions.SetTarget<Tweener>((Tweener) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetObject(L, 2, typeof (object)));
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
      Tweener csObj = (Tweener) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int loops = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Tweener o = TweenSettingsExtensions.SetLoops<Tweener>(csObj, loops);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<LoopType>(L, 3))
          {
            int loops = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
            LoopType val;
            objectTranslator.Get(L, 3, out val);
            Tweener o = TweenSettingsExtensions.SetLoops<Tweener>(csObj, loops, val);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tweener.SetLoops!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetEase(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener csObj = (Tweener) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Ease>(L, 2))
      {
        Ease val;
        objectTranslator.Get(L, 2, out val);
        Tweener o = TweenSettingsExtensions.SetEase<Tweener>(csObj, val);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<AnimationCurve>(L, 2))
      {
        AnimationCurve animCurve = (AnimationCurve) objectTranslator.GetObject(L, 2, typeof (AnimationCurve));
        Tweener o = TweenSettingsExtensions.SetEase<Tweener>(csObj, animCurve);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<EaseFunction>(L, 2))
      {
        EaseFunction customEase = objectTranslator.GetDelegate<EaseFunction>(L, 2);
        Tweener o = TweenSettingsExtensions.SetEase<Tweener>(csObj, customEase);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && objectTranslator.Assignable<Ease>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Ease val;
        objectTranslator.Get(L, 2, out val);
        float overshoot = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Tweener o = TweenSettingsExtensions.SetEase<Tweener>(csObj, val, overshoot);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4)
      {
        if (objectTranslator.Assignable<Ease>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              Ease val;
              objectTranslator.Get(L, 2, out val);
              float amplitude = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
              float period = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
              Tweener o = TweenSettingsExtensions.SetEase<Tweener>(csObj, val, amplitude, period);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tweener.SetEase!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRecyclable(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener csObj = (Tweener) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          Tweener o1 = TweenSettingsExtensions.SetRecyclable<Tweener>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool recyclable = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            Tweener o2 = TweenSettingsExtensions.SetRecyclable<Tweener>(csObj, recyclable);
            objectTranslator.Push(L, (object) o2);
            return 1;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tweener.SetRecyclable!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetUpdate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener csObj = (Tweener) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool isIndependentUpdate = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        Tweener o = TweenSettingsExtensions.SetUpdate<Tweener>(csObj, isIndependentUpdate);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<UpdateType>(L, 2))
      {
        UpdateType val;
        objectTranslator.Get(L, 2, out val);
        Tweener o = TweenSettingsExtensions.SetUpdate<Tweener>(csObj, val);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<UpdateType>(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            UpdateType val;
            objectTranslator.Get(L, 2, out val);
            bool isIndependentUpdate = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            Tweener o = TweenSettingsExtensions.SetUpdate<Tweener>(csObj, val, isIndependentUpdate);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tweener.SetUpdate!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnStart(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener o = TweenSettingsExtensions.OnStart<Tweener>((Tweener) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      Tweener o = TweenSettingsExtensions.OnPlay<Tweener>((Tweener) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPause(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener o = TweenSettingsExtensions.OnPause<Tweener>((Tweener) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      Tweener o = TweenSettingsExtensions.OnRewind<Tweener>((Tweener) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      Tweener o = TweenSettingsExtensions.OnUpdate<Tweener>((Tweener) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      Tweener o = TweenSettingsExtensions.OnStepComplete<Tweener>((Tweener) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      Tweener o = TweenSettingsExtensions.OnComplete<Tweener>((Tweener) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      Tweener o = TweenSettingsExtensions.OnKill<Tweener>((Tweener) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      Tweener o = TweenSettingsExtensions.OnWaypointChange<Tweener>((Tweener) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback<int>>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener csObj = (Tweener) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Tween>(L, 2))
      {
        Tween asTween = (Tween) objectTranslator.GetObject(L, 2, typeof (Tween));
        Tweener o = TweenSettingsExtensions.SetAs<Tweener>(csObj, asTween);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<TweenParams>(L, 2))
        {
          TweenParams tweenParams = (TweenParams) objectTranslator.GetObject(L, 2, typeof (TweenParams));
          Tweener o = TweenSettingsExtensions.SetAs<Tweener>(csObj, tweenParams);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tweener.SetAs!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_From(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener csObj = (Tweener) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          Tweener o1 = TweenSettingsExtensions.From<Tweener>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool isRelative = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            Tweener o2 = TweenSettingsExtensions.From<Tweener>(csObj, isRelative);
            objectTranslator.Push(L, (object) o2);
            return 1;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tweener.From!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetDelay(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener o = TweenSettingsExtensions.SetDelay<Tweener>((Tweener) objectTranslator.FastGetCSObj(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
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
      Tweener csObj = (Tweener) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          Tweener o1 = TweenSettingsExtensions.SetRelative<Tweener>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool isRelative = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            Tweener o2 = TweenSettingsExtensions.SetRelative<Tweener>(csObj, isRelative);
            objectTranslator.Push(L, (object) o2);
            return 1;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tweener.SetRelative!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSpeedBased(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener csObj = (Tweener) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          Tweener o1 = TweenSettingsExtensions.SetSpeedBased<Tweener>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool isSpeedBased = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            Tweener o2 = TweenSettingsExtensions.SetSpeedBased<Tweener>(csObj, isSpeedBased);
            objectTranslator.Push(L, (object) o2);
            return 1;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tweener.SetSpeedBased!");
  }
}
