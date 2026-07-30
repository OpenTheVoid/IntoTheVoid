// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineObjectWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineObjectWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (UnityEngine.Object);
    Utils.BeginObjectRegister(type, L, translator, 1, 5, 2, 2);
    Utils.RegisterFunc(L, -4, "__eq", new lua_CSFunction(UnityEngineObjectWrap.__EqMeta));
    Utils.RegisterFunc(L, -3, "GetInstanceID", new lua_CSFunction(UnityEngineObjectWrap._m_GetInstanceID));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(UnityEngineObjectWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(UnityEngineObjectWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(UnityEngineObjectWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "IsNull", new lua_CSFunction(UnityEngineObjectWrap._m_IsNull));
    Utils.RegisterFunc(L, -2, "name", new lua_CSFunction(UnityEngineObjectWrap._g_get_name));
    Utils.RegisterFunc(L, -2, "hideFlags", new lua_CSFunction(UnityEngineObjectWrap._g_get_hideFlags));
    Utils.RegisterFunc(L, -1, "name", new lua_CSFunction(UnityEngineObjectWrap._s_set_name));
    Utils.RegisterFunc(L, -1, "hideFlags", new lua_CSFunction(UnityEngineObjectWrap._s_set_hideFlags));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineObjectWrap.__CreateInstance), 10, 0, 0);
    Utils.RegisterFunc(L, -4, "Instantiate", new lua_CSFunction(UnityEngineObjectWrap._m_Instantiate_xlua_st_));
    Utils.RegisterFunc(L, -4, "Destroy", new lua_CSFunction(UnityEngineObjectWrap._m_Destroy_xlua_st_));
    Utils.RegisterFunc(L, -4, "DestroyImmediate", new lua_CSFunction(UnityEngineObjectWrap._m_DestroyImmediate_xlua_st_));
    Utils.RegisterFunc(L, -4, "FindObjectsOfType", new lua_CSFunction(UnityEngineObjectWrap._m_FindObjectsOfType_xlua_st_));
    Utils.RegisterFunc(L, -4, "FindObjectsByType", new lua_CSFunction(UnityEngineObjectWrap._m_FindObjectsByType_xlua_st_));
    Utils.RegisterFunc(L, -4, "DontDestroyOnLoad", new lua_CSFunction(UnityEngineObjectWrap._m_DontDestroyOnLoad_xlua_st_));
    Utils.RegisterFunc(L, -4, "FindObjectOfType", new lua_CSFunction(UnityEngineObjectWrap._m_FindObjectOfType_xlua_st_));
    Utils.RegisterFunc(L, -4, "FindFirstObjectByType", new lua_CSFunction(UnityEngineObjectWrap._m_FindFirstObjectByType_xlua_st_));
    Utils.RegisterFunc(L, -4, "FindAnyObjectByType", new lua_CSFunction(UnityEngineObjectWrap._m_FindAnyObjectByType_xlua_st_));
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
        UnityEngine.Object o = new UnityEngine.Object();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Object constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __EqMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<UnityEngine.Object>(L, 1))
      {
        if (objectTranslator.Assignable<UnityEngine.Object>(L, 2))
        {
          UnityEngine.Object object1 = (UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object));
          UnityEngine.Object object2 = (UnityEngine.Object) objectTranslator.GetObject(L, 2, typeof (UnityEngine.Object));
          XLua.LuaDLL.Lua.lua_pushboolean(L, object1 == object2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of == operator, need UnityEngine.Object!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetInstanceID(IntPtr L)
  {
    try
    {
      int instanceId = ((UnityEngine.Object) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetInstanceID();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, instanceId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((UnityEngine.Object) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hashCode);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Equals(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool stackPos = ((UnityEngine.Object) objectTranslator.FastGetCSObj(L, 1)).Equals(objectTranslator.GetObject(L, 2, typeof (object)));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Instantiate_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && objectTranslator.Assignable<UnityEngine.Object>(L, 1))
      {
        UnityEngine.Object o = UnityEngine.Object.Instantiate((UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 1 && objectTranslator.Assignable<UnityEngine.Object>(L, 1))
      {
        UnityEngine.Object o = UnityEngine.Object.Instantiate((UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Transform>(L, 2))
      {
        UnityEngine.Object o = UnityEngine.Object.Instantiate((UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object)), (Transform) objectTranslator.GetObject(L, 2, typeof (Transform)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Transform>(L, 2))
      {
        UnityEngine.Object o = UnityEngine.Object.Instantiate((UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object)), (Transform) objectTranslator.GetObject(L, 2, typeof (Transform)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Transform>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        UnityEngine.Object original = (UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object));
        Transform transform = (Transform) objectTranslator.GetObject(L, 2, typeof (Transform));
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        Transform parent = transform;
        int num2 = flag ? 1 : 0;
        UnityEngine.Object o = UnityEngine.Object.Instantiate(original, parent, num2 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Transform>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        UnityEngine.Object original = (UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object));
        Transform transform = (Transform) objectTranslator.GetObject(L, 2, typeof (Transform));
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        Transform parent = transform;
        int num3 = flag ? 1 : 0;
        UnityEngine.Object o = UnityEngine.Object.Instantiate(original, parent, num3 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3))
      {
        UnityEngine.Object original = (UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object));
        Vector3 val1;
        objectTranslator.Get(L, 2, out val1);
        Quaternion val2;
        objectTranslator.Get(L, 3, out val2);
        Vector3 position = val1;
        Quaternion rotation = val2;
        UnityEngine.Object o = UnityEngine.Object.Instantiate(original, position, rotation);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3))
      {
        UnityEngine.Object original = (UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object));
        Vector3 val3;
        objectTranslator.Get(L, 2, out val3);
        Quaternion val4;
        objectTranslator.Get(L, 3, out val4);
        Vector3 position = val3;
        Quaternion rotation = val4;
        UnityEngine.Object o = UnityEngine.Object.Instantiate(original, position, rotation);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3) && objectTranslator.Assignable<Transform>(L, 4))
      {
        UnityEngine.Object original = (UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object));
        Vector3 val5;
        objectTranslator.Get(L, 2, out val5);
        Quaternion val6;
        objectTranslator.Get(L, 3, out val6);
        Transform transform = (Transform) objectTranslator.GetObject(L, 4, typeof (Transform));
        Vector3 position = val5;
        Quaternion rotation = val6;
        Transform parent = transform;
        UnityEngine.Object o = UnityEngine.Object.Instantiate(original, position, rotation, parent);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4)
      {
        if (objectTranslator.Assignable<UnityEngine.Object>(L, 1))
        {
          if (objectTranslator.Assignable<Vector3>(L, 2))
          {
            if (objectTranslator.Assignable<Quaternion>(L, 3))
            {
              if (objectTranslator.Assignable<Transform>(L, 4))
              {
                UnityEngine.Object original = (UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object));
                Vector3 val7;
                objectTranslator.Get(L, 2, out val7);
                Quaternion val8;
                objectTranslator.Get(L, 3, out val8);
                Transform transform = (Transform) objectTranslator.GetObject(L, 4, typeof (Transform));
                Vector3 position = val7;
                Quaternion rotation = val8;
                Transform parent = transform;
                UnityEngine.Object o = UnityEngine.Object.Instantiate(original, position, rotation, parent);
                objectTranslator.Push(L, (object) o);
                return 1;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.Instantiate!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Destroy_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<UnityEngine.Object>(L, 1))
      {
        UnityEngine.Object.Destroy((UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object)));
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<UnityEngine.Object>(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            UnityEngine.Object.Destroy((UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object)), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.Destroy!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DestroyImmediate_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<UnityEngine.Object>(L, 1))
      {
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object)));
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<UnityEngine.Object>(L, 1))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            UnityEngine.Object.DestroyImmediate((UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object)), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.DestroyImmediate!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindObjectsOfType_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<System.Type>(L, 1))
      {
        UnityEngine.Object[] objectsOfType = UnityEngine.Object.FindObjectsOfType((System.Type) objectTranslator.GetObject(L, 1, typeof (System.Type)));
        objectTranslator.Push(L, (object) objectsOfType);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<System.Type>(L, 1))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            UnityEngine.Object[] objectsOfType = UnityEngine.Object.FindObjectsOfType((System.Type) objectTranslator.GetObject(L, 1, typeof (System.Type)), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
            objectTranslator.Push(L, (object) objectsOfType);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.FindObjectsOfType!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindObjectsByType_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && objectTranslator.Assignable<System.Type>(L, 1) && objectTranslator.Assignable<FindObjectsSortMode>(L, 2))
      {
        System.Type type = (System.Type) objectTranslator.GetObject(L, 1, typeof (System.Type));
        FindObjectsSortMode v;
        objectTranslator.Get<FindObjectsSortMode>(L, 2, out v);
        int sortMode = (int) v;
        UnityEngine.Object[] objectsByType = UnityEngine.Object.FindObjectsByType(type, (FindObjectsSortMode) sortMode);
        objectTranslator.Push(L, (object) objectsByType);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<System.Type>(L, 1))
        {
          if (objectTranslator.Assignable<FindObjectsInactive>(L, 2))
          {
            if (objectTranslator.Assignable<FindObjectsSortMode>(L, 3))
            {
              System.Type type = (System.Type) objectTranslator.GetObject(L, 1, typeof (System.Type));
              FindObjectsInactive v1;
              objectTranslator.Get<FindObjectsInactive>(L, 2, out v1);
              FindObjectsSortMode v2;
              objectTranslator.Get<FindObjectsSortMode>(L, 3, out v2);
              int num2 = (int) v1;
              int sortMode = (int) v2;
              UnityEngine.Object[] objectsByType = UnityEngine.Object.FindObjectsByType(type, (FindObjectsInactive) num2, (FindObjectsSortMode) sortMode);
              objectTranslator.Push(L, (object) objectsByType);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.FindObjectsByType!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DontDestroyOnLoad_xlua_st_(IntPtr L)
  {
    try
    {
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (UnityEngine.Object)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindObjectOfType_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<System.Type>(L, 1))
      {
        UnityEngine.Object objectOfType = UnityEngine.Object.FindObjectOfType((System.Type) objectTranslator.GetObject(L, 1, typeof (System.Type)));
        objectTranslator.Push(L, (object) objectOfType);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<System.Type>(L, 1))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            UnityEngine.Object objectOfType = UnityEngine.Object.FindObjectOfType((System.Type) objectTranslator.GetObject(L, 1, typeof (System.Type)), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
            objectTranslator.Push(L, (object) objectOfType);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.FindObjectOfType!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindFirstObjectByType_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && objectTranslator.Assignable<System.Type>(L, 1))
      {
        UnityEngine.Object firstObjectByType = UnityEngine.Object.FindFirstObjectByType((System.Type) objectTranslator.GetObject(L, 1, typeof (System.Type)));
        objectTranslator.Push(L, (object) firstObjectByType);
        return 1;
      }
      if (num1 == 2)
      {
        if (objectTranslator.Assignable<System.Type>(L, 1))
        {
          if (objectTranslator.Assignable<FindObjectsInactive>(L, 2))
          {
            System.Type type = (System.Type) objectTranslator.GetObject(L, 1, typeof (System.Type));
            FindObjectsInactive v;
            objectTranslator.Get<FindObjectsInactive>(L, 2, out v);
            int num2 = (int) v;
            UnityEngine.Object firstObjectByType = UnityEngine.Object.FindFirstObjectByType(type, (FindObjectsInactive) num2);
            objectTranslator.Push(L, (object) firstObjectByType);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.FindFirstObjectByType!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindAnyObjectByType_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && objectTranslator.Assignable<System.Type>(L, 1))
      {
        UnityEngine.Object anyObjectByType = UnityEngine.Object.FindAnyObjectByType((System.Type) objectTranslator.GetObject(L, 1, typeof (System.Type)));
        objectTranslator.Push(L, (object) anyObjectByType);
        return 1;
      }
      if (num1 == 2)
      {
        if (objectTranslator.Assignable<System.Type>(L, 1))
        {
          if (objectTranslator.Assignable<FindObjectsInactive>(L, 2))
          {
            System.Type type = (System.Type) objectTranslator.GetObject(L, 1, typeof (System.Type));
            FindObjectsInactive v;
            objectTranslator.Get<FindObjectsInactive>(L, 2, out v);
            int num2 = (int) v;
            UnityEngine.Object anyObjectByType = UnityEngine.Object.FindAnyObjectByType(type, (FindObjectsInactive) num2);
            objectTranslator.Push(L, (object) anyObjectByType);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.FindAnyObjectByType!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToString(IntPtr L)
  {
    try
    {
      string str = ((UnityEngine.Object) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsNull(IntPtr L)
  {
    try
    {
      bool stackPos = ((UnityEngine.Object) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsNull();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_name(IntPtr L)
  {
    try
    {
      UnityEngine.Object csObj = (UnityEngine.Object) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hideFlags(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnityEngine.Object csObj = (UnityEngine.Object) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.hideFlags);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_name(IntPtr L)
  {
    try
    {
      ((UnityEngine.Object) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_hideFlags(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnityEngine.Object csObj = (UnityEngine.Object) objectTranslator.FastGetCSObj(L, 1);
      HideFlags v;
      objectTranslator.Get<HideFlags>(L, 2, out v);
      csObj.hideFlags = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
