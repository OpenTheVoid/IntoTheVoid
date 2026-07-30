// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosGetProfileResponseWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosGetProfileResponseWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (GetProfileResponse);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 19, 19);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosGetProfileResponseWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosGetProfileResponseWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosGetProfileResponseWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosGetProfileResponseWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosGetProfileResponseWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosGetProfileResponseWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosGetProfileResponseWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "UID", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_UID));
    Utils.RegisterFunc(L, -2, "MR", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_MR));
    Utils.RegisterFunc(L, -2, "Exp", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_Exp));
    Utils.RegisterFunc(L, -2, "Nickname", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_Nickname));
    Utils.RegisterFunc(L, -2, "EquipmentCount", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_EquipmentCount));
    Utils.RegisterFunc(L, -2, "ModCount", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_ModCount));
    Utils.RegisterFunc(L, -2, "AvatarID", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_AvatarID));
    Utils.RegisterFunc(L, -2, "AvatarFrameID", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_AvatarFrameID));
    Utils.RegisterFunc(L, -2, "ProfileCharacter", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_ProfileCharacter));
    Utils.RegisterFunc(L, -2, "Introduce", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_Introduce));
    Utils.RegisterFunc(L, -2, "Icon", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_Icon));
    Utils.RegisterFunc(L, -2, "IconFrame", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_IconFrame));
    Utils.RegisterFunc(L, -2, "Theme", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_Theme));
    Utils.RegisterFunc(L, -2, "RR", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_RR));
    Utils.RegisterFunc(L, -2, "GuildID", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_GuildID));
    Utils.RegisterFunc(L, -2, "GuildName", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_GuildName));
    Utils.RegisterFunc(L, -2, "TeamMemberCount", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_TeamMemberCount));
    Utils.RegisterFunc(L, -2, "Position", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_Position));
    Utils.RegisterFunc(L, -2, "Title", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_Title));
    Utils.RegisterFunc(L, -1, "UID", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_UID));
    Utils.RegisterFunc(L, -1, "MR", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_MR));
    Utils.RegisterFunc(L, -1, "Exp", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_Exp));
    Utils.RegisterFunc(L, -1, "Nickname", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_Nickname));
    Utils.RegisterFunc(L, -1, "EquipmentCount", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_EquipmentCount));
    Utils.RegisterFunc(L, -1, "ModCount", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_ModCount));
    Utils.RegisterFunc(L, -1, "AvatarID", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_AvatarID));
    Utils.RegisterFunc(L, -1, "AvatarFrameID", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_AvatarFrameID));
    Utils.RegisterFunc(L, -1, "ProfileCharacter", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_ProfileCharacter));
    Utils.RegisterFunc(L, -1, "Introduce", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_Introduce));
    Utils.RegisterFunc(L, -1, "Icon", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_Icon));
    Utils.RegisterFunc(L, -1, "IconFrame", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_IconFrame));
    Utils.RegisterFunc(L, -1, "Theme", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_Theme));
    Utils.RegisterFunc(L, -1, "RR", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_RR));
    Utils.RegisterFunc(L, -1, "GuildID", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_GuildID));
    Utils.RegisterFunc(L, -1, "GuildName", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_GuildName));
    Utils.RegisterFunc(L, -1, "TeamMemberCount", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_TeamMemberCount));
    Utils.RegisterFunc(L, -1, "Position", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_Position));
    Utils.RegisterFunc(L, -1, "Title", new lua_CSFunction(ProtosGetProfileResponseWrap._s_set_Title));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosGetProfileResponseWrap.__CreateInstance), 20, 2, 0);
    Utils.RegisterObject(L, translator, -4, "UIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "MRFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "ExpFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "NicknameFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "EquipmentCountFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "ModCountFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "AvatarIDFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "AvatarFrameIDFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "ProfileCharacterFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "IntroduceFieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "IconFieldNumber", (object) 11);
    Utils.RegisterObject(L, translator, -4, "IconFrameFieldNumber", (object) 12);
    Utils.RegisterObject(L, translator, -4, "ThemeFieldNumber", (object) 13);
    Utils.RegisterObject(L, translator, -4, "RRFieldNumber", (object) 14);
    Utils.RegisterObject(L, translator, -4, "GuildIDFieldNumber", (object) 15);
    Utils.RegisterObject(L, translator, -4, "GuildNameFieldNumber", (object) 16 /*0x10*/);
    Utils.RegisterObject(L, translator, -4, "TeamMemberCountFieldNumber", (object) 17);
    Utils.RegisterObject(L, translator, -4, "PositionFieldNumber", (object) 18);
    Utils.RegisterObject(L, translator, -4, "TitleFieldNumber", (object) 19);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosGetProfileResponseWrap._g_get_Descriptor));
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
        GetProfileResponse o = new GetProfileResponse();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<GetProfileResponse>(L, 2))
        {
          GetProfileResponse o = new GetProfileResponse((GetProfileResponse) objectTranslator.GetObject(L, 2, typeof (GetProfileResponse)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.GetProfileResponse constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GetProfileResponse o = ((GetProfileResponse) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      GetProfileResponse csObj = (GetProfileResponse) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<GetProfileResponse>(L, 2))
        {
          GetProfileResponse other = (GetProfileResponse) objectTranslator.GetObject(L, 2, typeof (GetProfileResponse));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.GetProfileResponse.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((GetProfileResponse) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      GetProfileResponse csObj = (GetProfileResponse) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<GetProfileResponse>(L, 2))
      {
        GetProfileResponse other = (GetProfileResponse) objectTranslator.GetObject(L, 2, typeof (GetProfileResponse));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.GetProfileResponse.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) GetProfileResponse.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) GetProfileResponse.Descriptor);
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
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.UID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MR(IntPtr L)
  {
    try
    {
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MR);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Exp(IntPtr L)
  {
    try
    {
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Exp);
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
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Nickname);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EquipmentCount(IntPtr L)
  {
    try
    {
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EquipmentCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModCount(IntPtr L)
  {
    try
    {
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModCount);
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
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AvatarFrameID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ProfileCharacter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GetProfileResponse csObj = (GetProfileResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ProfileCharacter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Introduce(IntPtr L)
  {
    try
    {
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Introduce);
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
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.IconFrame);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Theme(IntPtr L)
  {
    try
    {
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Theme);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RR(IntPtr L)
  {
    try
    {
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RR);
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
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GuildID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildName(IntPtr L)
  {
    try
    {
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.GuildName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TeamMemberCount(IntPtr L)
  {
    try
    {
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TeamMemberCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Position(IntPtr L)
  {
    try
    {
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Position);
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
      GetProfileResponse csObj = (GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UID = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MR(IntPtr L)
  {
    try
    {
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MR = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Exp(IntPtr L)
  {
    try
    {
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Exp = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Nickname = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EquipmentCount(IntPtr L)
  {
    try
    {
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EquipmentCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ModCount(IntPtr L)
  {
    try
    {
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ModCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AvatarID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AvatarFrameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ProfileCharacter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((GetProfileResponse) objectTranslator.FastGetCSObj(L, 1)).ProfileCharacter = (ProfileCharacter) objectTranslator.GetObject(L, 2, typeof (ProfileCharacter));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Introduce(IntPtr L)
  {
    try
    {
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Introduce = XLua.LuaDLL.Lua.lua_tostring(L, 2);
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
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Icon = XLua.LuaDLL.Lua.lua_tostring(L, 2);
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
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IconFrame = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Theme(IntPtr L)
  {
    try
    {
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Theme = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RR(IntPtr L)
  {
    try
    {
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RR = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GuildID(IntPtr L)
  {
    try
    {
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GuildID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GuildName(IntPtr L)
  {
    try
    {
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GuildName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TeamMemberCount(IntPtr L)
  {
    try
    {
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TeamMemberCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Position(IntPtr L)
  {
    try
    {
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Position = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((GetProfileResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Title = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
