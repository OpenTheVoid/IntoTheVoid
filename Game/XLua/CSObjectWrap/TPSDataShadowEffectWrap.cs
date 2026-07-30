// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataShadowEffectWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataShadowEffectWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ShadowEffect), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ShadowEffect), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ShadowEffect), L, (lua_CSFunction) null, 9, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ShadowEffect.Null);
    Utils.RegisterObject(L, translator, -4, "OnlyLight", (object) ShadowEffect.OnlyLight);
    Utils.RegisterObject(L, translator, -4, "OnlyClick", (object) ShadowEffect.OnlyClick);
    Utils.RegisterObject(L, translator, -4, "VideoText", (object) ShadowEffect.VideoText);
    Utils.RegisterObject(L, translator, -4, "AlwaysLight", (object) ShadowEffect.AlwaysLight);
    Utils.RegisterObject(L, translator, -4, "GuideTip", (object) ShadowEffect.GuideTip);
    Utils.RegisterObject(L, translator, -4, "ThroughClick", (object) ShadowEffect.ThroughClick);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ShadowEffect.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataShadowEffectWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ShadowEffect), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataShadowEffect(L, (ShadowEffect) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataShadowEffect(L, ShadowEffect.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnlyLight"))
        {
          objectTranslator.PushTPSDataShadowEffect(L, ShadowEffect.OnlyLight);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnlyClick"))
        {
          objectTranslator.PushTPSDataShadowEffect(L, ShadowEffect.OnlyClick);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "VideoText"))
        {
          objectTranslator.PushTPSDataShadowEffect(L, ShadowEffect.VideoText);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AlwaysLight"))
        {
          objectTranslator.PushTPSDataShadowEffect(L, ShadowEffect.AlwaysLight);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GuideTip"))
        {
          objectTranslator.PushTPSDataShadowEffect(L, ShadowEffect.GuideTip);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ThroughClick"))
        {
          objectTranslator.PushTPSDataShadowEffect(L, ShadowEffect.ThroughClick);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ShadowEffect!");
        objectTranslator.PushTPSDataShadowEffect(L, ShadowEffect.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ShadowEffect! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
