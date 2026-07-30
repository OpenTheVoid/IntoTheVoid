// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosPetItemWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosPetItemWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (PetItem);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 19, 17);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosPetItemWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosPetItemWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosPetItemWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosPetItemWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosPetItemWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosPetItemWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosPetItemWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "SeqID", new lua_CSFunction(ProtosPetItemWrap._g_get_SeqID));
    Utils.RegisterFunc(L, -2, "EggID", new lua_CSFunction(ProtosPetItemWrap._g_get_EggID));
    Utils.RegisterFunc(L, -2, "ItemID", new lua_CSFunction(ProtosPetItemWrap._g_get_ItemID));
    Utils.RegisterFunc(L, -2, "PetID", new lua_CSFunction(ProtosPetItemWrap._g_get_PetID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(ProtosPetItemWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "Light", new lua_CSFunction(ProtosPetItemWrap._g_get_Light));
    Utils.RegisterFunc(L, -2, "Gene", new lua_CSFunction(ProtosPetItemWrap._g_get_Gene));
    Utils.RegisterFunc(L, -2, "Figure", new lua_CSFunction(ProtosPetItemWrap._g_get_Figure));
    Utils.RegisterFunc(L, -2, "Scale", new lua_CSFunction(ProtosPetItemWrap._g_get_Scale));
    Utils.RegisterFunc(L, -2, "GainTimestamp", new lua_CSFunction(ProtosPetItemWrap._g_get_GainTimestamp));
    Utils.RegisterFunc(L, -2, "TranscribeTimes", new lua_CSFunction(ProtosPetItemWrap._g_get_TranscribeTimes));
    Utils.RegisterFunc(L, -2, "Rank", new lua_CSFunction(ProtosPetItemWrap._g_get_Rank));
    Utils.RegisterFunc(L, -2, "Exp", new lua_CSFunction(ProtosPetItemWrap._g_get_Exp));
    Utils.RegisterFunc(L, -2, "Lock", new lua_CSFunction(ProtosPetItemWrap._g_get_Lock));
    Utils.RegisterFunc(L, -2, "Electricity", new lua_CSFunction(ProtosPetItemWrap._g_get_Electricity));
    Utils.RegisterFunc(L, -2, "CarrierManager", new lua_CSFunction(ProtosPetItemWrap._g_get_CarrierManager));
    Utils.RegisterFunc(L, -2, "PolarityInfo", new lua_CSFunction(ProtosPetItemWrap._g_get_PolarityInfo));
    Utils.RegisterFunc(L, -2, "PolarizationCount", new lua_CSFunction(ProtosPetItemWrap._g_get_PolarizationCount));
    Utils.RegisterFunc(L, -2, "ModSlot", new lua_CSFunction(ProtosPetItemWrap._g_get_ModSlot));
    Utils.RegisterFunc(L, -1, "SeqID", new lua_CSFunction(ProtosPetItemWrap._s_set_SeqID));
    Utils.RegisterFunc(L, -1, "EggID", new lua_CSFunction(ProtosPetItemWrap._s_set_EggID));
    Utils.RegisterFunc(L, -1, "ItemID", new lua_CSFunction(ProtosPetItemWrap._s_set_ItemID));
    Utils.RegisterFunc(L, -1, "PetID", new lua_CSFunction(ProtosPetItemWrap._s_set_PetID));
    Utils.RegisterFunc(L, -1, "Name", new lua_CSFunction(ProtosPetItemWrap._s_set_Name));
    Utils.RegisterFunc(L, -1, "Light", new lua_CSFunction(ProtosPetItemWrap._s_set_Light));
    Utils.RegisterFunc(L, -1, "Figure", new lua_CSFunction(ProtosPetItemWrap._s_set_Figure));
    Utils.RegisterFunc(L, -1, "Scale", new lua_CSFunction(ProtosPetItemWrap._s_set_Scale));
    Utils.RegisterFunc(L, -1, "GainTimestamp", new lua_CSFunction(ProtosPetItemWrap._s_set_GainTimestamp));
    Utils.RegisterFunc(L, -1, "TranscribeTimes", new lua_CSFunction(ProtosPetItemWrap._s_set_TranscribeTimes));
    Utils.RegisterFunc(L, -1, "Rank", new lua_CSFunction(ProtosPetItemWrap._s_set_Rank));
    Utils.RegisterFunc(L, -1, "Exp", new lua_CSFunction(ProtosPetItemWrap._s_set_Exp));
    Utils.RegisterFunc(L, -1, "Lock", new lua_CSFunction(ProtosPetItemWrap._s_set_Lock));
    Utils.RegisterFunc(L, -1, "Electricity", new lua_CSFunction(ProtosPetItemWrap._s_set_Electricity));
    Utils.RegisterFunc(L, -1, "CarrierManager", new lua_CSFunction(ProtosPetItemWrap._s_set_CarrierManager));
    Utils.RegisterFunc(L, -1, "PolarizationCount", new lua_CSFunction(ProtosPetItemWrap._s_set_PolarizationCount));
    Utils.RegisterFunc(L, -1, "ModSlot", new lua_CSFunction(ProtosPetItemWrap._s_set_ModSlot));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosPetItemWrap.__CreateInstance), 20, 2, 0);
    Utils.RegisterObject(L, translator, -4, "SeqIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "EggIDFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "ItemIDFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "PetIDFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "NameFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "LightFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "GeneFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "FigureFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "ScaleFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "GainTimestampFieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "TranscribeTimesFieldNumber", (object) 11);
    Utils.RegisterObject(L, translator, -4, "RankFieldNumber", (object) 12);
    Utils.RegisterObject(L, translator, -4, "ExpFieldNumber", (object) 13);
    Utils.RegisterObject(L, translator, -4, "LockFieldNumber", (object) 14);
    Utils.RegisterObject(L, translator, -4, "ElectricityFieldNumber", (object) 15);
    Utils.RegisterObject(L, translator, -4, "CarrierManagerFieldNumber", (object) 16 /*0x10*/);
    Utils.RegisterObject(L, translator, -4, "PolarityInfoFieldNumber", (object) 17);
    Utils.RegisterObject(L, translator, -4, "PolarizationCountFieldNumber", (object) 18);
    Utils.RegisterObject(L, translator, -4, "ModSlotFieldNumber", (object) 19);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosPetItemWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosPetItemWrap._g_get_Descriptor));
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
        PetItem o = new PetItem();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<PetItem>(L, 2))
        {
          PetItem o = new PetItem((PetItem) objectTranslator.GetObject(L, 2, typeof (PetItem)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.PetItem constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      PetItem o = ((PetItem) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      PetItem csObj = (PetItem) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<PetItem>(L, 2))
        {
          PetItem other = (PetItem) objectTranslator.GetObject(L, 2, typeof (PetItem));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.PetItem.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((PetItem) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      PetItem csObj = (PetItem) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<PetItem>(L, 2))
      {
        PetItem other = (PetItem) objectTranslator.GetObject(L, 2, typeof (PetItem));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.PetItem.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) PetItem.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) PetItem.Descriptor);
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
      PetItem csObj = (PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SeqID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EggID(IntPtr L)
  {
    try
    {
      PetItem csObj = (PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EggID);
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
      PetItem csObj = (PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PetID(IntPtr L)
  {
    try
    {
      PetItem csObj = (PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PetID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Name(IntPtr L)
  {
    try
    {
      PetItem csObj = (PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Light(IntPtr L)
  {
    try
    {
      PetItem csObj = (PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.Light);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Gene(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      PetItem csObj = (PetItem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Gene);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Figure(IntPtr L)
  {
    try
    {
      PetItem csObj = (PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Figure);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Scale(IntPtr L)
  {
    try
    {
      PetItem csObj = (PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Scale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GainTimestamp(IntPtr L)
  {
    try
    {
      PetItem csObj = (PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.GainTimestamp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TranscribeTimes(IntPtr L)
  {
    try
    {
      PetItem csObj = (PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TranscribeTimes);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Rank(IntPtr L)
  {
    try
    {
      PetItem csObj = (PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Rank);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Exp(IntPtr L)
  {
    try
    {
      PetItem csObj = (PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Exp);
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
      PetItem csObj = (PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.Lock);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Electricity(IntPtr L)
  {
    try
    {
      PetItem csObj = (PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Electricity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CarrierManager(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      PetItem csObj = (PetItem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CarrierManager);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PolarityInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      PetItem csObj = (PetItem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PolarityInfo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PolarizationCount(IntPtr L)
  {
    try
    {
      PetItem csObj = (PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PolarizationCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModSlot(IntPtr L)
  {
    try
    {
      PetItem csObj = (PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModSlot);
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
      ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SeqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EggID(IntPtr L)
  {
    try
    {
      ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EggID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ItemID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PetID(IntPtr L)
  {
    try
    {
      ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PetID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Name(IntPtr L)
  {
    try
    {
      ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Light(IntPtr L)
  {
    try
    {
      ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Light = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Figure(IntPtr L)
  {
    try
    {
      ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Figure = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Scale(IntPtr L)
  {
    try
    {
      ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Scale = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GainTimestamp(IntPtr L)
  {
    try
    {
      ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GainTimestamp = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TranscribeTimes(IntPtr L)
  {
    try
    {
      ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TranscribeTimes = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Rank(IntPtr L)
  {
    try
    {
      ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Rank = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Exp(IntPtr L)
  {
    try
    {
      ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Exp = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Lock = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Electricity(IntPtr L)
  {
    try
    {
      ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Electricity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CarrierManager(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((PetItem) objectTranslator.FastGetCSObj(L, 1)).CarrierManager = (CarrierManager) objectTranslator.GetObject(L, 2, typeof (CarrierManager));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PolarizationCount(IntPtr L)
  {
    try
    {
      ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PolarizationCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ModSlot(IntPtr L)
  {
    try
    {
      ((PetItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ModSlot = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
