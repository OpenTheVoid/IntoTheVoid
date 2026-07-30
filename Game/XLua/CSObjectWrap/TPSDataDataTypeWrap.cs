// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataDataTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataDataTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (DataType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (DataType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (DataType), L, (lua_CSFunction) null, 9, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) DataType.Null);
    Utils.RegisterObject(L, translator, -4, "WindowUse", (object) DataType.WindowUse);
    Utils.RegisterObject(L, translator, -4, "LevelPass", (object) DataType.LevelPass);
    Utils.RegisterObject(L, translator, -4, "CarryEquipment", (object) DataType.CarryEquipment);
    Utils.RegisterObject(L, translator, -4, "LevelBehavior", (object) DataType.LevelBehavior);
    Utils.RegisterObject(L, translator, -4, "WatchStory", (object) DataType.WatchStory);
    Utils.RegisterObject(L, translator, -4, "WatchCutscene", (object) DataType.WatchCutscene);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) DataType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataDataTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (DataType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataDataType(L, (DataType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataDataType(L, DataType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WindowUse"))
        {
          objectTranslator.PushTPSDataDataType(L, DataType.WindowUse);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LevelPass"))
        {
          objectTranslator.PushTPSDataDataType(L, DataType.LevelPass);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CarryEquipment"))
        {
          objectTranslator.PushTPSDataDataType(L, DataType.CarryEquipment);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LevelBehavior"))
        {
          objectTranslator.PushTPSDataDataType(L, DataType.LevelBehavior);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WatchStory"))
        {
          objectTranslator.PushTPSDataDataType(L, DataType.WatchStory);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WatchCutscene"))
        {
          objectTranslator.PushTPSDataDataType(L, DataType.WatchCutscene);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.DataType!");
        objectTranslator.PushTPSDataDataType(L, DataType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.DataType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
