// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningSequenceWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningSequenceWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Sequence);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 32 /*0x20*/, 0, 0);
    XLua.Utils.RegisterFunc(L, -3, "Pause", new lua_CSFunction(DGTweeningSequenceWrap._m_Pause));
    XLua.Utils.RegisterFunc(L, -3, "Play", new lua_CSFunction(DGTweeningSequenceWrap._m_Play));
    XLua.Utils.RegisterFunc(L, -3, "SetAutoKill", new lua_CSFunction(DGTweeningSequenceWrap._m_SetAutoKill));
    XLua.Utils.RegisterFunc(L, -3, "SetId", new lua_CSFunction(DGTweeningSequenceWrap._m_SetId));
    XLua.Utils.RegisterFunc(L, -3, "SetLink", new lua_CSFunction(DGTweeningSequenceWrap._m_SetLink));
    XLua.Utils.RegisterFunc(L, -3, "SetTarget", new lua_CSFunction(DGTweeningSequenceWrap._m_SetTarget));
    XLua.Utils.RegisterFunc(L, -3, "SetLoops", new lua_CSFunction(DGTweeningSequenceWrap._m_SetLoops));
    XLua.Utils.RegisterFunc(L, -3, "SetEase", new lua_CSFunction(DGTweeningSequenceWrap._m_SetEase));
    XLua.Utils.RegisterFunc(L, -3, "SetRecyclable", new lua_CSFunction(DGTweeningSequenceWrap._m_SetRecyclable));
    XLua.Utils.RegisterFunc(L, -3, "SetUpdate", new lua_CSFunction(DGTweeningSequenceWrap._m_SetUpdate));
    XLua.Utils.RegisterFunc(L, -3, "OnStart", new lua_CSFunction(DGTweeningSequenceWrap._m_OnStart));
    XLua.Utils.RegisterFunc(L, -3, "OnPlay", new lua_CSFunction(DGTweeningSequenceWrap._m_OnPlay));
    XLua.Utils.RegisterFunc(L, -3, "OnPause", new lua_CSFunction(DGTweeningSequenceWrap._m_OnPause));
    XLua.Utils.RegisterFunc(L, -3, "OnRewind", new lua_CSFunction(DGTweeningSequenceWrap._m_OnRewind));
    XLua.Utils.RegisterFunc(L, -3, "OnUpdate", new lua_CSFunction(DGTweeningSequenceWrap._m_OnUpdate));
    XLua.Utils.RegisterFunc(L, -3, "OnStepComplete", new lua_CSFunction(DGTweeningSequenceWrap._m_OnStepComplete));
    XLua.Utils.RegisterFunc(L, -3, "OnComplete", new lua_CSFunction(DGTweeningSequenceWrap._m_OnComplete));
    XLua.Utils.RegisterFunc(L, -3, "OnKill", new lua_CSFunction(DGTweeningSequenceWrap._m_OnKill));
    XLua.Utils.RegisterFunc(L, -3, "OnWaypointChange", new lua_CSFunction(DGTweeningSequenceWrap._m_OnWaypointChange));
    XLua.Utils.RegisterFunc(L, -3, "SetAs", new lua_CSFunction(DGTweeningSequenceWrap._m_SetAs));
    XLua.Utils.RegisterFunc(L, -3, "Append", new lua_CSFunction(DGTweeningSequenceWrap._m_Append));
    XLua.Utils.RegisterFunc(L, -3, "Prepend", new lua_CSFunction(DGTweeningSequenceWrap._m_Prepend));
    XLua.Utils.RegisterFunc(L, -3, "Join", new lua_CSFunction(DGTweeningSequenceWrap._m_Join));
    XLua.Utils.RegisterFunc(L, -3, "Insert", new lua_CSFunction(DGTweeningSequenceWrap._m_Insert));
    XLua.Utils.RegisterFunc(L, -3, "AppendInterval", new lua_CSFunction(DGTweeningSequenceWrap._m_AppendInterval));
    XLua.Utils.RegisterFunc(L, -3, "PrependInterval", new lua_CSFunction(DGTweeningSequenceWrap._m_PrependInterval));
    XLua.Utils.RegisterFunc(L, -3, "AppendCallback", new lua_CSFunction(DGTweeningSequenceWrap._m_AppendCallback));
    XLua.Utils.RegisterFunc(L, -3, "PrependCallback", new lua_CSFunction(DGTweeningSequenceWrap._m_PrependCallback));
    XLua.Utils.RegisterFunc(L, -3, "InsertCallback", new lua_CSFunction(DGTweeningSequenceWrap._m_InsertCallback));
    XLua.Utils.RegisterFunc(L, -3, "SetDelay", new lua_CSFunction(DGTweeningSequenceWrap._m_SetDelay));
    XLua.Utils.RegisterFunc(L, -3, "SetRelative", new lua_CSFunction(DGTweeningSequenceWrap._m_SetRelative));
    XLua.Utils.RegisterFunc(L, -3, "SetSpeedBased", new lua_CSFunction(DGTweeningSequenceWrap._m_SetSpeedBased));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(DGTweeningSequenceWrap.__CreateInstance), 1, 0, 0);
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "DG.Tweening.Sequence does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Pause(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence o = TweenExtensions.Pause<Sequence>((Sequence) objectTranslator.FastGetCSObj(L, 1));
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
      Sequence o = TweenExtensions.Play<Sequence>((Sequence) objectTranslator.FastGetCSObj(L, 1));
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
      Sequence csObj = (Sequence) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          Sequence o1 = TweenSettingsExtensions.SetAutoKill<Sequence>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool autoKillOnCompletion = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            Sequence o2 = TweenSettingsExtensions.SetAutoKill<Sequence>(csObj, autoKillOnCompletion);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Sequence.SetAutoKill!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetId(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence csObj = (Sequence) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int intId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Sequence o = TweenSettingsExtensions.SetId<Sequence>(csObj, intId);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object objectId = objectTranslator.GetObject(L, 2, typeof (object));
        Sequence o = TweenSettingsExtensions.SetId<Sequence>(csObj, objectId);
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
        Sequence o = TweenSettingsExtensions.SetId<Sequence>(csObj, stringId);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Sequence.SetId!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLink(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence csObj = (Sequence) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<GameObject>(L, 2))
      {
        GameObject gameObject = (GameObject) objectTranslator.GetObject(L, 2, typeof (GameObject));
        Sequence o = TweenSettingsExtensions.SetLink<Sequence>(csObj, gameObject);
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
            Sequence o = TweenSettingsExtensions.SetLink<Sequence>(csObj, gameObject, v);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Sequence.SetLink!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTarget(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence o = TweenSettingsExtensions.SetTarget<Sequence>((Sequence) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetObject(L, 2, typeof (object)));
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
      Sequence csObj = (Sequence) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int loops = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Sequence o = TweenSettingsExtensions.SetLoops<Sequence>(csObj, loops);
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
            Sequence o = TweenSettingsExtensions.SetLoops<Sequence>(csObj, loops, val);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Sequence.SetLoops!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetEase(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence csObj = (Sequence) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Ease>(L, 2))
      {
        Ease val;
        objectTranslator.Get(L, 2, out val);
        Sequence o = TweenSettingsExtensions.SetEase<Sequence>(csObj, val);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<AnimationCurve>(L, 2))
      {
        AnimationCurve animCurve = (AnimationCurve) objectTranslator.GetObject(L, 2, typeof (AnimationCurve));
        Sequence o = TweenSettingsExtensions.SetEase<Sequence>(csObj, animCurve);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<EaseFunction>(L, 2))
      {
        EaseFunction customEase = objectTranslator.GetDelegate<EaseFunction>(L, 2);
        Sequence o = TweenSettingsExtensions.SetEase<Sequence>(csObj, customEase);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && objectTranslator.Assignable<Ease>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Ease val;
        objectTranslator.Get(L, 2, out val);
        float overshoot = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Sequence o = TweenSettingsExtensions.SetEase<Sequence>(csObj, val, overshoot);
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
              Sequence o = TweenSettingsExtensions.SetEase<Sequence>(csObj, val, amplitude, period);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Sequence.SetEase!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRecyclable(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence csObj = (Sequence) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          Sequence o1 = TweenSettingsExtensions.SetRecyclable<Sequence>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool recyclable = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            Sequence o2 = TweenSettingsExtensions.SetRecyclable<Sequence>(csObj, recyclable);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Sequence.SetRecyclable!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetUpdate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence csObj = (Sequence) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool isIndependentUpdate = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        Sequence o = TweenSettingsExtensions.SetUpdate<Sequence>(csObj, isIndependentUpdate);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<UpdateType>(L, 2))
      {
        UpdateType val;
        objectTranslator.Get(L, 2, out val);
        Sequence o = TweenSettingsExtensions.SetUpdate<Sequence>(csObj, val);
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
            Sequence o = TweenSettingsExtensions.SetUpdate<Sequence>(csObj, val, isIndependentUpdate);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Sequence.SetUpdate!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnStart(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence o = TweenSettingsExtensions.OnStart<Sequence>((Sequence) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      Sequence o = TweenSettingsExtensions.OnPlay<Sequence>((Sequence) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      Sequence o = TweenSettingsExtensions.OnPause<Sequence>((Sequence) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      Sequence o = TweenSettingsExtensions.OnRewind<Sequence>((Sequence) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      Sequence o = TweenSettingsExtensions.OnUpdate<Sequence>((Sequence) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      Sequence o = TweenSettingsExtensions.OnStepComplete<Sequence>((Sequence) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      Sequence o = TweenSettingsExtensions.OnComplete<Sequence>((Sequence) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      Sequence o = TweenSettingsExtensions.OnKill<Sequence>((Sequence) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      Sequence o = TweenSettingsExtensions.OnWaypointChange<Sequence>((Sequence) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback<int>>(L, 2));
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
      Sequence csObj = (Sequence) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Tween>(L, 2))
      {
        Tween asTween = (Tween) objectTranslator.GetObject(L, 2, typeof (Tween));
        Sequence o = TweenSettingsExtensions.SetAs<Sequence>(csObj, asTween);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<TweenParams>(L, 2))
        {
          TweenParams tweenParams = (TweenParams) objectTranslator.GetObject(L, 2, typeof (TweenParams));
          Sequence o = TweenSettingsExtensions.SetAs<Sequence>(csObj, tweenParams);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Sequence.SetAs!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Append(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence o = TweenSettingsExtensions.Append((Sequence) objectTranslator.FastGetCSObj(L, 1), (Tween) objectTranslator.GetObject(L, 2, typeof (Tween)));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Prepend(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence o = TweenSettingsExtensions.Prepend((Sequence) objectTranslator.FastGetCSObj(L, 1), (Tween) objectTranslator.GetObject(L, 2, typeof (Tween)));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Join(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence o = TweenSettingsExtensions.Join((Sequence) objectTranslator.FastGetCSObj(L, 1), (Tween) objectTranslator.GetObject(L, 2, typeof (Tween)));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Insert(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence o = TweenSettingsExtensions.Insert((Sequence) objectTranslator.FastGetCSObj(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2), (Tween) objectTranslator.GetObject(L, 3, typeof (Tween)));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AppendInterval(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence o = TweenSettingsExtensions.AppendInterval((Sequence) objectTranslator.FastGetCSObj(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PrependInterval(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence o = TweenSettingsExtensions.PrependInterval((Sequence) objectTranslator.FastGetCSObj(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AppendCallback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence o = TweenSettingsExtensions.AppendCallback((Sequence) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PrependCallback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence o = TweenSettingsExtensions.PrependCallback((Sequence) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InsertCallback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence o = TweenSettingsExtensions.InsertCallback((Sequence) objectTranslator.FastGetCSObj(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2), objectTranslator.GetDelegate<TweenCallback>(L, 3));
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
      Sequence o = TweenSettingsExtensions.SetDelay<Sequence>((Sequence) objectTranslator.FastGetCSObj(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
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
      Sequence csObj = (Sequence) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          Sequence o1 = TweenSettingsExtensions.SetRelative<Sequence>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool isRelative = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            Sequence o2 = TweenSettingsExtensions.SetRelative<Sequence>(csObj, isRelative);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Sequence.SetRelative!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSpeedBased(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence csObj = (Sequence) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          Sequence o1 = TweenSettingsExtensions.SetSpeedBased<Sequence>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool isSpeedBased = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            Sequence o2 = TweenSettingsExtensions.SetSpeedBased<Sequence>(csObj, isSpeedBased);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Sequence.SetSpeedBased!");
  }
}
