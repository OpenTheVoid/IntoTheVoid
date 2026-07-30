// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUIButtonWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUIButtonWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Button);
    Utils.BeginObjectRegister(type, L, translator, 0, 2, 1, 1);
    Utils.RegisterFunc(L, -3, "OnPointerClick", new lua_CSFunction(UnityEngineUIButtonWrap._m_OnPointerClick));
    Utils.RegisterFunc(L, -3, "OnSubmit", new lua_CSFunction(UnityEngineUIButtonWrap._m_OnSubmit));
    Utils.RegisterFunc(L, -2, "onClick", new lua_CSFunction(UnityEngineUIButtonWrap._g_get_onClick));
    Utils.RegisterFunc(L, -1, "onClick", new lua_CSFunction(UnityEngineUIButtonWrap._s_set_onClick));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUIButtonWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.Button does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPointerClick(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Button) objectTranslator.FastGetCSObj(L, 1)).OnPointerClick((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnSubmit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Button) objectTranslator.FastGetCSObj(L, 1)).OnSubmit((BaseEventData) objectTranslator.GetObject(L, 2, typeof (BaseEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onClick(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Button csObj = (Button) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onClick);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onClick(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Button) objectTranslator.FastGetCSObj(L, 1)).onClick = (Button.ButtonClickedEvent) objectTranslator.GetObject(L, 2, typeof (Button.ButtonClickedEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
