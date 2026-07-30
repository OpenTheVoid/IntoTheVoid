// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosS_CharEnterNotifyWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosS_CharEnterNotifyWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (S_CharEnterNotify);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 2, 2);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosS_CharEnterNotifyWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosS_CharEnterNotifyWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosS_CharEnterNotifyWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosS_CharEnterNotifyWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosS_CharEnterNotifyWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosS_CharEnterNotifyWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosS_CharEnterNotifyWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "CharNetId", new lua_CSFunction(ProtosS_CharEnterNotifyWrap._g_get_CharNetId));
    Utils.RegisterFunc(L, -2, "ObjNetId", new lua_CSFunction(ProtosS_CharEnterNotifyWrap._g_get_ObjNetId));
    Utils.RegisterFunc(L, -1, "CharNetId", new lua_CSFunction(ProtosS_CharEnterNotifyWrap._s_set_CharNetId));
    Utils.RegisterFunc(L, -1, "ObjNetId", new lua_CSFunction(ProtosS_CharEnterNotifyWrap._s_set_ObjNetId));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosS_CharEnterNotifyWrap.__CreateInstance), 3, 2, 0);
    Utils.RegisterObject(L, translator, -4, "CharNetIdFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "ObjNetIdFieldNumber", (object) 2);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosS_CharEnterNotifyWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosS_CharEnterNotifyWrap._g_get_Descriptor));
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
        S_CharEnterNotify o = new S_CharEnterNotify();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<S_CharEnterNotify>(L, 2))
        {
          S_CharEnterNotify o = new S_CharEnterNotify((S_CharEnterNotify) objectTranslator.GetObject(L, 2, typeof (S_CharEnterNotify)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.S_CharEnterNotify constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      S_CharEnterNotify o = ((S_CharEnterNotify) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      S_CharEnterNotify csObj = (S_CharEnterNotify) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object obj = objectTranslator.GetObject(L, 2, typeof (object));
        bool stackPos = csObj.Equals(obj);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<S_CharEnterNotify>(L, 2))
        {
          S_CharEnterNotify other = (S_CharEnterNotify) objectTranslator.GetObject(L, 2, typeof (S_CharEnterNotify));
          bool stackPos = csObj.Equals(other);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.S_CharEnterNotify.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((S_CharEnterNotify) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hashCode);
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
      string str = ((S_CharEnterNotify) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WriteTo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((S_CharEnterNotify) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateSize(IntPtr L)
  {
    try
    {
      int size = ((S_CharEnterNotify) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, size);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MergeFrom(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      S_CharEnterNotify csObj = (S_CharEnterNotify) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<S_CharEnterNotify>(L, 2))
      {
        S_CharEnterNotify other = (S_CharEnterNotify) objectTranslator.GetObject(L, 2, typeof (S_CharEnterNotify));
        csObj.MergeFrom(other);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<CodedInputStream>(L, 2))
        {
          CodedInputStream input = (CodedInputStream) objectTranslator.GetObject(L, 2, typeof (CodedInputStream));
          csObj.MergeFrom(input);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.S_CharEnterNotify.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) S_CharEnterNotify.Parser);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Descriptor(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) S_CharEnterNotify.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CharNetId(IntPtr L)
  {
    try
    {
      S_CharEnterNotify csObj = (S_CharEnterNotify) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CharNetId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ObjNetId(IntPtr L)
  {
    try
    {
      S_CharEnterNotify csObj = (S_CharEnterNotify) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ObjNetId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CharNetId(IntPtr L)
  {
    try
    {
      ((S_CharEnterNotify) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CharNetId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ObjNetId(IntPtr L)
  {
    try
    {
      ((S_CharEnterNotify) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ObjNetId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
