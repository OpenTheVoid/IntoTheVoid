// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosRivenShopChangeInfoWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosRivenShopChangeInfoWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (RivenShopChangeInfo);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 7, 5);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "IsOpening", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._g_get_IsOpening));
    Utils.RegisterFunc(L, -2, "CurrentSeason", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._g_get_CurrentSeason));
    Utils.RegisterFunc(L, -2, "ThisSeasonProduct", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._g_get_ThisSeasonProduct));
    Utils.RegisterFunc(L, -2, "NextSeasonProduct", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._g_get_NextSeasonProduct));
    Utils.RegisterFunc(L, -2, "StartTimestamp", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._g_get_StartTimestamp));
    Utils.RegisterFunc(L, -2, "EndTimestamp", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._g_get_EndTimestamp));
    Utils.RegisterFunc(L, -2, "IsNewRefreshChecked", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._g_get_IsNewRefreshChecked));
    Utils.RegisterFunc(L, -1, "IsOpening", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._s_set_IsOpening));
    Utils.RegisterFunc(L, -1, "CurrentSeason", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._s_set_CurrentSeason));
    Utils.RegisterFunc(L, -1, "StartTimestamp", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._s_set_StartTimestamp));
    Utils.RegisterFunc(L, -1, "EndTimestamp", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._s_set_EndTimestamp));
    Utils.RegisterFunc(L, -1, "IsNewRefreshChecked", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._s_set_IsNewRefreshChecked));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosRivenShopChangeInfoWrap.__CreateInstance), 8, 2, 0);
    Utils.RegisterObject(L, translator, -4, "IsOpeningFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "CurrentSeasonFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "ThisSeasonProductFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "NextSeasonProductFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "StartTimestampFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "EndTimestampFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "IsNewRefreshCheckedFieldNumber", (object) 7);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosRivenShopChangeInfoWrap._g_get_Descriptor));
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
        RivenShopChangeInfo o = new RivenShopChangeInfo();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<RivenShopChangeInfo>(L, 2))
        {
          RivenShopChangeInfo o = new RivenShopChangeInfo((RivenShopChangeInfo) objectTranslator.GetObject(L, 2, typeof (RivenShopChangeInfo)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.RivenShopChangeInfo constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RivenShopChangeInfo o = ((RivenShopChangeInfo) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      RivenShopChangeInfo csObj = (RivenShopChangeInfo) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<RivenShopChangeInfo>(L, 2))
        {
          RivenShopChangeInfo other = (RivenShopChangeInfo) objectTranslator.GetObject(L, 2, typeof (RivenShopChangeInfo));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.RivenShopChangeInfo.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((RivenShopChangeInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((RivenShopChangeInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((RivenShopChangeInfo) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((RivenShopChangeInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      RivenShopChangeInfo csObj = (RivenShopChangeInfo) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<RivenShopChangeInfo>(L, 2))
      {
        RivenShopChangeInfo other = (RivenShopChangeInfo) objectTranslator.GetObject(L, 2, typeof (RivenShopChangeInfo));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.RivenShopChangeInfo.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) RivenShopChangeInfo.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) RivenShopChangeInfo.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsOpening(IntPtr L)
  {
    try
    {
      RivenShopChangeInfo csObj = (RivenShopChangeInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsOpening);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CurrentSeason(IntPtr L)
  {
    try
    {
      RivenShopChangeInfo csObj = (RivenShopChangeInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CurrentSeason);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ThisSeasonProduct(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RivenShopChangeInfo csObj = (RivenShopChangeInfo) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ThisSeasonProduct);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NextSeasonProduct(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RivenShopChangeInfo csObj = (RivenShopChangeInfo) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.NextSeasonProduct);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StartTimestamp(IntPtr L)
  {
    try
    {
      RivenShopChangeInfo csObj = (RivenShopChangeInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.StartTimestamp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EndTimestamp(IntPtr L)
  {
    try
    {
      RivenShopChangeInfo csObj = (RivenShopChangeInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.EndTimestamp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsNewRefreshChecked(IntPtr L)
  {
    try
    {
      RivenShopChangeInfo csObj = (RivenShopChangeInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsNewRefreshChecked);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IsOpening(IntPtr L)
  {
    try
    {
      ((RivenShopChangeInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsOpening = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CurrentSeason(IntPtr L)
  {
    try
    {
      ((RivenShopChangeInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CurrentSeason = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_StartTimestamp(IntPtr L)
  {
    try
    {
      ((RivenShopChangeInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StartTimestamp = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EndTimestamp(IntPtr L)
  {
    try
    {
      ((RivenShopChangeInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EndTimestamp = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IsNewRefreshChecked(IntPtr L)
  {
    try
    {
      ((RivenShopChangeInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsNewRefreshChecked = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
