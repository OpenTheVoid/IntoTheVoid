// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.RecordTableWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class RecordTableWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (RecordTable);
    Utils.BeginObjectRegister(type, L, translator, 0, 3, 0, 0);
    Utils.RegisterFunc(L, -3, "GetRecord", new lua_CSFunction(RecordTableWrap._m_GetRecord));
    Utils.RegisterFunc(L, -3, "SetRecord", new lua_CSFunction(RecordTableWrap._m_SetRecord));
    Utils.RegisterFunc(L, -3, "SetEnumRecord", new lua_CSFunction(RecordTableWrap._m_SetEnumRecord));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(RecordTableWrap.__CreateInstance), 3, 0, 0);
    Utils.RegisterFunc(L, -4, "Analysis", new lua_CSFunction(RecordTableWrap._m_Analysis_xlua_st_));
    Utils.RegisterFunc(L, -4, "Serialize", new lua_CSFunction(RecordTableWrap._m_Serialize_xlua_st_));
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
        RecordTable o = new RecordTable();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to RecordTable constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Analysis_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RecordTable recordTable = RecordTable.Analysis(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      RecordTable o = recordTable;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Serialize_xlua_st_(IntPtr L)
  {
    try
    {
      string str = RecordTable.Serialize((RecordTable) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (RecordTable)));
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRecord(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RecordTable csObj = (RecordTable) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        SingleField record = csObj.GetRecord(key);
        objectTranslator.Push(L, (object) record);
        return 1;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool defaultValue = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        bool record = csObj.GetRecord(key, defaultValue);
        XLua.LuaDLL.Lua.lua_pushboolean(L, record);
        return 1;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        int defaultValue = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int record = csObj.GetRecord(key, defaultValue);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, record);
        return 1;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float defaultValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float record = csObj.GetRecord(key, defaultValue);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) record);
        return 1;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string defaultValue = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        string record = csObj.GetRecord(key, defaultValue);
        XLua.LuaDLL.Lua.lua_pushstring(L, record);
        return 1;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector2>(L, 3))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        Vector2 record = csObj.GetRecord(key, val);
        objectTranslator.PushUnityEngineVector2(L, record);
        return 1;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 3))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        Vector3 record = csObj.GetRecord(key, val);
        objectTranslator.PushUnityEngineVector3(L, record);
        return 1;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Color>(L, 3))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Color val;
        objectTranslator.Get(L, 3, out val);
        Color record = csObj.GetRecord(key, val);
        objectTranslator.PushUnityEngineColor(L, record);
        return 1;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Dictionary<int, string>>(L, 3))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Dictionary<int, string> defaultValue = (Dictionary<int, string>) objectTranslator.GetObject(L, 3, typeof (Dictionary<int, string>));
        Dictionary<int, string> record = csObj.GetRecord(key, defaultValue);
        objectTranslator.Push(L, (object) record);
        return 1;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_24;
        }
        if (objectTranslator.Assignable<Dictionary<int, int>>(L, 3))
        {
          string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          Dictionary<int, int> defaultValue = (Dictionary<int, int>) objectTranslator.GetObject(L, 3, typeof (Dictionary<int, int>));
          Dictionary<int, int> record = csObj.GetRecord(key, defaultValue);
          objectTranslator.Push(L, (object) record);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_24:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to RecordTable.GetRecord!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRecord(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RecordTable csObj = (RecordTable) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        csObj.SetRecord(key, num2);
        return 0;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        csObj.SetRecord(key, flag);
        return 0;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        csObj.SetRecord(key, num3);
        return 0;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        csObj.SetRecord(key, str);
        return 0;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector2>(L, 3))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        csObj.SetRecord(key, val);
        return 0;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 3))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        csObj.SetRecord(key, val);
        return 0;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Color>(L, 3))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Color val;
        objectTranslator.Get(L, 3, out val);
        csObj.SetRecord(key, val);
        return 0;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Dictionary<int, int>>(L, 3))
      {
        string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Dictionary<int, int> dictionary = (Dictionary<int, int>) objectTranslator.GetObject(L, 3, typeof (Dictionary<int, int>));
        csObj.SetRecord(key, dictionary);
        return 0;
      }
      if (num1 == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_22;
        }
        if (objectTranslator.Assignable<Dictionary<int, string>>(L, 3))
        {
          string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          Dictionary<int, string> dictionary = (Dictionary<int, string>) objectTranslator.GetObject(L, 3, typeof (Dictionary<int, string>));
          csObj.SetRecord(key, dictionary);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_22:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to RecordTable.SetRecord!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetEnumRecord(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((RecordTable) objectTranslator.FastGetCSObj(L, 1)).SetEnumRecord(XLua.LuaDLL.Lua.lua_tostring(L, 2), (Enum) objectTranslator.GetObject(L, 3, typeof (Enum)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
