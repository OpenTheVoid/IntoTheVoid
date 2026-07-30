// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.EnergyBarWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class EnergyBarWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (EnergyBar);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 6, 6);
    Utils.RegisterFunc(L, -3, "UpdateScale", new lua_CSFunction(EnergyBarWrap._m_UpdateScale));
    Utils.RegisterFunc(L, -3, "SetValueCurrent", new lua_CSFunction(EnergyBarWrap._m_SetValueCurrent));
    Utils.RegisterFunc(L, -3, "SetValueMin", new lua_CSFunction(EnergyBarWrap._m_SetValueMin));
    Utils.RegisterFunc(L, -3, "SetValueMax", new lua_CSFunction(EnergyBarWrap._m_SetValueMax));
    Utils.RegisterFunc(L, -3, "SetValueF", new lua_CSFunction(EnergyBarWrap._m_SetValueF));
    Utils.RegisterFunc(L, -3, "ChangeValueF", new lua_CSFunction(EnergyBarWrap._m_ChangeValueF));
    Utils.RegisterFunc(L, -3, "ChangeValueCurrent", new lua_CSFunction(EnergyBarWrap._m_ChangeValueCurrent));
    Utils.RegisterFunc(L, -2, "valueCurrent", new lua_CSFunction(EnergyBarWrap._g_get_valueCurrent));
    Utils.RegisterFunc(L, -2, "ValueF", new lua_CSFunction(EnergyBarWrap._g_get_ValueF));
    Utils.RegisterFunc(L, -2, "animationEnabled", new lua_CSFunction(EnergyBarWrap._g_get_animationEnabled));
    Utils.RegisterFunc(L, -2, "animValueF", new lua_CSFunction(EnergyBarWrap._g_get_animValueF));
    Utils.RegisterFunc(L, -2, "valueMin", new lua_CSFunction(EnergyBarWrap._g_get_valueMin));
    Utils.RegisterFunc(L, -2, "valueMax", new lua_CSFunction(EnergyBarWrap._g_get_valueMax));
    Utils.RegisterFunc(L, -1, "valueCurrent", new lua_CSFunction(EnergyBarWrap._s_set_valueCurrent));
    Utils.RegisterFunc(L, -1, "ValueF", new lua_CSFunction(EnergyBarWrap._s_set_ValueF));
    Utils.RegisterFunc(L, -1, "animationEnabled", new lua_CSFunction(EnergyBarWrap._s_set_animationEnabled));
    Utils.RegisterFunc(L, -1, "animValueF", new lua_CSFunction(EnergyBarWrap._s_set_animValueF));
    Utils.RegisterFunc(L, -1, "valueMin", new lua_CSFunction(EnergyBarWrap._s_set_valueMin));
    Utils.RegisterFunc(L, -1, "valueMax", new lua_CSFunction(EnergyBarWrap._s_set_valueMax));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(EnergyBarWrap.__CreateInstance), 1, 0, 0);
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
        EnergyBar o = new EnergyBar();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to EnergyBar constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdateScale(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnergyBar csObj = (EnergyBar) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.UpdateScale(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetValueCurrent(IntPtr L)
  {
    try
    {
      ((EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetValueCurrent(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetValueMin(IntPtr L)
  {
    try
    {
      ((EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetValueMin(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetValueMax(IntPtr L)
  {
    try
    {
      ((EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetValueMax(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetValueF(IntPtr L)
  {
    try
    {
      ((EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetValueF((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeValueF(IntPtr L)
  {
    try
    {
      ((EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ChangeValueF((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeValueCurrent(IntPtr L)
  {
    try
    {
      ((EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ChangeValueCurrent(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_valueCurrent(IntPtr L)
  {
    try
    {
      EnergyBar csObj = (EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.valueCurrent);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ValueF(IntPtr L)
  {
    try
    {
      EnergyBar csObj = (EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ValueF);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_animationEnabled(IntPtr L)
  {
    try
    {
      EnergyBar csObj = (EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.animationEnabled);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_animValueF(IntPtr L)
  {
    try
    {
      EnergyBar csObj = (EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.animValueF);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_valueMin(IntPtr L)
  {
    try
    {
      EnergyBar csObj = (EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.valueMin);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_valueMax(IntPtr L)
  {
    try
    {
      EnergyBar csObj = (EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.valueMax);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_valueCurrent(IntPtr L)
  {
    try
    {
      ((EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).valueCurrent = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ValueF(IntPtr L)
  {
    try
    {
      ((EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ValueF = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_animationEnabled(IntPtr L)
  {
    try
    {
      ((EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).animationEnabled = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_animValueF(IntPtr L)
  {
    try
    {
      ((EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).animValueF = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_valueMin(IntPtr L)
  {
    try
    {
      ((EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).valueMin = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_valueMax(IntPtr L)
  {
    try
    {
      ((EnergyBar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).valueMax = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
