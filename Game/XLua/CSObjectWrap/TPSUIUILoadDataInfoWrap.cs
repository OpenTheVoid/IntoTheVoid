// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSUIUILoadDataInfoWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.UI;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSUIUILoadDataInfoWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (UILoadDataInfo);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 5, 0);
    Utils.RegisterFunc(L, -3, "Clear", new lua_CSFunction(TPSUIUILoadDataInfoWrap._m_Clear));
    Utils.RegisterFunc(L, -2, "m_serialID", new lua_CSFunction(TPSUIUILoadDataInfoWrap._g_get_m_serialID));
    Utils.RegisterFunc(L, -2, "m_windowID", new lua_CSFunction(TPSUIUILoadDataInfoWrap._g_get_m_windowID));
    Utils.RegisterFunc(L, -2, "m_callBack", new lua_CSFunction(TPSUIUILoadDataInfoWrap._g_get_m_callBack));
    Utils.RegisterFunc(L, -2, "m_parentRoot", new lua_CSFunction(TPSUIUILoadDataInfoWrap._g_get_m_parentRoot));
    Utils.RegisterFunc(L, -2, "m_IsActive", new lua_CSFunction(TPSUIUILoadDataInfoWrap._g_get_m_IsActive));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSUIUILoadDataInfoWrap.__CreateInstance), 3, 0, 0);
    Utils.RegisterFunc(L, -4, "Create", new lua_CSFunction(TPSUIUILoadDataInfoWrap._m_Create_xlua_st_));
    Utils.RegisterFunc(L, -4, "PreloadCreate", new lua_CSFunction(TPSUIUILoadDataInfoWrap._m_PreloadCreate_xlua_st_));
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
        UILoadDataInfo o = new UILoadDataInfo();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UILoadDataInfo constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Create_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<Action<uint, GameObject>>(L, 2) && objectTranslator.Assignable<GameObject>(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        int serialId = (int) XLua.LuaDLL.Lua.xlua_touint(L, 1);
        Action<uint, GameObject> action = objectTranslator.GetDelegate<Action<uint, GameObject>>(L, 2);
        GameObject gameObject = (GameObject) objectTranslator.GetObject(L, 3, typeof (GameObject));
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        Action<uint, GameObject> callBack = action;
        GameObject parent = gameObject;
        int num3 = flag ? 1 : 0;
        int windowID = num2;
        UILoadDataInfo o = UILoadDataInfo.Create((uint) serialId, callBack, parent, num3 != 0, windowID);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (objectTranslator.Assignable<Action<uint, GameObject>>(L, 2))
          {
            if (objectTranslator.Assignable<GameObject>(L, 3))
            {
              if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                int serialId = (int) XLua.LuaDLL.Lua.xlua_touint(L, 1);
                Action<uint, GameObject> action = objectTranslator.GetDelegate<Action<uint, GameObject>>(L, 2);
                GameObject gameObject = (GameObject) objectTranslator.GetObject(L, 3, typeof (GameObject));
                bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
                Action<uint, GameObject> callBack = action;
                GameObject parent = gameObject;
                int num4 = flag ? 1 : 0;
                UILoadDataInfo o = UILoadDataInfo.Create((uint) serialId, callBack, parent, num4 != 0);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UILoadDataInfo.Create!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PreloadCreate_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UILoadDataInfo o = UILoadDataInfo.PreloadCreate(XLua.LuaDLL.Lua.xlua_touint(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2), objectTranslator.GetDelegate<Action<uint, GameObject>>(L, 3));
      objectTranslator.Push(L, (object) o);
      return 1;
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
      ((UILoadDataInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_serialID(IntPtr L)
  {
    try
    {
      UILoadDataInfo csObj = (UILoadDataInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushuint(L, csObj.m_serialID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_windowID(IntPtr L)
  {
    try
    {
      UILoadDataInfo csObj = (UILoadDataInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.m_windowID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_callBack(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UILoadDataInfo csObj = (UILoadDataInfo) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_callBack);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_parentRoot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UILoadDataInfo csObj = (UILoadDataInfo) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_parentRoot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_IsActive(IntPtr L)
  {
    try
    {
      UILoadDataInfo csObj = (UILoadDataInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.m_IsActive);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
