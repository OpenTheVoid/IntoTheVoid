// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataFrameCommonAccessoryShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataFrameCommonAccessoryShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (FrameCommonAccessorySht);
    Utils.BeginObjectRegister(type, L, translator, 0, 10, 30, 0);
    Utils.RegisterFunc(L, -3, "GetAccessoryNameLg", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._m_GetAccessoryNameLg));
    Utils.RegisterFunc(L, -3, "GetANameLg", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._m_GetANameLg));
    Utils.RegisterFunc(L, -3, "GetBNameLg", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._m_GetBNameLg));
    Utils.RegisterFunc(L, -3, "GetCNameLg", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._m_GetCNameLg));
    Utils.RegisterFunc(L, -3, "GetDNameLg", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._m_GetDNameLg));
    Utils.RegisterFunc(L, -3, "GetENameLg", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._m_GetENameLg));
    Utils.RegisterFunc(L, -3, "GetFNameLg", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._m_GetFNameLg));
    Utils.RegisterFunc(L, -3, "GetGNameLg", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._m_GetGNameLg));
    Utils.RegisterFunc(L, -3, "GetHNameLg", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._m_GetHNameLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "ItemID", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_ItemID));
    Utils.RegisterFunc(L, -2, "Display", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_Display));
    Utils.RegisterFunc(L, -2, "CommonAccessoryPosition", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_CommonAccessoryPosition));
    Utils.RegisterFunc(L, -2, "CommonAccessoryPartType", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_CommonAccessoryPartType));
    Utils.RegisterFunc(L, -2, "CommonAccessoryType", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_CommonAccessoryType));
    Utils.RegisterFunc(L, -2, "ShopItemID", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_ShopItemID));
    Utils.RegisterFunc(L, -2, "ResID", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_ResID));
    Utils.RegisterFunc(L, -2, "BlueprintID", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_BlueprintID));
    Utils.RegisterFunc(L, -2, "CommonAccessoryBUFF", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_CommonAccessoryBUFF));
    Utils.RegisterFunc(L, -2, "AccessoryName", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_AccessoryName));
    Utils.RegisterFunc(L, -2, "VideoPreview", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_VideoPreview));
    Utils.RegisterFunc(L, -2, "ColorCan", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_ColorCan));
    Utils.RegisterFunc(L, -2, "ACost", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_ACost));
    Utils.RegisterFunc(L, -2, "BCost", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_BCost));
    Utils.RegisterFunc(L, -2, "CCost", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_CCost));
    Utils.RegisterFunc(L, -2, "DCost", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_DCost));
    Utils.RegisterFunc(L, -2, "ECost", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_ECost));
    Utils.RegisterFunc(L, -2, "FCost", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_FCost));
    Utils.RegisterFunc(L, -2, "GCost", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_GCost));
    Utils.RegisterFunc(L, -2, "HCost", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_HCost));
    Utils.RegisterFunc(L, -2, "AName", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_AName));
    Utils.RegisterFunc(L, -2, "BName", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_BName));
    Utils.RegisterFunc(L, -2, "CName", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_CName));
    Utils.RegisterFunc(L, -2, "DName", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_DName));
    Utils.RegisterFunc(L, -2, "EName", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_EName));
    Utils.RegisterFunc(L, -2, "FName", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_FName));
    Utils.RegisterFunc(L, -2, "GName", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_GName));
    Utils.RegisterFunc(L, -2, "HName", new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap._g_get_HName));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataFrameCommonAccessoryShtWrap.__CreateInstance), 1, 0, 0);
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
        FrameCommonAccessorySht o = new FrameCommonAccessorySht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.FrameCommonAccessorySht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAccessoryNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string accessoryNameLg = ((FrameCommonAccessorySht) objectTranslator.FastGetCSObj(L, 1)).GetAccessoryNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, accessoryNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetANameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string anameLg = ((FrameCommonAccessorySht) objectTranslator.FastGetCSObj(L, 1)).GetANameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, anameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string bnameLg = ((FrameCommonAccessorySht) objectTranslator.FastGetCSObj(L, 1)).GetBNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, bnameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string cnameLg = ((FrameCommonAccessorySht) objectTranslator.FastGetCSObj(L, 1)).GetCNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, cnameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string dnameLg = ((FrameCommonAccessorySht) objectTranslator.FastGetCSObj(L, 1)).GetDNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, dnameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetENameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string enameLg = ((FrameCommonAccessorySht) objectTranslator.FastGetCSObj(L, 1)).GetENameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, enameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetFNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string fnameLg = ((FrameCommonAccessorySht) objectTranslator.FastGetCSObj(L, 1)).GetFNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, fnameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetGNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string gnameLg = ((FrameCommonAccessorySht) objectTranslator.FastGetCSObj(L, 1)).GetGNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, gnameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string hnameLg = ((FrameCommonAccessorySht) objectTranslator.FastGetCSObj(L, 1)).GetHNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, hnameLg);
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
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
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
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Display(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Display);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CommonAccessoryPosition(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CommonAccessoryPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CommonAccessoryPartType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataCommonAccessoryPartType(L, csObj.CommonAccessoryPartType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CommonAccessoryType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataCommonAccessoryType(L, csObj.CommonAccessoryType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShopItemID(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShopItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ResID(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ResID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BlueprintID(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BlueprintID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CommonAccessoryBUFF(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CommonAccessoryBUFF);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AccessoryName(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.AccessoryName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_VideoPreview(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.VideoPreview);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ColorCan(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ColorCan);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ACost(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ACost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BCost(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CCost(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DCost(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ECost(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ECost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FCost(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GCost(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HCost(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.HCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AName(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.AName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BName(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.BName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CName(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.CName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DName(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.DName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EName(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.EName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FName(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.FName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GName(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.GName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HName(IntPtr L)
  {
    try
    {
      FrameCommonAccessorySht csObj = (FrameCommonAccessorySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.HName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
