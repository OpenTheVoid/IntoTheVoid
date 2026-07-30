// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.CharacterAniParameterWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class CharacterAniParameterWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (CharacterAniParameter);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(CharacterAniParameterWrap.__CreateInstance), 2, 7, 7);
    Utils.RegisterFunc(L, -4, "WrapParameterToTable", new lua_CSFunction(CharacterAniParameterWrap._m_WrapParameterToTable_xlua_st_));
    Utils.RegisterFunc(L, -2, "Bool_EnterMain", new lua_CSFunction(CharacterAniParameterWrap._g_get_Bool_EnterMain));
    Utils.RegisterFunc(L, -2, "Bool_SetDefault", new lua_CSFunction(CharacterAniParameterWrap._g_get_Bool_SetDefault));
    Utils.RegisterFunc(L, -2, "Bool_EnterTeamCharPanel", new lua_CSFunction(CharacterAniParameterWrap._g_get_Bool_EnterTeamCharPanel));
    Utils.RegisterFunc(L, -2, "Tri_EnterStatsPanel", new lua_CSFunction(CharacterAniParameterWrap._g_get_Tri_EnterStatsPanel));
    Utils.RegisterFunc(L, -2, "Tri_EnterState", new lua_CSFunction(CharacterAniParameterWrap._g_get_Tri_EnterState));
    Utils.RegisterFunc(L, -2, "Tri_EnterTeam", new lua_CSFunction(CharacterAniParameterWrap._g_get_Tri_EnterTeam));
    Utils.RegisterFunc(L, -2, "Tri_EnterLog", new lua_CSFunction(CharacterAniParameterWrap._g_get_Tri_EnterLog));
    Utils.RegisterFunc(L, -1, "Bool_EnterMain", new lua_CSFunction(CharacterAniParameterWrap._s_set_Bool_EnterMain));
    Utils.RegisterFunc(L, -1, "Bool_SetDefault", new lua_CSFunction(CharacterAniParameterWrap._s_set_Bool_SetDefault));
    Utils.RegisterFunc(L, -1, "Bool_EnterTeamCharPanel", new lua_CSFunction(CharacterAniParameterWrap._s_set_Bool_EnterTeamCharPanel));
    Utils.RegisterFunc(L, -1, "Tri_EnterStatsPanel", new lua_CSFunction(CharacterAniParameterWrap._s_set_Tri_EnterStatsPanel));
    Utils.RegisterFunc(L, -1, "Tri_EnterState", new lua_CSFunction(CharacterAniParameterWrap._s_set_Tri_EnterState));
    Utils.RegisterFunc(L, -1, "Tri_EnterTeam", new lua_CSFunction(CharacterAniParameterWrap._s_set_Tri_EnterTeam));
    Utils.RegisterFunc(L, -1, "Tri_EnterLog", new lua_CSFunction(CharacterAniParameterWrap._s_set_Tri_EnterLog));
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
        CharacterAniParameter o = new CharacterAniParameter();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to CharacterAniParameter constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WrapParameterToTable_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LuaTable table = CharacterAniParameter.WrapParameterToTable();
      IntPtr L1 = L;
      LuaTable o = table;
      objectTranslator.Push(L1, (LuaBase) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Bool_EnterMain(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, CharacterAniParameter.Bool_EnterMain);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Bool_SetDefault(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, CharacterAniParameter.Bool_SetDefault);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Bool_EnterTeamCharPanel(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, CharacterAniParameter.Bool_EnterTeamCharPanel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Tri_EnterStatsPanel(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, CharacterAniParameter.Tri_EnterStatsPanel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Tri_EnterState(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, CharacterAniParameter.Tri_EnterState);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Tri_EnterTeam(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, CharacterAniParameter.Tri_EnterTeam);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Tri_EnterLog(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, CharacterAniParameter.Tri_EnterLog);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Bool_EnterMain(IntPtr L)
  {
    try
    {
      CharacterAniParameter.Bool_EnterMain = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Bool_SetDefault(IntPtr L)
  {
    try
    {
      CharacterAniParameter.Bool_SetDefault = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Bool_EnterTeamCharPanel(IntPtr L)
  {
    try
    {
      CharacterAniParameter.Bool_EnterTeamCharPanel = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Tri_EnterStatsPanel(IntPtr L)
  {
    try
    {
      CharacterAniParameter.Tri_EnterStatsPanel = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Tri_EnterState(IntPtr L)
  {
    try
    {
      CharacterAniParameter.Tri_EnterState = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Tri_EnterTeam(IntPtr L)
  {
    try
    {
      CharacterAniParameter.Tri_EnterTeam = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Tri_EnterLog(IntPtr L)
  {
    try
    {
      CharacterAniParameter.Tri_EnterLog = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
