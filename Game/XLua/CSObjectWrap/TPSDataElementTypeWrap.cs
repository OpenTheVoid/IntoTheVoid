// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataElementTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataElementTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ElementType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ElementType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ElementType), L, (lua_CSFunction) null, 14, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ElementType.Null);
    Utils.RegisterObject(L, translator, -4, "ELMT0", (object) ElementType.ELMT0);
    Utils.RegisterObject(L, translator, -4, "ELMT1", (object) ElementType.ELMT1);
    Utils.RegisterObject(L, translator, -4, "ELMT2", (object) ElementType.ELMT2);
    Utils.RegisterObject(L, translator, -4, "ELMT3", (object) ElementType.ELMT3);
    Utils.RegisterObject(L, translator, -4, "ELMT4", (object) ElementType.ELMT4);
    Utils.RegisterObject(L, translator, -4, "ELMT5", (object) ElementType.ELMT5);
    Utils.RegisterObject(L, translator, -4, "ELMT6", (object) ElementType.ELMT6);
    Utils.RegisterObject(L, translator, -4, "ELMT7", (object) ElementType.ELMT7);
    Utils.RegisterObject(L, translator, -4, "ELMT8", (object) ElementType.ELMT8);
    Utils.RegisterObject(L, translator, -4, "ELMT9", (object) ElementType.ELMT9);
    Utils.RegisterObject(L, translator, -4, "ELMT10", (object) ElementType.ELMT10);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ElementType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataElementTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ElementType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataElementType(L, (ElementType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataElementType(L, ElementType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT0"))
        {
          objectTranslator.PushTPSDataElementType(L, ElementType.ELMT0);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT1"))
        {
          objectTranslator.PushTPSDataElementType(L, ElementType.ELMT1);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT2"))
        {
          objectTranslator.PushTPSDataElementType(L, ElementType.ELMT2);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT3"))
        {
          objectTranslator.PushTPSDataElementType(L, ElementType.ELMT3);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT4"))
        {
          objectTranslator.PushTPSDataElementType(L, ElementType.ELMT4);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT5"))
        {
          objectTranslator.PushTPSDataElementType(L, ElementType.ELMT5);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT6"))
        {
          objectTranslator.PushTPSDataElementType(L, ElementType.ELMT6);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT7"))
        {
          objectTranslator.PushTPSDataElementType(L, ElementType.ELMT7);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT8"))
        {
          objectTranslator.PushTPSDataElementType(L, ElementType.ELMT8);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT9"))
        {
          objectTranslator.PushTPSDataElementType(L, ElementType.ELMT9);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT10"))
        {
          objectTranslator.PushTPSDataElementType(L, ElementType.ELMT10);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ElementType!");
        objectTranslator.PushTPSDataElementType(L, ElementType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ElementType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
