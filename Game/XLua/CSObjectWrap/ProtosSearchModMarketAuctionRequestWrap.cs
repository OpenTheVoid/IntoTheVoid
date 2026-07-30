// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosSearchModMarketAuctionRequestWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosSearchModMarketAuctionRequestWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (SearchModMarketAuctionRequest);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 13, 8);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "Page", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._g_get_Page));
    Utils.RegisterFunc(L, -2, "ModItemIDs", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._g_get_ModItemIDs));
    Utils.RegisterFunc(L, -2, "Polarities", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._g_get_Polarities));
    Utils.RegisterFunc(L, -2, "RivenType", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._g_get_RivenType));
    Utils.RegisterFunc(L, -2, "PositiveAttributeIDs", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._g_get_PositiveAttributeIDs));
    Utils.RegisterFunc(L, -2, "NegativeAttributeIDs", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._g_get_NegativeAttributeIDs));
    Utils.RegisterFunc(L, -2, "CastCountMin", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._g_get_CastCountMin));
    Utils.RegisterFunc(L, -2, "CastCountMax", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._g_get_CastCountMax));
    Utils.RegisterFunc(L, -2, "IsFullRank", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._g_get_IsFullRank));
    Utils.RegisterFunc(L, -2, "Status", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._g_get_Status));
    Utils.RegisterFunc(L, -2, "MrMeetOnly", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._g_get_MrMeetOnly));
    Utils.RegisterFunc(L, -2, "SortKey", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._g_get_SortKey));
    Utils.RegisterFunc(L, -2, "Desc", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._g_get_Desc));
    Utils.RegisterFunc(L, -1, "Page", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._s_set_Page));
    Utils.RegisterFunc(L, -1, "CastCountMin", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._s_set_CastCountMin));
    Utils.RegisterFunc(L, -1, "CastCountMax", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._s_set_CastCountMax));
    Utils.RegisterFunc(L, -1, "IsFullRank", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._s_set_IsFullRank));
    Utils.RegisterFunc(L, -1, "Status", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._s_set_Status));
    Utils.RegisterFunc(L, -1, "MrMeetOnly", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._s_set_MrMeetOnly));
    Utils.RegisterFunc(L, -1, "SortKey", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._s_set_SortKey));
    Utils.RegisterFunc(L, -1, "Desc", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._s_set_Desc));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap.__CreateInstance), 14, 2, 0);
    Utils.RegisterObject(L, translator, -4, "PageFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "ModItemIDsFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "PolaritiesFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "RivenTypeFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "PositiveAttributeIDsFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "NegativeAttributeIDsFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "CastCountMinFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "CastCountMaxFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "IsFullRankFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "StatusFieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "MrMeetOnlyFieldNumber", (object) 11);
    Utils.RegisterObject(L, translator, -4, "SortKeyFieldNumber", (object) 12);
    Utils.RegisterObject(L, translator, -4, "DescFieldNumber", (object) 13);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosSearchModMarketAuctionRequestWrap._g_get_Descriptor));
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
        SearchModMarketAuctionRequest o = new SearchModMarketAuctionRequest();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<SearchModMarketAuctionRequest>(L, 2))
        {
          SearchModMarketAuctionRequest o = new SearchModMarketAuctionRequest((SearchModMarketAuctionRequest) objectTranslator.GetObject(L, 2, typeof (SearchModMarketAuctionRequest)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SearchModMarketAuctionRequest constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SearchModMarketAuctionRequest o = ((SearchModMarketAuctionRequest) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      SearchModMarketAuctionRequest csObj = (SearchModMarketAuctionRequest) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<SearchModMarketAuctionRequest>(L, 2))
        {
          SearchModMarketAuctionRequest other = (SearchModMarketAuctionRequest) objectTranslator.GetObject(L, 2, typeof (SearchModMarketAuctionRequest));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SearchModMarketAuctionRequest.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((SearchModMarketAuctionRequest) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      SearchModMarketAuctionRequest csObj = (SearchModMarketAuctionRequest) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<SearchModMarketAuctionRequest>(L, 2))
      {
        SearchModMarketAuctionRequest other = (SearchModMarketAuctionRequest) objectTranslator.GetObject(L, 2, typeof (SearchModMarketAuctionRequest));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SearchModMarketAuctionRequest.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) SearchModMarketAuctionRequest.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) SearchModMarketAuctionRequest.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Page(IntPtr L)
  {
    try
    {
      SearchModMarketAuctionRequest csObj = (SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Page);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModItemIDs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SearchModMarketAuctionRequest csObj = (SearchModMarketAuctionRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModItemIDs);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Polarities(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SearchModMarketAuctionRequest csObj = (SearchModMarketAuctionRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Polarities);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RivenType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SearchModMarketAuctionRequest csObj = (SearchModMarketAuctionRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RivenType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PositiveAttributeIDs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SearchModMarketAuctionRequest csObj = (SearchModMarketAuctionRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PositiveAttributeIDs);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NegativeAttributeIDs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SearchModMarketAuctionRequest csObj = (SearchModMarketAuctionRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.NegativeAttributeIDs);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CastCountMin(IntPtr L)
  {
    try
    {
      SearchModMarketAuctionRequest csObj = (SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CastCountMin);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CastCountMax(IntPtr L)
  {
    try
    {
      SearchModMarketAuctionRequest csObj = (SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CastCountMax);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsFullRank(IntPtr L)
  {
    try
    {
      SearchModMarketAuctionRequest csObj = (SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsFullRank);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Status(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SearchModMarketAuctionRequest csObj = (SearchModMarketAuctionRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Status);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MrMeetOnly(IntPtr L)
  {
    try
    {
      SearchModMarketAuctionRequest csObj = (SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.MrMeetOnly);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SortKey(IntPtr L)
  {
    try
    {
      SearchModMarketAuctionRequest csObj = (SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SortKey);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Desc(IntPtr L)
  {
    try
    {
      SearchModMarketAuctionRequest csObj = (SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.Desc);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Page(IntPtr L)
  {
    try
    {
      ((SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Page = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CastCountMin(IntPtr L)
  {
    try
    {
      ((SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CastCountMin = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CastCountMax(IntPtr L)
  {
    try
    {
      ((SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CastCountMax = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IsFullRank(IntPtr L)
  {
    try
    {
      ((SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsFullRank = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Status(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SearchModMarketAuctionRequest csObj = (SearchModMarketAuctionRequest) objectTranslator.FastGetCSObj(L, 1);
      AuctionStatus v;
      objectTranslator.Get<AuctionStatus>(L, 2, out v);
      csObj.Status = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MrMeetOnly(IntPtr L)
  {
    try
    {
      ((SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MrMeetOnly = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SortKey(IntPtr L)
  {
    try
    {
      ((SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SortKey = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Desc(IntPtr L)
  {
    try
    {
      ((SearchModMarketAuctionRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Desc = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
