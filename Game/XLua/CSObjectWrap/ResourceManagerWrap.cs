// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ResourceManagerWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UniRx.Async;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ResourceManagerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (ResourceManager);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ResourceManagerWrap.__CreateInstance), 21, 0, 0);
    Utils.RegisterFunc(L, -4, "LoadAnimationClipAsync", new lua_CSFunction(ResourceManagerWrap._m_LoadAnimationClipAsync_xlua_st_));
    Utils.RegisterFunc(L, -4, "LoadIcon", new lua_CSFunction(ResourceManagerWrap._m_LoadIcon_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSprite", new lua_CSFunction(ResourceManagerWrap._m_GetSprite_xlua_st_));
    Utils.RegisterFunc(L, -4, "HasSprite", new lua_CSFunction(ResourceManagerWrap._m_HasSprite_xlua_st_));
    Utils.RegisterFunc(L, -4, "ReturnSprite", new lua_CSFunction(ResourceManagerWrap._m_ReturnSprite_xlua_st_));
    Utils.RegisterFunc(L, -4, "LoadIconAsync", new lua_CSFunction(ResourceManagerWrap._m_LoadIconAsync_xlua_st_));
    Utils.RegisterFunc(L, -4, "LoadTexture", new lua_CSFunction(ResourceManagerWrap._m_LoadTexture_xlua_st_));
    Utils.RegisterFunc(L, -4, "UnloadAsset", new lua_CSFunction(ResourceManagerWrap._m_UnloadAsset_xlua_st_));
    Utils.RegisterFunc(L, -4, "AsyncHideAndRelease", new lua_CSFunction(ResourceManagerWrap._m_AsyncHideAndRelease_xlua_st_));
    Utils.RegisterFunc(L, -4, "HideAllEntities", new lua_CSFunction(ResourceManagerWrap._m_HideAllEntities_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetUnLoadUnUsedAssetsInterval", new lua_CSFunction(ResourceManagerWrap._m_SetUnLoadUnUsedAssetsInterval_xlua_st_));
    Utils.RegisterFunc(L, -4, "DynamicSetLoadResourceAgentHelper", new lua_CSFunction(ResourceManagerWrap._m_DynamicSetLoadResourceAgentHelper_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetResInitFinsh", new lua_CSFunction(ResourceManagerWrap._m_SetResInitFinsh_xlua_st_));
    Utils.RegisterFunc(L, -4, "AsyncRelease", new lua_CSFunction(ResourceManagerWrap._m_AsyncRelease_xlua_st_));
    Utils.RegisterFunc(L, -4, "AsyncReleaseByCoordinator", new lua_CSFunction(ResourceManagerWrap._m_AsyncReleaseByCoordinator_xlua_st_));
    Utils.RegisterFunc(L, -4, "ClearGenericPool", new lua_CSFunction(ResourceManagerWrap._m_ClearGenericPool_xlua_st_));
    Utils.RegisterFunc(L, -4, "LoadGameObject", new lua_CSFunction(ResourceManagerWrap._m_LoadGameObject_xlua_st_));
    Utils.RegisterFunc(L, -4, "LoadText", new lua_CSFunction(ResourceManagerWrap._m_LoadText_xlua_st_));
    Utils.RegisterFunc(L, -4, "ShutDown", new lua_CSFunction(ResourceManagerWrap._m_ShutDown_xlua_st_));
    Utils.RegisterFunc(L, -4, "HasAsset", new lua_CSFunction(ResourceManagerWrap._m_HasAsset_xlua_st_));
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "ResourceManager does not have a constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadAnimationClipAsync_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UniTask<AnimationClip> uniTask = ResourceManager.LoadAnimationClipAsync(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) uniTask;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadIcon_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<CallBack<Sprite>>(L, 2) && objectTranslator.Assignable<CallBack>(L, 3))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        CallBack<Sprite> callBack1 = objectTranslator.GetDelegate<CallBack<Sprite>>(L, 2);
        CallBack callBack2 = objectTranslator.GetDelegate<CallBack>(L, 3);
        CallBack<Sprite> loadAssetSuccessCallbacks = callBack1;
        CallBack loadAssetFailureCallbacks = callBack2;
        ResourceManager.LoadIcon(resID, loadAssetSuccessCallbacks, loadAssetFailureCallbacks);
        return 0;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<CallBack<Sprite>>(L, 2))
      {
        ResourceManager.LoadIcon(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), objectTranslator.GetDelegate<CallBack<Sprite>>(L, 2));
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<CallBack<Sprite>>(L, 2) && objectTranslator.Assignable<CallBack>(L, 3))
      {
        string assetName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        CallBack<Sprite> callBack3 = objectTranslator.GetDelegate<CallBack<Sprite>>(L, 2);
        CallBack callBack4 = objectTranslator.GetDelegate<CallBack>(L, 3);
        CallBack<Sprite> loadAssetSuccessCallbacks = callBack3;
        CallBack loadAssetFailureCallbacks = callBack4;
        ResourceManager.LoadIcon(assetName, loadAssetSuccessCallbacks, loadAssetFailureCallbacks);
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (objectTranslator.Assignable<CallBack<Sprite>>(L, 2))
        {
          ResourceManager.LoadIcon(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetDelegate<CallBack<Sprite>>(L, 2));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to ResourceManager.LoadIcon!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSprite_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sprite sprite = ResourceManager.GetSprite(XLua.LuaDLL.Lua.lua_tostring(L, 1), (Texture2D) objectTranslator.GetObject(L, 2, typeof (Texture2D)));
      objectTranslator.Push(L, (object) sprite);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasSprite_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = ResourceManager.HasSprite(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReturnSprite_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string spriteName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      IntPtr L1 = L;
      System.Type type = typeof (Sprite);
      Sprite sprite = (Sprite) objectTranslator.GetObject(L1, 2, type);
      ResourceManager.ReturnSprite(spriteName, sprite);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadIconAsync_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        UniTask<Sprite> o = ResourceManager.LoadIconAsync(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        UniTask<Sprite> o = ResourceManager.LoadIconAsync(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<Action<Sprite>>(L, 2))
      {
        ResourceManager.LoadIconAsync(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), objectTranslator.GetDelegate<Action<Sprite>>(L, 2));
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (objectTranslator.Assignable<Action<Sprite>>(L, 2))
        {
          ResourceManager.LoadIconAsync(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetDelegate<Action<Sprite>>(L, 2));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to ResourceManager.LoadIconAsync!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadTexture_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<CallBack<Texture>>(L, 2) && objectTranslator.Assignable<CallBack>(L, 3))
      {
        string assetName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        CallBack<Texture> callBack1 = objectTranslator.GetDelegate<CallBack<Texture>>(L, 2);
        CallBack callBack2 = objectTranslator.GetDelegate<CallBack>(L, 3);
        CallBack<Texture> loadAssetSuccessCallbacks = callBack1;
        CallBack loadAssetFailureCallbacks = callBack2;
        ResourceManager.LoadTexture(assetName, loadAssetSuccessCallbacks, loadAssetFailureCallbacks);
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<CallBack<Texture>>(L, 2))
        {
          ResourceManager.LoadTexture(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetDelegate<CallBack<Texture>>(L, 2));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to ResourceManager.LoadTexture!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnloadAsset_xlua_st_(IntPtr L)
  {
    try
    {
      ResourceManager.UnloadAsset(ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (object)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AsyncHideAndRelease_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UniTask uniTask = ResourceManager.AsyncHideAndRelease();
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) uniTask;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HideAllEntities_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UniTask uniTask = ResourceManager.HideAllEntities();
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) uniTask;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetUnLoadUnUsedAssetsInterval_xlua_st_(IntPtr L)
  {
    try
    {
      ResourceManager.SetUnLoadUnUsedAssetsInterval((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DynamicSetLoadResourceAgentHelper_xlua_st_(IntPtr L)
  {
    try
    {
      ResourceManager.DynamicSetLoadResourceAgentHelper(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetResInitFinsh_xlua_st_(IntPtr L)
  {
    try
    {
      ResourceManager.SetResInitFinsh();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AsyncRelease_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UniTask uniTask = ResourceManager.AsyncRelease();
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) uniTask;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AsyncReleaseByCoordinator_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UniTask uniTask = ResourceManager.AsyncReleaseByCoordinator();
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) uniTask;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearGenericPool_xlua_st_(IntPtr L)
  {
    try
    {
      ResourceManager.ClearGenericPool();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadGameObject_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<Action<GameObject>>(L, 2))
      {
        ResourceManager.LoadGameObject(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), objectTranslator.GetDelegate<Action<GameObject>>(L, 2));
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<Action<GameObject>>(L, 2))
        {
          ResourceManager.LoadGameObject(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetDelegate<Action<GameObject>>(L, 2));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to ResourceManager.LoadGameObject!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadText_xlua_st_(IntPtr L)
  {
    try
    {
      string str = ResourceManager.LoadText(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ShutDown_xlua_st_(IntPtr L)
  {
    try
    {
      ResourceManager.ShutDown();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasAsset_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = ResourceManager.HasAsset(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
