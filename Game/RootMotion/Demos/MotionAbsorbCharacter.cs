// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.MotionAbsorbCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class MotionAbsorbCharacter : MonoBehaviour
{
  public Animator animator;
  public MotionAbsorb motionAbsorb;
  public Transform cube;
  public float cubeRandomPosition = 0.1f;
  public AnimationCurve motionAbsorbWeight;
  private Vector3 cubeDefaultPosition;
  private AnimatorStateInfo info;
  private Rigidbody cubeRigidbody;

  private void Start()
  {
    this.cubeDefaultPosition = this.cube.position;
    this.cubeRigidbody = this.cube.GetComponent<Rigidbody>();
  }

  private void Update()
  {
    this.info = this.animator.GetCurrentAnimatorStateInfo(0);
    this.motionAbsorb.weight = this.motionAbsorbWeight.Evaluate(this.info.normalizedTime - (float) (int) this.info.normalizedTime);
  }

  private void SwingStart()
  {
    this.cubeRigidbody.MovePosition(this.cubeDefaultPosition + Random.insideUnitSphere * this.cubeRandomPosition);
    this.cubeRigidbody.MoveRotation(Quaternion.identity);
    this.cubeRigidbody.velocity = Vector3.zero;
    this.cubeRigidbody.angularVelocity = Vector3.zero;
  }
}
