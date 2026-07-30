// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataResourceClassWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataResourceClassWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ResourceClass), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ResourceClass), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ResourceClass), L, (lua_CSFunction) null, 9, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ResourceClass.Null);
    Utils.RegisterObject(L, translator, -4, "Char", (object) ResourceClass.Char);
    Utils.RegisterObject(L, translator, -4, "Eqp", (object) ResourceClass.Eqp);
    Utils.RegisterObject(L, translator, -4, "Rel", (object) ResourceClass.Rel);
    Utils.RegisterObject(L, translator, -4, "Enm", (object) ResourceClass.Enm);
    Utils.RegisterObject(L, translator, -4, "Drn", (object) ResourceClass.Drn);
    Utils.RegisterObject(L, translator, -4, "Ptc", (object) ResourceClass.Ptc);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ResourceClass.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataResourceClassWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ResourceClass), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataResourceClass(L, (ResourceClass) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataResourceClass(L, ResourceClass.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Char"))
        {
          objectTranslator.PushTPSDataResourceClass(L, ResourceClass.Char);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Eqp"))
        {
          objectTranslator.PushTPSDataResourceClass(L, ResourceClass.Eqp);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Rel"))
        {
          objectTranslator.PushTPSDataResourceClass(L, ResourceClass.Rel);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Enm"))
        {
          objectTranslator.PushTPSDataResourceClass(L, ResourceClass.Enm);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Drn"))
        {
          objectTranslator.PushTPSDataResourceClass(L, ResourceClass.Drn);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Ptc"))
        {
          objectTranslator.PushTPSDataResourceClass(L, ResourceClass.Ptc);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ResourceClass!");
        objectTranslator.PushTPSDataResourceClass(L, ResourceClass.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ResourceClass! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
