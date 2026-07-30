// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosGuildQuestRewardResponseWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosGuildQuestRewardResponseWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (GuildQuestRewardResponse);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 4, 4);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "SelfPoint", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._g_get_SelfPoint));
    Utils.RegisterFunc(L, -2, "GuildPoint", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._g_get_GuildPoint));
    Utils.RegisterFunc(L, -2, "QuestData", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._g_get_QuestData));
    Utils.RegisterFunc(L, -2, "UpdateInfo", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._g_get_UpdateInfo));
    Utils.RegisterFunc(L, -1, "SelfPoint", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._s_set_SelfPoint));
    Utils.RegisterFunc(L, -1, "GuildPoint", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._s_set_GuildPoint));
    Utils.RegisterFunc(L, -1, "QuestData", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._s_set_QuestData));
    Utils.RegisterFunc(L, -1, "UpdateInfo", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._s_set_UpdateInfo));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosGuildQuestRewardResponseWrap.__CreateInstance), 5, 2, 0);
    Utils.RegisterObject(L, translator, -4, "SelfPointFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "GuildPointFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "QuestDataFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "UpdateInfoFieldNumber", (object) 4);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosGuildQuestRewardResponseWrap._g_get_Descriptor));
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
        GuildQuestRewardResponse o = new GuildQuestRewardResponse();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<GuildQuestRewardResponse>(L, 2))
        {
          GuildQuestRewardResponse o = new GuildQuestRewardResponse((GuildQuestRewardResponse) objectTranslator.GetObject(L, 2, typeof (GuildQuestRewardResponse)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.GuildQuestRewardResponse constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildQuestRewardResponse o = ((GuildQuestRewardResponse) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      GuildQuestRewardResponse csObj = (GuildQuestRewardResponse) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<GuildQuestRewardResponse>(L, 2))
        {
          GuildQuestRewardResponse other = (GuildQuestRewardResponse) objectTranslator.GetObject(L, 2, typeof (GuildQuestRewardResponse));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.GuildQuestRewardResponse.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((GuildQuestRewardResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((GuildQuestRewardResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((GuildQuestRewardResponse) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((GuildQuestRewardResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      GuildQuestRewardResponse csObj = (GuildQuestRewardResponse) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<GuildQuestRewardResponse>(L, 2))
      {
        GuildQuestRewardResponse other = (GuildQuestRewardResponse) objectTranslator.GetObject(L, 2, typeof (GuildQuestRewardResponse));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.GuildQuestRewardResponse.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) GuildQuestRewardResponse.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) GuildQuestRewardResponse.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SelfPoint(IntPtr L)
  {
    try
    {
      GuildQuestRewardResponse csObj = (GuildQuestRewardResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SelfPoint);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildPoint(IntPtr L)
  {
    try
    {
      GuildQuestRewardResponse csObj = (GuildQuestRewardResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GuildPoint);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_QuestData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildQuestRewardResponse csObj = (GuildQuestRewardResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.QuestData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UpdateInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildQuestRewardResponse csObj = (GuildQuestRewardResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UpdateInfo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SelfPoint(IntPtr L)
  {
    try
    {
      ((GuildQuestRewardResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SelfPoint = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GuildPoint(IntPtr L)
  {
    try
    {
      ((GuildQuestRewardResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GuildPoint = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_QuestData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((GuildQuestRewardResponse) objectTranslator.FastGetCSObj(L, 1)).QuestData = (GuildQuestData) objectTranslator.GetObject(L, 2, typeof (GuildQuestData));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UpdateInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((GuildQuestRewardResponse) objectTranslator.FastGetCSObj(L, 1)).UpdateInfo = (UpdateInfo) objectTranslator.GetObject(L, 2, typeof (UpdateInfo));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
