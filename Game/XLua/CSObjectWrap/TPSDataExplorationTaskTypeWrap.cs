// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataExplorationTaskTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataExplorationTaskTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ExplorationTaskType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ExplorationTaskType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ExplorationTaskType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ExplorationTaskType.Null);
    Utils.RegisterObject(L, translator, -4, "InteractionState", (object) ExplorationTaskType.InteractionState);
    Utils.RegisterObject(L, translator, -4, "QuestPool", (object) ExplorationTaskType.QuestPool);
    Utils.RegisterObject(L, translator, -4, "Level", (object) ExplorationTaskType.Level);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ExplorationTaskType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataExplorationTaskTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ExplorationTaskType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataExplorationTaskType(L, (ExplorationTaskType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataExplorationTaskType(L, ExplorationTaskType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "InteractionState"))
        {
          objectTranslator.PushTPSDataExplorationTaskType(L, ExplorationTaskType.InteractionState);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "QuestPool"))
        {
          objectTranslator.PushTPSDataExplorationTaskType(L, ExplorationTaskType.QuestPool);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Level"))
        {
          objectTranslator.PushTPSDataExplorationTaskType(L, ExplorationTaskType.Level);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ExplorationTaskType!");
        objectTranslator.PushTPSDataExplorationTaskType(L, ExplorationTaskType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ExplorationTaskType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
