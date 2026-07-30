// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataQTETypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataQTETypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (QTEType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (QTEType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (QTEType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) QTEType.Null);
    Utils.RegisterObject(L, translator, -4, "SingleClick", (object) QTEType.SingleClick);
    Utils.RegisterObject(L, translator, -4, "MultipleClick", (object) QTEType.MultipleClick);
    Utils.RegisterObject(L, translator, -4, "Hold", (object) QTEType.Hold);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) QTEType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataQTETypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (QTEType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataQTEType(L, (QTEType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataQTEType(L, QTEType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SingleClick"))
        {
          objectTranslator.PushTPSDataQTEType(L, QTEType.SingleClick);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MultipleClick"))
        {
          objectTranslator.PushTPSDataQTEType(L, QTEType.MultipleClick);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Hold"))
        {
          objectTranslator.PushTPSDataQTEType(L, QTEType.Hold);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.QTEType!");
        objectTranslator.PushTPSDataQTEType(L, QTEType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.QTEType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
