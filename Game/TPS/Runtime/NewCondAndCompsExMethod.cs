// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.NewCondAndCompsExMethod
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

public static class NewCondAndCompsExMethod
{
  public static void Invoke(
    this CondAndComp[] self,
    BaseUnit baseUnit,
    ComponentType type,
    Action<bool> onComplete)
  {
    if (self == null)
      return;
    bool flag = false;
    foreach (CondAndComp condAndComp in self)
      flag = ((flag ? 1 : 0) | (condAndComp != null ? (condAndComp.InvokeOnEnter(baseUnit, type, onComplete) ? 1 : 0) : 0)) != 0;
  }

  public static bool Invoke(this CondAndComp[] self, BaseUnit baseUnit, ComponentType type)
  {
    if (self == null)
      return false;
    bool flag = false;
    foreach (CondAndComp condAndComp in self)
      flag = ((flag ? 1 : 0) | (condAndComp != null ? (condAndComp.InvokeOnEnter(baseUnit, type) ? 1 : 0) : 0)) != 0;
    return flag;
  }

  public static bool Invoke(this FastList<CondAndComp> self, BaseUnit baseUnit, ComponentType type)
  {
    if (self == null)
      return false;
    bool flag = false;
    for (int index = 0; index < self.Count; ++index)
    {
      int num1 = flag ? 1 : 0;
      CondAndComp condAndComp = self.Items[index];
      int num2 = condAndComp != null ? (condAndComp.InvokeOnEnter(baseUnit, type) ? 1 : 0) : 0;
      flag = (num1 | num2) != 0;
    }
    return flag;
  }
}
