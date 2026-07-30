// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.WheelManager2Wrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using TPS.RunTime;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class WheelManager2Wrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (WheelManager2);
    Utils.BeginObjectRegister(type, L, translator, 0, 5, 2, 0);
    Utils.RegisterFunc(L, -3, "Init", new lua_CSFunction(WheelManager2Wrap._m_Init));
    Utils.RegisterFunc(L, -3, "UnInit", new lua_CSFunction(WheelManager2Wrap._m_UnInit));
    Utils.RegisterFunc(L, -3, "WheelCreateTower", new lua_CSFunction(WheelManager2Wrap._m_WheelCreateTower));
    Utils.RegisterFunc(L, -3, "Remove", new lua_CSFunction(WheelManager2Wrap._m_Remove));
    Utils.RegisterFunc(L, -3, "GetIsPCPlatform", new lua_CSFunction(WheelManager2Wrap._m_GetIsPCPlatform));
    Utils.RegisterFunc(L, -2, "gridSelector", new lua_CSFunction(WheelManager2Wrap._g_get_gridSelector));
    Utils.RegisterFunc(L, -2, "buildStateType", new lua_CSFunction(WheelManager2Wrap._g_get_buildStateType));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(WheelManager2Wrap.__CreateInstance), 1, 1, 1);
    Utils.RegisterFunc(L, -2, "LIMITCOUNT", new lua_CSFunction(WheelManager2Wrap._g_get_LIMITCOUNT));
    Utils.RegisterFunc(L, -1, "LIMITCOUNT", new lua_CSFunction(WheelManager2Wrap._s_set_LIMITCOUNT));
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
        WheelManager2 o = new WheelManager2();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to WheelManager2 constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Init(IntPtr L)
  {
    try
    {
      ((Singleton<WheelManager2>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Init();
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
      ((Singleton<WheelManager2>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnInit();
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
      WheelManager2 csObj = (WheelManager2) objectTranslator.FastGetCSObj(L, 1);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to WheelManager2.WheelCreateTower!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Remove(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool stackPos = ((WheelManager2) objectTranslator.FastGetCSObj(L, 1)).Remove((AlliedUnit) objectTranslator.GetObject(L, 2, typeof (AlliedUnit)));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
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
      bool isPcPlatform = ((WheelManager2) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsPCPlatform();
      XLua.LuaDLL.Lua.lua_pushboolean(L, isPcPlatform);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_gridSelector(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WheelManager2 csObj = (WheelManager2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.gridSelector);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_buildStateType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WheelManager2 csObj = (WheelManager2) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.buildStateType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LIMITCOUNT(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, WheelManager2.LIMITCOUNT);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LIMITCOUNT(IntPtr L)
  {
    try
    {
      WheelManager2.LIMITCOUNT = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
