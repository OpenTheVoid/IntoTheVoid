// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosFramePackItemWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosFramePackItemWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (FramePackItem);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 21, 15);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosFramePackItemWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosFramePackItemWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosFramePackItemWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosFramePackItemWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosFramePackItemWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosFramePackItemWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosFramePackItemWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "SeqID", new lua_CSFunction(ProtosFramePackItemWrap._g_get_SeqID));
    Utils.RegisterFunc(L, -2, "ItemID", new lua_CSFunction(ProtosFramePackItemWrap._g_get_ItemID));
    Utils.RegisterFunc(L, -2, "Amount", new lua_CSFunction(ProtosFramePackItemWrap._g_get_Amount));
    Utils.RegisterFunc(L, -2, "Rank", new lua_CSFunction(ProtosFramePackItemWrap._g_get_Rank));
    Utils.RegisterFunc(L, -2, "Lock", new lua_CSFunction(ProtosFramePackItemWrap._g_get_Lock));
    Utils.RegisterFunc(L, -2, "Exp", new lua_CSFunction(ProtosFramePackItemWrap._g_get_Exp));
    Utils.RegisterFunc(L, -2, "Electricity", new lua_CSFunction(ProtosFramePackItemWrap._g_get_Electricity));
    Utils.RegisterFunc(L, -2, "ModSlot", new lua_CSFunction(ProtosFramePackItemWrap._g_get_ModSlot));
    Utils.RegisterFunc(L, -2, "GainTimeStamp", new lua_CSFunction(ProtosFramePackItemWrap._g_get_GainTimeStamp));
    Utils.RegisterFunc(L, -2, "CarrierManager", new lua_CSFunction(ProtosFramePackItemWrap._g_get_CarrierManager));
    Utils.RegisterFunc(L, -2, "ColorInfos", new lua_CSFunction(ProtosFramePackItemWrap._g_get_ColorInfos));
    Utils.RegisterFunc(L, -2, "PolarityInfo", new lua_CSFunction(ProtosFramePackItemWrap._g_get_PolarityInfo));
    Utils.RegisterFunc(L, -2, "PolarizationCount", new lua_CSFunction(ProtosFramePackItemWrap._g_get_PolarizationCount));
    Utils.RegisterFunc(L, -2, "WeaponSeqID", new lua_CSFunction(ProtosFramePackItemWrap._g_get_WeaponSeqID));
    Utils.RegisterFunc(L, -2, "Accessory", new lua_CSFunction(ProtosFramePackItemWrap._g_get_Accessory));
    Utils.RegisterFunc(L, -2, "IsFavorite", new lua_CSFunction(ProtosFramePackItemWrap._g_get_IsFavorite));
    Utils.RegisterFunc(L, -2, "CurrentSkin", new lua_CSFunction(ProtosFramePackItemWrap._g_get_CurrentSkin));
    Utils.RegisterFunc(L, -2, "OwnerSkins", new lua_CSFunction(ProtosFramePackItemWrap._g_get_OwnerSkins));
    Utils.RegisterFunc(L, -2, "OwnerSkill", new lua_CSFunction(ProtosFramePackItemWrap._g_get_OwnerSkill));
    Utils.RegisterFunc(L, -2, "SkillSlot", new lua_CSFunction(ProtosFramePackItemWrap._g_get_SkillSlot));
    Utils.RegisterFunc(L, -2, "SciencePoint", new lua_CSFunction(ProtosFramePackItemWrap._g_get_SciencePoint));
    Utils.RegisterFunc(L, -1, "SeqID", new lua_CSFunction(ProtosFramePackItemWrap._s_set_SeqID));
    Utils.RegisterFunc(L, -1, "ItemID", new lua_CSFunction(ProtosFramePackItemWrap._s_set_ItemID));
    Utils.RegisterFunc(L, -1, "Amount", new lua_CSFunction(ProtosFramePackItemWrap._s_set_Amount));
    Utils.RegisterFunc(L, -1, "Rank", new lua_CSFunction(ProtosFramePackItemWrap._s_set_Rank));
    Utils.RegisterFunc(L, -1, "Lock", new lua_CSFunction(ProtosFramePackItemWrap._s_set_Lock));
    Utils.RegisterFunc(L, -1, "Exp", new lua_CSFunction(ProtosFramePackItemWrap._s_set_Exp));
    Utils.RegisterFunc(L, -1, "Electricity", new lua_CSFunction(ProtosFramePackItemWrap._s_set_Electricity));
    Utils.RegisterFunc(L, -1, "ModSlot", new lua_CSFunction(ProtosFramePackItemWrap._s_set_ModSlot));
    Utils.RegisterFunc(L, -1, "GainTimeStamp", new lua_CSFunction(ProtosFramePackItemWrap._s_set_GainTimeStamp));
    Utils.RegisterFunc(L, -1, "CarrierManager", new lua_CSFunction(ProtosFramePackItemWrap._s_set_CarrierManager));
    Utils.RegisterFunc(L, -1, "PolarizationCount", new lua_CSFunction(ProtosFramePackItemWrap._s_set_PolarizationCount));
    Utils.RegisterFunc(L, -1, "WeaponSeqID", new lua_CSFunction(ProtosFramePackItemWrap._s_set_WeaponSeqID));
    Utils.RegisterFunc(L, -1, "IsFavorite", new lua_CSFunction(ProtosFramePackItemWrap._s_set_IsFavorite));
    Utils.RegisterFunc(L, -1, "CurrentSkin", new lua_CSFunction(ProtosFramePackItemWrap._s_set_CurrentSkin));
    Utils.RegisterFunc(L, -1, "SciencePoint", new lua_CSFunction(ProtosFramePackItemWrap._s_set_SciencePoint));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosFramePackItemWrap.__CreateInstance), 22, 2, 0);
    Utils.RegisterObject(L, translator, -4, "SeqIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "ItemIDFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "AmountFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "RankFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "LockFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "ExpFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "ElectricityFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "ModSlotFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "GainTimeStampFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "CarrierManagerFieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "ColorInfosFieldNumber", (object) 11);
    Utils.RegisterObject(L, translator, -4, "PolarityInfoFieldNumber", (object) 12);
    Utils.RegisterObject(L, translator, -4, "PolarizationCountFieldNumber", (object) 13);
    Utils.RegisterObject(L, translator, -4, "WeaponSeqIDFieldNumber", (object) 14);
    Utils.RegisterObject(L, translator, -4, "AccessoryFieldNumber", (object) 15);
    Utils.RegisterObject(L, translator, -4, "IsFavoriteFieldNumber", (object) 16 /*0x10*/);
    Utils.RegisterObject(L, translator, -4, "CurrentSkinFieldNumber", (object) 17);
    Utils.RegisterObject(L, translator, -4, "OwnerSkinsFieldNumber", (object) 18);
    Utils.RegisterObject(L, translator, -4, "OwnerSkillFieldNumber", (object) 19);
    Utils.RegisterObject(L, translator, -4, "SkillSlotFieldNumber", (object) 20);
    Utils.RegisterObject(L, translator, -4, "SciencePointFieldNumber", (object) 21);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosFramePackItemWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosFramePackItemWrap._g_get_Descriptor));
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
        FramePackItem o = new FramePackItem();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<FramePackItem>(L, 2))
        {
          FramePackItem o = new FramePackItem((FramePackItem) objectTranslator.GetObject(L, 2, typeof (FramePackItem)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.FramePackItem constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FramePackItem o = ((FramePackItem) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      FramePackItem csObj = (FramePackItem) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<FramePackItem>(L, 2))
        {
          FramePackItem other = (FramePackItem) objectTranslator.GetObject(L, 2, typeof (FramePackItem));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.FramePackItem.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((FramePackItem) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      FramePackItem csObj = (FramePackItem) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<FramePackItem>(L, 2))
      {
        FramePackItem other = (FramePackItem) objectTranslator.GetObject(L, 2, typeof (FramePackItem));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.FramePackItem.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) FramePackItem.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) FramePackItem.Descriptor);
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
      FramePackItem csObj = (FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      FramePackItem csObj = (FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Amount(IntPtr L)
  {
    try
    {
      FramePackItem csObj = (FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Amount);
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
      FramePackItem csObj = (FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Rank);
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
      FramePackItem csObj = (FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.Lock);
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
      FramePackItem csObj = (FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Exp);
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
      FramePackItem csObj = (FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Electricity);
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
      FramePackItem csObj = (FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModSlot);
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
      FramePackItem csObj = (FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.GainTimeStamp);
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
      FramePackItem csObj = (FramePackItem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CarrierManager);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ColorInfos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FramePackItem csObj = (FramePackItem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ColorInfos);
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
      FramePackItem csObj = (FramePackItem) objectTranslator.FastGetCSObj(L, 1);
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
      FramePackItem csObj = (FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PolarizationCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponSeqID(IntPtr L)
  {
    try
    {
      FramePackItem csObj = (FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WeaponSeqID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Accessory(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FramePackItem csObj = (FramePackItem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Accessory);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsFavorite(IntPtr L)
  {
    try
    {
      FramePackItem csObj = (FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsFavorite);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CurrentSkin(IntPtr L)
  {
    try
    {
      FramePackItem csObj = (FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CurrentSkin);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OwnerSkins(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FramePackItem csObj = (FramePackItem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.OwnerSkins);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OwnerSkill(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FramePackItem csObj = (FramePackItem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.OwnerSkill);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillSlot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FramePackItem csObj = (FramePackItem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SkillSlot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SciencePoint(IntPtr L)
  {
    try
    {
      FramePackItem csObj = (FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SciencePoint);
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
      ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SeqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ItemID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Amount(IntPtr L)
  {
    try
    {
      ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Amount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Rank = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Lock = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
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
      ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Exp = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Electricity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ModSlot = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GainTimeStamp = XLua.LuaDLL.Lua.lua_toint64(L, 2);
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
      ((FramePackItem) objectTranslator.FastGetCSObj(L, 1)).CarrierManager = (CarrierManager) objectTranslator.GetObject(L, 2, typeof (CarrierManager));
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
      ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PolarizationCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_WeaponSeqID(IntPtr L)
  {
    try
    {
      ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).WeaponSeqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IsFavorite(IntPtr L)
  {
    try
    {
      ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsFavorite = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CurrentSkin(IntPtr L)
  {
    try
    {
      ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CurrentSkin = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SciencePoint(IntPtr L)
  {
    try
    {
      ((FramePackItem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SciencePoint = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
