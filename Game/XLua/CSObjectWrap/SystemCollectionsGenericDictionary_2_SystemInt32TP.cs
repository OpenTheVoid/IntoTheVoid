// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (Dictionary<int, UnitFinalOutAttrResult>);
    Utils.BeginObjectRegister(type, L, translator, 0, 11, 4, 0);
    Utils.RegisterFunc(L, -3, "Add", new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap._m_Add));
    Utils.RegisterFunc(L, -3, "Clear", new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap._m_Clear));
    Utils.RegisterFunc(L, -3, "ContainsKey", new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap._m_ContainsKey));
    Utils.RegisterFunc(L, -3, "ContainsValue", new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap._m_ContainsValue));
    Utils.RegisterFunc(L, -3, "GetEnumerator", new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap._m_GetEnumerator));
    Utils.RegisterFunc(L, -3, "GetObjectData", new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap._m_GetObjectData));
    Utils.RegisterFunc(L, -3, "OnDeserialization", new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap._m_OnDeserialization));
    Utils.RegisterFunc(L, -3, "Remove", new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap._m_Remove));
    Utils.RegisterFunc(L, -3, "TryGetValue", new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap._m_TryGetValue));
    Utils.RegisterFunc(L, -3, "EnsureCapacity", new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap._m_EnsureCapacity));
    Utils.RegisterFunc(L, -3, "TrimExcess", new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap._m_TrimExcess));
    Utils.RegisterFunc(L, -2, "Comparer", new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap._g_get_Comparer));
    Utils.RegisterFunc(L, -2, "Count", new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap._g_get_Count));
    Utils.RegisterFunc(L, -2, "Keys", new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap._g_get_Keys));
    Utils.RegisterFunc(L, -2, "Values", new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap._g_get_Values));
    Utils.EndObjectRegister(type, L, translator, new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap.__CSIndexer), new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap.__NewIndexer), (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(SystemCollectionsGenericDictionary_2_SystemInt32TPSLuaUnitFinalOutAttrResult_Wrap.__CreateInstance), 1, 0, 0);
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
        Dictionary<int, UnitFinalOutAttrResult> o = new Dictionary<int, UnitFinalOutAttrResult>();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        Dictionary<int, UnitFinalOutAttrResult> o = new Dictionary<int, UnitFinalOutAttrResult>(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2 && objectTranslator.Assignable<IEqualityComparer<int>>(L, 2))
      {
        Dictionary<int, UnitFinalOutAttrResult> o = new Dictionary<int, UnitFinalOutAttrResult>((IEqualityComparer<int>) objectTranslator.GetObject(L, 2, typeof (IEqualityComparer<int>)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<IEqualityComparer<int>>(L, 3))
          {
            Dictionary<int, UnitFinalOutAttrResult> o = new Dictionary<int, UnitFinalOutAttrResult>(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), (IEqualityComparer<int>) objectTranslator.GetObject(L, 3, typeof (IEqualityComparer<int>)));
            objectTranslator.Push(L, (object) o);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.Dictionary<int, TPS.Lua.UnitFinalOutAttrResult> constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int __CSIndexer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Dictionary<int, UnitFinalOutAttrResult>>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          Dictionary<int, UnitFinalOutAttrResult> csObj = (Dictionary<int, UnitFinalOutAttrResult>) objectTranslator.FastGetCSObj(L, 1);
          int key = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, true);
          objectTranslator.PushTPSLuaUnitFinalOutAttrResult(L, csObj[key]);
          return 2;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.lua_pushboolean(L, false);
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int __NewIndexer(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    try
    {
      if (objectTranslator.Assignable<Dictionary<int, UnitFinalOutAttrResult>>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<UnitFinalOutAttrResult>(L, 3))
          {
            Dictionary<int, UnitFinalOutAttrResult> csObj = (Dictionary<int, UnitFinalOutAttrResult>) objectTranslator.FastGetCSObj(L, 1);
            int num = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
            UnitFinalOutAttrResult val;
            objectTranslator.Get(L, 3, out val);
            int key = num;
            UnitFinalOutAttrResult finalOutAttrResult = val;
            csObj[key] = finalOutAttrResult;
            XLua.LuaDLL.Lua.lua_pushboolean(L, true);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.lua_pushboolean(L, false);
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Add(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, UnitFinalOutAttrResult> csObj = (Dictionary<int, UnitFinalOutAttrResult>) objectTranslator.FastGetCSObj(L, 1);
      int key = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      UnitFinalOutAttrResult val;
      objectTranslator.Get(L, 3, out val);
      csObj.Add(key, val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clear(IntPtr L)
  {
    try
    {
      ((Dictionary<int, UnitFinalOutAttrResult>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ContainsKey(IntPtr L)
  {
    try
    {
      bool stackPos = ((Dictionary<int, UnitFinalOutAttrResult>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ContainsKey(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ContainsValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, UnitFinalOutAttrResult> csObj = (Dictionary<int, UnitFinalOutAttrResult>) objectTranslator.FastGetCSObj(L, 1);
      UnitFinalOutAttrResult val;
      objectTranslator.Get(L, 2, out val);
      bool stackPos = csObj.ContainsValue(val);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetEnumerator(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, UnitFinalOutAttrResult>.Enumerator enumerator = ((Dictionary<int, UnitFinalOutAttrResult>) objectTranslator.FastGetCSObj(L, 1)).GetEnumerator();
      objectTranslator.Push(L, (object) enumerator);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetObjectData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, UnitFinalOutAttrResult> csObj = (Dictionary<int, UnitFinalOutAttrResult>) objectTranslator.FastGetCSObj(L, 1);
      SerializationInfo info = (SerializationInfo) objectTranslator.GetObject(L, 2, typeof (SerializationInfo));
      StreamingContext v;
      objectTranslator.Get<StreamingContext>(L, 3, out v);
      csObj.GetObjectData(info, v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnDeserialization(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Dictionary<int, UnitFinalOutAttrResult>) objectTranslator.FastGetCSObj(L, 1)).OnDeserialization(objectTranslator.GetObject(L, 2, typeof (object)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Remove(IntPtr L)
  {
    try
    {
      bool stackPos = ((Dictionary<int, UnitFinalOutAttrResult>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Remove(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TryGetValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnitFinalOutAttrResult val;
      bool stackPos = ((Dictionary<int, UnitFinalOutAttrResult>) objectTranslator.FastGetCSObj(L, 1)).TryGetValue(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), out val);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      objectTranslator.PushTPSLuaUnitFinalOutAttrResult(L, val);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnsureCapacity(IntPtr L)
  {
    try
    {
      int num = ((Dictionary<int, UnitFinalOutAttrResult>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnsureCapacity(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TrimExcess(IntPtr L)
  {
    try
    {
      Dictionary<int, UnitFinalOutAttrResult> csObj = (Dictionary<int, UnitFinalOutAttrResult>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          csObj.TrimExcess();
          return 0;
        case 2:
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            int num = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
            csObj.TrimExcess(num);
            return 0;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.Dictionary<int, TPS.Lua.UnitFinalOutAttrResult>.TrimExcess!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Comparer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, UnitFinalOutAttrResult> csObj = (Dictionary<int, UnitFinalOutAttrResult>) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushAny(L, (object) csObj.Comparer);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Count(IntPtr L)
  {
    try
    {
      Dictionary<int, UnitFinalOutAttrResult> csObj = (Dictionary<int, UnitFinalOutAttrResult>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Count);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Keys(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, UnitFinalOutAttrResult> csObj = (Dictionary<int, UnitFinalOutAttrResult>) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Keys);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Values(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, UnitFinalOutAttrResult> csObj = (Dictionary<int, UnitFinalOutAttrResult>) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Values);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
