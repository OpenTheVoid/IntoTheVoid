// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillButtonConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class SkillButtonConfig
{
  public static readonly int UIChargeMaxKeepBool = Animator.StringToHash("ChargeMaxKeep");
  public static readonly int UIChargeMaxTrigger = Animator.StringToHash("ChargeMax");
  public static readonly int UISilenceBool = Animator.StringToHash("SilenceOn");
  public static readonly int UISupportBeSelectedBool = Animator.StringToHash("Char1XuanZhong");
  public static readonly int UICharDeadBool = Animator.StringToHash("CharDead");
  public static readonly int UseBtnCanUse = Animator.StringToHash("CanUse");
  public static readonly int UseBtnClick = Animator.StringToHash("Click");
  public static readonly int UseBtnSelect = Animator.StringToHash("Select");
  public static readonly int UseBtnMouse = Animator.StringToHash("MSelect");
  public static readonly int Lack = Animator.StringToHash(nameof (Lack));
  public static readonly int HoverBool = Animator.StringToHash("Hover");
  public static readonly int InCdBool = Animator.StringToHash("InCd");
}
