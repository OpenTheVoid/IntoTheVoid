// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningUpdateTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningUpdateTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    XLua.Utils.BeginObjectRegister(typeof (UpdateType), L, translator, 0, 0, 0, 0);
    XLua.Utils.EndObjectRegister(typeof (UpdateType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(typeof (UpdateType), L, (lua_CSFunction) null, 5, 0, 0);
    XLua.Utils.RegisterObject(L, translator, -4, "Normal", (object) UpdateType.Normal);
    XLua.Utils.RegisterObject(L, translator, -4, "Late", (object) UpdateType.Late);
    XLua.Utils.RegisterObject(L, translator, -4, "Fixed", (object) UpdateType.Fixed);
    XLua.Utils.RegisterObject(L, translator, -4, "Manual", (object) UpdateType.Manual);
    XLua.Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(DGTweeningUpdateTypeWrap.__CastFrom));
    XLua.Utils.EndClassRegister(typeof (UpdateType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushDGTweeningUpdateType(L, (UpdateType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Normal"))
        {
          objectTranslator.PushDGTweeningUpdateType(L, UpdateType.Normal);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Late"))
        {
          objectTranslator.PushDGTweeningUpdateType(L, UpdateType.Late);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Fixed"))
        {
          objectTranslator.PushDGTweeningUpdateType(L, UpdateType.Fixed);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Manual"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for DG.Tweening.UpdateType!");
        objectTranslator.PushDGTweeningUpdateType(L, UpdateType.Manual);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for DG.Tweening.UpdateType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
