// Decompiled with JetBrains decompiler
// Type: Tutorial.DerivedClass
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLua;

#nullable disable
namespace Tutorial;

[LuaCallCSharp(GenFlag.No)]
public class DerivedClass : BaseClass
{
  public Action<string> TestDelegate = (Action<string>) (param => Debug.Log((object) ("TestDelegate in c#:" + param)));

  public void DMFunc() => Debug.Log((object) ("Derived Member Func, DMF = " + this.DMF.ToString()));

  public int DMF { get; set; }

  public double ComplexFunc(
    Param1 p1,
    ref int p2,
    out string p3,
    Action luafunc,
    out Action csfunc)
  {
    Debug.Log((object) $"P1 = {{x={p1.x.ToString()},y={p1.y}}},p2 = {p2.ToString()}");
    luafunc();
    p2 *= p1.x;
    p3 = "hello " + p1.y;
    csfunc = (Action) (() => Debug.Log((object) "csharp callback invoked!"));
    return 1.23;
  }

  public void TestFunc(int i) => Debug.Log((object) "TestFunc(int i)");

  public void TestFunc(string i) => Debug.Log((object) "TestFunc(string i)");

  public static DerivedClass operator +(DerivedClass a, DerivedClass b)
  {
    return new DerivedClass() { DMF = a.DMF + b.DMF };
  }

  public void DefaultValueFunc(int a = 100, string b = "cccc", string c = null)
  {
    Debug.Log((object) $"DefaultValueFunc: a={a.ToString()},b={b},c={c}");
  }

  public void VariableParamsFunc(int a, params string[] strs)
  {
    Debug.Log((object) ("VariableParamsFunc: a =" + a.ToString()));
    foreach (string str in strs)
      Debug.Log((object) ("str:" + str));
  }

  public TestEnum EnumTestFunc(TestEnum e)
  {
    Debug.Log((object) ("EnumTestFunc: e=" + e.ToString()));
    return TestEnum.E2;
  }

  public event Action TestEvent;

  public void CallEvent() => this.TestEvent();

  public ulong TestLong(long n) => (ulong) n + 1UL;

  public ICalc GetCalc() => (ICalc) new DerivedClass.InnerCalc();

  public void GenericMethod<T>() => Debug.Log((object) $"GenericMethod<{typeof (T)?.ToString()}>");

  [LuaCallCSharp(GenFlag.No)]
  public enum TestEnumInner
  {
    E3,
    E4,
  }

  private class InnerCalc : ICalc
  {
    public int id = 100;

    public int add(int a, int b) => a + b;
  }
}
