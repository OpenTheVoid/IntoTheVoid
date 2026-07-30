// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.AnimDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class AnimDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (AnimData);
    Utils.BeginObjectRegister(type, L, translator, 0, 54, 35, 35);
    Utils.RegisterFunc(L, -3, "ExecuteUpdate", new lua_CSFunction(AnimDataWrap._m_ExecuteUpdate));
    Utils.RegisterFunc(L, -3, "ExecuteCallBack", new lua_CSFunction(AnimDataWrap._m_ExecuteCallBack));
    Utils.RegisterFunc(L, -3, "AnimReplayLogic", new lua_CSFunction(AnimDataWrap._m_AnimReplayLogic));
    Utils.RegisterFunc(L, -3, "ExchangeV2", new lua_CSFunction(AnimDataWrap._m_ExchangeV2));
    Utils.RegisterFunc(L, -3, "ExchangePos", new lua_CSFunction(AnimDataWrap._m_ExchangePos));
    Utils.RegisterFunc(L, -3, "ExchangeAlpha", new lua_CSFunction(AnimDataWrap._m_ExchangeAlpha));
    Utils.RegisterFunc(L, -3, "Init", new lua_CSFunction(AnimDataWrap._m_Init));
    Utils.RegisterFunc(L, -3, "OnInit", new lua_CSFunction(AnimDataWrap._m_OnInit));
    Utils.RegisterFunc(L, -3, "CustomMethodFloat", new lua_CSFunction(AnimDataWrap._m_CustomMethodFloat));
    Utils.RegisterFunc(L, -3, "CustomMethodVector2", new lua_CSFunction(AnimDataWrap._m_CustomMethodVector2));
    Utils.RegisterFunc(L, -3, "CustomMethodVector3", new lua_CSFunction(AnimDataWrap._m_CustomMethodVector3));
    Utils.RegisterFunc(L, -3, "CustomMethodVector4", new lua_CSFunction(AnimDataWrap._m_CustomMethodVector4));
    Utils.RegisterFunc(L, -3, "BezierInit", new lua_CSFunction(AnimDataWrap._m_BezierInit));
    Utils.RegisterFunc(L, -3, "UguiAlphaInit", new lua_CSFunction(AnimDataWrap._m_UguiAlphaInit));
    Utils.RegisterFunc(L, -3, "SetUGUIAlpha", new lua_CSFunction(AnimDataWrap._m_SetUGUIAlpha));
    Utils.RegisterFunc(L, -3, "UguiColorInit", new lua_CSFunction(AnimDataWrap._m_UguiColorInit));
    Utils.RegisterFunc(L, -3, "UguiPositionInit", new lua_CSFunction(AnimDataWrap._m_UguiPositionInit));
    Utils.RegisterFunc(L, -3, "TransfromInit", new lua_CSFunction(AnimDataWrap._m_TransfromInit));
    Utils.RegisterFunc(L, -3, "AlphaInit", new lua_CSFunction(AnimDataWrap._m_AlphaInit));
    Utils.RegisterFunc(L, -3, "SetAlpha", new lua_CSFunction(AnimDataWrap._m_SetAlpha));
    Utils.RegisterFunc(L, -3, "ColorInit", new lua_CSFunction(AnimDataWrap._m_ColorInit));
    Utils.RegisterFunc(L, -3, "SetColor", new lua_CSFunction(AnimDataWrap._m_SetColor));
    Utils.RegisterFunc(L, -3, "InBack", new lua_CSFunction(AnimDataWrap._m_InBack));
    Utils.RegisterFunc(L, -3, "OutBack", new lua_CSFunction(AnimDataWrap._m_OutBack));
    Utils.RegisterFunc(L, -3, "InOutBack", new lua_CSFunction(AnimDataWrap._m_InOutBack));
    Utils.RegisterFunc(L, -3, "OutInBack", new lua_CSFunction(AnimDataWrap._m_OutInBack));
    Utils.RegisterFunc(L, -3, "InQuad", new lua_CSFunction(AnimDataWrap._m_InQuad));
    Utils.RegisterFunc(L, -3, "OutQuad", new lua_CSFunction(AnimDataWrap._m_OutQuad));
    Utils.RegisterFunc(L, -3, "InoutQuad", new lua_CSFunction(AnimDataWrap._m_InoutQuad));
    Utils.RegisterFunc(L, -3, "InCubic", new lua_CSFunction(AnimDataWrap._m_InCubic));
    Utils.RegisterFunc(L, -3, "OutCubic", new lua_CSFunction(AnimDataWrap._m_OutCubic));
    Utils.RegisterFunc(L, -3, "InoutCubic", new lua_CSFunction(AnimDataWrap._m_InoutCubic));
    Utils.RegisterFunc(L, -3, "OutinCubic", new lua_CSFunction(AnimDataWrap._m_OutinCubic));
    Utils.RegisterFunc(L, -3, "InQuart", new lua_CSFunction(AnimDataWrap._m_InQuart));
    Utils.RegisterFunc(L, -3, "OutQuart", new lua_CSFunction(AnimDataWrap._m_OutQuart));
    Utils.RegisterFunc(L, -3, "InOutQuart", new lua_CSFunction(AnimDataWrap._m_InOutQuart));
    Utils.RegisterFunc(L, -3, "OutInQuart", new lua_CSFunction(AnimDataWrap._m_OutInQuart));
    Utils.RegisterFunc(L, -3, "InQuint", new lua_CSFunction(AnimDataWrap._m_InQuint));
    Utils.RegisterFunc(L, -3, "OutQuint", new lua_CSFunction(AnimDataWrap._m_OutQuint));
    Utils.RegisterFunc(L, -3, "InOutQuint", new lua_CSFunction(AnimDataWrap._m_InOutQuint));
    Utils.RegisterFunc(L, -3, "OutInQuint", new lua_CSFunction(AnimDataWrap._m_OutInQuint));
    Utils.RegisterFunc(L, -3, "InSine", new lua_CSFunction(AnimDataWrap._m_InSine));
    Utils.RegisterFunc(L, -3, "OutSine", new lua_CSFunction(AnimDataWrap._m_OutSine));
    Utils.RegisterFunc(L, -3, "InOutSine", new lua_CSFunction(AnimDataWrap._m_InOutSine));
    Utils.RegisterFunc(L, -3, "OutInSine", new lua_CSFunction(AnimDataWrap._m_OutInSine));
    Utils.RegisterFunc(L, -3, "InExpo", new lua_CSFunction(AnimDataWrap._m_InExpo));
    Utils.RegisterFunc(L, -3, "OutExpo", new lua_CSFunction(AnimDataWrap._m_OutExpo));
    Utils.RegisterFunc(L, -3, "InOutExpo", new lua_CSFunction(AnimDataWrap._m_InOutExpo));
    Utils.RegisterFunc(L, -3, "OutInExpo", new lua_CSFunction(AnimDataWrap._m_OutInExpo));
    Utils.RegisterFunc(L, -3, "OutBounce", new lua_CSFunction(AnimDataWrap._m_OutBounce));
    Utils.RegisterFunc(L, -3, "InBounce", new lua_CSFunction(AnimDataWrap._m_InBounce));
    Utils.RegisterFunc(L, -3, "InOutBounce", new lua_CSFunction(AnimDataWrap._m_InOutBounce));
    Utils.RegisterFunc(L, -3, "OutInBounce", new lua_CSFunction(AnimDataWrap._m_OutInBounce));
    Utils.RegisterFunc(L, -3, "ShowDebug", new lua_CSFunction(AnimDataWrap._m_ShowDebug));
    Utils.RegisterFunc(L, -2, "m_animGameObejct", new lua_CSFunction(AnimDataWrap._g_get_m_animGameObejct));
    Utils.RegisterFunc(L, -2, "m_animType", new lua_CSFunction(AnimDataWrap._g_get_m_animType));
    Utils.RegisterFunc(L, -2, "m_interpolationType", new lua_CSFunction(AnimDataWrap._g_get_m_interpolationType));
    Utils.RegisterFunc(L, -2, "m_pathType", new lua_CSFunction(AnimDataWrap._g_get_m_pathType));
    Utils.RegisterFunc(L, -2, "m_repeatType", new lua_CSFunction(AnimDataWrap._g_get_m_repeatType));
    Utils.RegisterFunc(L, -2, "m_ignoreTimeScale", new lua_CSFunction(AnimDataWrap._g_get_m_ignoreTimeScale));
    Utils.RegisterFunc(L, -2, "m_delayTime", new lua_CSFunction(AnimDataWrap._g_get_m_delayTime));
    Utils.RegisterFunc(L, -2, "m_isDone", new lua_CSFunction(AnimDataWrap._g_get_m_isDone));
    Utils.RegisterFunc(L, -2, "m_currentTime", new lua_CSFunction(AnimDataWrap._g_get_m_currentTime));
    Utils.RegisterFunc(L, -2, "m_totalTime", new lua_CSFunction(AnimDataWrap._g_get_m_totalTime));
    Utils.RegisterFunc(L, -2, "m_repeatCount", new lua_CSFunction(AnimDataWrap._g_get_m_repeatCount));
    Utils.RegisterFunc(L, -2, "m_fromQ4", new lua_CSFunction(AnimDataWrap._g_get_m_fromQ4));
    Utils.RegisterFunc(L, -2, "m_toQ4", new lua_CSFunction(AnimDataWrap._g_get_m_toQ4));
    Utils.RegisterFunc(L, -2, "m_fromV4", new lua_CSFunction(AnimDataWrap._g_get_m_fromV4));
    Utils.RegisterFunc(L, -2, "m_toV4", new lua_CSFunction(AnimDataWrap._g_get_m_toV4));
    Utils.RegisterFunc(L, -2, "m_fromV3", new lua_CSFunction(AnimDataWrap._g_get_m_fromV3));
    Utils.RegisterFunc(L, -2, "m_toV3", new lua_CSFunction(AnimDataWrap._g_get_m_toV3));
    Utils.RegisterFunc(L, -2, "m_fromV2", new lua_CSFunction(AnimDataWrap._g_get_m_fromV2));
    Utils.RegisterFunc(L, -2, "m_toV2", new lua_CSFunction(AnimDataWrap._g_get_m_toV2));
    Utils.RegisterFunc(L, -2, "m_fromFloat", new lua_CSFunction(AnimDataWrap._g_get_m_fromFloat));
    Utils.RegisterFunc(L, -2, "m_toFloat", new lua_CSFunction(AnimDataWrap._g_get_m_toFloat));
    Utils.RegisterFunc(L, -2, "m_toTransform", new lua_CSFunction(AnimDataWrap._g_get_m_toTransform));
    Utils.RegisterFunc(L, -2, "m_fromColor", new lua_CSFunction(AnimDataWrap._g_get_m_fromColor));
    Utils.RegisterFunc(L, -2, "m_toColor", new lua_CSFunction(AnimDataWrap._g_get_m_toColor));
    Utils.RegisterFunc(L, -2, "m_parameter", new lua_CSFunction(AnimDataWrap._g_get_m_parameter));
    Utils.RegisterFunc(L, -2, "m_callBack", new lua_CSFunction(AnimDataWrap._g_get_m_callBack));
    Utils.RegisterFunc(L, -2, "m_space", new lua_CSFunction(AnimDataWrap._g_get_m_space));
    Utils.RegisterFunc(L, -2, "m_isChild", new lua_CSFunction(AnimDataWrap._g_get_m_isChild));
    Utils.RegisterFunc(L, -2, "m_isLocal", new lua_CSFunction(AnimDataWrap._g_get_m_isLocal));
    Utils.RegisterFunc(L, -2, "m_v3Contral", new lua_CSFunction(AnimDataWrap._g_get_m_v3Contral));
    Utils.RegisterFunc(L, -2, "m_floatContral", new lua_CSFunction(AnimDataWrap._g_get_m_floatContral));
    Utils.RegisterFunc(L, -2, "m_customMethodV4", new lua_CSFunction(AnimDataWrap._g_get_m_customMethodV4));
    Utils.RegisterFunc(L, -2, "m_customMethodV3", new lua_CSFunction(AnimDataWrap._g_get_m_customMethodV3));
    Utils.RegisterFunc(L, -2, "m_customMethodV2", new lua_CSFunction(AnimDataWrap._g_get_m_customMethodV2));
    Utils.RegisterFunc(L, -2, "m_customMethodFloat", new lua_CSFunction(AnimDataWrap._g_get_m_customMethodFloat));
    Utils.RegisterFunc(L, -1, "m_animGameObejct", new lua_CSFunction(AnimDataWrap._s_set_m_animGameObejct));
    Utils.RegisterFunc(L, -1, "m_animType", new lua_CSFunction(AnimDataWrap._s_set_m_animType));
    Utils.RegisterFunc(L, -1, "m_interpolationType", new lua_CSFunction(AnimDataWrap._s_set_m_interpolationType));
    Utils.RegisterFunc(L, -1, "m_pathType", new lua_CSFunction(AnimDataWrap._s_set_m_pathType));
    Utils.RegisterFunc(L, -1, "m_repeatType", new lua_CSFunction(AnimDataWrap._s_set_m_repeatType));
    Utils.RegisterFunc(L, -1, "m_ignoreTimeScale", new lua_CSFunction(AnimDataWrap._s_set_m_ignoreTimeScale));
    Utils.RegisterFunc(L, -1, "m_delayTime", new lua_CSFunction(AnimDataWrap._s_set_m_delayTime));
    Utils.RegisterFunc(L, -1, "m_isDone", new lua_CSFunction(AnimDataWrap._s_set_m_isDone));
    Utils.RegisterFunc(L, -1, "m_currentTime", new lua_CSFunction(AnimDataWrap._s_set_m_currentTime));
    Utils.RegisterFunc(L, -1, "m_totalTime", new lua_CSFunction(AnimDataWrap._s_set_m_totalTime));
    Utils.RegisterFunc(L, -1, "m_repeatCount", new lua_CSFunction(AnimDataWrap._s_set_m_repeatCount));
    Utils.RegisterFunc(L, -1, "m_fromQ4", new lua_CSFunction(AnimDataWrap._s_set_m_fromQ4));
    Utils.RegisterFunc(L, -1, "m_toQ4", new lua_CSFunction(AnimDataWrap._s_set_m_toQ4));
    Utils.RegisterFunc(L, -1, "m_fromV4", new lua_CSFunction(AnimDataWrap._s_set_m_fromV4));
    Utils.RegisterFunc(L, -1, "m_toV4", new lua_CSFunction(AnimDataWrap._s_set_m_toV4));
    Utils.RegisterFunc(L, -1, "m_fromV3", new lua_CSFunction(AnimDataWrap._s_set_m_fromV3));
    Utils.RegisterFunc(L, -1, "m_toV3", new lua_CSFunction(AnimDataWrap._s_set_m_toV3));
    Utils.RegisterFunc(L, -1, "m_fromV2", new lua_CSFunction(AnimDataWrap._s_set_m_fromV2));
    Utils.RegisterFunc(L, -1, "m_toV2", new lua_CSFunction(AnimDataWrap._s_set_m_toV2));
    Utils.RegisterFunc(L, -1, "m_fromFloat", new lua_CSFunction(AnimDataWrap._s_set_m_fromFloat));
    Utils.RegisterFunc(L, -1, "m_toFloat", new lua_CSFunction(AnimDataWrap._s_set_m_toFloat));
    Utils.RegisterFunc(L, -1, "m_toTransform", new lua_CSFunction(AnimDataWrap._s_set_m_toTransform));
    Utils.RegisterFunc(L, -1, "m_fromColor", new lua_CSFunction(AnimDataWrap._s_set_m_fromColor));
    Utils.RegisterFunc(L, -1, "m_toColor", new lua_CSFunction(AnimDataWrap._s_set_m_toColor));
    Utils.RegisterFunc(L, -1, "m_parameter", new lua_CSFunction(AnimDataWrap._s_set_m_parameter));
    Utils.RegisterFunc(L, -1, "m_callBack", new lua_CSFunction(AnimDataWrap._s_set_m_callBack));
    Utils.RegisterFunc(L, -1, "m_space", new lua_CSFunction(AnimDataWrap._s_set_m_space));
    Utils.RegisterFunc(L, -1, "m_isChild", new lua_CSFunction(AnimDataWrap._s_set_m_isChild));
    Utils.RegisterFunc(L, -1, "m_isLocal", new lua_CSFunction(AnimDataWrap._s_set_m_isLocal));
    Utils.RegisterFunc(L, -1, "m_v3Contral", new lua_CSFunction(AnimDataWrap._s_set_m_v3Contral));
    Utils.RegisterFunc(L, -1, "m_floatContral", new lua_CSFunction(AnimDataWrap._s_set_m_floatContral));
    Utils.RegisterFunc(L, -1, "m_customMethodV4", new lua_CSFunction(AnimDataWrap._s_set_m_customMethodV4));
    Utils.RegisterFunc(L, -1, "m_customMethodV3", new lua_CSFunction(AnimDataWrap._s_set_m_customMethodV3));
    Utils.RegisterFunc(L, -1, "m_customMethodV2", new lua_CSFunction(AnimDataWrap._s_set_m_customMethodV2));
    Utils.RegisterFunc(L, -1, "m_customMethodFloat", new lua_CSFunction(AnimDataWrap._s_set_m_customMethodFloat));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(AnimDataWrap.__CreateInstance), 1, 0, 0);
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
        AnimData o = new AnimData();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimData constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ExecuteUpdate(IntPtr L)
  {
    try
    {
      bool stackPos = ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExecuteUpdate();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ExecuteCallBack(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExecuteCallBack();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AnimReplayLogic(IntPtr L)
  {
    try
    {
      bool stackPos = ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AnimReplayLogic();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ExchangeV2(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExchangeV2();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ExchangePos(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExchangePos();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ExchangeAlpha(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExchangeAlpha();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Init(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Init();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnInit(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnInit();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CustomMethodFloat(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CustomMethodFloat();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CustomMethodVector2(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CustomMethodVector2();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CustomMethodVector3(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CustomMethodVector3();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CustomMethodVector4(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CustomMethodVector4();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BezierInit(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BezierInit();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UguiAlphaInit(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UguiAlphaInit(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetUGUIAlpha(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetUGUIAlpha((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UguiColorInit(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UguiColorInit(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UguiPositionInit(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UguiPositionInit();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TransfromInit(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TransfromInit();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AlphaInit(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AlphaInit(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAlpha(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetAlpha((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ColorInit(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ColorInit(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      csObj.SetColor(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InBack(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.InBack((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutBack(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        float b = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float to = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float d = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float s = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        float stackPos = csObj.OutBack(b, to, t, d, s);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num == 5)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                float b = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
                float to = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                float d = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                float stackPos = csObj.OutBack(b, to, t, d);
                XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
                return 1;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimData.OutBack!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InOutBack(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        float b = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float to = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float d = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float s = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        float stackPos = csObj.InOutBack(b, to, t, d, s);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num == 5)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                float b = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
                float to = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                float d = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                float stackPos = csObj.InOutBack(b, to, t, d);
                XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
                return 1;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimData.InOutBack!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutInBack(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        float b = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float to = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float d = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float s = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        float stackPos = csObj.OutInBack(b, to, t, d, s);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num == 5)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                float b = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
                float to = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                float t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                float d = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                float stackPos = csObj.OutInBack(b, to, t, d);
                XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
                return 1;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimData.OutInBack!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InQuad(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.InQuad((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutQuad(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.OutQuad((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InoutQuad(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.InoutQuad((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InCubic(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.InCubic((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutCubic(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.OutCubic((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InoutCubic(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.InoutCubic((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutinCubic(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.OutinCubic((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InQuart(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.InQuart((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutQuart(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.OutQuart((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InOutQuart(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.InOutQuart((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutInQuart(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.OutInQuart((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InQuint(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.InQuint((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutQuint(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.OutQuint((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InOutQuint(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.InOutQuint((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutInQuint(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.OutInQuint((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InSine(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.InSine((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutSine(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.OutSine((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InOutSine(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.InOutSine((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutInSine(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.OutInSine((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InExpo(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.InExpo((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutExpo(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.OutExpo((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InOutExpo(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.InOutExpo((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutInExpo(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.OutInExpo((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutBounce(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.OutBounce((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InBounce(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.InBounce((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InOutBounce(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.InOutBounce((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutInBounce(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double b = (double) num1;
      double to = (double) num2;
      double t = (double) num3;
      double d = (double) num4;
      float stackPos = csObj.OutInBounce((float) b, (float) to, (float) t, (float) d);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ShowDebug(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShowDebug();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_animGameObejct(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_animGameObejct);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_animType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushAnimType(L, csObj.m_animType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_interpolationType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushInterpType(L, csObj.m_interpolationType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_pathType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_pathType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_repeatType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushRepeatType(L, csObj.m_repeatType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_ignoreTimeScale(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.m_ignoreTimeScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_delayTime(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.m_delayTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_isDone(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.m_isDone);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_currentTime(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.m_currentTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_totalTime(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.m_totalTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_repeatCount(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.m_repeatCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_fromQ4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineQuaternion(L, csObj.m_fromQ4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_toQ4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineQuaternion(L, csObj.m_toQ4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_fromV4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector4(L, csObj.m_fromV4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_toV4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector4(L, csObj.m_toV4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_fromV3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.m_fromV3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_toV3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.m_toV3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_fromV2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.m_fromV2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_toV2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.m_toV2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_fromFloat(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.m_fromFloat);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_toFloat(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.m_toFloat);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_toTransform(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_toTransform);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_fromColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineColor(L, csObj.m_fromColor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_toColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineColor(L, csObj.m_toColor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_parameter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_parameter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_callBack(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_callBack);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_space(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.m_space);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_isChild(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.m_isChild);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_isLocal(IntPtr L)
  {
    try
    {
      AnimData csObj = (AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.m_isLocal);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_v3Contral(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_v3Contral);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_floatContral(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_floatContral);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_customMethodV4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_customMethodV4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_customMethodV3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_customMethodV3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_customMethodV2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_customMethodV2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_customMethodFloat(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_customMethodFloat);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_animGameObejct(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimData) objectTranslator.FastGetCSObj(L, 1)).m_animGameObejct = (GameObject) objectTranslator.GetObject(L, 2, typeof (GameObject));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_animType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      AnimType val;
      objectTranslator.Get(L, 2, out val);
      csObj.m_animType = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_interpolationType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      InterpType val;
      objectTranslator.Get(L, 2, out val);
      csObj.m_interpolationType = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_pathType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      PathType v;
      objectTranslator.Get<PathType>(L, 2, out v);
      csObj.m_pathType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_repeatType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      RepeatType val;
      objectTranslator.Get(L, 2, out val);
      csObj.m_repeatType = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_ignoreTimeScale(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_ignoreTimeScale = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_delayTime(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_delayTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_isDone(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_isDone = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_currentTime(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_currentTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_totalTime(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_totalTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_repeatCount(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_repeatCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_fromQ4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      Quaternion val;
      objectTranslator.Get(L, 2, out val);
      csObj.m_fromQ4 = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_toQ4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      Quaternion val;
      objectTranslator.Get(L, 2, out val);
      csObj.m_toQ4 = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_fromV4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      Vector4 val;
      objectTranslator.Get(L, 2, out val);
      csObj.m_fromV4 = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_toV4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      Vector4 val;
      objectTranslator.Get(L, 2, out val);
      csObj.m_toV4 = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_fromV3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.m_fromV3 = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_toV3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.m_toV3 = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_fromV2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.m_fromV2 = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_toV2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.m_toV2 = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_fromFloat(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_fromFloat = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_toFloat(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_toFloat = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_toTransform(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimData) objectTranslator.FastGetCSObj(L, 1)).m_toTransform = (Transform) objectTranslator.GetObject(L, 2, typeof (Transform));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_fromColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      csObj.m_fromColor = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_toColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData csObj = (AnimData) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      csObj.m_toColor = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_parameter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimData) objectTranslator.FastGetCSObj(L, 1)).m_parameter = (object[]) objectTranslator.GetObject(L, 2, typeof (object[]));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_callBack(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimData) objectTranslator.FastGetCSObj(L, 1)).m_callBack = objectTranslator.GetDelegate<AnimCallBack>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_space(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_space = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_isChild(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_isChild = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_isLocal(IntPtr L)
  {
    try
    {
      ((AnimData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_isLocal = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_v3Contral(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimData) objectTranslator.FastGetCSObj(L, 1)).m_v3Contral = (Vector3[]) objectTranslator.GetObject(L, 2, typeof (Vector3[]));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_floatContral(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimData) objectTranslator.FastGetCSObj(L, 1)).m_floatContral = (float[]) objectTranslator.GetObject(L, 2, typeof (float[]));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_customMethodV4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimData) objectTranslator.FastGetCSObj(L, 1)).m_customMethodV4 = objectTranslator.GetDelegate<AnimCustomMethodVector4>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_customMethodV3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimData) objectTranslator.FastGetCSObj(L, 1)).m_customMethodV3 = objectTranslator.GetDelegate<AnimCustomMethodVector3>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_customMethodV2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimData) objectTranslator.FastGetCSObj(L, 1)).m_customMethodV2 = objectTranslator.GetDelegate<AnimCustomMethodVector2>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_customMethodFloat(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimData) objectTranslator.FastGetCSObj(L, 1)).m_customMethodFloat = objectTranslator.GetDelegate<AnimCustomMethodFloat>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
