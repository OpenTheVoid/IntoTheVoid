// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSUIUIDisplayComponentWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPS.UI;
using UnityEngine.Playables;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSUIUIDisplayComponentWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (UIDisplayComponent);
    Utils.BeginObjectRegister(type, L, translator, 0, 4, 0, 0);
    Utils.RegisterFunc(L, -3, "StartLoad", new lua_CSFunction(TPSUIUIDisplayComponentWrap._m_StartLoad));
    Utils.RegisterFunc(L, -3, "AddPlayableStopAction", new lua_CSFunction(TPSUIUIDisplayComponentWrap._m_AddPlayableStopAction));
    Utils.RegisterFunc(L, -3, "Dispose", new lua_CSFunction(TPSUIUIDisplayComponentWrap._m_Dispose));
    Utils.RegisterFunc(L, -3, "SetRenderState", new lua_CSFunction(TPSUIUIDisplayComponentWrap._m_SetRenderState));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSUIUIDisplayComponentWrap.__CreateInstance), 1, 0, 0);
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
        UIDisplayComponent o = new UIDisplayComponent();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UIDisplayComponent constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StartLoad(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIDisplayComponent csObj = (UIDisplayComponent) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action<BaseObject>>(L, 3))
      {
        int displayResID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Action<BaseObject> cb = objectTranslator.GetDelegate<Action<BaseObject>>(L, 3);
        csObj.StartLoad(displayResID, cb);
        return 0;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          int displayResID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          csObj.StartLoad(displayResID);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UIDisplayComponent.StartLoad!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddPlayableStopAction(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((UIDisplayComponent) objectTranslator.FastGetCSObj(L, 1)).AddPlayableStopAction((PlayableDirector) objectTranslator.GetObject(L, 2, typeof (PlayableDirector)), objectTranslator.GetDelegate<Action>(L, 3));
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
      ((UIDisplayComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRenderState(IntPtr L)
  {
    try
    {
      ((UIDisplayComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetRenderState();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
