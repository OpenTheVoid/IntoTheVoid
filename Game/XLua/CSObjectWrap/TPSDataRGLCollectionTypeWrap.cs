// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataRGLCollectionTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataRGLCollectionTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (RGLCollectionType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (RGLCollectionType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (RGLCollectionType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) RGLCollectionType.Null);
    Utils.RegisterObject(L, translator, -4, "Enemy", (object) RGLCollectionType.Enemy);
    Utils.RegisterObject(L, translator, -4, "MOD", (object) RGLCollectionType.MOD);
    Utils.RegisterObject(L, translator, -4, "Relic", (object) RGLCollectionType.Relic);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) RGLCollectionType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataRGLCollectionTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (RGLCollectionType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataRGLCollectionType(L, (RGLCollectionType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataRGLCollectionType(L, RGLCollectionType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Enemy"))
        {
          objectTranslator.PushTPSDataRGLCollectionType(L, RGLCollectionType.Enemy);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MOD"))
        {
          objectTranslator.PushTPSDataRGLCollectionType(L, RGLCollectionType.MOD);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Relic"))
        {
          objectTranslator.PushTPSDataRGLCollectionType(L, RGLCollectionType.Relic);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.RGLCollectionType!");
        objectTranslator.PushTPSDataRGLCollectionType(L, RGLCollectionType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.RGLCollectionType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
