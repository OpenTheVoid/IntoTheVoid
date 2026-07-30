// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosSingleStageEventInfoWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosSingleStageEventInfoWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (SingleStageEventInfo);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 9, 8);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosSingleStageEventInfoWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosSingleStageEventInfoWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosSingleStageEventInfoWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosSingleStageEventInfoWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosSingleStageEventInfoWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosSingleStageEventInfoWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosSingleStageEventInfoWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "StageID", new lua_CSFunction(ProtosSingleStageEventInfoWrap._g_get_StageID));
    Utils.RegisterFunc(L, -2, "CurrentQuestID", new lua_CSFunction(ProtosSingleStageEventInfoWrap._g_get_CurrentQuestID));
    Utils.RegisterFunc(L, -2, "OpenNode", new lua_CSFunction(ProtosSingleStageEventInfoWrap._g_get_OpenNode));
    Utils.RegisterFunc(L, -2, "IsOpening", new lua_CSFunction(ProtosSingleStageEventInfoWrap._g_get_IsOpening));
    Utils.RegisterFunc(L, -2, "BeginTime", new lua_CSFunction(ProtosSingleStageEventInfoWrap._g_get_BeginTime));
    Utils.RegisterFunc(L, -2, "IsComplete", new lua_CSFunction(ProtosSingleStageEventInfoWrap._g_get_IsComplete));
    Utils.RegisterFunc(L, -2, "EndTime", new lua_CSFunction(ProtosSingleStageEventInfoWrap._g_get_EndTime));
    Utils.RegisterFunc(L, -2, "IsActive", new lua_CSFunction(ProtosSingleStageEventInfoWrap._g_get_IsActive));
    Utils.RegisterFunc(L, -2, "IsStageRun", new lua_CSFunction(ProtosSingleStageEventInfoWrap._g_get_IsStageRun));
    Utils.RegisterFunc(L, -1, "StageID", new lua_CSFunction(ProtosSingleStageEventInfoWrap._s_set_StageID));
    Utils.RegisterFunc(L, -1, "CurrentQuestID", new lua_CSFunction(ProtosSingleStageEventInfoWrap._s_set_CurrentQuestID));
    Utils.RegisterFunc(L, -1, "IsOpening", new lua_CSFunction(ProtosSingleStageEventInfoWrap._s_set_IsOpening));
    Utils.RegisterFunc(L, -1, "BeginTime", new lua_CSFunction(ProtosSingleStageEventInfoWrap._s_set_BeginTime));
    Utils.RegisterFunc(L, -1, "IsComplete", new lua_CSFunction(ProtosSingleStageEventInfoWrap._s_set_IsComplete));
    Utils.RegisterFunc(L, -1, "EndTime", new lua_CSFunction(ProtosSingleStageEventInfoWrap._s_set_EndTime));
    Utils.RegisterFunc(L, -1, "IsActive", new lua_CSFunction(ProtosSingleStageEventInfoWrap._s_set_IsActive));
    Utils.RegisterFunc(L, -1, "IsStageRun", new lua_CSFunction(ProtosSingleStageEventInfoWrap._s_set_IsStageRun));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosSingleStageEventInfoWrap.__CreateInstance), 10, 2, 0);
    Utils.RegisterObject(L, translator, -4, "StageIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "CurrentQuestIDFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "OpenNodeFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "IsOpeningFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "BeginTimeFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "IsCompleteFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "EndTimeFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "IsActiveFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "IsStageRunFieldNumber", (object) 9);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosSingleStageEventInfoWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosSingleStageEventInfoWrap._g_get_Descriptor));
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
        SingleStageEventInfo o = new SingleStageEventInfo();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<SingleStageEventInfo>(L, 2))
        {
          SingleStageEventInfo o = new SingleStageEventInfo((SingleStageEventInfo) objectTranslator.GetObject(L, 2, typeof (SingleStageEventInfo)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SingleStageEventInfo constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SingleStageEventInfo o = ((SingleStageEventInfo) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      SingleStageEventInfo csObj = (SingleStageEventInfo) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<SingleStageEventInfo>(L, 2))
        {
          SingleStageEventInfo other = (SingleStageEventInfo) objectTranslator.GetObject(L, 2, typeof (SingleStageEventInfo));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SingleStageEventInfo.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((SingleStageEventInfo) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      SingleStageEventInfo csObj = (SingleStageEventInfo) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<SingleStageEventInfo>(L, 2))
      {
        SingleStageEventInfo other = (SingleStageEventInfo) objectTranslator.GetObject(L, 2, typeof (SingleStageEventInfo));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SingleStageEventInfo.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) SingleStageEventInfo.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) SingleStageEventInfo.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StageID(IntPtr L)
  {
    try
    {
      SingleStageEventInfo csObj = (SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.StageID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CurrentQuestID(IntPtr L)
  {
    try
    {
      SingleStageEventInfo csObj = (SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CurrentQuestID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OpenNode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SingleStageEventInfo csObj = (SingleStageEventInfo) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.OpenNode);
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
      SingleStageEventInfo csObj = (SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsOpening);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BeginTime(IntPtr L)
  {
    try
    {
      SingleStageEventInfo csObj = (SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.BeginTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsComplete(IntPtr L)
  {
    try
    {
      SingleStageEventInfo csObj = (SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsComplete);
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
      SingleStageEventInfo csObj = (SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.EndTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsActive(IntPtr L)
  {
    try
    {
      SingleStageEventInfo csObj = (SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsActive);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsStageRun(IntPtr L)
  {
    try
    {
      SingleStageEventInfo csObj = (SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsStageRun);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_StageID(IntPtr L)
  {
    try
    {
      ((SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StageID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CurrentQuestID(IntPtr L)
  {
    try
    {
      ((SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CurrentQuestID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IsOpening(IntPtr L)
  {
    try
    {
      ((SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsOpening = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_BeginTime(IntPtr L)
  {
    try
    {
      ((SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BeginTime = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IsComplete(IntPtr L)
  {
    try
    {
      ((SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsComplete = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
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
      ((SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EndTime = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IsActive(IntPtr L)
  {
    try
    {
      ((SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsActive = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IsStageRun(IntPtr L)
  {
    try
    {
      ((SingleStageEventInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsStageRun = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
