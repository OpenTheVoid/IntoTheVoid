// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.CODERORScriptsBeginnerGuidanceGuideManagerWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.BeginnerGuidance;
using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class CODERORScriptsBeginnerGuidanceGuideManagerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (GuideManager);
    Utils.BeginObjectRegister(type, L, translator, 0, 5, 1, 0);
    Utils.RegisterFunc(L, -3, "Init", new lua_CSFunction(CODERORScriptsBeginnerGuidanceGuideManagerWrap._m_Init));
    Utils.RegisterFunc(L, -3, "UnInit", new lua_CSFunction(CODERORScriptsBeginnerGuidanceGuideManagerWrap._m_UnInit));
    Utils.RegisterFunc(L, -3, "EnterMask", new lua_CSFunction(CODERORScriptsBeginnerGuidanceGuideManagerWrap._m_EnterMask));
    Utils.RegisterFunc(L, -3, "FixGuideTarget", new lua_CSFunction(CODERORScriptsBeginnerGuidanceGuideManagerWrap._m_FixGuideTarget));
    Utils.RegisterFunc(L, -3, "ExitMask", new lua_CSFunction(CODERORScriptsBeginnerGuidanceGuideManagerWrap._m_ExitMask));
    Utils.RegisterFunc(L, -2, "guideHandle", new lua_CSFunction(CODERORScriptsBeginnerGuidanceGuideManagerWrap._g_get_guideHandle));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(CODERORScriptsBeginnerGuidanceGuideManagerWrap.__CreateInstance), 1, 0, 0);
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
        GuideManager o = new GuideManager();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to CODEROR.Scripts.BeginnerGuidance.GuideManager constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Init(IntPtr L)
  {
    try
    {
      ((Singleton<GuideManager>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Init();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnInit(IntPtr L)
  {
    try
    {
      ((Singleton<GuideManager>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnInit();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnterMask(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuideManager csObj = (GuideManager) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<ShadowWaySht>(L, 2))
      {
        ShadowWaySht _shadowWaySht = (ShadowWaySht) objectTranslator.GetObject(L, 2, typeof (ShadowWaySht));
        csObj.EnterMask(_shadowWaySht);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<RectTransform>(L, 2))
        {
          RectTransform target = (RectTransform) objectTranslator.GetObject(L, 2, typeof (RectTransform));
          csObj.EnterMask(target);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to CODEROR.Scripts.BeginnerGuidance.GuideManager.EnterMask!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FixGuideTarget(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((GuideManager) objectTranslator.FastGetCSObj(L, 1)).FixGuideTarget((GameObject) objectTranslator.GetObject(L, 2, typeof (GameObject)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ExitMask(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuideManager csObj = (GuideManager) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
      {
        Action _ExitCallBack = objectTranslator.GetDelegate<Action>(L, 2);
        csObj.ExitMask(_ExitCallBack);
        return 0;
      }
      if (num == 1)
      {
        csObj.ExitMask();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to CODEROR.Scripts.BeginnerGuidance.GuideManager.ExitMask!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_guideHandle(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuideManager csObj = (GuideManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.guideHandle);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
