// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosGeneric10ArgsLogWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosGeneric10ArgsLogWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (Generic10ArgsLog);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 11, 11);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "DataType", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._g_get_DataType));
    Utils.RegisterFunc(L, -2, "Arg1", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._g_get_Arg1));
    Utils.RegisterFunc(L, -2, "Arg2", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._g_get_Arg2));
    Utils.RegisterFunc(L, -2, "Arg3", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._g_get_Arg3));
    Utils.RegisterFunc(L, -2, "Arg4", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._g_get_Arg4));
    Utils.RegisterFunc(L, -2, "Arg5", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._g_get_Arg5));
    Utils.RegisterFunc(L, -2, "Arg6", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._g_get_Arg6));
    Utils.RegisterFunc(L, -2, "Arg7", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._g_get_Arg7));
    Utils.RegisterFunc(L, -2, "Arg8", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._g_get_Arg8));
    Utils.RegisterFunc(L, -2, "Arg9", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._g_get_Arg9));
    Utils.RegisterFunc(L, -2, "Arg10", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._g_get_Arg10));
    Utils.RegisterFunc(L, -1, "DataType", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._s_set_DataType));
    Utils.RegisterFunc(L, -1, "Arg1", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._s_set_Arg1));
    Utils.RegisterFunc(L, -1, "Arg2", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._s_set_Arg2));
    Utils.RegisterFunc(L, -1, "Arg3", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._s_set_Arg3));
    Utils.RegisterFunc(L, -1, "Arg4", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._s_set_Arg4));
    Utils.RegisterFunc(L, -1, "Arg5", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._s_set_Arg5));
    Utils.RegisterFunc(L, -1, "Arg6", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._s_set_Arg6));
    Utils.RegisterFunc(L, -1, "Arg7", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._s_set_Arg7));
    Utils.RegisterFunc(L, -1, "Arg8", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._s_set_Arg8));
    Utils.RegisterFunc(L, -1, "Arg9", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._s_set_Arg9));
    Utils.RegisterFunc(L, -1, "Arg10", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._s_set_Arg10));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosGeneric10ArgsLogWrap.__CreateInstance), 12, 2, 0);
    Utils.RegisterObject(L, translator, -4, "DataTypeFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "Arg1FieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "Arg2FieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "Arg3FieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "Arg4FieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "Arg5FieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "Arg6FieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "Arg7FieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "Arg8FieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "Arg9FieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "Arg10FieldNumber", (object) 11);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosGeneric10ArgsLogWrap._g_get_Descriptor));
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
        Generic10ArgsLog o = new Generic10ArgsLog();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<Generic10ArgsLog>(L, 2))
        {
          Generic10ArgsLog o = new Generic10ArgsLog((Generic10ArgsLog) objectTranslator.GetObject(L, 2, typeof (Generic10ArgsLog)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.Generic10ArgsLog constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Generic10ArgsLog o = ((Generic10ArgsLog) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      Generic10ArgsLog csObj = (Generic10ArgsLog) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<Generic10ArgsLog>(L, 2))
        {
          Generic10ArgsLog other = (Generic10ArgsLog) objectTranslator.GetObject(L, 2, typeof (Generic10ArgsLog));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.Generic10ArgsLog.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((Generic10ArgsLog) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      Generic10ArgsLog csObj = (Generic10ArgsLog) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Generic10ArgsLog>(L, 2))
      {
        Generic10ArgsLog other = (Generic10ArgsLog) objectTranslator.GetObject(L, 2, typeof (Generic10ArgsLog));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.Generic10ArgsLog.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Generic10ArgsLog.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Generic10ArgsLog.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DataType(IntPtr L)
  {
    try
    {
      Generic10ArgsLog csObj = (Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DataType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Arg1(IntPtr L)
  {
    try
    {
      Generic10ArgsLog csObj = (Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Arg1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Arg2(IntPtr L)
  {
    try
    {
      Generic10ArgsLog csObj = (Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Arg2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Arg3(IntPtr L)
  {
    try
    {
      Generic10ArgsLog csObj = (Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Arg3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Arg4(IntPtr L)
  {
    try
    {
      Generic10ArgsLog csObj = (Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Arg4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Arg5(IntPtr L)
  {
    try
    {
      Generic10ArgsLog csObj = (Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Arg5);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Arg6(IntPtr L)
  {
    try
    {
      Generic10ArgsLog csObj = (Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Arg6);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Arg7(IntPtr L)
  {
    try
    {
      Generic10ArgsLog csObj = (Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Arg7);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Arg8(IntPtr L)
  {
    try
    {
      Generic10ArgsLog csObj = (Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Arg8);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Arg9(IntPtr L)
  {
    try
    {
      Generic10ArgsLog csObj = (Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Arg9);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Arg10(IntPtr L)
  {
    try
    {
      Generic10ArgsLog csObj = (Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Arg10);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_DataType(IntPtr L)
  {
    try
    {
      ((Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DataType = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Arg1(IntPtr L)
  {
    try
    {
      ((Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Arg1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Arg2(IntPtr L)
  {
    try
    {
      ((Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Arg2 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Arg3(IntPtr L)
  {
    try
    {
      ((Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Arg3 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Arg4(IntPtr L)
  {
    try
    {
      ((Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Arg4 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Arg5(IntPtr L)
  {
    try
    {
      ((Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Arg5 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Arg6(IntPtr L)
  {
    try
    {
      ((Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Arg6 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Arg7(IntPtr L)
  {
    try
    {
      ((Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Arg7 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Arg8(IntPtr L)
  {
    try
    {
      ((Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Arg8 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Arg9(IntPtr L)
  {
    try
    {
      ((Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Arg9 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Arg10(IntPtr L)
  {
    try
    {
      ((Generic10ArgsLog) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Arg10 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
