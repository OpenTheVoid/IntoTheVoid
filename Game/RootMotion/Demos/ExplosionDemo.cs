// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.ExplosionDemo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class ExplosionDemo : MonoBehaviour
{
  public SimpleLocomotion character;
  public float forceMlp = 1f;
  public float upForce = 1f;
  public float weightFalloffSpeed = 1f;
  public AnimationCurve weightFalloff;
  public AnimationCurve explosionForceByDistance;
  public AnimationCurve scale;
  private float weight;
  private Vector3 defaultScale = Vector3.one;
  private Rigidbody r;
  private FullBodyBipedIK ik;

  private void Start()
  {
    this.defaultScale = this.transform.localScale;
    this.r = this.character.GetComponent<Rigidbody>();
    this.ik = this.character.GetComponent<FullBodyBipedIK>();
  }

  private void Update()
  {
    this.weight = Mathf.Clamp(this.weight - Time.deltaTime * this.weightFalloffSpeed, 0.0f, 1f);
    if (Input.GetKeyDown(KeyCode.E) && this.character.isGrounded)
    {
      this.ik.solver.IKPositionWeight = 1f;
      this.ik.solver.leftHandEffector.position = this.ik.solver.leftHandEffector.bone.position;
      this.ik.solver.rightHandEffector.position = this.ik.solver.rightHandEffector.bone.position;
      this.ik.solver.leftFootEffector.position = this.ik.solver.leftFootEffector.bone.position;
      this.ik.solver.rightFootEffector.position = this.ik.solver.rightFootEffector.bone.position;
      this.weight = 1f;
      Vector3 vector3 = (this.r.position - this.transform.position) with
      {
        y = 0.0f
      };
      float num = this.explosionForceByDistance.Evaluate(vector3.magnitude);
      this.r.velocity = (vector3.normalized + Vector3.up * this.upForce) * num * this.forceMlp;
    }
    if ((double) this.weight < 0.5 && this.character.isGrounded)
      this.weight = Mathf.Clamp(this.weight - Time.deltaTime * 3f, 0.0f, 1f);
    this.SetEffectorWeights(this.weightFalloff.Evaluate(this.weight));
    this.transform.localScale = this.scale.Evaluate(this.weight) * this.defaultScale;
  }

  private void SetEffectorWeights(float w)
  {
    this.ik.solver.leftHandEffector.positionWeight = w;
    this.ik.solver.rightHandEffector.positionWeight = w;
    this.ik.solver.leftFootEffector.positionWeight = w;
    this.ik.solver.rightFootEffector.positionWeight = w;
  }
}
