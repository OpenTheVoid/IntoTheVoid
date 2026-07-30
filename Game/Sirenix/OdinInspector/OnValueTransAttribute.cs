// Decompiled with JetBrains decompiler
// Type: Sirenix.OdinInspector.OnValueTransAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Diagnostics;

#nullable disable
namespace Sirenix.OdinInspector;

[DontApplyToListElements]
[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = true)]
[Conditional("UNITY_EDITOR")]
public sealed class OnValueTransAttribute : Attribute
{
  public string playerMask;
  public bool IncludeChildren;
  public bool InvokeOnUndoRedo = true;

  [Obsolete("Use the Action member instead.", false)]
  public string MethodName
  {
    get => this.playerMask;
    set => this.playerMask = value;
  }

  public OnValueTransAttribute(string playerMask, bool includeChildren = false)
  {
    this.playerMask = playerMask;
    this.IncludeChildren = includeChildren;
  }
}
