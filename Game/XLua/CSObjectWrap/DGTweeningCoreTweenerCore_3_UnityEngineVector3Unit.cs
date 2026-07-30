// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (TweenerCore<Vector3, Vector3, VectorOptions>);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 28, 6, 6);
    XLua.Utils.RegisterFunc(L, -3, "ChangeStartValue", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_ChangeStartValue));
    XLua.Utils.RegisterFunc(L, -3, "ChangeEndValue", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_ChangeEndValue));
    XLua.Utils.RegisterFunc(L, -3, "ChangeValues", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_ChangeValues));
    XLua.Utils.RegisterFunc(L, -3, "Pause", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_Pause));
    XLua.Utils.RegisterFunc(L, -3, "Play", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_Play));
    XLua.Utils.RegisterFunc(L, -3, "SetAutoKill", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_SetAutoKill));
    XLua.Utils.RegisterFunc(L, -3, "SetId", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_SetId));
    XLua.Utils.RegisterFunc(L, -3, "SetLink", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_SetLink));
    XLua.Utils.RegisterFunc(L, -3, "SetTarget", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_SetTarget));
    XLua.Utils.RegisterFunc(L, -3, "SetLoops", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_SetLoops));
    XLua.Utils.RegisterFunc(L, -3, "SetEase", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_SetEase));
    XLua.Utils.RegisterFunc(L, -3, "SetRecyclable", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_SetRecyclable));
    XLua.Utils.RegisterFunc(L, -3, "SetUpdate", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_SetUpdate));
    XLua.Utils.RegisterFunc(L, -3, "OnStart", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_OnStart));
    XLua.Utils.RegisterFunc(L, -3, "OnPlay", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_OnPlay));
    XLua.Utils.RegisterFunc(L, -3, "OnPause", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_OnPause));
    XLua.Utils.RegisterFunc(L, -3, "OnRewind", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_OnRewind));
    XLua.Utils.RegisterFunc(L, -3, "OnUpdate", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_OnUpdate));
    XLua.Utils.RegisterFunc(L, -3, "OnStepComplete", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_OnStepComplete));
    XLua.Utils.RegisterFunc(L, -3, "OnComplete", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_OnComplete));
    XLua.Utils.RegisterFunc(L, -3, "OnKill", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_OnKill));
    XLua.Utils.RegisterFunc(L, -3, "OnWaypointChange", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_OnWaypointChange));
    XLua.Utils.RegisterFunc(L, -3, "SetAs", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_SetAs));
    XLua.Utils.RegisterFunc(L, -3, "From", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_From));
    XLua.Utils.RegisterFunc(L, -3, "SetDelay", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_SetDelay));
    XLua.Utils.RegisterFunc(L, -3, "SetRelative", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_SetRelative));
    XLua.Utils.RegisterFunc(L, -3, "SetSpeedBased", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_SetSpeedBased));
    XLua.Utils.RegisterFunc(L, -3, "SetOptions", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._m_SetOptions));
    XLua.Utils.RegisterFunc(L, -2, "startValue", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._g_get_startValue));
    XLua.Utils.RegisterFunc(L, -2, "endValue", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._g_get_endValue));
    XLua.Utils.RegisterFunc(L, -2, "changeValue", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._g_get_changeValue));
    XLua.Utils.RegisterFunc(L, -2, "plugOptions", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._g_get_plugOptions));
    XLua.Utils.RegisterFunc(L, -2, "getter", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._g_get_getter));
    XLua.Utils.RegisterFunc(L, -2, "setter", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._g_get_setter));
    XLua.Utils.RegisterFunc(L, -1, "startValue", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._s_set_startValue));
    XLua.Utils.RegisterFunc(L, -1, "endValue", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._s_set_endValue));
    XLua.Utils.RegisterFunc(L, -1, "changeValue", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._s_set_changeValue));
    XLua.Utils.RegisterFunc(L, -1, "plugOptions", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._s_set_plugOptions));
    XLua.Utils.RegisterFunc(L, -1, "getter", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._s_set_getter));
    XLua.Utils.RegisterFunc(L, -1, "setter", new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap._s_set_setter));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(DGTweeningCoreTweenerCore_3_UnityEngineVector3UnityEngineVector3DGTweeningPluginsOptionsVectorOptions_Wrap.__CreateInstance), 1, 0, 0);
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeStartValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        object newStartValue = objectTranslator.GetObject(L, 2, typeof (object));
        float newDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Tweener o = csObj.ChangeStartValue(newStartValue, newDuration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object newStartValue = objectTranslator.GetObject(L, 2, typeof (object));
        Tweener o = csObj.ChangeStartValue(newStartValue, -1f);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float newDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        TweenerCore<Vector3, Vector3, VectorOptions> o = csObj.ChangeStartValue(val, newDuration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          Vector3 val;
          objectTranslator.Get(L, 2, out val);
          TweenerCore<Vector3, Vector3, VectorOptions> o = csObj.ChangeStartValue(val);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions>.ChangeStartValue!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeEndValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        object newEndValue = objectTranslator.GetObject(L, 2, typeof (object));
        bool snapStartValue = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        Tweener o = csObj.ChangeEndValue(newEndValue, snapStartValue);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        bool snapStartValue = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        TweenerCore<Vector3, Vector3, VectorOptions> o = csObj.ChangeEndValue(val, snapStartValue);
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
        Tweener o = csObj.ChangeEndValue(newEndValue, newDuration, false);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object newEndValue = objectTranslator.GetObject(L, 2, typeof (object));
        Tweener o = csObj.ChangeEndValue(newEndValue, -1f, false);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float newDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapStartValue = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector3, Vector3, VectorOptions> o = csObj.ChangeEndValue(val, newDuration, snapStartValue);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float newDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        TweenerCore<Vector3, Vector3, VectorOptions> o = csObj.ChangeEndValue(val, newDuration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          Vector3 val;
          objectTranslator.Get(L, 2, out val);
          TweenerCore<Vector3, Vector3, VectorOptions> o = csObj.ChangeEndValue(val);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions>.ChangeEndValue!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeValues(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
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
      if (num == 3 && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<object>(L, 3))
      {
        object newStartValue = objectTranslator.GetObject(L, 2, typeof (object));
        object newEndValue = objectTranslator.GetObject(L, 3, typeof (object));
        Tweener o = csObj.ChangeValues(newStartValue, newEndValue, -1f);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector3 val1;
        objectTranslator.Get(L, 2, out val1);
        Vector3 val2;
        objectTranslator.Get(L, 3, out val2);
        float newDuration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        TweenerCore<Vector3, Vector3, VectorOptions> o = csObj.ChangeValues(val1, val2, newDuration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          if (objectTranslator.Assignable<Vector3>(L, 3))
          {
            Vector3 val3;
            objectTranslator.Get(L, 2, out val3);
            Vector3 val4;
            objectTranslator.Get(L, 3, out val4);
            TweenerCore<Vector3, Vector3, VectorOptions> o = csObj.ChangeValues(val3, val4);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions>.ChangeValues!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Pause(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> o = TweenExtensions.Pause<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1));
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
      TweenerCore<Vector3, Vector3, VectorOptions> o = TweenExtensions.Play<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1));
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
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          TweenerCore<Vector3, Vector3, VectorOptions> o1 = TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool autoKillOnCompletion = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            TweenerCore<Vector3, Vector3, VectorOptions> o2 = TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, autoKillOnCompletion);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions>.SetAutoKill!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetId(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int intId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetId<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, intId);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object objectId = objectTranslator.GetObject(L, 2, typeof (object));
        TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetId<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, objectId);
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
        TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetId<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, stringId);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions>.SetId!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLink(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<GameObject>(L, 2))
      {
        GameObject gameObject = (GameObject) objectTranslator.GetObject(L, 2, typeof (GameObject));
        TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetLink<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, gameObject);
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
            TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetLink<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, gameObject, v);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions>.SetLink!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTarget(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetTarget<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetObject(L, 2, typeof (object)));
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
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int loops = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, loops);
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
            TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, loops, val);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions>.SetLoops!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetEase(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Ease>(L, 2))
      {
        Ease val;
        objectTranslator.Get(L, 2, out val);
        TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, val);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<AnimationCurve>(L, 2))
      {
        AnimationCurve animCurve = (AnimationCurve) objectTranslator.GetObject(L, 2, typeof (AnimationCurve));
        TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, animCurve);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<EaseFunction>(L, 2))
      {
        EaseFunction customEase = objectTranslator.GetDelegate<EaseFunction>(L, 2);
        TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, customEase);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && objectTranslator.Assignable<Ease>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Ease val;
        objectTranslator.Get(L, 2, out val);
        float overshoot = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, val, overshoot);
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
              TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, val, amplitude, period);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions>.SetEase!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRecyclable(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          TweenerCore<Vector3, Vector3, VectorOptions> o1 = TweenSettingsExtensions.SetRecyclable<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool recyclable = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            TweenerCore<Vector3, Vector3, VectorOptions> o2 = TweenSettingsExtensions.SetRecyclable<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, recyclable);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions>.SetRecyclable!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetUpdate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool isIndependentUpdate = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, isIndependentUpdate);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<UpdateType>(L, 2))
      {
        UpdateType val;
        objectTranslator.Get(L, 2, out val);
        TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, val);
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
            TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, val, isIndependentUpdate);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions>.SetUpdate!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnStart(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.OnStart<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.OnPlay<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.OnPause<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.OnRewind<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.OnUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.OnStepComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.OnKill<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
      TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.OnWaypointChange<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback<int>>(L, 2));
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
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Tween>(L, 2))
      {
        Tween asTween = (Tween) objectTranslator.GetObject(L, 2, typeof (Tween));
        TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetAs<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, asTween);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<TweenParams>(L, 2))
        {
          TweenParams tweenParams = (TweenParams) objectTranslator.GetObject(L, 2, typeof (TweenParams));
          TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetAs<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, tweenParams);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions>.SetAs!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_From(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1)
      {
        TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.From<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool isRelative = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.From<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, isRelative);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        float fromValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        bool setImmediately = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.From(csObj, fromValue, setImmediately);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          float fromValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
          TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.From(csObj, fromValue);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions>.From!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetDelay(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> o = TweenSettingsExtensions.SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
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
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          TweenerCore<Vector3, Vector3, VectorOptions> o1 = TweenSettingsExtensions.SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool isRelative = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            TweenerCore<Vector3, Vector3, VectorOptions> o2 = TweenSettingsExtensions.SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, isRelative);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions>.SetRelative!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSpeedBased(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          TweenerCore<Vector3, Vector3, VectorOptions> o1 = TweenSettingsExtensions.SetSpeedBased<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool isSpeedBased = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            TweenerCore<Vector3, Vector3, VectorOptions> o2 = TweenSettingsExtensions.SetSpeedBased<TweenerCore<Vector3, Vector3, VectorOptions>>(csObj, isSpeedBased);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions>.SetSpeedBased!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetOptions(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        Tweener o = TweenSettingsExtensions.SetOptions(csObj, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && objectTranslator.Assignable<AxisConstraint>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        AxisConstraint val;
        objectTranslator.Get(L, 2, out val);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        Tweener o = TweenSettingsExtensions.SetOptions(csObj, val, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<AxisConstraint>(L, 2))
        {
          AxisConstraint val;
          objectTranslator.Get(L, 2, out val);
          Tweener o = TweenSettingsExtensions.SetOptions(csObj, val);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions>.SetOptions!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_startValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.startValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_endValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.endValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_changeValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.changeValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_plugOptions(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.plugOptions);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_getter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.getter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_setter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.setter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_startValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.startValue = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_endValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.endValue = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_changeValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.changeValue = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_plugOptions(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3, VectorOptions> csObj = (TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1);
      VectorOptions v;
      objectTranslator.Get<VectorOptions>(L, 2, out v);
      csObj.plugOptions = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_getter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1)).getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_setter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TweenerCore<Vector3, Vector3, VectorOptions>) objectTranslator.FastGetCSObj(L, 1)).setter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
