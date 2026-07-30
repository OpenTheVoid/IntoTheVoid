// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.WheelManagerWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using TPS.RunTime;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class WheelManagerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (WheelManager);
    Utils.BeginObjectRegister(type, L, translator, 0, 17, 1, 0);
    Utils.RegisterFunc(L, -3, "Init", new lua_CSFunction(WheelManagerWrap._m_Init));
    Utils.RegisterFunc(L, -3, "UnInit", new lua_CSFunction(WheelManagerWrap._m_UnInit));
    Utils.RegisterFunc(L, -3, "IsStayBuildArea", new lua_CSFunction(WheelManagerWrap._m_IsStayBuildArea));
    Utils.RegisterFunc(L, -3, "GetBuildState", new lua_CSFunction(WheelManagerWrap._m_GetBuildState));
    Utils.RegisterFunc(L, -3, "GetIsPCPlatform", new lua_CSFunction(WheelManagerWrap._m_GetIsPCPlatform));
    Utils.RegisterFunc(L, -3, "Clear", new lua_CSFunction(WheelManagerWrap._m_Clear));
    Utils.RegisterFunc(L, -3, "InitGridSquareBuild", new lua_CSFunction(WheelManagerWrap._m_InitGridSquareBuild));
    Utils.RegisterFunc(L, -3, "WheelCreateTower", new lua_CSFunction(WheelManagerWrap._m_WheelCreateTower));
    Utils.RegisterFunc(L, -3, "Build", new lua_CSFunction(WheelManagerWrap._m_Build));
    Utils.RegisterFunc(L, -3, "CancelBuild", new lua_CSFunction(WheelManagerWrap._m_CancelBuild));
    Utils.RegisterFunc(L, -3, "RotatePreview", new lua_CSFunction(WheelManagerWrap._m_RotatePreview));
    Utils.RegisterFunc(L, -3, "SetWheelUIEnable", new lua_CSFunction(WheelManagerWrap._m_SetWheelUIEnable));
    Utils.RegisterFunc(L, -3, "ResetGridSquare", new lua_CSFunction(WheelManagerWrap._m_ResetGridSquare));
    Utils.RegisterFunc(L, -3, "EnterRemoveMode", new lua_CSFunction(WheelManagerWrap._m_EnterRemoveMode));
    Utils.RegisterFunc(L, -3, "Remove", new lua_CSFunction(WheelManagerWrap._m_Remove));
    Utils.RegisterFunc(L, -3, "CancelRemove", new lua_CSFunction(WheelManagerWrap._m_CancelRemove));
    Utils.RegisterFunc(L, -3, "ChangeText", new lua_CSFunction(WheelManagerWrap._m_ChangeText));
    Utils.RegisterFunc(L, -2, "isBuilding", new lua_CSFunction(WheelManagerWrap._g_get_isBuilding));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(WheelManagerWrap.__CreateInstance), 1, 0, 0);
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
        WheelManager o = new WheelManager();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to WheelManager constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Init(IntPtr L)
  {
    try
    {
      ((Singleton<WheelManager>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Init();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnInit(IntPtr L)
  {
    try
    {
      ((Singleton<WheelManager>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnInit();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsStayBuildArea(IntPtr L)
  {
    try
    {
      bool stackPos = ((WheelManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsStayBuildArea();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBuildState(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuildStateType buildState = ((WheelManager) objectTranslator.FastGetCSObj(L, 1)).GetBuildState();
      objectTranslator.Push(L, (object) buildState);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIsPCPlatform(IntPtr L)
  {
    try
    {
      bool isPcPlatform = ((WheelManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsPCPlatform();
      XLua.LuaDLL.Lua.lua_pushboolean(L, isPcPlatform);
      return 1;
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
      ((WheelManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InitGridSquareBuild(IntPtr L)
  {
    try
    {
      ((WheelManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InitGridSquareBuild();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WheelCreateTower(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WheelManager csObj = (WheelManager) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<ItemData>(L, 3) && objectTranslator.Assignable<CreateBeObjectSuccessCallback>(L, 4))
      {
        int alliedLevelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        ItemData itemData = (ItemData) objectTranslator.GetObject(L, 3, typeof (ItemData));
        CreateBeObjectSuccessCallback callBack = objectTranslator.GetDelegate<CreateBeObjectSuccessCallback>(L, 4);
        csObj.WheelCreateTower(alliedLevelID, itemData, callBack);
        return 0;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<ItemData>(L, 3))
          {
            int alliedLevelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
            ItemData itemData = (ItemData) objectTranslator.GetObject(L, 3, typeof (ItemData));
            csObj.WheelCreateTower(alliedLevelID, itemData);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to WheelManager.WheelCreateTower!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Build(IntPtr L)
  {
    try
    {
      ((WheelManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Build();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CancelBuild(IntPtr L)
  {
    try
    {
      ((WheelManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CancelBuild();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RotatePreview(IntPtr L)
  {
    try
    {
      ((WheelManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RotatePreview();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetWheelUIEnable(IntPtr L)
  {
    try
    {
      ((WheelManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetWheelUIEnable(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetGridSquare(IntPtr L)
  {
    try
    {
      ((WheelManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetGridSquare();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnterRemoveMode(IntPtr L)
  {
    try
    {
      ((WheelManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterRemoveMode();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Remove(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool stackPos = ((WheelManager) objectTranslator.FastGetCSObj(L, 1)).Remove((AlliedUnit) objectTranslator.GetObject(L, 2, typeof (AlliedUnit)));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CancelRemove(IntPtr L)
  {
    try
    {
      ((WheelManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CancelRemove();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeText(IntPtr L)
  {
    try
    {
      ((WheelManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ChangeText();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isBuilding(IntPtr L)
  {
    try
    {
      WheelManager csObj = (WheelManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isBuilding);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
