// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataLevelDropShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataLevelDropShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (LevelDropSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 34, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataLevelDropShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "NAME", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_NAME));
    Utils.RegisterFunc(L, -2, "PunyPool", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_PunyPool));
    Utils.RegisterFunc(L, -2, "PunyRate", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_PunyRate));
    Utils.RegisterFunc(L, -2, "PunyAmount", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_PunyAmount));
    Utils.RegisterFunc(L, -2, "OrdinaryPool", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_OrdinaryPool));
    Utils.RegisterFunc(L, -2, "OrdinaryRate", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_OrdinaryRate));
    Utils.RegisterFunc(L, -2, "OrdinaryAmount", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_OrdinaryAmount));
    Utils.RegisterFunc(L, -2, "ElitePool", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_ElitePool));
    Utils.RegisterFunc(L, -2, "EliteRate", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_EliteRate));
    Utils.RegisterFunc(L, -2, "EliteAmount", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_EliteAmount));
    Utils.RegisterFunc(L, -2, "EpicPool", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_EpicPool));
    Utils.RegisterFunc(L, -2, "EpicRate", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_EpicRate));
    Utils.RegisterFunc(L, -2, "EpicAmount", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_EpicAmount));
    Utils.RegisterFunc(L, -2, "SpecialEnm1", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_SpecialEnm1));
    Utils.RegisterFunc(L, -2, "Enm1Pool", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_Enm1Pool));
    Utils.RegisterFunc(L, -2, "Enm1Rate", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_Enm1Rate));
    Utils.RegisterFunc(L, -2, "Enm1Amount", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_Enm1Amount));
    Utils.RegisterFunc(L, -2, "SpecialEnm2", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_SpecialEnm2));
    Utils.RegisterFunc(L, -2, "Enm2Pool", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_Enm2Pool));
    Utils.RegisterFunc(L, -2, "Enm2Rate", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_Enm2Rate));
    Utils.RegisterFunc(L, -2, "Enm2Amount", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_Enm2Amount));
    Utils.RegisterFunc(L, -2, "SpecialEnm3", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_SpecialEnm3));
    Utils.RegisterFunc(L, -2, "Enm3Pool", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_Enm3Pool));
    Utils.RegisterFunc(L, -2, "Enm3Rate", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_Enm3Rate));
    Utils.RegisterFunc(L, -2, "Enm3Amount", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_Enm3Amount));
    Utils.RegisterFunc(L, -2, "SpecialEnm4", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_SpecialEnm4));
    Utils.RegisterFunc(L, -2, "Enm4Pool", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_Enm4Pool));
    Utils.RegisterFunc(L, -2, "Enm4Rate", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_Enm4Rate));
    Utils.RegisterFunc(L, -2, "Enm4Amount", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_Enm4Amount));
    Utils.RegisterFunc(L, -2, "SpecialEnm5", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_SpecialEnm5));
    Utils.RegisterFunc(L, -2, "Enm5Pool", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_Enm5Pool));
    Utils.RegisterFunc(L, -2, "Enm5Rate", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_Enm5Rate));
    Utils.RegisterFunc(L, -2, "Enm5Amount", new lua_CSFunction(TPSDataLevelDropShtWrap._g_get_Enm5Amount));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataLevelDropShtWrap.__CreateInstance), 1, 0, 0);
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
        LevelDropSht o = new LevelDropSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.LevelDropSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnAfterSerialized(IntPtr L)
  {
    try
    {
      ((EERowData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnAfterSerialized();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ID(IntPtr L)
  {
    try
    {
      LevelDropSht csObj = (LevelDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NAME(IntPtr L)
  {
    try
    {
      LevelDropSht csObj = (LevelDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NAME);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PunyPool(IntPtr L)
  {
    try
    {
      LevelDropSht csObj = (LevelDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PunyPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PunyRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PunyRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PunyAmount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PunyAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OrdinaryPool(IntPtr L)
  {
    try
    {
      LevelDropSht csObj = (LevelDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.OrdinaryPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OrdinaryRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.OrdinaryRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OrdinaryAmount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.OrdinaryAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ElitePool(IntPtr L)
  {
    try
    {
      LevelDropSht csObj = (LevelDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ElitePool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EliteRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EliteRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EliteAmount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EliteAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EpicPool(IntPtr L)
  {
    try
    {
      LevelDropSht csObj = (LevelDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EpicPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EpicRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EpicRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EpicAmount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EpicAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpecialEnm1(IntPtr L)
  {
    try
    {
      LevelDropSht csObj = (LevelDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SpecialEnm1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enm1Pool(IntPtr L)
  {
    try
    {
      LevelDropSht csObj = (LevelDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Enm1Pool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enm1Rate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Enm1Rate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enm1Amount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Enm1Amount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpecialEnm2(IntPtr L)
  {
    try
    {
      LevelDropSht csObj = (LevelDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SpecialEnm2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enm2Pool(IntPtr L)
  {
    try
    {
      LevelDropSht csObj = (LevelDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Enm2Pool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enm2Rate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Enm2Rate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enm2Amount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Enm2Amount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpecialEnm3(IntPtr L)
  {
    try
    {
      LevelDropSht csObj = (LevelDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SpecialEnm3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enm3Pool(IntPtr L)
  {
    try
    {
      LevelDropSht csObj = (LevelDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Enm3Pool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enm3Rate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Enm3Rate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enm3Amount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Enm3Amount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpecialEnm4(IntPtr L)
  {
    try
    {
      LevelDropSht csObj = (LevelDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SpecialEnm4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enm4Pool(IntPtr L)
  {
    try
    {
      LevelDropSht csObj = (LevelDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Enm4Pool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enm4Rate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Enm4Rate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enm4Amount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Enm4Amount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpecialEnm5(IntPtr L)
  {
    try
    {
      LevelDropSht csObj = (LevelDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SpecialEnm5);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enm5Pool(IntPtr L)
  {
    try
    {
      LevelDropSht csObj = (LevelDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Enm5Pool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enm5Rate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Enm5Rate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enm5Amount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelDropSht csObj = (LevelDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Enm5Amount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
