// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataResourceTagWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataResourceTagWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ResourceTag), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ResourceTag), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ResourceTag), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ResourceTag.Null);
    Utils.RegisterObject(L, translator, -4, "MainSceneScreen", (object) ResourceTag.MainSceneScreen);
    Utils.RegisterObject(L, translator, -4, "Normal", (object) ResourceTag.Normal);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ResourceTag.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataResourceTagWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ResourceTag), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataResourceTag(L, (ResourceTag) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataResourceTag(L, ResourceTag.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MainSceneScreen"))
        {
          objectTranslator.PushTPSDataResourceTag(L, ResourceTag.MainSceneScreen);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Normal"))
        {
          objectTranslator.PushTPSDataResourceTag(L, ResourceTag.Normal);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ResourceTag!");
        objectTranslator.PushTPSDataResourceTag(L, ResourceTag.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ResourceTag! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
