// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosGuildInfoWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosGuildInfoWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (GuildInfo);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 12, 12);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosGuildInfoWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosGuildInfoWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosGuildInfoWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosGuildInfoWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosGuildInfoWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosGuildInfoWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosGuildInfoWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "GuildID", new lua_CSFunction(ProtosGuildInfoWrap._g_get_GuildID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(ProtosGuildInfoWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "Icon", new lua_CSFunction(ProtosGuildInfoWrap._g_get_Icon));
    Utils.RegisterFunc(L, -2, "Notice", new lua_CSFunction(ProtosGuildInfoWrap._g_get_Notice));
    Utils.RegisterFunc(L, -2, "Content", new lua_CSFunction(ProtosGuildInfoWrap._g_get_Content));
    Utils.RegisterFunc(L, -2, "JoinType", new lua_CSFunction(ProtosGuildInfoWrap._g_get_JoinType));
    Utils.RegisterFunc(L, -2, "Policy", new lua_CSFunction(ProtosGuildInfoWrap._g_get_Policy));
    Utils.RegisterFunc(L, -2, "Scale", new lua_CSFunction(ProtosGuildInfoWrap._g_get_Scale));
    Utils.RegisterFunc(L, -2, "LeaderFirst", new lua_CSFunction(ProtosGuildInfoWrap._g_get_LeaderFirst));
    Utils.RegisterFunc(L, -2, "MemberNum", new lua_CSFunction(ProtosGuildInfoWrap._g_get_MemberNum));
    Utils.RegisterFunc(L, -2, "SueTime", new lua_CSFunction(ProtosGuildInfoWrap._g_get_SueTime));
    Utils.RegisterFunc(L, -2, "CreateTime", new lua_CSFunction(ProtosGuildInfoWrap._g_get_CreateTime));
    Utils.RegisterFunc(L, -1, "GuildID", new lua_CSFunction(ProtosGuildInfoWrap._s_set_GuildID));
    Utils.RegisterFunc(L, -1, "Name", new lua_CSFunction(ProtosGuildInfoWrap._s_set_Name));
    Utils.RegisterFunc(L, -1, "Icon", new lua_CSFunction(ProtosGuildInfoWrap._s_set_Icon));
    Utils.RegisterFunc(L, -1, "Notice", new lua_CSFunction(ProtosGuildInfoWrap._s_set_Notice));
    Utils.RegisterFunc(L, -1, "Content", new lua_CSFunction(ProtosGuildInfoWrap._s_set_Content));
    Utils.RegisterFunc(L, -1, "JoinType", new lua_CSFunction(ProtosGuildInfoWrap._s_set_JoinType));
    Utils.RegisterFunc(L, -1, "Policy", new lua_CSFunction(ProtosGuildInfoWrap._s_set_Policy));
    Utils.RegisterFunc(L, -1, "Scale", new lua_CSFunction(ProtosGuildInfoWrap._s_set_Scale));
    Utils.RegisterFunc(L, -1, "LeaderFirst", new lua_CSFunction(ProtosGuildInfoWrap._s_set_LeaderFirst));
    Utils.RegisterFunc(L, -1, "MemberNum", new lua_CSFunction(ProtosGuildInfoWrap._s_set_MemberNum));
    Utils.RegisterFunc(L, -1, "SueTime", new lua_CSFunction(ProtosGuildInfoWrap._s_set_SueTime));
    Utils.RegisterFunc(L, -1, "CreateTime", new lua_CSFunction(ProtosGuildInfoWrap._s_set_CreateTime));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosGuildInfoWrap.__CreateInstance), 13, 2, 0);
    Utils.RegisterObject(L, translator, -4, "GuildIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "NameFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "IconFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "NoticeFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "ContentFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "JoinTypeFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "PolicyFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "ScaleFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "LeaderFirstFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "MemberNumFieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "SueTimeFieldNumber", (object) 11);
    Utils.RegisterObject(L, translator, -4, "CreateTimeFieldNumber", (object) 12);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosGuildInfoWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosGuildInfoWrap._g_get_Descriptor));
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
        GuildInfo o = new GuildInfo();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<GuildInfo>(L, 2))
        {
          GuildInfo o = new GuildInfo((GuildInfo) objectTranslator.GetObject(L, 2, typeof (GuildInfo)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.GuildInfo constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildInfo o = ((GuildInfo) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      GuildInfo csObj = (GuildInfo) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<GuildInfo>(L, 2))
        {
          GuildInfo other = (GuildInfo) objectTranslator.GetObject(L, 2, typeof (GuildInfo));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.GuildInfo.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((GuildInfo) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      GuildInfo csObj = (GuildInfo) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<GuildInfo>(L, 2))
      {
        GuildInfo other = (GuildInfo) objectTranslator.GetObject(L, 2, typeof (GuildInfo));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.GuildInfo.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) GuildInfo.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) GuildInfo.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildID(IntPtr L)
  {
    try
    {
      GuildInfo csObj = (GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GuildID);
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
      GuildInfo csObj = (GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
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
      GuildInfo csObj = (GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Icon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Notice(IntPtr L)
  {
    try
    {
      GuildInfo csObj = (GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Notice);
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
      GuildInfo csObj = (GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Content);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_JoinType(IntPtr L)
  {
    try
    {
      GuildInfo csObj = (GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.JoinType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Policy(IntPtr L)
  {
    try
    {
      GuildInfo csObj = (GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Policy);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Scale(IntPtr L)
  {
    try
    {
      GuildInfo csObj = (GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Scale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LeaderFirst(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildInfo csObj = (GuildInfo) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.LeaderFirst);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MemberNum(IntPtr L)
  {
    try
    {
      GuildInfo csObj = (GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MemberNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SueTime(IntPtr L)
  {
    try
    {
      GuildInfo csObj = (GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.SueTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CreateTime(IntPtr L)
  {
    try
    {
      GuildInfo csObj = (GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.CreateTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GuildID(IntPtr L)
  {
    try
    {
      ((GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GuildID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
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
      ((GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Icon = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Notice(IntPtr L)
  {
    try
    {
      ((GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Notice = XLua.LuaDLL.Lua.lua_tostring(L, 2);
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
      ((GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Content = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_JoinType(IntPtr L)
  {
    try
    {
      ((GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).JoinType = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Policy(IntPtr L)
  {
    try
    {
      ((GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Policy = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Scale(IntPtr L)
  {
    try
    {
      ((GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Scale = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LeaderFirst(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((GuildInfo) objectTranslator.FastGetCSObj(L, 1)).LeaderFirst = (GuildMember) objectTranslator.GetObject(L, 2, typeof (GuildMember));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MemberNum(IntPtr L)
  {
    try
    {
      ((GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MemberNum = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SueTime(IntPtr L)
  {
    try
    {
      ((GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SueTime = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CreateTime(IntPtr L)
  {
    try
    {
      ((GuildInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CreateTime = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
