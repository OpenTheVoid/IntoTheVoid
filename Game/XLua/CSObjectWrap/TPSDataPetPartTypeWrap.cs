// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataPetPartTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataPetPartTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (PetPartType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (PetPartType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (PetPartType), L, (lua_CSFunction) null, 11, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) PetPartType.Null);
    Utils.RegisterObject(L, translator, -4, "Body", (object) PetPartType.Body);
    Utils.RegisterObject(L, translator, -4, "Face", (object) PetPartType.Face);
    Utils.RegisterObject(L, translator, -4, "Patterns", (object) PetPartType.Patterns);
    Utils.RegisterObject(L, translator, -4, "Tail", (object) PetPartType.Tail);
    Utils.RegisterObject(L, translator, -4, "Foot", (object) PetPartType.Foot);
    Utils.RegisterObject(L, translator, -4, "Shine", (object) PetPartType.Shine);
    Utils.RegisterObject(L, translator, -4, "Scale", (object) PetPartType.Scale);
    Utils.RegisterObject(L, translator, -4, "Color", (object) PetPartType.Color);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) PetPartType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataPetPartTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (PetPartType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataPetPartType(L, (PetPartType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataPetPartType(L, PetPartType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Body"))
        {
          objectTranslator.PushTPSDataPetPartType(L, PetPartType.Body);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Face"))
        {
          objectTranslator.PushTPSDataPetPartType(L, PetPartType.Face);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Patterns"))
        {
          objectTranslator.PushTPSDataPetPartType(L, PetPartType.Patterns);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Tail"))
        {
          objectTranslator.PushTPSDataPetPartType(L, PetPartType.Tail);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Foot"))
        {
          objectTranslator.PushTPSDataPetPartType(L, PetPartType.Foot);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Shine"))
        {
          objectTranslator.PushTPSDataPetPartType(L, PetPartType.Shine);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Scale"))
        {
          objectTranslator.PushTPSDataPetPartType(L, PetPartType.Scale);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Color"))
        {
          objectTranslator.PushTPSDataPetPartType(L, PetPartType.Color);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.PetPartType!");
        objectTranslator.PushTPSDataPetPartType(L, PetPartType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.PetPartType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
