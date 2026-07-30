// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosChangeFrameSkinAccessoryColorRequestWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosChangeFrameSkinAccessoryColorRequestWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ChangeFrameSkinAccessoryColorRequest);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 5, 2);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "FrameSeqID", new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap._g_get_FrameSeqID));
    Utils.RegisterFunc(L, -2, "SkinID", new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap._g_get_SkinID));
    Utils.RegisterFunc(L, -2, "AccessoryPos", new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap._g_get_AccessoryPos));
    Utils.RegisterFunc(L, -2, "ColorInfo", new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap._g_get_ColorInfo));
    Utils.RegisterFunc(L, -2, "AccessoryColorInfos", new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap._g_get_AccessoryColorInfos));
    Utils.RegisterFunc(L, -1, "FrameSeqID", new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap._s_set_FrameSeqID));
    Utils.RegisterFunc(L, -1, "SkinID", new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap._s_set_SkinID));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap.__CreateInstance), 6, 2, 0);
    Utils.RegisterObject(L, translator, -4, "FrameSeqIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "SkinIDFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "AccessoryPosFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "ColorInfoFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "AccessoryColorInfosFieldNumber", (object) 5);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosChangeFrameSkinAccessoryColorRequestWrap._g_get_Descriptor));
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
        ChangeFrameSkinAccessoryColorRequest o = new ChangeFrameSkinAccessoryColorRequest();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<ChangeFrameSkinAccessoryColorRequest>(L, 2))
        {
          ChangeFrameSkinAccessoryColorRequest o = new ChangeFrameSkinAccessoryColorRequest((ChangeFrameSkinAccessoryColorRequest) objectTranslator.GetObject(L, 2, typeof (ChangeFrameSkinAccessoryColorRequest)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.ChangeFrameSkinAccessoryColorRequest constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ChangeFrameSkinAccessoryColorRequest o = ((ChangeFrameSkinAccessoryColorRequest) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      ChangeFrameSkinAccessoryColorRequest csObj = (ChangeFrameSkinAccessoryColorRequest) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<ChangeFrameSkinAccessoryColorRequest>(L, 2))
        {
          ChangeFrameSkinAccessoryColorRequest other = (ChangeFrameSkinAccessoryColorRequest) objectTranslator.GetObject(L, 2, typeof (ChangeFrameSkinAccessoryColorRequest));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.ChangeFrameSkinAccessoryColorRequest.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((ChangeFrameSkinAccessoryColorRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((ChangeFrameSkinAccessoryColorRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((ChangeFrameSkinAccessoryColorRequest) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((ChangeFrameSkinAccessoryColorRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      ChangeFrameSkinAccessoryColorRequest csObj = (ChangeFrameSkinAccessoryColorRequest) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<ChangeFrameSkinAccessoryColorRequest>(L, 2))
      {
        ChangeFrameSkinAccessoryColorRequest other = (ChangeFrameSkinAccessoryColorRequest) objectTranslator.GetObject(L, 2, typeof (ChangeFrameSkinAccessoryColorRequest));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.ChangeFrameSkinAccessoryColorRequest.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) ChangeFrameSkinAccessoryColorRequest.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) ChangeFrameSkinAccessoryColorRequest.Descriptor);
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
      ChangeFrameSkinAccessoryColorRequest csObj = (ChangeFrameSkinAccessoryColorRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FrameSeqID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkinID(IntPtr L)
  {
    try
    {
      ChangeFrameSkinAccessoryColorRequest csObj = (ChangeFrameSkinAccessoryColorRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SkinID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AccessoryPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ChangeFrameSkinAccessoryColorRequest csObj = (ChangeFrameSkinAccessoryColorRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AccessoryPos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ColorInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ChangeFrameSkinAccessoryColorRequest csObj = (ChangeFrameSkinAccessoryColorRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ColorInfo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AccessoryColorInfos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ChangeFrameSkinAccessoryColorRequest csObj = (ChangeFrameSkinAccessoryColorRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AccessoryColorInfos);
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
      ((ChangeFrameSkinAccessoryColorRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FrameSeqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SkinID(IntPtr L)
  {
    try
    {
      ((ChangeFrameSkinAccessoryColorRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SkinID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
