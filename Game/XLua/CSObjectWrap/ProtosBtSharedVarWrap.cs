// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosBtSharedVarWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosBtSharedVarWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (BtSharedVar);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 9, 9);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosBtSharedVarWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosBtSharedVarWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosBtSharedVarWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosBtSharedVarWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosBtSharedVarWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosBtSharedVarWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosBtSharedVarWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "NetworkedId", new lua_CSFunction(ProtosBtSharedVarWrap._g_get_NetworkedId));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(ProtosBtSharedVarWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "Type", new lua_CSFunction(ProtosBtSharedVarWrap._g_get_Type));
    Utils.RegisterFunc(L, -2, "IntValue", new lua_CSFunction(ProtosBtSharedVarWrap._g_get_IntValue));
    Utils.RegisterFunc(L, -2, "StringValue", new lua_CSFunction(ProtosBtSharedVarWrap._g_get_StringValue));
    Utils.RegisterFunc(L, -2, "V3X", new lua_CSFunction(ProtosBtSharedVarWrap._g_get_V3X));
    Utils.RegisterFunc(L, -2, "V3Y", new lua_CSFunction(ProtosBtSharedVarWrap._g_get_V3Y));
    Utils.RegisterFunc(L, -2, "V3Z", new lua_CSFunction(ProtosBtSharedVarWrap._g_get_V3Z));
    Utils.RegisterFunc(L, -2, "BoolValue", new lua_CSFunction(ProtosBtSharedVarWrap._g_get_BoolValue));
    Utils.RegisterFunc(L, -1, "NetworkedId", new lua_CSFunction(ProtosBtSharedVarWrap._s_set_NetworkedId));
    Utils.RegisterFunc(L, -1, "Name", new lua_CSFunction(ProtosBtSharedVarWrap._s_set_Name));
    Utils.RegisterFunc(L, -1, "Type", new lua_CSFunction(ProtosBtSharedVarWrap._s_set_Type));
    Utils.RegisterFunc(L, -1, "IntValue", new lua_CSFunction(ProtosBtSharedVarWrap._s_set_IntValue));
    Utils.RegisterFunc(L, -1, "StringValue", new lua_CSFunction(ProtosBtSharedVarWrap._s_set_StringValue));
    Utils.RegisterFunc(L, -1, "V3X", new lua_CSFunction(ProtosBtSharedVarWrap._s_set_V3X));
    Utils.RegisterFunc(L, -1, "V3Y", new lua_CSFunction(ProtosBtSharedVarWrap._s_set_V3Y));
    Utils.RegisterFunc(L, -1, "V3Z", new lua_CSFunction(ProtosBtSharedVarWrap._s_set_V3Z));
    Utils.RegisterFunc(L, -1, "BoolValue", new lua_CSFunction(ProtosBtSharedVarWrap._s_set_BoolValue));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosBtSharedVarWrap.__CreateInstance), 10, 2, 0);
    Utils.RegisterObject(L, translator, -4, "NetworkedIdFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "NameFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "TypeFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "IntValueFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "StringValueFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "V3XFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "V3YFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "V3ZFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "BoolValueFieldNumber", (object) 9);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosBtSharedVarWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosBtSharedVarWrap._g_get_Descriptor));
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
        BtSharedVar o = new BtSharedVar();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<BtSharedVar>(L, 2))
        {
          BtSharedVar o = new BtSharedVar((BtSharedVar) objectTranslator.GetObject(L, 2, typeof (BtSharedVar)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.BtSharedVar constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BtSharedVar o = ((BtSharedVar) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      BtSharedVar csObj = (BtSharedVar) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<BtSharedVar>(L, 2))
        {
          BtSharedVar other = (BtSharedVar) objectTranslator.GetObject(L, 2, typeof (BtSharedVar));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.BtSharedVar.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((BtSharedVar) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      BtSharedVar csObj = (BtSharedVar) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<BtSharedVar>(L, 2))
      {
        BtSharedVar other = (BtSharedVar) objectTranslator.GetObject(L, 2, typeof (BtSharedVar));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.BtSharedVar.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) BtSharedVar.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) BtSharedVar.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NetworkedId(IntPtr L)
  {
    try
    {
      BtSharedVar csObj = (BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.NetworkedId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Name(IntPtr L)
  {
    try
    {
      BtSharedVar csObj = (BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Type(IntPtr L)
  {
    try
    {
      BtSharedVar csObj = (BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Type);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IntValue(IntPtr L)
  {
    try
    {
      BtSharedVar csObj = (BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.IntValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StringValue(IntPtr L)
  {
    try
    {
      BtSharedVar csObj = (BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.StringValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_V3X(IntPtr L)
  {
    try
    {
      BtSharedVar csObj = (BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.V3X);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_V3Y(IntPtr L)
  {
    try
    {
      BtSharedVar csObj = (BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.V3Y);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_V3Z(IntPtr L)
  {
    try
    {
      BtSharedVar csObj = (BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.V3Z);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BoolValue(IntPtr L)
  {
    try
    {
      BtSharedVar csObj = (BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.BoolValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_NetworkedId(IntPtr L)
  {
    try
    {
      ((BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).NetworkedId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Name(IntPtr L)
  {
    try
    {
      ((BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Type(IntPtr L)
  {
    try
    {
      ((BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Type = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IntValue(IntPtr L)
  {
    try
    {
      ((BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IntValue = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_StringValue(IntPtr L)
  {
    try
    {
      ((BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StringValue = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_V3X(IntPtr L)
  {
    try
    {
      ((BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).V3X = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_V3Y(IntPtr L)
  {
    try
    {
      ((BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).V3Y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_V3Z(IntPtr L)
  {
    try
    {
      ((BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).V3Z = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_BoolValue(IntPtr L)
  {
    try
    {
      ((BtSharedVar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BoolValue = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
