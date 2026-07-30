// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosEventChangeInfoResponseWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosEventChangeInfoResponseWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (EventChangeInfoResponse);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 14, 7);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "IsOpening", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._g_get_IsOpening));
    Utils.RegisterFunc(L, -2, "EventID", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._g_get_EventID));
    Utils.RegisterFunc(L, -2, "QuestData", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._g_get_QuestData));
    Utils.RegisterFunc(L, -2, "NodeInfos", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._g_get_NodeInfos));
    Utils.RegisterFunc(L, -2, "EventList", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._g_get_EventList));
    Utils.RegisterFunc(L, -2, "InteractionStateList", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._g_get_InteractionStateList));
    Utils.RegisterFunc(L, -2, "StatData", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._g_get_StatData));
    Utils.RegisterFunc(L, -2, "SnakeInfo", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._g_get_SnakeInfo));
    Utils.RegisterFunc(L, -2, "AirEventInfo", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._g_get_AirEventInfo));
    Utils.RegisterFunc(L, -2, "StageEventInfo", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._g_get_StageEventInfo));
    Utils.RegisterFunc(L, -2, "RivenShopChangeInfo", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._g_get_RivenShopChangeInfo));
    Utils.RegisterFunc(L, -2, "MilestoneInfos", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._g_get_MilestoneInfos));
    Utils.RegisterFunc(L, -2, "BountyInfos", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._g_get_BountyInfos));
    Utils.RegisterFunc(L, -2, "SystemBoostInfo", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._g_get_SystemBoostInfo));
    Utils.RegisterFunc(L, -1, "IsOpening", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._s_set_IsOpening));
    Utils.RegisterFunc(L, -1, "EventID", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._s_set_EventID));
    Utils.RegisterFunc(L, -1, "SnakeInfo", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._s_set_SnakeInfo));
    Utils.RegisterFunc(L, -1, "AirEventInfo", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._s_set_AirEventInfo));
    Utils.RegisterFunc(L, -1, "StageEventInfo", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._s_set_StageEventInfo));
    Utils.RegisterFunc(L, -1, "RivenShopChangeInfo", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._s_set_RivenShopChangeInfo));
    Utils.RegisterFunc(L, -1, "SystemBoostInfo", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._s_set_SystemBoostInfo));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosEventChangeInfoResponseWrap.__CreateInstance), 15, 2, 0);
    Utils.RegisterObject(L, translator, -4, "IsOpeningFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "EventIDFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "QuestDataFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "NodeInfosFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "EventListFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "InteractionStateListFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "StatDataFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "SnakeInfoFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "AirEventInfoFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "StageEventInfoFieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "RivenShopChangeInfoFieldNumber", (object) 11);
    Utils.RegisterObject(L, translator, -4, "MilestoneInfosFieldNumber", (object) 12);
    Utils.RegisterObject(L, translator, -4, "BountyInfosFieldNumber", (object) 13);
    Utils.RegisterObject(L, translator, -4, "SystemBoostInfoFieldNumber", (object) 14);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosEventChangeInfoResponseWrap._g_get_Descriptor));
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
        EventChangeInfoResponse o = new EventChangeInfoResponse();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<EventChangeInfoResponse>(L, 2))
        {
          EventChangeInfoResponse o = new EventChangeInfoResponse((EventChangeInfoResponse) objectTranslator.GetObject(L, 2, typeof (EventChangeInfoResponse)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.EventChangeInfoResponse constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EventChangeInfoResponse o = ((EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      EventChangeInfoResponse csObj = (EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<EventChangeInfoResponse>(L, 2))
        {
          EventChangeInfoResponse other = (EventChangeInfoResponse) objectTranslator.GetObject(L, 2, typeof (EventChangeInfoResponse));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.EventChangeInfoResponse.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((EventChangeInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((EventChangeInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((EventChangeInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      EventChangeInfoResponse csObj = (EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<EventChangeInfoResponse>(L, 2))
      {
        EventChangeInfoResponse other = (EventChangeInfoResponse) objectTranslator.GetObject(L, 2, typeof (EventChangeInfoResponse));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.EventChangeInfoResponse.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) EventChangeInfoResponse.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) EventChangeInfoResponse.Descriptor);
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
      EventChangeInfoResponse csObj = (EventChangeInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsOpening);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EventID(IntPtr L)
  {
    try
    {
      EventChangeInfoResponse csObj = (EventChangeInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EventID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_QuestData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EventChangeInfoResponse csObj = (EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.QuestData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NodeInfos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EventChangeInfoResponse csObj = (EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.NodeInfos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EventList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EventChangeInfoResponse csObj = (EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EventList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InteractionStateList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EventChangeInfoResponse csObj = (EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.InteractionStateList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StatData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EventChangeInfoResponse csObj = (EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.StatData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SnakeInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EventChangeInfoResponse csObj = (EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SnakeInfo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AirEventInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EventChangeInfoResponse csObj = (EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AirEventInfo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StageEventInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EventChangeInfoResponse csObj = (EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.StageEventInfo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RivenShopChangeInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EventChangeInfoResponse csObj = (EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RivenShopChangeInfo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MilestoneInfos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EventChangeInfoResponse csObj = (EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.MilestoneInfos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BountyInfos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EventChangeInfoResponse csObj = (EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BountyInfos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SystemBoostInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EventChangeInfoResponse csObj = (EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SystemBoostInfo);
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
      ((EventChangeInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsOpening = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EventID(IntPtr L)
  {
    try
    {
      ((EventChangeInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EventID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SnakeInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1)).SnakeInfo = (SnakeNewYearInfo) objectTranslator.GetObject(L, 2, typeof (SnakeNewYearInfo));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AirEventInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1)).AirEventInfo = (AirEventInfo) objectTranslator.GetObject(L, 2, typeof (AirEventInfo));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_StageEventInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1)).StageEventInfo = (MultiStageEventInfo) objectTranslator.GetObject(L, 2, typeof (MultiStageEventInfo));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RivenShopChangeInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1)).RivenShopChangeInfo = (RivenShopChangeInfo) objectTranslator.GetObject(L, 2, typeof (RivenShopChangeInfo));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SystemBoostInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((EventChangeInfoResponse) objectTranslator.FastGetCSObj(L, 1)).SystemBoostInfo = (SystemBoostInfoResponse) objectTranslator.GetObject(L, 2, typeof (SystemBoostInfoResponse));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
