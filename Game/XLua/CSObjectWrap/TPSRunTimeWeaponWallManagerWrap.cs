// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeWeaponWallManagerWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.BuildSystem;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeWeaponWallManagerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (WeaponWallManager);
    Utils.BeginObjectRegister(type, L, translator, 0, 36, 8, 8);
    Utils.RegisterFunc(L, -3, "GetUILocalPos", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_GetUILocalPos));
    Utils.RegisterFunc(L, -3, "InitLockArea", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_InitLockArea));
    Utils.RegisterFunc(L, -3, "OnEnterWeaponWall", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_OnEnterWeaponWall));
    Utils.RegisterFunc(L, -3, "HideTweenCamera", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_HideTweenCamera));
    Utils.RegisterFunc(L, -3, "OnExitWeaponWall", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_OnExitWeaponWall));
    Utils.RegisterFunc(L, -3, "ResetAllWeapons", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_ResetAllWeapons));
    Utils.RegisterFunc(L, -3, "ShowWallWeapons", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_ShowWallWeapons));
    Utils.RegisterFunc(L, -3, "AddToUsedGridMap", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_AddToUsedGridMap));
    Utils.RegisterFunc(L, -3, "RemoveFromUsedGridMap", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_RemoveFromUsedGridMap));
    Utils.RegisterFunc(L, -3, "CheckCanPut", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_CheckCanPut));
    Utils.RegisterFunc(L, -3, "EnterPreviewState", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_EnterPreviewState));
    Utils.RegisterFunc(L, -3, "ExitPreviewState", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_ExitPreviewState));
    Utils.RegisterFunc(L, -3, "EnterBuildState", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_EnterBuildState));
    Utils.RegisterFunc(L, -3, "ExitBuildState", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_ExitBuildState));
    Utils.RegisterFunc(L, -3, "ShowGrids", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_ShowGrids));
    Utils.RegisterFunc(L, -3, "EnterClickEditState", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_EnterClickEditState));
    Utils.RegisterFunc(L, -3, "ExitClickEditState", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_ExitClickEditState));
    Utils.RegisterFunc(L, -3, "OnPickWeapon", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_OnPickWeapon));
    Utils.RegisterFunc(L, -3, "OnDragCamera", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_OnDragCamera));
    Utils.RegisterFunc(L, -3, "SetCameraPos", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_SetCameraPos));
    Utils.RegisterFunc(L, -3, "RotateWeapon", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_RotateWeapon));
    Utils.RegisterFunc(L, -3, "OnReleaseWeapon", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_OnReleaseWeapon));
    Utils.RegisterFunc(L, -3, "OnRemoveWeapon", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_OnRemoveWeapon));
    Utils.RegisterFunc(L, -3, "AddDragEndHandler", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_AddDragEndHandler));
    Utils.RegisterFunc(L, -3, "RemoveDragEndHandler", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_RemoveDragEndHandler));
    Utils.RegisterFunc(L, -3, "AddDragCameraHander", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_AddDragCameraHander));
    Utils.RegisterFunc(L, -3, "RemoveDragCameraHandler", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_RemoveDragCameraHandler));
    Utils.RegisterFunc(L, -3, "AddDragWallItemHander", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_AddDragWallItemHander));
    Utils.RegisterFunc(L, -3, "RemoveDragWallItemHander", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_RemoveDragWallItemHander));
    Utils.RegisterFunc(L, -3, "AddClickWallItemHander", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_AddClickWallItemHander));
    Utils.RegisterFunc(L, -3, "RemoveClickWallItemHander", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_RemoveClickWallItemHander));
    Utils.RegisterFunc(L, -3, "AddRotateWallItemHander", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_AddRotateWallItemHander));
    Utils.RegisterFunc(L, -3, "RemoveRotateWallItemHander", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_RemoveRotateWallItemHander));
    Utils.RegisterFunc(L, -3, "AddRemoveWallItemHander", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_AddRemoveWallItemHander));
    Utils.RegisterFunc(L, -3, "RemoveRemoveWallItemHander", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_RemoveRemoveWallItemHander));
    Utils.RegisterFunc(L, -3, "Clear", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._m_Clear));
    Utils.RegisterFunc(L, -2, "HoldingBuildCtrl", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._g_get_HoldingBuildCtrl));
    Utils.RegisterFunc(L, -2, "WrongStateItemId", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._g_get_WrongStateItemId));
    Utils.RegisterFunc(L, -2, "totalAreaCount", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._g_get_totalAreaCount));
    Utils.RegisterFunc(L, -2, "unlockAreaCount", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._g_get_unlockAreaCount));
    Utils.RegisterFunc(L, -2, "OnshowWeaponDict", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._g_get_OnshowWeaponDict));
    Utils.RegisterFunc(L, -2, "EditWeaponItemId", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._g_get_EditWeaponItemId));
    Utils.RegisterFunc(L, -2, "usedGridMap", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._g_get_usedGridMap));
    Utils.RegisterFunc(L, -2, "onLockGridMap", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._g_get_onLockGridMap));
    Utils.RegisterFunc(L, -1, "HoldingBuildCtrl", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._s_set_HoldingBuildCtrl));
    Utils.RegisterFunc(L, -1, "WrongStateItemId", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._s_set_WrongStateItemId));
    Utils.RegisterFunc(L, -1, "totalAreaCount", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._s_set_totalAreaCount));
    Utils.RegisterFunc(L, -1, "unlockAreaCount", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._s_set_unlockAreaCount));
    Utils.RegisterFunc(L, -1, "OnshowWeaponDict", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._s_set_OnshowWeaponDict));
    Utils.RegisterFunc(L, -1, "EditWeaponItemId", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._s_set_EditWeaponItemId));
    Utils.RegisterFunc(L, -1, "usedGridMap", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._s_set_usedGridMap));
    Utils.RegisterFunc(L, -1, "onLockGridMap", new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap._s_set_onLockGridMap));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSRunTimeWeaponWallManagerWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        WeaponWallManager o = new WeaponWallManager();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.WeaponWallManager constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUILocalPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponWallManager csObj = (WeaponWallManager) objectTranslator.FastGetCSObj(L, 1);
      RectTransform trans = (RectTransform) objectTranslator.GetObject(L, 2, typeof (RectTransform));
      Vector3 val;
      objectTranslator.Get(L, 3, out val);
      Vector2 uiLocalPos = csObj.GetUILocalPos(trans, val);
      objectTranslator.PushUnityEngineVector2(L, uiLocalPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InitLockArea(IntPtr L)
  {
    try
    {
      WeaponWallManager csObj = (WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int areaCount = num1;
      int unlockCount = num2;
      csObj.InitLockArea(areaCount, unlockCount);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnEnterWeaponWall(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((WeaponWallManager) objectTranslator.FastGetCSObj(L, 1)).OnEnterWeaponWall((Transform) objectTranslator.GetObject(L, 2, typeof (Transform)), (GameObject) objectTranslator.GetObject(L, 3, typeof (GameObject)), (Transform) objectTranslator.GetObject(L, 4, typeof (Transform)), (Camera) objectTranslator.GetObject(L, 5, typeof (Camera)), (Transform) objectTranslator.GetObject(L, 6, typeof (Transform)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HideTweenCamera(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HideTweenCamera();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnExitWeaponWall(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnExitWeaponWall();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetAllWeapons(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((WeaponWallManager) objectTranslator.FastGetCSObj(L, 1)).ResetAllWeapons((List<WeaponData>) objectTranslator.GetObject(L, 2, typeof (List<WeaponData>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ShowWallWeapons(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((WeaponWallManager) objectTranslator.FastGetCSObj(L, 1)).ShowWallWeapons((List<WeaponData>) objectTranslator.GetObject(L, 2, typeof (List<WeaponData>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddToUsedGridMap(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((WeaponWallManager) objectTranslator.FastGetCSObj(L, 1)).AddToUsedGridMap((WeaponData) objectTranslator.GetObject(L, 2, typeof (WeaponData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveFromUsedGridMap(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((WeaponWallManager) objectTranslator.FastGetCSObj(L, 1)).RemoveFromUsedGridMap((WeaponData) objectTranslator.GetObject(L, 2, typeof (WeaponData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CheckCanPut(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponWallManager csObj = (WeaponWallManager) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<WeaponData>(L, 2) && objectTranslator.Assignable<WeaponData>(L, 3))
      {
        WeaponData data = (WeaponData) objectTranslator.GetObject(L, 2, typeof (WeaponData));
        WeaponData cullingData = (WeaponData) objectTranslator.GetObject(L, 3, typeof (WeaponData));
        bool stackPos = csObj.CheckCanPut(data, cullingData);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<WeaponData>(L, 2))
        {
          WeaponData data = (WeaponData) objectTranslator.GetObject(L, 2, typeof (WeaponData));
          bool stackPos = csObj.CheckCanPut(data);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.WeaponWallManager.CheckCanPut!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnterPreviewState(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterPreviewState();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ExitPreviewState(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitPreviewState();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnterBuildState(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterBuildState();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ExitBuildState(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitBuildState();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ShowGrids(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShowGrids(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnterClickEditState(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterClickEditState();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ExitClickEditState(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitClickEditState();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPickWeapon(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((WeaponWallManager) objectTranslator.FastGetCSObj(L, 1)).OnPickWeapon((WeaponData) objectTranslator.GetObject(L, 2, typeof (WeaponData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnDragCamera(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDragCamera((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCameraPos(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetCameraPos((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RotateWeapon(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RotateWeapon(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnReleaseWeapon(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReleaseWeapon();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnRemoveWeapon(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnRemoveWeapon(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddDragEndHandler(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((WeaponWallManager) objectTranslator.FastGetCSObj(L, 1)).AddDragEndHandler(objectTranslator.GetDelegate<Action<Vector3Int>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveDragEndHandler(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveDragEndHandler();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddDragCameraHander(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((WeaponWallManager) objectTranslator.FastGetCSObj(L, 1)).AddDragCameraHander(objectTranslator.GetDelegate<Action<float>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveDragCameraHandler(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveDragCameraHandler();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddDragWallItemHander(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((WeaponWallManager) objectTranslator.FastGetCSObj(L, 1)).AddDragWallItemHander(objectTranslator.GetDelegate<Action<int, int>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveDragWallItemHander(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveDragWallItemHander();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddClickWallItemHander(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((WeaponWallManager) objectTranslator.FastGetCSObj(L, 1)).AddClickWallItemHander(objectTranslator.GetDelegate<Action<int, Vector3>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveClickWallItemHander(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveClickWallItemHander();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddRotateWallItemHander(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((WeaponWallManager) objectTranslator.FastGetCSObj(L, 1)).AddRotateWallItemHander(objectTranslator.GetDelegate<Action<int, int, Vector2>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveRotateWallItemHander(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveRotateWallItemHander();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddRemoveWallItemHander(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((WeaponWallManager) objectTranslator.FastGetCSObj(L, 1)).AddRemoveWallItemHander(objectTranslator.GetDelegate<Action<int>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveRemoveWallItemHander(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveRemoveWallItemHander();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clear(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HoldingBuildCtrl(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponWallManager csObj = (WeaponWallManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.HoldingBuildCtrl);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WrongStateItemId(IntPtr L)
  {
    try
    {
      WeaponWallManager csObj = (WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WrongStateItemId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_totalAreaCount(IntPtr L)
  {
    try
    {
      WeaponWallManager csObj = (WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.totalAreaCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_unlockAreaCount(IntPtr L)
  {
    try
    {
      WeaponWallManager csObj = (WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.unlockAreaCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OnshowWeaponDict(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponWallManager csObj = (WeaponWallManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.OnshowWeaponDict);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EditWeaponItemId(IntPtr L)
  {
    try
    {
      WeaponWallManager csObj = (WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EditWeaponItemId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_usedGridMap(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponWallManager csObj = (WeaponWallManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.usedGridMap);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onLockGridMap(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponWallManager csObj = (WeaponWallManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onLockGridMap);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_HoldingBuildCtrl(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((WeaponWallManager) objectTranslator.FastGetCSObj(L, 1)).HoldingBuildCtrl = (PlacementSystem) objectTranslator.GetObject(L, 2, typeof (PlacementSystem));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_WrongStateItemId(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).WrongStateItemId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_totalAreaCount(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).totalAreaCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_unlockAreaCount(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).unlockAreaCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_OnshowWeaponDict(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((WeaponWallManager) objectTranslator.FastGetCSObj(L, 1)).OnshowWeaponDict = (Dictionary<int, WallRackShowItem>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, WallRackShowItem>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EditWeaponItemId(IntPtr L)
  {
    try
    {
      ((WeaponWallManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EditWeaponItemId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_usedGridMap(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((WeaponWallManager) objectTranslator.FastGetCSObj(L, 1)).usedGridMap = (Dictionary<Vector2, bool>) objectTranslator.GetObject(L, 2, typeof (Dictionary<Vector2, bool>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onLockGridMap(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((WeaponWallManager) objectTranslator.FastGetCSObj(L, 1)).onLockGridMap = (Dictionary<int, bool>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, bool>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
