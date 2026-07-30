// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSUIWindowOpenStepWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSUIWindowOpenStepWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (WindowOpenStep);
    Utils.BeginObjectRegister(type, L, translator, 0, 5, 1, 0);
    Utils.RegisterFunc(L, -3, "Init", new lua_CSFunction(TPSUIWindowOpenStepWrap._m_Init));
    Utils.RegisterFunc(L, -3, "SetAnimatorState", new lua_CSFunction(TPSUIWindowOpenStepWrap._m_SetAnimatorState));
    Utils.RegisterFunc(L, -3, "ReadyStartAnimatorStep", new lua_CSFunction(TPSUIWindowOpenStepWrap._m_ReadyStartAnimatorStep));
    Utils.RegisterFunc(L, -3, "PlayIfNotConfig", new lua_CSFunction(TPSUIWindowOpenStepWrap._m_PlayIfNotConfig));
    Utils.RegisterFunc(L, -3, "StartAnimationProtection", new lua_CSFunction(TPSUIWindowOpenStepWrap._m_StartAnimationProtection));
    Utils.RegisterFunc(L, -2, "animator", new lua_CSFunction(TPSUIWindowOpenStepWrap._g_get_animator));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSUIWindowOpenStepWrap.__CreateInstance), 1, 0, 0);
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
        WindowOpenStep o = new WindowOpenStep();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.WindowOpenStep constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Init(IntPtr L)
  {
    try
    {
      ((WindowOpenStep) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Init(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAnimatorState(IntPtr L)
  {
    try
    {
      ((WindowOpenStep) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetAnimatorState(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReadyStartAnimatorStep(IntPtr L)
  {
    try
    {
      ((WindowOpenStep) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReadyStartAnimatorStep();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayIfNotConfig(IntPtr L)
  {
    try
    {
      ((WindowOpenStep) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlayIfNotConfig();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StartAnimationProtection(IntPtr L)
  {
    try
    {
      ((WindowOpenStep) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StartAnimationProtection();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_animator(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WindowOpenStep csObj = (WindowOpenStep) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.animator);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
