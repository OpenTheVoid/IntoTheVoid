// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosCS_QuestMonitorEventWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosCS_QuestMonitorEventWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (CS_QuestMonitorEvent);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 8, 8);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "MonitorNameEnum", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._g_get_MonitorNameEnum));
    Utils.RegisterFunc(L, -2, "Val1", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._g_get_Val1));
    Utils.RegisterFunc(L, -2, "Val2", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._g_get_Val2));
    Utils.RegisterFunc(L, -2, "Val3", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._g_get_Val3));
    Utils.RegisterFunc(L, -2, "Val4", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._g_get_Val4));
    Utils.RegisterFunc(L, -2, "Val5", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._g_get_Val5));
    Utils.RegisterFunc(L, -2, "Val6", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._g_get_Val6));
    Utils.RegisterFunc(L, -2, "Player", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._g_get_Player));
    Utils.RegisterFunc(L, -1, "MonitorNameEnum", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._s_set_MonitorNameEnum));
    Utils.RegisterFunc(L, -1, "Val1", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._s_set_Val1));
    Utils.RegisterFunc(L, -1, "Val2", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._s_set_Val2));
    Utils.RegisterFunc(L, -1, "Val3", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._s_set_Val3));
    Utils.RegisterFunc(L, -1, "Val4", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._s_set_Val4));
    Utils.RegisterFunc(L, -1, "Val5", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._s_set_Val5));
    Utils.RegisterFunc(L, -1, "Val6", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._s_set_Val6));
    Utils.RegisterFunc(L, -1, "Player", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._s_set_Player));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosCS_QuestMonitorEventWrap.__CreateInstance), 9, 2, 0);
    Utils.RegisterObject(L, translator, -4, "MonitorNameEnumFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "Val1FieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "Val2FieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "Val3FieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "Val4FieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "Val5FieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "Val6FieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "PlayerFieldNumber", (object) 8);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosCS_QuestMonitorEventWrap._g_get_Descriptor));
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
        CS_QuestMonitorEvent o = new CS_QuestMonitorEvent();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<CS_QuestMonitorEvent>(L, 2))
        {
          CS_QuestMonitorEvent o = new CS_QuestMonitorEvent((CS_QuestMonitorEvent) objectTranslator.GetObject(L, 2, typeof (CS_QuestMonitorEvent)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.CS_QuestMonitorEvent constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_QuestMonitorEvent o = ((CS_QuestMonitorEvent) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      CS_QuestMonitorEvent csObj = (CS_QuestMonitorEvent) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<CS_QuestMonitorEvent>(L, 2))
        {
          CS_QuestMonitorEvent other = (CS_QuestMonitorEvent) objectTranslator.GetObject(L, 2, typeof (CS_QuestMonitorEvent));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.CS_QuestMonitorEvent.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((CS_QuestMonitorEvent) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      CS_QuestMonitorEvent csObj = (CS_QuestMonitorEvent) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<CS_QuestMonitorEvent>(L, 2))
      {
        CS_QuestMonitorEvent other = (CS_QuestMonitorEvent) objectTranslator.GetObject(L, 2, typeof (CS_QuestMonitorEvent));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.CS_QuestMonitorEvent.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) CS_QuestMonitorEvent.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) CS_QuestMonitorEvent.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MonitorNameEnum(IntPtr L)
  {
    try
    {
      CS_QuestMonitorEvent csObj = (CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MonitorNameEnum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Val1(IntPtr L)
  {
    try
    {
      CS_QuestMonitorEvent csObj = (CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Val1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Val2(IntPtr L)
  {
    try
    {
      CS_QuestMonitorEvent csObj = (CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Val2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Val3(IntPtr L)
  {
    try
    {
      CS_QuestMonitorEvent csObj = (CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Val3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Val4(IntPtr L)
  {
    try
    {
      CS_QuestMonitorEvent csObj = (CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Val4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Val5(IntPtr L)
  {
    try
    {
      CS_QuestMonitorEvent csObj = (CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Val5);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Val6(IntPtr L)
  {
    try
    {
      CS_QuestMonitorEvent csObj = (CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Val6);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Player(IntPtr L)
  {
    try
    {
      CS_QuestMonitorEvent csObj = (CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Player);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MonitorNameEnum(IntPtr L)
  {
    try
    {
      ((CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MonitorNameEnum = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Val1(IntPtr L)
  {
    try
    {
      ((CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Val1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Val2(IntPtr L)
  {
    try
    {
      ((CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Val2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Val3(IntPtr L)
  {
    try
    {
      ((CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Val3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Val4(IntPtr L)
  {
    try
    {
      ((CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Val4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Val5(IntPtr L)
  {
    try
    {
      ((CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Val5 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Val6(IntPtr L)
  {
    try
    {
      ((CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Val6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Player(IntPtr L)
  {
    try
    {
      ((CS_QuestMonitorEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Player = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
