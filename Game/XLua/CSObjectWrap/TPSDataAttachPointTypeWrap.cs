// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataAttachPointTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataAttachPointTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (AttachPointType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (AttachPointType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (AttachPointType), L, (lua_CSFunction) null, 8, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) AttachPointType.Null);
    Utils.RegisterObject(L, translator, -4, "Normal", (object) AttachPointType.Normal);
    Utils.RegisterObject(L, translator, -4, "Independent", (object) AttachPointType.Independent);
    Utils.RegisterObject(L, translator, -4, "Limb", (object) AttachPointType.Limb);
    Utils.RegisterObject(L, translator, -4, "Fragile", (object) AttachPointType.Fragile);
    Utils.RegisterObject(L, translator, -4, "TriesLimit", (object) AttachPointType.TriesLimit);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) AttachPointType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataAttachPointTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (AttachPointType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataAttachPointType(L, (AttachPointType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataAttachPointType(L, AttachPointType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Normal"))
        {
          objectTranslator.PushTPSDataAttachPointType(L, AttachPointType.Normal);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Independent"))
        {
          objectTranslator.PushTPSDataAttachPointType(L, AttachPointType.Independent);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Limb"))
        {
          objectTranslator.PushTPSDataAttachPointType(L, AttachPointType.Limb);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Fragile"))
        {
          objectTranslator.PushTPSDataAttachPointType(L, AttachPointType.Fragile);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TriesLimit"))
        {
          objectTranslator.PushTPSDataAttachPointType(L, AttachPointType.TriesLimit);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.AttachPointType!");
        objectTranslator.PushTPSDataAttachPointType(L, AttachPointType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.AttachPointType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
