// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataStoryContinueWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataStoryContinueWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (StoryContinue), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (StoryContinue), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (StoryContinue), L, (lua_CSFunction) null, 8, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) StoryContinue.Null);
    Utils.RegisterObject(L, translator, -4, "Continue", (object) StoryContinue.Continue);
    Utils.RegisterObject(L, translator, -4, "AutoContinue", (object) StoryContinue.AutoContinue);
    Utils.RegisterObject(L, translator, -4, "Break", (object) StoryContinue.Break);
    Utils.RegisterObject(L, translator, -4, "AutoBreak", (object) StoryContinue.AutoBreak);
    Utils.RegisterObject(L, translator, -4, "ToMap", (object) StoryContinue.ToMap);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) StoryContinue.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataStoryContinueWrap.__CastFrom));
    Utils.EndClassRegister(typeof (StoryContinue), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataStoryContinue(L, (StoryContinue) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataStoryContinue(L, StoryContinue.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Continue"))
        {
          objectTranslator.PushTPSDataStoryContinue(L, StoryContinue.Continue);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AutoContinue"))
        {
          objectTranslator.PushTPSDataStoryContinue(L, StoryContinue.AutoContinue);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Break"))
        {
          objectTranslator.PushTPSDataStoryContinue(L, StoryContinue.Break);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AutoBreak"))
        {
          objectTranslator.PushTPSDataStoryContinue(L, StoryContinue.AutoBreak);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ToMap"))
        {
          objectTranslator.PushTPSDataStoryContinue(L, StoryContinue.ToMap);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.StoryContinue!");
        objectTranslator.PushTPSDataStoryContinue(L, StoryContinue.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.StoryContinue! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
