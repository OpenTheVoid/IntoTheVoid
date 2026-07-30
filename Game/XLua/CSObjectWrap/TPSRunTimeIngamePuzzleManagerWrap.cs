// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeIngamePuzzleManagerWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeIngamePuzzleManagerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (IngamePuzzleManager);
    Utils.BeginObjectRegister(type, L, translator, 0, 2, 0, 0);
    Utils.RegisterFunc(L, -3, "GetOneTouchDrawAsset", new lua_CSFunction(TPSRunTimeIngamePuzzleManagerWrap._m_GetOneTouchDrawAsset));
    Utils.RegisterFunc(L, -3, "GetLockPickingAsset", new lua_CSFunction(TPSRunTimeIngamePuzzleManagerWrap._m_GetLockPickingAsset));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSRunTimeIngamePuzzleManagerWrap.__CreateInstance), 1, 0, 0);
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
        IngamePuzzleManager o = new IngamePuzzleManager();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.IngamePuzzleManager constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOneTouchDrawAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((IngamePuzzleManager) objectTranslator.FastGetCSObj(L, 1)).GetOneTouchDrawAsset(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), objectTranslator.GetDelegate<Action<OneTouchDrawAsset>>(L, 3));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLockPickingAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((IngamePuzzleManager) objectTranslator.FastGetCSObj(L, 1)).GetLockPickingAsset(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), objectTranslator.GetDelegate<Action<LockPickingAsset>>(L, 3));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
