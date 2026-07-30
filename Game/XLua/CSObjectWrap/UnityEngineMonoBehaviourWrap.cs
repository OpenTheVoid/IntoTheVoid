// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineMonoBehaviourWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineMonoBehaviourWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (MonoBehaviour);
    Utils.BeginObjectRegister(type, L, translator, 0, 8, 1, 1);
    Utils.RegisterFunc(L, -3, "IsInvoking", new lua_CSFunction(UnityEngineMonoBehaviourWrap._m_IsInvoking));
    Utils.RegisterFunc(L, -3, "CancelInvoke", new lua_CSFunction(UnityEngineMonoBehaviourWrap._m_CancelInvoke));
    Utils.RegisterFunc(L, -3, "Invoke", new lua_CSFunction(UnityEngineMonoBehaviourWrap._m_Invoke));
    Utils.RegisterFunc(L, -3, "InvokeRepeating", new lua_CSFunction(UnityEngineMonoBehaviourWrap._m_InvokeRepeating));
    Utils.RegisterFunc(L, -3, "StartCoroutine", new lua_CSFunction(UnityEngineMonoBehaviourWrap._m_StartCoroutine));
    Utils.RegisterFunc(L, -3, "StopCoroutine", new lua_CSFunction(UnityEngineMonoBehaviourWrap._m_StopCoroutine));
    Utils.RegisterFunc(L, -3, "StopAllCoroutines", new lua_CSFunction(UnityEngineMonoBehaviourWrap._m_StopAllCoroutines));
    Utils.RegisterFunc(L, -3, "CustomActive", new lua_CSFunction(UnityEngineMonoBehaviourWrap._m_CustomActive));
    Utils.RegisterFunc(L, -2, "useGUILayout", new lua_CSFunction(UnityEngineMonoBehaviourWrap._g_get_useGUILayout));
    Utils.RegisterFunc(L, -1, "useGUILayout", new lua_CSFunction(UnityEngineMonoBehaviourWrap._s_set_useGUILayout));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineMonoBehaviourWrap.__CreateInstance), 2, 0, 0);
    Utils.RegisterFunc(L, -4, "print", new lua_CSFunction(UnityEngineMonoBehaviourWrap._m_print_xlua_st_));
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
        MonoBehaviour o = new MonoBehaviour();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.MonoBehaviour constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsInvoking(IntPtr L)
  {
    try
    {
      MonoBehaviour csObj = (MonoBehaviour) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          bool stackPos1 = csObj.IsInvoking();
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos1);
          return 1;
        case 2:
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
              break;
          }
          string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          bool stackPos2 = csObj.IsInvoking(methodName);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos2);
          return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.MonoBehaviour.IsInvoking!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CancelInvoke(IntPtr L)
  {
    try
    {
      MonoBehaviour csObj = (MonoBehaviour) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          csObj.CancelInvoke();
          return 0;
        case 2:
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
              break;
          }
          string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          csObj.CancelInvoke(methodName);
          return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.MonoBehaviour.CancelInvoke!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Invoke(IntPtr L)
  {
    try
    {
      MonoBehaviour csObj = (MonoBehaviour) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      string methodName = str;
      double time = (double) num;
      csObj.Invoke(methodName, (float) time);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InvokeRepeating(IntPtr L)
  {
    try
    {
      MonoBehaviour csObj = (MonoBehaviour) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      string methodName = str;
      double time = (double) num1;
      double repeatRate = (double) num2;
      csObj.InvokeRepeating(methodName, (float) time, (float) repeatRate);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StartCoroutine(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MonoBehaviour csObj = (MonoBehaviour) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Coroutine o = csObj.StartCoroutine(methodName);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<IEnumerator>(L, 2))
      {
        IEnumerator routine = (IEnumerator) objectTranslator.GetObject(L, 2, typeof (IEnumerator));
        Coroutine o = csObj.StartCoroutine(routine);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_10;
        }
        if (objectTranslator.Assignable<object>(L, 3))
        {
          string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          object obj = objectTranslator.GetObject(L, 3, typeof (object));
          Coroutine o = csObj.StartCoroutine(methodName, obj);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.MonoBehaviour.StartCoroutine!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StopCoroutine(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MonoBehaviour csObj = (MonoBehaviour) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<IEnumerator>(L, 2))
      {
        IEnumerator routine = (IEnumerator) objectTranslator.GetObject(L, 2, typeof (IEnumerator));
        csObj.StopCoroutine(routine);
        return 0;
      }
      if (num == 2 && objectTranslator.Assignable<Coroutine>(L, 2))
      {
        Coroutine routine = (Coroutine) objectTranslator.GetObject(L, 2, typeof (Coroutine));
        csObj.StopCoroutine(routine);
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.StopCoroutine(methodName);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.MonoBehaviour.StopCoroutine!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StopAllCoroutines(IntPtr L)
  {
    try
    {
      ((MonoBehaviour) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopAllCoroutines();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_print_xlua_st_(IntPtr L)
  {
    try
    {
      MonoBehaviour.print(ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (object)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CustomActive(IntPtr L)
  {
    try
    {
      ((MonoBehaviour) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CustomActive(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_useGUILayout(IntPtr L)
  {
    try
    {
      MonoBehaviour csObj = (MonoBehaviour) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.useGUILayout);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_useGUILayout(IntPtr L)
  {
    try
    {
      ((MonoBehaviour) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useGUILayout = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
