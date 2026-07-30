// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosSendMessageRequestWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosSendMessageRequestWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (SendMessageRequest);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 5, 5);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosSendMessageRequestWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosSendMessageRequestWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosSendMessageRequestWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosSendMessageRequestWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosSendMessageRequestWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosSendMessageRequestWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosSendMessageRequestWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "Content", new lua_CSFunction(ProtosSendMessageRequestWrap._g_get_Content));
    Utils.RegisterFunc(L, -2, "Type", new lua_CSFunction(ProtosSendMessageRequestWrap._g_get_Type));
    Utils.RegisterFunc(L, -2, "TargetID", new lua_CSFunction(ProtosSendMessageRequestWrap._g_get_TargetID));
    Utils.RegisterFunc(L, -2, "RoomID", new lua_CSFunction(ProtosSendMessageRequestWrap._g_get_RoomID));
    Utils.RegisterFunc(L, -2, "TeamId", new lua_CSFunction(ProtosSendMessageRequestWrap._g_get_TeamId));
    Utils.RegisterFunc(L, -1, "Content", new lua_CSFunction(ProtosSendMessageRequestWrap._s_set_Content));
    Utils.RegisterFunc(L, -1, "Type", new lua_CSFunction(ProtosSendMessageRequestWrap._s_set_Type));
    Utils.RegisterFunc(L, -1, "TargetID", new lua_CSFunction(ProtosSendMessageRequestWrap._s_set_TargetID));
    Utils.RegisterFunc(L, -1, "RoomID", new lua_CSFunction(ProtosSendMessageRequestWrap._s_set_RoomID));
    Utils.RegisterFunc(L, -1, "TeamId", new lua_CSFunction(ProtosSendMessageRequestWrap._s_set_TeamId));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosSendMessageRequestWrap.__CreateInstance), 6, 2, 0);
    Utils.RegisterObject(L, translator, -4, "ContentFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "TypeFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "TargetIDFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "RoomIDFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "TeamIdFieldNumber", (object) 5);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosSendMessageRequestWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosSendMessageRequestWrap._g_get_Descriptor));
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
        SendMessageRequest o = new SendMessageRequest();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<SendMessageRequest>(L, 2))
        {
          SendMessageRequest o = new SendMessageRequest((SendMessageRequest) objectTranslator.GetObject(L, 2, typeof (SendMessageRequest)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SendMessageRequest constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SendMessageRequest o = ((SendMessageRequest) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      SendMessageRequest csObj = (SendMessageRequest) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<SendMessageRequest>(L, 2))
        {
          SendMessageRequest other = (SendMessageRequest) objectTranslator.GetObject(L, 2, typeof (SendMessageRequest));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SendMessageRequest.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((SendMessageRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((SendMessageRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((SendMessageRequest) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((SendMessageRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      SendMessageRequest csObj = (SendMessageRequest) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<SendMessageRequest>(L, 2))
      {
        SendMessageRequest other = (SendMessageRequest) objectTranslator.GetObject(L, 2, typeof (SendMessageRequest));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SendMessageRequest.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) SendMessageRequest.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) SendMessageRequest.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Content(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SendMessageRequest csObj = (SendMessageRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Content);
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
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SendMessageRequest csObj = (SendMessageRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Type);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TargetID(IntPtr L)
  {
    try
    {
      SendMessageRequest csObj = (SendMessageRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.TargetID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoomID(IntPtr L)
  {
    try
    {
      SendMessageRequest csObj = (SendMessageRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.RoomID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TeamId(IntPtr L)
  {
    try
    {
      SendMessageRequest csObj = (SendMessageRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.TeamId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Content(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SendMessageRequest) objectTranslator.FastGetCSObj(L, 1)).Content = (ByteString) objectTranslator.GetObject(L, 2, typeof (ByteString));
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
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SendMessageRequest csObj = (SendMessageRequest) objectTranslator.FastGetCSObj(L, 1);
      RoomType v;
      objectTranslator.Get<RoomType>(L, 2, out v);
      csObj.Type = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TargetID(IntPtr L)
  {
    try
    {
      ((SendMessageRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TargetID = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RoomID(IntPtr L)
  {
    try
    {
      ((SendMessageRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RoomID = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TeamId(IntPtr L)
  {
    try
    {
      ((SendMessageRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TeamId = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
