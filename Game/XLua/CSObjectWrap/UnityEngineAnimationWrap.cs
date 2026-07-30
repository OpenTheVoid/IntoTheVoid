// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineAnimationWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineAnimationWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Animation);
    Utils.BeginObjectRegister(type, L, translator, 0, 16 /*0x10*/, 7, 6);
    Utils.RegisterFunc(L, -3, "Stop", new lua_CSFunction(UnityEngineAnimationWrap._m_Stop));
    Utils.RegisterFunc(L, -3, "Rewind", new lua_CSFunction(UnityEngineAnimationWrap._m_Rewind));
    Utils.RegisterFunc(L, -3, "Sample", new lua_CSFunction(UnityEngineAnimationWrap._m_Sample));
    Utils.RegisterFunc(L, -3, "IsPlaying", new lua_CSFunction(UnityEngineAnimationWrap._m_IsPlaying));
    Utils.RegisterFunc(L, -3, "get_Item", new lua_CSFunction(UnityEngineAnimationWrap._m_get_Item));
    Utils.RegisterFunc(L, -3, "Play", new lua_CSFunction(UnityEngineAnimationWrap._m_Play));
    Utils.RegisterFunc(L, -3, "CrossFade", new lua_CSFunction(UnityEngineAnimationWrap._m_CrossFade));
    Utils.RegisterFunc(L, -3, "Blend", new lua_CSFunction(UnityEngineAnimationWrap._m_Blend));
    Utils.RegisterFunc(L, -3, "CrossFadeQueued", new lua_CSFunction(UnityEngineAnimationWrap._m_CrossFadeQueued));
    Utils.RegisterFunc(L, -3, "PlayQueued", new lua_CSFunction(UnityEngineAnimationWrap._m_PlayQueued));
    Utils.RegisterFunc(L, -3, "AddClip", new lua_CSFunction(UnityEngineAnimationWrap._m_AddClip));
    Utils.RegisterFunc(L, -3, "RemoveClip", new lua_CSFunction(UnityEngineAnimationWrap._m_RemoveClip));
    Utils.RegisterFunc(L, -3, "GetClipCount", new lua_CSFunction(UnityEngineAnimationWrap._m_GetClipCount));
    Utils.RegisterFunc(L, -3, "SyncLayer", new lua_CSFunction(UnityEngineAnimationWrap._m_SyncLayer));
    Utils.RegisterFunc(L, -3, "GetEnumerator", new lua_CSFunction(UnityEngineAnimationWrap._m_GetEnumerator));
    Utils.RegisterFunc(L, -3, "GetClip", new lua_CSFunction(UnityEngineAnimationWrap._m_GetClip));
    Utils.RegisterFunc(L, -2, "clip", new lua_CSFunction(UnityEngineAnimationWrap._g_get_clip));
    Utils.RegisterFunc(L, -2, "playAutomatically", new lua_CSFunction(UnityEngineAnimationWrap._g_get_playAutomatically));
    Utils.RegisterFunc(L, -2, "wrapMode", new lua_CSFunction(UnityEngineAnimationWrap._g_get_wrapMode));
    Utils.RegisterFunc(L, -2, "isPlaying", new lua_CSFunction(UnityEngineAnimationWrap._g_get_isPlaying));
    Utils.RegisterFunc(L, -2, "animatePhysics", new lua_CSFunction(UnityEngineAnimationWrap._g_get_animatePhysics));
    Utils.RegisterFunc(L, -2, "cullingType", new lua_CSFunction(UnityEngineAnimationWrap._g_get_cullingType));
    Utils.RegisterFunc(L, -2, "localBounds", new lua_CSFunction(UnityEngineAnimationWrap._g_get_localBounds));
    Utils.RegisterFunc(L, -1, "clip", new lua_CSFunction(UnityEngineAnimationWrap._s_set_clip));
    Utils.RegisterFunc(L, -1, "playAutomatically", new lua_CSFunction(UnityEngineAnimationWrap._s_set_playAutomatically));
    Utils.RegisterFunc(L, -1, "wrapMode", new lua_CSFunction(UnityEngineAnimationWrap._s_set_wrapMode));
    Utils.RegisterFunc(L, -1, "animatePhysics", new lua_CSFunction(UnityEngineAnimationWrap._s_set_animatePhysics));
    Utils.RegisterFunc(L, -1, "cullingType", new lua_CSFunction(UnityEngineAnimationWrap._s_set_cullingType));
    Utils.RegisterFunc(L, -1, "localBounds", new lua_CSFunction(UnityEngineAnimationWrap._s_set_localBounds));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineAnimationWrap.__CreateInstance), 1, 0, 0);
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
        Animation o = new Animation();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animation constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Stop(IntPtr L)
  {
    try
    {
      Animation csObj = (Animation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          csObj.Stop();
          return 0;
        case 2:
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
              break;
          }
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          csObj.Stop(name);
          return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animation.Stop!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Rewind(IntPtr L)
  {
    try
    {
      Animation csObj = (Animation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          csObj.Rewind();
          return 0;
        case 2:
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
              break;
          }
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          csObj.Rewind(name);
          return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animation.Rewind!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Sample(IntPtr L)
  {
    try
    {
      ((Animation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Sample();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsPlaying(IntPtr L)
  {
    try
    {
      bool stackPos = ((Animation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsPlaying(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_get_Item(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animation csObj = (Animation) objectTranslator.FastGetCSObj(L, 1);
      string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      objectTranslator.Push(L, (object) csObj[name]);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Play(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animation csObj = (Animation) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1)
      {
        bool stackPos = csObj.Play();
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<PlayMode>(L, 2))
      {
        PlayMode v;
        objectTranslator.Get<PlayMode>(L, 2, out v);
        bool stackPos = csObj.Play(v);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string animation = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool stackPos = csObj.Play(animation);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (objectTranslator.Assignable<PlayMode>(L, 3))
        {
          string animation = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          PlayMode v;
          objectTranslator.Get<PlayMode>(L, 3, out v);
          bool stackPos = csObj.Play(animation, v);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animation.Play!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CrossFade(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animation csObj = (Animation) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string animation = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.CrossFade(animation);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string animation = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float fadeLength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        csObj.CrossFade(animation, fadeLength);
        return 0;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_11;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          if (objectTranslator.Assignable<PlayMode>(L, 4))
          {
            string animation = XLua.LuaDLL.Lua.lua_tostring(L, 2);
            float fadeLength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            PlayMode v;
            objectTranslator.Get<PlayMode>(L, 4, out v);
            csObj.CrossFade(animation, fadeLength, v);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_11:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animation.CrossFade!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Blend(IntPtr L)
  {
    try
    {
      Animation csObj = (Animation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string animation = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.Blend(animation);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string animation = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float targetWeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        csObj.Blend(animation, targetWeight);
        return 0;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_11;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            string animation = XLua.LuaDLL.Lua.lua_tostring(L, 2);
            float targetWeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            float fadeLength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
            csObj.Blend(animation, targetWeight, fadeLength);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_11:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animation.Blend!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CrossFadeQueued(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animation csObj = (Animation) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string animation = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        AnimationState o = csObj.CrossFadeQueued(animation);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string animation = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float fadeLength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        AnimationState o = csObj.CrossFadeQueued(animation, fadeLength);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<QueueMode>(L, 4))
      {
        string animation = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float fadeLength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        QueueMode v;
        objectTranslator.Get<QueueMode>(L, 4, out v);
        AnimationState o = csObj.CrossFadeQueued(animation, fadeLength, v);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_14;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          if (objectTranslator.Assignable<QueueMode>(L, 4))
          {
            if (objectTranslator.Assignable<PlayMode>(L, 5))
            {
              string animation = XLua.LuaDLL.Lua.lua_tostring(L, 2);
              float fadeLength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
              QueueMode v1;
              objectTranslator.Get<QueueMode>(L, 4, out v1);
              PlayMode v2;
              objectTranslator.Get<PlayMode>(L, 5, out v2);
              AnimationState o = csObj.CrossFadeQueued(animation, fadeLength, v1, v2);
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
label_14:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animation.CrossFadeQueued!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayQueued(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animation csObj = (Animation) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string animation = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        AnimationState o = csObj.PlayQueued(animation);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<QueueMode>(L, 3))
      {
        string animation = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        QueueMode v;
        objectTranslator.Get<QueueMode>(L, 3, out v);
        AnimationState o = csObj.PlayQueued(animation, v);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_11;
        }
        if (objectTranslator.Assignable<QueueMode>(L, 3))
        {
          if (objectTranslator.Assignable<PlayMode>(L, 4))
          {
            string animation = XLua.LuaDLL.Lua.lua_tostring(L, 2);
            QueueMode v1;
            objectTranslator.Get<QueueMode>(L, 3, out v1);
            PlayMode v2;
            objectTranslator.Get<PlayMode>(L, 4, out v2);
            AnimationState o = csObj.PlayQueued(animation, v1, v2);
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
label_11:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animation.PlayQueued!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddClip(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animation csObj = (Animation) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<AnimationClip>(L, 2) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
      {
        AnimationClip clip = (AnimationClip) objectTranslator.GetObject(L, 2, typeof (AnimationClip));
        string newName = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        csObj.AddClip(clip, newName);
        return 0;
      }
      if (num == 5 && objectTranslator.Assignable<AnimationClip>(L, 2) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        AnimationClip clip = (AnimationClip) objectTranslator.GetObject(L, 2, typeof (AnimationClip));
        string newName = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        int firstFrame = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int lastFrame = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        csObj.AddClip(clip, newName, firstFrame, lastFrame);
        return 0;
      }
      if (num == 6)
      {
        if (objectTranslator.Assignable<AnimationClip>(L, 2))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
              goto label_13;
          }
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
            {
              if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
              {
                AnimationClip clip = (AnimationClip) objectTranslator.GetObject(L, 2, typeof (AnimationClip));
                string newName = XLua.LuaDLL.Lua.lua_tostring(L, 3);
                int firstFrame = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                int lastFrame = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
                bool addLoopFrame = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
                csObj.AddClip(clip, newName, firstFrame, lastFrame, addLoopFrame);
                return 0;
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
label_13:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animation.AddClip!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveClip(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animation csObj = (Animation) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<AnimationClip>(L, 2))
      {
        AnimationClip clip = (AnimationClip) objectTranslator.GetObject(L, 2, typeof (AnimationClip));
        csObj.RemoveClip(clip);
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string clipName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.RemoveClip(clipName);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Animation.RemoveClip!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetClipCount(IntPtr L)
  {
    try
    {
      int clipCount = ((Animation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetClipCount();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, clipCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SyncLayer(IntPtr L)
  {
    try
    {
      ((Animation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SyncLayer(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetEnumerator(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IEnumerator enumerator = ((Animation) objectTranslator.FastGetCSObj(L, 1)).GetEnumerator();
      objectTranslator.PushAny(L, (object) enumerator);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetClip(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AnimationClip clip = ((Animation) objectTranslator.FastGetCSObj(L, 1)).GetClip(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) clip);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_clip(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animation csObj = (Animation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.clip);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_playAutomatically(IntPtr L)
  {
    try
    {
      Animation csObj = (Animation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.playAutomatically);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_wrapMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animation csObj = (Animation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.wrapMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isPlaying(IntPtr L)
  {
    try
    {
      Animation csObj = (Animation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isPlaying);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_animatePhysics(IntPtr L)
  {
    try
    {
      Animation csObj = (Animation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.animatePhysics);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_cullingType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animation csObj = (Animation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.cullingType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_localBounds(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animation csObj = (Animation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineBounds(L, csObj.localBounds);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_clip(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Animation) objectTranslator.FastGetCSObj(L, 1)).clip = (AnimationClip) objectTranslator.GetObject(L, 2, typeof (AnimationClip));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_playAutomatically(IntPtr L)
  {
    try
    {
      ((Animation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).playAutomatically = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_wrapMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animation csObj = (Animation) objectTranslator.FastGetCSObj(L, 1);
      WrapMode v;
      objectTranslator.Get<WrapMode>(L, 2, out v);
      csObj.wrapMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_animatePhysics(IntPtr L)
  {
    try
    {
      ((Animation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).animatePhysics = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_cullingType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animation csObj = (Animation) objectTranslator.FastGetCSObj(L, 1);
      AnimationCullingType v;
      objectTranslator.Get<AnimationCullingType>(L, 2, out v);
      csObj.cullingType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_localBounds(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Animation csObj = (Animation) objectTranslator.FastGetCSObj(L, 1);
      Bounds val;
      objectTranslator.Get(L, 2, out val);
      csObj.localBounds = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
