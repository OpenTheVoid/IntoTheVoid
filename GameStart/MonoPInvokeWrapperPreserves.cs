// Decompiled with JetBrains decompiler
// Type: MonoPInvokeWrapperPreserves
// Assembly: GameStart, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 203043D4-A907-4C6D-BD0E-8587AF193B2B
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\Solution\_AotAssemblies\GameStart.dll

using HybridCLR;
using System;
using XLuaBase;

#nullable disable
public class MonoPInvokeWrapperPreserves
{
  [AOT.MonoPInvokeCallback(typeof (lua_CSFunction))]
  [ReversePInvokeWrapperGeneration(5000)]
  public static int LuaCallback(IntPtr luaState) => 0;

  [ReversePInvokeWrapperGeneration(100)]
  [AOT.MonoPInvokeCallback(typeof (Func<int, int, int>))]
  public static int Sum(int a, int b) => a + b;

  [ReversePInvokeWrapperGeneration(100)]
  [AOT.MonoPInvokeCallback(typeof (Func<int, int>))]
  public static int Inc(int a) => a + 1;
}
