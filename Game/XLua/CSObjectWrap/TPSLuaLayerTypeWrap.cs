// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaLayerTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaLayerTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (LayerType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (LayerType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (LayerType), L, (lua_CSFunction) null, 8, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Fixed", (object) LayerType.Fixed);
    Utils.RegisterObject(L, translator, -4, "Normal", (object) LayerType.Normal);
    Utils.RegisterObject(L, translator, -4, "TopBar", (object) LayerType.TopBar);
    Utils.RegisterObject(L, translator, -4, "Upper", (object) LayerType.Upper);
    Utils.RegisterObject(L, translator, -4, "PopUp", (object) LayerType.PopUp);
    Utils.RegisterObject(L, translator, -4, "D3", (object) LayerType.D3);
    Utils.RegisterObject(L, translator, -4, "D3Upper", (object) LayerType.D3Upper);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSLuaLayerTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (LayerType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSLuaLayerType(L, (LayerType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Fixed"))
        {
          objectTranslator.PushTPSLuaLayerType(L, LayerType.Fixed);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Normal"))
        {
          objectTranslator.PushTPSLuaLayerType(L, LayerType.Normal);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TopBar"))
        {
          objectTranslator.PushTPSLuaLayerType(L, LayerType.TopBar);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Upper"))
        {
          objectTranslator.PushTPSLuaLayerType(L, LayerType.Upper);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PopUp"))
        {
          objectTranslator.PushTPSLuaLayerType(L, LayerType.PopUp);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "D3"))
        {
          objectTranslator.PushTPSLuaLayerType(L, LayerType.D3);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "D3Upper"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.Lua.LayerType!");
        objectTranslator.PushTPSLuaLayerType(L, LayerType.D3Upper);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.Lua.LayerType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
