// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeBattleFrameExpDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.Battle;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeBattleFrameExpDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (FrameExpData);
    Utils.BeginObjectRegister(type, L, translator, 0, 8, 11, 0);
    Utils.RegisterFunc(L, -3, "AddFrameExp", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._m_AddFrameExp));
    Utils.RegisterFunc(L, -3, "AddFrameBoostExp", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._m_AddFrameBoostExp));
    Utils.RegisterFunc(L, -3, "AddWeaponExp", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._m_AddWeaponExp));
    Utils.RegisterFunc(L, -3, "GetCurStageWeaponExp", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._m_GetCurStageWeaponExp));
    Utils.RegisterFunc(L, -3, "AddWeaponBoostExp", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._m_AddWeaponBoostExp));
    Utils.RegisterFunc(L, -3, "GetCurStageWeaponBoostExp", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._m_GetCurStageWeaponBoostExp));
    Utils.RegisterFunc(L, -3, "Dispose", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._m_Dispose));
    Utils.RegisterFunc(L, -3, "DisposeCurStageData", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._m_DisposeCurStageData));
    Utils.RegisterFunc(L, -2, "charaID", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._g_get_charaID));
    Utils.RegisterFunc(L, -2, "frameID", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._g_get_frameID));
    Utils.RegisterFunc(L, -2, "allFrameExp", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._g_get_allFrameExp));
    Utils.RegisterFunc(L, -2, "curStageFrameExp", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._g_get_curStageFrameExp));
    Utils.RegisterFunc(L, -2, "allBoostFrameExp", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._g_get_allBoostFrameExp));
    Utils.RegisterFunc(L, -2, "curStageBoostFrameExp", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._g_get_curStageBoostFrameExp));
    Utils.RegisterFunc(L, -2, "allWeaponExp", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._g_get_allWeaponExp));
    Utils.RegisterFunc(L, -2, "curStageWeaponExp", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._g_get_curStageWeaponExp));
    Utils.RegisterFunc(L, -2, "allBoostWeaponExp", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._g_get_allBoostWeaponExp));
    Utils.RegisterFunc(L, -2, "curStageBoostWeaponExp", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._g_get_curStageBoostWeaponExp));
    Utils.RegisterFunc(L, -2, "curStageWeaponExpDict", new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap._g_get_curStageWeaponExpDict));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSRunTimeBattleFrameExpDataWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            FrameExpData o = new FrameExpData(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), XLua.LuaDLL.Lua.xlua_tointeger(L, 3));
            objectTranslator.Push(L, (object) o);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.Battle.FrameExpData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddFrameExp(IntPtr L)
  {
    try
    {
      ((FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AddFrameExp((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddFrameBoostExp(IntPtr L)
  {
    try
    {
      ((FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AddFrameBoostExp((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddWeaponExp(IntPtr L)
  {
    try
    {
      FrameExpData csObj = (FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      int weaponIndex = num1;
      double expNum = (double) num2;
      csObj.AddWeaponExp(weaponIndex, (float) expNum);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCurStageWeaponExp(IntPtr L)
  {
    try
    {
      float curStageWeaponExp = ((FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurStageWeaponExp(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) curStageWeaponExp);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddWeaponBoostExp(IntPtr L)
  {
    try
    {
      FrameExpData csObj = (FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      int weaponIndex = num1;
      double expNum = (double) num2;
      csObj.AddWeaponBoostExp(weaponIndex, (float) expNum);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCurStageWeaponBoostExp(IntPtr L)
  {
    try
    {
      float stageWeaponBoostExp = ((FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurStageWeaponBoostExp(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stageWeaponBoostExp);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Dispose(IntPtr L)
  {
    try
    {
      ((FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DisposeCurStageData(IntPtr L)
  {
    try
    {
      ((FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisposeCurStageData();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_charaID(IntPtr L)
  {
    try
    {
      FrameExpData csObj = (FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.charaID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_frameID(IntPtr L)
  {
    try
    {
      FrameExpData csObj = (FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.frameID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_allFrameExp(IntPtr L)
  {
    try
    {
      FrameExpData csObj = (FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.allFrameExp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_curStageFrameExp(IntPtr L)
  {
    try
    {
      FrameExpData csObj = (FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.curStageFrameExp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_allBoostFrameExp(IntPtr L)
  {
    try
    {
      FrameExpData csObj = (FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.allBoostFrameExp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_curStageBoostFrameExp(IntPtr L)
  {
    try
    {
      FrameExpData csObj = (FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.curStageBoostFrameExp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_allWeaponExp(IntPtr L)
  {
    try
    {
      FrameExpData csObj = (FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.allWeaponExp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_curStageWeaponExp(IntPtr L)
  {
    try
    {
      FrameExpData csObj = (FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.curStageWeaponExp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_allBoostWeaponExp(IntPtr L)
  {
    try
    {
      FrameExpData csObj = (FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.allBoostWeaponExp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_curStageBoostWeaponExp(IntPtr L)
  {
    try
    {
      FrameExpData csObj = (FrameExpData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.curStageBoostWeaponExp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_curStageWeaponExpDict(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameExpData csObj = (FrameExpData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.curStageWeaponExpDict);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
