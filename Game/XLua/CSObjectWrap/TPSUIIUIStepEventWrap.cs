// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSUIIUIStepEventWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSUIIUIStepEventWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (IUIStepEvent);
    Utils.BeginObjectRegister(type, L, translator, 0, 2, 0, 0);
    Utils.RegisterFunc(L, -3, "RegisterStepEvent", new lua_CSFunction(TPSUIIUIStepEventWrap._m_RegisterStepEvent));
    Utils.RegisterFunc(L, -3, "ExitStepConfig", new lua_CSFunction(TPSUIIUIStepEventWrap._m_ExitStepConfig));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSUIIUIStepEventWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "TPS.UI.IUIStepEvent does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RegisterStepEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((IUIStepEvent) objectTranslator.FastGetCSObj(L, 1)).RegisterStepEvent(objectTranslator.GetDelegate<Action<int>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ExitStepConfig(IntPtr L)
  {
    try
    {
      bool stackPos = ((IUIStepEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitStepConfig();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
