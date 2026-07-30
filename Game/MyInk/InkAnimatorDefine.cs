// Decompiled with JetBrains decompiler
// Type: MyInk.InkAnimatorDefine
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace MyInk;

public class InkAnimatorDefine : MonoBehaviour
{
  public static readonly int Body = Animator.StringToHash(nameof (Body));
  public static readonly int Facial = Animator.StringToHash(nameof (Facial));
  public static readonly int MTalk = Animator.StringToHash(nameof (MTalk));
  public static readonly int EnterState = Animator.StringToHash(nameof (EnterState));
}
