// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.IAnimationCtrlWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class IAnimationCtrlWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (IAnimationCtrl);
    Utils.BeginObjectRegister(type, L, translator, 0, 3, 0, 0);
    Utils.RegisterFunc(L, -3, "Play", new lua_CSFunction(IAnimationCtrlWrap._m_Play));
    Utils.RegisterFunc(L, -3, "Stop", new lua_CSFunction(IAnimationCtrlWrap._m_Stop));
    Utils.RegisterFunc(L, -3, "ClearEvent", new lua_CSFunction(IAnimationCtrlWrap._m_ClearEvent));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(IAnimationCtrlWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "IAnimationCtrl does not have a constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Play(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IAnimationCtrl csObj = (IAnimationCtrl) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
      {
        Action endAct = objectTranslator.GetDelegate<Action>(L, 2);
        csObj.Play(endAct);
        return 0;
      }
      if (num == 1)
      {
        csObj.Play();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to IAnimationCtrl.Play!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Stop(IntPtr L)
  {
    try
    {
      ((IAnimationCtrl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Stop();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearEvent(IntPtr L)
  {
    try
    {
      ((IAnimationCtrl) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearEvent();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
