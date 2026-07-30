// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataResourcesTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataResourcesTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ResourcesType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ResourcesType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ResourcesType), L, (lua_CSFunction) null, 74, 0, 0);
    Utils.RegisterEnumType(L, typeof (ResourcesType));
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataResourcesTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ResourcesType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataResourcesType(L, (ResourcesType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        try
        {
          objectTranslator.TranslateToEnumToTop(L, typeof (ResourcesType), 1);
          break;
        }
        catch (Exception ex)
        {
          return XLua.LuaDLL.Lua.luaL_error(L, $"cast to {typeof (ResourcesType)?.ToString()} exception:{ex?.ToString()}");
        }
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ResourcesType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
