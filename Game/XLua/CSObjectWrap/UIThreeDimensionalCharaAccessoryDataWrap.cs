// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UIThreeDimensionalCharaAccessoryDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UI.ThreeDimensional;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UIThreeDimensionalCharaAccessoryDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (CharaAccessoryData);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 18, 16 /*0x10*/);
    Utils.RegisterFunc(L, -3, "IsEmpty", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._m_IsEmpty));
    Utils.RegisterFunc(L, -2, "existAccessory", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_existAccessory));
    Utils.RegisterFunc(L, -2, "existCommonAccessory", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_existCommonAccessory));
    Utils.RegisterFunc(L, -2, "accessory1ShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_accessory1ShtID));
    Utils.RegisterFunc(L, -2, "accessory2ShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_accessory2ShtID));
    Utils.RegisterFunc(L, -2, "accessory3ShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_accessory3ShtID));
    Utils.RegisterFunc(L, -2, "accessory4ShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_accessory4ShtID));
    Utils.RegisterFunc(L, -2, "accessory5ShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_accessory5ShtID));
    Utils.RegisterFunc(L, -2, "accessory6ShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_accessory6ShtID));
    Utils.RegisterFunc(L, -2, "accessory7ShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_accessory7ShtID));
    Utils.RegisterFunc(L, -2, "accessory8ShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_accessory8ShtID));
    Utils.RegisterFunc(L, -2, "helmetShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_helmetShtID));
    Utils.RegisterFunc(L, -2, "tailShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_tailShtID));
    Utils.RegisterFunc(L, -2, "cloakShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_cloakShtID));
    Utils.RegisterFunc(L, -2, "circletShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_circletShtID));
    Utils.RegisterFunc(L, -2, "afterimageShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_afterimageShtID));
    Utils.RegisterFunc(L, -2, "suspensionShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_suspensionShtID));
    Utils.RegisterFunc(L, -2, "phantomShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_phantomShtID));
    Utils.RegisterFunc(L, -2, "wingShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._g_get_wingShtID));
    Utils.RegisterFunc(L, -1, "accessory1ShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._s_set_accessory1ShtID));
    Utils.RegisterFunc(L, -1, "accessory2ShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._s_set_accessory2ShtID));
    Utils.RegisterFunc(L, -1, "accessory3ShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._s_set_accessory3ShtID));
    Utils.RegisterFunc(L, -1, "accessory4ShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._s_set_accessory4ShtID));
    Utils.RegisterFunc(L, -1, "accessory5ShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._s_set_accessory5ShtID));
    Utils.RegisterFunc(L, -1, "accessory6ShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._s_set_accessory6ShtID));
    Utils.RegisterFunc(L, -1, "accessory7ShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._s_set_accessory7ShtID));
    Utils.RegisterFunc(L, -1, "accessory8ShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._s_set_accessory8ShtID));
    Utils.RegisterFunc(L, -1, "helmetShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._s_set_helmetShtID));
    Utils.RegisterFunc(L, -1, "tailShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._s_set_tailShtID));
    Utils.RegisterFunc(L, -1, "cloakShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._s_set_cloakShtID));
    Utils.RegisterFunc(L, -1, "circletShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._s_set_circletShtID));
    Utils.RegisterFunc(L, -1, "afterimageShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._s_set_afterimageShtID));
    Utils.RegisterFunc(L, -1, "suspensionShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._s_set_suspensionShtID));
    Utils.RegisterFunc(L, -1, "phantomShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._s_set_phantomShtID));
    Utils.RegisterFunc(L, -1, "wingShtID", new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap._s_set_wingShtID));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UIThreeDimensionalCharaAccessoryDataWrap.__CreateInstance), 1, 0, 0);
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
        objectTranslator.PushUIThreeDimensionalCharaAccessoryData(L, new CharaAccessoryData());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UI.ThreeDimensional.CharaAccessoryData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsEmpty(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      bool stackPos = val.IsEmpty();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_existAccessory(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushboolean(L, val.existAccessory);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_existCommonAccessory(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushboolean(L, val.existCommonAccessory);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_accessory1ShtID(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.accessory1ShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_accessory2ShtID(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.accessory2ShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_accessory3ShtID(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.accessory3ShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_accessory4ShtID(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.accessory4ShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_accessory5ShtID(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.accessory5ShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_accessory6ShtID(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.accessory6ShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_accessory7ShtID(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.accessory7ShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_accessory8ShtID(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.accessory8ShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_helmetShtID(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.helmetShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_tailShtID(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.tailShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_cloakShtID(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.cloakShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_circletShtID(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.circletShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_afterimageShtID(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.afterimageShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_suspensionShtID(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.suspensionShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_phantomShtID(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.phantomShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_wingShtID(IntPtr L)
  {
    try
    {
      CharaAccessoryData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.wingShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_accessory1ShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      val.accessory1ShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_accessory2ShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      val.accessory2ShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_accessory3ShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      val.accessory3ShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_accessory4ShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      val.accessory4ShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_accessory5ShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      val.accessory5ShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_accessory6ShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      val.accessory6ShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_accessory7ShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      val.accessory7ShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_accessory8ShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      val.accessory8ShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_helmetShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      val.helmetShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_tailShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      val.tailShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_cloakShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      val.cloakShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_circletShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      val.circletShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_afterimageShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      val.afterimageShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_suspensionShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      val.suspensionShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_phantomShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      val.phantomShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_wingShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaAccessoryData val;
      objectTranslator.Get(L, 1, out val);
      val.wingShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateUIThreeDimensionalCharaAccessoryData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
