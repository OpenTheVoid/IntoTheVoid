// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosBasicUserInfoWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosBasicUserInfoWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (BasicUserInfo);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 13, 13);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosBasicUserInfoWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosBasicUserInfoWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosBasicUserInfoWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosBasicUserInfoWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosBasicUserInfoWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosBasicUserInfoWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosBasicUserInfoWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "UID", new lua_CSFunction(ProtosBasicUserInfoWrap._g_get_UID));
    Utils.RegisterFunc(L, -2, "Nickname", new lua_CSFunction(ProtosBasicUserInfoWrap._g_get_Nickname));
    Utils.RegisterFunc(L, -2, "AvatarID", new lua_CSFunction(ProtosBasicUserInfoWrap._g_get_AvatarID));
    Utils.RegisterFunc(L, -2, "AvatarFrameID", new lua_CSFunction(ProtosBasicUserInfoWrap._g_get_AvatarFrameID));
    Utils.RegisterFunc(L, -2, "LastLogoutTimestamp", new lua_CSFunction(ProtosBasicUserInfoWrap._g_get_LastLogoutTimestamp));
    Utils.RegisterFunc(L, -2, "RoadsRank", new lua_CSFunction(ProtosBasicUserInfoWrap._g_get_RoadsRank));
    Utils.RegisterFunc(L, -2, "Icon", new lua_CSFunction(ProtosBasicUserInfoWrap._g_get_Icon));
    Utils.RegisterFunc(L, -2, "IconFrame", new lua_CSFunction(ProtosBasicUserInfoWrap._g_get_IconFrame));
    Utils.RegisterFunc(L, -2, "IsInBlack", new lua_CSFunction(ProtosBasicUserInfoWrap._g_get_IsInBlack));
    Utils.RegisterFunc(L, -2, "MRLevel", new lua_CSFunction(ProtosBasicUserInfoWrap._g_get_MRLevel));
    Utils.RegisterFunc(L, -2, "InGameLevel", new lua_CSFunction(ProtosBasicUserInfoWrap._g_get_InGameLevel));
    Utils.RegisterFunc(L, -2, "TeamMemberNum", new lua_CSFunction(ProtosBasicUserInfoWrap._g_get_TeamMemberNum));
    Utils.RegisterFunc(L, -2, "Title", new lua_CSFunction(ProtosBasicUserInfoWrap._g_get_Title));
    Utils.RegisterFunc(L, -1, "UID", new lua_CSFunction(ProtosBasicUserInfoWrap._s_set_UID));
    Utils.RegisterFunc(L, -1, "Nickname", new lua_CSFunction(ProtosBasicUserInfoWrap._s_set_Nickname));
    Utils.RegisterFunc(L, -1, "AvatarID", new lua_CSFunction(ProtosBasicUserInfoWrap._s_set_AvatarID));
    Utils.RegisterFunc(L, -1, "AvatarFrameID", new lua_CSFunction(ProtosBasicUserInfoWrap._s_set_AvatarFrameID));
    Utils.RegisterFunc(L, -1, "LastLogoutTimestamp", new lua_CSFunction(ProtosBasicUserInfoWrap._s_set_LastLogoutTimestamp));
    Utils.RegisterFunc(L, -1, "RoadsRank", new lua_CSFunction(ProtosBasicUserInfoWrap._s_set_RoadsRank));
    Utils.RegisterFunc(L, -1, "Icon", new lua_CSFunction(ProtosBasicUserInfoWrap._s_set_Icon));
    Utils.RegisterFunc(L, -1, "IconFrame", new lua_CSFunction(ProtosBasicUserInfoWrap._s_set_IconFrame));
    Utils.RegisterFunc(L, -1, "IsInBlack", new lua_CSFunction(ProtosBasicUserInfoWrap._s_set_IsInBlack));
    Utils.RegisterFunc(L, -1, "MRLevel", new lua_CSFunction(ProtosBasicUserInfoWrap._s_set_MRLevel));
    Utils.RegisterFunc(L, -1, "InGameLevel", new lua_CSFunction(ProtosBasicUserInfoWrap._s_set_InGameLevel));
    Utils.RegisterFunc(L, -1, "TeamMemberNum", new lua_CSFunction(ProtosBasicUserInfoWrap._s_set_TeamMemberNum));
    Utils.RegisterFunc(L, -1, "Title", new lua_CSFunction(ProtosBasicUserInfoWrap._s_set_Title));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosBasicUserInfoWrap.__CreateInstance), 14, 2, 0);
    Utils.RegisterObject(L, translator, -4, "UIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "NicknameFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "AvatarIDFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "AvatarFrameIDFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "LastLogoutTimestampFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "RoadsRankFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "IconFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "IconFrameFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "IsInBlackFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "MRLevelFieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "InGameLevelFieldNumber", (object) 11);
    Utils.RegisterObject(L, translator, -4, "TeamMemberNumFieldNumber", (object) 12);
    Utils.RegisterObject(L, translator, -4, "TitleFieldNumber", (object) 13);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosBasicUserInfoWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosBasicUserInfoWrap._g_get_Descriptor));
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
        BasicUserInfo o = new BasicUserInfo();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<BasicUserInfo>(L, 2))
        {
          BasicUserInfo o = new BasicUserInfo((BasicUserInfo) objectTranslator.GetObject(L, 2, typeof (BasicUserInfo)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.BasicUserInfo constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BasicUserInfo o = ((BasicUserInfo) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      BasicUserInfo csObj = (BasicUserInfo) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<BasicUserInfo>(L, 2))
        {
          BasicUserInfo other = (BasicUserInfo) objectTranslator.GetObject(L, 2, typeof (BasicUserInfo));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.BasicUserInfo.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((BasicUserInfo) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      BasicUserInfo csObj = (BasicUserInfo) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<BasicUserInfo>(L, 2))
      {
        BasicUserInfo other = (BasicUserInfo) objectTranslator.GetObject(L, 2, typeof (BasicUserInfo));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.BasicUserInfo.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) BasicUserInfo.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) BasicUserInfo.Descriptor);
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
      BasicUserInfo csObj = (BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.UID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Nickname(IntPtr L)
  {
    try
    {
      BasicUserInfo csObj = (BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Nickname);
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
      BasicUserInfo csObj = (BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      BasicUserInfo csObj = (BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AvatarFrameID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LastLogoutTimestamp(IntPtr L)
  {
    try
    {
      BasicUserInfo csObj = (BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.LastLogoutTimestamp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoadsRank(IntPtr L)
  {
    try
    {
      BasicUserInfo csObj = (BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RoadsRank);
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
      BasicUserInfo csObj = (BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      BasicUserInfo csObj = (BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.IconFrame);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsInBlack(IntPtr L)
  {
    try
    {
      BasicUserInfo csObj = (BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsInBlack);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MRLevel(IntPtr L)
  {
    try
    {
      BasicUserInfo csObj = (BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MRLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InGameLevel(IntPtr L)
  {
    try
    {
      BasicUserInfo csObj = (BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.InGameLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TeamMemberNum(IntPtr L)
  {
    try
    {
      BasicUserInfo csObj = (BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TeamMemberNum);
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
      BasicUserInfo csObj = (BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Title);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UID(IntPtr L)
  {
    try
    {
      ((BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UID = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Nickname(IntPtr L)
  {
    try
    {
      ((BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Nickname = XLua.LuaDLL.Lua.lua_tostring(L, 2);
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
      ((BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AvatarID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AvatarFrameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LastLogoutTimestamp(IntPtr L)
  {
    try
    {
      ((BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LastLogoutTimestamp = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RoadsRank(IntPtr L)
  {
    try
    {
      ((BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RoadsRank = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Icon = XLua.LuaDLL.Lua.lua_tostring(L, 2);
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
      ((BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IconFrame = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IsInBlack(IntPtr L)
  {
    try
    {
      ((BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInBlack = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MRLevel(IntPtr L)
  {
    try
    {
      ((BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MRLevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_InGameLevel(IntPtr L)
  {
    try
    {
      ((BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InGameLevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TeamMemberNum(IntPtr L)
  {
    try
    {
      ((BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TeamMemberNum = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((BasicUserInfo) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Title = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
