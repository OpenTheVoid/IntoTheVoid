// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSUIIWindowAniWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSUIIWindowAniWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (IWindowAni);
    Utils.BeginObjectRegister(type, L, translator, 0, 3, 0, 0);
    Utils.RegisterFunc(L, -3, "PlayOpenAnim", new lua_CSFunction(TPSUIIWindowAniWrap._m_PlayOpenAnim));
    Utils.RegisterFunc(L, -3, "PlayCloseAnim", new lua_CSFunction(TPSUIIWindowAniWrap._m_PlayCloseAnim));
    Utils.RegisterFunc(L, -3, "StopAnim", new lua_CSFunction(TPSUIIWindowAniWrap._m_StopAnim));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSUIIWindowAniWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "TPS.UI.IWindowAni does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayOpenAnim(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IWindowAni csObj = (IWindowAni) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<Action>(L, 2) && objectTranslator.Assignable<Action>(L, 3))
      {
        Action cbFun = objectTranslator.GetDelegate<Action>(L, 2);
        Action openLogicEndFun = objectTranslator.GetDelegate<Action>(L, 3);
        csObj.PlayOpenAnim(cbFun, openLogicEndFun);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Action>(L, 2))
        {
          Action cbFun = objectTranslator.GetDelegate<Action>(L, 2);
          csObj.PlayOpenAnim(cbFun);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.IWindowAni.PlayOpenAnim!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayCloseAnim(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IWindowAni csObj = (IWindowAni) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<Action>(L, 2) && objectTranslator.Assignable<Action>(L, 3))
      {
        Action endFun = objectTranslator.GetDelegate<Action>(L, 2);
        Action closeLogicEndFun = objectTranslator.GetDelegate<Action>(L, 3);
        csObj.PlayCloseAnim(endFun, closeLogicEndFun);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Action>(L, 2))
        {
          Action endFun = objectTranslator.GetDelegate<Action>(L, 2);
          csObj.PlayCloseAnim(endFun);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.IWindowAni.PlayCloseAnim!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StopAnim(IntPtr L)
  {
    try
    {
      ((IWindowAni) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopAnim();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
