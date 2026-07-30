// Decompiled with JetBrains decompiler
// Type: SmartWaveParticlesControllerV3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class SmartWaveParticlesControllerV3D : MonoBehaviour
{
  public Transform startLaserPoint;
  public ParticleSystem controlPS;
  public ParticleSystem distortionSpherePS;
  public AnimationCurve ac;
  private float globalProgress;
  private Renderer[] renderers;
  private ParticleSystem.Particle[] controlParticles;
  private Vector4[] controlParticlesPositions;
  private float[] controlParticlesSizes;

  private void Start()
  {
    this.controlParticlesPositions = new Vector4[5];
    this.controlParticlesSizes = new float[5];
    this.renderers = this.GetComponentsInChildren<Renderer>();
  }

  public void SetGlobalProgress(float gp) => this.globalProgress = gp;

  public void SpawnWave()
  {
    this.controlParticles = new ParticleSystem.Particle[5];
    this.distortionSpherePS.Emit(1);
    this.controlPS.Emit(1);
  }

  private void Update()
  {
    this.SpawnWave();
    this.controlPS.GetParticles(this.controlParticles);
    for (int index = 0; index < 5; ++index)
    {
      this.controlParticlesPositions[index] = (Vector4) (this.controlParticles[index]).position;
      this.controlParticlesSizes[index] = (this.controlParticles[index]).GetCurrentSize(this.controlPS) * ((Component) this.controlPS).transform.lossyScale.x;
    }
    foreach (Renderer renderer in this.renderers)
    {
      for (int index = 0; index < 5; ++index)
      {
        renderer.material.SetVector("_ControlParticlePosition" + index.ToString(), this.controlParticlesPositions[index]);
        renderer.material.SetFloat("_ControlParticleSize" + index.ToString(), this.controlParticlesSizes[index]);
      }
      renderer.material.SetVector("_StartLaserPosition", (Vector4) this.startLaserPoint.position);
      renderer.material.SetFloat("_StartLaserProgress", this.ac.Evaluate(this.globalProgress));
      renderer.material.SetFloat("_PSLossyScale", ((Component) this.controlPS).transform.lossyScale.x);
    }
  }
}
