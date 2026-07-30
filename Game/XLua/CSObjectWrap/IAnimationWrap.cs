// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.IAnimationWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class IAnimationWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (IAnimation);
    Utils.BeginObjectRegister(type, L, translator, 0, 5, 0, 0);
    Utils.RegisterFunc(L, -3, "OnStart", new lua_CSFunction(IAnimationWrap._m_OnStart));
    Utils.RegisterFunc(L, -3, "OnEnd", new lua_CSFunction(IAnimationWrap._m_OnEnd));
    Utils.RegisterFunc(L, -3, "Play", new lua_CSFunction(IAnimationWrap._m_Play));
    Utils.RegisterFunc(L, -3, "Stop", new lua_CSFunction(IAnimationWrap._m_Stop));
    Utils.RegisterFunc(L, -3, "Dispose", new lua_CSFunction(IAnimationWrap._m_Dispose));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(IAnimationWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "IAnimation does not have a constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnStart(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IAnimation o = ((IAnimation) objectTranslator.FastGetCSObj(L, 1)).OnStart(objectTranslator.GetDelegate<Action<string>>(L, 2));
      objectTranslator.PushAny(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnEnd(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IAnimation o = ((IAnimation) objectTranslator.FastGetCSObj(L, 1)).OnEnd(objectTranslator.GetDelegate<Action<string>>(L, 2));
      objectTranslator.PushAny(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Play(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IAnimation o = ((IAnimation) objectTranslator.FastGetCSObj(L, 1)).Play(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.PushAny(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Stop(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IAnimation o = ((IAnimation) objectTranslator.FastGetCSObj(L, 1)).Stop(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.PushAny(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Dispose(IntPtr L)
  {
    try
    {
      ((IAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
