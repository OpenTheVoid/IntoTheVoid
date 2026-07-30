// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataObjectTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataObjectTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ObjectType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ObjectType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ObjectType), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ObjectType.Null);
    Utils.RegisterObject(L, translator, -4, "Tower", (object) ObjectType.Tower);
    Utils.RegisterObject(L, translator, -4, "Servant", (object) ObjectType.Servant);
    Utils.RegisterObject(L, translator, -4, "ConsumablesBuff", (object) ObjectType.ConsumablesBuff);
    Utils.RegisterObject(L, translator, -4, "ConsumablesObject", (object) ObjectType.ConsumablesObject);
    Utils.RegisterObject(L, translator, -4, "StoryTower", (object) ObjectType.StoryTower);
    Utils.RegisterObject(L, translator, -4, "Action", (object) ObjectType.Action);
    Utils.RegisterObject(L, translator, -4, "Expresstion", (object) ObjectType.Expresstion);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ObjectType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataObjectTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ObjectType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataObjectType(L, (ObjectType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataObjectType(L, ObjectType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Tower"))
        {
          objectTranslator.PushTPSDataObjectType(L, ObjectType.Tower);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Servant"))
        {
          objectTranslator.PushTPSDataObjectType(L, ObjectType.Servant);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ConsumablesBuff"))
        {
          objectTranslator.PushTPSDataObjectType(L, ObjectType.ConsumablesBuff);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ConsumablesObject"))
        {
          objectTranslator.PushTPSDataObjectType(L, ObjectType.ConsumablesObject);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "StoryTower"))
        {
          objectTranslator.PushTPSDataObjectType(L, ObjectType.StoryTower);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Action"))
        {
          objectTranslator.PushTPSDataObjectType(L, ObjectType.Action);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Expresstion"))
        {
          objectTranslator.PushTPSDataObjectType(L, ObjectType.Expresstion);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ObjectType!");
        objectTranslator.PushTPSDataObjectType(L, ObjectType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ObjectType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
