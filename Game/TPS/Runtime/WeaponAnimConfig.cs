// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.WeaponAnimConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class WeaponAnimConfig
{
  public static readonly int AimFocusStateAnimBool = Animator.StringToHash("Focus");
  public static readonly int FireHash = Animator.StringToHash("JujiAim_fire");
  public static readonly int EnterHash = Animator.StringToHash("JujiAim_in");
  public static readonly int ExitHash = Animator.StringToHash("JujiAim_fade");
}
