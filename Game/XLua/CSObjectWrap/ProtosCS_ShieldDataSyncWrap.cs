// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosCS_ShieldDataSyncWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosCS_ShieldDataSyncWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (CS_ShieldDataSync);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 9, 9);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "ShieldType", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._g_get_ShieldType));
    Utils.RegisterFunc(L, -2, "OwnerNid", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._g_get_OwnerNid));
    Utils.RegisterFunc(L, -2, "MaterialType", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._g_get_MaterialType));
    Utils.RegisterFunc(L, -2, "CurShield", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._g_get_CurShield));
    Utils.RegisterFunc(L, -2, "MaxShield", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._g_get_MaxShield));
    Utils.RegisterFunc(L, -2, "Reg", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._g_get_Reg));
    Utils.RegisterFunc(L, -2, "DelayTime", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._g_get_DelayTime));
    Utils.RegisterFunc(L, -2, "CanStack", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._g_get_CanStack));
    Utils.RegisterFunc(L, -2, "NotStackMax", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._g_get_NotStackMax));
    Utils.RegisterFunc(L, -1, "ShieldType", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._s_set_ShieldType));
    Utils.RegisterFunc(L, -1, "OwnerNid", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._s_set_OwnerNid));
    Utils.RegisterFunc(L, -1, "MaterialType", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._s_set_MaterialType));
    Utils.RegisterFunc(L, -1, "CurShield", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._s_set_CurShield));
    Utils.RegisterFunc(L, -1, "MaxShield", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._s_set_MaxShield));
    Utils.RegisterFunc(L, -1, "Reg", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._s_set_Reg));
    Utils.RegisterFunc(L, -1, "DelayTime", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._s_set_DelayTime));
    Utils.RegisterFunc(L, -1, "CanStack", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._s_set_CanStack));
    Utils.RegisterFunc(L, -1, "NotStackMax", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._s_set_NotStackMax));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosCS_ShieldDataSyncWrap.__CreateInstance), 10, 2, 0);
    Utils.RegisterObject(L, translator, -4, "ShieldTypeFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "OwnerNidFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "MaterialTypeFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "CurShieldFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "MaxShieldFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "RegFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "DelayTimeFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "CanStackFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "NotStackMaxFieldNumber", (object) 9);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosCS_ShieldDataSyncWrap._g_get_Descriptor));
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
        CS_ShieldDataSync o = new CS_ShieldDataSync();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<CS_ShieldDataSync>(L, 2))
        {
          CS_ShieldDataSync o = new CS_ShieldDataSync((CS_ShieldDataSync) objectTranslator.GetObject(L, 2, typeof (CS_ShieldDataSync)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.CS_ShieldDataSync constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_ShieldDataSync o = ((CS_ShieldDataSync) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      CS_ShieldDataSync csObj = (CS_ShieldDataSync) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<CS_ShieldDataSync>(L, 2))
        {
          CS_ShieldDataSync other = (CS_ShieldDataSync) objectTranslator.GetObject(L, 2, typeof (CS_ShieldDataSync));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.CS_ShieldDataSync.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((CS_ShieldDataSync) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      CS_ShieldDataSync csObj = (CS_ShieldDataSync) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<CS_ShieldDataSync>(L, 2))
      {
        CS_ShieldDataSync other = (CS_ShieldDataSync) objectTranslator.GetObject(L, 2, typeof (CS_ShieldDataSync));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.CS_ShieldDataSync.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) CS_ShieldDataSync.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) CS_ShieldDataSync.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShieldType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_ShieldDataSync csObj = (CS_ShieldDataSync) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ShieldType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OwnerNid(IntPtr L)
  {
    try
    {
      CS_ShieldDataSync csObj = (CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.OwnerNid);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaterialType(IntPtr L)
  {
    try
    {
      CS_ShieldDataSync csObj = (CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MaterialType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CurShield(IntPtr L)
  {
    try
    {
      CS_ShieldDataSync csObj = (CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CurShield);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxShield(IntPtr L)
  {
    try
    {
      CS_ShieldDataSync csObj = (CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MaxShield);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Reg(IntPtr L)
  {
    try
    {
      CS_ShieldDataSync csObj = (CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Reg);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DelayTime(IntPtr L)
  {
    try
    {
      CS_ShieldDataSync csObj = (CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DelayTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CanStack(IntPtr L)
  {
    try
    {
      CS_ShieldDataSync csObj = (CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.CanStack);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NotStackMax(IntPtr L)
  {
    try
    {
      CS_ShieldDataSync csObj = (CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.NotStackMax);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ShieldType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_ShieldDataSync csObj = (CS_ShieldDataSync) objectTranslator.FastGetCSObj(L, 1);
      CS_ShieldDataSync.Types.ShieldType v;
      objectTranslator.Get<CS_ShieldDataSync.Types.ShieldType>(L, 2, out v);
      csObj.ShieldType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_OwnerNid(IntPtr L)
  {
    try
    {
      ((CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OwnerNid = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MaterialType(IntPtr L)
  {
    try
    {
      ((CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MaterialType = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CurShield(IntPtr L)
  {
    try
    {
      ((CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CurShield = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MaxShield(IntPtr L)
  {
    try
    {
      ((CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MaxShield = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Reg(IntPtr L)
  {
    try
    {
      ((CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reg = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_DelayTime(IntPtr L)
  {
    try
    {
      ((CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DelayTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CanStack(IntPtr L)
  {
    try
    {
      ((CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanStack = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_NotStackMax(IntPtr L)
  {
    try
    {
      ((CS_ShieldDataSync) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).NotStackMax = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
