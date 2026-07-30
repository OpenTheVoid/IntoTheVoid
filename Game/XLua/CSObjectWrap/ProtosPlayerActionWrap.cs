// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosPlayerActionWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosPlayerActionWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (PlayerAction);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 5, 4);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosPlayerActionWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosPlayerActionWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosPlayerActionWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosPlayerActionWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosPlayerActionWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosPlayerActionWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosPlayerActionWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "PlayerId", new lua_CSFunction(ProtosPlayerActionWrap._g_get_PlayerId));
    Utils.RegisterFunc(L, -2, "RoomId", new lua_CSFunction(ProtosPlayerActionWrap._g_get_RoomId));
    Utils.RegisterFunc(L, -2, "ActionTimestamp", new lua_CSFunction(ProtosPlayerActionWrap._g_get_ActionTimestamp));
    Utils.RegisterFunc(L, -2, "ActionType", new lua_CSFunction(ProtosPlayerActionWrap._g_get_ActionType));
    Utils.RegisterFunc(L, -2, "Foobar", new lua_CSFunction(ProtosPlayerActionWrap._g_get_Foobar));
    Utils.RegisterFunc(L, -1, "PlayerId", new lua_CSFunction(ProtosPlayerActionWrap._s_set_PlayerId));
    Utils.RegisterFunc(L, -1, "RoomId", new lua_CSFunction(ProtosPlayerActionWrap._s_set_RoomId));
    Utils.RegisterFunc(L, -1, "ActionTimestamp", new lua_CSFunction(ProtosPlayerActionWrap._s_set_ActionTimestamp));
    Utils.RegisterFunc(L, -1, "ActionType", new lua_CSFunction(ProtosPlayerActionWrap._s_set_ActionType));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosPlayerActionWrap.__CreateInstance), 6, 2, 0);
    Utils.RegisterObject(L, translator, -4, "PlayerIdFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "RoomIdFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "ActionTimestampFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "ActionTypeFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "FoobarFieldNumber", (object) 5);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosPlayerActionWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosPlayerActionWrap._g_get_Descriptor));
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
        PlayerAction o = new PlayerAction();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<PlayerAction>(L, 2))
        {
          PlayerAction o = new PlayerAction((PlayerAction) objectTranslator.GetObject(L, 2, typeof (PlayerAction)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.PlayerAction constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      PlayerAction o = ((PlayerAction) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      PlayerAction csObj = (PlayerAction) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<PlayerAction>(L, 2))
        {
          PlayerAction other = (PlayerAction) objectTranslator.GetObject(L, 2, typeof (PlayerAction));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.PlayerAction.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((PlayerAction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((PlayerAction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((PlayerAction) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((PlayerAction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      PlayerAction csObj = (PlayerAction) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<PlayerAction>(L, 2))
      {
        PlayerAction other = (PlayerAction) objectTranslator.GetObject(L, 2, typeof (PlayerAction));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.PlayerAction.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) PlayerAction.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) PlayerAction.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PlayerId(IntPtr L)
  {
    try
    {
      PlayerAction csObj = (PlayerAction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.PlayerId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoomId(IntPtr L)
  {
    try
    {
      PlayerAction csObj = (PlayerAction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.RoomId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ActionTimestamp(IntPtr L)
  {
    try
    {
      PlayerAction csObj = (PlayerAction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.ActionTimestamp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ActionType(IntPtr L)
  {
    try
    {
      PlayerAction csObj = (PlayerAction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ActionType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Foobar(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      PlayerAction csObj = (PlayerAction) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Foobar);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PlayerId(IntPtr L)
  {
    try
    {
      ((PlayerAction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlayerId = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RoomId(IntPtr L)
  {
    try
    {
      ((PlayerAction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RoomId = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ActionTimestamp(IntPtr L)
  {
    try
    {
      ((PlayerAction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ActionTimestamp = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ActionType(IntPtr L)
  {
    try
    {
      ((PlayerAction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ActionType = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
