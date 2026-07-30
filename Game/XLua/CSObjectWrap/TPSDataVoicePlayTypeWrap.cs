// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataVoicePlayTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataVoicePlayTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (VoicePlayType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (VoicePlayType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (VoicePlayType), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) VoicePlayType.Null);
    Utils.RegisterObject(L, translator, -4, "Event", (object) VoicePlayType.Event);
    Utils.RegisterObject(L, translator, -4, "Switch", (object) VoicePlayType.Switch);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) VoicePlayType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataVoicePlayTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (VoicePlayType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataVoicePlayType(L, (VoicePlayType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataVoicePlayType(L, VoicePlayType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Event"))
        {
          objectTranslator.PushTPSDataVoicePlayType(L, VoicePlayType.Event);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Switch"))
        {
          objectTranslator.PushTPSDataVoicePlayType(L, VoicePlayType.Switch);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.VoicePlayType!");
        objectTranslator.PushTPSDataVoicePlayType(L, VoicePlayType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.VoicePlayType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
