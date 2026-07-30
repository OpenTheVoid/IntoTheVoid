// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosConveneInfoResponseWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosConveneInfoResponseWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ConveneInfoResponse);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 8, 5);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosConveneInfoResponseWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosConveneInfoResponseWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosConveneInfoResponseWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosConveneInfoResponseWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosConveneInfoResponseWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosConveneInfoResponseWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosConveneInfoResponseWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "MyInviteCode", new lua_CSFunction(ProtosConveneInfoResponseWrap._g_get_MyInviteCode));
    Utils.RegisterFunc(L, -2, "CalledUsers", new lua_CSFunction(ProtosConveneInfoResponseWrap._g_get_CalledUsers));
    Utils.RegisterFunc(L, -2, "MissionIDs", new lua_CSFunction(ProtosConveneInfoResponseWrap._g_get_MissionIDs));
    Utils.RegisterFunc(L, -2, "MissionData", new lua_CSFunction(ProtosConveneInfoResponseWrap._g_get_MissionData));
    Utils.RegisterFunc(L, -2, "ConveneFlag", new lua_CSFunction(ProtosConveneInfoResponseWrap._g_get_ConveneFlag));
    Utils.RegisterFunc(L, -2, "ConvenerUID", new lua_CSFunction(ProtosConveneInfoResponseWrap._g_get_ConvenerUID));
    Utils.RegisterFunc(L, -2, "ConvenerName", new lua_CSFunction(ProtosConveneInfoResponseWrap._g_get_ConvenerName));
    Utils.RegisterFunc(L, -2, "ConvenerIcon", new lua_CSFunction(ProtosConveneInfoResponseWrap._g_get_ConvenerIcon));
    Utils.RegisterFunc(L, -1, "MyInviteCode", new lua_CSFunction(ProtosConveneInfoResponseWrap._s_set_MyInviteCode));
    Utils.RegisterFunc(L, -1, "ConveneFlag", new lua_CSFunction(ProtosConveneInfoResponseWrap._s_set_ConveneFlag));
    Utils.RegisterFunc(L, -1, "ConvenerUID", new lua_CSFunction(ProtosConveneInfoResponseWrap._s_set_ConvenerUID));
    Utils.RegisterFunc(L, -1, "ConvenerName", new lua_CSFunction(ProtosConveneInfoResponseWrap._s_set_ConvenerName));
    Utils.RegisterFunc(L, -1, "ConvenerIcon", new lua_CSFunction(ProtosConveneInfoResponseWrap._s_set_ConvenerIcon));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosConveneInfoResponseWrap.__CreateInstance), 9, 2, 0);
    Utils.RegisterObject(L, translator, -4, "MyInviteCodeFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "CalledUsersFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "MissionIDsFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "MissionDataFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "ConveneFlagFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "ConvenerUIDFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "ConvenerNameFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "ConvenerIconFieldNumber", (object) 8);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosConveneInfoResponseWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosConveneInfoResponseWrap._g_get_Descriptor));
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
        ConveneInfoResponse o = new ConveneInfoResponse();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<ConveneInfoResponse>(L, 2))
        {
          ConveneInfoResponse o = new ConveneInfoResponse((ConveneInfoResponse) objectTranslator.GetObject(L, 2, typeof (ConveneInfoResponse)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.ConveneInfoResponse constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ConveneInfoResponse o = ((ConveneInfoResponse) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      ConveneInfoResponse csObj = (ConveneInfoResponse) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<ConveneInfoResponse>(L, 2))
        {
          ConveneInfoResponse other = (ConveneInfoResponse) objectTranslator.GetObject(L, 2, typeof (ConveneInfoResponse));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.ConveneInfoResponse.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((ConveneInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((ConveneInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((ConveneInfoResponse) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((ConveneInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      ConveneInfoResponse csObj = (ConveneInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<ConveneInfoResponse>(L, 2))
      {
        ConveneInfoResponse other = (ConveneInfoResponse) objectTranslator.GetObject(L, 2, typeof (ConveneInfoResponse));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.ConveneInfoResponse.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) ConveneInfoResponse.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) ConveneInfoResponse.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MyInviteCode(IntPtr L)
  {
    try
    {
      ConveneInfoResponse csObj = (ConveneInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.MyInviteCode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CalledUsers(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ConveneInfoResponse csObj = (ConveneInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CalledUsers);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MissionIDs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ConveneInfoResponse csObj = (ConveneInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.MissionIDs);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MissionData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ConveneInfoResponse csObj = (ConveneInfoResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.MissionData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ConveneFlag(IntPtr L)
  {
    try
    {
      ConveneInfoResponse csObj = (ConveneInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ConveneFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ConvenerUID(IntPtr L)
  {
    try
    {
      ConveneInfoResponse csObj = (ConveneInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ConvenerUID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ConvenerName(IntPtr L)
  {
    try
    {
      ConveneInfoResponse csObj = (ConveneInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ConvenerName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ConvenerIcon(IntPtr L)
  {
    try
    {
      ConveneInfoResponse csObj = (ConveneInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ConvenerIcon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MyInviteCode(IntPtr L)
  {
    try
    {
      ((ConveneInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MyInviteCode = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ConveneFlag(IntPtr L)
  {
    try
    {
      ((ConveneInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ConveneFlag = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ConvenerUID(IntPtr L)
  {
    try
    {
      ((ConveneInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ConvenerUID = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ConvenerName(IntPtr L)
  {
    try
    {
      ((ConveneInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ConvenerName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ConvenerIcon(IntPtr L)
  {
    try
    {
      ((ConveneInfoResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ConvenerIcon = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
