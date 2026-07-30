// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.GuideTipsTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class GuideTipsTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (GuideTipsType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (GuideTipsType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (GuideTipsType), L, (lua_CSFunction) null, 4, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Button", (object) GuideTipsType.Button);
    Utils.RegisterObject(L, translator, -4, "Hover", (object) GuideTipsType.Hover);
    Utils.RegisterObject(L, translator, -4, "BaseControl", (object) GuideTipsType.BaseControl);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(GuideTipsTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (GuideTipsType), L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushGuideTipsType(L, (GuideTipsType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Button"))
        {
          objectTranslator.PushGuideTipsType(L, GuideTipsType.Button);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Hover"))
        {
          objectTranslator.PushGuideTipsType(L, GuideTipsType.Hover);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BaseControl"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for GuideTipsType!");
        objectTranslator.PushGuideTipsType(L, GuideTipsType.BaseControl);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for GuideTipsType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
