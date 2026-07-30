// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeQuestTagDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.Quest;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeQuestTagDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (TagData);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 3, 3);
    Utils.RegisterFunc(L, -2, "value", new lua_CSFunction(TPSRunTimeQuestTagDataWrap._g_get_value));
    Utils.RegisterFunc(L, -2, "type", new lua_CSFunction(TPSRunTimeQuestTagDataWrap._g_get_type));
    Utils.RegisterFunc(L, -2, "tag", new lua_CSFunction(TPSRunTimeQuestTagDataWrap._g_get_tag));
    Utils.RegisterFunc(L, -1, "value", new lua_CSFunction(TPSRunTimeQuestTagDataWrap._s_set_value));
    Utils.RegisterFunc(L, -1, "type", new lua_CSFunction(TPSRunTimeQuestTagDataWrap._s_set_type));
    Utils.RegisterFunc(L, -1, "tag", new lua_CSFunction(TPSRunTimeQuestTagDataWrap._s_set_tag));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSRunTimeQuestTagDataWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 4 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ActionTag>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        string tag = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        ActionTag val;
        objectTranslator.Get(L, 3, out val);
        int initialValue = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        TagData o = new TagData(tag, val, initialValue);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ActionTag>(L, 3))
      {
        string tag = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        ActionTag val;
        objectTranslator.Get(L, 3, out val);
        TagData o = new TagData(tag, val);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        objectTranslator.Push(L, (object) new TagData());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.Quest.TagData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_value(IntPtr L)
  {
    try
    {
      TagData v;
      ObjectTranslatorPool.Instance.Find(L).Get<TagData>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.value);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_type(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TagData v;
      objectTranslator.Get<TagData>(L, 1, out v);
      objectTranslator.PushTPSDataActionTag(L, v.type);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_tag(IntPtr L)
  {
    try
    {
      TagData v;
      ObjectTranslatorPool.Instance.Find(L).Get<TagData>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushstring(L, v.tag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_value(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TagData v;
      objectTranslator.Get<TagData>(L, 1, out v);
      v.value = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_type(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TagData v;
      objectTranslator.Get<TagData>(L, 1, out v);
      ActionTag val;
      objectTranslator.Get(L, 2, out val);
      v.type = val;
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_tag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TagData v;
      objectTranslator.Get<TagData>(L, 1, out v);
      v.tag = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
