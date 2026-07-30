// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataWorldShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataWorldShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (WorldSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 2, 16 /*0x10*/, 0);
    Utils.RegisterFunc(L, -3, "GetShowNameLg", new lua_CSFunction(TPSDataWorldShtWrap._m_GetShowNameLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataWorldShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataWorldShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataWorldShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "MaxLevel", new lua_CSFunction(TPSDataWorldShtWrap._g_get_MaxLevel));
    Utils.RegisterFunc(L, -2, "WorldExp", new lua_CSFunction(TPSDataWorldShtWrap._g_get_WorldExp));
    Utils.RegisterFunc(L, -2, "EnmLevel", new lua_CSFunction(TPSDataWorldShtWrap._g_get_EnmLevel));
    Utils.RegisterFunc(L, -2, "GateEntity", new lua_CSFunction(TPSDataWorldShtWrap._g_get_GateEntity));
    Utils.RegisterFunc(L, -2, "NotGateEntity", new lua_CSFunction(TPSDataWorldShtWrap._g_get_NotGateEntity));
    Utils.RegisterFunc(L, -2, "Maps", new lua_CSFunction(TPSDataWorldShtWrap._g_get_Maps));
    Utils.RegisterFunc(L, -2, "AreaNormalSpawner", new lua_CSFunction(TPSDataWorldShtWrap._g_get_AreaNormalSpawner));
    Utils.RegisterFunc(L, -2, "AreaRareSpawner", new lua_CSFunction(TPSDataWorldShtWrap._g_get_AreaRareSpawner));
    Utils.RegisterFunc(L, -2, "AreaUniqueSpawner", new lua_CSFunction(TPSDataWorldShtWrap._g_get_AreaUniqueSpawner));
    Utils.RegisterFunc(L, -2, "AreaShopSpawner", new lua_CSFunction(TPSDataWorldShtWrap._g_get_AreaShopSpawner));
    Utils.RegisterFunc(L, -2, "AreaTrapSpawner", new lua_CSFunction(TPSDataWorldShtWrap._g_get_AreaTrapSpawner));
    Utils.RegisterFunc(L, -2, "AreaTrap1Spawner", new lua_CSFunction(TPSDataWorldShtWrap._g_get_AreaTrap1Spawner));
    Utils.RegisterFunc(L, -2, "AreaTrap2Spawner", new lua_CSFunction(TPSDataWorldShtWrap._g_get_AreaTrap2Spawner));
    Utils.RegisterFunc(L, -2, "ShowName", new lua_CSFunction(TPSDataWorldShtWrap._g_get_ShowName));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataWorldShtWrap.__CreateInstance), 1, 0, 0);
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
        WorldSht o = new WorldSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.WorldSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showNameLg = ((WorldSht) objectTranslator.FastGetCSObj(L, 1)).GetShowNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, showNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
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
      WorldSht csObj = (WorldSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Name(IntPtr L)
  {
    try
    {
      WorldSht csObj = (WorldSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxLevel(IntPtr L)
  {
    try
    {
      WorldSht csObj = (WorldSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MaxLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WorldExp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WorldSht csObj = (WorldSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WorldExp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnmLevel(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WorldSht csObj = (WorldSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EnmLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GateEntity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WorldSht csObj = (WorldSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.GateEntity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NotGateEntity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WorldSht csObj = (WorldSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.NotGateEntity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Maps(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WorldSht csObj = (WorldSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Maps);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AreaNormalSpawner(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WorldSht csObj = (WorldSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AreaNormalSpawner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AreaRareSpawner(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WorldSht csObj = (WorldSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AreaRareSpawner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AreaUniqueSpawner(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WorldSht csObj = (WorldSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AreaUniqueSpawner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AreaShopSpawner(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WorldSht csObj = (WorldSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AreaShopSpawner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AreaTrapSpawner(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WorldSht csObj = (WorldSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AreaTrapSpawner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AreaTrap1Spawner(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WorldSht csObj = (WorldSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AreaTrap1Spawner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AreaTrap2Spawner(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WorldSht csObj = (WorldSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AreaTrap2Spawner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowName(IntPtr L)
  {
    try
    {
      WorldSht csObj = (WorldSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
