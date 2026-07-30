// Decompiled with JetBrains decompiler
// Type: EntityBeHitTweenData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class EntityBeHitTweenData : 
  ICompAnimation,
  IDynamicReference,
  IDynamicCopy<ICompAnimation>,
  IReference
{
  public SharedPFloat duration;
  public SharedPFloat strength;
  public SharedPInt vibrato;
  public SharedPFloat randomness;
  private Tweener tweener;

  public void SafeSetReferenceID(int id)
  {
    this.duration?.SafeSetReferenceID(id);
    this.strength?.SafeSetReferenceID(id);
    this.vibrato?.SafeSetReferenceID(id);
    this.randomness?.SafeSetReferenceID(id);
  }

  public ICompAnimation Copy()
  {
    return (ICompAnimation) new EntityBeHitTweenData()
    {
      duration = this.duration?.Copy(),
      strength = this.strength?.Copy(),
      vibrato = this.vibrato?.Copy(),
      randomness = this.randomness?.Copy()
    };
  }

  public void PlayAnimator(EntityUnit entity, Animator animator)
  {
    if (entity == null || (Object) entity.beObject == (Object) null)
      return;
    SharedPFloat duration1 = this.duration;
    float duration2 = duration1 != null ? duration1.Value : 0.1f;
    SharedPFloat strength1 = this.strength;
    float strength2 = strength1 != null ? strength1.Value : 10f;
    SharedPInt vibrato1 = this.vibrato;
    int vibrato2 = vibrato1 != null ? vibrato1.Value : 10;
    SharedPFloat randomness1 = this.randomness;
    float randomness2 = randomness1 != null ? randomness1.Value : 45f;
    if (this.tweener == null)
      this.tweener = TweenSettingsExtensions.SetAutoKill<Tweener>(ShortcutExtensions.DOShakeRotation(entity.beObject.transform, duration2, strength2, vibrato2, randomness2), false);
    Tweener tweener = this.tweener;
    if (tweener == null)
      return;
    TweenExtensions.Restart((Tween) tweener);
  }

  public void Clear()
  {
    SharedPFloat duration = this.duration;
    if (duration != null)
      ((IReference) duration).Release();
    SharedPFloat strength = this.strength;
    if (strength != null)
      ((IReference) strength).Release();
    SharedPInt vibrato = this.vibrato;
    if (vibrato != null)
      ((IReference) vibrato).Release();
    SharedPFloat randomness = this.randomness;
    if (randomness == null)
      return;
    ((IReference) randomness).Release();
  }
}
