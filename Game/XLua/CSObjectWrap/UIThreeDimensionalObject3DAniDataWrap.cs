// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UIThreeDimensionalObject3DAniDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UI.ThreeDimensional;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UIThreeDimensionalObject3DAniDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Object3DAniData);
    Utils.BeginObjectRegister(type, L, translator, 1, 2, 5, 3);
    Utils.RegisterFunc(L, -4, "__eq", new lua_CSFunction(UIThreeDimensionalObject3DAniDataWrap.__EqMeta));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(UIThreeDimensionalObject3DAniDataWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(UIThreeDimensionalObject3DAniDataWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -2, "aniType", new lua_CSFunction(UIThreeDimensionalObject3DAniDataWrap._g_get_aniType));
    Utils.RegisterFunc(L, -2, "AnimationMode", new lua_CSFunction(UIThreeDimensionalObject3DAniDataWrap._g_get_AnimationMode));
    Utils.RegisterFunc(L, -2, "ParamterHashID", new lua_CSFunction(UIThreeDimensionalObject3DAniDataWrap._g_get_ParamterHashID));
    Utils.RegisterFunc(L, -2, "animResID", new lua_CSFunction(UIThreeDimensionalObject3DAniDataWrap._g_get_animResID));
    Utils.RegisterFunc(L, -2, "ClipName", new lua_CSFunction(UIThreeDimensionalObject3DAniDataWrap._g_get_ClipName));
    Utils.RegisterFunc(L, -1, "AnimationMode", new lua_CSFunction(UIThreeDimensionalObject3DAniDataWrap._s_set_AnimationMode));
    Utils.RegisterFunc(L, -1, "ParamterHashID", new lua_CSFunction(UIThreeDimensionalObject3DAniDataWrap._s_set_ParamterHashID));
    Utils.RegisterFunc(L, -1, "ClipName", new lua_CSFunction(UIThreeDimensionalObject3DAniDataWrap._s_set_ClipName));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UIThreeDimensionalObject3DAniDataWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<AnimatorControllerParameterType>(L, 4) && objectTranslator.Assignable<AnimationMode>(L, 5) && (XLua.LuaDLL.Lua.lua_isnil(L, 6) || XLua.LuaDLL.Lua.lua_type(L, 6) == LuaTypes.LUA_TSTRING))
      {
        int animID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int paramID = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        AnimatorControllerParameterType val1;
        objectTranslator.Get(L, 4, out val1);
        AnimationMode val2;
        objectTranslator.Get(L, 5, out val2);
        string clipName = XLua.LuaDLL.Lua.lua_tostring(L, 6);
        Object3DAniData o = new Object3DAniData(animID, paramID, val1, val2, clipName);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<AnimatorControllerParameterType>(L, 4))
      {
        int animID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int paramID = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        AnimatorControllerParameterType val;
        objectTranslator.Get(L, 4, out val);
        Object3DAniData o = new Object3DAniData(animID, paramID, val);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<AnimatorControllerParameterType>(L, 4) && objectTranslator.Assignable<AnimationMode>(L, 5))
      {
        int animID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int paramID = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        AnimatorControllerParameterType val3;
        objectTranslator.Get(L, 4, out val3);
        AnimationMode val4;
        objectTranslator.Get(L, 5, out val4);
        Object3DAniData o = new Object3DAniData(animID, paramID, val3, val4);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        objectTranslator.Push(L, (object) new Object3DAniData());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UI.ThreeDimensional.Object3DAniData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __EqMeta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<Object3DAniData>(L, 1))
      {
        if (objectTranslator.Assignable<Object3DAniData>(L, 2))
        {
          Object3DAniData v1;
          objectTranslator.Get<Object3DAniData>(L, 1, out v1);
          Object3DAniData v2;
          objectTranslator.Get<Object3DAniData>(L, 2, out v2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, v1 == v2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to right hand of == operator, need UI.ThreeDimensional.Object3DAniData!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Equals(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Object3DAniData v1;
      objectTranslator.Get<Object3DAniData>(L, 1, out v1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Object3DAniData>(L, 2))
      {
        Object3DAniData v2;
        objectTranslator.Get<Object3DAniData>(L, 2, out v2);
        bool stackPos = v1.Equals(v2);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        objectTranslator.Update(L, 1, (object) v1);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<object>(L, 2))
        {
          object obj = objectTranslator.GetObject(L, 2, typeof (object));
          bool stackPos = v1.Equals(obj);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          objectTranslator.Update(L, 1, (object) v1);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UI.ThreeDimensional.Object3DAniData.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Object3DAniData v;
      objectTranslator.Get<Object3DAniData>(L, 1, out v);
      int hashCode = v.GetHashCode();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hashCode);
      objectTranslator.Update(L, 1, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_aniType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Object3DAniData v;
      objectTranslator.Get<Object3DAniData>(L, 1, out v);
      objectTranslator.PushUnityEngineAnimatorControllerParameterType(L, v.aniType);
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
      Object3DAniData v;
      objectTranslator.Get<Object3DAniData>(L, 1, out v);
      objectTranslator.PushUIThreeDimensionalAnimationMode(L, v.AnimationMode);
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
      Object3DAniData v;
      ObjectTranslatorPool.Instance.Find(L).Get<Object3DAniData>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.ParamterHashID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_animResID(IntPtr L)
  {
    try
    {
      Object3DAniData v;
      ObjectTranslatorPool.Instance.Find(L).Get<Object3DAniData>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.animResID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ClipName(IntPtr L)
  {
    try
    {
      Object3DAniData v;
      ObjectTranslatorPool.Instance.Find(L).Get<Object3DAniData>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushstring(L, v.ClipName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AnimationMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Object3DAniData v;
      objectTranslator.Get<Object3DAniData>(L, 1, out v);
      AnimationMode val;
      objectTranslator.Get(L, 2, out val);
      v.AnimationMode = val;
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ParamterHashID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Object3DAniData v;
      objectTranslator.Get<Object3DAniData>(L, 1, out v);
      v.ParamterHashID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ClipName(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Object3DAniData v;
      objectTranslator.Get<Object3DAniData>(L, 1, out v);
      v.ClipName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
