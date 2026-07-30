// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.SuperScrollViewLoopListView2Wrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using SuperScrollView;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class SuperScrollViewLoopListView2Wrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (LoopListView2);
    Utils.BeginObjectRegister(type, L, translator, 0, 34, 24, 11);
    Utils.RegisterFunc(L, -3, "GetItemPrefabConfData", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_GetItemPrefabConfData));
    Utils.RegisterFunc(L, -3, "GetFirstItemPrefab", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_GetFirstItemPrefab));
    Utils.RegisterFunc(L, -3, "OnItemPrefabChanged", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_OnItemPrefabChanged));
    Utils.RegisterFunc(L, -3, "UpdateCompositeItemCount", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_UpdateCompositeItemCount));
    Utils.RegisterFunc(L, -3, "InitListView", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_InitListView));
    Utils.RegisterFunc(L, -3, "InitListView2", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_InitListView2));
    Utils.RegisterFunc(L, -3, "ResetListView", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_ResetListView));
    Utils.RegisterFunc(L, -3, "SetListItemCount", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_SetListItemCount));
    Utils.RegisterFunc(L, -3, "GetShownItemByItemIndex", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_GetShownItemByItemIndex));
    Utils.RegisterFunc(L, -3, "GetShownItemNearestItemIndex", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_GetShownItemNearestItemIndex));
    Utils.RegisterFunc(L, -3, "GetShownItemByIndex", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_GetShownItemByIndex));
    Utils.RegisterFunc(L, -3, "GetShownItemByIndexWithoutCheck", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_GetShownItemByIndexWithoutCheck));
    Utils.RegisterFunc(L, -3, "GetIndexInShownItemList", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_GetIndexInShownItemList));
    Utils.RegisterFunc(L, -3, "DoActionForEachShownItem", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_DoActionForEachShownItem));
    Utils.RegisterFunc(L, -3, "GetPrefabShowCount", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_GetPrefabShowCount));
    Utils.RegisterFunc(L, -3, "NewListViewItem", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_NewListViewItem));
    Utils.RegisterFunc(L, -3, "OnItemSizeChanged", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_OnItemSizeChanged));
    Utils.RegisterFunc(L, -3, "RefreshItemByItemIndex", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_RefreshItemByItemIndex));
    Utils.RegisterFunc(L, -3, "FinishSnapImmediately", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_FinishSnapImmediately));
    Utils.RegisterFunc(L, -3, "MovePanelToItemIndex", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_MovePanelToItemIndex));
    Utils.RegisterFunc(L, -3, "RefreshAllShownItem", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_RefreshAllShownItem));
    Utils.RegisterFunc(L, -3, "RefreshAllShownItemWithFirstIndex", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_RefreshAllShownItemWithFirstIndex));
    Utils.RegisterFunc(L, -3, "RefreshAllShownItemWithFirstIndexAndPos", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_RefreshAllShownItemWithFirstIndexAndPos));
    Utils.RegisterFunc(L, -3, "OnBeginDrag", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_OnBeginDrag));
    Utils.RegisterFunc(L, -3, "OnEndDrag", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_OnEndDrag));
    Utils.RegisterFunc(L, -3, "OnDrag", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_OnDrag));
    Utils.RegisterFunc(L, -3, "GetItemCornerPosInViewPort", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_GetItemCornerPosInViewPort));
    Utils.RegisterFunc(L, -3, "ForceUpdateWithCount", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_ForceUpdateWithCount));
    Utils.RegisterFunc(L, -3, "UpdateAllShownItemSnapData", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_UpdateAllShownItemSnapData));
    Utils.RegisterFunc(L, -3, "ClearSnapData", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_ClearSnapData));
    Utils.RegisterFunc(L, -3, "SetSnapTargetItemIndex", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_SetSnapTargetItemIndex));
    Utils.RegisterFunc(L, -3, "ForceSnapUpdateCheck", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_ForceSnapUpdateCheck));
    Utils.RegisterFunc(L, -3, "UpdateListView", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_UpdateListView));
    Utils.RegisterFunc(L, -3, "OnClose", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._m_OnClose));
    Utils.RegisterFunc(L, -2, "ArrangeType", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_ArrangeType));
    Utils.RegisterFunc(L, -2, "TopPadding", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_TopPadding));
    Utils.RegisterFunc(L, -2, "ItemPrefabDataList", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_ItemPrefabDataList));
    Utils.RegisterFunc(L, -2, "ItemList", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_ItemList));
    Utils.RegisterFunc(L, -2, "ItemShowCount", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_ItemShowCount));
    Utils.RegisterFunc(L, -2, "IsVertList", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_IsVertList));
    Utils.RegisterFunc(L, -2, "ItemTotalCount", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_ItemTotalCount));
    Utils.RegisterFunc(L, -2, "ContainerTrans", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_ContainerTrans));
    Utils.RegisterFunc(L, -2, "ScrollRect", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_ScrollRect));
    Utils.RegisterFunc(L, -2, "IsDraging", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_IsDraging));
    Utils.RegisterFunc(L, -2, "ItemSnapEnable", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_ItemSnapEnable));
    Utils.RegisterFunc(L, -2, "SupportScrollBar", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_SupportScrollBar));
    Utils.RegisterFunc(L, -2, "SnapMoveDefaultMaxAbsVec", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_SnapMoveDefaultMaxAbsVec));
    Utils.RegisterFunc(L, -2, "ShownItemCount", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_ShownItemCount));
    Utils.RegisterFunc(L, -2, "ViewPortSize", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_ViewPortSize));
    Utils.RegisterFunc(L, -2, "ViewPortWidth", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_ViewPortWidth));
    Utils.RegisterFunc(L, -2, "ViewPortHeight", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_ViewPortHeight));
    Utils.RegisterFunc(L, -2, "CurSnapNearestItemIndex", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_CurSnapNearestItemIndex));
    Utils.RegisterFunc(L, -2, "mOnBeginDragAction", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_mOnBeginDragAction));
    Utils.RegisterFunc(L, -2, "mOnDragingAction", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_mOnDragingAction));
    Utils.RegisterFunc(L, -2, "mOnEndDragAction", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_mOnEndDragAction));
    Utils.RegisterFunc(L, -2, "mOnSnapItemFinished", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_mOnSnapItemFinished));
    Utils.RegisterFunc(L, -2, "mOnSnapNearestChanged", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_mOnSnapNearestChanged));
    Utils.RegisterFunc(L, -2, "OnListViewStart", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._g_get_OnListViewStart));
    Utils.RegisterFunc(L, -1, "ArrangeType", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._s_set_ArrangeType));
    Utils.RegisterFunc(L, -1, "TopPadding", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._s_set_TopPadding));
    Utils.RegisterFunc(L, -1, "ItemSnapEnable", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._s_set_ItemSnapEnable));
    Utils.RegisterFunc(L, -1, "SupportScrollBar", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._s_set_SupportScrollBar));
    Utils.RegisterFunc(L, -1, "SnapMoveDefaultMaxAbsVec", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._s_set_SnapMoveDefaultMaxAbsVec));
    Utils.RegisterFunc(L, -1, "mOnBeginDragAction", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._s_set_mOnBeginDragAction));
    Utils.RegisterFunc(L, -1, "mOnDragingAction", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._s_set_mOnDragingAction));
    Utils.RegisterFunc(L, -1, "mOnEndDragAction", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._s_set_mOnEndDragAction));
    Utils.RegisterFunc(L, -1, "mOnSnapItemFinished", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._s_set_mOnSnapItemFinished));
    Utils.RegisterFunc(L, -1, "mOnSnapNearestChanged", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._s_set_mOnSnapNearestChanged));
    Utils.RegisterFunc(L, -1, "OnListViewStart", new lua_CSFunction(SuperScrollViewLoopListView2Wrap._s_set_OnListViewStart));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(SuperScrollViewLoopListView2Wrap.__CreateInstance), 1, 0, 0);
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
        LoopListView2 o = new LoopListView2();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to SuperScrollView.LoopListView2 constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetItemPrefabConfData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemPrefabConfData itemPrefabConfData = ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).GetItemPrefabConfData(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) itemPrefabConfData);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetFirstItemPrefab(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemPrefabConfData firstItemPrefab = ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).GetFirstItemPrefab();
      objectTranslator.Push(L, (object) firstItemPrefab);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnItemPrefabChanged(IntPtr L)
  {
    try
    {
      ((LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnItemPrefabChanged(XLua.LuaDLL.Lua.lua_tostring(L, 2));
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
      ((LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateCompositeItemCount();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InitListView(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Func<LoopListView2, int, LoopListViewItem2>>(L, 3) && objectTranslator.Assignable<LoopListViewInitParam>(L, 4))
      {
        int itemTotalCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Func<LoopListView2, int, LoopListViewItem2> onGetItemByIndex = objectTranslator.GetDelegate<Func<LoopListView2, int, LoopListViewItem2>>(L, 3);
        LoopListViewInitParam initParam = (LoopListViewInitParam) objectTranslator.GetObject(L, 4, typeof (LoopListViewInitParam));
        csObj.InitListView(itemTotalCount, onGetItemByIndex, initParam);
        return 0;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<Func<LoopListView2, int, LoopListViewItem2>>(L, 3))
          {
            int itemTotalCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
            Func<LoopListView2, int, LoopListViewItem2> onGetItemByIndex = objectTranslator.GetDelegate<Func<LoopListView2, int, LoopListViewItem2>>(L, 3);
            csObj.InitListView(itemTotalCount, onGetItemByIndex);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to SuperScrollView.LoopListView2.InitListView!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InitListView2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action<int, LoopListViewItem2>>(L, 3) && objectTranslator.Assignable<Func<int, bool>>(L, 4) && objectTranslator.Assignable<Func<int, string>>(L, 5) && objectTranslator.Assignable<LoopListViewInitParam>(L, 6))
      {
        int itemTotalCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Action<int, LoopListViewItem2> onRefreshFun = objectTranslator.GetDelegate<Action<int, LoopListViewItem2>>(L, 3);
        Func<int, bool> isCreateItemFun = objectTranslator.GetDelegate<Func<int, bool>>(L, 4);
        Func<int, string> onGetItemNameFun = objectTranslator.GetDelegate<Func<int, string>>(L, 5);
        LoopListViewInitParam initParam = (LoopListViewInitParam) objectTranslator.GetObject(L, 6, typeof (LoopListViewInitParam));
        csObj.InitListView2(itemTotalCount, onRefreshFun, isCreateItemFun, onGetItemNameFun, initParam);
        return 0;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action<int, LoopListViewItem2>>(L, 3) && objectTranslator.Assignable<Func<int, bool>>(L, 4) && objectTranslator.Assignable<Func<int, string>>(L, 5))
      {
        int itemTotalCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Action<int, LoopListViewItem2> onRefreshFun = objectTranslator.GetDelegate<Action<int, LoopListViewItem2>>(L, 3);
        Func<int, bool> isCreateItemFun = objectTranslator.GetDelegate<Func<int, bool>>(L, 4);
        Func<int, string> onGetItemNameFun = objectTranslator.GetDelegate<Func<int, string>>(L, 5);
        csObj.InitListView2(itemTotalCount, onRefreshFun, isCreateItemFun, onGetItemNameFun);
        return 0;
      }
      if (num == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<Action<int, LoopListViewItem2>>(L, 3))
          {
            if (objectTranslator.Assignable<Func<int, bool>>(L, 4))
            {
              int itemTotalCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
              Action<int, LoopListViewItem2> onRefreshFun = objectTranslator.GetDelegate<Action<int, LoopListViewItem2>>(L, 3);
              Func<int, bool> isCreateItemFun = objectTranslator.GetDelegate<Func<int, bool>>(L, 4);
              csObj.InitListView2(itemTotalCount, onRefreshFun, isCreateItemFun);
              return 0;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to SuperScrollView.LoopListView2.InitListView2!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetListView(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool resetPos = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        csObj.ResetListView(resetPos);
        return 0;
      }
      if (num == 1)
      {
        csObj.ResetListView();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to SuperScrollView.LoopListView2.ResetListView!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetListItemCount(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int itemCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        bool resetPos = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        csObj.SetListItemCount(itemCount, resetPos);
        return 0;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          int itemCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          csObj.SetListItemCount(itemCount);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to SuperScrollView.LoopListView2.SetListItemCount!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShownItemByItemIndex(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListViewItem2 shownItemByItemIndex = ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).GetShownItemByItemIndex(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.Push(L, (object) shownItemByItemIndex);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShownItemNearestItemIndex(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListViewItem2 nearestItemIndex = ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).GetShownItemNearestItemIndex(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.Push(L, (object) nearestItemIndex);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShownItemByIndex(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListViewItem2 shownItemByIndex = ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).GetShownItemByIndex(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.Push(L, (object) shownItemByIndex);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShownItemByIndexWithoutCheck(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListViewItem2 indexWithoutCheck = ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).GetShownItemByIndexWithoutCheck(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.Push(L, (object) indexWithoutCheck);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIndexInShownItemList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int indexInShownItemList = ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).GetIndexInShownItemList((LoopListViewItem2) objectTranslator.GetObject(L, 2, typeof (LoopListViewItem2)));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, indexInShownItemList);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DoActionForEachShownItem(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).DoActionForEachShownItem(objectTranslator.GetDelegate<Action<LoopListViewItem2, object>>(L, 2), objectTranslator.GetObject(L, 3, typeof (object)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPrefabShowCount(IntPtr L)
  {
    try
    {
      int prefabShowCount = ((LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPrefabShowCount(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, prefabShowCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_NewListViewItem(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string itemPrefabName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        LoopListViewItem2 o = csObj.NewListViewItem(itemPrefabName);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 1)
      {
        LoopListViewItem2 o = csObj.NewListViewItem();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to SuperScrollView.LoopListView2.NewListViewItem!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnItemSizeChanged(IntPtr L)
  {
    try
    {
      ((LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnItemSizeChanged(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RefreshItemByItemIndex(IntPtr L)
  {
    try
    {
      ((LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshItemByItemIndex(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FinishSnapImmediately(IntPtr L)
  {
    try
    {
      ((LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FinishSnapImmediately();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MovePanelToItemIndex(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        int itemIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float offset = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool ignoreDistanceClamp = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        csObj.MovePanelToItemIndex(itemIndex, offset, ignoreDistanceClamp);
        return 0;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int itemIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float offset = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        csObj.MovePanelToItemIndex(itemIndex, offset);
        return 0;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          int itemIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          csObj.MovePanelToItemIndex(itemIndex);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to SuperScrollView.LoopListView2.MovePanelToItemIndex!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RefreshAllShownItem(IntPtr L)
  {
    try
    {
      ((LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshAllShownItem();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RefreshAllShownItemWithFirstIndex(IntPtr L)
  {
    try
    {
      ((LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshAllShownItemWithFirstIndex(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RefreshAllShownItemWithFirstIndexAndPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      int firstItemIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      Vector3 val;
      objectTranslator.Get(L, 3, out val);
      csObj.RefreshAllShownItemWithFirstIndexAndPos(firstItemIndex, val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBeginDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).OnBeginDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnEndDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).OnEndDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).OnDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetItemCornerPosInViewPort(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<LoopListViewItem2>(L, 2) && objectTranslator.Assignable<ItemCornerEnum>(L, 3))
      {
        LoopListViewItem2 loopListViewItem2 = (LoopListViewItem2) objectTranslator.GetObject(L, 2, typeof (LoopListViewItem2));
        ItemCornerEnum v;
        objectTranslator.Get<ItemCornerEnum>(L, 3, out v);
        Vector3 cornerPosInViewPort = csObj.GetItemCornerPosInViewPort(loopListViewItem2, v);
        objectTranslator.PushUnityEngineVector3(L, cornerPosInViewPort);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<LoopListViewItem2>(L, 2))
        {
          LoopListViewItem2 loopListViewItem2 = (LoopListViewItem2) objectTranslator.GetObject(L, 2, typeof (LoopListViewItem2));
          Vector3 cornerPosInViewPort = csObj.GetItemCornerPosInViewPort(loopListViewItem2);
          objectTranslator.PushUnityEngineVector3(L, cornerPosInViewPort);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to SuperScrollView.LoopListView2.GetItemCornerPosInViewPort!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ForceUpdateWithCount(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int count = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        bool resetListView = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        csObj.ForceUpdateWithCount(count, resetListView);
        return 0;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          int count = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          csObj.ForceUpdateWithCount(count);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to SuperScrollView.LoopListView2.ForceUpdateWithCount!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdateAllShownItemSnapData(IntPtr L)
  {
    try
    {
      ((LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateAllShownItemSnapData();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearSnapData(IntPtr L)
  {
    try
    {
      ((LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearSnapData();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSnapTargetItemIndex(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int itemIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float moveMaxAbsVec = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        csObj.SetSnapTargetItemIndex(itemIndex, moveMaxAbsVec);
        return 0;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          int itemIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          csObj.SetSnapTargetItemIndex(itemIndex);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to SuperScrollView.LoopListView2.SetSnapTargetItemIndex!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ForceSnapUpdateCheck(IntPtr L)
  {
    try
    {
      ((LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ForceSnapUpdateCheck();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdateListView(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double distanceForRecycle0 = (double) num1;
      double distanceForRecycle1 = (double) num2;
      double distanceForNew0 = (double) num3;
      double distanceForNew1 = (double) num4;
      csObj.UpdateListView((float) distanceForRecycle0, (float) distanceForRecycle1, (float) distanceForNew0, (float) distanceForNew1);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnClose(IntPtr L)
  {
    try
    {
      ((LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnClose();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ArrangeType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ArrangeType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TopPadding(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.TopPadding);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemPrefabDataList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ItemPrefabDataList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ItemList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemShowCount(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemShowCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsVertList(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsVertList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemTotalCount(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemTotalCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ContainerTrans(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ContainerTrans);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ScrollRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ScrollRect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsDraging(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsDraging);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemSnapEnable(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.ItemSnapEnable);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SupportScrollBar(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.SupportScrollBar);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SnapMoveDefaultMaxAbsVec(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.SnapMoveDefaultMaxAbsVec);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShownItemCount(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShownItemCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ViewPortSize(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ViewPortSize);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ViewPortWidth(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ViewPortWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ViewPortHeight(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ViewPortHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CurSnapNearestItemIndex(IntPtr L)
  {
    try
    {
      LoopListView2 csObj = (LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CurSnapNearestItemIndex);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mOnBeginDragAction(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.mOnBeginDragAction);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mOnDragingAction(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.mOnDragingAction);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mOnEndDragAction(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.mOnEndDragAction);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mOnSnapItemFinished(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.mOnSnapItemFinished);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mOnSnapNearestChanged(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.mOnSnapNearestChanged);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OnListViewStart(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.OnListViewStart);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ArrangeType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 csObj = (LoopListView2) objectTranslator.FastGetCSObj(L, 1);
      ListItemArrangeType v;
      objectTranslator.Get<ListItemArrangeType>(L, 2, out v);
      csObj.ArrangeType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TopPadding(IntPtr L)
  {
    try
    {
      ((LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TopPadding = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ItemSnapEnable(IntPtr L)
  {
    try
    {
      ((LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ItemSnapEnable = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SupportScrollBar(IntPtr L)
  {
    try
    {
      ((LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SupportScrollBar = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SnapMoveDefaultMaxAbsVec(IntPtr L)
  {
    try
    {
      ((LoopListView2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SnapMoveDefaultMaxAbsVec = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_mOnBeginDragAction(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).mOnBeginDragAction = objectTranslator.GetDelegate<Action>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_mOnDragingAction(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).mOnDragingAction = objectTranslator.GetDelegate<Action>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_mOnEndDragAction(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).mOnEndDragAction = objectTranslator.GetDelegate<Action>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_mOnSnapItemFinished(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).mOnSnapItemFinished = objectTranslator.GetDelegate<Action<LoopListView2, LoopListViewItem2>>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_mOnSnapNearestChanged(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).mOnSnapNearestChanged = objectTranslator.GetDelegate<Action<LoopListView2, LoopListViewItem2>>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_OnListViewStart(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LoopListView2) objectTranslator.FastGetCSObj(L, 1)).OnListViewStart = objectTranslator.GetDelegate<Action<LoopListView2>>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
