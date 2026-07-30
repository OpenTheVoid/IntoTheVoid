// Decompiled with JetBrains decompiler
// Type: TPS.Lua.LuaEnvironment
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine;
using XLua;

#nullable disable
namespace TPS.Lua;

public static class LuaEnvironment
{
  private static float interval = 2f;
  private static WaitForSeconds wait;
  private static LuaEnv luaEnv;
  private static Coroutine result;

  public static float Interval
  {
    get => LuaEnvironment.interval;
    set
    {
      if ((double) LuaEnvironment.interval <= 0.0)
        return;
      LuaEnvironment.interval = value;
      LuaEnvironment.wait = new WaitForSeconds(LuaEnvironment.interval);
    }
  }

  public static LuaEnv LuaEnv
  {
    get
    {
      if (LuaEnvironment.luaEnv == null)
      {
        Debug.Log((object) "lua虚拟机启动");
        LuaEnvironment.luaEnv = new LuaEnv();
        if (LuaEnvironment.result != null)
          MonoSingleton<MonoEventManager>.Instance.StopCoroutine(LuaEnvironment.result);
        LuaEnvironment.wait = new WaitForSeconds(LuaEnvironment.interval);
        LuaEnvironment.result = MonoSingleton<MonoEventManager>.Instance.StartCoroutine(LuaEnvironment.DoTick());
      }
      return LuaEnvironment.luaEnv;
    }
  }

  public static void Dispose()
  {
    if (LuaEnvironment.result != null)
    {
      MonoSingleton<MonoEventManager>.Instance.StopCoroutine(LuaEnvironment.result);
      LuaEnvironment.result = (Coroutine) null;
    }
    if (LuaEnvironment.luaEnv != null)
    {
      LuaEnvironment.luaEnv.Dispose();
      LuaEnvironment.luaEnv = (LuaEnv) null;
    }
    LuaEnvironment.wait = (WaitForSeconds) null;
  }

  public static void BigTick()
  {
    for (int index = 0; index < 4000; ++index)
      LuaEnvironment.luaEnv.GC();
  }

  private static IEnumerator DoTick()
  {
    while (true)
    {
      yield return (object) LuaEnvironment.wait;
      try
      {
        LuaEnvironment.luaEnv.Tick();
      }
      catch (Exception ex)
      {
        LogManager.LuaLogError($"LuaEnv.Tick Error:{ex}");
      }
    }
  }
}
