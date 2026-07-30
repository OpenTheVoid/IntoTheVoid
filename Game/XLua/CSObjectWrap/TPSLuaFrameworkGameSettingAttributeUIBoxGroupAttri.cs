// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaFrameworkGameSettingAttributeUIBoxGroupAttributeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSLuaFramework.GameSettingAttribute;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaFrameworkGameSettingAttributeUIBoxGroupAttributeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (UIBoxGroupAttribute);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 1, 1);
    Utils.RegisterFunc(L, -2, "title", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUIBoxGroupAttributeWrap._g_get_title));
    Utils.RegisterFunc(L, -1, "title", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUIBoxGroupAttributeWrap._s_set_title));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUIBoxGroupAttributeWrap.__CreateInstance), 1, 0, 0);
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
        UIBoxGroupAttribute o = new UIBoxGroupAttribute(XLua.LuaDLL.Lua.lua_tostring(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_5:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSLuaFramework.GameSettingAttribute.UIBoxGroupAttribute constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_title(IntPtr L)
  {
    try
    {
      UIBoxGroupAttribute csObj = (UIBoxGroupAttribute) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.title);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_title(IntPtr L)
  {
    try
    {
      ((UIBoxGroupAttribute) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).title = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
