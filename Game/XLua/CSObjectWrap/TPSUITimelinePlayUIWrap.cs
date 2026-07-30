// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSUITimelinePlayUIWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSUITimelinePlayUIWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (TimelinePlayUI);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 1, 1);
    Utils.RegisterFunc(L, -3, "SetCanSkip", new lua_CSFunction(TPSUITimelinePlayUIWrap._m_SetCanSkip));
    Utils.RegisterFunc(L, -2, "canSkip", new lua_CSFunction(TPSUITimelinePlayUIWrap._g_get_canSkip));
    Utils.RegisterFunc(L, -1, "canSkip", new lua_CSFunction(TPSUITimelinePlayUIWrap._s_set_canSkip));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSUITimelinePlayUIWrap.__CreateInstance), 1, 0, 0);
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
        TimelinePlayUI o = new TimelinePlayUI();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.UI.TimelinePlayUI constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCanSkip(IntPtr L)
  {
    try
    {
      ((TimelinePlayUI) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetCanSkip(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_canSkip(IntPtr L)
  {
    try
    {
      TimelinePlayUI csObj = (TimelinePlayUI) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.canSkip);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_canSkip(IntPtr L)
  {
    try
    {
      ((TimelinePlayUI) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).canSkip = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
