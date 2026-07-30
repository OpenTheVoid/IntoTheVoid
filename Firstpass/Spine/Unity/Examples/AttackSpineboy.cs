// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.AttackSpineboy
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Spine.Unity.Examples;

public class AttackSpineboy : MonoBehaviour
{
  public SkeletonAnimation spineboy;
  public SkeletonAnimation attackerSpineboy;
  public SpineGauge gauge;
  public Text healthText;
  private int currentHealth = 100;
  private const int maxHealth = 100;
  public AnimationReferenceAsset shoot;
  public AnimationReferenceAsset hit;
  public AnimationReferenceAsset idle;
  public AnimationReferenceAsset death;
  public UnityEvent onAttack;

  private void Update()
  {
    if (!Input.GetKeyDown(KeyCode.Space))
      return;
    this.currentHealth -= 10;
    this.healthText.text = $"{this.currentHealth.ToString()}/{100.ToString()}";
    this.attackerSpineboy.AnimationState.SetAnimation(1, (Spine.Animation) this.shoot, false);
    this.attackerSpineboy.AnimationState.AddEmptyAnimation(1, 0.5f, 2f);
    if (this.currentHealth > 0)
    {
      this.spineboy.AnimationState.SetAnimation(0, (Spine.Animation) this.hit, false);
      this.spineboy.AnimationState.AddAnimation(0, (Spine.Animation) this.idle, true, 0.0f);
      this.gauge.fillPercent = (float) this.currentHealth / 100f;
      this.onAttack.Invoke();
    }
    else
    {
      if (this.currentHealth < 0)
        return;
      this.gauge.fillPercent = 0.0f;
      this.spineboy.AnimationState.SetAnimation(0, (Spine.Animation) this.death, false).TrackEnd = float.PositiveInfinity;
    }
  }
}
