// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaUnitFinalOutAttrResultWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaUnitFinalOutAttrResultWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (UnitFinalOutAttrResult);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 10, 10);
    Utils.RegisterFunc(L, -2, "charaBase", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._g_get_charaBase));
    Utils.RegisterFunc(L, -2, "weaponBase", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._g_get_weaponBase));
    Utils.RegisterFunc(L, -2, "frameBase", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._g_get_frameBase));
    Utils.RegisterFunc(L, -2, "modAdd", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._g_get_modAdd));
    Utils.RegisterFunc(L, -2, "modMult", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._g_get_modMult));
    Utils.RegisterFunc(L, -2, "finalNum", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._g_get_finalNum));
    Utils.RegisterFunc(L, -2, "attributeKey", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._g_get_attributeKey));
    Utils.RegisterFunc(L, -2, "finalNumExceptOther", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._g_get_finalNumExceptOther));
    Utils.RegisterFunc(L, -2, "otherModAdd", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._g_get_otherModAdd));
    Utils.RegisterFunc(L, -2, "otherModMult", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._g_get_otherModMult));
    Utils.RegisterFunc(L, -1, "charaBase", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._s_set_charaBase));
    Utils.RegisterFunc(L, -1, "weaponBase", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._s_set_weaponBase));
    Utils.RegisterFunc(L, -1, "frameBase", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._s_set_frameBase));
    Utils.RegisterFunc(L, -1, "modAdd", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._s_set_modAdd));
    Utils.RegisterFunc(L, -1, "modMult", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._s_set_modMult));
    Utils.RegisterFunc(L, -1, "finalNum", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._s_set_finalNum));
    Utils.RegisterFunc(L, -1, "attributeKey", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._s_set_attributeKey));
    Utils.RegisterFunc(L, -1, "finalNumExceptOther", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._s_set_finalNumExceptOther));
    Utils.RegisterFunc(L, -1, "otherModAdd", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._s_set_otherModAdd));
    Utils.RegisterFunc(L, -1, "otherModMult", new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap._s_set_otherModMult));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaUnitFinalOutAttrResultWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        objectTranslator.PushTPSLuaUnitFinalOutAttrResult(L, new UnitFinalOutAttrResult());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.UnitFinalOutAttrResult constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_charaBase(IntPtr L)
  {
    try
    {
      UnitFinalOutAttrResult val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.charaBase);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_weaponBase(IntPtr L)
  {
    try
    {
      UnitFinalOutAttrResult val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.weaponBase);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_frameBase(IntPtr L)
  {
    try
    {
      UnitFinalOutAttrResult val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.frameBase);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_modAdd(IntPtr L)
  {
    try
    {
      UnitFinalOutAttrResult val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.modAdd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_modMult(IntPtr L)
  {
    try
    {
      UnitFinalOutAttrResult val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.modMult);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_finalNum(IntPtr L)
  {
    try
    {
      UnitFinalOutAttrResult val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.finalNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_attributeKey(IntPtr L)
  {
    try
    {
      UnitFinalOutAttrResult val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.attributeKey);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_finalNumExceptOther(IntPtr L)
  {
    try
    {
      UnitFinalOutAttrResult val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.finalNumExceptOther);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_otherModAdd(IntPtr L)
  {
    try
    {
      UnitFinalOutAttrResult val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.otherModAdd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_otherModMult(IntPtr L)
  {
    try
    {
      UnitFinalOutAttrResult val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) val.otherModMult);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_charaBase(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnitFinalOutAttrResult val;
      objectTranslator.Get(L, 1, out val);
      val.charaBase = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateTPSLuaUnitFinalOutAttrResult(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_weaponBase(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnitFinalOutAttrResult val;
      objectTranslator.Get(L, 1, out val);
      val.weaponBase = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateTPSLuaUnitFinalOutAttrResult(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_frameBase(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnitFinalOutAttrResult val;
      objectTranslator.Get(L, 1, out val);
      val.frameBase = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateTPSLuaUnitFinalOutAttrResult(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_modAdd(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnitFinalOutAttrResult val;
      objectTranslator.Get(L, 1, out val);
      val.modAdd = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateTPSLuaUnitFinalOutAttrResult(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_modMult(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnitFinalOutAttrResult val;
      objectTranslator.Get(L, 1, out val);
      val.modMult = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateTPSLuaUnitFinalOutAttrResult(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_finalNum(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnitFinalOutAttrResult val;
      objectTranslator.Get(L, 1, out val);
      val.finalNum = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateTPSLuaUnitFinalOutAttrResult(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_attributeKey(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnitFinalOutAttrResult val;
      objectTranslator.Get(L, 1, out val);
      val.attributeKey = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateTPSLuaUnitFinalOutAttrResult(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_finalNumExceptOther(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnitFinalOutAttrResult val;
      objectTranslator.Get(L, 1, out val);
      val.finalNumExceptOther = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateTPSLuaUnitFinalOutAttrResult(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_otherModAdd(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnitFinalOutAttrResult val;
      objectTranslator.Get(L, 1, out val);
      val.otherModAdd = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateTPSLuaUnitFinalOutAttrResult(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_otherModMult(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnitFinalOutAttrResult val;
      objectTranslator.Get(L, 1, out val);
      val.otherModMult = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      objectTranslator.UpdateTPSLuaUnitFinalOutAttrResult(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
