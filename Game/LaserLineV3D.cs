// Decompiled with JetBrains decompiler
// Type: LaserLineV3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion;
using UnityEngine;

#nullable disable
public class LaserLineV3D : MonoBehaviour
{
  public float maxLength = 1f;
  public AnimationCurve shaderProgressCurve;
  public AnimationCurve shaderImpactCurve;
  private readonly int particleMeshLength = 2;
  public bool scalingWithSize = true;
  public float finalSize = 1f;
  private float preSize;
  private float HitLength;
  private ParticleSystem ps;
  private ParticleSystemRenderer psr;
  private Vector3 positionForExplosion;
  private Vector3[] particleSpawnPositions;
  private Vector3 endPoint;
  private float globalProgress;
  private float globalimpactProgress;
  private ParticleSystem.Particle[] particles;
  private int positionArrayLength;
  private bool tempFix;
  [HideInInspector]
  public bool stopLaser = true;
  public bool hitAsFinalPos = true;
  private float lastZScale = 1f;
  private float preZScale = 1f;
  private float oriMaxLength = 10f;
  private RaycastHit results;

  public LayerMask LayerMask { get; set; }

  private void LaserControl()
  {
    ((Renderer) this.psr).material.SetFloat("_Progress", this.shaderProgressCurve.Evaluate(this.globalProgress));
    ((Renderer) this.psr).material.SetFloat("_ImpactProgress", this.shaderImpactCurve.Evaluate(this.globalimpactProgress));
    ((Renderer) this.psr).material.SetVector("_StartPosition", (Vector4) this.transform.position);
    ((Renderer) this.psr).material.SetVector("_EndPosition", (Vector4) this.endPoint);
    ((Renderer) this.psr).material.SetFloat("_Distance", this.HitLength);
    ((Renderer) this.psr).material.SetFloat("_MaxDist", this.HitLength);
    ((Renderer) this.psr).material.SetFloat("_FinalSize", this.finalSize);
  }

  private void LaserCastRay()
  {
    this.LayerMask.MaskToNames();
    if (Physics.Raycast(this.transform.position, this.transform.forward, out this.results, this.maxLength, (int) this.LayerMask))
    {
      RaycastHit results = this.results;
      float num = results.distance;
      if (!this.hitAsFinalPos)
        num = Vector3.Distance(this.transform.position, results.transform.position);
      float f = num / ((float) this.particleMeshLength * this.finalSize);
      this.HitLength = num;
      this.positionArrayLength = Mathf.CeilToInt(f);
      this.lastZScale = (float) (1.0 - ((double) this.positionArrayLength - (double) f));
      this.particleSpawnPositions = new Vector3[this.positionArrayLength];
      this.endPoint = this.hitAsFinalPos ? results.point : results.transform.position;
      this.positionForExplosion = this.endPoint;
    }
    else
    {
      this.HitLength = this.maxLength;
      float f = this.maxLength / ((float) this.particleMeshLength * this.finalSize);
      this.positionArrayLength = Mathf.CeilToInt(f);
      this.lastZScale = (float) (1.0 - ((double) this.positionArrayLength - (double) f));
      this.particleSpawnPositions = new Vector3[this.positionArrayLength];
      this.endPoint = this.transform.position + this.transform.forward * this.HitLength;
      this.positionForExplosion = this.endPoint;
    }
  }

  private void Start()
  {
    this.ps = this.GetComponent<ParticleSystem>();
    this.psr = this.GetComponent<ParticleSystemRenderer>();
    this.HitLength = 0.0f;
    this.LaserCastRay();
    this.LaserControl();
    this.UpdateLaserParts();
    this.tempFix = true;
    this.oriMaxLength = this.maxLength;
  }

  private void OnEnable()
  {
    if (!this.tempFix)
      return;
    this.UpdateLaserParts();
  }

  private void UpdateLaserParts()
  {
    this.particles = new ParticleSystem.Particle[this.positionArrayLength];
    Vector3 vector3 = new Vector3(this.finalSize, this.finalSize, this.lastZScale * this.finalSize);
    for (int index = 0; index < this.positionArrayLength; ++index)
    {
      this.particleSpawnPositions[index] = new Vector3(0.0f, 0.0f, 0.0f) + new Vector3(0.0f, 0.0f, (float) (index * this.particleMeshLength) * this.finalSize);
      (this.particles[index]).position = this.particleSpawnPositions[index];
      if (index == this.positionArrayLength - 1)
        (this.particles[index]).startSize3D = vector3;
      else
        (this.particles[index]).startSize = this.finalSize;
      (this.particles[index]).startColor = (Color32) new Color(1f, 1f, 1f);
    }
    this.ps.SetParticles(this.particles, this.particles.Length);
  }

  public void SetGlobalProgress(float gp) => this.globalProgress = gp;

  public Vector3 GetEndPointPosition() => this.positionForExplosion;

  public void SetGlobalImpactProgress(float gp) => this.globalimpactProgress = gp;

  public void StartLaser() => this.stopLaser = false;

  public void StopLaser()
  {
    this.stopLaser = true;
    this.maxLength = this.oriMaxLength;
  }

  public void OnUpdate() => this.Update();

  private void Update()
  {
    if (!this.gameObject.activeInHierarchy || this.stopLaser || !this.tempFix)
      return;
    if (this.scalingWithSize)
      this.finalSize = this.gameObject.transform.lossyScale.x;
    this.LaserCastRay();
    this.LaserControl();
    if (this.positionArrayLength != this.particles.Length || (double) Mathf.Abs(this.preSize - this.finalSize) > 1.0 / 1000.0 || (double) Mathf.Abs(this.lastZScale - this.preZScale) > 0.0099999997764825821)
      this.UpdateLaserParts();
    this.preSize = this.finalSize;
    this.preZScale = this.lastZScale;
  }
}
