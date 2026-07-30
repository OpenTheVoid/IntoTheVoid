// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenAnimationExtensions
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace DG.Tweening;

public static class DOTweenAnimationExtensions
{
  public static bool IsSameOrSubclassOf<T>(this Component t) => t is T;
}
