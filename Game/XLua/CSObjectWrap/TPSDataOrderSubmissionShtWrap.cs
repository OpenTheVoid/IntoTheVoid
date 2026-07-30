// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataOrderSubmissionShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataOrderSubmissionShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (OrderSubmissionSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 19, 0);
    Utils.RegisterFunc(L, -3, "GetNPCName01Lg", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._m_GetNPCName01Lg));
    Utils.RegisterFunc(L, -3, "GetNPCDesc01Lg", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._m_GetNPCDesc01Lg));
    Utils.RegisterFunc(L, -3, "GetNPCName02Lg", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._m_GetNPCName02Lg));
    Utils.RegisterFunc(L, -3, "GetNPCDesc02Lg", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._m_GetNPCDesc02Lg));
    Utils.RegisterFunc(L, -3, "GetNPCName03Lg", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._m_GetNPCName03Lg));
    Utils.RegisterFunc(L, -3, "GetNPCDesc03Lg", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._m_GetNPCDesc03Lg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "Period", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_Period));
    Utils.RegisterFunc(L, -2, "AttributeType", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_AttributeType));
    Utils.RegisterFunc(L, -2, "Price01", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_Price01));
    Utils.RegisterFunc(L, -2, "OrderNum01", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_OrderNum01));
    Utils.RegisterFunc(L, -2, "NPCHeadIcon01", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_NPCHeadIcon01));
    Utils.RegisterFunc(L, -2, "NPCName01", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_NPCName01));
    Utils.RegisterFunc(L, -2, "NPCDesc01", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_NPCDesc01));
    Utils.RegisterFunc(L, -2, "Price02", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_Price02));
    Utils.RegisterFunc(L, -2, "OrderNum02", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_OrderNum02));
    Utils.RegisterFunc(L, -2, "NPCHeadIcon02", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_NPCHeadIcon02));
    Utils.RegisterFunc(L, -2, "NPCName02", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_NPCName02));
    Utils.RegisterFunc(L, -2, "NPCDesc02", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_NPCDesc02));
    Utils.RegisterFunc(L, -2, "Price03", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_Price03));
    Utils.RegisterFunc(L, -2, "OrderNum03", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_OrderNum03));
    Utils.RegisterFunc(L, -2, "NPCHeadIcon03", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_NPCHeadIcon03));
    Utils.RegisterFunc(L, -2, "NPCName03", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_NPCName03));
    Utils.RegisterFunc(L, -2, "NPCDesc03", new lua_CSFunction(TPSDataOrderSubmissionShtWrap._g_get_NPCDesc03));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataOrderSubmissionShtWrap.__CreateInstance), 1, 0, 0);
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
        OrderSubmissionSht o = new OrderSubmissionSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.OrderSubmissionSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetNPCName01Lg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string npcName01Lg = ((OrderSubmissionSht) objectTranslator.FastGetCSObj(L, 1)).GetNPCName01Lg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, npcName01Lg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetNPCDesc01Lg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string npcDesc01Lg = ((OrderSubmissionSht) objectTranslator.FastGetCSObj(L, 1)).GetNPCDesc01Lg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, npcDesc01Lg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetNPCName02Lg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string npcName02Lg = ((OrderSubmissionSht) objectTranslator.FastGetCSObj(L, 1)).GetNPCName02Lg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, npcName02Lg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetNPCDesc02Lg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string npcDesc02Lg = ((OrderSubmissionSht) objectTranslator.FastGetCSObj(L, 1)).GetNPCDesc02Lg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, npcDesc02Lg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetNPCName03Lg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string npcName03Lg = ((OrderSubmissionSht) objectTranslator.FastGetCSObj(L, 1)).GetNPCName03Lg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, npcName03Lg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetNPCDesc03Lg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string npcDesc03Lg = ((OrderSubmissionSht) objectTranslator.FastGetCSObj(L, 1)).GetNPCDesc03Lg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, npcDesc03Lg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnAfterSerialized(IntPtr L)
  {
    try
    {
      ((EERowData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnAfterSerialized();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ID(IntPtr L)
  {
    try
    {
      OrderSubmissionSht csObj = (OrderSubmissionSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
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
      OrderSubmissionSht csObj = (OrderSubmissionSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Period(IntPtr L)
  {
    try
    {
      OrderSubmissionSht csObj = (OrderSubmissionSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Period);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttributeType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      OrderSubmissionSht csObj = (OrderSubmissionSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AttributeType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Price01(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      OrderSubmissionSht csObj = (OrderSubmissionSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Price01);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OrderNum01(IntPtr L)
  {
    try
    {
      OrderSubmissionSht csObj = (OrderSubmissionSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.OrderNum01);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NPCHeadIcon01(IntPtr L)
  {
    try
    {
      OrderSubmissionSht csObj = (OrderSubmissionSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.NPCHeadIcon01);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NPCName01(IntPtr L)
  {
    try
    {
      OrderSubmissionSht csObj = (OrderSubmissionSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NPCName01);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NPCDesc01(IntPtr L)
  {
    try
    {
      OrderSubmissionSht csObj = (OrderSubmissionSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NPCDesc01);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Price02(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      OrderSubmissionSht csObj = (OrderSubmissionSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Price02);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OrderNum02(IntPtr L)
  {
    try
    {
      OrderSubmissionSht csObj = (OrderSubmissionSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.OrderNum02);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NPCHeadIcon02(IntPtr L)
  {
    try
    {
      OrderSubmissionSht csObj = (OrderSubmissionSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.NPCHeadIcon02);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NPCName02(IntPtr L)
  {
    try
    {
      OrderSubmissionSht csObj = (OrderSubmissionSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NPCName02);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NPCDesc02(IntPtr L)
  {
    try
    {
      OrderSubmissionSht csObj = (OrderSubmissionSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NPCDesc02);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Price03(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      OrderSubmissionSht csObj = (OrderSubmissionSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Price03);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OrderNum03(IntPtr L)
  {
    try
    {
      OrderSubmissionSht csObj = (OrderSubmissionSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.OrderNum03);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NPCHeadIcon03(IntPtr L)
  {
    try
    {
      OrderSubmissionSht csObj = (OrderSubmissionSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.NPCHeadIcon03);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NPCName03(IntPtr L)
  {
    try
    {
      OrderSubmissionSht csObj = (OrderSubmissionSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NPCName03);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NPCDesc03(IntPtr L)
  {
    try
    {
      OrderSubmissionSht csObj = (OrderSubmissionSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NPCDesc03);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
