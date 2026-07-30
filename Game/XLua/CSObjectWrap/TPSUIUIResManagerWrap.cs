// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSUIUIResManagerWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.UI;
using System;
using TPS.RunTime;
using TPS.UI;
using UI.ThreeDimensional;
using UniRx.Async;
using UnityEngine;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSUIUIResManagerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (UIResManager);
    Utils.BeginObjectRegister(type, L, translator, 0, 26, 4, 0);
    Utils.RegisterFunc(L, -3, "Init", new lua_CSFunction(TPSUIUIResManagerWrap._m_Init));
    Utils.RegisterFunc(L, -3, "UnInit", new lua_CSFunction(TPSUIUIResManagerWrap._m_UnInit));
    Utils.RegisterFunc(L, -3, "Dispose", new lua_CSFunction(TPSUIUIResManagerWrap._m_Dispose));
    Utils.RegisterFunc(L, -3, "GetSerialID", new lua_CSFunction(TPSUIUIResManagerWrap._m_GetSerialID));
    Utils.RegisterFunc(L, -3, "ReleaseAllLoadingUIForms", new lua_CSFunction(TPSUIUIResManagerWrap._m_ReleaseAllLoadingUIForms));
    Utils.RegisterFunc(L, -3, "AddUIFormReleaseData", new lua_CSFunction(TPSUIUIResManagerWrap._m_AddUIFormReleaseData));
    Utils.RegisterFunc(L, -3, "IsLoadingAssets", new lua_CSFunction(TPSUIUIResManagerWrap._m_IsLoadingAssets));
    Utils.RegisterFunc(L, -3, "UnspawnAsset", new lua_CSFunction(TPSUIUIResManagerWrap._m_UnspawnAsset));
    Utils.RegisterFunc(L, -3, "SetLocked", new lua_CSFunction(TPSUIUIResManagerWrap._m_SetLocked));
    Utils.RegisterFunc(L, -3, "ReleaseAllWindowAsset", new lua_CSFunction(TPSUIUIResManagerWrap._m_ReleaseAllWindowAsset));
    Utils.RegisterFunc(L, -3, "ReleaseAllAsset", new lua_CSFunction(TPSUIUIResManagerWrap._m_ReleaseAllAsset));
    Utils.RegisterFunc(L, -3, "ReleaseAsset", new lua_CSFunction(TPSUIUIResManagerWrap._m_ReleaseAsset));
    Utils.RegisterFunc(L, -3, "OpenWindowWithSerialID", new lua_CSFunction(TPSUIUIResManagerWrap._m_OpenWindowWithSerialID));
    Utils.RegisterFunc(L, -3, "PreloadUIAsset", new lua_CSFunction(TPSUIUIResManagerWrap._m_PreloadUIAsset));
    Utils.RegisterFunc(L, -3, "LoadAssets", new lua_CSFunction(TPSUIUIResManagerWrap._m_LoadAssets));
    Utils.RegisterFunc(L, -3, "LoadAssetWithSerialID", new lua_CSFunction(TPSUIUIResManagerWrap._m_LoadAssetWithSerialID));
    Utils.RegisterFunc(L, -3, "UnloadSprite", new lua_CSFunction(TPSUIUIResManagerWrap._m_UnloadSprite));
    Utils.RegisterFunc(L, -3, "SetImgSprite", new lua_CSFunction(TPSUIUIResManagerWrap._m_SetImgSprite));
    Utils.RegisterFunc(L, -3, "ClearAllDynamicSprite", new lua_CSFunction(TPSUIUIResManagerWrap._m_ClearAllDynamicSprite));
    Utils.RegisterFunc(L, -3, "ClearNullUseSprite", new lua_CSFunction(TPSUIUIResManagerWrap._m_ClearNullUseSprite));
    Utils.RegisterFunc(L, -3, "Load3DConfig", new lua_CSFunction(TPSUIUIResManagerWrap._m_Load3DConfig));
    Utils.RegisterFunc(L, -3, "PreLoad3DObj", new lua_CSFunction(TPSUIUIResManagerWrap._m_PreLoad3DObj));
    Utils.RegisterFunc(L, -3, "ReleaseAll3DObject", new lua_CSFunction(TPSUIUIResManagerWrap._m_ReleaseAll3DObject));
    Utils.RegisterFunc(L, -3, "Get3DUIData", new lua_CSFunction(TPSUIUIResManagerWrap._m_Get3DUIData));
    Utils.RegisterFunc(L, -3, "Recycle3DUiData", new lua_CSFunction(TPSUIUIResManagerWrap._m_Recycle3DUiData));
    Utils.RegisterFunc(L, -3, "OpenUIFormSuccess", new lua_CSFunction(TPSUIUIResManagerWrap._e_OpenUIFormSuccess));
    Utils.RegisterFunc(L, -2, "ui3dConfig", new lua_CSFunction(TPSUIUIResManagerWrap._g_get_ui3dConfig));
    Utils.RegisterFunc(L, -2, "pcFontSwitchConfig", new lua_CSFunction(TPSUIUIResManagerWrap._g_get_pcFontSwitchConfig));
    Utils.RegisterFunc(L, -2, "ui3dVolume", new lua_CSFunction(TPSUIUIResManagerWrap._g_get_ui3dVolume));
    Utils.RegisterFunc(L, -2, "Stats", new lua_CSFunction(TPSUIUIResManagerWrap._g_get_Stats));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSUIUIResManagerWrap.__CreateInstance), 1, 0, 0);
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
        UIResManager o = new UIResManager();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UIResManager constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Init(IntPtr L)
  {
    try
    {
      ((Singleton<UIResManager>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Init();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnInit(IntPtr L)
  {
    try
    {
      ((Singleton<UIResManager>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnInit();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Dispose(IntPtr L)
  {
    try
    {
      ((UIResManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSerialID(IntPtr L)
  {
    try
    {
      uint serialId = ((UIResManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetSerialID();
      XLua.LuaDLL.Lua.xlua_pushuint(L, serialId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReleaseAllLoadingUIForms(IntPtr L)
  {
    try
    {
      ((UIResManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReleaseAllLoadingUIForms();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddUIFormReleaseData(IntPtr L)
  {
    try
    {
      ((UIResManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AddUIFormReleaseData(XLua.LuaDLL.Lua.xlua_touint(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsLoadingAssets(IntPtr L)
  {
    try
    {
      bool stackPos = ((UIResManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsLoadingAssets(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnspawnAsset(IntPtr L)
  {
    try
    {
      ((UIResManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnspawnAsset(XLua.LuaDLL.Lua.xlua_touint(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLocked(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((UIResManager) objectTranslator.FastGetCSObj(L, 1)).SetLocked((GameObject) objectTranslator.GetObject(L, 2, typeof (GameObject)), XLua.LuaDLL.Lua.lua_toboolean(L, 3));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReleaseAllWindowAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UniTask o = ((UIResManager) objectTranslator.FastGetCSObj(L, 1)).ReleaseAllWindowAsset();
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReleaseAllAsset(IntPtr L)
  {
    try
    {
      ((UIResManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReleaseAllAsset();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReleaseAsset(IntPtr L)
  {
    try
    {
      ((UIResManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReleaseAsset(XLua.LuaDLL.Lua.xlua_touint(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OpenWindowWithSerialID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool stackPos = ((UIResManager) objectTranslator.FastGetCSObj(L, 1)).OpenWindowWithSerialID(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), XLua.LuaDLL.Lua.xlua_touint(L, 3), objectTranslator.GetDelegate<Action<uint, GameObject>>(L, 4), (GameObject) objectTranslator.GetObject(L, 5, typeof (GameObject)), XLua.LuaDLL.Lua.lua_toboolean(L, 6));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PreloadUIAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIResManager csObj = (UIResManager) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<uint, GameObject>>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        string assetPath = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Action<uint, GameObject> cbFun = objectTranslator.GetDelegate<Action<uint, GameObject>>(L, 3);
        int windowID = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        csObj.PreloadUIAsset(assetPath, cbFun, windowID);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<Action<uint, GameObject>>(L, 3))
        {
          string assetPath = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          Action<uint, GameObject> cbFun = objectTranslator.GetDelegate<Action<uint, GameObject>>(L, 3);
          csObj.PreloadUIAsset(assetPath, cbFun);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UIResManager.PreloadUIAsset!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadAssets(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      uint num = ((UIResManager) objectTranslator.FastGetCSObj(L, 1)).LoadAssets(XLua.LuaDLL.Lua.lua_tostring(L, 2), objectTranslator.GetDelegate<Action<uint, GameObject>>(L, 3), (GameObject) objectTranslator.GetObject(L, 4, typeof (GameObject)), XLua.LuaDLL.Lua.lua_toboolean(L, 5));
      XLua.LuaDLL.Lua.xlua_pushuint(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadAssetWithSerialID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool stackPos = ((UIResManager) objectTranslator.FastGetCSObj(L, 1)).LoadAssetWithSerialID(XLua.LuaDLL.Lua.xlua_touint(L, 2), XLua.LuaDLL.Lua.lua_tostring(L, 3), objectTranslator.GetDelegate<Action<uint, GameObject>>(L, 4), (GameObject) objectTranslator.GetObject(L, 5, typeof (GameObject)), XLua.LuaDLL.Lua.lua_toboolean(L, 6), XLua.LuaDLL.Lua.xlua_tointeger(L, 7));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnloadSprite(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIResManager csObj = (UIResManager) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<Image>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Image img = (Image) objectTranslator.GetObject(L, 2, typeof (Image));
        bool setNull = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        csObj.UnloadSprite(img, setNull);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Image>(L, 2))
        {
          Image img = (Image) objectTranslator.GetObject(L, 2, typeof (Image));
          csObj.UnloadSprite(img);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UIResManager.UnloadSprite!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetImgSprite(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIResManager csObj = (UIResManager) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Image>(L, 2) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action>(L, 4))
      {
        Image img = (Image) objectTranslator.GetObject(L, 2, typeof (Image));
        string resPath = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        Action callBack = objectTranslator.GetDelegate<Action>(L, 4);
        csObj.SetImgSprite(img, resPath, callBack);
        return 0;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Image>(L, 2))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
              goto label_8;
          }
          Image img = (Image) objectTranslator.GetObject(L, 2, typeof (Image));
          string resPath = XLua.LuaDLL.Lua.lua_tostring(L, 3);
          csObj.SetImgSprite(img, resPath);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UIResManager.SetImgSprite!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearAllDynamicSprite(IntPtr L)
  {
    try
    {
      ((UIResManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearAllDynamicSprite();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearNullUseSprite(IntPtr L)
  {
    try
    {
      ((UIResManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearNullUseSprite();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Load3DConfig(IntPtr L)
  {
    try
    {
      ((UIResManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Load3DConfig();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PreLoad3DObj(IntPtr L)
  {
    try
    {
      UIResManager csObj = (UIResManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int sizeType = num1;
      int num3 = num2;
      csObj.PreLoad3DObj(sizeType, num3);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReleaseAll3DObject(IntPtr L)
  {
    try
    {
      ((UIResManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReleaseAll3DObject();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Get3DUIData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObjectData o = ((UIResManager) objectTranslator.FastGetCSObj(L, 1)).Get3DUIData(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Recycle3DUiData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((UIResManager) objectTranslator.FastGetCSObj(L, 1)).Recycle3DUiData((UIObjectData) objectTranslator.GetObject(L, 2, typeof (UIObjectData)), XLua.LuaDLL.Lua.xlua_tointeger(L, 3));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ui3dConfig(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIResManager csObj = (UIResManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ui3dConfig);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_pcFontSwitchConfig(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIResManager csObj = (UIResManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.pcFontSwitchConfig);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ui3dVolume(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIResManager csObj = (UIResManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ui3dVolume);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Stats(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIResManager csObj = (UIResManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Stats);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_OpenUIFormSuccess(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      UIResManager csObj = (UIResManager) objectTranslator.FastGetCSObj(L, 1);
      EventHandler<OpenLuaWindowSuccessEventArgs> eventHandler = objectTranslator.GetDelegate<EventHandler<OpenLuaWindowSuccessEventArgs>>(L, 3);
      if (eventHandler == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#3 need System.EventHandler<GameFramework.UI.OpenLuaWindowSuccessEventArgs>!");
      if (num == 3)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "+"))
        {
          csObj.OpenUIFormSuccess += eventHandler;
          return 0;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "-"))
        {
          csObj.OpenUIFormSuccess -= eventHandler;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UIResManager.OpenUIFormSuccess!");
    return 0;
  }
}
