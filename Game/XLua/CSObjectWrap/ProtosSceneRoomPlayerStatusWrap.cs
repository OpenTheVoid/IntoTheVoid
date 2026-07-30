// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosSceneRoomPlayerStatusWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosSceneRoomPlayerStatusWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (SceneRoomPlayerStatus);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 17, 16 /*0x10*/);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "UID", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_UID));
    Utils.RegisterFunc(L, -2, "CharacterID", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_CharacterID));
    Utils.RegisterFunc(L, -2, "Frame", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_Frame));
    Utils.RegisterFunc(L, -2, "Weapon", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_Weapon));
    Utils.RegisterFunc(L, -2, "PlayerPos", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_PlayerPos));
    Utils.RegisterFunc(L, -2, "Nickname", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_Nickname));
    Utils.RegisterFunc(L, -2, "GuildName", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_GuildName));
    Utils.RegisterFunc(L, -2, "Icon", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_Icon));
    Utils.RegisterFunc(L, -2, "IconFrame", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_IconFrame));
    Utils.RegisterFunc(L, -2, "RRLevel", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_RRLevel));
    Utils.RegisterFunc(L, -2, "MRLevel", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_MRLevel));
    Utils.RegisterFunc(L, -2, "CharacterID2", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_CharacterID2));
    Utils.RegisterFunc(L, -2, "Frame2", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_Frame2));
    Utils.RegisterFunc(L, -2, "Weapon2", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_Weapon2));
    Utils.RegisterFunc(L, -2, "Title", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_Title));
    Utils.RegisterFunc(L, -2, "Pet", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_Pet));
    Utils.RegisterFunc(L, -2, "MechaArr", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_MechaArr));
    Utils.RegisterFunc(L, -1, "UID", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._s_set_UID));
    Utils.RegisterFunc(L, -1, "CharacterID", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._s_set_CharacterID));
    Utils.RegisterFunc(L, -1, "Frame", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._s_set_Frame));
    Utils.RegisterFunc(L, -1, "Weapon", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._s_set_Weapon));
    Utils.RegisterFunc(L, -1, "PlayerPos", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._s_set_PlayerPos));
    Utils.RegisterFunc(L, -1, "Nickname", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._s_set_Nickname));
    Utils.RegisterFunc(L, -1, "GuildName", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._s_set_GuildName));
    Utils.RegisterFunc(L, -1, "Icon", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._s_set_Icon));
    Utils.RegisterFunc(L, -1, "IconFrame", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._s_set_IconFrame));
    Utils.RegisterFunc(L, -1, "RRLevel", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._s_set_RRLevel));
    Utils.RegisterFunc(L, -1, "MRLevel", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._s_set_MRLevel));
    Utils.RegisterFunc(L, -1, "CharacterID2", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._s_set_CharacterID2));
    Utils.RegisterFunc(L, -1, "Frame2", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._s_set_Frame2));
    Utils.RegisterFunc(L, -1, "Weapon2", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._s_set_Weapon2));
    Utils.RegisterFunc(L, -1, "Title", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._s_set_Title));
    Utils.RegisterFunc(L, -1, "Pet", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._s_set_Pet));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap.__CreateInstance), 18, 2, 0);
    Utils.RegisterObject(L, translator, -4, "UIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "CharacterIDFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "FrameFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "WeaponFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "PlayerPosFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "NicknameFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "GuildNameFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "IconFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "IconFrameFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "RRLevelFieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "MRLevelFieldNumber", (object) 11);
    Utils.RegisterObject(L, translator, -4, "CharacterID2FieldNumber", (object) 12);
    Utils.RegisterObject(L, translator, -4, "Frame2FieldNumber", (object) 13);
    Utils.RegisterObject(L, translator, -4, "Weapon2FieldNumber", (object) 14);
    Utils.RegisterObject(L, translator, -4, "TitleFieldNumber", (object) 15);
    Utils.RegisterObject(L, translator, -4, "PetFieldNumber", (object) 16 /*0x10*/);
    Utils.RegisterObject(L, translator, -4, "MechaArrFieldNumber", (object) 17);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosSceneRoomPlayerStatusWrap._g_get_Descriptor));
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
        SceneRoomPlayerStatus o = new SceneRoomPlayerStatus();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<SceneRoomPlayerStatus>(L, 2))
        {
          SceneRoomPlayerStatus o = new SceneRoomPlayerStatus((SceneRoomPlayerStatus) objectTranslator.GetObject(L, 2, typeof (SceneRoomPlayerStatus)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SceneRoomPlayerStatus constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneRoomPlayerStatus o = ((SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<SceneRoomPlayerStatus>(L, 2))
        {
          SceneRoomPlayerStatus other = (SceneRoomPlayerStatus) objectTranslator.GetObject(L, 2, typeof (SceneRoomPlayerStatus));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SceneRoomPlayerStatus.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<SceneRoomPlayerStatus>(L, 2))
      {
        SceneRoomPlayerStatus other = (SceneRoomPlayerStatus) objectTranslator.GetObject(L, 2, typeof (SceneRoomPlayerStatus));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SceneRoomPlayerStatus.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) SceneRoomPlayerStatus.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) SceneRoomPlayerStatus.Descriptor);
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
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.UID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CharacterID(IntPtr L)
  {
    try
    {
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CharacterID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Frame(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Frame);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Weapon(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Weapon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PlayerPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PlayerPos);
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
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Nickname);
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
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.GuildName);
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
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.IconFrame);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RRLevel(IntPtr L)
  {
    try
    {
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RRLevel);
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
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MRLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CharacterID2(IntPtr L)
  {
    try
    {
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CharacterID2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Frame2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Frame2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Weapon2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Weapon2);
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
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Title);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pet(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pet);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MechaArr(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneRoomPlayerStatus csObj = (SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.MechaArr);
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
      ((SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UID = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CharacterID(IntPtr L)
  {
    try
    {
      ((SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CharacterID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Frame(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1)).Frame = (FrameS) objectTranslator.GetObject(L, 2, typeof (FrameS));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Weapon(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1)).Weapon = (WeaponS) objectTranslator.GetObject(L, 2, typeof (WeaponS));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PlayerPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1)).PlayerPos = (PlayerPosition) objectTranslator.GetObject(L, 2, typeof (PlayerPosition));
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
      ((SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Nickname = XLua.LuaDLL.Lua.lua_tostring(L, 2);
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
      ((SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GuildName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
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
      ((SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Icon = XLua.LuaDLL.Lua.lua_tostring(L, 2);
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
      ((SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IconFrame = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RRLevel(IntPtr L)
  {
    try
    {
      ((SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RRLevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MRLevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CharacterID2(IntPtr L)
  {
    try
    {
      ((SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CharacterID2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Frame2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1)).Frame2 = (FrameS) objectTranslator.GetObject(L, 2, typeof (FrameS));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Weapon2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1)).Weapon2 = (WeaponS) objectTranslator.GetObject(L, 2, typeof (WeaponS));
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
      ((SceneRoomPlayerStatus) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Title = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Pet(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SceneRoomPlayerStatus) objectTranslator.FastGetCSObj(L, 1)).Pet = (PetS) objectTranslator.GetObject(L, 2, typeof (PetS));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
