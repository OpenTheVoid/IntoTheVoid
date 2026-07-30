// Decompiled with JetBrains decompiler
// Type: ME_ParticleGravityPoint
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
[ExecuteInEditMode]
public class ME_ParticleGravityPoint : MonoBehaviour
{
  public Transform target;
  public float Force = 1f;
  public bool DistanceRelative;
  private ParticleSystem ps;
  private ParticleSystem.Particle[] particles;
  private ParticleSystem.MainModule mainModule;
  private Vector3 prevPos;

  private void Start()
  {
    this.ps = this.GetComponent<ParticleSystem>();
    this.mainModule = this.ps.main;
  }

  private void LateUpdate()
  {
    int maxParticles = (this.mainModule).maxParticles;
    if (this.particles == null || this.particles.Length < maxParticles)
      this.particles = new ParticleSystem.Particle[maxParticles];
    int particles = this.ps.GetParticles(this.particles);
    Vector3 vector3_1 = Vector3.zero;
    if ((this.mainModule).simulationSpace == 0)
      vector3_1 = this.transform.InverseTransformPoint(this.target.position);
    if ((this.mainModule).simulationSpace == (ParticleSystemSimulationSpace)1)
      vector3_1 = this.target.position;
    float num = Time.deltaTime * this.Force;
    if (this.DistanceRelative)
      num *= Mathf.Abs((this.prevPos - vector3_1).magnitude);
    for (int index = 0; index < particles; ++index)
    {
      Vector3 vector3_2 = Vector3.Normalize(vector3_1 - (this.particles[index]).position);
      if (this.DistanceRelative)
        vector3_2 = Vector3.Normalize(vector3_1 - this.prevPos);
      Vector3 vector3_3 = vector3_2 * num;
      ref ParticleSystem.Particle local = ref this.particles[index];
      (local).velocity = (local).velocity + vector3_3;
    }
    this.ps.SetParticles(this.particles, particles);
    this.prevPos = vector3_1;
  }
}
