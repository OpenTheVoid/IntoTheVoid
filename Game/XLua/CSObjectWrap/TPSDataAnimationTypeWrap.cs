// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataAnimationTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataAnimationTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (AnimationType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (AnimationType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (AnimationType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) AnimationType.Null);
    Utils.RegisterObject(L, translator, -4, "Normal", (object) AnimationType.Normal);
    Utils.RegisterObject(L, translator, -4, "No", (object) AnimationType.No);
    Utils.RegisterObject(L, translator, -4, "SupportQTE", (object) AnimationType.SupportQTE);
    Utils.RegisterObject(L, translator, -4, "SelfBreak", (object) AnimationType.SelfBreak);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) AnimationType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataAnimationTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (AnimationType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataAnimationType(L, (AnimationType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataAnimationType(L, AnimationType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Normal"))
        {
          objectTranslator.PushTPSDataAnimationType(L, AnimationType.Normal);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "No"))
        {
          objectTranslator.PushTPSDataAnimationType(L, AnimationType.No);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SupportQTE"))
        {
          objectTranslator.PushTPSDataAnimationType(L, AnimationType.SupportQTE);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SelfBreak"))
        {
          objectTranslator.PushTPSDataAnimationType(L, AnimationType.SelfBreak);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.AnimationType!");
        objectTranslator.PushTPSDataAnimationType(L, AnimationType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.AnimationType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
