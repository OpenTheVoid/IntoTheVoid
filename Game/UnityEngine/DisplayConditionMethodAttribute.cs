// Decompiled with JetBrains decompiler
// Type: UnityEngine.DisplayConditionMethodAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Reflection;
using UnityEngineInternal;

#nullable disable
namespace UnityEngine;

public class DisplayConditionMethodAttribute(
  string conditionalMethod,
  DisplayType displayType = DisplayType.Hidden,
  System.Type alternateDrawerType = null) : DisplayConditionBaseAttribute(conditionalMethod, displayType, alternateDrawerType)
{
  internal Func<bool> CreateMethodDelegate(System.Type instanceType, object instance)
  {
    MethodInfo method = instanceType.GetMethod(this.conditionalMember, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
    if (method == (MethodInfo) null)
    {
      Debug.LogWarningFormat("Conditional method '{0}' could not be found. Is the method name correct?", new object[1]
      {
        (object) this.conditionalMember
      });
      return (Func<bool>) null;
    }
    if (method.ReturnType != typeof (bool))
    {
      Debug.LogWarningFormat("Conditional method '{0}' must have a return type of '{1}'", new object[2]
      {
        (object) this.conditionalMember,
        (object) typeof (bool)
      });
      return (Func<bool>) null;
    }
    if (method.GetParameters().Length != 0)
    {
      Debug.LogWarningFormat("Conditional method '{0}' must not accept any arguments", new object[1]
      {
        (object) this.conditionalMember
      });
      return (Func<bool>) null;
    }
    instance = method.IsStatic ? (object) null : instance;
    return (Func<bool>) Delegate.CreateDelegate(typeof (Func<bool>), instance, method, true);
  }
}
