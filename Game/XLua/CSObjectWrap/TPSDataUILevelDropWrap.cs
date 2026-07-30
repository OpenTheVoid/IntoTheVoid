// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataUILevelDropWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataUILevelDropWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (UILevelDrop), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (UILevelDrop), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (UILevelDrop), L, (lua_CSFunction) null, 9, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) UILevelDrop.Null);
    Utils.RegisterObject(L, translator, -4, "Normal", (object) UILevelDrop.Normal);
    Utils.RegisterObject(L, translator, -4, "Gold", (object) UILevelDrop.Gold);
    Utils.RegisterObject(L, translator, -4, "Diamond", (object) UILevelDrop.Diamond);
    Utils.RegisterObject(L, translator, -4, "ModStack", (object) UILevelDrop.ModStack);
    Utils.RegisterObject(L, translator, -4, "Exp", (object) UILevelDrop.Exp);
    Utils.RegisterObject(L, translator, -4, "Remnant", (object) UILevelDrop.Remnant);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) UILevelDrop.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataUILevelDropWrap.__CastFrom));
    Utils.EndClassRegister(typeof (UILevelDrop), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataUILevelDrop(L, (UILevelDrop) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataUILevelDrop(L, UILevelDrop.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Normal"))
        {
          objectTranslator.PushTPSDataUILevelDrop(L, UILevelDrop.Normal);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Gold"))
        {
          objectTranslator.PushTPSDataUILevelDrop(L, UILevelDrop.Gold);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Diamond"))
        {
          objectTranslator.PushTPSDataUILevelDrop(L, UILevelDrop.Diamond);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ModStack"))
        {
          objectTranslator.PushTPSDataUILevelDrop(L, UILevelDrop.ModStack);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Exp"))
        {
          objectTranslator.PushTPSDataUILevelDrop(L, UILevelDrop.Exp);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Remnant"))
        {
          objectTranslator.PushTPSDataUILevelDrop(L, UILevelDrop.Remnant);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.UILevelDrop!");
        objectTranslator.PushTPSDataUILevelDrop(L, UILevelDrop.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.UILevelDrop! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
