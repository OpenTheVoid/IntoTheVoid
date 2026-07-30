// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ResolutionTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ResolutionTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ResolutionType);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 2, 2);
    Utils.RegisterFunc(L, -2, "width", new lua_CSFunction(ResolutionTypeWrap._g_get_width));
    Utils.RegisterFunc(L, -2, "height", new lua_CSFunction(ResolutionTypeWrap._g_get_height));
    Utils.RegisterFunc(L, -1, "width", new lua_CSFunction(ResolutionTypeWrap._s_set_width));
    Utils.RegisterFunc(L, -1, "height", new lua_CSFunction(ResolutionTypeWrap._s_set_height));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ResolutionTypeWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        ResolutionType o = new ResolutionType(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), XLua.LuaDLL.Lua.xlua_tointeger(L, 3));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        objectTranslator.Push(L, (object) new ResolutionType());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to ResolutionType constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_width(IntPtr L)
  {
    try
    {
      ResolutionType v;
      ObjectTranslatorPool.Instance.Find(L).Get<ResolutionType>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.width);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_height(IntPtr L)
  {
    try
    {
      ResolutionType v;
      ObjectTranslatorPool.Instance.Find(L).Get<ResolutionType>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.height);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_width(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ResolutionType v;
      objectTranslator.Get<ResolutionType>(L, 1, out v);
      v.width = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_height(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ResolutionType v;
      objectTranslator.Get<ResolutionType>(L, 1, out v);
      v.height = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
