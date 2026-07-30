// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSUIUIImageMaterialComponentWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.UI;
using UnityEngine;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSUIUIImageMaterialComponentWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (UIImageMaterialComponent);
    Utils.BeginObjectRegister(type, L, translator, 0, 6, 0, 0);
    Utils.RegisterFunc(L, -3, "SetImageMaterial", new lua_CSFunction(TPSUIUIImageMaterialComponentWrap._m_SetImageMaterial));
    Utils.RegisterFunc(L, -3, "ClearImageMaterial", new lua_CSFunction(TPSUIUIImageMaterialComponentWrap._m_ClearImageMaterial));
    Utils.RegisterFunc(L, -3, "LoadMaterial", new lua_CSFunction(TPSUIUIImageMaterialComponentWrap._m_LoadMaterial));
    Utils.RegisterFunc(L, -3, "UnloadMaterial", new lua_CSFunction(TPSUIUIImageMaterialComponentWrap._m_UnloadMaterial));
    Utils.RegisterFunc(L, -3, "UnloadAllMaterials", new lua_CSFunction(TPSUIUIImageMaterialComponentWrap._m_UnloadAllMaterials));
    Utils.RegisterFunc(L, -3, "OnDestroy", new lua_CSFunction(TPSUIUIImageMaterialComponentWrap._m_OnDestroy));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSUIUIImageMaterialComponentWrap.__CreateInstance), 1, 0, 0);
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
        UIImageMaterialComponent o = new UIImageMaterialComponent();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UIImageMaterialComponent constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetImageMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIImageMaterialComponent csObj = (UIImageMaterialComponent) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Image>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<Action<Material>>(L, 4))
      {
        Image image = (Image) objectTranslator.GetObject(L, 2, typeof (Image));
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        Action<Material> loaded = objectTranslator.GetDelegate<Action<Material>>(L, 4);
        csObj.SetImageMaterial(image, resID, loaded);
        return 0;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Image>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Image image = (Image) objectTranslator.GetObject(L, 2, typeof (Image));
            int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
            csObj.SetImageMaterial(image, resID);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UIImageMaterialComponent.SetImageMaterial!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearImageMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((UIImageMaterialComponent) objectTranslator.FastGetCSObj(L, 1)).ClearImageMaterial((Image) objectTranslator.GetObject(L, 2, typeof (Image)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIImageMaterialComponent csObj = (UIImageMaterialComponent) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action<Material>>(L, 3))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Action<Material> loaded = objectTranslator.GetDelegate<Action<Material>>(L, 3);
        csObj.LoadMaterial(resID, loaded);
        return 0;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          csObj.LoadMaterial(resID);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UIImageMaterialComponent.LoadMaterial!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnloadMaterial(IntPtr L)
  {
    try
    {
      ((UIImageMaterialComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnloadMaterial(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnloadAllMaterials(IntPtr L)
  {
    try
    {
      ((UIImageMaterialComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnloadAllMaterials();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnDestroy(IntPtr L)
  {
    try
    {
      ((UIImageMaterialComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDestroy();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
