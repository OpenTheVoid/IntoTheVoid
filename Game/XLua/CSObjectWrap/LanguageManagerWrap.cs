// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.LanguageManagerWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class LanguageManagerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (LanguageManager);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(LanguageManagerWrap.__CreateInstance), 12, 1, 1);
    Utils.RegisterFunc(L, -4, "GetName", new lua_CSFunction(LanguageManagerWrap._m_GetName_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetNameByKey", new lua_CSFunction(LanguageManagerWrap._m_GetNameByKey_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSubName", new lua_CSFunction(LanguageManagerWrap._m_GetSubName_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSubNameByKey", new lua_CSFunction(LanguageManagerWrap._m_GetSubNameByKey_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSubText", new lua_CSFunction(LanguageManagerWrap._m_GetSubText_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSubTextByKey", new lua_CSFunction(LanguageManagerWrap._m_GetSubTextByKey_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetText", new lua_CSFunction(LanguageManagerWrap._m_GetText_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetTextByKey", new lua_CSFunction(LanguageManagerWrap._m_GetTextByKey_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetBPText", new lua_CSFunction(LanguageManagerWrap._m_GetBPText_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetKey", new lua_CSFunction(LanguageManagerWrap._m_GetKey_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetLanguageType", new lua_CSFunction(LanguageManagerWrap._m_GetLanguageType_xlua_st_));
    Utils.RegisterFunc(L, -2, "LanguageIDZero", new lua_CSFunction(LanguageManagerWrap._g_get_LanguageIDZero));
    Utils.RegisterFunc(L, -1, "LanguageIDZero", new lua_CSFunction(LanguageManagerWrap._s_set_LanguageIDZero));
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        LanguageManager o = new LanguageManager();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to LanguageManager constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetName_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string name = LanguageManager.GetName(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, name);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetNameByKey_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string nameByKey = LanguageManager.GetNameByKey(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, nameByKey);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSubName_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string subName = LanguageManager.GetSubName(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, subName);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSubNameByKey_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string subNameByKey = LanguageManager.GetSubNameByKey(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, subNameByKey);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSubText_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string subText = LanguageManager.GetSubText(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, subText);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSubTextByKey_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string subTextByKey = LanguageManager.GetSubTextByKey(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, subTextByKey);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetText_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string text = LanguageManager.GetText(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, text);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTextByKey_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string textByKey = LanguageManager.GetTextByKey(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, textByKey);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBPText_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string bpText = LanguageManager.GetBPText(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, bpText);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetKey_xlua_st_(IntPtr L)
  {
    try
    {
      string key = LanguageManager.GetKey(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.lua_pushstring(L, key);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLanguageType_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string languageType = LanguageManager.GetLanguageType((LanguageSht) objectTranslator.GetObject(L, 1, typeof (LanguageSht)), XLua.LuaDLL.Lua.lua_tostring(L, 2), objectTranslator.GetParams<string>(L, 3));
      XLua.LuaDLL.Lua.lua_pushstring(L, languageType);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LanguageIDZero(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushstring(L, LanguageManager.LanguageIDZero);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LanguageIDZero(IntPtr L)
  {
    try
    {
      LanguageManager.LanguageIDZero = XLua.LuaDLL.Lua.lua_tostring(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
