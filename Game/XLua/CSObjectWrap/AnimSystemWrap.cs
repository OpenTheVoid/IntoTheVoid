// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.AnimSystemWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class AnimSystemWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (AnimSystem);
    Utils.BeginObjectRegister(type, L, translator, 0, 3, 2, 2);
    Utils.RegisterFunc(L, -3, "Init", new lua_CSFunction(AnimSystemWrap._m_Init));
    Utils.RegisterFunc(L, -3, "OnApplicationQuit", new lua_CSFunction(AnimSystemWrap._m_OnApplicationQuit));
    Utils.RegisterFunc(L, -3, "Update", new lua_CSFunction(AnimSystemWrap._m_Update));
    Utils.RegisterFunc(L, -2, "animList", new lua_CSFunction(AnimSystemWrap._g_get_animList));
    Utils.RegisterFunc(L, -2, "removeList", new lua_CSFunction(AnimSystemWrap._g_get_removeList));
    Utils.RegisterFunc(L, -1, "animList", new lua_CSFunction(AnimSystemWrap._s_set_animList));
    Utils.RegisterFunc(L, -1, "removeList", new lua_CSFunction(AnimSystemWrap._s_set_removeList));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(AnimSystemWrap.__CreateInstance), 21, 0, 0);
    Utils.RegisterFunc(L, -4, "UguiColor", new lua_CSFunction(AnimSystemWrap._m_UguiColor_xlua_st_));
    Utils.RegisterFunc(L, -4, "UguiAlpha", new lua_CSFunction(AnimSystemWrap._m_UguiAlpha_xlua_st_));
    Utils.RegisterFunc(L, -4, "UguiMove", new lua_CSFunction(AnimSystemWrap._m_UguiMove_xlua_st_));
    Utils.RegisterFunc(L, -4, "UguiSizeDelta", new lua_CSFunction(AnimSystemWrap._m_UguiSizeDelta_xlua_st_));
    Utils.RegisterFunc(L, -4, "ColorTo", new lua_CSFunction(AnimSystemWrap._m_ColorTo_xlua_st_));
    Utils.RegisterFunc(L, -4, "AlphaTo", new lua_CSFunction(AnimSystemWrap._m_AlphaTo_xlua_st_));
    Utils.RegisterFunc(L, -4, "Move", new lua_CSFunction(AnimSystemWrap._m_Move_xlua_st_));
    Utils.RegisterFunc(L, -4, "Rotate", new lua_CSFunction(AnimSystemWrap._m_Rotate_xlua_st_));
    Utils.RegisterFunc(L, -4, "Rotation", new lua_CSFunction(AnimSystemWrap._m_Rotation_xlua_st_));
    Utils.RegisterFunc(L, -4, "Scale", new lua_CSFunction(AnimSystemWrap._m_Scale_xlua_st_));
    Utils.RegisterFunc(L, -4, "CustomMethodToFloat", new lua_CSFunction(AnimSystemWrap._m_CustomMethodToFloat_xlua_st_));
    Utils.RegisterFunc(L, -4, "CustomMethodToVector2", new lua_CSFunction(AnimSystemWrap._m_CustomMethodToVector2_xlua_st_));
    Utils.RegisterFunc(L, -4, "CustomMethodToVector3", new lua_CSFunction(AnimSystemWrap._m_CustomMethodToVector3_xlua_st_));
    Utils.RegisterFunc(L, -4, "CustomMethodToVector4", new lua_CSFunction(AnimSystemWrap._m_CustomMethodToVector4_xlua_st_));
    Utils.RegisterFunc(L, -4, "BezierMove", new lua_CSFunction(AnimSystemWrap._m_BezierMove_xlua_st_));
    Utils.RegisterFunc(L, -4, "Blink", new lua_CSFunction(AnimSystemWrap._m_Blink_xlua_st_));
    Utils.RegisterFunc(L, -4, "ValueTo", new lua_CSFunction(AnimSystemWrap._m_ValueTo_xlua_st_));
    Utils.RegisterFunc(L, -4, "StopAnim", new lua_CSFunction(AnimSystemWrap._m_StopAnim_xlua_st_));
    Utils.RegisterFunc(L, -4, "FinishAnim", new lua_CSFunction(AnimSystemWrap._m_FinishAnim_xlua_st_));
    Utils.RegisterFunc(L, -4, "ClearAllAnim", new lua_CSFunction(AnimSystemWrap._m_ClearAllAnim_xlua_st_));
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
        AnimSystem o = new AnimSystem();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Init(IntPtr L)
  {
    try
    {
      ((Singleton<AnimSystem>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Init();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnApplicationQuit(IntPtr L)
  {
    try
    {
      ((AnimSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnApplicationQuit();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UguiColor_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 12 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color?>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<RepeatType>(L, 11) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 12))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color? v;
        objectTranslator.Get<Color?>(L, 2, out v);
        Color val1;
        objectTranslator.Get(L, 3, out val1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val2;
        objectTranslator.Get(L, 8, out val2);
        bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        RepeatType val3;
        objectTranslator.Get(L, 11, out val3);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 12);
        Color? from = v;
        Color to = val1;
        double time = (double) num2;
        double delayTime = (double) num3;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val2;
        int num5 = flag1 ? 1 : 0;
        int num6 = flag2 ? 1 : 0;
        int num7 = (int) val3;
        int repeatCount = num4;
        AnimData o = AnimSystem.UguiColor(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num5 != 0, num6 != 0, (RepeatType) num7, repeatCount);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 11 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color?>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<RepeatType>(L, 11))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color? v;
        objectTranslator.Get<Color?>(L, 2, out v);
        Color val4;
        objectTranslator.Get(L, 3, out val4);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val5;
        objectTranslator.Get(L, 8, out val5);
        bool flag3 = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        bool flag4 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        RepeatType val6;
        objectTranslator.Get(L, 11, out val6);
        Color? from = v;
        Color to = val4;
        double time = (double) num8;
        double delayTime = (double) num9;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val5;
        int num10 = flag3 ? 1 : 0;
        int num11 = flag4 ? 1 : 0;
        int num12 = (int) val6;
        AnimData o = AnimSystem.UguiColor(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num10 != 0, num11 != 0, (RepeatType) num12);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color?>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color? v;
        objectTranslator.Get<Color?>(L, 2, out v);
        Color val7;
        objectTranslator.Get(L, 3, out val7);
        float num13 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val8;
        objectTranslator.Get(L, 8, out val8);
        bool flag5 = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        bool flag6 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        Color? from = v;
        Color to = val7;
        double time = (double) num13;
        double delayTime = (double) num14;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val8;
        int num15 = flag5 ? 1 : 0;
        int num16 = flag6 ? 1 : 0;
        AnimData o = AnimSystem.UguiColor(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num15 != 0, num16 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color?>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color? v;
        objectTranslator.Get<Color?>(L, 2, out v);
        Color val9;
        objectTranslator.Get(L, 3, out val9);
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num18 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val10;
        objectTranslator.Get(L, 8, out val10);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        Color? from = v;
        Color to = val9;
        double time = (double) num17;
        double delayTime = (double) num18;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val10;
        int num19 = flag ? 1 : 0;
        AnimData o = AnimSystem.UguiColor(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num19 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color?>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color? v;
        objectTranslator.Get<Color?>(L, 2, out v);
        Color val11;
        objectTranslator.Get(L, 3, out val11);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num21 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val12;
        objectTranslator.Get(L, 8, out val12);
        Color? from = v;
        Color to = val11;
        double time = (double) num20;
        double delayTime = (double) num21;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val12;
        AnimData o = AnimSystem.UguiColor(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color?>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color? v;
        objectTranslator.Get<Color?>(L, 2, out v);
        Color val;
        objectTranslator.Get(L, 3, out val);
        float num22 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num23 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        Color? from = v;
        Color to = val;
        double time = (double) num22;
        double delayTime = (double) num23;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.UguiColor(animObject, from, to, (float) time, (float) delayTime, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color?>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color? v;
        objectTranslator.Get<Color?>(L, 2, out v);
        Color val;
        objectTranslator.Get(L, 3, out val);
        float num24 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num25 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        Color? from = v;
        Color to = val;
        double time = (double) num24;
        double delayTime = (double) num25;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.UguiColor(animObject, from, to, (float) time, (float) delayTime, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color?>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color? v;
        objectTranslator.Get<Color?>(L, 2, out v);
        Color val;
        objectTranslator.Get(L, 3, out val);
        float num26 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num27 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Color? from = v;
        Color to = val;
        double time = (double) num26;
        double delayTime = (double) num27;
        AnimData o = AnimSystem.UguiColor(animObject, from, to, (float) time, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color?>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color? v;
        objectTranslator.Get<Color?>(L, 2, out v);
        Color val;
        objectTranslator.Get(L, 3, out val);
        float num28 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Color? from = v;
        Color to = val;
        double time = (double) num28;
        AnimData o = AnimSystem.UguiColor(animObject, from, to, (float) time);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<GameObject>(L, 1))
        {
          if (objectTranslator.Assignable<Color?>(L, 2))
          {
            if (objectTranslator.Assignable<Color>(L, 3))
            {
              GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
              Color? v;
              objectTranslator.Get<Color?>(L, 2, out v);
              Color val;
              objectTranslator.Get(L, 3, out val);
              Color? from = v;
              Color to = val;
              AnimData o = AnimSystem.UguiColor(animObject, from, to);
              objectTranslator.Push(L, (object) o);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.UguiColor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UguiAlpha_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 12 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<float?>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<RepeatType>(L, 11) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 12))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float? v;
        objectTranslator.Get<float?>(L, 2, out v);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val1;
        objectTranslator.Get(L, 8, out val1);
        bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        RepeatType val2;
        objectTranslator.Get(L, 11, out val2);
        int num5 = XLua.LuaDLL.Lua.xlua_tointeger(L, 12);
        float? from = v;
        double to = (double) num2;
        double time = (double) num3;
        double delayTime = (double) num4;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val1;
        int num6 = flag1 ? 1 : 0;
        int num7 = flag2 ? 1 : 0;
        int num8 = (int) val2;
        int repeatCount = num5;
        AnimData o = AnimSystem.UguiAlpha(animObject, from, (float) to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num6 != 0, num7 != 0, (RepeatType) num8, repeatCount);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 11 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<float?>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<RepeatType>(L, 11))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float? v;
        objectTranslator.Get<float?>(L, 2, out v);
        float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num10 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num11 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val3;
        objectTranslator.Get(L, 8, out val3);
        bool flag3 = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        bool flag4 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        RepeatType val4;
        objectTranslator.Get(L, 11, out val4);
        float? from = v;
        double to = (double) num9;
        double time = (double) num10;
        double delayTime = (double) num11;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val3;
        int num12 = flag3 ? 1 : 0;
        int num13 = flag4 ? 1 : 0;
        int num14 = (int) val4;
        AnimData o = AnimSystem.UguiAlpha(animObject, from, (float) to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num12 != 0, num13 != 0, (RepeatType) num14);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<float?>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float? v;
        objectTranslator.Get<float?>(L, 2, out v);
        float num15 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num16 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val;
        objectTranslator.Get(L, 8, out val);
        bool flag5 = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        bool flag6 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        float? from = v;
        double to = (double) num15;
        double time = (double) num16;
        double delayTime = (double) num17;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val;
        int num18 = flag5 ? 1 : 0;
        int num19 = flag6 ? 1 : 0;
        AnimData o = AnimSystem.UguiAlpha(animObject, from, (float) to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num18 != 0, num19 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<float?>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float? v;
        objectTranslator.Get<float?>(L, 2, out v);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num21 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num22 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val;
        objectTranslator.Get(L, 8, out val);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        float? from = v;
        double to = (double) num20;
        double time = (double) num21;
        double delayTime = (double) num22;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val;
        int num23 = flag ? 1 : 0;
        AnimData o = AnimSystem.UguiAlpha(animObject, from, (float) to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num23 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<float?>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float? v;
        objectTranslator.Get<float?>(L, 2, out v);
        float num24 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num25 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num26 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val;
        objectTranslator.Get(L, 8, out val);
        float? from = v;
        double to = (double) num24;
        double time = (double) num25;
        double delayTime = (double) num26;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val;
        AnimData o = AnimSystem.UguiAlpha(animObject, from, (float) to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<float?>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float? v;
        objectTranslator.Get<float?>(L, 2, out v);
        float num27 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num28 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num29 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        float? from = v;
        double to = (double) num27;
        double time = (double) num28;
        double delayTime = (double) num29;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.UguiAlpha(animObject, from, (float) to, (float) time, (float) delayTime, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<float?>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float? v;
        objectTranslator.Get<float?>(L, 2, out v);
        float num30 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num31 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num32 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        float? from = v;
        double to = (double) num30;
        double time = (double) num31;
        double delayTime = (double) num32;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.UguiAlpha(animObject, from, (float) to, (float) time, (float) delayTime, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<float?>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float? v;
        objectTranslator.Get<float?>(L, 2, out v);
        float num33 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num34 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num35 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float? from = v;
        double to = (double) num33;
        double time = (double) num34;
        double delayTime = (double) num35;
        AnimData o = AnimSystem.UguiAlpha(animObject, from, (float) to, (float) time, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<float?>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float? v;
        objectTranslator.Get<float?>(L, 2, out v);
        float num36 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num37 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float? from = v;
        double to = (double) num36;
        double time = (double) num37;
        AnimData o = AnimSystem.UguiAlpha(animObject, from, (float) to, (float) time);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<GameObject>(L, 1))
        {
          if (objectTranslator.Assignable<float?>(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
              float? v;
              objectTranslator.Get<float?>(L, 2, out v);
              float num38 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
              float? from = v;
              double to = (double) num38;
              AnimData o = AnimSystem.UguiAlpha(animObject, from, (float) to);
              objectTranslator.Push(L, (object) o);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.UguiAlpha!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UguiMove_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 11 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && objectTranslator.Assignable<RepeatType>(L, 10) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 11))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val1;
        objectTranslator.Get(L, 3, out val1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val2;
        objectTranslator.Get(L, 8, out val2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        RepeatType val3;
        objectTranslator.Get(L, 10, out val3);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 11);
        Vector3? from = v;
        Vector3 to = val1;
        double time = (double) num2;
        double delayTime = (double) num3;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val2;
        int num5 = flag ? 1 : 0;
        int num6 = (int) val3;
        int repeatCount = num4;
        AnimData o = AnimSystem.UguiMove(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num5 != 0, (RepeatType) num6, repeatCount);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && objectTranslator.Assignable<RepeatType>(L, 10))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val4;
        objectTranslator.Get(L, 3, out val4);
        float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val5;
        objectTranslator.Get(L, 8, out val5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        RepeatType val6;
        objectTranslator.Get(L, 10, out val6);
        Vector3? from = v;
        Vector3 to = val4;
        double time = (double) num7;
        double delayTime = (double) num8;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val5;
        int num9 = flag ? 1 : 0;
        int num10 = (int) val6;
        AnimData o = AnimSystem.UguiMove(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num9 != 0, (RepeatType) num10);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val7;
        objectTranslator.Get(L, 3, out val7);
        float num11 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num12 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val8;
        objectTranslator.Get(L, 8, out val8);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        Vector3? from = v;
        Vector3 to = val7;
        double time = (double) num11;
        double delayTime = (double) num12;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val8;
        int num13 = flag ? 1 : 0;
        AnimData o = AnimSystem.UguiMove(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num13 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val9;
        objectTranslator.Get(L, 3, out val9);
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num15 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val10;
        objectTranslator.Get(L, 8, out val10);
        Vector3? from = v;
        Vector3 to = val9;
        double time = (double) num14;
        double delayTime = (double) num15;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val10;
        AnimData o = AnimSystem.UguiMove(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num16 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num16;
        double delayTime = (double) num17;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.UguiMove(animObject, from, to, (float) time, (float) delayTime, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num18 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num19 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num18;
        double delayTime = (double) num19;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.UguiMove(animObject, from, to, (float) time, (float) delayTime, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num21 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num20;
        double delayTime = (double) num21;
        AnimData o = AnimSystem.UguiMove(animObject, from, to, (float) time, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num22 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num22;
        AnimData o = AnimSystem.UguiMove(animObject, from, to, (float) time);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<GameObject>(L, 1))
        {
          if (objectTranslator.Assignable<Vector3?>(L, 2))
          {
            if (objectTranslator.Assignable<Vector3>(L, 3))
            {
              GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
              Vector3? v;
              objectTranslator.Get<Vector3?>(L, 2, out v);
              Vector3 val;
              objectTranslator.Get(L, 3, out val);
              Vector3? from = v;
              Vector3 to = val;
              AnimData o = AnimSystem.UguiMove(animObject, from, to);
              objectTranslator.Push(L, (object) o);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.UguiMove!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UguiSizeDelta_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 11 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector2?>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && objectTranslator.Assignable<RepeatType>(L, 10) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 11))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector2? v;
        objectTranslator.Get<Vector2?>(L, 2, out v);
        Vector2 val1;
        objectTranslator.Get(L, 3, out val1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val2;
        objectTranslator.Get(L, 8, out val2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        RepeatType val3;
        objectTranslator.Get(L, 10, out val3);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 11);
        Vector2? from = v;
        Vector2 to = val1;
        double time = (double) num2;
        double delayTime = (double) num3;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val2;
        int num5 = flag ? 1 : 0;
        int num6 = (int) val3;
        int repeatCount = num4;
        AnimData o = AnimSystem.UguiSizeDelta(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num5 != 0, (RepeatType) num6, repeatCount);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector2?>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && objectTranslator.Assignable<RepeatType>(L, 10))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector2? v;
        objectTranslator.Get<Vector2?>(L, 2, out v);
        Vector2 val4;
        objectTranslator.Get(L, 3, out val4);
        float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val5;
        objectTranslator.Get(L, 8, out val5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        RepeatType val6;
        objectTranslator.Get(L, 10, out val6);
        Vector2? from = v;
        Vector2 to = val4;
        double time = (double) num7;
        double delayTime = (double) num8;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val5;
        int num9 = flag ? 1 : 0;
        int num10 = (int) val6;
        AnimData o = AnimSystem.UguiSizeDelta(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num9 != 0, (RepeatType) num10);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector2?>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector2? v;
        objectTranslator.Get<Vector2?>(L, 2, out v);
        Vector2 val7;
        objectTranslator.Get(L, 3, out val7);
        float num11 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num12 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val8;
        objectTranslator.Get(L, 8, out val8);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        Vector2? from = v;
        Vector2 to = val7;
        double time = (double) num11;
        double delayTime = (double) num12;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val8;
        int num13 = flag ? 1 : 0;
        AnimData o = AnimSystem.UguiSizeDelta(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num13 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector2?>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector2? v;
        objectTranslator.Get<Vector2?>(L, 2, out v);
        Vector2 val9;
        objectTranslator.Get(L, 3, out val9);
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num15 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val10;
        objectTranslator.Get(L, 8, out val10);
        Vector2? from = v;
        Vector2 to = val9;
        double time = (double) num14;
        double delayTime = (double) num15;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val10;
        AnimData o = AnimSystem.UguiSizeDelta(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector2?>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector2? v;
        objectTranslator.Get<Vector2?>(L, 2, out v);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        float num16 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        Vector2? from = v;
        Vector2 to = val;
        double time = (double) num16;
        double delayTime = (double) num17;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.UguiSizeDelta(animObject, from, to, (float) time, (float) delayTime, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector2?>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector2? v;
        objectTranslator.Get<Vector2?>(L, 2, out v);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        float num18 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num19 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        Vector2? from = v;
        Vector2 to = val;
        double time = (double) num18;
        double delayTime = (double) num19;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.UguiSizeDelta(animObject, from, to, (float) time, (float) delayTime, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector2?>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector2? v;
        objectTranslator.Get<Vector2?>(L, 2, out v);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num21 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Vector2? from = v;
        Vector2 to = val;
        double time = (double) num20;
        double delayTime = (double) num21;
        AnimData o = AnimSystem.UguiSizeDelta(animObject, from, to, (float) time, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector2?>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector2? v;
        objectTranslator.Get<Vector2?>(L, 2, out v);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        float num22 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector2? from = v;
        Vector2 to = val;
        double time = (double) num22;
        AnimData o = AnimSystem.UguiSizeDelta(animObject, from, to, (float) time);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<GameObject>(L, 1))
        {
          if (objectTranslator.Assignable<Vector2?>(L, 2))
          {
            if (objectTranslator.Assignable<Vector2>(L, 3))
            {
              GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
              Vector2? v;
              objectTranslator.Get<Vector2?>(L, 2, out v);
              Vector2 val;
              objectTranslator.Get(L, 3, out val);
              Vector2? from = v;
              Vector2 to = val;
              AnimData o = AnimSystem.UguiSizeDelta(animObject, from, to);
              objectTranslator.Push(L, (object) o);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.UguiSizeDelta!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ColorTo_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 12 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<RepeatType>(L, 11) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 12))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color val1;
        objectTranslator.Get(L, 2, out val1);
        Color val2;
        objectTranslator.Get(L, 3, out val2);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val3;
        objectTranslator.Get(L, 8, out val3);
        bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        RepeatType val4;
        objectTranslator.Get(L, 11, out val4);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 12);
        Color from = val1;
        Color to = val2;
        double time = (double) num2;
        double delayTime = (double) num3;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val3;
        int num5 = flag1 ? 1 : 0;
        int num6 = flag2 ? 1 : 0;
        int num7 = (int) val4;
        int repeatCount = num4;
        AnimData o = AnimSystem.ColorTo(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num5 != 0, num6 != 0, (RepeatType) num7, repeatCount);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 11 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<RepeatType>(L, 11))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color val5;
        objectTranslator.Get(L, 2, out val5);
        Color val6;
        objectTranslator.Get(L, 3, out val6);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val7;
        objectTranslator.Get(L, 8, out val7);
        bool flag3 = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        bool flag4 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        RepeatType val8;
        objectTranslator.Get(L, 11, out val8);
        Color from = val5;
        Color to = val6;
        double time = (double) num8;
        double delayTime = (double) num9;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val7;
        int num10 = flag3 ? 1 : 0;
        int num11 = flag4 ? 1 : 0;
        int num12 = (int) val8;
        AnimData o = AnimSystem.ColorTo(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num10 != 0, num11 != 0, (RepeatType) num12);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color val9;
        objectTranslator.Get(L, 2, out val9);
        Color val10;
        objectTranslator.Get(L, 3, out val10);
        float num13 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val11;
        objectTranslator.Get(L, 8, out val11);
        bool flag5 = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        bool flag6 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        Color from = val9;
        Color to = val10;
        double time = (double) num13;
        double delayTime = (double) num14;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val11;
        int num15 = flag5 ? 1 : 0;
        int num16 = flag6 ? 1 : 0;
        AnimData o = AnimSystem.ColorTo(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num15 != 0, num16 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color val12;
        objectTranslator.Get(L, 2, out val12);
        Color val13;
        objectTranslator.Get(L, 3, out val13);
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num18 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val14;
        objectTranslator.Get(L, 8, out val14);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        Color from = val12;
        Color to = val13;
        double time = (double) num17;
        double delayTime = (double) num18;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val14;
        int num19 = flag ? 1 : 0;
        AnimData o = AnimSystem.ColorTo(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num19 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color val15;
        objectTranslator.Get(L, 2, out val15);
        Color val16;
        objectTranslator.Get(L, 3, out val16);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num21 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val17;
        objectTranslator.Get(L, 8, out val17);
        Color from = val15;
        Color to = val16;
        double time = (double) num20;
        double delayTime = (double) num21;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val17;
        AnimData o = AnimSystem.ColorTo(animObject, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color val18;
        objectTranslator.Get(L, 2, out val18);
        Color val19;
        objectTranslator.Get(L, 3, out val19);
        float num22 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num23 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        Color from = val18;
        Color to = val19;
        double time = (double) num22;
        double delayTime = (double) num23;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.ColorTo(animObject, from, to, (float) time, (float) delayTime, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color val20;
        objectTranslator.Get(L, 2, out val20);
        Color val21;
        objectTranslator.Get(L, 3, out val21);
        float num24 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num25 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        Color from = val20;
        Color to = val21;
        double time = (double) num24;
        double delayTime = (double) num25;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.ColorTo(animObject, from, to, (float) time, (float) delayTime, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color val22;
        objectTranslator.Get(L, 2, out val22);
        Color val23;
        objectTranslator.Get(L, 3, out val23);
        float num26 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num27 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Color from = val22;
        Color to = val23;
        double time = (double) num26;
        double delayTime = (double) num27;
        AnimData o = AnimSystem.ColorTo(animObject, from, to, (float) time, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Color>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Color val24;
        objectTranslator.Get(L, 2, out val24);
        Color val25;
        objectTranslator.Get(L, 3, out val25);
        float num28 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Color from = val24;
        Color to = val25;
        double time = (double) num28;
        AnimData o = AnimSystem.ColorTo(animObject, from, to, (float) time);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<GameObject>(L, 1))
        {
          if (objectTranslator.Assignable<Color>(L, 2))
          {
            if (objectTranslator.Assignable<Color>(L, 3))
            {
              GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
              Color val26;
              objectTranslator.Get(L, 2, out val26);
              Color val27;
              objectTranslator.Get(L, 3, out val27);
              Color from = val26;
              Color to = val27;
              AnimData o = AnimSystem.ColorTo(animObject, from, to);
              objectTranslator.Push(L, (object) o);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.ColorTo!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AlphaTo_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 12 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && objectTranslator.Assignable<RepeatType>(L, 10) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 11) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 12))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val1;
        objectTranslator.Get(L, 8, out val1);
        bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        RepeatType val2;
        objectTranslator.Get(L, 10, out val2);
        int num6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 11);
        bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 12);
        double from = (double) num2;
        double to = (double) num3;
        double time = (double) num4;
        double delayTime = (double) num5;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val1;
        int num7 = flag1 ? 1 : 0;
        int num8 = (int) val2;
        int repeatCount = num6;
        int num9 = flag2 ? 1 : 0;
        AnimData o = AnimSystem.AlphaTo(animObject, (float) from, (float) to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num7 != 0, (RepeatType) num8, repeatCount, num9 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 11 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && objectTranslator.Assignable<RepeatType>(L, 10) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 11))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float num10 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num11 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num12 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num13 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val3;
        objectTranslator.Get(L, 8, out val3);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        RepeatType val4;
        objectTranslator.Get(L, 10, out val4);
        int num14 = XLua.LuaDLL.Lua.xlua_tointeger(L, 11);
        double from = (double) num10;
        double to = (double) num11;
        double time = (double) num12;
        double delayTime = (double) num13;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val3;
        int num15 = flag ? 1 : 0;
        int num16 = (int) val4;
        int repeatCount = num14;
        AnimData o = AnimSystem.AlphaTo(animObject, (float) from, (float) to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num15 != 0, (RepeatType) num16, repeatCount);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && objectTranslator.Assignable<RepeatType>(L, 10))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num18 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num19 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val5;
        objectTranslator.Get(L, 8, out val5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        RepeatType val6;
        objectTranslator.Get(L, 10, out val6);
        double from = (double) num17;
        double to = (double) num18;
        double time = (double) num19;
        double delayTime = (double) num20;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val5;
        int num21 = flag ? 1 : 0;
        int num22 = (int) val6;
        AnimData o = AnimSystem.AlphaTo(animObject, (float) from, (float) to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num21 != 0, (RepeatType) num22);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float num23 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num24 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num25 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num26 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val;
        objectTranslator.Get(L, 8, out val);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        double from = (double) num23;
        double to = (double) num24;
        double time = (double) num25;
        double delayTime = (double) num26;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val;
        int num27 = flag ? 1 : 0;
        AnimData o = AnimSystem.AlphaTo(animObject, (float) from, (float) to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num27 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float num28 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num29 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num30 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num31 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val;
        objectTranslator.Get(L, 8, out val);
        double from = (double) num28;
        double to = (double) num29;
        double time = (double) num30;
        double delayTime = (double) num31;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val;
        AnimData o = AnimSystem.AlphaTo(animObject, (float) from, (float) to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float num32 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num33 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num34 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num35 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        double from = (double) num32;
        double to = (double) num33;
        double time = (double) num34;
        double delayTime = (double) num35;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.AlphaTo(animObject, (float) from, (float) to, (float) time, (float) delayTime, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float num36 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num37 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num38 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num39 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        double from = (double) num36;
        double to = (double) num37;
        double time = (double) num38;
        double delayTime = (double) num39;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.AlphaTo(animObject, (float) from, (float) to, (float) time, (float) delayTime, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float num40 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num41 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num42 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num43 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        double from = (double) num40;
        double to = (double) num41;
        double time = (double) num42;
        double delayTime = (double) num43;
        AnimData o = AnimSystem.AlphaTo(animObject, (float) from, (float) to, (float) time, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float num44 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num45 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num46 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        double from = (double) num44;
        double to = (double) num45;
        double time = (double) num46;
        AnimData o = AnimSystem.AlphaTo(animObject, (float) from, (float) to, (float) time);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<GameObject>(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
              float num47 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
              float num48 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
              double from = (double) num47;
              double to = (double) num48;
              AnimData o = AnimSystem.AlphaTo(animObject, (float) from, (float) to);
              objectTranslator.Push(L, (object) o);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.AlphaTo!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Move_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 13 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<RepeatType>(L, 11) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 12) && objectTranslator.Assignable<Transform>(L, 13))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val1;
        objectTranslator.Get(L, 3, out val1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val2;
        objectTranslator.Get(L, 9, out val2);
        bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        RepeatType val3;
        objectTranslator.Get(L, 11, out val3);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 12);
        Transform transform = (Transform) objectTranslator.GetObject(L, 13, typeof (Transform));
        Vector3? from = v;
        Vector3 to = val1;
        double delayTime = (double) num2;
        double time = (double) num3;
        int num5 = flag1 ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val2;
        int num6 = flag2 ? 1 : 0;
        int num7 = (int) val3;
        int repeatCount = num4;
        Transform toTransform = transform;
        AnimData o = AnimSystem.Move(animObject, from, to, (float) delayTime, (float) time, num5 != 0, callBack, parameter, (InterpType) interp, num6 != 0, (RepeatType) num7, repeatCount, toTransform);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 12 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<RepeatType>(L, 11) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 12))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val4;
        objectTranslator.Get(L, 3, out val4);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag3 = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val5;
        objectTranslator.Get(L, 9, out val5);
        bool flag4 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        RepeatType val6;
        objectTranslator.Get(L, 11, out val6);
        int num10 = XLua.LuaDLL.Lua.xlua_tointeger(L, 12);
        Vector3? from = v;
        Vector3 to = val4;
        double delayTime = (double) num8;
        double time = (double) num9;
        int num11 = flag3 ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val5;
        int num12 = flag4 ? 1 : 0;
        int num13 = (int) val6;
        int repeatCount = num10;
        AnimData o = AnimSystem.Move(animObject, from, to, (float) delayTime, (float) time, num11 != 0, callBack, parameter, (InterpType) interp, num12 != 0, (RepeatType) num13, repeatCount);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 11 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<RepeatType>(L, 11))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val7;
        objectTranslator.Get(L, 3, out val7);
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num15 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag5 = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val8;
        objectTranslator.Get(L, 9, out val8);
        bool flag6 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        RepeatType val9;
        objectTranslator.Get(L, 11, out val9);
        Vector3? from = v;
        Vector3 to = val7;
        double delayTime = (double) num14;
        double time = (double) num15;
        int num16 = flag5 ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val8;
        int num17 = flag6 ? 1 : 0;
        int num18 = (int) val9;
        AnimData o = AnimSystem.Move(animObject, from, to, (float) delayTime, (float) time, num16 != 0, callBack, parameter, (InterpType) interp, num17 != 0, (RepeatType) num18);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val10;
        objectTranslator.Get(L, 3, out val10);
        float num19 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag7 = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val11;
        objectTranslator.Get(L, 9, out val11);
        bool flag8 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        Vector3? from = v;
        Vector3 to = val10;
        double delayTime = (double) num19;
        double time = (double) num20;
        int num21 = flag7 ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val11;
        int num22 = flag8 ? 1 : 0;
        AnimData o = AnimSystem.Move(animObject, from, to, (float) delayTime, (float) time, num21 != 0, callBack, parameter, (InterpType) interp, num22 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val12;
        objectTranslator.Get(L, 3, out val12);
        float num23 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num24 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val13;
        objectTranslator.Get(L, 9, out val13);
        Vector3? from = v;
        Vector3 to = val12;
        double delayTime = (double) num23;
        double time = (double) num24;
        int num25 = flag ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val13;
        AnimData o = AnimSystem.Move(animObject, from, to, (float) delayTime, (float) time, num25 != 0, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num26 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num27 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        Vector3? from = v;
        Vector3 to = val;
        double delayTime = (double) num26;
        double time = (double) num27;
        int num28 = flag ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.Move(animObject, from, to, (float) delayTime, (float) time, num28 != 0, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num29 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num30 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        Vector3? from = v;
        Vector3 to = val;
        double delayTime = (double) num29;
        double time = (double) num30;
        int num31 = flag ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.Move(animObject, from, to, (float) delayTime, (float) time, num31 != 0, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num32 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num33 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        Vector3? from = v;
        Vector3 to = val;
        double delayTime = (double) num32;
        double time = (double) num33;
        int num34 = flag ? 1 : 0;
        AnimData o = AnimSystem.Move(animObject, from, to, (float) delayTime, (float) time, num34 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num35 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num36 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Vector3? from = v;
        Vector3 to = val;
        double delayTime = (double) num35;
        double time = (double) num36;
        AnimData o = AnimSystem.Move(animObject, from, to, (float) delayTime, (float) time);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num37 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector3? from = v;
        Vector3 to = val;
        double delayTime = (double) num37;
        AnimData o = AnimSystem.Move(animObject, from, to, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<GameObject>(L, 1))
        {
          if (objectTranslator.Assignable<Vector3?>(L, 2))
          {
            if (objectTranslator.Assignable<Vector3>(L, 3))
            {
              GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
              Vector3? v;
              objectTranslator.Get<Vector3?>(L, 2, out v);
              Vector3 val;
              objectTranslator.Get(L, 3, out val);
              Vector3? from = v;
              Vector3 to = val;
              AnimData o = AnimSystem.Move(animObject, from, to);
              objectTranslator.Push(L, (object) o);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.Move!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Rotate_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 12 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<RepeatType>(L, 11) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 12))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val1;
        objectTranslator.Get(L, 3, out val1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val2;
        objectTranslator.Get(L, 9, out val2);
        bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        RepeatType val3;
        objectTranslator.Get(L, 11, out val3);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 12);
        Vector3? from = v;
        Vector3 to = val1;
        double time = (double) num2;
        double delayTime = (double) num3;
        int num5 = flag1 ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val2;
        int num6 = flag2 ? 1 : 0;
        int num7 = (int) val3;
        int repeatCount = num4;
        AnimData o = AnimSystem.Rotate(animObject, from, to, (float) time, (float) delayTime, num5 != 0, callBack, parameter, (InterpType) interp, num6 != 0, (RepeatType) num7, repeatCount);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 11 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<RepeatType>(L, 11))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val4;
        objectTranslator.Get(L, 3, out val4);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag3 = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val5;
        objectTranslator.Get(L, 9, out val5);
        bool flag4 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        RepeatType val6;
        objectTranslator.Get(L, 11, out val6);
        Vector3? from = v;
        Vector3 to = val4;
        double time = (double) num8;
        double delayTime = (double) num9;
        int num10 = flag3 ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val5;
        int num11 = flag4 ? 1 : 0;
        int num12 = (int) val6;
        AnimData o = AnimSystem.Rotate(animObject, from, to, (float) time, (float) delayTime, num10 != 0, callBack, parameter, (InterpType) interp, num11 != 0, (RepeatType) num12);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val7;
        objectTranslator.Get(L, 3, out val7);
        float num13 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag5 = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val8;
        objectTranslator.Get(L, 9, out val8);
        bool flag6 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        Vector3? from = v;
        Vector3 to = val7;
        double time = (double) num13;
        double delayTime = (double) num14;
        int num15 = flag5 ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val8;
        int num16 = flag6 ? 1 : 0;
        AnimData o = AnimSystem.Rotate(animObject, from, to, (float) time, (float) delayTime, num15 != 0, callBack, parameter, (InterpType) interp, num16 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val9;
        objectTranslator.Get(L, 3, out val9);
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num18 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val10;
        objectTranslator.Get(L, 9, out val10);
        Vector3? from = v;
        Vector3 to = val9;
        double time = (double) num17;
        double delayTime = (double) num18;
        int num19 = flag ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val10;
        AnimData o = AnimSystem.Rotate(animObject, from, to, (float) time, (float) delayTime, num19 != 0, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num21 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num20;
        double delayTime = (double) num21;
        int num22 = flag ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.Rotate(animObject, from, to, (float) time, (float) delayTime, num22 != 0, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num23 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num24 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num23;
        double delayTime = (double) num24;
        int num25 = flag ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.Rotate(animObject, from, to, (float) time, (float) delayTime, num25 != 0, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num26 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num27 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num26;
        double delayTime = (double) num27;
        int num28 = flag ? 1 : 0;
        AnimData o = AnimSystem.Rotate(animObject, from, to, (float) time, (float) delayTime, num28 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num29 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num30 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num29;
        double delayTime = (double) num30;
        AnimData o = AnimSystem.Rotate(animObject, from, to, (float) time, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num31 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num31;
        AnimData o = AnimSystem.Rotate(animObject, from, to, (float) time);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<GameObject>(L, 1))
        {
          if (objectTranslator.Assignable<Vector3?>(L, 2))
          {
            if (objectTranslator.Assignable<Vector3>(L, 3))
            {
              GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
              Vector3? v;
              objectTranslator.Get<Vector3?>(L, 2, out v);
              Vector3 val;
              objectTranslator.Get(L, 3, out val);
              Vector3? from = v;
              Vector3 to = val;
              AnimData o = AnimSystem.Rotate(animObject, from, to);
              objectTranslator.Push(L, (object) o);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.Rotate!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Rotation_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 12 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Quaternion?>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<RepeatType>(L, 11) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 12))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Quaternion? v;
        objectTranslator.Get<Quaternion?>(L, 2, out v);
        Quaternion val1;
        objectTranslator.Get(L, 3, out val1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val2;
        objectTranslator.Get(L, 9, out val2);
        bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        RepeatType val3;
        objectTranslator.Get(L, 11, out val3);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 12);
        Quaternion? from = v;
        Quaternion to = val1;
        double time = (double) num2;
        double delayTime = (double) num3;
        int num5 = flag1 ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val2;
        int num6 = flag2 ? 1 : 0;
        int num7 = (int) val3;
        int repeatCount = num4;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time, (float) delayTime, num5 != 0, callBack, parameter, (InterpType) interp, num6 != 0, (RepeatType) num7, repeatCount);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 11 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Quaternion?>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<RepeatType>(L, 11))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Quaternion? v;
        objectTranslator.Get<Quaternion?>(L, 2, out v);
        Quaternion val4;
        objectTranslator.Get(L, 3, out val4);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag3 = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val5;
        objectTranslator.Get(L, 9, out val5);
        bool flag4 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        RepeatType val6;
        objectTranslator.Get(L, 11, out val6);
        Quaternion? from = v;
        Quaternion to = val4;
        double time = (double) num8;
        double delayTime = (double) num9;
        int num10 = flag3 ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val5;
        int num11 = flag4 ? 1 : 0;
        int num12 = (int) val6;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time, (float) delayTime, num10 != 0, callBack, parameter, (InterpType) interp, num11 != 0, (RepeatType) num12);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Quaternion?>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Quaternion? v;
        objectTranslator.Get<Quaternion?>(L, 2, out v);
        Quaternion val7;
        objectTranslator.Get(L, 3, out val7);
        float num13 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag5 = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val8;
        objectTranslator.Get(L, 9, out val8);
        bool flag6 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        Quaternion? from = v;
        Quaternion to = val7;
        double time = (double) num13;
        double delayTime = (double) num14;
        int num15 = flag5 ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val8;
        int num16 = flag6 ? 1 : 0;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time, (float) delayTime, num15 != 0, callBack, parameter, (InterpType) interp, num16 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Quaternion?>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Quaternion? v;
        objectTranslator.Get<Quaternion?>(L, 2, out v);
        Quaternion val9;
        objectTranslator.Get(L, 3, out val9);
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num18 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val10;
        objectTranslator.Get(L, 9, out val10);
        Quaternion? from = v;
        Quaternion to = val9;
        double time = (double) num17;
        double delayTime = (double) num18;
        int num19 = flag ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val10;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time, (float) delayTime, num19 != 0, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Quaternion?>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Quaternion? v;
        objectTranslator.Get<Quaternion?>(L, 2, out v);
        Quaternion val;
        objectTranslator.Get(L, 3, out val);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num21 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        Quaternion? from = v;
        Quaternion to = val;
        double time = (double) num20;
        double delayTime = (double) num21;
        int num22 = flag ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time, (float) delayTime, num22 != 0, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Quaternion?>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Quaternion? v;
        objectTranslator.Get<Quaternion?>(L, 2, out v);
        Quaternion val;
        objectTranslator.Get(L, 3, out val);
        float num23 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num24 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        Quaternion? from = v;
        Quaternion to = val;
        double time = (double) num23;
        double delayTime = (double) num24;
        int num25 = flag ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time, (float) delayTime, num25 != 0, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Quaternion?>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Quaternion? v;
        objectTranslator.Get<Quaternion?>(L, 2, out v);
        Quaternion val;
        objectTranslator.Get(L, 3, out val);
        float num26 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num27 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        Quaternion? from = v;
        Quaternion to = val;
        double time = (double) num26;
        double delayTime = (double) num27;
        int num28 = flag ? 1 : 0;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time, (float) delayTime, num28 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Quaternion?>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Quaternion? v;
        objectTranslator.Get<Quaternion?>(L, 2, out v);
        Quaternion val;
        objectTranslator.Get(L, 3, out val);
        float num29 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num30 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Quaternion? from = v;
        Quaternion to = val;
        double time = (double) num29;
        double delayTime = (double) num30;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Quaternion?>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Quaternion? v;
        objectTranslator.Get<Quaternion?>(L, 2, out v);
        Quaternion val;
        objectTranslator.Get(L, 3, out val);
        float num31 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Quaternion? from = v;
        Quaternion to = val;
        double time = (double) num31;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Quaternion?>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Quaternion? v;
        objectTranslator.Get<Quaternion?>(L, 2, out v);
        Quaternion val;
        objectTranslator.Get(L, 3, out val);
        Quaternion? from = v;
        Quaternion to = val;
        AnimData o = AnimSystem.Rotation(animObject, from, to);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 12 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<RepeatType>(L, 11) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 12))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val11;
        objectTranslator.Get(L, 3, out val11);
        float num32 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num33 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag7 = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val12;
        objectTranslator.Get(L, 9, out val12);
        bool flag8 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        RepeatType val13;
        objectTranslator.Get(L, 11, out val13);
        int num34 = XLua.LuaDLL.Lua.xlua_tointeger(L, 12);
        Vector3? from = v;
        Vector3 to = val11;
        double time = (double) num32;
        double delayTime = (double) num33;
        int num35 = flag7 ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val12;
        int num36 = flag8 ? 1 : 0;
        int num37 = (int) val13;
        int repeatCount = num34;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time, (float) delayTime, num35 != 0, callBack, parameter, (InterpType) interp, num36 != 0, (RepeatType) num37, repeatCount);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 11 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<RepeatType>(L, 11))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val14;
        objectTranslator.Get(L, 3, out val14);
        float num38 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num39 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag9 = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val15;
        objectTranslator.Get(L, 9, out val15);
        bool flag10 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        RepeatType val16;
        objectTranslator.Get(L, 11, out val16);
        Vector3? from = v;
        Vector3 to = val14;
        double time = (double) num38;
        double delayTime = (double) num39;
        int num40 = flag9 ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val15;
        int num41 = flag10 ? 1 : 0;
        int num42 = (int) val16;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time, (float) delayTime, num40 != 0, callBack, parameter, (InterpType) interp, num41 != 0, (RepeatType) num42);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val17;
        objectTranslator.Get(L, 3, out val17);
        float num43 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num44 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag11 = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val18;
        objectTranslator.Get(L, 9, out val18);
        bool flag12 = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        Vector3? from = v;
        Vector3 to = val17;
        double time = (double) num43;
        double delayTime = (double) num44;
        int num45 = flag11 ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val18;
        int num46 = flag12 ? 1 : 0;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time, (float) delayTime, num45 != 0, callBack, parameter, (InterpType) interp, num46 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val19;
        objectTranslator.Get(L, 3, out val19);
        float num47 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num48 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val20;
        objectTranslator.Get(L, 9, out val20);
        Vector3? from = v;
        Vector3 to = val19;
        double time = (double) num47;
        double delayTime = (double) num48;
        int num49 = flag ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val20;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time, (float) delayTime, num49 != 0, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num50 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num51 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num50;
        double delayTime = (double) num51;
        int num52 = flag ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time, (float) delayTime, num52 != 0, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num53 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num54 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num53;
        double delayTime = (double) num54;
        int num55 = flag ? 1 : 0;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time, (float) delayTime, num55 != 0, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num56 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num57 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num56;
        double delayTime = (double) num57;
        int num58 = flag ? 1 : 0;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time, (float) delayTime, num58 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num59 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num60 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num59;
        double delayTime = (double) num60;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num61 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num61;
        AnimData o = AnimSystem.Rotation(animObject, from, to, (float) time);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<GameObject>(L, 1))
        {
          if (objectTranslator.Assignable<Vector3?>(L, 2))
          {
            if (objectTranslator.Assignable<Vector3>(L, 3))
            {
              GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
              Vector3? v;
              objectTranslator.Get<Vector3?>(L, 2, out v);
              Vector3 val;
              objectTranslator.Get(L, 3, out val);
              Vector3? from = v;
              Vector3 to = val;
              AnimData o = AnimSystem.Rotation(animObject, from, to);
              objectTranslator.Push(L, (object) o);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.Rotation!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Scale_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 11 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<AnimCallBack>(L, 5) && objectTranslator.Assignable<object[]>(L, 6) && objectTranslator.Assignable<InterpType>(L, 7) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 8) && objectTranslator.Assignable<RepeatType>(L, 9) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 10) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 11))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val1;
        objectTranslator.Get(L, 3, out val1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 5);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 6, typeof (object[]));
        InterpType val2;
        objectTranslator.Get(L, 7, out val2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 8);
        RepeatType val3;
        objectTranslator.Get(L, 9, out val3);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 10);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 11);
        Vector3? from = v;
        Vector3 to = val1;
        double time = (double) num2;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val2;
        int num5 = flag ? 1 : 0;
        int num6 = (int) val3;
        int repeatCount = num3;
        double delayTime = (double) num4;
        AnimData o = AnimSystem.Scale(animObject, from, to, (float) time, callBack, parameter, (InterpType) interp, num5 != 0, (RepeatType) num6, repeatCount, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<AnimCallBack>(L, 5) && objectTranslator.Assignable<object[]>(L, 6) && objectTranslator.Assignable<InterpType>(L, 7) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 8) && objectTranslator.Assignable<RepeatType>(L, 9) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 10))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val4;
        objectTranslator.Get(L, 3, out val4);
        float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 5);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 6, typeof (object[]));
        InterpType val5;
        objectTranslator.Get(L, 7, out val5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 8);
        RepeatType val6;
        objectTranslator.Get(L, 9, out val6);
        int num8 = XLua.LuaDLL.Lua.xlua_tointeger(L, 10);
        Vector3? from = v;
        Vector3 to = val4;
        double time = (double) num7;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val5;
        int num9 = flag ? 1 : 0;
        int num10 = (int) val6;
        int repeatCount = num8;
        AnimData o = AnimSystem.Scale(animObject, from, to, (float) time, callBack, parameter, (InterpType) interp, num9 != 0, (RepeatType) num10, repeatCount);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<AnimCallBack>(L, 5) && objectTranslator.Assignable<object[]>(L, 6) && objectTranslator.Assignable<InterpType>(L, 7) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 8) && objectTranslator.Assignable<RepeatType>(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val7;
        objectTranslator.Get(L, 3, out val7);
        float num11 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 5);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 6, typeof (object[]));
        InterpType val8;
        objectTranslator.Get(L, 7, out val8);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 8);
        RepeatType val9;
        objectTranslator.Get(L, 9, out val9);
        Vector3? from = v;
        Vector3 to = val7;
        double time = (double) num11;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val8;
        int num12 = flag ? 1 : 0;
        int num13 = (int) val9;
        AnimData o = AnimSystem.Scale(animObject, from, to, (float) time, callBack, parameter, (InterpType) interp, num12 != 0, (RepeatType) num13);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<AnimCallBack>(L, 5) && objectTranslator.Assignable<object[]>(L, 6) && objectTranslator.Assignable<InterpType>(L, 7) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val10;
        objectTranslator.Get(L, 3, out val10);
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 5);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 6, typeof (object[]));
        InterpType val11;
        objectTranslator.Get(L, 7, out val11);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 8);
        Vector3? from = v;
        Vector3 to = val10;
        double time = (double) num14;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val11;
        int num15 = flag ? 1 : 0;
        AnimData o = AnimSystem.Scale(animObject, from, to, (float) time, callBack, parameter, (InterpType) interp, num15 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<AnimCallBack>(L, 5) && objectTranslator.Assignable<object[]>(L, 6) && objectTranslator.Assignable<InterpType>(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val12;
        objectTranslator.Get(L, 3, out val12);
        float num16 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 5);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 6, typeof (object[]));
        InterpType val13;
        objectTranslator.Get(L, 7, out val13);
        Vector3? from = v;
        Vector3 to = val12;
        double time = (double) num16;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val13;
        AnimData o = AnimSystem.Scale(animObject, from, to, (float) time, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<AnimCallBack>(L, 5) && objectTranslator.Assignable<object[]>(L, 6))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 5);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 6, typeof (object[]));
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num17;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.Scale(animObject, from, to, (float) time, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<AnimCallBack>(L, 5))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num18 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 5);
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num18;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.Scale(animObject, from, to, (float) time, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num19 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector3? from = v;
        Vector3 to = val;
        double time = (double) num19;
        AnimData o = AnimSystem.Scale(animObject, from, to, (float) time);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<GameObject>(L, 1))
        {
          if (objectTranslator.Assignable<Vector3?>(L, 2))
          {
            if (objectTranslator.Assignable<Vector3>(L, 3))
            {
              GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
              Vector3? v;
              objectTranslator.Get<Vector3?>(L, 2, out v);
              Vector3 val;
              objectTranslator.Get(L, 3, out val);
              Vector3? from = v;
              Vector3 to = val;
              AnimData o = AnimSystem.Scale(animObject, from, to);
              objectTranslator.Push(L, (object) o);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.Scale!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CustomMethodToFloat_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 11 && objectTranslator.Assignable<AnimCustomMethodFloat>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && objectTranslator.Assignable<RepeatType>(L, 10) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 11))
      {
        AnimCustomMethodFloat method = objectTranslator.GetDelegate<AnimCustomMethodFloat>(L, 1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val1;
        objectTranslator.Get(L, 8, out val1);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        RepeatType val2;
        objectTranslator.Get(L, 10, out val2);
        int num6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 11);
        double from = (double) num2;
        double to = (double) num3;
        double time = (double) num4;
        double delayTime = (double) num5;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val1;
        int num7 = flag ? 1 : 0;
        int num8 = (int) val2;
        int repeatCount = num6;
        AnimData o = AnimSystem.CustomMethodToFloat(method, (float) from, (float) to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num7 != 0, (RepeatType) num8, repeatCount);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<AnimCustomMethodFloat>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && objectTranslator.Assignable<RepeatType>(L, 10))
      {
        AnimCustomMethodFloat method = objectTranslator.GetDelegate<AnimCustomMethodFloat>(L, 1);
        float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num10 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num11 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num12 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val3;
        objectTranslator.Get(L, 8, out val3);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        RepeatType val4;
        objectTranslator.Get(L, 10, out val4);
        double from = (double) num9;
        double to = (double) num10;
        double time = (double) num11;
        double delayTime = (double) num12;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val3;
        int num13 = flag ? 1 : 0;
        int num14 = (int) val4;
        AnimData o = AnimSystem.CustomMethodToFloat(method, (float) from, (float) to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num13 != 0, (RepeatType) num14);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<AnimCustomMethodFloat>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9))
      {
        AnimCustomMethodFloat method = objectTranslator.GetDelegate<AnimCustomMethodFloat>(L, 1);
        float num15 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num16 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num18 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val;
        objectTranslator.Get(L, 8, out val);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        double from = (double) num15;
        double to = (double) num16;
        double time = (double) num17;
        double delayTime = (double) num18;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val;
        int num19 = flag ? 1 : 0;
        AnimData o = AnimSystem.CustomMethodToFloat(method, (float) from, (float) to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num19 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<AnimCustomMethodFloat>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8))
      {
        AnimCustomMethodFloat method = objectTranslator.GetDelegate<AnimCustomMethodFloat>(L, 1);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num21 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num22 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num23 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val;
        objectTranslator.Get(L, 8, out val);
        double from = (double) num20;
        double to = (double) num21;
        double time = (double) num22;
        double delayTime = (double) num23;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val;
        AnimData o = AnimSystem.CustomMethodToFloat(method, (float) from, (float) to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<AnimCustomMethodFloat>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7))
      {
        AnimCustomMethodFloat method = objectTranslator.GetDelegate<AnimCustomMethodFloat>(L, 1);
        float num24 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num25 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num26 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num27 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        double from = (double) num24;
        double to = (double) num25;
        double time = (double) num26;
        double delayTime = (double) num27;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.CustomMethodToFloat(method, (float) from, (float) to, (float) time, (float) delayTime, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<AnimCustomMethodFloat>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6))
      {
        AnimCustomMethodFloat method = objectTranslator.GetDelegate<AnimCustomMethodFloat>(L, 1);
        float num28 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num29 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num30 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num31 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        double from = (double) num28;
        double to = (double) num29;
        double time = (double) num30;
        double delayTime = (double) num31;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.CustomMethodToFloat(method, (float) from, (float) to, (float) time, (float) delayTime, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<AnimCustomMethodFloat>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        AnimCustomMethodFloat method = objectTranslator.GetDelegate<AnimCustomMethodFloat>(L, 1);
        float num32 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num33 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num34 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num35 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        double from = (double) num32;
        double to = (double) num33;
        double time = (double) num34;
        double delayTime = (double) num35;
        AnimData o = AnimSystem.CustomMethodToFloat(method, (float) from, (float) to, (float) time, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<AnimCustomMethodFloat>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        AnimCustomMethodFloat method = objectTranslator.GetDelegate<AnimCustomMethodFloat>(L, 1);
        float num36 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num37 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num38 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        double from = (double) num36;
        double to = (double) num37;
        double time = (double) num38;
        AnimData o = AnimSystem.CustomMethodToFloat(method, (float) from, (float) to, (float) time);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<AnimCustomMethodFloat>(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              AnimCustomMethodFloat method = objectTranslator.GetDelegate<AnimCustomMethodFloat>(L, 1);
              float num39 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
              float num40 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
              double from = (double) num39;
              double to = (double) num40;
              AnimData o = AnimSystem.CustomMethodToFloat(method, (float) from, (float) to);
              objectTranslator.Push(L, (object) o);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.CustomMethodToFloat!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CustomMethodToVector2_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 11 && objectTranslator.Assignable<AnimCustomMethodVector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && objectTranslator.Assignable<RepeatType>(L, 10) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 11))
      {
        AnimCustomMethodVector2 method = objectTranslator.GetDelegate<AnimCustomMethodVector2>(L, 1);
        Vector2 val1;
        objectTranslator.Get(L, 2, out val1);
        Vector2 val2;
        objectTranslator.Get(L, 3, out val2);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val3;
        objectTranslator.Get(L, 8, out val3);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        RepeatType val4;
        objectTranslator.Get(L, 10, out val4);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 11);
        Vector2 from = val1;
        Vector2 to = val2;
        double time = (double) num2;
        double delayTime = (double) num3;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val3;
        int num5 = flag ? 1 : 0;
        int num6 = (int) val4;
        int repeatCount = num4;
        AnimData vector2 = AnimSystem.CustomMethodToVector2(method, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num5 != 0, (RepeatType) num6, repeatCount);
        objectTranslator.Push(L, (object) vector2);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<AnimCustomMethodVector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && objectTranslator.Assignable<RepeatType>(L, 10))
      {
        AnimCustomMethodVector2 method = objectTranslator.GetDelegate<AnimCustomMethodVector2>(L, 1);
        Vector2 val5;
        objectTranslator.Get(L, 2, out val5);
        Vector2 val6;
        objectTranslator.Get(L, 3, out val6);
        float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val7;
        objectTranslator.Get(L, 8, out val7);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        RepeatType val8;
        objectTranslator.Get(L, 10, out val8);
        Vector2 from = val5;
        Vector2 to = val6;
        double time = (double) num7;
        double delayTime = (double) num8;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val7;
        int num9 = flag ? 1 : 0;
        int num10 = (int) val8;
        AnimData vector2 = AnimSystem.CustomMethodToVector2(method, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num9 != 0, (RepeatType) num10);
        objectTranslator.Push(L, (object) vector2);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<AnimCustomMethodVector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9))
      {
        AnimCustomMethodVector2 method = objectTranslator.GetDelegate<AnimCustomMethodVector2>(L, 1);
        Vector2 val9;
        objectTranslator.Get(L, 2, out val9);
        Vector2 val10;
        objectTranslator.Get(L, 3, out val10);
        float num11 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num12 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val11;
        objectTranslator.Get(L, 8, out val11);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        Vector2 from = val9;
        Vector2 to = val10;
        double time = (double) num11;
        double delayTime = (double) num12;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val11;
        int num13 = flag ? 1 : 0;
        AnimData vector2 = AnimSystem.CustomMethodToVector2(method, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num13 != 0);
        objectTranslator.Push(L, (object) vector2);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<AnimCustomMethodVector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8))
      {
        AnimCustomMethodVector2 method = objectTranslator.GetDelegate<AnimCustomMethodVector2>(L, 1);
        Vector2 val12;
        objectTranslator.Get(L, 2, out val12);
        Vector2 val13;
        objectTranslator.Get(L, 3, out val13);
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num15 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val14;
        objectTranslator.Get(L, 8, out val14);
        Vector2 from = val12;
        Vector2 to = val13;
        double time = (double) num14;
        double delayTime = (double) num15;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val14;
        AnimData vector2 = AnimSystem.CustomMethodToVector2(method, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) vector2);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<AnimCustomMethodVector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7))
      {
        AnimCustomMethodVector2 method = objectTranslator.GetDelegate<AnimCustomMethodVector2>(L, 1);
        Vector2 val15;
        objectTranslator.Get(L, 2, out val15);
        Vector2 val16;
        objectTranslator.Get(L, 3, out val16);
        float num16 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        Vector2 from = val15;
        Vector2 to = val16;
        double time = (double) num16;
        double delayTime = (double) num17;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData vector2 = AnimSystem.CustomMethodToVector2(method, from, to, (float) time, (float) delayTime, callBack, parameter);
        objectTranslator.Push(L, (object) vector2);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<AnimCustomMethodVector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6))
      {
        AnimCustomMethodVector2 method = objectTranslator.GetDelegate<AnimCustomMethodVector2>(L, 1);
        Vector2 val17;
        objectTranslator.Get(L, 2, out val17);
        Vector2 val18;
        objectTranslator.Get(L, 3, out val18);
        float num18 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num19 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        Vector2 from = val17;
        Vector2 to = val18;
        double time = (double) num18;
        double delayTime = (double) num19;
        AnimCallBack callBack = animCallBack;
        AnimData vector2 = AnimSystem.CustomMethodToVector2(method, from, to, (float) time, (float) delayTime, callBack);
        objectTranslator.Push(L, (object) vector2);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<AnimCustomMethodVector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        AnimCustomMethodVector2 method = objectTranslator.GetDelegate<AnimCustomMethodVector2>(L, 1);
        Vector2 val19;
        objectTranslator.Get(L, 2, out val19);
        Vector2 val20;
        objectTranslator.Get(L, 3, out val20);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num21 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Vector2 from = val19;
        Vector2 to = val20;
        double time = (double) num20;
        double delayTime = (double) num21;
        AnimData vector2 = AnimSystem.CustomMethodToVector2(method, from, to, (float) time, (float) delayTime);
        objectTranslator.Push(L, (object) vector2);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<AnimCustomMethodVector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        AnimCustomMethodVector2 method = objectTranslator.GetDelegate<AnimCustomMethodVector2>(L, 1);
        Vector2 val21;
        objectTranslator.Get(L, 2, out val21);
        Vector2 val22;
        objectTranslator.Get(L, 3, out val22);
        float num22 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector2 from = val21;
        Vector2 to = val22;
        double time = (double) num22;
        AnimData vector2 = AnimSystem.CustomMethodToVector2(method, from, to, (float) time);
        objectTranslator.Push(L, (object) vector2);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<AnimCustomMethodVector2>(L, 1))
        {
          if (objectTranslator.Assignable<Vector2>(L, 2))
          {
            if (objectTranslator.Assignable<Vector2>(L, 3))
            {
              AnimCustomMethodVector2 method = objectTranslator.GetDelegate<AnimCustomMethodVector2>(L, 1);
              Vector2 val23;
              objectTranslator.Get(L, 2, out val23);
              Vector2 val24;
              objectTranslator.Get(L, 3, out val24);
              Vector2 from = val23;
              Vector2 to = val24;
              AnimData vector2 = AnimSystem.CustomMethodToVector2(method, from, to);
              objectTranslator.Push(L, (object) vector2);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.CustomMethodToVector2!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CustomMethodToVector3_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 11 && objectTranslator.Assignable<AnimCustomMethodVector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && objectTranslator.Assignable<RepeatType>(L, 10) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 11))
      {
        AnimCustomMethodVector3 method = objectTranslator.GetDelegate<AnimCustomMethodVector3>(L, 1);
        Vector3 val1;
        objectTranslator.Get(L, 2, out val1);
        Vector3 val2;
        objectTranslator.Get(L, 3, out val2);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val3;
        objectTranslator.Get(L, 8, out val3);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        RepeatType val4;
        objectTranslator.Get(L, 10, out val4);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 11);
        Vector3 from = val1;
        Vector3 to = val2;
        double time = (double) num2;
        double delayTime = (double) num3;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val3;
        int num5 = flag ? 1 : 0;
        int num6 = (int) val4;
        int repeatCount = num4;
        AnimData vector3 = AnimSystem.CustomMethodToVector3(method, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num5 != 0, (RepeatType) num6, repeatCount);
        objectTranslator.Push(L, (object) vector3);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<AnimCustomMethodVector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && objectTranslator.Assignable<RepeatType>(L, 10))
      {
        AnimCustomMethodVector3 method = objectTranslator.GetDelegate<AnimCustomMethodVector3>(L, 1);
        Vector3 val5;
        objectTranslator.Get(L, 2, out val5);
        Vector3 val6;
        objectTranslator.Get(L, 3, out val6);
        float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val7;
        objectTranslator.Get(L, 8, out val7);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        RepeatType val8;
        objectTranslator.Get(L, 10, out val8);
        Vector3 from = val5;
        Vector3 to = val6;
        double time = (double) num7;
        double delayTime = (double) num8;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val7;
        int num9 = flag ? 1 : 0;
        int num10 = (int) val8;
        AnimData vector3 = AnimSystem.CustomMethodToVector3(method, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num9 != 0, (RepeatType) num10);
        objectTranslator.Push(L, (object) vector3);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<AnimCustomMethodVector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9))
      {
        AnimCustomMethodVector3 method = objectTranslator.GetDelegate<AnimCustomMethodVector3>(L, 1);
        Vector3 val9;
        objectTranslator.Get(L, 2, out val9);
        Vector3 val10;
        objectTranslator.Get(L, 3, out val10);
        float num11 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num12 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val11;
        objectTranslator.Get(L, 8, out val11);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        Vector3 from = val9;
        Vector3 to = val10;
        double time = (double) num11;
        double delayTime = (double) num12;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val11;
        int num13 = flag ? 1 : 0;
        AnimData vector3 = AnimSystem.CustomMethodToVector3(method, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num13 != 0);
        objectTranslator.Push(L, (object) vector3);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<AnimCustomMethodVector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8))
      {
        AnimCustomMethodVector3 method = objectTranslator.GetDelegate<AnimCustomMethodVector3>(L, 1);
        Vector3 val12;
        objectTranslator.Get(L, 2, out val12);
        Vector3 val13;
        objectTranslator.Get(L, 3, out val13);
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num15 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val14;
        objectTranslator.Get(L, 8, out val14);
        Vector3 from = val12;
        Vector3 to = val13;
        double time = (double) num14;
        double delayTime = (double) num15;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val14;
        AnimData vector3 = AnimSystem.CustomMethodToVector3(method, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) vector3);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<AnimCustomMethodVector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7))
      {
        AnimCustomMethodVector3 method = objectTranslator.GetDelegate<AnimCustomMethodVector3>(L, 1);
        Vector3 val15;
        objectTranslator.Get(L, 2, out val15);
        Vector3 val16;
        objectTranslator.Get(L, 3, out val16);
        float num16 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        Vector3 from = val15;
        Vector3 to = val16;
        double time = (double) num16;
        double delayTime = (double) num17;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData vector3 = AnimSystem.CustomMethodToVector3(method, from, to, (float) time, (float) delayTime, callBack, parameter);
        objectTranslator.Push(L, (object) vector3);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<AnimCustomMethodVector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6))
      {
        AnimCustomMethodVector3 method = objectTranslator.GetDelegate<AnimCustomMethodVector3>(L, 1);
        Vector3 val17;
        objectTranslator.Get(L, 2, out val17);
        Vector3 val18;
        objectTranslator.Get(L, 3, out val18);
        float num18 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num19 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        Vector3 from = val17;
        Vector3 to = val18;
        double time = (double) num18;
        double delayTime = (double) num19;
        AnimCallBack callBack = animCallBack;
        AnimData vector3 = AnimSystem.CustomMethodToVector3(method, from, to, (float) time, (float) delayTime, callBack);
        objectTranslator.Push(L, (object) vector3);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<AnimCustomMethodVector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        AnimCustomMethodVector3 method = objectTranslator.GetDelegate<AnimCustomMethodVector3>(L, 1);
        Vector3 val19;
        objectTranslator.Get(L, 2, out val19);
        Vector3 val20;
        objectTranslator.Get(L, 3, out val20);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num21 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Vector3 from = val19;
        Vector3 to = val20;
        double time = (double) num20;
        double delayTime = (double) num21;
        AnimData vector3 = AnimSystem.CustomMethodToVector3(method, from, to, (float) time, (float) delayTime);
        objectTranslator.Push(L, (object) vector3);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<AnimCustomMethodVector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        AnimCustomMethodVector3 method = objectTranslator.GetDelegate<AnimCustomMethodVector3>(L, 1);
        Vector3 val21;
        objectTranslator.Get(L, 2, out val21);
        Vector3 val22;
        objectTranslator.Get(L, 3, out val22);
        float num22 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector3 from = val21;
        Vector3 to = val22;
        double time = (double) num22;
        AnimData vector3 = AnimSystem.CustomMethodToVector3(method, from, to, (float) time);
        objectTranslator.Push(L, (object) vector3);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<AnimCustomMethodVector3>(L, 1))
        {
          if (objectTranslator.Assignable<Vector3>(L, 2))
          {
            if (objectTranslator.Assignable<Vector3>(L, 3))
            {
              AnimCustomMethodVector3 method = objectTranslator.GetDelegate<AnimCustomMethodVector3>(L, 1);
              Vector3 val23;
              objectTranslator.Get(L, 2, out val23);
              Vector3 val24;
              objectTranslator.Get(L, 3, out val24);
              Vector3 from = val23;
              Vector3 to = val24;
              AnimData vector3 = AnimSystem.CustomMethodToVector3(method, from, to);
              objectTranslator.Push(L, (object) vector3);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.CustomMethodToVector3!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CustomMethodToVector4_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 11 && objectTranslator.Assignable<AnimCustomMethodVector4>(L, 1) && objectTranslator.Assignable<Vector4>(L, 2) && objectTranslator.Assignable<Vector4>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && objectTranslator.Assignable<RepeatType>(L, 10) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 11))
      {
        AnimCustomMethodVector4 method = objectTranslator.GetDelegate<AnimCustomMethodVector4>(L, 1);
        Vector4 val1;
        objectTranslator.Get(L, 2, out val1);
        Vector4 val2;
        objectTranslator.Get(L, 3, out val2);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val3;
        objectTranslator.Get(L, 8, out val3);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        RepeatType val4;
        objectTranslator.Get(L, 10, out val4);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 11);
        Vector4 from = val1;
        Vector4 to = val2;
        double time = (double) num2;
        double delayTime = (double) num3;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val3;
        int num5 = flag ? 1 : 0;
        int num6 = (int) val4;
        int repeatCount = num4;
        AnimData vector4 = AnimSystem.CustomMethodToVector4(method, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num5 != 0, (RepeatType) num6, repeatCount);
        objectTranslator.Push(L, (object) vector4);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<AnimCustomMethodVector4>(L, 1) && objectTranslator.Assignable<Vector4>(L, 2) && objectTranslator.Assignable<Vector4>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && objectTranslator.Assignable<RepeatType>(L, 10))
      {
        AnimCustomMethodVector4 method = objectTranslator.GetDelegate<AnimCustomMethodVector4>(L, 1);
        Vector4 val5;
        objectTranslator.Get(L, 2, out val5);
        Vector4 val6;
        objectTranslator.Get(L, 3, out val6);
        float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val7;
        objectTranslator.Get(L, 8, out val7);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        RepeatType val8;
        objectTranslator.Get(L, 10, out val8);
        Vector4 from = val5;
        Vector4 to = val6;
        double time = (double) num7;
        double delayTime = (double) num8;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val7;
        int num9 = flag ? 1 : 0;
        int num10 = (int) val8;
        AnimData vector4 = AnimSystem.CustomMethodToVector4(method, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num9 != 0, (RepeatType) num10);
        objectTranslator.Push(L, (object) vector4);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<AnimCustomMethodVector4>(L, 1) && objectTranslator.Assignable<Vector4>(L, 2) && objectTranslator.Assignable<Vector4>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9))
      {
        AnimCustomMethodVector4 method = objectTranslator.GetDelegate<AnimCustomMethodVector4>(L, 1);
        Vector4 val9;
        objectTranslator.Get(L, 2, out val9);
        Vector4 val10;
        objectTranslator.Get(L, 3, out val10);
        float num11 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num12 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val11;
        objectTranslator.Get(L, 8, out val11);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        Vector4 from = val9;
        Vector4 to = val10;
        double time = (double) num11;
        double delayTime = (double) num12;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val11;
        int num13 = flag ? 1 : 0;
        AnimData vector4 = AnimSystem.CustomMethodToVector4(method, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp, num13 != 0);
        objectTranslator.Push(L, (object) vector4);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<AnimCustomMethodVector4>(L, 1) && objectTranslator.Assignable<Vector4>(L, 2) && objectTranslator.Assignable<Vector4>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8))
      {
        AnimCustomMethodVector4 method = objectTranslator.GetDelegate<AnimCustomMethodVector4>(L, 1);
        Vector4 val12;
        objectTranslator.Get(L, 2, out val12);
        Vector4 val13;
        objectTranslator.Get(L, 3, out val13);
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num15 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val14;
        objectTranslator.Get(L, 8, out val14);
        Vector4 from = val12;
        Vector4 to = val13;
        double time = (double) num14;
        double delayTime = (double) num15;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val14;
        AnimData vector4 = AnimSystem.CustomMethodToVector4(method, from, to, (float) time, (float) delayTime, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) vector4);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<AnimCustomMethodVector4>(L, 1) && objectTranslator.Assignable<Vector4>(L, 2) && objectTranslator.Assignable<Vector4>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7))
      {
        AnimCustomMethodVector4 method = objectTranslator.GetDelegate<AnimCustomMethodVector4>(L, 1);
        Vector4 val15;
        objectTranslator.Get(L, 2, out val15);
        Vector4 val16;
        objectTranslator.Get(L, 3, out val16);
        float num16 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        Vector4 from = val15;
        Vector4 to = val16;
        double time = (double) num16;
        double delayTime = (double) num17;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData vector4 = AnimSystem.CustomMethodToVector4(method, from, to, (float) time, (float) delayTime, callBack, parameter);
        objectTranslator.Push(L, (object) vector4);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<AnimCustomMethodVector4>(L, 1) && objectTranslator.Assignable<Vector4>(L, 2) && objectTranslator.Assignable<Vector4>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6))
      {
        AnimCustomMethodVector4 method = objectTranslator.GetDelegate<AnimCustomMethodVector4>(L, 1);
        Vector4 val17;
        objectTranslator.Get(L, 2, out val17);
        Vector4 val18;
        objectTranslator.Get(L, 3, out val18);
        float num18 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num19 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        Vector4 from = val17;
        Vector4 to = val18;
        double time = (double) num18;
        double delayTime = (double) num19;
        AnimCallBack callBack = animCallBack;
        AnimData vector4 = AnimSystem.CustomMethodToVector4(method, from, to, (float) time, (float) delayTime, callBack);
        objectTranslator.Push(L, (object) vector4);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<AnimCustomMethodVector4>(L, 1) && objectTranslator.Assignable<Vector4>(L, 2) && objectTranslator.Assignable<Vector4>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        AnimCustomMethodVector4 method = objectTranslator.GetDelegate<AnimCustomMethodVector4>(L, 1);
        Vector4 val19;
        objectTranslator.Get(L, 2, out val19);
        Vector4 val20;
        objectTranslator.Get(L, 3, out val20);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num21 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Vector4 from = val19;
        Vector4 to = val20;
        double time = (double) num20;
        double delayTime = (double) num21;
        AnimData vector4 = AnimSystem.CustomMethodToVector4(method, from, to, (float) time, (float) delayTime);
        objectTranslator.Push(L, (object) vector4);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<AnimCustomMethodVector4>(L, 1) && objectTranslator.Assignable<Vector4>(L, 2) && objectTranslator.Assignable<Vector4>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        AnimCustomMethodVector4 method = objectTranslator.GetDelegate<AnimCustomMethodVector4>(L, 1);
        Vector4 val21;
        objectTranslator.Get(L, 2, out val21);
        Vector4 val22;
        objectTranslator.Get(L, 3, out val22);
        float num22 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector4 from = val21;
        Vector4 to = val22;
        double time = (double) num22;
        AnimData vector4 = AnimSystem.CustomMethodToVector4(method, from, to, (float) time);
        objectTranslator.Push(L, (object) vector4);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<AnimCustomMethodVector4>(L, 1))
        {
          if (objectTranslator.Assignable<Vector4>(L, 2))
          {
            if (objectTranslator.Assignable<Vector4>(L, 3))
            {
              AnimCustomMethodVector4 method = objectTranslator.GetDelegate<AnimCustomMethodVector4>(L, 1);
              Vector4 val23;
              objectTranslator.Get(L, 2, out val23);
              Vector4 val24;
              objectTranslator.Get(L, 3, out val24);
              Vector4 from = val23;
              Vector4 to = val24;
              AnimData vector4 = AnimSystem.CustomMethodToVector4(method, from, to);
              objectTranslator.Push(L, (object) vector4);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.CustomMethodToVector4!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BezierMove_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 10 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3[]>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<AnimCallBack>(L, 5) && objectTranslator.Assignable<object[]>(L, 6) && objectTranslator.Assignable<InterpType>(L, 7) && objectTranslator.Assignable<RepeatType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9) && objectTranslator.Assignable<PathType>(L, 10))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val1;
        objectTranslator.Get(L, 2, out val1);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 3, typeof (Vector3[]));
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 5);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 6, typeof (object[]));
        InterpType val2;
        objectTranslator.Get(L, 7, out val2);
        RepeatType val3;
        objectTranslator.Get(L, 8, out val3);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        PathType v;
        objectTranslator.Get<PathType>(L, 10, out v);
        Vector3 to = val1;
        Vector3[] t_Bezier_contral = vector3Array;
        double time = (double) num2;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val2;
        int num3 = (int) val3;
        int num4 = flag ? 1 : 0;
        int bezierMoveType = (int) v;
        AnimData o = AnimSystem.BezierMove(animObject, to, t_Bezier_contral, (float) time, callBack, parameter, (InterpType) interp, (RepeatType) num3, num4 != 0, (PathType) bezierMoveType);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3[]>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<AnimCallBack>(L, 5) && objectTranslator.Assignable<object[]>(L, 6) && objectTranslator.Assignable<InterpType>(L, 7) && objectTranslator.Assignable<RepeatType>(L, 8) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val4;
        objectTranslator.Get(L, 2, out val4);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 3, typeof (Vector3[]));
        float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 5);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 6, typeof (object[]));
        InterpType val5;
        objectTranslator.Get(L, 7, out val5);
        RepeatType val6;
        objectTranslator.Get(L, 8, out val6);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 9);
        Vector3 to = val4;
        Vector3[] t_Bezier_contral = vector3Array;
        double time = (double) num5;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val5;
        int num6 = (int) val6;
        int num7 = flag ? 1 : 0;
        AnimData o = AnimSystem.BezierMove(animObject, to, t_Bezier_contral, (float) time, callBack, parameter, (InterpType) interp, (RepeatType) num6, num7 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3[]>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<AnimCallBack>(L, 5) && objectTranslator.Assignable<object[]>(L, 6) && objectTranslator.Assignable<InterpType>(L, 7) && objectTranslator.Assignable<RepeatType>(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val7;
        objectTranslator.Get(L, 2, out val7);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 3, typeof (Vector3[]));
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 5);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 6, typeof (object[]));
        InterpType val8;
        objectTranslator.Get(L, 7, out val8);
        RepeatType val9;
        objectTranslator.Get(L, 8, out val9);
        Vector3 to = val7;
        Vector3[] t_Bezier_contral = vector3Array;
        double time = (double) num8;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val8;
        int num9 = (int) val9;
        AnimData o = AnimSystem.BezierMove(animObject, to, t_Bezier_contral, (float) time, callBack, parameter, (InterpType) interp, (RepeatType) num9);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3[]>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<AnimCallBack>(L, 5) && objectTranslator.Assignable<object[]>(L, 6) && objectTranslator.Assignable<InterpType>(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val10;
        objectTranslator.Get(L, 2, out val10);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 3, typeof (Vector3[]));
        float num10 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 5);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 6, typeof (object[]));
        InterpType val11;
        objectTranslator.Get(L, 7, out val11);
        Vector3 to = val10;
        Vector3[] t_Bezier_contral = vector3Array;
        double time = (double) num10;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val11;
        AnimData o = AnimSystem.BezierMove(animObject, to, t_Bezier_contral, (float) time, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3[]>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<AnimCallBack>(L, 5) && objectTranslator.Assignable<object[]>(L, 6))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 3, typeof (Vector3[]));
        float num11 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 5);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 6, typeof (object[]));
        Vector3 to = val;
        Vector3[] t_Bezier_contral = vector3Array;
        double time = (double) num11;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.BezierMove(animObject, to, t_Bezier_contral, (float) time, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3[]>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<AnimCallBack>(L, 5))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 3, typeof (Vector3[]));
        float num12 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 5);
        Vector3 to = val;
        Vector3[] t_Bezier_contral = vector3Array;
        double time = (double) num12;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.BezierMove(animObject, to, t_Bezier_contral, (float) time, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3[]>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 3, typeof (Vector3[]));
        float num13 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector3 to = val;
        Vector3[] t_Bezier_contral = vector3Array;
        double time = (double) num13;
        AnimData o = AnimSystem.BezierMove(animObject, to, t_Bezier_contral, (float) time);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3[]>(L, 3))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 3, typeof (Vector3[]));
        Vector3 to = val;
        Vector3[] t_Bezier_contral = vector3Array;
        AnimData o = AnimSystem.BezierMove(animObject, to, t_Bezier_contral);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 11 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<PathType>(L, 11))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val12;
        objectTranslator.Get(L, 2, out val12);
        Vector3 val13;
        objectTranslator.Get(L, 3, out val13);
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        float num15 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val14;
        objectTranslator.Get(L, 9, out val14);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        PathType v;
        objectTranslator.Get<PathType>(L, 11, out v);
        Vector3 from = val12;
        Vector3 to = val13;
        double time = (double) num14;
        float[] t_Bezier_contralRadius = numArray;
        double delayTime = (double) num15;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val14;
        int num16 = flag ? 1 : 0;
        int bezierMoveType = (int) v;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, (float) time, t_Bezier_contralRadius, (float) delayTime, callBack, parameter, (InterpType) interp, num16 != 0, (PathType) bezierMoveType);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val15;
        objectTranslator.Get(L, 2, out val15);
        Vector3 val16;
        objectTranslator.Get(L, 3, out val16);
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        float num18 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val17;
        objectTranslator.Get(L, 9, out val17);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        Vector3 from = val15;
        Vector3 to = val16;
        double time = (double) num17;
        float[] t_Bezier_contralRadius = numArray;
        double delayTime = (double) num18;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val17;
        int num19 = flag ? 1 : 0;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, (float) time, t_Bezier_contralRadius, (float) delayTime, callBack, parameter, (InterpType) interp, num19 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<InterpType>(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val18;
        objectTranslator.Get(L, 2, out val18);
        Vector3 val19;
        objectTranslator.Get(L, 3, out val19);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        float num21 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        InterpType val20;
        objectTranslator.Get(L, 9, out val20);
        Vector3 from = val18;
        Vector3 to = val19;
        double time = (double) num20;
        float[] t_Bezier_contralRadius = numArray;
        double delayTime = (double) num21;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val20;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, (float) time, t_Bezier_contralRadius, (float) delayTime, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val21;
        objectTranslator.Get(L, 2, out val21);
        Vector3 val22;
        objectTranslator.Get(L, 3, out val22);
        float num22 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        float num23 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        Vector3 from = val21;
        Vector3 to = val22;
        double time = (double) num22;
        float[] t_Bezier_contralRadius = numArray;
        double delayTime = (double) num23;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, (float) time, t_Bezier_contralRadius, (float) delayTime, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val23;
        objectTranslator.Get(L, 2, out val23);
        Vector3 val24;
        objectTranslator.Get(L, 3, out val24);
        float num24 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        float num25 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        Vector3 from = val23;
        Vector3 to = val24;
        double time = (double) num24;
        float[] t_Bezier_contralRadius = numArray;
        double delayTime = (double) num25;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, (float) time, t_Bezier_contralRadius, (float) delayTime, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val25;
        objectTranslator.Get(L, 2, out val25);
        Vector3 val26;
        objectTranslator.Get(L, 3, out val26);
        float num26 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        float num27 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        Vector3 from = val25;
        Vector3 to = val26;
        double time = (double) num26;
        float[] t_Bezier_contralRadius = numArray;
        double delayTime = (double) num27;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, (float) time, t_Bezier_contralRadius, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<float[]>(L, 5))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val27;
        objectTranslator.Get(L, 2, out val27);
        Vector3 val28;
        objectTranslator.Get(L, 3, out val28);
        float num28 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        Vector3 from = val27;
        Vector3 to = val28;
        double time = (double) num28;
        float[] t_Bezier_contralRadius = numArray;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, (float) time, t_Bezier_contralRadius);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 11 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<RepeatType>(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<PathType>(L, 11))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val29;
        objectTranslator.Get(L, 2, out val29);
        float num29 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        RepeatType val30;
        objectTranslator.Get(L, 4, out val30);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val31;
        objectTranslator.Get(L, 8, out val31);
        float num30 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 9);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        PathType v;
        objectTranslator.Get<PathType>(L, 11, out v);
        Vector3 to = val29;
        double time = (double) num29;
        int num31 = (int) val30;
        float[] t_Bezier_contralRadius = numArray;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val31;
        double delayTime = (double) num30;
        int num32 = flag ? 1 : 0;
        int bezierMoveType = (int) v;
        AnimData o = AnimSystem.BezierMove(animObject, to, (float) time, (RepeatType) num31, t_Bezier_contralRadius, callBack, parameter, (InterpType) interp, (float) delayTime, num32 != 0, (PathType) bezierMoveType);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<RepeatType>(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 9) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 10))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val32;
        objectTranslator.Get(L, 2, out val32);
        float num33 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        RepeatType val33;
        objectTranslator.Get(L, 4, out val33);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val34;
        objectTranslator.Get(L, 8, out val34);
        float num34 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 9);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 10);
        Vector3 to = val32;
        double time = (double) num33;
        int num35 = (int) val33;
        float[] t_Bezier_contralRadius = numArray;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val34;
        double delayTime = (double) num34;
        int num36 = flag ? 1 : 0;
        AnimData o = AnimSystem.BezierMove(animObject, to, (float) time, (RepeatType) num35, t_Bezier_contralRadius, callBack, parameter, (InterpType) interp, (float) delayTime, num36 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<RepeatType>(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val35;
        objectTranslator.Get(L, 2, out val35);
        float num37 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        RepeatType val36;
        objectTranslator.Get(L, 4, out val36);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val37;
        objectTranslator.Get(L, 8, out val37);
        float num38 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 9);
        Vector3 to = val35;
        double time = (double) num37;
        int num39 = (int) val36;
        float[] t_Bezier_contralRadius = numArray;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val37;
        double delayTime = (double) num38;
        AnimData o = AnimSystem.BezierMove(animObject, to, (float) time, (RepeatType) num39, t_Bezier_contralRadius, callBack, parameter, (InterpType) interp, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<RepeatType>(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7) && objectTranslator.Assignable<InterpType>(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val38;
        objectTranslator.Get(L, 2, out val38);
        float num40 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        RepeatType val39;
        objectTranslator.Get(L, 4, out val39);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        InterpType val40;
        objectTranslator.Get(L, 8, out val40);
        Vector3 to = val38;
        double time = (double) num40;
        int num41 = (int) val39;
        float[] t_Bezier_contralRadius = numArray;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int interp = (int) val40;
        AnimData o = AnimSystem.BezierMove(animObject, to, (float) time, (RepeatType) num41, t_Bezier_contralRadius, callBack, parameter, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<RepeatType>(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6) && objectTranslator.Assignable<object[]>(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val41;
        objectTranslator.Get(L, 2, out val41);
        float num42 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        RepeatType val42;
        objectTranslator.Get(L, 4, out val42);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 7, typeof (object[]));
        Vector3 to = val41;
        double time = (double) num42;
        int num43 = (int) val42;
        float[] t_Bezier_contralRadius = numArray;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.BezierMove(animObject, to, (float) time, (RepeatType) num43, t_Bezier_contralRadius, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<RepeatType>(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && objectTranslator.Assignable<AnimCallBack>(L, 6))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val43;
        objectTranslator.Get(L, 2, out val43);
        float num44 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        RepeatType val44;
        objectTranslator.Get(L, 4, out val44);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 6);
        Vector3 to = val43;
        double time = (double) num44;
        int num45 = (int) val44;
        float[] t_Bezier_contralRadius = numArray;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.BezierMove(animObject, to, (float) time, (RepeatType) num45, t_Bezier_contralRadius, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<RepeatType>(L, 4) && objectTranslator.Assignable<float[]>(L, 5))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3 val45;
        objectTranslator.Get(L, 2, out val45);
        float num46 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        RepeatType val46;
        objectTranslator.Get(L, 4, out val46);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        Vector3 to = val45;
        double time = (double) num46;
        int num47 = (int) val46;
        float[] t_Bezier_contralRadius = numArray;
        AnimData o = AnimSystem.BezierMove(animObject, to, (float) time, (RepeatType) num47, t_Bezier_contralRadius);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 13 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3[]>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<RepeatType>(L, 9) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<InterpType>(L, 11) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 12) && objectTranslator.Assignable<PathType>(L, 13))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v1;
        objectTranslator.Get<Vector3?>(L, 2, out v1);
        Vector3 val47;
        objectTranslator.Get(L, 3, out val47);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 4, typeof (Vector3[]));
        float num48 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num49 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        RepeatType val48;
        objectTranslator.Get(L, 9, out val48);
        int num50 = XLua.LuaDLL.Lua.xlua_tointeger(L, 10);
        InterpType val49;
        objectTranslator.Get(L, 11, out val49);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 12);
        PathType v2;
        objectTranslator.Get<PathType>(L, 13, out v2);
        Vector3? from = v1;
        Vector3 to = val47;
        Vector3[] bezier_contral = vector3Array;
        double time = (double) num48;
        double delayTime = (double) num49;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int num51 = (int) val48;
        int repeatCount = num50;
        int interp = (int) val49;
        int num52 = flag ? 1 : 0;
        int bezierMoveType = (int) v2;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, bezier_contral, (float) time, (float) delayTime, callBack, parameter, (RepeatType) num51, repeatCount, (InterpType) interp, num52 != 0, (PathType) bezierMoveType);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 12 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3[]>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<RepeatType>(L, 9) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<InterpType>(L, 11) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 12))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val50;
        objectTranslator.Get(L, 3, out val50);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 4, typeof (Vector3[]));
        float num53 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num54 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        RepeatType val51;
        objectTranslator.Get(L, 9, out val51);
        int num55 = XLua.LuaDLL.Lua.xlua_tointeger(L, 10);
        InterpType val52;
        objectTranslator.Get(L, 11, out val52);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 12);
        Vector3? from = v;
        Vector3 to = val50;
        Vector3[] bezier_contral = vector3Array;
        double time = (double) num53;
        double delayTime = (double) num54;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int num56 = (int) val51;
        int repeatCount = num55;
        int interp = (int) val52;
        int num57 = flag ? 1 : 0;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, bezier_contral, (float) time, (float) delayTime, callBack, parameter, (RepeatType) num56, repeatCount, (InterpType) interp, num57 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 11 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3[]>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<RepeatType>(L, 9) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<InterpType>(L, 11))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val53;
        objectTranslator.Get(L, 3, out val53);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 4, typeof (Vector3[]));
        float num58 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num59 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        RepeatType val54;
        objectTranslator.Get(L, 9, out val54);
        int num60 = XLua.LuaDLL.Lua.xlua_tointeger(L, 10);
        InterpType val55;
        objectTranslator.Get(L, 11, out val55);
        Vector3? from = v;
        Vector3 to = val53;
        Vector3[] bezier_contral = vector3Array;
        double time = (double) num58;
        double delayTime = (double) num59;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int num61 = (int) val54;
        int repeatCount = num60;
        int interp = (int) val55;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, bezier_contral, (float) time, (float) delayTime, callBack, parameter, (RepeatType) num61, repeatCount, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3[]>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<RepeatType>(L, 9) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 10))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val56;
        objectTranslator.Get(L, 3, out val56);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 4, typeof (Vector3[]));
        float num62 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num63 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        RepeatType val57;
        objectTranslator.Get(L, 9, out val57);
        int num64 = XLua.LuaDLL.Lua.xlua_tointeger(L, 10);
        Vector3? from = v;
        Vector3 to = val56;
        Vector3[] bezier_contral = vector3Array;
        double time = (double) num62;
        double delayTime = (double) num63;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int num65 = (int) val57;
        int repeatCount = num64;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, bezier_contral, (float) time, (float) delayTime, callBack, parameter, (RepeatType) num65, repeatCount);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3[]>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && objectTranslator.Assignable<RepeatType>(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val58;
        objectTranslator.Get(L, 3, out val58);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 4, typeof (Vector3[]));
        float num66 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num67 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        RepeatType val59;
        objectTranslator.Get(L, 9, out val59);
        Vector3? from = v;
        Vector3 to = val58;
        Vector3[] bezier_contral = vector3Array;
        double time = (double) num66;
        double delayTime = (double) num67;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int num68 = (int) val59;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, bezier_contral, (float) time, (float) delayTime, callBack, parameter, (RepeatType) num68);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3[]>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 4, typeof (Vector3[]));
        float num69 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num70 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        Vector3? from = v;
        Vector3 to = val;
        Vector3[] bezier_contral = vector3Array;
        double time = (double) num69;
        double delayTime = (double) num70;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, bezier_contral, (float) time, (float) delayTime, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3[]>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 4, typeof (Vector3[]));
        float num71 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num72 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        Vector3? from = v;
        Vector3 to = val;
        Vector3[] bezier_contral = vector3Array;
        double time = (double) num71;
        double delayTime = (double) num72;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, bezier_contral, (float) time, (float) delayTime, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3[]>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 4, typeof (Vector3[]));
        float num73 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num74 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        Vector3? from = v;
        Vector3 to = val;
        Vector3[] bezier_contral = vector3Array;
        double time = (double) num73;
        double delayTime = (double) num74;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, bezier_contral, (float) time, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3[]>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 4, typeof (Vector3[]));
        float num75 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Vector3? from = v;
        Vector3 to = val;
        Vector3[] bezier_contral = vector3Array;
        double time = (double) num75;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, bezier_contral, (float) time);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3[]>(L, 4))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        Vector3[] vector3Array = (Vector3[]) objectTranslator.GetObject(L, 4, typeof (Vector3[]));
        Vector3? from = v;
        Vector3 to = val;
        Vector3[] bezier_contral = vector3Array;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, bezier_contral);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 13 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && objectTranslator.Assignable<RepeatType>(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 9) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<InterpType>(L, 11) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 12) && objectTranslator.Assignable<PathType>(L, 13))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v3;
        objectTranslator.Get<Vector3?>(L, 2, out v3);
        Vector3 val60;
        objectTranslator.Get(L, 3, out val60);
        float num76 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        RepeatType val61;
        objectTranslator.Get(L, 6, out val61);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        int num77 = XLua.LuaDLL.Lua.xlua_tointeger(L, 9);
        float num78 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 10);
        InterpType val62;
        objectTranslator.Get(L, 11, out val62);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 12);
        PathType v4;
        objectTranslator.Get<PathType>(L, 13, out v4);
        Vector3? from = v3;
        Vector3 to = val60;
        double time = (double) num76;
        float[] t_Bezier_contralRadius = numArray;
        int num79 = (int) val61;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int repeatCount = num77;
        double delayTime = (double) num78;
        int interp = (int) val62;
        int num80 = flag ? 1 : 0;
        int bezierMoveType = (int) v4;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, (float) time, t_Bezier_contralRadius, (RepeatType) num79, callBack, parameter, repeatCount, (float) delayTime, (InterpType) interp, num80 != 0, (PathType) bezierMoveType);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 12 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && objectTranslator.Assignable<RepeatType>(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 9) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<InterpType>(L, 11) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 12))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val63;
        objectTranslator.Get(L, 3, out val63);
        float num81 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        RepeatType val64;
        objectTranslator.Get(L, 6, out val64);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        int num82 = XLua.LuaDLL.Lua.xlua_tointeger(L, 9);
        float num83 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 10);
        InterpType val65;
        objectTranslator.Get(L, 11, out val65);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 12);
        Vector3? from = v;
        Vector3 to = val63;
        double time = (double) num81;
        float[] t_Bezier_contralRadius = numArray;
        int num84 = (int) val64;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int repeatCount = num82;
        double delayTime = (double) num83;
        int interp = (int) val65;
        int num85 = flag ? 1 : 0;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, (float) time, t_Bezier_contralRadius, (RepeatType) num84, callBack, parameter, repeatCount, (float) delayTime, (InterpType) interp, num85 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 11 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && objectTranslator.Assignable<RepeatType>(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 9) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<InterpType>(L, 11))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val66;
        objectTranslator.Get(L, 3, out val66);
        float num86 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        RepeatType val67;
        objectTranslator.Get(L, 6, out val67);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        int num87 = XLua.LuaDLL.Lua.xlua_tointeger(L, 9);
        float num88 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 10);
        InterpType val68;
        objectTranslator.Get(L, 11, out val68);
        Vector3? from = v;
        Vector3 to = val66;
        double time = (double) num86;
        float[] t_Bezier_contralRadius = numArray;
        int num89 = (int) val67;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int repeatCount = num87;
        double delayTime = (double) num88;
        int interp = (int) val68;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, (float) time, t_Bezier_contralRadius, (RepeatType) num89, callBack, parameter, repeatCount, (float) delayTime, (InterpType) interp);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 10 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && objectTranslator.Assignable<RepeatType>(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 9) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 10))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val69;
        objectTranslator.Get(L, 3, out val69);
        float num90 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        RepeatType val70;
        objectTranslator.Get(L, 6, out val70);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        int num91 = XLua.LuaDLL.Lua.xlua_tointeger(L, 9);
        float num92 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 10);
        Vector3? from = v;
        Vector3 to = val69;
        double time = (double) num90;
        float[] t_Bezier_contralRadius = numArray;
        int num93 = (int) val70;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int repeatCount = num91;
        double delayTime = (double) num92;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, (float) time, t_Bezier_contralRadius, (RepeatType) num93, callBack, parameter, repeatCount, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && objectTranslator.Assignable<RepeatType>(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val71;
        objectTranslator.Get(L, 3, out val71);
        float num94 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        RepeatType val72;
        objectTranslator.Get(L, 6, out val72);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        int num95 = XLua.LuaDLL.Lua.xlua_tointeger(L, 9);
        Vector3? from = v;
        Vector3 to = val71;
        double time = (double) num94;
        float[] t_Bezier_contralRadius = numArray;
        int num96 = (int) val72;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        int repeatCount = num95;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, (float) time, t_Bezier_contralRadius, (RepeatType) num96, callBack, parameter, repeatCount);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && objectTranslator.Assignable<RepeatType>(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7) && objectTranslator.Assignable<object[]>(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val73;
        objectTranslator.Get(L, 3, out val73);
        float num97 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        RepeatType val74;
        objectTranslator.Get(L, 6, out val74);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 8, typeof (object[]));
        Vector3? from = v;
        Vector3 to = val73;
        double time = (double) num97;
        float[] t_Bezier_contralRadius = numArray;
        int num98 = (int) val74;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, (float) time, t_Bezier_contralRadius, (RepeatType) num98, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<Vector3?>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<float[]>(L, 5) && objectTranslator.Assignable<RepeatType>(L, 6) && objectTranslator.Assignable<AnimCallBack>(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 2, out v);
        Vector3 val75;
        objectTranslator.Get(L, 3, out val75);
        float num99 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
        RepeatType val76;
        objectTranslator.Get(L, 6, out val76);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 7);
        Vector3? from = v;
        Vector3 to = val75;
        double time = (double) num99;
        float[] t_Bezier_contralRadius = numArray;
        int num100 = (int) val76;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.BezierMove(animObject, from, to, (float) time, t_Bezier_contralRadius, (RepeatType) num100, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6)
      {
        if (objectTranslator.Assignable<GameObject>(L, 1))
        {
          if (objectTranslator.Assignable<Vector3?>(L, 2))
          {
            if (objectTranslator.Assignable<Vector3>(L, 3))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                if (objectTranslator.Assignable<float[]>(L, 5))
                {
                  if (objectTranslator.Assignable<RepeatType>(L, 6))
                  {
                    GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
                    Vector3? v;
                    objectTranslator.Get<Vector3?>(L, 2, out v);
                    Vector3 val77;
                    objectTranslator.Get(L, 3, out val77);
                    float num101 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                    float[] numArray = (float[]) objectTranslator.GetObject(L, 5, typeof (float[]));
                    RepeatType val78;
                    objectTranslator.Get(L, 6, out val78);
                    Vector3? from = v;
                    Vector3 to = val77;
                    double time = (double) num101;
                    float[] t_Bezier_contralRadius = numArray;
                    int num102 = (int) val78;
                    AnimData o = AnimSystem.BezierMove(animObject, from, to, (float) time, t_Bezier_contralRadius, (RepeatType) num102);
                    objectTranslator.Push(L, (object) o);
                    return 1;
                  }
                }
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.BezierMove!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Blink_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 9 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<RepeatType>(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7) && objectTranslator.Assignable<AnimCallBack>(L, 8) && objectTranslator.Assignable<object[]>(L, 9))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
        RepeatType val;
        objectTranslator.Get(L, 6, out val);
        int num5 = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 8);
        object[] objArray = (object[]) objectTranslator.GetObject(L, 9, typeof (object[]));
        double space = (double) num2;
        double time = (double) num3;
        double delayTime = (double) num4;
        int num6 = flag ? 1 : 0;
        int num7 = (int) val;
        int repeatCount = num5;
        AnimCallBack callBack = animCallBack;
        object[] parameter = objArray;
        AnimData o = AnimSystem.Blink(animObject, (float) space, (float) time, (float) delayTime, num6 != 0, (RepeatType) num7, repeatCount, callBack, parameter);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<RepeatType>(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7) && objectTranslator.Assignable<AnimCallBack>(L, 8))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num10 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
        RepeatType val;
        objectTranslator.Get(L, 6, out val);
        int num11 = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
        AnimCallBack animCallBack = objectTranslator.GetDelegate<AnimCallBack>(L, 8);
        double space = (double) num8;
        double time = (double) num9;
        double delayTime = (double) num10;
        int num12 = flag ? 1 : 0;
        int num13 = (int) val;
        int repeatCount = num11;
        AnimCallBack callBack = animCallBack;
        AnimData o = AnimSystem.Blink(animObject, (float) space, (float) time, (float) delayTime, num12 != 0, (RepeatType) num13, repeatCount, callBack);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<RepeatType>(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num15 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num16 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
        RepeatType val;
        objectTranslator.Get(L, 6, out val);
        int num17 = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
        double space = (double) num14;
        double time = (double) num15;
        double delayTime = (double) num16;
        int num18 = flag ? 1 : 0;
        int num19 = (int) val;
        int repeatCount = num17;
        AnimData o = AnimSystem.Blink(animObject, (float) space, (float) time, (float) delayTime, num18 != 0, (RepeatType) num19, repeatCount);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<RepeatType>(L, 6))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num21 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num22 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
        RepeatType val;
        objectTranslator.Get(L, 6, out val);
        double space = (double) num20;
        double time = (double) num21;
        double delayTime = (double) num22;
        int num23 = flag ? 1 : 0;
        int num24 = (int) val;
        AnimData o = AnimSystem.Blink(animObject, (float) space, (float) time, (float) delayTime, num23 != 0, (RepeatType) num24);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float num25 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num26 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num27 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
        double space = (double) num25;
        double time = (double) num26;
        double delayTime = (double) num27;
        int num28 = flag ? 1 : 0;
        AnimData o = AnimSystem.Blink(animObject, (float) space, (float) time, (float) delayTime, num28 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float num29 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num30 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num31 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        double space = (double) num29;
        double time = (double) num30;
        double delayTime = (double) num31;
        AnimData o = AnimSystem.Blink(animObject, (float) space, (float) time, (float) delayTime);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        GameObject animObject = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        float num32 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num33 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        double space = (double) num32;
        double time = (double) num33;
        AnimData o = AnimSystem.Blink(animObject, (float) space, (float) time);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 2)
      {
        if (objectTranslator.Assignable<GameObject>(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            AnimData o = AnimSystem.Blink((GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject)), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
            objectTranslator.Push(L, (object) o);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.Blink!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ValueTo_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimData o = AnimSystem.ValueTo((AnimSystem.AnimParamHash) objectTranslator.GetObject(L, 1, typeof (AnimSystem.AnimParamHash)));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StopAnim_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        AnimSystem.StopAnim((GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject)), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
        return 0;
      }
      if (num == 1 && objectTranslator.Assignable<GameObject>(L, 1))
      {
        AnimSystem.StopAnim((GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject)));
        return 0;
      }
      if (num == 2 && objectTranslator.Assignable<AnimData>(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        AnimSystem.StopAnim((AnimData) objectTranslator.GetObject(L, 1, typeof (AnimData)), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
        return 0;
      }
      if (num == 1)
      {
        if (objectTranslator.Assignable<AnimData>(L, 1))
        {
          AnimSystem.StopAnim((AnimData) objectTranslator.GetObject(L, 1, typeof (AnimData)));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.StopAnim!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FinishAnim_xlua_st_(IntPtr L)
  {
    try
    {
      AnimSystem.FinishAnim((AnimData) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (AnimData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearAllAnim_xlua_st_(IntPtr L)
  {
    try
    {
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        AnimSystem.ClearAllAnim(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        return 0;
      }
      if (num == 0)
      {
        AnimSystem.ClearAllAnim();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to AnimSystem.ClearAllAnim!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Update(IntPtr L)
  {
    try
    {
      ((AnimSystem) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_animList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimSystem csObj = (AnimSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.animList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_removeList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimSystem csObj = (AnimSystem) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.removeList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_animList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimSystem) objectTranslator.FastGetCSObj(L, 1)).animList = (List<AnimData>) objectTranslator.GetObject(L, 2, typeof (List<AnimData>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_removeList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((AnimSystem) objectTranslator.FastGetCSObj(L, 1)).removeList = (List<AnimData>) objectTranslator.GetObject(L, 2, typeof (List<AnimData>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
