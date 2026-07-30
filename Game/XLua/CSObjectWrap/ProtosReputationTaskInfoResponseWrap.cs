// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosReputationTaskInfoResponseWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosReputationTaskInfoResponseWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ReputationTaskInfoResponse);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 8, 4);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "RefreshTimestamp", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._g_get_RefreshTimestamp));
    Utils.RegisterFunc(L, -2, "TagInfo", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._g_get_TagInfo));
    Utils.RegisterFunc(L, -2, "FinishedTaskIDs", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._g_get_FinishedTaskIDs));
    Utils.RegisterFunc(L, -2, "TaskIDs", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._g_get_TaskIDs));
    Utils.RegisterFunc(L, -2, "BindReputationType", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._g_get_BindReputationType));
    Utils.RegisterFunc(L, -2, "TaskReputationGain", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._g_get_TaskReputationGain));
    Utils.RegisterFunc(L, -2, "MRReputationGain", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._g_get_MRReputationGain));
    Utils.RegisterFunc(L, -2, "ReputationInfos", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._g_get_ReputationInfos));
    Utils.RegisterFunc(L, -1, "RefreshTimestamp", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._s_set_RefreshTimestamp));
    Utils.RegisterFunc(L, -1, "BindReputationType", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._s_set_BindReputationType));
    Utils.RegisterFunc(L, -1, "TaskReputationGain", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._s_set_TaskReputationGain));
    Utils.RegisterFunc(L, -1, "MRReputationGain", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._s_set_MRReputationGain));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosReputationTaskInfoResponseWrap.__CreateInstance), 9, 2, 0);
    Utils.RegisterObject(L, translator, -4, "RefreshTimestampFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "TagInfoFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "FinishedTaskIDsFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "TaskIDsFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "BindReputationTypeFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "TaskReputationGainFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "MRReputationGainFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "ReputationInfosFieldNumber", (object) 8);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosReputationTaskInfoResponseWrap._g_get_Descriptor));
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
        ReputationTaskInfoResponse o = new ReputationTaskInfoResponse();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<ReputationTaskInfoResponse>(L, 2))
        {
          ReputationTaskInfoResponse o = new ReputationTaskInfoResponse((ReputationTaskInfoResponse) objectTranslator.GetObject(L, 2, typeof (ReputationTaskInfoResponse)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.ReputationTaskInfoResponse constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReputationTaskInfoResponse o = ((ReputationTaskInfoResponse) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      ReputationTaskInfoResponse csObj = (ReputationTaskInfoResponse) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<ReputationTaskInfoResponse>(L, 2))
        {
          ReputationTaskInfoResponse other = (ReputationTaskInfoResponse) objectTranslator.GetObject(L, 2, typeof (ReputationTaskInfoResponse));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.ReputationTaskInfoResponse.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((ReputationTaskInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((ReputationTaskInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((ReputationTaskInfoResponse) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((ReputationTaskInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      ReputationTaskInfoResponse csObj = (ReputationTaskInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<ReputationTaskInfoResponse>(L, 2))
      {
        ReputationTaskInfoResponse other = (ReputationTaskInfoResponse) objectTranslator.GetObject(L, 2, typeof (ReputationTaskInfoResponse));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.ReputationTaskInfoResponse.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) ReputationTaskInfoResponse.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) ReputationTaskInfoResponse.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RefreshTimestamp(IntPtr L)
  {
    try
    {
      ReputationTaskInfoResponse csObj = (ReputationTaskInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.RefreshTimestamp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TagInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReputationTaskInfoResponse csObj = (ReputationTaskInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TagInfo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FinishedTaskIDs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReputationTaskInfoResponse csObj = (ReputationTaskInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FinishedTaskIDs);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TaskIDs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReputationTaskInfoResponse csObj = (ReputationTaskInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TaskIDs);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BindReputationType(IntPtr L)
  {
    try
    {
      ReputationTaskInfoResponse csObj = (ReputationTaskInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BindReputationType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TaskReputationGain(IntPtr L)
  {
    try
    {
      ReputationTaskInfoResponse csObj = (ReputationTaskInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TaskReputationGain);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MRReputationGain(IntPtr L)
  {
    try
    {
      ReputationTaskInfoResponse csObj = (ReputationTaskInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MRReputationGain);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ReputationInfos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReputationTaskInfoResponse csObj = (ReputationTaskInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ReputationInfos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RefreshTimestamp(IntPtr L)
  {
    try
    {
      ((ReputationTaskInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshTimestamp = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_BindReputationType(IntPtr L)
  {
    try
    {
      ((ReputationTaskInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BindReputationType = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TaskReputationGain(IntPtr L)
  {
    try
    {
      ((ReputationTaskInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TaskReputationGain = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MRReputationGain(IntPtr L)
  {
    try
    {
      ((ReputationTaskInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MRReputationGain = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
