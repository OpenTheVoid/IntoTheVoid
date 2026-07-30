// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningEaseFactoryWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningEaseFactoryWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (EaseFactory);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(DGTweeningEaseFactoryWrap.__CreateInstance), 2, 0, 0);
    XLua.Utils.RegisterFunc(L, -4, "StopMotion", new lua_CSFunction(DGTweeningEaseFactoryWrap._m_StopMotion_xlua_st_));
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
        EaseFactory o = new EaseFactory();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.EaseFactory constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StopMotion_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<Ease?>(L, 2))
      {
        int motionFps = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        Ease? v;
        objectTranslator.Get<Ease?>(L, 2, out v);
        Ease? ease = v;
        EaseFunction o = EaseFactory.StopMotion(motionFps, ease);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        EaseFunction o = EaseFactory.StopMotion(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<AnimationCurve>(L, 2))
      {
        EaseFunction o = EaseFactory.StopMotion(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), (AnimationCurve) objectTranslator.GetObject(L, 2, typeof (AnimationCurve)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (objectTranslator.Assignable<EaseFunction>(L, 2))
          {
            EaseFunction o = EaseFactory.StopMotion(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), objectTranslator.GetDelegate<EaseFunction>(L, 2));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.EaseFactory.StopMotion!");
  }
}
