// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosChatMessageWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosChatMessageWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ChatMessage);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 13, 13);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosChatMessageWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosChatMessageWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosChatMessageWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosChatMessageWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosChatMessageWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosChatMessageWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosChatMessageWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "RoomID", new lua_CSFunction(ProtosChatMessageWrap._g_get_RoomID));
    Utils.RegisterFunc(L, -2, "Content", new lua_CSFunction(ProtosChatMessageWrap._g_get_Content));
    Utils.RegisterFunc(L, -2, "Timestamp", new lua_CSFunction(ProtosChatMessageWrap._g_get_Timestamp));
    Utils.RegisterFunc(L, -2, "UID", new lua_CSFunction(ProtosChatMessageWrap._g_get_UID));
    Utils.RegisterFunc(L, -2, "SenderNickname", new lua_CSFunction(ProtosChatMessageWrap._g_get_SenderNickname));
    Utils.RegisterFunc(L, -2, "AvatarID", new lua_CSFunction(ProtosChatMessageWrap._g_get_AvatarID));
    Utils.RegisterFunc(L, -2, "AvatarFrameID", new lua_CSFunction(ProtosChatMessageWrap._g_get_AvatarFrameID));
    Utils.RegisterFunc(L, -2, "MessageID", new lua_CSFunction(ProtosChatMessageWrap._g_get_MessageID));
    Utils.RegisterFunc(L, -2, "Type", new lua_CSFunction(ProtosChatMessageWrap._g_get_Type));
    Utils.RegisterFunc(L, -2, "Icon", new lua_CSFunction(ProtosChatMessageWrap._g_get_Icon));
    Utils.RegisterFunc(L, -2, "IconFrame", new lua_CSFunction(ProtosChatMessageWrap._g_get_IconFrame));
    Utils.RegisterFunc(L, -2, "TeamId", new lua_CSFunction(ProtosChatMessageWrap._g_get_TeamId));
    Utils.RegisterFunc(L, -2, "Title", new lua_CSFunction(ProtosChatMessageWrap._g_get_Title));
    Utils.RegisterFunc(L, -1, "RoomID", new lua_CSFunction(ProtosChatMessageWrap._s_set_RoomID));
    Utils.RegisterFunc(L, -1, "Content", new lua_CSFunction(ProtosChatMessageWrap._s_set_Content));
    Utils.RegisterFunc(L, -1, "Timestamp", new lua_CSFunction(ProtosChatMessageWrap._s_set_Timestamp));
    Utils.RegisterFunc(L, -1, "UID", new lua_CSFunction(ProtosChatMessageWrap._s_set_UID));
    Utils.RegisterFunc(L, -1, "SenderNickname", new lua_CSFunction(ProtosChatMessageWrap._s_set_SenderNickname));
    Utils.RegisterFunc(L, -1, "AvatarID", new lua_CSFunction(ProtosChatMessageWrap._s_set_AvatarID));
    Utils.RegisterFunc(L, -1, "AvatarFrameID", new lua_CSFunction(ProtosChatMessageWrap._s_set_AvatarFrameID));
    Utils.RegisterFunc(L, -1, "MessageID", new lua_CSFunction(ProtosChatMessageWrap._s_set_MessageID));
    Utils.RegisterFunc(L, -1, "Type", new lua_CSFunction(ProtosChatMessageWrap._s_set_Type));
    Utils.RegisterFunc(L, -1, "Icon", new lua_CSFunction(ProtosChatMessageWrap._s_set_Icon));
    Utils.RegisterFunc(L, -1, "IconFrame", new lua_CSFunction(ProtosChatMessageWrap._s_set_IconFrame));
    Utils.RegisterFunc(L, -1, "TeamId", new lua_CSFunction(ProtosChatMessageWrap._s_set_TeamId));
    Utils.RegisterFunc(L, -1, "Title", new lua_CSFunction(ProtosChatMessageWrap._s_set_Title));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosChatMessageWrap.__CreateInstance), 14, 2, 0);
    Utils.RegisterObject(L, translator, -4, "RoomIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "ContentFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "TimestampFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "UIDFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "SenderNicknameFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "AvatarIDFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "AvatarFrameIDFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "MessageIDFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "TypeFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "IconFieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "IconFrameFieldNumber", (object) 11);
    Utils.RegisterObject(L, translator, -4, "TeamIdFieldNumber", (object) 12);
    Utils.RegisterObject(L, translator, -4, "TitleFieldNumber", (object) 13);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosChatMessageWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosChatMessageWrap._g_get_Descriptor));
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
        ChatMessage o = new ChatMessage();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<ChatMessage>(L, 2))
        {
          ChatMessage o = new ChatMessage((ChatMessage) objectTranslator.GetObject(L, 2, typeof (ChatMessage)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.ChatMessage constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ChatMessage o = ((ChatMessage) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      ChatMessage csObj = (ChatMessage) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<ChatMessage>(L, 2))
        {
          ChatMessage other = (ChatMessage) objectTranslator.GetObject(L, 2, typeof (ChatMessage));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.ChatMessage.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((ChatMessage) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      ChatMessage csObj = (ChatMessage) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<ChatMessage>(L, 2))
      {
        ChatMessage other = (ChatMessage) objectTranslator.GetObject(L, 2, typeof (ChatMessage));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.ChatMessage.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) ChatMessage.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) ChatMessage.Descriptor);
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
      ChatMessage csObj = (ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.RoomID);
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
      ChatMessage csObj = (ChatMessage) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Content);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Timestamp(IntPtr L)
  {
    try
    {
      ChatMessage csObj = (ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.Timestamp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UID(IntPtr L)
  {
    try
    {
      ChatMessage csObj = (ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.UID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SenderNickname(IntPtr L)
  {
    try
    {
      ChatMessage csObj = (ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.SenderNickname);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AvatarID(IntPtr L)
  {
    try
    {
      ChatMessage csObj = (ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AvatarID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AvatarFrameID(IntPtr L)
  {
    try
    {
      ChatMessage csObj = (ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AvatarFrameID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MessageID(IntPtr L)
  {
    try
    {
      ChatMessage csObj = (ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.MessageID);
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
      ChatMessage csObj = (ChatMessage) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Type);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Icon(IntPtr L)
  {
    try
    {
      ChatMessage csObj = (ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Icon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IconFrame(IntPtr L)
  {
    try
    {
      ChatMessage csObj = (ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.IconFrame);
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
      ChatMessage csObj = (ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.TeamId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Title(IntPtr L)
  {
    try
    {
      ChatMessage csObj = (ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Title);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RoomID(IntPtr L)
  {
    try
    {
      ((ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RoomID = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Content(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ChatMessage) objectTranslator.FastGetCSObj(L, 1)).Content = (ByteString) objectTranslator.GetObject(L, 2, typeof (ByteString));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Timestamp(IntPtr L)
  {
    try
    {
      ((ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Timestamp = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UID(IntPtr L)
  {
    try
    {
      ((ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UID = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SenderNickname(IntPtr L)
  {
    try
    {
      ((ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SenderNickname = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AvatarID(IntPtr L)
  {
    try
    {
      ((ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AvatarID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AvatarFrameID(IntPtr L)
  {
    try
    {
      ((ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AvatarFrameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MessageID(IntPtr L)
  {
    try
    {
      ((ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MessageID = XLua.LuaDLL.Lua.lua_toint64(L, 2);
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
      ChatMessage csObj = (ChatMessage) objectTranslator.FastGetCSObj(L, 1);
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
  private static int _s_set_Icon(IntPtr L)
  {
    try
    {
      ((ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Icon = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IconFrame(IntPtr L)
  {
    try
    {
      ((ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IconFrame = XLua.LuaDLL.Lua.lua_tostring(L, 2);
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
      ((ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TeamId = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Title(IntPtr L)
  {
    try
    {
      ((ChatMessage) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Title = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
