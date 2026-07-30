// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TutorialDerivedClassWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using Tutorial;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TutorialDerivedClassWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (DerivedClass);
    Utils.BeginObjectRegister(type, L, translator, 1, 12, 2, 2);
    Utils.RegisterFunc(L, -4, "__add", new lua_CSFunction(TutorialDerivedClassWrap.__AddMeta));
    Utils.RegisterFunc(L, -3, "DMFunc", new lua_CSFunction(TutorialDerivedClassWrap._m_DMFunc));
    Utils.RegisterFunc(L, -3, "ComplexFunc", new lua_CSFunction(TutorialDerivedClassWrap._m_ComplexFunc));
    Utils.RegisterFunc(L, -3, "TestFunc", new lua_CSFunction(TutorialDerivedClassWrap._m_TestFunc));
    Utils.RegisterFunc(L, -3, "DefaultValueFunc", new lua_CSFunction(TutorialDerivedClassWrap._m_DefaultValueFunc));
    Utils.RegisterFunc(L, -3, "VariableParamsFunc", new lua_CSFunction(TutorialDerivedClassWrap._m_VariableParamsFunc));
    Utils.RegisterFunc(L, -3, "EnumTestFunc", new lua_CSFunction(TutorialDerivedClassWrap._m_EnumTestFunc));
    Utils.RegisterFunc(L, -3, "CallEvent", new lua_CSFunction(TutorialDerivedClassWrap._m_CallEvent));
    Utils.RegisterFunc(L, -3, "TestLong", new lua_CSFunction(TutorialDerivedClassWrap._m_TestLong));
    Utils.RegisterFunc(L, -3, "GetCalc", new lua_CSFunction(TutorialDerivedClassWrap._m_GetCalc));
    Utils.RegisterFunc(L, -3, "GetSomeData", new lua_CSFunction(TutorialDerivedClassWrap._m_GetSomeData));
    Utils.RegisterFunc(L, -3, "GenericMethodOfString", new lua_CSFunction(TutorialDerivedClassWrap._m_GenericMethodOfString));
    Utils.RegisterFunc(L, -3, "TestEvent", new lua_CSFunction(TutorialDerivedClassWrap._e_TestEvent));
    Utils.RegisterFunc(L, -2, "DMF", new lua_CSFunction(TutorialDerivedClassWrap._g_get_DMF));
    Utils.RegisterFunc(L, -2, "TestDelegate", new lua_CSFunction(TutorialDerivedClassWrap._g_get_TestDelegate));
    Utils.RegisterFunc(L, -1, "DMF", new lua_CSFunction(TutorialDerivedClassWrap._s_set_DMF));
    Utils.RegisterFunc(L, -1, "TestDelegate", new lua_CSFunction(TutorialDerivedClassWrap._s_set_TestDelegate));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TutorialDerivedClassWrap.__CreateInstance), 1, 0, 0);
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
        DerivedClass o = new DerivedClass();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Tutorial.DerivedClass constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __AddMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<DerivedClass>(L, 1))
      {
        if (objectTranslator.Assignable<DerivedClass>(L, 2))
        {
          DerivedClass derivedClass1 = (DerivedClass) objectTranslator.GetObject(L, 1, typeof (DerivedClass));
          DerivedClass derivedClass2 = (DerivedClass) objectTranslator.GetObject(L, 2, typeof (DerivedClass));
          objectTranslator.Push(L, (object) (derivedClass1 + derivedClass2));
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of + operator, need Tutorial.DerivedClass!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DMFunc(IntPtr L)
  {
    try
    {
      ((DerivedClass) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DMFunc();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ComplexFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DerivedClass csObj = (DerivedClass) objectTranslator.FastGetCSObj(L, 1);
      Param1 v;
      objectTranslator.Get<Param1>(L, 2, out v);
      int p2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      Action luafunc = objectTranslator.GetDelegate<Action>(L, 4);
      string p3;
      Action csfunc;
      double stackPos = csObj.ComplexFunc(v, ref p2, out p3, luafunc, out csfunc);
      XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, p2);
      XLua.LuaDLL.Lua.lua_pushstring(L, p3);
      objectTranslator.Push(L, (object) csfunc);
      return 4;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TestFunc(IntPtr L)
  {
    try
    {
      DerivedClass csObj = (DerivedClass) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int i = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        csObj.TestFunc(i);
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string i = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.TestFunc(i);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Tutorial.DerivedClass.TestFunc!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DefaultValueFunc(IntPtr L)
  {
    try
    {
      DerivedClass csObj = (DerivedClass) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 4) || XLua.LuaDLL.Lua.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
      {
        int a = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        string b = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        string c = XLua.LuaDLL.Lua.lua_tostring(L, 4);
        csObj.DefaultValueFunc(a, b, c);
        return 0;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
      {
        int a = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        string b = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        csObj.DefaultValueFunc(a, b);
        return 0;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int a = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        csObj.DefaultValueFunc(a);
        return 0;
      }
      if (num == 1)
      {
        csObj.DefaultValueFunc();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Tutorial.DerivedClass.DefaultValueFunc!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_VariableParamsFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DerivedClass) objectTranslator.FastGetCSObj(L, 1)).VariableParamsFunc(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), objectTranslator.GetParams<string>(L, 3));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnumTestFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DerivedClass csObj = (DerivedClass) objectTranslator.FastGetCSObj(L, 1);
      TestEnum val1;
      objectTranslator.Get(L, 2, out val1);
      TestEnum val2 = csObj.EnumTestFunc(val1);
      objectTranslator.PushTutorialTestEnum(L, val2);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CallEvent(IntPtr L)
  {
    try
    {
      ((DerivedClass) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CallEvent();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TestLong(IntPtr L)
  {
    try
    {
      ulong n = ((DerivedClass) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TestLong(XLua.LuaDLL.Lua.lua_toint64(L, 2));
      XLua.LuaDLL.Lua.lua_pushuint64(L, n);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCalc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ICalc calc = ((DerivedClass) objectTranslator.FastGetCSObj(L, 1)).GetCalc();
      objectTranslator.PushAny(L, (object) calc);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSomeData(IntPtr L)
  {
    try
    {
      int someData = ((DerivedClass) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetSomeData();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, someData);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GenericMethodOfString(IntPtr L)
  {
    try
    {
      ((DerivedClass) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GenericMethodOfString();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DMF(IntPtr L)
  {
    try
    {
      DerivedClass csObj = (DerivedClass) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DMF);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TestDelegate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DerivedClass csObj = (DerivedClass) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TestDelegate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_DMF(IntPtr L)
  {
    try
    {
      ((DerivedClass) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DMF = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TestDelegate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DerivedClass) objectTranslator.FastGetCSObj(L, 1)).TestDelegate = objectTranslator.GetDelegate<Action<string>>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_TestEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      DerivedClass csObj = (DerivedClass) objectTranslator.FastGetCSObj(L, 1);
      Action action = objectTranslator.GetDelegate<Action>(L, 3);
      if (action == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#3 need System.Action!");
      if (num == 3)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "+"))
        {
          csObj.TestEvent += action;
          return 0;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "-"))
        {
          csObj.TestEvent -= action;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Tutorial.DerivedClass.TestEvent!");
    return 0;
  }
}
