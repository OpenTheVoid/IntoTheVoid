// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosFrameSkillRefreshRequestWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosFrameSkillRefreshRequestWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (FrameSkillRefreshRequest);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 4, 4);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "FrameSeqID", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._g_get_FrameSeqID));
    Utils.RegisterFunc(L, -2, "IsAll", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._g_get_IsAll));
    Utils.RegisterFunc(L, -2, "SkillID", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._g_get_SkillID));
    Utils.RegisterFunc(L, -2, "ToLevel", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._g_get_ToLevel));
    Utils.RegisterFunc(L, -1, "FrameSeqID", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._s_set_FrameSeqID));
    Utils.RegisterFunc(L, -1, "IsAll", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._s_set_IsAll));
    Utils.RegisterFunc(L, -1, "SkillID", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._s_set_SkillID));
    Utils.RegisterFunc(L, -1, "ToLevel", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._s_set_ToLevel));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap.__CreateInstance), 5, 2, 0);
    Utils.RegisterObject(L, translator, -4, "FrameSeqIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "IsAllFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "SkillIDFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "ToLevelFieldNumber", (object) 4);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosFrameSkillRefreshRequestWrap._g_get_Descriptor));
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
        FrameSkillRefreshRequest o = new FrameSkillRefreshRequest();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<FrameSkillRefreshRequest>(L, 2))
        {
          FrameSkillRefreshRequest o = new FrameSkillRefreshRequest((FrameSkillRefreshRequest) objectTranslator.GetObject(L, 2, typeof (FrameSkillRefreshRequest)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.FrameSkillRefreshRequest constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSkillRefreshRequest o = ((FrameSkillRefreshRequest) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      FrameSkillRefreshRequest csObj = (FrameSkillRefreshRequest) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<FrameSkillRefreshRequest>(L, 2))
        {
          FrameSkillRefreshRequest other = (FrameSkillRefreshRequest) objectTranslator.GetObject(L, 2, typeof (FrameSkillRefreshRequest));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.FrameSkillRefreshRequest.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((FrameSkillRefreshRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((FrameSkillRefreshRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((FrameSkillRefreshRequest) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((FrameSkillRefreshRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      FrameSkillRefreshRequest csObj = (FrameSkillRefreshRequest) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<FrameSkillRefreshRequest>(L, 2))
      {
        FrameSkillRefreshRequest other = (FrameSkillRefreshRequest) objectTranslator.GetObject(L, 2, typeof (FrameSkillRefreshRequest));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.FrameSkillRefreshRequest.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) FrameSkillRefreshRequest.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) FrameSkillRefreshRequest.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameSeqID(IntPtr L)
  {
    try
    {
      FrameSkillRefreshRequest csObj = (FrameSkillRefreshRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FrameSeqID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsAll(IntPtr L)
  {
    try
    {
      FrameSkillRefreshRequest csObj = (FrameSkillRefreshRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsAll);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillID(IntPtr L)
  {
    try
    {
      FrameSkillRefreshRequest csObj = (FrameSkillRefreshRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SkillID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ToLevel(IntPtr L)
  {
    try
    {
      FrameSkillRefreshRequest csObj = (FrameSkillRefreshRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ToLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_FrameSeqID(IntPtr L)
  {
    try
    {
      ((FrameSkillRefreshRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FrameSeqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IsAll(IntPtr L)
  {
    try
    {
      ((FrameSkillRefreshRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsAll = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SkillID(IntPtr L)
  {
    try
    {
      ((FrameSkillRefreshRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SkillID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ToLevel(IntPtr L)
  {
    try
    {
      ((FrameSkillRefreshRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToLevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
