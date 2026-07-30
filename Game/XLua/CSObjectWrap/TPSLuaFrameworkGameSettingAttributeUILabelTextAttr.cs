// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaFrameworkGameSettingAttributeUILabelTextAttributeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSLuaFramework.GameSettingAttribute;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaFrameworkGameSettingAttributeUILabelTextAttributeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (UILabelTextAttribute);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 1, 1);
    Utils.RegisterFunc(L, -2, "text", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUILabelTextAttributeWrap._g_get_text));
    Utils.RegisterFunc(L, -1, "text", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUILabelTextAttributeWrap._s_set_text));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUILabelTextAttributeWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        UILabelTextAttribute o = new UILabelTextAttribute(XLua.LuaDLL.Lua.lua_tostring(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        UILabelTextAttribute o = new UILabelTextAttribute(XLua.LuaDLL.Lua.lua_tostring(L, 2), XLua.LuaDLL.Lua.lua_tostring(L, 3));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSLuaFramework.GameSettingAttribute.UILabelTextAttribute constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_text(IntPtr L)
  {
    try
    {
      UILabelTextAttribute csObj = (UILabelTextAttribute) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.text);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_text(IntPtr L)
  {
    try
    {
      ((UILabelTextAttribute) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).text = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
