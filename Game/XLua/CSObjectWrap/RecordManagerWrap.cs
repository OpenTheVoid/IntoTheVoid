// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.RecordManagerWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class RecordManagerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (RecordManager);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(RecordManagerWrap.__CreateInstance), 18, 0, 0);
    Utils.RegisterFunc(L, -4, "GetData", new lua_CSFunction(RecordManagerWrap._m_GetData_xlua_st_));
    Utils.RegisterFunc(L, -4, "SaveData", new lua_CSFunction(RecordManagerWrap._m_SaveData_xlua_st_));
    Utils.RegisterFunc(L, -4, "CleanRecord", new lua_CSFunction(RecordManagerWrap._m_CleanRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "CleanAllRecord", new lua_CSFunction(RecordManagerWrap._m_CleanAllRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "CleanCache", new lua_CSFunction(RecordManagerWrap._m_CleanCache_xlua_st_));
    Utils.RegisterFunc(L, -4, "SaveRecord", new lua_CSFunction(RecordManagerWrap._m_SaveRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaCallSaveRecord", new lua_CSFunction(RecordManagerWrap._m_LuaCallSaveRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetIntRecord", new lua_CSFunction(RecordManagerWrap._m_GetIntRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetStringRecord", new lua_CSFunction(RecordManagerWrap._m_GetStringRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetBoolRecord", new lua_CSFunction(RecordManagerWrap._m_GetBoolRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetFloatRecord", new lua_CSFunction(RecordManagerWrap._m_GetFloatRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetVector2Record", new lua_CSFunction(RecordManagerWrap._m_GetVector2Record_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetVector3Record", new lua_CSFunction(RecordManagerWrap._m_GetVector3Record_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetColorRecord", new lua_CSFunction(RecordManagerWrap._m_GetColorRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaCallGetTRecord", new lua_CSFunction(RecordManagerWrap._m_LuaCallGetTRecord_xlua_st_));
    Utils.RegisterObject(L, translator, -4, "c_directoryName", (object) "Record");
    Utils.RegisterObject(L, translator, -4, "c_expandName", (object) "json");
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
        RecordManager o = new RecordManager();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to RecordManager constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetData_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RecordTable data = RecordManager.GetData(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      RecordTable o = data;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SaveData_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string RecordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      IntPtr L1 = L;
      System.Type type = typeof (RecordTable);
      RecordTable data = (RecordTable) objectTranslator.GetObject(L1, 2, type);
      RecordManager.SaveData(RecordName, data);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CleanRecord_xlua_st_(IntPtr L)
  {
    try
    {
      RecordManager.CleanRecord(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CleanAllRecord_xlua_st_(IntPtr L)
  {
    try
    {
      RecordManager.CleanAllRecord();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CleanCache_xlua_st_(IntPtr L)
  {
    try
    {
      RecordManager.CleanCache();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SaveRecord_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string RecordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        string key = str;
        int num3 = num2;
        RecordManager.SaveRecord(RecordName, key, num3);
        return 0;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string RecordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        string key = str;
        int num4 = flag ? 1 : 0;
        RecordManager.SaveRecord(RecordName, key, num4 != 0);
        return 0;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string RecordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        string key = str;
        double num6 = (double) num5;
        RecordManager.SaveRecord(RecordName, key, (float) num6);
        return 0;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
      {
        string RecordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        string str1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string str2 = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        string key = str1;
        string str3 = str2;
        RecordManager.SaveRecord(RecordName, key, str3);
        return 0;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector2>(L, 3))
      {
        string RecordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        string key = str;
        Vector2 vector2 = val;
        RecordManager.SaveRecord(RecordName, key, vector2);
        return 0;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 3))
      {
        string RecordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        string key = str;
        Vector3 vector3 = val;
        RecordManager.SaveRecord(RecordName, key, vector3);
        return 0;
      }
      if (num1 == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_20;
        }
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_20;
        }
        if (objectTranslator.Assignable<Color>(L, 3))
        {
          string RecordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
          string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          Color val;
          objectTranslator.Get(L, 3, out val);
          string key = str;
          Color color = val;
          RecordManager.SaveRecord(RecordName, key, color);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_20:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to RecordManager.SaveRecord!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaCallSaveRecord_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string RecordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      IntPtr L1 = L;
      System.Type type = typeof (object);
      object obj = objectTranslator.GetObject(L1, 3, type);
      RecordManager.LuaCallSaveRecord(RecordName, key, obj);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIntRecord_xlua_st_(IntPtr L)
  {
    try
    {
      string RecordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      int num = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      string key = str;
      int defaultValue = num;
      int intRecord = RecordManager.GetIntRecord(RecordName, key, defaultValue);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, intRecord);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetStringRecord_xlua_st_(IntPtr L)
  {
    try
    {
      string RecordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      string str1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      string str2 = XLua.LuaDLL.Lua.lua_tostring(L, 3);
      string key = str1;
      string defaultValue = str2;
      string stringRecord = RecordManager.GetStringRecord(RecordName, key, defaultValue);
      XLua.LuaDLL.Lua.lua_pushstring(L, stringRecord);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBoolRecord_xlua_st_(IntPtr L)
  {
    try
    {
      string RecordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
      string key = str;
      int num = flag ? 1 : 0;
      bool boolRecord = RecordManager.GetBoolRecord(RecordName, key, num != 0);
      XLua.LuaDLL.Lua.lua_pushboolean(L, boolRecord);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetFloatRecord_xlua_st_(IntPtr L)
  {
    try
    {
      string RecordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      string key = str;
      double defaultValue = (double) num;
      float floatRecord = RecordManager.GetFloatRecord(RecordName, key, (float) defaultValue);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) floatRecord);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetVector2Record_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string RecordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      Vector2 val;
      objectTranslator.Get(L, 3, out val);
      Vector2 vector2Record = RecordManager.GetVector2Record(RecordName, key, val);
      objectTranslator.PushUnityEngineVector2(L, vector2Record);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetVector3Record_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string RecordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      Vector3 val;
      objectTranslator.Get(L, 3, out val);
      Vector3 vector3Record = RecordManager.GetVector3Record(RecordName, key, val);
      objectTranslator.PushUnityEngineVector3(L, vector3Record);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetColorRecord_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string RecordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      string key = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      Color val;
      objectTranslator.Get(L, 3, out val);
      Color colorRecord = RecordManager.GetColorRecord(RecordName, key, val);
      objectTranslator.PushUnityEngineColor(L, colorRecord);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaCallGetTRecord_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      object trecord = RecordManager.LuaCallGetTRecord(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.lua_tostring(L, 2), objectTranslator.GetObject(L, 3, typeof (object)));
      objectTranslator.PushAny(L, trecord);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
