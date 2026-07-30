// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeTrainingManagerWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeTrainingManagerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (TrainingManager);
    Utils.BeginObjectRegister(type, L, translator, 0, 6, 0, 0);
    Utils.RegisterFunc(L, -3, "Init", new lua_CSFunction(TPSRunTimeTrainingManagerWrap._m_Init));
    Utils.RegisterFunc(L, -3, "Create", new lua_CSFunction(TPSRunTimeTrainingManagerWrap._m_Create));
    Utils.RegisterFunc(L, -3, "CharacterInvincible", new lua_CSFunction(TPSRunTimeTrainingManagerWrap._m_CharacterInvincible));
    Utils.RegisterFunc(L, -3, "EnterLevel", new lua_CSFunction(TPSRunTimeTrainingManagerWrap._m_EnterLevel));
    Utils.RegisterFunc(L, -3, "ExitLevel", new lua_CSFunction(TPSRunTimeTrainingManagerWrap._m_ExitLevel));
    Utils.RegisterFunc(L, -3, "ClearAll", new lua_CSFunction(TPSRunTimeTrainingManagerWrap._m_ClearAll));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSRunTimeTrainingManagerWrap.__CreateInstance), 1, 0, 0);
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
        TrainingManager o = new TrainingManager();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.TrainingManager constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Init(IntPtr L)
  {
    try
    {
      ((Singleton<TrainingManager>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Init();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Create(IntPtr L)
  {
    try
    {
      TrainingManager csObj = (TrainingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        int unitLevelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int level = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int Amount = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        bool isWooden = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
        csObj.Create(unitLevelID, level, Amount, isWooden);
        return 0;
      }
      if (num == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              int unitLevelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
              int level = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              int Amount = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
              csObj.Create(unitLevelID, level, Amount);
              return 0;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.TrainingManager.Create!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CharacterInvincible(IntPtr L)
  {
    try
    {
      TrainingManager csObj = (TrainingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool invincible = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        csObj.CharacterInvincible(invincible);
        return 0;
      }
      if (num == 1)
      {
        csObj.CharacterInvincible();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.TrainingManager.CharacterInvincible!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnterLevel(IntPtr L)
  {
    try
    {
      ((TrainingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterLevel();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ExitLevel(IntPtr L)
  {
    try
    {
      ((TrainingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitLevel();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearAll(IntPtr L)
  {
    try
    {
      ((TrainingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearAll();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
