// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosS_CreateDropWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosS_CreateDropWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (S_CreateDrop);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 7, 7);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosS_CreateDropWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosS_CreateDropWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosS_CreateDropWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosS_CreateDropWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosS_CreateDropWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosS_CreateDropWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosS_CreateDropWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "NetworkedId", new lua_CSFunction(ProtosS_CreateDropWrap._g_get_NetworkedId));
    Utils.RegisterFunc(L, -2, "FromNetworkedId", new lua_CSFunction(ProtosS_CreateDropWrap._g_get_FromNetworkedId));
    Utils.RegisterFunc(L, -2, "DropEntityId", new lua_CSFunction(ProtosS_CreateDropWrap._g_get_DropEntityId));
    Utils.RegisterFunc(L, -2, "DropItemId", new lua_CSFunction(ProtosS_CreateDropWrap._g_get_DropItemId));
    Utils.RegisterFunc(L, -2, "DropItemNum", new lua_CSFunction(ProtosS_CreateDropWrap._g_get_DropItemNum));
    Utils.RegisterFunc(L, -2, "Pos", new lua_CSFunction(ProtosS_CreateDropWrap._g_get_Pos));
    Utils.RegisterFunc(L, -2, "ToPlayerId", new lua_CSFunction(ProtosS_CreateDropWrap._g_get_ToPlayerId));
    Utils.RegisterFunc(L, -1, "NetworkedId", new lua_CSFunction(ProtosS_CreateDropWrap._s_set_NetworkedId));
    Utils.RegisterFunc(L, -1, "FromNetworkedId", new lua_CSFunction(ProtosS_CreateDropWrap._s_set_FromNetworkedId));
    Utils.RegisterFunc(L, -1, "DropEntityId", new lua_CSFunction(ProtosS_CreateDropWrap._s_set_DropEntityId));
    Utils.RegisterFunc(L, -1, "DropItemId", new lua_CSFunction(ProtosS_CreateDropWrap._s_set_DropItemId));
    Utils.RegisterFunc(L, -1, "DropItemNum", new lua_CSFunction(ProtosS_CreateDropWrap._s_set_DropItemNum));
    Utils.RegisterFunc(L, -1, "Pos", new lua_CSFunction(ProtosS_CreateDropWrap._s_set_Pos));
    Utils.RegisterFunc(L, -1, "ToPlayerId", new lua_CSFunction(ProtosS_CreateDropWrap._s_set_ToPlayerId));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosS_CreateDropWrap.__CreateInstance), 8, 2, 0);
    Utils.RegisterObject(L, translator, -4, "NetworkedIdFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "FromNetworkedIdFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "DropEntityIdFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "DropItemIdFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "DropItemNumFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "PosFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "ToPlayerIdFieldNumber", (object) 7);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosS_CreateDropWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosS_CreateDropWrap._g_get_Descriptor));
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
        S_CreateDrop o = new S_CreateDrop();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<S_CreateDrop>(L, 2))
        {
          S_CreateDrop o = new S_CreateDrop((S_CreateDrop) objectTranslator.GetObject(L, 2, typeof (S_CreateDrop)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.S_CreateDrop constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      S_CreateDrop o = ((S_CreateDrop) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      S_CreateDrop csObj = (S_CreateDrop) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<S_CreateDrop>(L, 2))
        {
          S_CreateDrop other = (S_CreateDrop) objectTranslator.GetObject(L, 2, typeof (S_CreateDrop));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.S_CreateDrop.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((S_CreateDrop) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((S_CreateDrop) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((S_CreateDrop) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((S_CreateDrop) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      S_CreateDrop csObj = (S_CreateDrop) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<S_CreateDrop>(L, 2))
      {
        S_CreateDrop other = (S_CreateDrop) objectTranslator.GetObject(L, 2, typeof (S_CreateDrop));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.S_CreateDrop.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) S_CreateDrop.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) S_CreateDrop.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NetworkedId(IntPtr L)
  {
    try
    {
      S_CreateDrop csObj = (S_CreateDrop) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.NetworkedId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FromNetworkedId(IntPtr L)
  {
    try
    {
      S_CreateDrop csObj = (S_CreateDrop) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FromNetworkedId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DropEntityId(IntPtr L)
  {
    try
    {
      S_CreateDrop csObj = (S_CreateDrop) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DropEntityId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DropItemId(IntPtr L)
  {
    try
    {
      S_CreateDrop csObj = (S_CreateDrop) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DropItemId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DropItemNum(IntPtr L)
  {
    try
    {
      S_CreateDrop csObj = (S_CreateDrop) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DropItemNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      S_CreateDrop csObj = (S_CreateDrop) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ToPlayerId(IntPtr L)
  {
    try
    {
      S_CreateDrop csObj = (S_CreateDrop) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ToPlayerId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_NetworkedId(IntPtr L)
  {
    try
    {
      ((S_CreateDrop) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).NetworkedId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_FromNetworkedId(IntPtr L)
  {
    try
    {
      ((S_CreateDrop) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FromNetworkedId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_DropEntityId(IntPtr L)
  {
    try
    {
      ((S_CreateDrop) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DropEntityId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_DropItemId(IntPtr L)
  {
    try
    {
      ((S_CreateDrop) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DropItemId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_DropItemNum(IntPtr L)
  {
    try
    {
      ((S_CreateDrop) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DropItemNum = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Pos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((S_CreateDrop) objectTranslator.FastGetCSObj(L, 1)).Pos = (v3) objectTranslator.GetObject(L, 2, typeof (v3));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ToPlayerId(IntPtr L)
  {
    try
    {
      ((S_CreateDrop) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToPlayerId = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
