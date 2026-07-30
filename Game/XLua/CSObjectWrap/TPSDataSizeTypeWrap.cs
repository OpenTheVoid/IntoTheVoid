// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSizeTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSizeTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (SizeType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (SizeType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (SizeType), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) SizeType.Null);
    Utils.RegisterObject(L, translator, -4, "Sworm", (object) SizeType.Sworm);
    Utils.RegisterObject(L, translator, -4, "Puppet", (object) SizeType.Puppet);
    Utils.RegisterObject(L, translator, -4, "Dwarf", (object) SizeType.Dwarf);
    Utils.RegisterObject(L, translator, -4, "Humanoid", (object) SizeType.Humanoid);
    Utils.RegisterObject(L, translator, -4, "Bully", (object) SizeType.Bully);
    Utils.RegisterObject(L, translator, -4, "Giant", (object) SizeType.Giant);
    Utils.RegisterObject(L, translator, -4, "Godzilla", (object) SizeType.Godzilla);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) SizeType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataSizeTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (SizeType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataSizeType(L, (SizeType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataSizeType(L, SizeType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Sworm"))
        {
          objectTranslator.PushTPSDataSizeType(L, SizeType.Sworm);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Puppet"))
        {
          objectTranslator.PushTPSDataSizeType(L, SizeType.Puppet);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dwarf"))
        {
          objectTranslator.PushTPSDataSizeType(L, SizeType.Dwarf);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Humanoid"))
        {
          objectTranslator.PushTPSDataSizeType(L, SizeType.Humanoid);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Bully"))
        {
          objectTranslator.PushTPSDataSizeType(L, SizeType.Bully);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Giant"))
        {
          objectTranslator.PushTPSDataSizeType(L, SizeType.Giant);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Godzilla"))
        {
          objectTranslator.PushTPSDataSizeType(L, SizeType.Godzilla);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.SizeType!");
        objectTranslator.PushTPSDataSizeType(L, SizeType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.SizeType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
