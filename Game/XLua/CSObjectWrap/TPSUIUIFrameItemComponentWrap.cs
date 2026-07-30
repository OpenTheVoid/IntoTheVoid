// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSUIUIFrameItemComponentWrap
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

public class TPSUIUIFrameItemComponentWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (UIFrameItemComponent);
    Utils.BeginObjectRegister(type, L, translator, 0, 3, 0, 0);
    Utils.RegisterFunc(L, -3, "ShowModel", new lua_CSFunction(TPSUIUIFrameItemComponentWrap._m_ShowModel));
    Utils.RegisterFunc(L, -3, "AddPlayableStopAction", new lua_CSFunction(TPSUIUIFrameItemComponentWrap._m_AddPlayableStopAction));
    Utils.RegisterFunc(L, -3, "Dispose", new lua_CSFunction(TPSUIUIFrameItemComponentWrap._m_Dispose));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSUIUIFrameItemComponentWrap.__CreateInstance), 1, 0, 0);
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
        UIFrameItemComponent o = new UIFrameItemComponent();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UIFrameItemComponent constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ShowModel(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIFrameItemComponent csObj = (UIFrameItemComponent) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action<BaseObject>>(L, 3))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Action<BaseObject> loadCallBack = objectTranslator.GetDelegate<Action<BaseObject>>(L, 3);
        csObj.ShowModel(resID, loadCallBack);
        return 0;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          csObj.ShowModel(resID);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.UIFrameItemComponent.ShowModel!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddPlayableStopAction(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((UIFrameItemComponent) objectTranslator.FastGetCSObj(L, 1)).AddPlayableStopAction((PlayableDirector) objectTranslator.GetObject(L, 2, typeof (PlayableDirector)), objectTranslator.GetDelegate<Action>(L, 3));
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
      ((UIFrameItemComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
