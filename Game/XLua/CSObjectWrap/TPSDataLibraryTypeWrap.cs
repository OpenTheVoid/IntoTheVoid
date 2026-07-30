// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataLibraryTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataLibraryTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (LibraryType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (LibraryType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (LibraryType), L, (lua_CSFunction) null, 11, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) LibraryType.Null);
    Utils.RegisterObject(L, translator, -4, "Tutorial", (object) LibraryType.Tutorial);
    Utils.RegisterObject(L, translator, -4, "Introduction", (object) LibraryType.Introduction);
    Utils.RegisterObject(L, translator, -4, "Mod", (object) LibraryType.Mod);
    Utils.RegisterObject(L, translator, -4, "Material", (object) LibraryType.Material);
    Utils.RegisterObject(L, translator, -4, "Enemy", (object) LibraryType.Enemy);
    Utils.RegisterObject(L, translator, -4, "System", (object) LibraryType.System);
    Utils.RegisterObject(L, translator, -4, "Advance", (object) LibraryType.Advance);
    Utils.RegisterObject(L, translator, -4, "Level", (object) LibraryType.Level);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) LibraryType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataLibraryTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (LibraryType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataLibraryType(L, (LibraryType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataLibraryType(L, LibraryType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Tutorial"))
        {
          objectTranslator.PushTPSDataLibraryType(L, LibraryType.Tutorial);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Introduction"))
        {
          objectTranslator.PushTPSDataLibraryType(L, LibraryType.Introduction);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Mod"))
        {
          objectTranslator.PushTPSDataLibraryType(L, LibraryType.Mod);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Material"))
        {
          objectTranslator.PushTPSDataLibraryType(L, LibraryType.Material);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Enemy"))
        {
          objectTranslator.PushTPSDataLibraryType(L, LibraryType.Enemy);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "System"))
        {
          objectTranslator.PushTPSDataLibraryType(L, LibraryType.System);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Advance"))
        {
          objectTranslator.PushTPSDataLibraryType(L, LibraryType.Advance);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Level"))
        {
          objectTranslator.PushTPSDataLibraryType(L, LibraryType.Level);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.LibraryType!");
        objectTranslator.PushTPSDataLibraryType(L, LibraryType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.LibraryType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
