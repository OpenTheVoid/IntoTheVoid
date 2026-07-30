// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaFrameworkGameSettingAttributeUISettingPageAttributeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSLuaFramework.GameSettingAttribute;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaFrameworkGameSettingAttributeUISettingPageAttributeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (UISettingPageAttribute);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 1, 1);
    Utils.RegisterFunc(L, -2, "page", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUISettingPageAttributeWrap._g_get_page));
    Utils.RegisterFunc(L, -1, "page", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUISettingPageAttributeWrap._s_set_page));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUISettingPageAttributeWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_5;
        }
        UISettingPageAttribute o = new UISettingPageAttribute(XLua.LuaDLL.Lua.lua_tostring(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_5:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSLuaFramework.GameSettingAttribute.UISettingPageAttribute constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_page(IntPtr L)
  {
    try
    {
      UISettingPageAttribute csObj = (UISettingPageAttribute) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.page);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_page(IntPtr L)
  {
    try
    {
      ((UISettingPageAttribute) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).page = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
