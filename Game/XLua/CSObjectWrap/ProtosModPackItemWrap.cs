// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosModPackItemWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosModPackItemWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ModPackItem);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 11, 9);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosModPackItemWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosModPackItemWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosModPackItemWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosModPackItemWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosModPackItemWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosModPackItemWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosModPackItemWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "SeqID", new lua_CSFunction(ProtosModPackItemWrap._g_get_SeqID));
    Utils.RegisterFunc(L, -2, "ItemID", new lua_CSFunction(ProtosModPackItemWrap._g_get_ItemID));
    Utils.RegisterFunc(L, -2, "LevelLv", new lua_CSFunction(ProtosModPackItemWrap._g_get_LevelLv));
    Utils.RegisterFunc(L, -2, "Lock", new lua_CSFunction(ProtosModPackItemWrap._g_get_Lock));
    Utils.RegisterFunc(L, -2, "GainTimeStamp", new lua_CSFunction(ProtosModPackItemWrap._g_get_GainTimeStamp));
    Utils.RegisterFunc(L, -2, "ModBuffID", new lua_CSFunction(ProtosModPackItemWrap._g_get_ModBuffID));
    Utils.RegisterFunc(L, -2, "CarrierInfos", new lua_CSFunction(ProtosModPackItemWrap._g_get_CarrierInfos));
    Utils.RegisterFunc(L, -2, "TradeLockTimestamp", new lua_CSFunction(ProtosModPackItemWrap._g_get_TradeLockTimestamp));
    Utils.RegisterFunc(L, -2, "CastStatus", new lua_CSFunction(ProtosModPackItemWrap._g_get_CastStatus));
    Utils.RegisterFunc(L, -2, "Attributes", new lua_CSFunction(ProtosModPackItemWrap._g_get_Attributes));
    Utils.RegisterFunc(L, -2, "Polarity", new lua_CSFunction(ProtosModPackItemWrap._g_get_Polarity));
    Utils.RegisterFunc(L, -1, "SeqID", new lua_CSFunction(ProtosModPackItemWrap._s_set_SeqID));
    Utils.RegisterFunc(L, -1, "ItemID", new lua_CSFunction(ProtosModPackItemWrap._s_set_ItemID));
    Utils.RegisterFunc(L, -1, "LevelLv", new lua_CSFunction(ProtosModPackItemWrap._s_set_LevelLv));
    Utils.RegisterFunc(L, -1, "Lock", new lua_CSFunction(ProtosModPackItemWrap._s_set_Lock));
    Utils.RegisterFunc(L, -1, "GainTimeStamp", new lua_CSFunction(ProtosModPackItemWrap._s_set_GainTimeStamp));
    Utils.RegisterFunc(L, -1, "TradeLockTimestamp", new lua_CSFunction(ProtosModPackItemWrap._s_set_TradeLockTimestamp));
    Utils.RegisterFunc(L, -1, "CastStatus", new lua_CSFunction(ProtosModPackItemWrap._s_set_CastStatus));
    Utils.RegisterFunc(L, -1, "Attributes", new lua_CSFunction(ProtosModPackItemWrap._s_set_Attributes));
    Utils.RegisterFunc(L, -1, "Polarity", new lua_CSFunction(ProtosModPackItemWrap._s_set_Polarity));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosModPackItemWrap.__CreateInstance), 12, 2, 0);
    Utils.RegisterObject(L, translator, -4, "SeqIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "ItemIDFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "LevelLvFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "LockFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "GainTimeStampFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "ModBuffIDFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "CarrierInfosFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "TradeLockTimestampFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "CastStatusFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "AttributesFieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "PolarityFieldNumber", (object) 11);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosModPackItemWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosModPackItemWrap._g_get_Descriptor));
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
        ModPackItem o = new ModPackItem();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<ModPackItem>(L, 2))
        {
          ModPackItem o = new ModPackItem((ModPackItem) objectTranslator.GetObject(L, 2, typeof (ModPackItem)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.ModPackItem constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModPackItem o = ((ModPackItem) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      ModPackItem csObj = (ModPackItem) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<ModPackItem>(L, 2))
        {
          ModPackItem other = (ModPackItem) objectTranslator.GetObject(L, 2, typeof (ModPackItem));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.ModPackItem.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((ModPackItem) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      ModPackItem csObj = (ModPackItem) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<ModPackItem>(L, 2))
      {
        ModPackItem other = (ModPackItem) objectTranslator.GetObject(L, 2, typeof (ModPackItem));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.ModPackItem.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) ModPackItem.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) ModPackItem.Descriptor);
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
      ModPackItem csObj = (ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SeqID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemID(IntPtr L)
  {
    try
    {
      ModPackItem csObj = (ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LevelLv(IntPtr L)
  {
    try
    {
      ModPackItem csObj = (ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LevelLv);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Lock(IntPtr L)
  {
    try
    {
      ModPackItem csObj = (ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.Lock);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GainTimeStamp(IntPtr L)
  {
    try
    {
      ModPackItem csObj = (ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.GainTimeStamp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModBuffID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModPackItem csObj = (ModPackItem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModBuffID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CarrierInfos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModPackItem csObj = (ModPackItem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CarrierInfos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TradeLockTimestamp(IntPtr L)
  {
    try
    {
      ModPackItem csObj = (ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.TradeLockTimestamp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CastStatus(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModPackItem csObj = (ModPackItem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CastStatus);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Attributes(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModPackItem csObj = (ModPackItem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Attributes);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Polarity(IntPtr L)
  {
    try
    {
      ModPackItem csObj = (ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Polarity);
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
      ((ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SeqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ItemID(IntPtr L)
  {
    try
    {
      ((ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ItemID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LevelLv(IntPtr L)
  {
    try
    {
      ((ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LevelLv = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Lock(IntPtr L)
  {
    try
    {
      ((ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Lock = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GainTimeStamp(IntPtr L)
  {
    try
    {
      ((ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GainTimeStamp = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TradeLockTimestamp(IntPtr L)
  {
    try
    {
      ((ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TradeLockTimestamp = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CastStatus(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModPackItem csObj = (ModPackItem) objectTranslator.FastGetCSObj(L, 1);
      ModCastStatus v;
      objectTranslator.Get<ModCastStatus>(L, 2, out v);
      csObj.CastStatus = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Attributes(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ModPackItem) objectTranslator.FastGetCSObj(L, 1)).Attributes = (ModAttributes) objectTranslator.GetObject(L, 2, typeof (ModAttributes));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Polarity(IntPtr L)
  {
    try
    {
      ((ModPackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Polarity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
