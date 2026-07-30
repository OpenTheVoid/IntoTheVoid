// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningDOVirtualWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningDOVirtualWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (DOVirtual);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(DGTweeningDOVirtualWrap.__CreateInstance), 4, 0, 0);
    XLua.Utils.RegisterFunc(L, -4, "Float", new lua_CSFunction(DGTweeningDOVirtualWrap._m_Float_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "EasedValue", new lua_CSFunction(DGTweeningDOVirtualWrap._m_EasedValue_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "DelayedCall", new lua_CSFunction(DGTweeningDOVirtualWrap._m_DelayedCall_xlua_st_));
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "DG.Tweening.DOVirtual does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Float_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tweener o = DOVirtual.Float((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3), objectTranslator.GetDelegate<TweenCallback<float>>(L, 4));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EasedValue_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<Ease>(L, 4))
      {
        double from = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Ease val;
        objectTranslator.Get(L, 4, out val);
        double to = (double) num2;
        double lifetimePercentage = (double) num3;
        int easeType = (int) val;
        float stackPos = DOVirtual.EasedValue((float) from, (float) to, (float) lifetimePercentage, (Ease) easeType);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num1 == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<AnimationCurve>(L, 4))
      {
        double from = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        AnimationCurve animationCurve = (AnimationCurve) objectTranslator.GetObject(L, 4, typeof (AnimationCurve));
        double to = (double) num4;
        double lifetimePercentage = (double) num5;
        AnimationCurve easeCurve = animationCurve;
        float stackPos = DOVirtual.EasedValue((float) from, (float) to, (float) lifetimePercentage, easeCurve);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num1 == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<Ease>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        double from = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        float num6 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Ease val;
        objectTranslator.Get(L, 4, out val);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        double to = (double) num6;
        double lifetimePercentage = (double) num7;
        int easeType = (int) val;
        double overshoot = (double) num8;
        float stackPos = DOVirtual.EasedValue((float) from, (float) to, (float) lifetimePercentage, (Ease) easeType, (float) overshoot);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num1 == 6)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              if (objectTranslator.Assignable<Ease>(L, 4))
              {
                if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
                {
                  if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
                  {
                    double from = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
                    float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
                    float num10 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                    Ease val;
                    objectTranslator.Get(L, 4, out val);
                    float num11 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                    float num12 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
                    double to = (double) num9;
                    double lifetimePercentage = (double) num10;
                    int easeType = (int) val;
                    double amplitude = (double) num11;
                    double period = (double) num12;
                    float stackPos = DOVirtual.EasedValue((float) from, (float) to, (float) lifetimePercentage, (Ease) easeType, (float) amplitude, (float) period);
                    XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOVirtual.EasedValue!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DelayedCall_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<TweenCallback>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        double delay = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
        TweenCallback tweenCallback = objectTranslator.GetDelegate<TweenCallback>(L, 2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        TweenCallback callback = tweenCallback;
        int num2 = flag ? 1 : 0;
        Tween o = DOVirtual.DelayedCall((float) delay, callback, num2 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (objectTranslator.Assignable<TweenCallback>(L, 2))
          {
            Tween o = DOVirtual.DelayedCall((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOVirtual.DelayedCall!");
  }
}
