// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningCoreABSAnimationComponentWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using System;
using UnityEngine.Events;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningCoreABSAnimationComponentWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ABSAnimationComponent);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 9, 17, 17);
    XLua.Utils.RegisterFunc(L, -3, "DOPlay", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._m_DOPlay));
    XLua.Utils.RegisterFunc(L, -3, "DOPlayBackwards", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._m_DOPlayBackwards));
    XLua.Utils.RegisterFunc(L, -3, "DOPlayForward", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._m_DOPlayForward));
    XLua.Utils.RegisterFunc(L, -3, "DOPause", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._m_DOPause));
    XLua.Utils.RegisterFunc(L, -3, "DOTogglePause", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._m_DOTogglePause));
    XLua.Utils.RegisterFunc(L, -3, "DORewind", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._m_DORewind));
    XLua.Utils.RegisterFunc(L, -3, "DORestart", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._m_DORestart));
    XLua.Utils.RegisterFunc(L, -3, "DOComplete", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._m_DOComplete));
    XLua.Utils.RegisterFunc(L, -3, "DOKill", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._m_DOKill));
    XLua.Utils.RegisterFunc(L, -2, "updateType", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_updateType));
    XLua.Utils.RegisterFunc(L, -2, "isSpeedBased", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_isSpeedBased));
    XLua.Utils.RegisterFunc(L, -2, "hasOnStart", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_hasOnStart));
    XLua.Utils.RegisterFunc(L, -2, "hasOnPlay", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_hasOnPlay));
    XLua.Utils.RegisterFunc(L, -2, "hasOnUpdate", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_hasOnUpdate));
    XLua.Utils.RegisterFunc(L, -2, "hasOnStepComplete", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_hasOnStepComplete));
    XLua.Utils.RegisterFunc(L, -2, "hasOnComplete", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_hasOnComplete));
    XLua.Utils.RegisterFunc(L, -2, "hasOnTweenCreated", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_hasOnTweenCreated));
    XLua.Utils.RegisterFunc(L, -2, "hasOnRewind", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_hasOnRewind));
    XLua.Utils.RegisterFunc(L, -2, "onStart", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_onStart));
    XLua.Utils.RegisterFunc(L, -2, "onPlay", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_onPlay));
    XLua.Utils.RegisterFunc(L, -2, "onUpdate", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_onUpdate));
    XLua.Utils.RegisterFunc(L, -2, "onStepComplete", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_onStepComplete));
    XLua.Utils.RegisterFunc(L, -2, "onComplete", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_onComplete));
    XLua.Utils.RegisterFunc(L, -2, "onTweenCreated", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_onTweenCreated));
    XLua.Utils.RegisterFunc(L, -2, "onRewind", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_onRewind));
    XLua.Utils.RegisterFunc(L, -2, "tween", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._g_get_tween));
    XLua.Utils.RegisterFunc(L, -1, "updateType", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_updateType));
    XLua.Utils.RegisterFunc(L, -1, "isSpeedBased", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_isSpeedBased));
    XLua.Utils.RegisterFunc(L, -1, "hasOnStart", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_hasOnStart));
    XLua.Utils.RegisterFunc(L, -1, "hasOnPlay", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_hasOnPlay));
    XLua.Utils.RegisterFunc(L, -1, "hasOnUpdate", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_hasOnUpdate));
    XLua.Utils.RegisterFunc(L, -1, "hasOnStepComplete", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_hasOnStepComplete));
    XLua.Utils.RegisterFunc(L, -1, "hasOnComplete", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_hasOnComplete));
    XLua.Utils.RegisterFunc(L, -1, "hasOnTweenCreated", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_hasOnTweenCreated));
    XLua.Utils.RegisterFunc(L, -1, "hasOnRewind", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_hasOnRewind));
    XLua.Utils.RegisterFunc(L, -1, "onStart", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_onStart));
    XLua.Utils.RegisterFunc(L, -1, "onPlay", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_onPlay));
    XLua.Utils.RegisterFunc(L, -1, "onUpdate", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_onUpdate));
    XLua.Utils.RegisterFunc(L, -1, "onStepComplete", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_onStepComplete));
    XLua.Utils.RegisterFunc(L, -1, "onComplete", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_onComplete));
    XLua.Utils.RegisterFunc(L, -1, "onTweenCreated", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_onTweenCreated));
    XLua.Utils.RegisterFunc(L, -1, "onRewind", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_onRewind));
    XLua.Utils.RegisterFunc(L, -1, "tween", new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap._s_set_tween));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(DGTweeningCoreABSAnimationComponentWrap.__CreateInstance), 1, 0, 0);
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "DG.Tweening.Core.ABSAnimationComponent does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlay(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOPlay();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlayBackwards(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOPlayBackwards();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlayForward(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOPlayForward();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPause(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOPause();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOTogglePause(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOTogglePause();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DORewind(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DORewind();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DORestart(IntPtr L)
  {
    try
    {
      ABSAnimationComponent csObj = (ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          csObj.DORestart();
          return 0;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            csObj.DORestart(flag);
            return 0;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Core.ABSAnimationComponent.DORestart!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOComplete(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOComplete();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOKill(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOKill();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_updateType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ABSAnimationComponent csObj = (ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushDGTweeningUpdateType(L, csObj.updateType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isSpeedBased(IntPtr L)
  {
    try
    {
      ABSAnimationComponent csObj = (ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isSpeedBased);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hasOnStart(IntPtr L)
  {
    try
    {
      ABSAnimationComponent csObj = (ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.hasOnStart);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hasOnPlay(IntPtr L)
  {
    try
    {
      ABSAnimationComponent csObj = (ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.hasOnPlay);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hasOnUpdate(IntPtr L)
  {
    try
    {
      ABSAnimationComponent csObj = (ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.hasOnUpdate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hasOnStepComplete(IntPtr L)
  {
    try
    {
      ABSAnimationComponent csObj = (ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.hasOnStepComplete);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hasOnComplete(IntPtr L)
  {
    try
    {
      ABSAnimationComponent csObj = (ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.hasOnComplete);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hasOnTweenCreated(IntPtr L)
  {
    try
    {
      ABSAnimationComponent csObj = (ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.hasOnTweenCreated);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hasOnRewind(IntPtr L)
  {
    try
    {
      ABSAnimationComponent csObj = (ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.hasOnRewind);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onStart(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ABSAnimationComponent csObj = (ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onStart);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onPlay(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ABSAnimationComponent csObj = (ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onPlay);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onUpdate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ABSAnimationComponent csObj = (ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onUpdate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onStepComplete(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ABSAnimationComponent csObj = (ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onStepComplete);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onComplete(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ABSAnimationComponent csObj = (ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onComplete);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onTweenCreated(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ABSAnimationComponent csObj = (ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onTweenCreated);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onRewind(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ABSAnimationComponent csObj = (ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onRewind);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_tween(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ABSAnimationComponent csObj = (ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.tween);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_updateType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ABSAnimationComponent csObj = (ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1);
      UpdateType val;
      objectTranslator.Get(L, 2, out val);
      csObj.updateType = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isSpeedBased(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isSpeedBased = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_hasOnStart(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasOnStart = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_hasOnPlay(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasOnPlay = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_hasOnUpdate(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasOnUpdate = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_hasOnStepComplete(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasOnStepComplete = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_hasOnComplete(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasOnComplete = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_hasOnTweenCreated(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasOnTweenCreated = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_hasOnRewind(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasOnRewind = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onStart(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1)).onStart = (UnityEvent) objectTranslator.GetObject(L, 2, typeof (UnityEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onPlay(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1)).onPlay = (UnityEvent) objectTranslator.GetObject(L, 2, typeof (UnityEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onUpdate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1)).onUpdate = (UnityEvent) objectTranslator.GetObject(L, 2, typeof (UnityEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onStepComplete(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1)).onStepComplete = (UnityEvent) objectTranslator.GetObject(L, 2, typeof (UnityEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onComplete(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1)).onComplete = (UnityEvent) objectTranslator.GetObject(L, 2, typeof (UnityEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onTweenCreated(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1)).onTweenCreated = (UnityEvent) objectTranslator.GetObject(L, 2, typeof (UnityEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onRewind(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1)).onRewind = (UnityEvent) objectTranslator.GetObject(L, 2, typeof (UnityEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_tween(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ABSAnimationComponent) objectTranslator.FastGetCSObj(L, 1)).tween = (Tween) objectTranslator.GetObject(L, 2, typeof (Tween));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
