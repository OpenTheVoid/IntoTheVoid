// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UIThreeDimensionalCharaWFDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UI.ThreeDimensional;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UIThreeDimensionalCharaWFDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (CharaWFData);
    Utils.BeginObjectRegister(type, L, translator, 1, 4, 8, 7);
    Utils.RegisterFunc(L, -4, "__eq", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap.__EqMeta));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "IsEmpty", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._m_IsEmpty));
    Utils.RegisterFunc(L, -3, "WrapAccessory", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._m_WrapAccessory));
    Utils.RegisterFunc(L, -2, "existAccessory", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._g_get_existAccessory));
    Utils.RegisterFunc(L, -2, "weaponShtID", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._g_get_weaponShtID));
    Utils.RegisterFunc(L, -2, "frameShtID", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._g_get_frameShtID));
    Utils.RegisterFunc(L, -2, "frameSeqID", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._g_get_frameSeqID));
    Utils.RegisterFunc(L, -2, "frameSuitShtID", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._g_get_frameSuitShtID));
    Utils.RegisterFunc(L, -2, "accessoryData", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._g_get_accessoryData));
    Utils.RegisterFunc(L, -2, "isSet2ExcelColor", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._g_get_isSet2ExcelColor));
    Utils.RegisterFunc(L, -2, "isSet2SuitConfig", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._g_get_isSet2SuitConfig));
    Utils.RegisterFunc(L, -1, "weaponShtID", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._s_set_weaponShtID));
    Utils.RegisterFunc(L, -1, "frameShtID", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._s_set_frameShtID));
    Utils.RegisterFunc(L, -1, "frameSeqID", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._s_set_frameSeqID));
    Utils.RegisterFunc(L, -1, "frameSuitShtID", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._s_set_frameSuitShtID));
    Utils.RegisterFunc(L, -1, "accessoryData", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._s_set_accessoryData));
    Utils.RegisterFunc(L, -1, "isSet2ExcelColor", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._s_set_isSet2ExcelColor));
    Utils.RegisterFunc(L, -1, "isSet2SuitConfig", new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap._s_set_isSet2SuitConfig));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UIThreeDimensionalCharaWFDataWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 8 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<CharaAccessoryData>(L, 6) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 7) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 8))
      {
        int frameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int frameSeq = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int weaponID = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int suitID = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        CharaAccessoryData val;
        objectTranslator.Get(L, 6, out val);
        bool useExcelColor = XLua.LuaDLL.Lua.lua_toboolean(L, 7);
        bool uesSuitConfig = XLua.LuaDLL.Lua.lua_toboolean(L, 8);
        CharaWFData o = new CharaWFData(frameID, frameSeq, weaponID, suitID, val, useExcelColor, uesSuitConfig);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 7 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<CharaAccessoryData>(L, 6) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        int frameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int frameSeq = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int weaponID = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int suitID = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        CharaAccessoryData val;
        objectTranslator.Get(L, 6, out val);
        bool useExcelColor = XLua.LuaDLL.Lua.lua_toboolean(L, 7);
        CharaWFData o = new CharaWFData(frameID, frameSeq, weaponID, suitID, val, useExcelColor);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<CharaAccessoryData>(L, 6))
      {
        int frameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int frameSeq = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int weaponID = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int suitID = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        CharaAccessoryData val;
        objectTranslator.Get(L, 6, out val);
        CharaWFData o = new CharaWFData(frameID, frameSeq, weaponID, suitID, val);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        objectTranslator.Push(L, (object) new CharaWFData());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UI.ThreeDimensional.CharaWFData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __EqMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<CharaWFData>(L, 1))
      {
        if (objectTranslator.Assignable<CharaWFData>(L, 2))
        {
          CharaWFData v1;
          objectTranslator.Get<CharaWFData>(L, 1, out v1);
          CharaWFData v2;
          objectTranslator.Get<CharaWFData>(L, 2, out v2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, v1 == v2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of == operator, need UI.ThreeDimensional.CharaWFData!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Equals(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaWFData v1;
      objectTranslator.Get<CharaWFData>(L, 1, out v1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<CharaWFData>(L, 2))
      {
        CharaWFData v2;
        objectTranslator.Get<CharaWFData>(L, 2, out v2);
        bool stackPos = v1.Equals(v2);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        objectTranslator.Update(L, 1, (object) v1);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<object>(L, 2))
        {
          object obj = objectTranslator.GetObject(L, 2, typeof (object));
          bool stackPos = v1.Equals(obj);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          objectTranslator.Update(L, 1, (object) v1);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UI.ThreeDimensional.CharaWFData.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaWFData v;
      objectTranslator.Get<CharaWFData>(L, 1, out v);
      int hashCode = v.GetHashCode();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hashCode);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsEmpty(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaWFData v;
      objectTranslator.Get<CharaWFData>(L, 1, out v);
      bool stackPos = v.IsEmpty();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WrapAccessory(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaWFData v;
      objectTranslator.Get<CharaWFData>(L, 1, out v);
      Transform roleObj = (Transform) objectTranslator.GetObject(L, 2, typeof (Transform));
      List<int> accessoryList = (List<int>) objectTranslator.GetObject(L, 3, typeof (List<int>));
      List<int> indexList = (List<int>) objectTranslator.GetObject(L, 4, typeof (List<int>));
      v.WrapAccessory(roleObj, ref accessoryList, ref indexList);
      objectTranslator.Push(L, (object) accessoryList);
      objectTranslator.Push(L, (object) indexList);
      objectTranslator.Update(L, 1, (object) v);
      return 2;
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
      CharaWFData v;
      ObjectTranslatorPool.Instance.Find(L).Get<CharaWFData>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushboolean(L, v.existAccessory);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_weaponShtID(IntPtr L)
  {
    try
    {
      CharaWFData v;
      ObjectTranslatorPool.Instance.Find(L).Get<CharaWFData>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.weaponShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_frameShtID(IntPtr L)
  {
    try
    {
      CharaWFData v;
      ObjectTranslatorPool.Instance.Find(L).Get<CharaWFData>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.frameShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_frameSeqID(IntPtr L)
  {
    try
    {
      CharaWFData v;
      ObjectTranslatorPool.Instance.Find(L).Get<CharaWFData>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.frameSeqID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_frameSuitShtID(IntPtr L)
  {
    try
    {
      CharaWFData v;
      ObjectTranslatorPool.Instance.Find(L).Get<CharaWFData>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.frameSuitShtID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_accessoryData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaWFData v;
      objectTranslator.Get<CharaWFData>(L, 1, out v);
      objectTranslator.PushUIThreeDimensionalCharaAccessoryData(L, v.accessoryData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isSet2ExcelColor(IntPtr L)
  {
    try
    {
      CharaWFData v;
      ObjectTranslatorPool.Instance.Find(L).Get<CharaWFData>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushboolean(L, v.isSet2ExcelColor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isSet2SuitConfig(IntPtr L)
  {
    try
    {
      CharaWFData v;
      ObjectTranslatorPool.Instance.Find(L).Get<CharaWFData>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushboolean(L, v.isSet2SuitConfig);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_weaponShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaWFData v;
      objectTranslator.Get<CharaWFData>(L, 1, out v);
      v.weaponShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_frameShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaWFData v;
      objectTranslator.Get<CharaWFData>(L, 1, out v);
      v.frameShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_frameSeqID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaWFData v;
      objectTranslator.Get<CharaWFData>(L, 1, out v);
      v.frameSeqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_frameSuitShtID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaWFData v;
      objectTranslator.Get<CharaWFData>(L, 1, out v);
      v.frameSuitShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_accessoryData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaWFData v;
      objectTranslator.Get<CharaWFData>(L, 1, out v);
      CharaAccessoryData val;
      objectTranslator.Get(L, 2, out val);
      v.accessoryData = val;
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isSet2ExcelColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaWFData v;
      objectTranslator.Get<CharaWFData>(L, 1, out v);
      v.isSet2ExcelColor = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isSet2SuitConfig(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharaWFData v;
      objectTranslator.Get<CharaWFData>(L, 1, out v);
      v.isSet2SuitConfig = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
