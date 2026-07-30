// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaFrameworkGameSettingAttributeUITipsBtnAttributeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSLuaFramework.GameSettingAttribute;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaFrameworkGameSettingAttributeUITipsBtnAttributeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (UITipsBtnAttribute);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 2, 2);
    Utils.RegisterFunc(L, -3, "GetText", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUITipsBtnAttributeWrap._m_GetText));
    Utils.RegisterFunc(L, -2, "text", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUITipsBtnAttributeWrap._g_get_text));
    Utils.RegisterFunc(L, -2, "langid", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUITipsBtnAttributeWrap._g_get_langid));
    Utils.RegisterFunc(L, -1, "text", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUITipsBtnAttributeWrap._s_set_text));
    Utils.RegisterFunc(L, -1, "langid", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUITipsBtnAttributeWrap._s_set_langid));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUITipsBtnAttributeWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        UITipsBtnAttribute o = new UITipsBtnAttribute(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        UITipsBtnAttribute o = new UITipsBtnAttribute(XLua.LuaDLL.Lua.lua_tostring(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSLuaFramework.GameSettingAttribute.UITipsBtnAttribute constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetText(IntPtr L)
  {
    try
    {
      string text = ((UITipsBtnAttribute) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetText();
      XLua.LuaDLL.Lua.lua_pushstring(L, text);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_text(IntPtr L)
  {
    try
    {
      UITipsBtnAttribute csObj = (UITipsBtnAttribute) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.text);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_langid(IntPtr L)
  {
    try
    {
      UITipsBtnAttribute csObj = (UITipsBtnAttribute) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.langid);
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
      ((UITipsBtnAttribute) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).text = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_langid(IntPtr L)
  {
    try
    {
      ((UITipsBtnAttribute) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).langid = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
