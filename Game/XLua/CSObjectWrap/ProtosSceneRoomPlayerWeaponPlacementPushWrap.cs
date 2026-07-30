// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosSceneRoomPlayerWeaponPlacementPushWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosSceneRoomPlayerWeaponPlacementPushWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (SceneRoomPlayerWeaponPlacementPush);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 3, 2);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosSceneRoomPlayerWeaponPlacementPushWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosSceneRoomPlayerWeaponPlacementPushWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosSceneRoomPlayerWeaponPlacementPushWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosSceneRoomPlayerWeaponPlacementPushWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosSceneRoomPlayerWeaponPlacementPushWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosSceneRoomPlayerWeaponPlacementPushWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosSceneRoomPlayerWeaponPlacementPushWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "UID", new lua_CSFunction(ProtosSceneRoomPlayerWeaponPlacementPushWrap._g_get_UID));
    Utils.RegisterFunc(L, -2, "WeaponPlacement", new lua_CSFunction(ProtosSceneRoomPlayerWeaponPlacementPushWrap._g_get_WeaponPlacement));
    Utils.RegisterFunc(L, -2, "MRLevel", new lua_CSFunction(ProtosSceneRoomPlayerWeaponPlacementPushWrap._g_get_MRLevel));
    Utils.RegisterFunc(L, -1, "UID", new lua_CSFunction(ProtosSceneRoomPlayerWeaponPlacementPushWrap._s_set_UID));
    Utils.RegisterFunc(L, -1, "MRLevel", new lua_CSFunction(ProtosSceneRoomPlayerWeaponPlacementPushWrap._s_set_MRLevel));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosSceneRoomPlayerWeaponPlacementPushWrap.__CreateInstance), 4, 2, 0);
    Utils.RegisterObject(L, translator, -4, "UIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "WeaponPlacementFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "MRLevelFieldNumber", (object) 3);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosSceneRoomPlayerWeaponPlacementPushWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosSceneRoomPlayerWeaponPlacementPushWrap._g_get_Descriptor));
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
        SceneRoomPlayerWeaponPlacementPush o = new SceneRoomPlayerWeaponPlacementPush();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<SceneRoomPlayerWeaponPlacementPush>(L, 2))
        {
          SceneRoomPlayerWeaponPlacementPush o = new SceneRoomPlayerWeaponPlacementPush((SceneRoomPlayerWeaponPlacementPush) objectTranslator.GetObject(L, 2, typeof (SceneRoomPlayerWeaponPlacementPush)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SceneRoomPlayerWeaponPlacementPush constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneRoomPlayerWeaponPlacementPush o = ((SceneRoomPlayerWeaponPlacementPush) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      SceneRoomPlayerWeaponPlacementPush csObj = (SceneRoomPlayerWeaponPlacementPush) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<SceneRoomPlayerWeaponPlacementPush>(L, 2))
        {
          SceneRoomPlayerWeaponPlacementPush other = (SceneRoomPlayerWeaponPlacementPush) objectTranslator.GetObject(L, 2, typeof (SceneRoomPlayerWeaponPlacementPush));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SceneRoomPlayerWeaponPlacementPush.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((SceneRoomPlayerWeaponPlacementPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((SceneRoomPlayerWeaponPlacementPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((SceneRoomPlayerWeaponPlacementPush) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((SceneRoomPlayerWeaponPlacementPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      SceneRoomPlayerWeaponPlacementPush csObj = (SceneRoomPlayerWeaponPlacementPush) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<SceneRoomPlayerWeaponPlacementPush>(L, 2))
      {
        SceneRoomPlayerWeaponPlacementPush other = (SceneRoomPlayerWeaponPlacementPush) objectTranslator.GetObject(L, 2, typeof (SceneRoomPlayerWeaponPlacementPush));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SceneRoomPlayerWeaponPlacementPush.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) SceneRoomPlayerWeaponPlacementPush.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) SceneRoomPlayerWeaponPlacementPush.Descriptor);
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
      SceneRoomPlayerWeaponPlacementPush csObj = (SceneRoomPlayerWeaponPlacementPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.UID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponPlacement(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneRoomPlayerWeaponPlacementPush csObj = (SceneRoomPlayerWeaponPlacementPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponPlacement);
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
      SceneRoomPlayerWeaponPlacementPush csObj = (SceneRoomPlayerWeaponPlacementPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MRLevel);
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
      ((SceneRoomPlayerWeaponPlacementPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UID = XLua.LuaDLL.Lua.lua_tostring(L, 2);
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
      ((SceneRoomPlayerWeaponPlacementPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MRLevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
