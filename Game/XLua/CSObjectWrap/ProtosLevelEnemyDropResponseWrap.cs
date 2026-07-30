// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosLevelEnemyDropResponseWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosLevelEnemyDropResponseWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (LevelEnemyDropResponse);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 5, 4);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "SeqID", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._g_get_SeqID));
    Utils.RegisterFunc(L, -2, "TurnNum", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._g_get_TurnNum));
    Utils.RegisterFunc(L, -2, "EnemyLootID", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._g_get_EnemyLootID));
    Utils.RegisterFunc(L, -2, "TypeDropList", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._g_get_TypeDropList));
    Utils.RegisterFunc(L, -2, "BossDrop", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._g_get_BossDrop));
    Utils.RegisterFunc(L, -1, "SeqID", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._s_set_SeqID));
    Utils.RegisterFunc(L, -1, "TurnNum", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._s_set_TurnNum));
    Utils.RegisterFunc(L, -1, "EnemyLootID", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._s_set_EnemyLootID));
    Utils.RegisterFunc(L, -1, "BossDrop", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._s_set_BossDrop));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosLevelEnemyDropResponseWrap.__CreateInstance), 6, 2, 0);
    Utils.RegisterObject(L, translator, -4, "SeqIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "TurnNumFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "EnemyLootIDFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "TypeDropListFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "BossDropFieldNumber", (object) 5);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosLevelEnemyDropResponseWrap._g_get_Descriptor));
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
        LevelEnemyDropResponse o = new LevelEnemyDropResponse();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<LevelEnemyDropResponse>(L, 2))
        {
          LevelEnemyDropResponse o = new LevelEnemyDropResponse((LevelEnemyDropResponse) objectTranslator.GetObject(L, 2, typeof (LevelEnemyDropResponse)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.LevelEnemyDropResponse constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelEnemyDropResponse o = ((LevelEnemyDropResponse) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      LevelEnemyDropResponse csObj = (LevelEnemyDropResponse) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<LevelEnemyDropResponse>(L, 2))
        {
          LevelEnemyDropResponse other = (LevelEnemyDropResponse) objectTranslator.GetObject(L, 2, typeof (LevelEnemyDropResponse));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.LevelEnemyDropResponse.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((LevelEnemyDropResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((LevelEnemyDropResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((LevelEnemyDropResponse) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((LevelEnemyDropResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      LevelEnemyDropResponse csObj = (LevelEnemyDropResponse) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<LevelEnemyDropResponse>(L, 2))
      {
        LevelEnemyDropResponse other = (LevelEnemyDropResponse) objectTranslator.GetObject(L, 2, typeof (LevelEnemyDropResponse));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.LevelEnemyDropResponse.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) LevelEnemyDropResponse.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) LevelEnemyDropResponse.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SeqID(IntPtr L)
  {
    try
    {
      LevelEnemyDropResponse csObj = (LevelEnemyDropResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SeqID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TurnNum(IntPtr L)
  {
    try
    {
      LevelEnemyDropResponse csObj = (LevelEnemyDropResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TurnNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnemyLootID(IntPtr L)
  {
    try
    {
      LevelEnemyDropResponse csObj = (LevelEnemyDropResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EnemyLootID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TypeDropList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelEnemyDropResponse csObj = (LevelEnemyDropResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TypeDropList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BossDrop(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelEnemyDropResponse csObj = (LevelEnemyDropResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BossDrop);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SeqID(IntPtr L)
  {
    try
    {
      ((LevelEnemyDropResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SeqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TurnNum(IntPtr L)
  {
    try
    {
      ((LevelEnemyDropResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TurnNum = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EnemyLootID(IntPtr L)
  {
    try
    {
      ((LevelEnemyDropResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnemyLootID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_BossDrop(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LevelEnemyDropResponse) objectTranslator.FastGetCSObj(L, 1)).BossDrop = (EnemyDropInfo) objectTranslator.GetObject(L, 2, typeof (EnemyDropInfo));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
