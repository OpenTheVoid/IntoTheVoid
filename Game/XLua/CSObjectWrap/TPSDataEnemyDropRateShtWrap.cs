// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataEnemyDropRateShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataEnemyDropRateShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (EnemyDropRateSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 14, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataEnemyDropRateShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataEnemyDropRateShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "NAME", new lua_CSFunction(TPSDataEnemyDropRateShtWrap._g_get_NAME));
    Utils.RegisterFunc(L, -2, "BlueprintDropPool", new lua_CSFunction(TPSDataEnemyDropRateShtWrap._g_get_BlueprintDropPool));
    Utils.RegisterFunc(L, -2, "BlueprintDropRate", new lua_CSFunction(TPSDataEnemyDropRateShtWrap._g_get_BlueprintDropRate));
    Utils.RegisterFunc(L, -2, "MaterialDropPool", new lua_CSFunction(TPSDataEnemyDropRateShtWrap._g_get_MaterialDropPool));
    Utils.RegisterFunc(L, -2, "MaterialDropRate", new lua_CSFunction(TPSDataEnemyDropRateShtWrap._g_get_MaterialDropRate));
    Utils.RegisterFunc(L, -2, "ModDropPool", new lua_CSFunction(TPSDataEnemyDropRateShtWrap._g_get_ModDropPool));
    Utils.RegisterFunc(L, -2, "ModDropRate", new lua_CSFunction(TPSDataEnemyDropRateShtWrap._g_get_ModDropRate));
    Utils.RegisterFunc(L, -2, "GoldDropPool", new lua_CSFunction(TPSDataEnemyDropRateShtWrap._g_get_GoldDropPool));
    Utils.RegisterFunc(L, -2, "GoldDropRate", new lua_CSFunction(TPSDataEnemyDropRateShtWrap._g_get_GoldDropRate));
    Utils.RegisterFunc(L, -2, "StackDropPool", new lua_CSFunction(TPSDataEnemyDropRateShtWrap._g_get_StackDropPool));
    Utils.RegisterFunc(L, -2, "StackDropRate", new lua_CSFunction(TPSDataEnemyDropRateShtWrap._g_get_StackDropRate));
    Utils.RegisterFunc(L, -2, "OthersDropPool", new lua_CSFunction(TPSDataEnemyDropRateShtWrap._g_get_OthersDropPool));
    Utils.RegisterFunc(L, -2, "OthersDropRate", new lua_CSFunction(TPSDataEnemyDropRateShtWrap._g_get_OthersDropRate));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataEnemyDropRateShtWrap.__CreateInstance), 1, 0, 0);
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
        EnemyDropRateSht o = new EnemyDropRateSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.EnemyDropRateSht constructor!");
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
      EnemyDropRateSht csObj = (EnemyDropRateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      EnemyDropRateSht csObj = (EnemyDropRateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NAME);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BlueprintDropPool(IntPtr L)
  {
    try
    {
      EnemyDropRateSht csObj = (EnemyDropRateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BlueprintDropPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BlueprintDropRate(IntPtr L)
  {
    try
    {
      EnemyDropRateSht csObj = (EnemyDropRateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BlueprintDropRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaterialDropPool(IntPtr L)
  {
    try
    {
      EnemyDropRateSht csObj = (EnemyDropRateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MaterialDropPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaterialDropRate(IntPtr L)
  {
    try
    {
      EnemyDropRateSht csObj = (EnemyDropRateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MaterialDropRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModDropPool(IntPtr L)
  {
    try
    {
      EnemyDropRateSht csObj = (EnemyDropRateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModDropPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModDropRate(IntPtr L)
  {
    try
    {
      EnemyDropRateSht csObj = (EnemyDropRateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModDropRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GoldDropPool(IntPtr L)
  {
    try
    {
      EnemyDropRateSht csObj = (EnemyDropRateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GoldDropPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GoldDropRate(IntPtr L)
  {
    try
    {
      EnemyDropRateSht csObj = (EnemyDropRateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GoldDropRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StackDropPool(IntPtr L)
  {
    try
    {
      EnemyDropRateSht csObj = (EnemyDropRateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.StackDropPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StackDropRate(IntPtr L)
  {
    try
    {
      EnemyDropRateSht csObj = (EnemyDropRateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.StackDropRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OthersDropPool(IntPtr L)
  {
    try
    {
      EnemyDropRateSht csObj = (EnemyDropRateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.OthersDropPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OthersDropRate(IntPtr L)
  {
    try
    {
      EnemyDropRateSht csObj = (EnemyDropRateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.OthersDropRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
