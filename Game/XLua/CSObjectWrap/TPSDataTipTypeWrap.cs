// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataTipTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataTipTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (TipType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (TipType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (TipType), L, (lua_CSFunction) null, 8, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) TipType.Null);
    Utils.RegisterObject(L, translator, -4, "Announcement", (object) TipType.Announcement);
    Utils.RegisterObject(L, translator, -4, "Tips", (object) TipType.Tips);
    Utils.RegisterObject(L, translator, -4, "Push", (object) TipType.Push);
    Utils.RegisterObject(L, translator, -4, "ToastTips", (object) TipType.ToastTips);
    Utils.RegisterObject(L, translator, -4, "CommonTips", (object) TipType.CommonTips);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) TipType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataTipTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (TipType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataTipType(L, (TipType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataTipType(L, TipType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Announcement"))
        {
          objectTranslator.PushTPSDataTipType(L, TipType.Announcement);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Tips"))
        {
          objectTranslator.PushTPSDataTipType(L, TipType.Tips);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Push"))
        {
          objectTranslator.PushTPSDataTipType(L, TipType.Push);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ToastTips"))
        {
          objectTranslator.PushTPSDataTipType(L, TipType.ToastTips);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CommonTips"))
        {
          objectTranslator.PushTPSDataTipType(L, TipType.CommonTips);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.TipType!");
        objectTranslator.PushTPSDataTipType(L, TipType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.TipType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
