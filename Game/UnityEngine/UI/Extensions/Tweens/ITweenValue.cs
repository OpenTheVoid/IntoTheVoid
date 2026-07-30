// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.Tweens.ITweenValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions.Tweens;

internal interface ITweenValue
{
  void TweenValue(float floatPercentage);

  bool ignoreTimeScale { get; }

  float duration { get; }

  bool ValidTarget();

  void Finished();
}
