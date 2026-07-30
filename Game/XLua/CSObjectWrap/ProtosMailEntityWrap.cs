// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosMailEntityWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosMailEntityWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (MailEntity);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 12, 11);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosMailEntityWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosMailEntityWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosMailEntityWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosMailEntityWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosMailEntityWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosMailEntityWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosMailEntityWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "SeqID", new lua_CSFunction(ProtosMailEntityWrap._g_get_SeqID));
    Utils.RegisterFunc(L, -2, "SendTimeStamp", new lua_CSFunction(ProtosMailEntityWrap._g_get_SendTimeStamp));
    Utils.RegisterFunc(L, -2, "InvalidTimeStamp", new lua_CSFunction(ProtosMailEntityWrap._g_get_InvalidTimeStamp));
    Utils.RegisterFunc(L, -2, "MailID", new lua_CSFunction(ProtosMailEntityWrap._g_get_MailID));
    Utils.RegisterFunc(L, -2, "MailTitle", new lua_CSFunction(ProtosMailEntityWrap._g_get_MailTitle));
    Utils.RegisterFunc(L, -2, "MailText", new lua_CSFunction(ProtosMailEntityWrap._g_get_MailText));
    Utils.RegisterFunc(L, -2, "MailStateType", new lua_CSFunction(ProtosMailEntityWrap._g_get_MailStateType));
    Utils.RegisterFunc(L, -2, "AttachmentItems", new lua_CSFunction(ProtosMailEntityWrap._g_get_AttachmentItems));
    Utils.RegisterFunc(L, -2, "MarketDetail", new lua_CSFunction(ProtosMailEntityWrap._g_get_MarketDetail));
    Utils.RegisterFunc(L, -2, "ReportDetail", new lua_CSFunction(ProtosMailEntityWrap._g_get_ReportDetail));
    Utils.RegisterFunc(L, -2, "MailType", new lua_CSFunction(ProtosMailEntityWrap._g_get_MailType));
    Utils.RegisterFunc(L, -2, "MarketPetSlice", new lua_CSFunction(ProtosMailEntityWrap._g_get_MarketPetSlice));
    Utils.RegisterFunc(L, -1, "SeqID", new lua_CSFunction(ProtosMailEntityWrap._s_set_SeqID));
    Utils.RegisterFunc(L, -1, "SendTimeStamp", new lua_CSFunction(ProtosMailEntityWrap._s_set_SendTimeStamp));
    Utils.RegisterFunc(L, -1, "InvalidTimeStamp", new lua_CSFunction(ProtosMailEntityWrap._s_set_InvalidTimeStamp));
    Utils.RegisterFunc(L, -1, "MailID", new lua_CSFunction(ProtosMailEntityWrap._s_set_MailID));
    Utils.RegisterFunc(L, -1, "MailTitle", new lua_CSFunction(ProtosMailEntityWrap._s_set_MailTitle));
    Utils.RegisterFunc(L, -1, "MailText", new lua_CSFunction(ProtosMailEntityWrap._s_set_MailText));
    Utils.RegisterFunc(L, -1, "MailStateType", new lua_CSFunction(ProtosMailEntityWrap._s_set_MailStateType));
    Utils.RegisterFunc(L, -1, "MarketDetail", new lua_CSFunction(ProtosMailEntityWrap._s_set_MarketDetail));
    Utils.RegisterFunc(L, -1, "ReportDetail", new lua_CSFunction(ProtosMailEntityWrap._s_set_ReportDetail));
    Utils.RegisterFunc(L, -1, "MailType", new lua_CSFunction(ProtosMailEntityWrap._s_set_MailType));
    Utils.RegisterFunc(L, -1, "MarketPetSlice", new lua_CSFunction(ProtosMailEntityWrap._s_set_MarketPetSlice));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosMailEntityWrap.__CreateInstance), 13, 2, 0);
    Utils.RegisterObject(L, translator, -4, "SeqIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "SendTimeStampFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "InvalidTimeStampFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "MailIDFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "MailTitleFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "MailTextFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "MailStateTypeFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "AttachmentItemsFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "MarketDetailFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "ReportDetailFieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "MailTypeFieldNumber", (object) 11);
    Utils.RegisterObject(L, translator, -4, "MarketPetSliceFieldNumber", (object) 12);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosMailEntityWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosMailEntityWrap._g_get_Descriptor));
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
        MailEntity o = new MailEntity();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<MailEntity>(L, 2))
        {
          MailEntity o = new MailEntity((MailEntity) objectTranslator.GetObject(L, 2, typeof (MailEntity)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.MailEntity constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MailEntity o = ((MailEntity) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      MailEntity csObj = (MailEntity) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<MailEntity>(L, 2))
        {
          MailEntity other = (MailEntity) objectTranslator.GetObject(L, 2, typeof (MailEntity));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.MailEntity.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((MailEntity) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((MailEntity) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((MailEntity) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((MailEntity) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      MailEntity csObj = (MailEntity) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<MailEntity>(L, 2))
      {
        MailEntity other = (MailEntity) objectTranslator.GetObject(L, 2, typeof (MailEntity));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.MailEntity.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) MailEntity.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) MailEntity.Descriptor);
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
      MailEntity csObj = (MailEntity) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SeqID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SendTimeStamp(IntPtr L)
  {
    try
    {
      MailEntity csObj = (MailEntity) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.SendTimeStamp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InvalidTimeStamp(IntPtr L)
  {
    try
    {
      MailEntity csObj = (MailEntity) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.InvalidTimeStamp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MailID(IntPtr L)
  {
    try
    {
      MailEntity csObj = (MailEntity) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MailID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MailTitle(IntPtr L)
  {
    try
    {
      MailEntity csObj = (MailEntity) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.MailTitle);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MailText(IntPtr L)
  {
    try
    {
      MailEntity csObj = (MailEntity) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.MailText);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MailStateType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MailEntity csObj = (MailEntity) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.MailStateType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttachmentItems(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MailEntity csObj = (MailEntity) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AttachmentItems);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MarketDetail(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MailEntity csObj = (MailEntity) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.MarketDetail);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ReportDetail(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MailEntity csObj = (MailEntity) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ReportDetail);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MailType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MailEntity csObj = (MailEntity) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.MailType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MarketPetSlice(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MailEntity csObj = (MailEntity) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.MarketPetSlice);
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
      ((MailEntity) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SeqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SendTimeStamp(IntPtr L)
  {
    try
    {
      ((MailEntity) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SendTimeStamp = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_InvalidTimeStamp(IntPtr L)
  {
    try
    {
      ((MailEntity) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InvalidTimeStamp = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MailID(IntPtr L)
  {
    try
    {
      ((MailEntity) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MailID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MailTitle(IntPtr L)
  {
    try
    {
      ((MailEntity) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MailTitle = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MailText(IntPtr L)
  {
    try
    {
      ((MailEntity) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MailText = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MailStateType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MailEntity csObj = (MailEntity) objectTranslator.FastGetCSObj(L, 1);
      MailStateType v;
      objectTranslator.Get<MailStateType>(L, 2, out v);
      csObj.MailStateType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MarketDetail(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MailEntity) objectTranslator.FastGetCSObj(L, 1)).MarketDetail = (MarketDetail) objectTranslator.GetObject(L, 2, typeof (MarketDetail));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ReportDetail(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MailEntity) objectTranslator.FastGetCSObj(L, 1)).ReportDetail = (ReportDetail) objectTranslator.GetObject(L, 2, typeof (ReportDetail));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MailType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MailEntity csObj = (MailEntity) objectTranslator.FastGetCSObj(L, 1);
      MailType v;
      objectTranslator.Get<MailType>(L, 2, out v);
      csObj.MailType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MarketPetSlice(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MailEntity) objectTranslator.FastGetCSObj(L, 1)).MarketPetSlice = (MarketPetSlice) objectTranslator.GetObject(L, 2, typeof (MarketPetSlice));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
