// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineVector3IntWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineVector3IntWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Vector3Int);
    Utils.BeginObjectRegister(type, L, translator, 6, 6, 5, 3);
    Utils.RegisterFunc(L, -4, "__add", new lua_CSFunction(UnityEngineVector3IntWrap.__AddMeta));
    Utils.RegisterFunc(L, -4, "__sub", new lua_CSFunction(UnityEngineVector3IntWrap.__SubMeta));
    Utils.RegisterFunc(L, -4, "__mul", new lua_CSFunction(UnityEngineVector3IntWrap.__MulMeta));
    Utils.RegisterFunc(L, -4, "__unm", new lua_CSFunction(UnityEngineVector3IntWrap.__UnmMeta));
    Utils.RegisterFunc(L, -4, "__div", new lua_CSFunction(UnityEngineVector3IntWrap.__DivMeta));
    Utils.RegisterFunc(L, -4, "__eq", new lua_CSFunction(UnityEngineVector3IntWrap.__EqMeta));
    Utils.RegisterFunc(L, -3, "Set", new lua_CSFunction(UnityEngineVector3IntWrap._m_Set));
    Utils.RegisterFunc(L, -3, "Scale", new lua_CSFunction(UnityEngineVector3IntWrap._m_Scale));
    Utils.RegisterFunc(L, -3, "Clamp", new lua_CSFunction(UnityEngineVector3IntWrap._m_Clamp));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(UnityEngineVector3IntWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(UnityEngineVector3IntWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(UnityEngineVector3IntWrap._m_ToString));
    Utils.RegisterFunc(L, -2, "x", new lua_CSFunction(UnityEngineVector3IntWrap._g_get_x));
    Utils.RegisterFunc(L, -2, "y", new lua_CSFunction(UnityEngineVector3IntWrap._g_get_y));
    Utils.RegisterFunc(L, -2, "z", new lua_CSFunction(UnityEngineVector3IntWrap._g_get_z));
    Utils.RegisterFunc(L, -2, "magnitude", new lua_CSFunction(UnityEngineVector3IntWrap._g_get_magnitude));
    Utils.RegisterFunc(L, -2, "sqrMagnitude", new lua_CSFunction(UnityEngineVector3IntWrap._g_get_sqrMagnitude));
    Utils.RegisterFunc(L, -1, "x", new lua_CSFunction(UnityEngineVector3IntWrap._s_set_x));
    Utils.RegisterFunc(L, -1, "y", new lua_CSFunction(UnityEngineVector3IntWrap._s_set_y));
    Utils.RegisterFunc(L, -1, "z", new lua_CSFunction(UnityEngineVector3IntWrap._s_set_z));
    Utils.EndObjectRegister(type, L, translator, new lua_CSFunction(UnityEngineVector3IntWrap.__CSIndexer), new lua_CSFunction(UnityEngineVector3IntWrap.__NewIndexer), (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineVector3IntWrap.__CreateInstance), 8, 8, 0);
    Utils.RegisterFunc(L, -4, "Distance", new lua_CSFunction(UnityEngineVector3IntWrap._m_Distance_xlua_st_));
    Utils.RegisterFunc(L, -4, "Min", new lua_CSFunction(UnityEngineVector3IntWrap._m_Min_xlua_st_));
    Utils.RegisterFunc(L, -4, "Max", new lua_CSFunction(UnityEngineVector3IntWrap._m_Max_xlua_st_));
    Utils.RegisterFunc(L, -4, "Scale", new lua_CSFunction(UnityEngineVector3IntWrap._m_Scale_xlua_st_));
    Utils.RegisterFunc(L, -4, "FloorToInt", new lua_CSFunction(UnityEngineVector3IntWrap._m_FloorToInt_xlua_st_));
    Utils.RegisterFunc(L, -4, "CeilToInt", new lua_CSFunction(UnityEngineVector3IntWrap._m_CeilToInt_xlua_st_));
    Utils.RegisterFunc(L, -4, "RoundToInt", new lua_CSFunction(UnityEngineVector3IntWrap._m_RoundToInt_xlua_st_));
    Utils.RegisterFunc(L, -2, "zero", new lua_CSFunction(UnityEngineVector3IntWrap._g_get_zero));
    Utils.RegisterFunc(L, -2, "one", new lua_CSFunction(UnityEngineVector3IntWrap._g_get_one));
    Utils.RegisterFunc(L, -2, "up", new lua_CSFunction(UnityEngineVector3IntWrap._g_get_up));
    Utils.RegisterFunc(L, -2, "down", new lua_CSFunction(UnityEngineVector3IntWrap._g_get_down));
    Utils.RegisterFunc(L, -2, "left", new lua_CSFunction(UnityEngineVector3IntWrap._g_get_left));
    Utils.RegisterFunc(L, -2, "right", new lua_CSFunction(UnityEngineVector3IntWrap._g_get_right));
    Utils.RegisterFunc(L, -2, "forward", new lua_CSFunction(UnityEngineVector3IntWrap._g_get_forward));
    Utils.RegisterFunc(L, -2, "back", new lua_CSFunction(UnityEngineVector3IntWrap._g_get_back));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Vector3Int o = new Vector3Int(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), XLua.LuaDLL.Lua.xlua_tointeger(L, 3));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector3Int o = new Vector3Int(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), XLua.LuaDLL.Lua.xlua_tointeger(L, 3), XLua.LuaDLL.Lua.xlua_tointeger(L, 4));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        objectTranslator.Push(L, (object) new Vector3Int());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Vector3Int constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int __CSIndexer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector3Int>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          Vector3Int v;
          objectTranslator.Get<Vector3Int>(L, 1, out v);
          int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, true);
          XLua.LuaDLL.Lua.xlua_pushinteger(L, v[index]);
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
      if (objectTranslator.Assignable<Vector3Int>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Vector3Int v;
            objectTranslator.Get<Vector3Int>(L, 1, out v);
            int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
            v[index] = XLua.LuaDLL.Lua.xlua_tointeger(L, (3));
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
  private static int __AddMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector3Int>(L, 1))
      {
        if (objectTranslator.Assignable<Vector3Int>(L, 2))
        {
          Vector3Int v1;
          objectTranslator.Get<Vector3Int>(L, 1, out v1);
          Vector3Int v2;
          objectTranslator.Get<Vector3Int>(L, 2, out v2);
          objectTranslator.Push(L, (object) (v1 + v2));
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of + operator, need UnityEngine.Vector3Int!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __SubMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector3Int>(L, 1))
      {
        if (objectTranslator.Assignable<Vector3Int>(L, 2))
        {
          Vector3Int v1;
          objectTranslator.Get<Vector3Int>(L, 1, out v1);
          Vector3Int v2;
          objectTranslator.Get<Vector3Int>(L, 2, out v2);
          objectTranslator.Push(L, (object) (v1 - v2));
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of - operator, need UnityEngine.Vector3Int!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __MulMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector3Int>(L, 1) && objectTranslator.Assignable<Vector3Int>(L, 2))
      {
        Vector3Int v1;
        objectTranslator.Get<Vector3Int>(L, 1, out v1);
        Vector3Int v2;
        objectTranslator.Get<Vector3Int>(L, 2, out v2);
        objectTranslator.Push(L, (object) (v1 * v2));
        return 1;
      }
      if (objectTranslator.Assignable<Vector3Int>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        Vector3Int v;
        objectTranslator.Get<Vector3Int>(L, 1, out v);
        int num = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        objectTranslator.Push(L, (object) (v * num));
        return 1;
      }
      if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        if (objectTranslator.Assignable<Vector3Int>(L, 2))
        {
          int num = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
          Vector3Int v;
          objectTranslator.Get<Vector3Int>(L, 2, out v);
          objectTranslator.Push(L, (object) (num * v));
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of * operator, need UnityEngine.Vector3Int!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __UnmMeta(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    try
    {
      Vector3Int v;
      objectTranslator.Get<Vector3Int>(L, 1, out v);
      objectTranslator.Push(L, (object) -v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __DivMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector3Int>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          Vector3Int v;
          objectTranslator.Get<Vector3Int>(L, 1, out v);
          int num = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          objectTranslator.Push(L, (object) (v / num));
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of / operator, need UnityEngine.Vector3Int!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __EqMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Vector3Int>(L, 1))
      {
        if (objectTranslator.Assignable<Vector3Int>(L, 2))
        {
          Vector3Int v1;
          objectTranslator.Get<Vector3Int>(L, 1, out v1);
          Vector3Int v2;
          objectTranslator.Get<Vector3Int>(L, 2, out v2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, v1 == v2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of == operator, need UnityEngine.Vector3Int!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Set(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3Int v;
      objectTranslator.Get<Vector3Int>(L, 1, out v);
      int x = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int y = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int z = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
      v.Set(x, y, z);
      objectTranslator.Update(L, 1, (object) v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Distance_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3Int v1;
      objectTranslator.Get<Vector3Int>(L, 1, out v1);
      Vector3Int v2;
      objectTranslator.Get<Vector3Int>(L, 2, out v2);
      float stackPos = Vector3Int.Distance(v1, v2);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Min_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3Int v1;
      objectTranslator.Get<Vector3Int>(L, 1, out v1);
      Vector3Int v2;
      objectTranslator.Get<Vector3Int>(L, 2, out v2);
      Vector3Int o = Vector3Int.Min(v1, v2);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Max_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3Int v1;
      objectTranslator.Get<Vector3Int>(L, 1, out v1);
      Vector3Int v2;
      objectTranslator.Get<Vector3Int>(L, 2, out v2);
      Vector3Int o = Vector3Int.Max(v1, v2);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Scale_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3Int v1;
      objectTranslator.Get<Vector3Int>(L, 1, out v1);
      Vector3Int v2;
      objectTranslator.Get<Vector3Int>(L, 2, out v2);
      Vector3Int o = Vector3Int.Scale(v1, v2);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Scale(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3Int v1;
      objectTranslator.Get<Vector3Int>(L, 1, out v1);
      Vector3Int v2;
      objectTranslator.Get<Vector3Int>(L, 2, out v2);
      v1.Scale(v2);
      objectTranslator.Update(L, 1, (object) v1);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clamp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3Int v1;
      objectTranslator.Get<Vector3Int>(L, 1, out v1);
      Vector3Int v2;
      objectTranslator.Get<Vector3Int>(L, 2, out v2);
      Vector3Int v3;
      objectTranslator.Get<Vector3Int>(L, 3, out v3);
      v1.Clamp(v2, v3);
      objectTranslator.Update(L, 1, (object) v1);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FloorToInt_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val;
      objectTranslator.Get(L, 1, out val);
      Vector3Int o = Vector3Int.FloorToInt(val);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CeilToInt_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val;
      objectTranslator.Get(L, 1, out val);
      Vector3Int o = Vector3Int.CeilToInt(val);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RoundToInt_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val;
      objectTranslator.Get(L, 1, out val);
      Vector3Int o = Vector3Int.RoundToInt(val);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Equals(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3Int v1;
      objectTranslator.Get<Vector3Int>(L, 1, out v1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object obj = objectTranslator.GetObject(L, 2, typeof (object));
        bool stackPos = v1.Equals(obj);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        objectTranslator.Update(L, 1, (object) v1);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Vector3Int>(L, 2))
        {
          Vector3Int v2;
          objectTranslator.Get<Vector3Int>(L, 2, out v2);
          bool stackPos = v1.Equals(v2);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Vector3Int.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3Int v;
      objectTranslator.Get<Vector3Int>(L, 1, out v);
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
  private static int _m_ToString(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3Int v;
      objectTranslator.Get<Vector3Int>(L, 1, out v);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1)
      {
        string str = v.ToString();
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.Update(L, 1, (object) v);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string format = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string str = v.ToString(format);
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.Update(L, 1, (object) v);
        return 1;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_10;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 3))
        {
          string format = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          IFormatProvider formatProvider = (IFormatProvider) objectTranslator.GetObject(L, 3, typeof (IFormatProvider));
          string str = v.ToString(format, formatProvider);
          XLua.LuaDLL.Lua.lua_pushstring(L, str);
          objectTranslator.Update(L, 1, (object) v);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Vector3Int.ToString!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_x(IntPtr L)
  {
    try
    {
      Vector3Int v;
      ObjectTranslatorPool.Instance.Find(L).Get<Vector3Int>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.x);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_y(IntPtr L)
  {
    try
    {
      Vector3Int v;
      ObjectTranslatorPool.Instance.Find(L).Get<Vector3Int>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.y);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_z(IntPtr L)
  {
    try
    {
      Vector3Int v;
      ObjectTranslatorPool.Instance.Find(L).Get<Vector3Int>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.z);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_magnitude(IntPtr L)
  {
    try
    {
      Vector3Int v;
      ObjectTranslatorPool.Instance.Find(L).Get<Vector3Int>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) v.magnitude);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sqrMagnitude(IntPtr L)
  {
    try
    {
      Vector3Int v;
      ObjectTranslatorPool.Instance.Find(L).Get<Vector3Int>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.sqrMagnitude);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_zero(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Vector3Int.zero);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_one(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Vector3Int.one);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_up(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Vector3Int.up);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_down(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Vector3Int.down);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_left(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Vector3Int.left);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_right(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Vector3Int.right);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_forward(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Vector3Int.forward);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_back(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Vector3Int.back);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_x(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3Int v;
      objectTranslator.Get<Vector3Int>(L, 1, out v);
      v.x = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_y(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3Int v;
      objectTranslator.Get<Vector3Int>(L, 1, out v);
      v.y = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_z(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3Int v;
      objectTranslator.Get<Vector3Int>(L, 1, out v);
      v.z = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
