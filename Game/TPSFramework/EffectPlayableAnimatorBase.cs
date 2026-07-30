// Decompiled with JetBrains decompiler
// Type: TPSFramework.EffectPlayableAnimatorBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPSFramework;

public abstract class EffectPlayableAnimatorBase : MonoBehaviour
{
  public abstract void Init();

  public abstract void StopAnimation();

  public abstract void PlayByTriggerName(string triggerName);
}
