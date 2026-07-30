// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosWeaponSwitchAttachmentRequestWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosWeaponSwitchAttachmentRequestWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (WeaponSwitchAttachmentRequest);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 3, 3);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosWeaponSwitchAttachmentRequestWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosWeaponSwitchAttachmentRequestWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosWeaponSwitchAttachmentRequestWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosWeaponSwitchAttachmentRequestWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosWeaponSwitchAttachmentRequestWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosWeaponSwitchAttachmentRequestWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosWeaponSwitchAttachmentRequestWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "SeqID", new lua_CSFunction(ProtosWeaponSwitchAttachmentRequestWrap._g_get_SeqID));
    Utils.RegisterFunc(L, -2, "Slot", new lua_CSFunction(ProtosWeaponSwitchAttachmentRequestWrap._g_get_Slot));
    Utils.RegisterFunc(L, -2, "Attachment", new lua_CSFunction(ProtosWeaponSwitchAttachmentRequestWrap._g_get_Attachment));
    Utils.RegisterFunc(L, -1, "SeqID", new lua_CSFunction(ProtosWeaponSwitchAttachmentRequestWrap._s_set_SeqID));
    Utils.RegisterFunc(L, -1, "Slot", new lua_CSFunction(ProtosWeaponSwitchAttachmentRequestWrap._s_set_Slot));
    Utils.RegisterFunc(L, -1, "Attachment", new lua_CSFunction(ProtosWeaponSwitchAttachmentRequestWrap._s_set_Attachment));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosWeaponSwitchAttachmentRequestWrap.__CreateInstance), 4, 2, 0);
    Utils.RegisterObject(L, translator, -4, "SeqIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "SlotFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "AttachmentFieldNumber", (object) 3);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosWeaponSwitchAttachmentRequestWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosWeaponSwitchAttachmentRequestWrap._g_get_Descriptor));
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
        WeaponSwitchAttachmentRequest o = new WeaponSwitchAttachmentRequest();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<WeaponSwitchAttachmentRequest>(L, 2))
        {
          WeaponSwitchAttachmentRequest o = new WeaponSwitchAttachmentRequest((WeaponSwitchAttachmentRequest) objectTranslator.GetObject(L, 2, typeof (WeaponSwitchAttachmentRequest)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.WeaponSwitchAttachmentRequest constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSwitchAttachmentRequest o = ((WeaponSwitchAttachmentRequest) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      WeaponSwitchAttachmentRequest csObj = (WeaponSwitchAttachmentRequest) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<WeaponSwitchAttachmentRequest>(L, 2))
        {
          WeaponSwitchAttachmentRequest other = (WeaponSwitchAttachmentRequest) objectTranslator.GetObject(L, 2, typeof (WeaponSwitchAttachmentRequest));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.WeaponSwitchAttachmentRequest.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((WeaponSwitchAttachmentRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((WeaponSwitchAttachmentRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((WeaponSwitchAttachmentRequest) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((WeaponSwitchAttachmentRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      WeaponSwitchAttachmentRequest csObj = (WeaponSwitchAttachmentRequest) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<WeaponSwitchAttachmentRequest>(L, 2))
      {
        WeaponSwitchAttachmentRequest other = (WeaponSwitchAttachmentRequest) objectTranslator.GetObject(L, 2, typeof (WeaponSwitchAttachmentRequest));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.WeaponSwitchAttachmentRequest.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) WeaponSwitchAttachmentRequest.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) WeaponSwitchAttachmentRequest.Descriptor);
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
      WeaponSwitchAttachmentRequest csObj = (WeaponSwitchAttachmentRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SeqID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Slot(IntPtr L)
  {
    try
    {
      WeaponSwitchAttachmentRequest csObj = (WeaponSwitchAttachmentRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Slot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Attachment(IntPtr L)
  {
    try
    {
      WeaponSwitchAttachmentRequest csObj = (WeaponSwitchAttachmentRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Attachment);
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
      ((WeaponSwitchAttachmentRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SeqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Slot(IntPtr L)
  {
    try
    {
      ((WeaponSwitchAttachmentRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Slot = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Attachment(IntPtr L)
  {
    try
    {
      ((WeaponSwitchAttachmentRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Attachment = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
