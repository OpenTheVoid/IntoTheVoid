// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.SuperScrollViewLoopListViewItem2Wrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using SuperScrollView;
using System;
using System.Collections.Generic;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class SuperScrollViewLoopListViewItem2Wrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (LoopListViewItem2);
    Utils.BeginObjectRegister(type, L, translator, 0, 9, 30, 22);
    Utils.RegisterFunc(L, -3, "Initial", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._m_Initial));
    Utils.RegisterFunc(L, -3, "SetCompositeReallyCount", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._m_SetCompositeReallyCount));
    Utils.RegisterFunc(L, -3, "HideOrShowSelfByScale", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._m_HideOrShowSelfByScale));
    Utils.RegisterFunc(L, -3, "SetCompositeChildActive", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._m_SetCompositeChildActive));
    Utils.RegisterFunc(L, -3, "SetSelfActive", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._m_SetSelfActive));
    Utils.RegisterFunc(L, -3, "GetCompositeChild", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._m_GetCompositeChild));
    Utils.RegisterFunc(L, -3, "GetChildCount", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._m_GetChildCount));
    Utils.RegisterFunc(L, -3, "ForceUpdateCompositeItemPos", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._m_ForceUpdateCompositeItemPos));
    Utils.RegisterFunc(L, -3, "UpdateCompositeItemCount", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._m_UpdateCompositeItemCount));
    Utils.RegisterFunc(L, -2, "CompositeReallyCount", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_CompositeReallyCount));
    Utils.RegisterFunc(L, -2, "UserObjectData", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_UserObjectData));
    Utils.RegisterFunc(L, -2, "UserIntData1", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_UserIntData1));
    Utils.RegisterFunc(L, -2, "UserIntData2", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_UserIntData2));
    Utils.RegisterFunc(L, -2, "UserStringData1", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_UserStringData1));
    Utils.RegisterFunc(L, -2, "UserStringData2", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_UserStringData2));
    Utils.RegisterFunc(L, -2, "DistanceWithViewPortSnapCenter", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_DistanceWithViewPortSnapCenter));
    Utils.RegisterFunc(L, -2, "StartPosOffset", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_StartPosOffset));
    Utils.RegisterFunc(L, -2, "ItemCreatedCheckFrameCount", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_ItemCreatedCheckFrameCount));
    Utils.RegisterFunc(L, -2, "Padding", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_Padding));
    Utils.RegisterFunc(L, -2, "CachedRectTransform", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_CachedRectTransform));
    Utils.RegisterFunc(L, -2, "ItemPrefabName", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_ItemPrefabName));
    Utils.RegisterFunc(L, -2, "ItemIndex", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_ItemIndex));
    Utils.RegisterFunc(L, -2, "ItemId", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_ItemId));
    Utils.RegisterFunc(L, -2, "IsInitHandlerCalled", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_IsInitHandlerCalled));
    Utils.RegisterFunc(L, -2, "ParentListView", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_ParentListView));
    Utils.RegisterFunc(L, -2, "TopY", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_TopY));
    Utils.RegisterFunc(L, -2, "BottomY", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_BottomY));
    Utils.RegisterFunc(L, -2, "LeftX", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_LeftX));
    Utils.RegisterFunc(L, -2, "RightX", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_RightX));
    Utils.RegisterFunc(L, -2, "ItemSize", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_ItemSize));
    Utils.RegisterFunc(L, -2, "ItemSizeWithPadding", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_ItemSizeWithPadding));
    Utils.RegisterFunc(L, -2, "mIsCompositeItem", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_mIsCompositeItem));
    Utils.RegisterFunc(L, -2, "mCompositeChild", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_mCompositeChild));
    Utils.RegisterFunc(L, -2, "mSubItemSortType", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_mSubItemSortType));
    Utils.RegisterFunc(L, -2, "subItemFixedCount", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_subItemFixedCount));
    Utils.RegisterFunc(L, -2, "subItemSpacing", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_subItemSpacing));
    Utils.RegisterFunc(L, -2, "subItemSpacingAlignType", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_subItemSpacingAlignType));
    Utils.RegisterFunc(L, -2, "childActiveType", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_childActiveType));
    Utils.RegisterFunc(L, -2, "selfActiveType", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._g_get_selfActiveType));
    Utils.RegisterFunc(L, -1, "UserObjectData", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_UserObjectData));
    Utils.RegisterFunc(L, -1, "UserIntData1", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_UserIntData1));
    Utils.RegisterFunc(L, -1, "UserIntData2", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_UserIntData2));
    Utils.RegisterFunc(L, -1, "UserStringData1", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_UserStringData1));
    Utils.RegisterFunc(L, -1, "UserStringData2", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_UserStringData2));
    Utils.RegisterFunc(L, -1, "DistanceWithViewPortSnapCenter", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_DistanceWithViewPortSnapCenter));
    Utils.RegisterFunc(L, -1, "StartPosOffset", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_StartPosOffset));
    Utils.RegisterFunc(L, -1, "ItemCreatedCheckFrameCount", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_ItemCreatedCheckFrameCount));
    Utils.RegisterFunc(L, -1, "Padding", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_Padding));
    Utils.RegisterFunc(L, -1, "ItemPrefabName", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_ItemPrefabName));
    Utils.RegisterFunc(L, -1, "ItemIndex", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_ItemIndex));
    Utils.RegisterFunc(L, -1, "ItemId", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_ItemId));
    Utils.RegisterFunc(L, -1, "IsInitHandlerCalled", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_IsInitHandlerCalled));
    Utils.RegisterFunc(L, -1, "ParentListView", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_ParentListView));
    Utils.RegisterFunc(L, -1, "mIsCompositeItem", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_mIsCompositeItem));
    Utils.RegisterFunc(L, -1, "mCompositeChild", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_mCompositeChild));
    Utils.RegisterFunc(L, -1, "mSubItemSortType", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_mSubItemSortType));
    Utils.RegisterFunc(L, -1, "subItemFixedCount", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_subItemFixedCount));
    Utils.RegisterFunc(L, -1, "subItemSpacing", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_subItemSpacing));
    Utils.RegisterFunc(L, -1, "subItemSpacingAlignType", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_subItemSpacingAlignType));
    Utils.RegisterFunc(L, -1, "childActiveType", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_childActiveType));
    Utils.RegisterFunc(L, -1, "selfActiveType", new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap._s_set_selfActiveType));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(SuperScrollViewLoopListViewItem2Wrap.__CreateInstance), 1, 0, 0);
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
        LoopListViewItem2 o = new LoopListViewItem2();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to SuperScrollView.LoopListViewItem2 constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Initial(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initial();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCompositeReallyCount(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetCompositeReallyCount(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HideOrShowSelfByScale(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HideOrShowSelfByScale(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCompositeChildActive(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
      int index = num1;
      int num2 = flag ? 1 : 0;
      csObj.SetCompositeChildActive(index, num2 != 0);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSelfActive(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetSelfActive(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCompositeChild(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject compositeChild = ((LoopListViewItem2) objectTranslator.FastGetCSObj(L, 1)).GetCompositeChild(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.Push(L, (object) compositeChild);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetChildCount(IntPtr L)
  {
    try
    {
      int childCount = ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetChildCount();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, childCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ForceUpdateCompositeItemPos(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ForceUpdateCompositeItemPos();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdateCompositeItemCount(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateCompositeItemCount();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CompositeReallyCount(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CompositeReallyCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UserObjectData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListViewItem2 csObj = (LoopListViewItem2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushAny(L, csObj.UserObjectData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UserIntData1(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.UserIntData1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UserIntData2(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.UserIntData2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UserStringData1(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.UserStringData1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UserStringData2(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.UserStringData2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DistanceWithViewPortSnapCenter(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DistanceWithViewPortSnapCenter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StartPosOffset(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.StartPosOffset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemCreatedCheckFrameCount(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemCreatedCheckFrameCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Padding(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Padding);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CachedRectTransform(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListViewItem2 csObj = (LoopListViewItem2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CachedRectTransform);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemPrefabName(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ItemPrefabName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemIndex(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemIndex);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemId(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsInitHandlerCalled(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsInitHandlerCalled);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ParentListView(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListViewItem2 csObj = (LoopListViewItem2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ParentListView);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TopY(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.TopY);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BottomY(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.BottomY);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LeftX(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.LeftX);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RightX(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.RightX);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemSize(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ItemSize);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemSizeWithPadding(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ItemSizeWithPadding);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mIsCompositeItem(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.mIsCompositeItem);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mCompositeChild(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListViewItem2 csObj = (LoopListViewItem2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.mCompositeChild);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mSubItemSortType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListViewItem2 csObj = (LoopListViewItem2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.mSubItemSortType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_subItemFixedCount(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.subItemFixedCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_subItemSpacing(IntPtr L)
  {
    try
    {
      LoopListViewItem2 csObj = (LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.subItemSpacing);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_subItemSpacingAlignType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListViewItem2 csObj = (LoopListViewItem2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.subItemSpacingAlignType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_childActiveType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListViewItem2 csObj = (LoopListViewItem2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.childActiveType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_selfActiveType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListViewItem2 csObj = (LoopListViewItem2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.selfActiveType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UserObjectData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LoopListViewItem2) objectTranslator.FastGetCSObj(L, 1)).UserObjectData = objectTranslator.GetObject(L, 2, typeof (object));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UserIntData1(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UserIntData1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UserIntData2(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UserIntData2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UserStringData1(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UserStringData1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UserStringData2(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UserStringData2 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_DistanceWithViewPortSnapCenter(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DistanceWithViewPortSnapCenter = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_StartPosOffset(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StartPosOffset = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ItemCreatedCheckFrameCount(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ItemCreatedCheckFrameCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Padding(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Padding = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ItemPrefabName(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ItemPrefabName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ItemIndex(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ItemIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ItemId(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ItemId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IsInitHandlerCalled(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInitHandlerCalled = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ParentListView(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LoopListViewItem2) objectTranslator.FastGetCSObj(L, 1)).ParentListView = (LoopListView2) objectTranslator.GetObject(L, 2, typeof (LoopListView2));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_mIsCompositeItem(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).mIsCompositeItem = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_mCompositeChild(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LoopListViewItem2) objectTranslator.FastGetCSObj(L, 1)).mCompositeChild = (List<Transform>) objectTranslator.GetObject(L, 2, typeof (List<Transform>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_mSubItemSortType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListViewItem2 csObj = (LoopListViewItem2) objectTranslator.FastGetCSObj(L, 1);
      SubItemSortType v;
      objectTranslator.Get<SubItemSortType>(L, 2, out v);
      csObj.mSubItemSortType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_subItemFixedCount(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).subItemFixedCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_subItemSpacing(IntPtr L)
  {
    try
    {
      ((LoopListViewItem2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).subItemSpacing = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_subItemSpacingAlignType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListViewItem2 csObj = (LoopListViewItem2) objectTranslator.FastGetCSObj(L, 1);
      LoopListViewItem2.CompositeSpacingAlignType v;
      objectTranslator.Get<LoopListViewItem2.CompositeSpacingAlignType>(L, 2, out v);
      csObj.subItemSpacingAlignType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_childActiveType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListViewItem2 csObj = (LoopListViewItem2) objectTranslator.FastGetCSObj(L, 1);
      SubItemActiveType v;
      objectTranslator.Get<SubItemActiveType>(L, 2, out v);
      csObj.childActiveType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_selfActiveType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListViewItem2 csObj = (LoopListViewItem2) objectTranslator.FastGetCSObj(L, 1);
      SubItemActiveType v;
      objectTranslator.Get<SubItemActiveType>(L, 2, out v);
      csObj.selfActiveType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
