// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.LockPickingArcComponentWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class LockPickingArcComponentWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (LockPickingArcComponent);
    Utils.BeginObjectRegister(type, L, translator, 0, 17, 5, 5);
    Utils.RegisterFunc(L, -3, "DrawAsset", new lua_CSFunction(LockPickingArcComponentWrap._m_DrawAsset));
    Utils.RegisterFunc(L, -3, "Awake", new lua_CSFunction(LockPickingArcComponentWrap._m_Awake));
    Utils.RegisterFunc(L, -3, "SetBoardArcColor", new lua_CSFunction(LockPickingArcComponentWrap._m_SetBoardArcColor));
    Utils.RegisterFunc(L, -3, "SetArcRealColor", new lua_CSFunction(LockPickingArcComponentWrap._m_SetArcRealColor));
    Utils.RegisterFunc(L, -3, "GetBoardArcColor", new lua_CSFunction(LockPickingArcComponentWrap._m_GetBoardArcColor));
    Utils.RegisterFunc(L, -3, "GetArcRealColor", new lua_CSFunction(LockPickingArcComponentWrap._m_GetArcRealColor));
    Utils.RegisterFunc(L, -3, "PrepareStatePreview", new lua_CSFunction(LockPickingArcComponentWrap._m_PrepareStatePreview));
    Utils.RegisterFunc(L, -3, "Draw", new lua_CSFunction(LockPickingArcComponentWrap._m_Draw));
    Utils.RegisterFunc(L, -3, "PlayArcAnim", new lua_CSFunction(LockPickingArcComponentWrap._m_PlayArcAnim));
    Utils.RegisterFunc(L, -3, "LoadAsset", new lua_CSFunction(LockPickingArcComponentWrap._m_LoadAsset));
    Utils.RegisterFunc(L, -3, "Clear", new lua_CSFunction(LockPickingArcComponentWrap._m_Clear));
    Utils.RegisterFunc(L, -3, "FromAsset", new lua_CSFunction(LockPickingArcComponentWrap._m_FromAsset));
    Utils.RegisterFunc(L, -3, "Check", new lua_CSFunction(LockPickingArcComponentWrap._m_Check));
    Utils.RegisterFunc(L, -3, "SaveToAsset", new lua_CSFunction(LockPickingArcComponentWrap._m_SaveToAsset));
    Utils.RegisterFunc(L, -3, "GenerateN", new lua_CSFunction(LockPickingArcComponentWrap._m_GenerateN));
    Utils.RegisterFunc(L, -3, "AddArc", new lua_CSFunction(LockPickingArcComponentWrap._m_AddArc));
    Utils.RegisterFunc(L, -3, "EditorClear", new lua_CSFunction(LockPickingArcComponentWrap._m_EditorClear));
    Utils.RegisterFunc(L, -2, "asset", new lua_CSFunction(LockPickingArcComponentWrap._g_get_asset));
    Utils.RegisterFunc(L, -2, "id", new lua_CSFunction(LockPickingArcComponentWrap._g_get_id));
    Utils.RegisterFunc(L, -2, "timeLimit", new lua_CSFunction(LockPickingArcComponentWrap._g_get_timeLimit));
    Utils.RegisterFunc(L, -2, "speed", new lua_CSFunction(LockPickingArcComponentWrap._g_get_speed));
    Utils.RegisterFunc(L, -2, "elementOrder", new lua_CSFunction(LockPickingArcComponentWrap._g_get_elementOrder));
    Utils.RegisterFunc(L, -1, "asset", new lua_CSFunction(LockPickingArcComponentWrap._s_set_asset));
    Utils.RegisterFunc(L, -1, "id", new lua_CSFunction(LockPickingArcComponentWrap._s_set_id));
    Utils.RegisterFunc(L, -1, "timeLimit", new lua_CSFunction(LockPickingArcComponentWrap._s_set_timeLimit));
    Utils.RegisterFunc(L, -1, "speed", new lua_CSFunction(LockPickingArcComponentWrap._s_set_speed));
    Utils.RegisterFunc(L, -1, "elementOrder", new lua_CSFunction(LockPickingArcComponentWrap._s_set_elementOrder));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(LockPickingArcComponentWrap.__CreateInstance), 2, 0, 0);
    Utils.RegisterFunc(L, -4, "ElmtToColorHelper", new lua_CSFunction(LockPickingArcComponentWrap._m_ElmtToColorHelper_xlua_st_));
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        LockPickingArcComponent o = new LockPickingArcComponent();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to LockPickingArcComponent constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DrawAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LockPickingArcComponent) objectTranslator.FastGetCSObj(L, 1)).DrawAsset((LockPickingAsset) objectTranslator.GetObject(L, 2, typeof (LockPickingAsset)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Awake(IntPtr L)
  {
    try
    {
      ((LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Awake();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetBoardArcColor(IntPtr L)
  {
    try
    {
      ((LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetBoardArcColor(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetArcRealColor(IntPtr L)
  {
    try
    {
      ((LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetArcRealColor(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBoardArcColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LockPickingArcComponent csObj = (LockPickingArcComponent) objectTranslator.FastGetCSObj(L, 1);
      ElementType val;
      objectTranslator.Get(L, 2, out val);
      Color boardArcColor = csObj.GetBoardArcColor(val);
      objectTranslator.PushUnityEngineColor(L, boardArcColor);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetArcRealColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LockPickingArcComponent csObj = (LockPickingArcComponent) objectTranslator.FastGetCSObj(L, 1);
      ElementType val;
      objectTranslator.Get(L, 2, out val);
      Color arcRealColor = csObj.GetArcRealColor(val);
      objectTranslator.PushUnityEngineColor(L, arcRealColor);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PrepareStatePreview(IntPtr L)
  {
    try
    {
      ((LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PrepareStatePreview(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Draw(IntPtr L)
  {
    try
    {
      ((LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Draw();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayArcAnim(IntPtr L)
  {
    try
    {
      LockPickingArcComponent csObj = (LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      string str = XLua.LuaDLL.Lua.lua_tostring(L, 3);
      int idx = num;
      string anim = str;
      csObj.PlayArcAnim(idx, anim);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ElmtToColorHelper_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ElementType val;
      objectTranslator.Get(L, 1, out val);
      Color colorHelper = LockPickingArcComponent.ElmtToColorHelper(val);
      objectTranslator.PushUnityEngineColor(L, colorHelper);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadAsset(IntPtr L)
  {
    try
    {
      ((LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LoadAsset(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clear(IntPtr L)
  {
    try
    {
      ((LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FromAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LockPickingArcComponent) objectTranslator.FastGetCSObj(L, 1)).FromAsset((LockPickingAsset) objectTranslator.GetObject(L, 2, typeof (LockPickingAsset)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Check(IntPtr L)
  {
    try
    {
      bool stackPos = ((LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Check();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SaveToAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LockPickingArcComponent) objectTranslator.FastGetCSObj(L, 1)).SaveToAsset((LockPickingAsset) objectTranslator.GetObject(L, 2, typeof (LockPickingAsset)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GenerateN(IntPtr L)
  {
    try
    {
      ((LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GenerateN(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddArc(IntPtr L)
  {
    try
    {
      ((LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AddArc();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EditorClear(IntPtr L)
  {
    try
    {
      ((LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EditorClear();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_asset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LockPickingArcComponent csObj = (LockPickingArcComponent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.asset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_id(IntPtr L)
  {
    try
    {
      LockPickingArcComponent csObj = (LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.id);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_timeLimit(IntPtr L)
  {
    try
    {
      LockPickingArcComponent csObj = (LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.timeLimit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_speed(IntPtr L)
  {
    try
    {
      LockPickingArcComponent csObj = (LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.speed);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_elementOrder(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LockPickingArcComponent csObj = (LockPickingArcComponent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.elementOrder);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_asset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LockPickingArcComponent) objectTranslator.FastGetCSObj(L, 1)).asset = (LockPickingAsset) objectTranslator.GetObject(L, 2, typeof (LockPickingAsset));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_id(IntPtr L)
  {
    try
    {
      ((LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).id = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_timeLimit(IntPtr L)
  {
    try
    {
      ((LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).timeLimit = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_speed(IntPtr L)
  {
    try
    {
      ((LockPickingArcComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).speed = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_elementOrder(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LockPickingArcComponent) objectTranslator.FastGetCSObj(L, 1)).elementOrder = (List<ElementType>) objectTranslator.GetObject(L, 2, typeof (List<ElementType>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
