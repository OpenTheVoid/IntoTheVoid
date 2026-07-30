// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UIThreeDimensionalIUIObject3DAnimInterWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UI.ThreeDimensional;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UIThreeDimensionalIUIObject3DAnimInterWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (IUIObject3DAnimInter);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 4, 2);
    Utils.RegisterFunc(L, -2, "animResID", new lua_CSFunction(UIThreeDimensionalIUIObject3DAnimInterWrap._g_get_animResID));
    Utils.RegisterFunc(L, -2, "ParamterHashID", new lua_CSFunction(UIThreeDimensionalIUIObject3DAnimInterWrap._g_get_ParamterHashID));
    Utils.RegisterFunc(L, -2, "aniType", new lua_CSFunction(UIThreeDimensionalIUIObject3DAnimInterWrap._g_get_aniType));
    Utils.RegisterFunc(L, -2, "AnimationMode", new lua_CSFunction(UIThreeDimensionalIUIObject3DAnimInterWrap._g_get_AnimationMode));
    Utils.RegisterFunc(L, -1, "ParamterHashID", new lua_CSFunction(UIThreeDimensionalIUIObject3DAnimInterWrap._s_set_ParamterHashID));
    Utils.RegisterFunc(L, -1, "AnimationMode", new lua_CSFunction(UIThreeDimensionalIUIObject3DAnimInterWrap._s_set_AnimationMode));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UIThreeDimensionalIUIObject3DAnimInterWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UI.ThreeDimensional.IUIObject3DAnimInter does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_animResID(IntPtr L)
  {
    try
    {
      IUIObject3DAnimInter csObj = (IUIObject3DAnimInter) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.animResID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ParamterHashID(IntPtr L)
  {
    try
    {
      IUIObject3DAnimInter csObj = (IUIObject3DAnimInter) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ParamterHashID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_aniType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IUIObject3DAnimInter csObj = (IUIObject3DAnimInter) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineAnimatorControllerParameterType(L, csObj.aniType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AnimationMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IUIObject3DAnimInter csObj = (IUIObject3DAnimInter) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUIThreeDimensionalAnimationMode(L, csObj.AnimationMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ParamterHashID(IntPtr L)
  {
    try
    {
      ((IUIObject3DAnimInter) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ParamterHashID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AnimationMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IUIObject3DAnimInter csObj = (IUIObject3DAnimInter) objectTranslator.FastGetCSObj(L, 1);
      AnimationMode val;
      objectTranslator.Get(L, 2, out val);
      csObj.AnimationMode = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
