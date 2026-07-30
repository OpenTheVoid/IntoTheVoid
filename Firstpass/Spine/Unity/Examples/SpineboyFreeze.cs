// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SpineboyFreeze
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class SpineboyFreeze : MonoBehaviour
{
  public SkeletonAnimation skeletonAnimation;
  public AnimationReferenceAsset freeze;
  public AnimationReferenceAsset idle;
  public Color freezeColor;
  public Color freezeBlackColor;
  public ParticleSystem particles;
  public float freezePoint = 0.5f;
  public string colorProperty = "_Color";
  public string blackTintProperty = "_Black";
  private MaterialPropertyBlock block;
  private MeshRenderer meshRenderer;

  private IEnumerator Start()
  {
    SpineboyFreeze spineboyFreeze = this;
    spineboyFreeze.block = new MaterialPropertyBlock();
    spineboyFreeze.meshRenderer = spineboyFreeze.GetComponent<MeshRenderer>();
    spineboyFreeze.particles.Stop();
    spineboyFreeze.particles.Clear();
    ParticleSystem.MainModule main = spineboyFreeze.particles.main;
    main.loop = false;
    Spine.AnimationState state = spineboyFreeze.skeletonAnimation.AnimationState;
    while (true)
    {
      yield return (object) new WaitForSeconds(1f);
      state.SetAnimation(0, (Spine.Animation) spineboyFreeze.freeze, false);
      yield return (object) new WaitForSeconds(spineboyFreeze.freezePoint);
      spineboyFreeze.particles.Play();
      spineboyFreeze.block.SetColor(spineboyFreeze.colorProperty, spineboyFreeze.freezeColor);
      spineboyFreeze.block.SetColor(spineboyFreeze.blackTintProperty, spineboyFreeze.freezeBlackColor);
      spineboyFreeze.meshRenderer.SetPropertyBlock(spineboyFreeze.block);
      yield return (object) new WaitForSeconds(2f);
      state.SetAnimation(0, (Spine.Animation) spineboyFreeze.idle, true);
      spineboyFreeze.block.SetColor(spineboyFreeze.colorProperty, Color.white);
      spineboyFreeze.block.SetColor(spineboyFreeze.blackTintProperty, Color.black);
      spineboyFreeze.meshRenderer.SetPropertyBlock(spineboyFreeze.block);
      yield return (object) null;
    }
  }
}
