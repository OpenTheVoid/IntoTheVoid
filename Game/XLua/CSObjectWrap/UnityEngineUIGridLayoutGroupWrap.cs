// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUIGridLayoutGroupWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUIGridLayoutGroupWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (GridLayoutGroup);
    Utils.BeginObjectRegister(type, L, translator, 0, 4, 6, 6);
    Utils.RegisterFunc(L, -3, "CalculateLayoutInputHorizontal", new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap._m_CalculateLayoutInputHorizontal));
    Utils.RegisterFunc(L, -3, "CalculateLayoutInputVertical", new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap._m_CalculateLayoutInputVertical));
    Utils.RegisterFunc(L, -3, "SetLayoutHorizontal", new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap._m_SetLayoutHorizontal));
    Utils.RegisterFunc(L, -3, "SetLayoutVertical", new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap._m_SetLayoutVertical));
    Utils.RegisterFunc(L, -2, "startCorner", new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap._g_get_startCorner));
    Utils.RegisterFunc(L, -2, "startAxis", new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap._g_get_startAxis));
    Utils.RegisterFunc(L, -2, "cellSize", new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap._g_get_cellSize));
    Utils.RegisterFunc(L, -2, "spacing", new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap._g_get_spacing));
    Utils.RegisterFunc(L, -2, "constraint", new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap._g_get_constraint));
    Utils.RegisterFunc(L, -2, "constraintCount", new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap._g_get_constraintCount));
    Utils.RegisterFunc(L, -1, "startCorner", new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap._s_set_startCorner));
    Utils.RegisterFunc(L, -1, "startAxis", new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap._s_set_startAxis));
    Utils.RegisterFunc(L, -1, "cellSize", new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap._s_set_cellSize));
    Utils.RegisterFunc(L, -1, "spacing", new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap._s_set_spacing));
    Utils.RegisterFunc(L, -1, "constraint", new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap._s_set_constraint));
    Utils.RegisterFunc(L, -1, "constraintCount", new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap._s_set_constraintCount));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUIGridLayoutGroupWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.GridLayoutGroup does not have a constructor!");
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

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_startCorner(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GridLayoutGroup csObj = (GridLayoutGroup) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.startCorner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_startAxis(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GridLayoutGroup csObj = (GridLayoutGroup) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.startAxis);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_cellSize(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GridLayoutGroup csObj = (GridLayoutGroup) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.cellSize);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_spacing(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GridLayoutGroup csObj = (GridLayoutGroup) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.spacing);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_constraint(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GridLayoutGroup csObj = (GridLayoutGroup) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.constraint);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_constraintCount(IntPtr L)
  {
    try
    {
      GridLayoutGroup csObj = (GridLayoutGroup) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.constraintCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_startCorner(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GridLayoutGroup csObj = (GridLayoutGroup) objectTranslator.FastGetCSObj(L, 1);
      GridLayoutGroup.Corner v;
      objectTranslator.Get<GridLayoutGroup.Corner>(L, 2, out v);
      csObj.startCorner = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_startAxis(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GridLayoutGroup csObj = (GridLayoutGroup) objectTranslator.FastGetCSObj(L, 1);
      GridLayoutGroup.Axis v;
      objectTranslator.Get<GridLayoutGroup.Axis>(L, 2, out v);
      csObj.startAxis = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_cellSize(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GridLayoutGroup csObj = (GridLayoutGroup) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.cellSize = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_spacing(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GridLayoutGroup csObj = (GridLayoutGroup) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.spacing = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_constraint(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GridLayoutGroup csObj = (GridLayoutGroup) objectTranslator.FastGetCSObj(L, 1);
      GridLayoutGroup.Constraint v;
      objectTranslator.Get<GridLayoutGroup.Constraint>(L, 2, out v);
      csObj.constraint = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_constraintCount(IntPtr L)
  {
    try
    {
      ((GridLayoutGroup) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).constraintCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
