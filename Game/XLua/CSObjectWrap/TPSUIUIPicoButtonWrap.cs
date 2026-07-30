// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSUIUIPicoButtonWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.UI;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSUIUIPicoButtonWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (UIPicoButton);
    Utils.BeginObjectRegister(type, L, translator, 0, 2, 0, 0);
    Utils.RegisterFunc(L, -3, "OnPointerEnter", new lua_CSFunction(TPSUIUIPicoButtonWrap._m_OnPointerEnter));
    Utils.RegisterFunc(L, -3, "OnPointerExit", new lua_CSFunction(TPSUIUIPicoButtonWrap._m_OnPointerExit));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSUIUIPicoButtonWrap.__CreateInstance), 1, 0, 0);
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
        UIPicoButton o = new UIPicoButton();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UIPicoButton constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPointerEnter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Selectable) objectTranslator.FastGetCSObj(L, 1)).OnPointerEnter((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPointerExit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Selectable) objectTranslator.FastGetCSObj(L, 1)).OnPointerExit((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
