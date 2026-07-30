// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSUIUIWeaponDisplayComponentWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPS.UI;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSUIUIWeaponDisplayComponentWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (UIWeaponDisplayComponent);
    Utils.BeginObjectRegister(type, L, translator, 0, 2, 0, 0);
    Utils.RegisterFunc(L, -3, "AddCraftClaimPrimeEffect", new lua_CSFunction(TPSUIUIWeaponDisplayComponentWrap._m_AddCraftClaimPrimeEffect));
    Utils.RegisterFunc(L, -3, "Dispose", new lua_CSFunction(TPSUIUIWeaponDisplayComponentWrap._m_Dispose));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSUIUIWeaponDisplayComponentWrap.__CreateInstance), 1, 0, 0);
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
        UIWeaponDisplayComponent o = new UIWeaponDisplayComponent();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UIWeaponDisplayComponent constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddCraftClaimPrimeEffect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIWeaponDisplayComponent csObj = (UIWeaponDisplayComponent) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Transform>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<Action<BaseObject>>(L, 4))
      {
        Transform weaponTrans = (Transform) objectTranslator.GetObject(L, 2, typeof (Transform));
        int weaponInscriptionID = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        Action<BaseObject> loadCallBack = objectTranslator.GetDelegate<Action<BaseObject>>(L, 4);
        csObj.AddCraftClaimPrimeEffect(weaponTrans, weaponInscriptionID, loadCallBack);
        return 0;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Transform>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Transform weaponTrans = (Transform) objectTranslator.GetObject(L, 2, typeof (Transform));
            int weaponInscriptionID = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
            csObj.AddCraftClaimPrimeEffect(weaponTrans, weaponInscriptionID);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UIWeaponDisplayComponent.AddCraftClaimPrimeEffect!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Dispose(IntPtr L)
  {
    try
    {
      ((UIWeaponDisplayComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
