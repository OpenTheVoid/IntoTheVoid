// Decompiled with JetBrains decompiler
// Type: MyInk.TransitionEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace MyInk;

public static class TransitionEffect
{
  private const string EnterTranslateRes = "UI/Prefab/DialogueAnimation";

  public static EffectData StartTranslateEffect(Action StartEvent, Action EndEvent)
  {
    return new EffectData()
    {
      entityData = EntityExtension.ShowCommonEntity("UI/Prefab/DialogueAnimation", (CreateBeObjectSuccessCallback) (effect =>
      {
        effect.GetComponent<Animator>().Play("DialogueAnimation", -1, 0.0f);
        AnimationMonoEvent component = effect.GetComponent<AnimationMonoEvent>();
        component.Event = StartEvent;
        component.OverEvent = EndEvent;
      }))
    };
  }
}
