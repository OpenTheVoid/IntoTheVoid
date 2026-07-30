// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUIVerticalLayoutGroupWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUIVerticalLayoutGroupWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (VerticalLayoutGroup);
    Utils.BeginObjectRegister(type, L, translator, 0, 4, 0, 0);
    Utils.RegisterFunc(L, -3, "CalculateLayoutInputHorizontal", new lua_CSFunction(UnityEngineUIVerticalLayoutGroupWrap._m_CalculateLayoutInputHorizontal));
    Utils.RegisterFunc(L, -3, "CalculateLayoutInputVertical", new lua_CSFunction(UnityEngineUIVerticalLayoutGroupWrap._m_CalculateLayoutInputVertical));
    Utils.RegisterFunc(L, -3, "SetLayoutHorizontal", new lua_CSFunction(UnityEngineUIVerticalLayoutGroupWrap._m_SetLayoutHorizontal));
    Utils.RegisterFunc(L, -3, "SetLayoutVertical", new lua_CSFunction(UnityEngineUIVerticalLayoutGroupWrap._m_SetLayoutVertical));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUIVerticalLayoutGroupWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.VerticalLayoutGroup does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateLayoutInputHorizontal(IntPtr L)
  {
    try
    {
      ((LayoutGroup) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateLayoutInputHorizontal();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateLayoutInputVertical(IntPtr L)
  {
    try
    {
      ((LayoutGroup) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateLayoutInputVertical();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLayoutHorizontal(IntPtr L)
  {
    try
    {
      ((LayoutGroup) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetLayoutHorizontal();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLayoutVertical(IntPtr L)
  {
    try
    {
      ((LayoutGroup) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetLayoutVertical();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
