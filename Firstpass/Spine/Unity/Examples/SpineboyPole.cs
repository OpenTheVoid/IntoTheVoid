// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SpineboyPole
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Spine.Unity.Modules;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class SpineboyPole : MonoBehaviour
{
  public SkeletonAnimation skeletonAnimation;
  public SkeletonRenderSeparator separator;
  [Space(18f)]
  public AnimationReferenceAsset run;
  public AnimationReferenceAsset pole;
  public float startX;
  public float endX;
  private const float Speed = 18f;
  private const float RunTimeScale = 1.5f;

  private IEnumerator Start()
  {
    SpineboyPole spineboyPole = this;
    Spine.AnimationState state = spineboyPole.skeletonAnimation.state;
    while (true)
    {
      spineboyPole.SetXPosition(spineboyPole.startX);
      spineboyPole.separator.enabled = false;
      state.SetAnimation(0, (Spine.Animation) spineboyPole.run, true);
      state.TimeScale = 1.5f;
      while ((double) spineboyPole.transform.localPosition.x < (double) spineboyPole.endX)
      {
        spineboyPole.transform.Translate(Vector3.right * 18f * Time.deltaTime);
        yield return (object) null;
      }
      spineboyPole.SetXPosition(spineboyPole.endX);
      spineboyPole.separator.enabled = true;
      yield return (object) new WaitForSpineAnimationComplete(state.SetAnimation(0, (Spine.Animation) spineboyPole.pole, false));
      yield return (object) new WaitForSeconds(1f);
    }
  }

  private void SetXPosition(float x)
  {
    this.transform.localPosition = this.transform.localPosition with
    {
      x = x
    };
  }
}
