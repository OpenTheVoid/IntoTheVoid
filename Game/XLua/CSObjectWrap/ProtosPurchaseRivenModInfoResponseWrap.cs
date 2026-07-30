// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosPurchaseRivenModInfoResponseWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosPurchaseRivenModInfoResponseWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (PurchaseRivenModInfoResponse);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 6, 6);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "OrderID", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._g_get_OrderID));
    Utils.RegisterFunc(L, -2, "LowCount", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._g_get_LowCount));
    Utils.RegisterFunc(L, -2, "MidCount", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._g_get_MidCount));
    Utils.RegisterFunc(L, -2, "HighCount", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._g_get_HighCount));
    Utils.RegisterFunc(L, -2, "StartTime", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._g_get_StartTime));
    Utils.RegisterFunc(L, -2, "EndTime", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._g_get_EndTime));
    Utils.RegisterFunc(L, -1, "OrderID", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._s_set_OrderID));
    Utils.RegisterFunc(L, -1, "LowCount", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._s_set_LowCount));
    Utils.RegisterFunc(L, -1, "MidCount", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._s_set_MidCount));
    Utils.RegisterFunc(L, -1, "HighCount", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._s_set_HighCount));
    Utils.RegisterFunc(L, -1, "StartTime", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._s_set_StartTime));
    Utils.RegisterFunc(L, -1, "EndTime", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._s_set_EndTime));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap.__CreateInstance), 7, 2, 0);
    Utils.RegisterObject(L, translator, -4, "OrderIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "LowCountFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "MidCountFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "HighCountFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "StartTimeFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "EndTimeFieldNumber", (object) 6);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosPurchaseRivenModInfoResponseWrap._g_get_Descriptor));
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
        PurchaseRivenModInfoResponse o = new PurchaseRivenModInfoResponse();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<PurchaseRivenModInfoResponse>(L, 2))
        {
          PurchaseRivenModInfoResponse o = new PurchaseRivenModInfoResponse((PurchaseRivenModInfoResponse) objectTranslator.GetObject(L, 2, typeof (PurchaseRivenModInfoResponse)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.PurchaseRivenModInfoResponse constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      PurchaseRivenModInfoResponse o = ((PurchaseRivenModInfoResponse) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      PurchaseRivenModInfoResponse csObj = (PurchaseRivenModInfoResponse) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<PurchaseRivenModInfoResponse>(L, 2))
        {
          PurchaseRivenModInfoResponse other = (PurchaseRivenModInfoResponse) objectTranslator.GetObject(L, 2, typeof (PurchaseRivenModInfoResponse));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.PurchaseRivenModInfoResponse.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((PurchaseRivenModInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((PurchaseRivenModInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((PurchaseRivenModInfoResponse) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((PurchaseRivenModInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      PurchaseRivenModInfoResponse csObj = (PurchaseRivenModInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<PurchaseRivenModInfoResponse>(L, 2))
      {
        PurchaseRivenModInfoResponse other = (PurchaseRivenModInfoResponse) objectTranslator.GetObject(L, 2, typeof (PurchaseRivenModInfoResponse));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.PurchaseRivenModInfoResponse.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) PurchaseRivenModInfoResponse.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) PurchaseRivenModInfoResponse.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OrderID(IntPtr L)
  {
    try
    {
      PurchaseRivenModInfoResponse csObj = (PurchaseRivenModInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.OrderID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LowCount(IntPtr L)
  {
    try
    {
      PurchaseRivenModInfoResponse csObj = (PurchaseRivenModInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LowCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MidCount(IntPtr L)
  {
    try
    {
      PurchaseRivenModInfoResponse csObj = (PurchaseRivenModInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MidCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HighCount(IntPtr L)
  {
    try
    {
      PurchaseRivenModInfoResponse csObj = (PurchaseRivenModInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.HighCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StartTime(IntPtr L)
  {
    try
    {
      PurchaseRivenModInfoResponse csObj = (PurchaseRivenModInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.StartTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EndTime(IntPtr L)
  {
    try
    {
      PurchaseRivenModInfoResponse csObj = (PurchaseRivenModInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.EndTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_OrderID(IntPtr L)
  {
    try
    {
      ((PurchaseRivenModInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OrderID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LowCount(IntPtr L)
  {
    try
    {
      ((PurchaseRivenModInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LowCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MidCount(IntPtr L)
  {
    try
    {
      ((PurchaseRivenModInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MidCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_HighCount(IntPtr L)
  {
    try
    {
      ((PurchaseRivenModInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HighCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_StartTime(IntPtr L)
  {
    try
    {
      ((PurchaseRivenModInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StartTime = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EndTime(IntPtr L)
  {
    try
    {
      ((PurchaseRivenModInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EndTime = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
