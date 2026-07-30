// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.DummyMecanimControllerExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class DummyMecanimControllerExample : MonoBehaviour
{
  public Animator logicAnimator;
  public SkeletonAnimationHandleExample animationHandle;
  [Header("Controls")]
  public KeyCode walkButton = KeyCode.LeftShift;
  public KeyCode jumpButton = KeyCode.Space;
  [Header("Animator Properties")]
  public string horizontalSpeedProperty = "Speed";
  public string verticalSpeedProperty = "VerticalSpeed";
  public string groundedProperty = "Grounded";
  [Header("Fake Physics")]
  public float jumpDuration = 1.5f;
  public Vector2 speed;
  public bool isGrounded;

  private void Awake() => this.isGrounded = true;

  private void Update()
  {
    float axisRaw = Input.GetAxisRaw("Horizontal");
    if (Input.GetKey(this.walkButton))
      axisRaw *= 0.4f;
    this.speed.x = axisRaw;
    if ((double) axisRaw != 0.0)
      this.animationHandle.SetFlip(axisRaw);
    if (Input.GetKeyDown(this.jumpButton) && this.isGrounded)
      this.StartCoroutine(this.FakeJump());
    this.logicAnimator.SetFloat(this.horizontalSpeedProperty, Mathf.Abs(this.speed.x));
    this.logicAnimator.SetFloat(this.verticalSpeedProperty, this.speed.y);
    this.logicAnimator.SetBool(this.groundedProperty, this.isGrounded);
  }

  private IEnumerator FakeJump()
  {
    this.isGrounded = false;
    this.speed.y = 10f;
    float durationLeft = this.jumpDuration * 0.5f;
    while ((double) durationLeft > 0.0)
    {
      durationLeft -= Time.deltaTime;
      if (Input.GetKey(this.jumpButton))
        yield return (object) null;
      else
        break;
    }
    this.speed.y = -10f;
    yield return (object) new WaitForSeconds(this.jumpDuration * 0.5f - durationLeft);
    this.speed.y = 0.0f;
    this.isGrounded = true;
    yield return (object) null;
  }
}
