// Decompiled with JetBrains decompiler
// Type: Exploder.Fragment
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace Exploder;

public class Fragment : MonoBehaviour
{
  [NonSerialized]
  public bool Cracked;
  [NonSerialized]
  public bool Visible;
  [NonSerialized]
  public bool IsActive;
  [NonSerialized]
  public MeshRenderer meshRenderer;
  [NonSerialized]
  public MeshCollider meshCollider;
  [NonSerialized]
  public MeshFilter meshFilter;
  [NonSerialized]
  public BoxCollider boxCollider;
  [NonSerialized]
  public PolygonCollider2D polygonCollider2D;
  [NonSerialized]
  public AudioSource audioSource;
  private ParticleSystem[] particleSystems;
  private GameObject particleChild;
  private Rigidbody2D rigid2D;
  private Rigidbody rigidBody;
  private ExploderParams settings;
  private Vector3 originalScale;
  private float visibilityCheckTimer;
  private float deactivateTimer;
  private float emmitersTimeout;
  private bool stopEmitOnTimeout;
  private bool collided;
  private static AudioSource activePlayback;

  public bool IsSleeping()
  {
    return (bool) (UnityEngine.Object) this.rigid2D ? this.rigid2D.IsSleeping() : this.rigidBody.IsSleeping();
  }

  public void Sleep()
  {
    if ((bool) (UnityEngine.Object) this.rigid2D)
      this.rigid2D.Sleep();
    else
      this.rigidBody.Sleep();
  }

  public void WakeUp()
  {
    if ((bool) (UnityEngine.Object) this.rigid2D)
      this.rigid2D.WakeUp();
    else
      this.rigidBody.WakeUp();
  }

  public void SetConstraints(RigidbodyConstraints constraints)
  {
    if (!(bool) (UnityEngine.Object) this.rigidBody)
      return;
    this.rigidBody.constraints = constraints;
  }

  public void InitSFX(FragmentSFX sfx)
  {
    if ((bool) (UnityEngine.Object) sfx.FragmentEmitter)
    {
      if (!(bool) (UnityEngine.Object) this.particleChild)
      {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(sfx.FragmentEmitter);
        if ((bool) (UnityEngine.Object) gameObject)
        {
          gameObject.transform.position = Vector3.zero;
          this.particleChild = new GameObject("Particles");
          this.particleChild.transform.parent = this.gameObject.transform;
          gameObject.transform.parent = this.particleChild.transform;
        }
      }
      if ((bool) (UnityEngine.Object) this.particleChild)
        this.particleSystems = this.particleChild.GetComponentsInChildren<ParticleSystem>();
      this.emmitersTimeout = sfx.ParticleTimeout;
      this.stopEmitOnTimeout = (double) this.emmitersTimeout > 0.0;
    }
    else
    {
      if (!(bool) (UnityEngine.Object) this.particleChild)
        return;
      UnityEngine.Object.Destroy((UnityEngine.Object) this.particleChild);
      sfx.ParticleTimeout = -1f;
      this.stopEmitOnTimeout = false;
    }
  }

  private void OnCollisionEnter()
  {
    if (!this.settings.FragmentSFX.MixMultipleSounds && (bool) (UnityEngine.Object) Fragment.activePlayback && Fragment.activePlayback.isPlaying)
      return;
    int num1 = !this.settings.FragmentSFX.PlayOnlyOnce ? 1 : (!this.collided ? 1 : 0);
    bool flag = UnityEngine.Random.Range(0, 100) <= this.settings.FragmentSFX.ChanceToPlay;
    this.collided = true;
    int num2 = flag ? 1 : 0;
    if ((num1 & num2) == 0 || !(bool) (UnityEngine.Object) this.audioSource)
      return;
    this.audioSource.Play();
    Fragment.activePlayback = this.audioSource;
  }

  public void DisableColliders(bool disable, bool meshColliders, bool physics2d)
  {
    if (disable)
    {
      if (physics2d)
      {
        UnityEngine.Object.Destroy((UnityEngine.Object) this.polygonCollider2D);
      }
      else
      {
        if ((bool) (UnityEngine.Object) this.meshCollider)
          UnityEngine.Object.Destroy((UnityEngine.Object) this.meshCollider);
        if (!(bool) (UnityEngine.Object) this.boxCollider)
          return;
        UnityEngine.Object.Destroy((UnityEngine.Object) this.boxCollider);
      }
    }
    else if (physics2d)
    {
      if ((bool) (UnityEngine.Object) this.polygonCollider2D)
        return;
      this.polygonCollider2D = this.gameObject.AddComponent<PolygonCollider2D>();
    }
    else if (meshColliders)
    {
      if ((bool) (UnityEngine.Object) this.meshCollider)
        return;
      this.meshCollider = this.gameObject.AddComponent<MeshCollider>();
    }
    else
    {
      if ((bool) (UnityEngine.Object) this.boxCollider)
        return;
      this.boxCollider = this.gameObject.AddComponent<BoxCollider>();
    }
  }

  public void ApplyExplosion(
    ExploderTransform meshTransform,
    Vector3 centroid,
    float force,
    GameObject original,
    ExploderParams set)
  {
    this.settings = set;
    if ((bool) (UnityEngine.Object) this.rigid2D)
    {
      this.ApplyExplosion2D(meshTransform, centroid, force, original);
    }
    else
    {
      Rigidbody rigidBody = this.rigidBody;
      Vector3 vector3_1 = Vector3.zero;
      Vector3 vector3_2 = Vector3.zero;
      float num = this.settings.FragmentOptions.Mass;
      bool useGravity = this.settings.FragmentOptions.UseGravity;
      rigidBody.maxAngularVelocity = this.settings.FragmentOptions.MaxAngularVelocity;
      if (this.settings.FragmentOptions.InheritParentPhysicsProperty && (bool) (UnityEngine.Object) original && (bool) (UnityEngine.Object) original.GetComponent<Rigidbody>())
      {
        Rigidbody component = original.GetComponent<Rigidbody>();
        vector3_1 = component.velocity;
        vector3_2 = component.angularVelocity;
        num = component.mass / (float) this.settings.TargetFragments;
        useGravity = component.useGravity;
      }
      Vector3 vector3_3 = (meshTransform.TransformPoint(centroid) - this.settings.Position).normalized;
      Vector3 vector3_4 = this.settings.FragmentOptions.AngularVelocity * (this.settings.FragmentOptions.RandomAngularVelocityVector ? UnityEngine.Random.onUnitSphere : this.settings.FragmentOptions.AngularVelocityVector);
      if (this.settings.UseForceVector)
        vector3_3 = this.settings.ForceVector;
      rigidBody.velocity = vector3_3 * force + vector3_1;
      rigidBody.angularVelocity = vector3_4 + vector3_2;
      rigidBody.mass = num;
      rigidBody.useGravity = useGravity;
    }
  }

  private void ApplyExplosion2D(
    ExploderTransform meshTransform,
    Vector3 centroid,
    float force,
    GameObject original)
  {
    Rigidbody2D rigid2D = this.rigid2D;
    Vector2 vector2_1 = Vector2.zero;
    float num1 = 0.0f;
    float num2 = this.settings.FragmentOptions.Mass;
    if (this.settings.FragmentOptions.InheritParentPhysicsProperty && (bool) (UnityEngine.Object) original && (bool) (UnityEngine.Object) original.GetComponent<Rigidbody2D>())
    {
      Rigidbody2D component = original.GetComponent<Rigidbody2D>();
      vector2_1 = component.velocity;
      num1 = component.angularVelocity;
      num2 = component.mass / (float) this.settings.TargetFragments;
    }
    Vector2 vector2_2 = (Vector2) (meshTransform.TransformPoint(centroid) - this.settings.Position).normalized;
    float num3 = this.settings.FragmentOptions.AngularVelocity * (this.settings.FragmentOptions.RandomAngularVelocityVector ? UnityEngine.Random.insideUnitCircle.x : this.settings.FragmentOptions.AngularVelocityVector.y);
    if (this.settings.UseForceVector)
      vector2_2 = (Vector2) this.settings.ForceVector;
    rigid2D.velocity = vector2_2 * force + vector2_1;
    rigid2D.angularVelocity = num3 + num1;
    rigid2D.mass = num2;
  }

  public void RefreshComponentsCache()
  {
    this.audioSource = this.gameObject.GetComponent<AudioSource>();
    this.meshFilter = this.GetComponent<MeshFilter>();
    this.meshRenderer = this.GetComponent<MeshRenderer>();
    this.meshCollider = this.GetComponent<MeshCollider>();
    this.boxCollider = this.GetComponent<BoxCollider>();
    this.rigidBody = this.GetComponent<Rigidbody>();
    this.rigid2D = this.GetComponent<Rigidbody2D>();
    this.polygonCollider2D = this.GetComponent<PolygonCollider2D>();
  }

  public void Explode(ExploderParams parameters)
  {
    this.settings = parameters;
    this.IsActive = true;
    ExploderUtils.SetActiveRecursively(this.gameObject, true);
    this.visibilityCheckTimer = 0.1f;
    this.Visible = true;
    this.Cracked = false;
    this.collided = false;
    this.deactivateTimer = this.settings.FragmentDeactivation.DeactivateTimeout;
    this.originalScale = this.transform.localScale;
    if (this.settings.FragmentOptions.ExplodeFragments)
      this.tag = ExploderObject.Tag;
    this.Emit(true);
  }

  public void Emit(bool centerToBound)
  {
    if (this.particleSystems == null)
      return;
    if (centerToBound && (bool) (UnityEngine.Object) this.particleChild && (bool) (UnityEngine.Object) this.meshRenderer)
      this.particleChild.transform.position = this.meshRenderer.bounds.center;
    foreach (ParticleSystem particleSystem in this.particleSystems)
    {
      particleSystem.Clear();
      particleSystem.Play();
    }
  }

  public void Deactivate()
  {
    if ((UnityEngine.Object) Fragment.activePlayback == (UnityEngine.Object) this.audioSource)
      Fragment.activePlayback = (AudioSource) null;
    this.Sleep();
    ExploderUtils.SetActiveRecursively(this.gameObject, false);
    this.Visible = false;
    this.IsActive = false;
    if ((bool) (UnityEngine.Object) this.meshFilter && (bool) (UnityEngine.Object) this.meshFilter.sharedMesh)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.meshFilter.sharedMesh, true);
    if (this.particleSystems == null)
      return;
    foreach (ParticleSystem particleSystem in this.particleSystems)
      particleSystem.Clear();
  }

  public void AssignMesh(Mesh mesh)
  {
    if ((bool) (UnityEngine.Object) this.meshFilter.sharedMesh)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.meshFilter.sharedMesh, true);
    this.meshFilter.sharedMesh = mesh;
  }

  private void Start()
  {
    this.visibilityCheckTimer = 1f;
    this.RefreshComponentsCache();
    this.Visible = false;
  }

  private void Update()
  {
    if (!this.IsActive)
      return;
    float maxVelocity = this.settings.FragmentOptions.MaxVelocity;
    if ((bool) (UnityEngine.Object) this.rigidBody)
    {
      if ((double) this.rigidBody.velocity.sqrMagnitude > (double) maxVelocity * (double) maxVelocity)
        this.rigidBody.velocity = this.rigidBody.velocity.normalized * maxVelocity;
    }
    else if ((bool) (UnityEngine.Object) this.rigid2D && (double) this.rigid2D.velocity.sqrMagnitude > (double) maxVelocity * (double) maxVelocity)
      this.rigid2D.velocity = this.rigid2D.velocity.normalized * maxVelocity;
    if (this.settings.FragmentDeactivation.DeactivateOptions == DeactivateOptions.Timeout)
    {
      this.deactivateTimer -= Time.deltaTime;
      if ((double) this.deactivateTimer < 0.0)
      {
        this.Deactivate();
        if (this.settings.FragmentDeactivation.FadeoutOptions == FadeoutOptions.FadeoutAlpha)
          ;
      }
      else
      {
        float num = this.deactivateTimer / this.settings.FragmentDeactivation.DeactivateTimeout;
        switch (this.settings.FragmentDeactivation.FadeoutOptions)
        {
          case FadeoutOptions.FadeoutAlpha:
            if ((bool) (UnityEngine.Object) this.meshRenderer.material && this.meshRenderer.material.HasProperty("_Color"))
            {
              this.meshRenderer.material.color = this.meshRenderer.material.color with
              {
                a = num
              };
              break;
            }
            break;
          case FadeoutOptions.ScaleDown:
            this.gameObject.transform.localScale = this.originalScale * num;
            break;
        }
      }
    }
    if (this.stopEmitOnTimeout)
    {
      this.emmitersTimeout -= Time.deltaTime;
      if ((double) this.emmitersTimeout < 0.0)
      {
        if ((UnityEngine.Object) this.particleChild != (UnityEngine.Object) null)
        {
          ParticleSystem componentInChildren = this.particleChild.GetComponentInChildren<ParticleSystem>();
          if ((bool) (UnityEngine.Object) componentInChildren)
            componentInChildren.Stop();
        }
        this.stopEmitOnTimeout = false;
      }
    }
    this.visibilityCheckTimer -= Time.deltaTime;
    if ((double) this.visibilityCheckTimer >= 0.0 || !(bool) (UnityEngine.Object) Camera.main)
      return;
    Vector3 viewportPoint = Camera.main.WorldToViewportPoint(this.transform.position);
    if ((double) viewportPoint.z < 0.0 || (double) viewportPoint.x < 0.0 || (double) viewportPoint.y < 0.0 || (double) viewportPoint.x > 1.0 || (double) viewportPoint.y > 1.0)
    {
      if (this.settings.FragmentDeactivation.DeactivateOptions == DeactivateOptions.OutsideOfCamera)
        this.Deactivate();
      this.Visible = false;
    }
    else
      this.Visible = true;
    this.visibilityCheckTimer = UnityEngine.Random.Range(0.1f, 0.3f);
  }
}
