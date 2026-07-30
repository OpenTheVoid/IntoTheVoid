// Decompiled with JetBrains decompiler
// Type: DynamicBone
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

#nullable disable
[AddComponentMenu("Dynamic Bone/Dynamic Bone")]
public class DynamicBone : MonoBehaviour
{
  [Tooltip("The roots of the transform hierarchy to apply physics.")]
  public Transform m_Root;
  public List<Transform> m_Roots;
  [Tooltip("Internal physics simulation rate.")]
  public float m_UpdateRate = 60f;
  public DynamicBone.UpdateMode m_UpdateMode = DynamicBone.UpdateMode.Default;
  [Tooltip("How much the bones slowed down.")]
  [Range(0.0f, 1f)]
  public float m_Damping = 0.1f;
  public AnimationCurve m_DampingDistrib;
  [Tooltip("How much the force applied to return each bone to original orientation.")]
  [Range(0.0f, 1f)]
  public float m_Elasticity = 0.1f;
  public AnimationCurve m_ElasticityDistrib;
  [Tooltip("How much bone's original orientation are preserved.")]
  [Range(0.0f, 1f)]
  public float m_Stiffness = 0.1f;
  public AnimationCurve m_StiffnessDistrib;
  [Tooltip("How much character's position change is ignored in physics simulation.")]
  [Range(0.0f, 1f)]
  public float m_Inert;
  public AnimationCurve m_InertDistrib;
  [Tooltip("How much the bones slowed down when collide.")]
  public float m_Friction;
  public AnimationCurve m_FrictionDistrib;
  [Tooltip("Each bone can be a sphere to collide with colliders. Radius describe sphere's size.")]
  public float m_Radius;
  public AnimationCurve m_RadiusDistrib;
  [Tooltip("If End Length is not zero, an extra bone is generated at the end of transform hierarchy.")]
  public float m_EndLength;
  [Tooltip("If End Offset is not zero, an extra bone is generated at the end of transform hierarchy.")]
  public Vector3 m_EndOffset = Vector3.zero;
  [Tooltip("The force apply to bones. Partial force apply to character's initial pose is cancelled out.")]
  public Vector3 m_Gravity = Vector3.zero;
  [Tooltip("The force apply to bones.")]
  public Vector3 m_Force = Vector3.zero;
  [Tooltip("Control how physics blends with existing animation.")]
  [Range(0.0f, 1f)]
  public float m_BlendWeight = 1f;
  [Tooltip("Collider objects interact with the bones.")]
  public List<DynamicBoneColliderBase> m_Colliders;
  [Tooltip("Bones exclude from physics simulation.")]
  public List<Transform> m_Exclusions;
  [Tooltip("Constrain bones to move on specified plane.")]
  public DynamicBone.FreezeAxis m_FreezeAxis;
  [Tooltip("Disable physics simulation automatically if character is far from camera or player.")]
  public bool m_DistantDisable;
  public Transform m_ReferenceObject;
  public float m_DistanceToObject = 20f;
  public bool ResetOnEnable = true;
  [HideInInspector]
  public bool m_Multithread = true;
  private Vector3 m_ObjectMove;
  private Vector3 m_ObjectPrevPosition;
  private float m_ObjectScale;
  private float m_Time;
  private float m_Weight = 1f;
  private bool m_DistantDisabled;
  private int m_PreUpdateCount;
  private List<DynamicBone.ParticleTree> m_ParticleTrees = new List<DynamicBone.ParticleTree>();
  private float m_DeltaTime;
  private List<DynamicBoneColliderBase> m_EffectiveColliders;
  private bool m_WorkAdded;
  private static List<DynamicBone> s_PendingWorks = new List<DynamicBone>();
  private static List<DynamicBone> s_EffectiveWorks = new List<DynamicBone>();
  private static AutoResetEvent s_AllWorksDoneEvent;
  private static int s_RemainWorkCount;
  private static Semaphore s_WorkQueueSemaphore;
  private static int s_WorkQueueIndex;
  private static int s_UpdateCount;
  private static int s_PrepareFrame;

  private void Start() => this.SetupParticles();

  private void FixedUpdate()
  {
    if (this.m_UpdateMode != DynamicBone.UpdateMode.AnimatePhysics)
      return;
    this.PreUpdate();
  }

  private void Update()
  {
    if (this.m_UpdateMode != DynamicBone.UpdateMode.AnimatePhysics)
      this.PreUpdate();
    if (this.m_PreUpdateCount > 0 && this.m_Multithread)
    {
      DynamicBone.AddPendingWork(this);
      this.m_WorkAdded = true;
    }
    ++DynamicBone.s_UpdateCount;
  }

  private void LateUpdate()
  {
    if (this.m_PreUpdateCount == 0)
      return;
    if (DynamicBone.s_UpdateCount > 0)
    {
      DynamicBone.s_UpdateCount = 0;
      ++DynamicBone.s_PrepareFrame;
    }
    this.SetWeight(this.m_BlendWeight);
    if (this.m_WorkAdded)
    {
      this.m_WorkAdded = false;
      DynamicBone.ExecuteWorks();
    }
    else
    {
      this.CheckDistance();
      if (this.IsNeedUpdate())
      {
        this.Prepare();
        this.UpdateParticles();
        this.ApplyParticlesToTransforms();
      }
    }
    this.m_PreUpdateCount = 0;
  }

  private void Prepare()
  {
    this.m_DeltaTime = Time.deltaTime;
    if (this.m_UpdateMode == DynamicBone.UpdateMode.UnscaledTime)
      this.m_DeltaTime = Time.unscaledDeltaTime;
    else if (this.m_UpdateMode == DynamicBone.UpdateMode.AnimatePhysics)
      this.m_DeltaTime = Time.fixedDeltaTime * (float) this.m_PreUpdateCount;
    this.m_ObjectScale = Mathf.Abs(this.transform.lossyScale.x);
    this.m_ObjectMove = this.transform.position - this.m_ObjectPrevPosition;
    this.m_ObjectPrevPosition = this.transform.position;
    for (int index1 = 0; index1 < this.m_ParticleTrees.Count; ++index1)
    {
      DynamicBone.ParticleTree particleTree = this.m_ParticleTrees[index1];
      particleTree.m_RestGravity = particleTree.m_Root.TransformDirection(particleTree.m_LocalGravity);
      for (int index2 = 0; index2 < particleTree.m_Particles.Count; ++index2)
      {
        DynamicBone.Particle particle = particleTree.m_Particles[index2];
        if (particle.m_TransformNotNull)
        {
          particle.m_TransformPosition = particle.m_Transform.position;
          particle.m_TransformLocalPosition = particle.m_Transform.localPosition;
          particle.m_TransformLocalToWorldMatrix = particle.m_Transform.localToWorldMatrix;
        }
      }
    }
    if (this.m_EffectiveColliders != null)
      this.m_EffectiveColliders.Clear();
    if (this.m_Colliders == null)
      return;
    for (int index = 0; index < this.m_Colliders.Count; ++index)
    {
      DynamicBoneColliderBase collider = this.m_Colliders[index];
      if ((UnityEngine.Object) collider != (UnityEngine.Object) null && collider.enabled)
      {
        if (this.m_EffectiveColliders == null)
          this.m_EffectiveColliders = new List<DynamicBoneColliderBase>();
        this.m_EffectiveColliders.Add(collider);
        if (collider.PrepareFrame != DynamicBone.s_PrepareFrame)
        {
          collider.Prepare();
          collider.PrepareFrame = DynamicBone.s_PrepareFrame;
        }
      }
    }
  }

  private bool IsNeedUpdate()
  {
    if ((double) this.m_Weight <= 0.0)
      return false;
    return !this.m_DistantDisable || !this.m_DistantDisabled;
  }

  private void PreUpdate()
  {
    if (this.IsNeedUpdate())
      this.InitTransforms();
    ++this.m_PreUpdateCount;
  }

  private void CheckDistance()
  {
    if (!this.m_DistantDisable)
      return;
    Transform transform = this.m_ReferenceObject;
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null && (UnityEngine.Object) Camera.main != (UnityEngine.Object) null)
      transform = Camera.main.transform;
    if (!((UnityEngine.Object) transform != (UnityEngine.Object) null))
      return;
    bool flag = (double) (transform.position - this.transform.position).sqrMagnitude > (double) this.m_DistanceToObject * (double) this.m_DistanceToObject;
    if (flag == this.m_DistantDisabled)
      return;
    if (!flag)
      this.ResetParticlesPosition();
    this.m_DistantDisabled = flag;
  }

  private void OnEnable()
  {
    if (!this.ResetOnEnable)
      return;
    this.ResetParticlesPosition();
  }

  private void OnDisable() => this.InitTransforms();

  private void OnValidate()
  {
    this.m_UpdateRate = Mathf.Max(this.m_UpdateRate, 0.0f);
    this.m_Damping = Mathf.Clamp01(this.m_Damping);
    this.m_Elasticity = Mathf.Clamp01(this.m_Elasticity);
    this.m_Stiffness = Mathf.Clamp01(this.m_Stiffness);
    this.m_Inert = Mathf.Clamp01(this.m_Inert);
    this.m_Friction = Mathf.Clamp01(this.m_Friction);
    this.m_Radius = Mathf.Max(this.m_Radius, 0.0f);
    if (!Application.isEditor || !Application.isPlaying)
      return;
    if (this.IsRootChanged())
    {
      this.InitTransforms();
      this.SetupParticles();
    }
    else
      this.UpdateParameters();
  }

  private bool IsRootChanged()
  {
    List<Transform> transformList = new List<Transform>();
    if ((UnityEngine.Object) this.m_Root != (UnityEngine.Object) null)
      transformList.Add(this.m_Root);
    if (this.m_Roots != null)
    {
      foreach (Transform root in this.m_Roots)
      {
        if ((UnityEngine.Object) root != (UnityEngine.Object) null && !transformList.Contains(root))
          transformList.Add(root);
      }
    }
    if (transformList.Count != this.m_ParticleTrees.Count)
      return true;
    for (int index = 0; index < transformList.Count; ++index)
    {
      if ((UnityEngine.Object) transformList[index] != (UnityEngine.Object) this.m_ParticleTrees[index].m_Root)
        return true;
    }
    return false;
  }

  private void OnDidApplyAnimationProperties() => this.UpdateParameters();

  private void OnDrawGizmosSelected()
  {
    if (!this.enabled)
      return;
    if (Application.isEditor && !Application.isPlaying && this.transform.hasChanged)
      this.SetupParticles();
    Gizmos.color = Color.white;
    for (int index = 0; index < this.m_ParticleTrees.Count; ++index)
      this.DrawGizmos(this.m_ParticleTrees[index]);
  }

  private void DrawGizmos(DynamicBone.ParticleTree pt)
  {
    for (int index = 0; index < pt.m_Particles.Count; ++index)
    {
      DynamicBone.Particle particle1 = pt.m_Particles[index];
      if (particle1.m_ParentIndex >= 0)
      {
        DynamicBone.Particle particle2 = pt.m_Particles[particle1.m_ParentIndex];
        Gizmos.DrawLine(particle1.m_Position, particle2.m_Position);
      }
      if ((double) particle1.m_Radius > 0.0)
        Gizmos.DrawWireSphere(particle1.m_Position, particle1.m_Radius * this.m_ObjectScale);
    }
  }

  public void SetWeight(float w)
  {
    if ((double) this.m_Weight == (double) w)
      return;
    if ((double) w == 0.0)
      this.InitTransforms();
    else if ((double) this.m_Weight == 0.0)
      this.ResetParticlesPosition();
    this.m_Weight = this.m_BlendWeight = w;
  }

  public float GetWeight() => this.m_Weight;

  private void UpdateParticles()
  {
    if (this.m_ParticleTrees.Count <= 0)
      return;
    int num1 = 1;
    float timeVar = 1f;
    float deltaTime = this.m_DeltaTime;
    if (this.m_UpdateMode == DynamicBone.UpdateMode.Default)
    {
      if ((double) this.m_UpdateRate > 0.0)
        timeVar = deltaTime * this.m_UpdateRate;
    }
    else if ((double) this.m_UpdateRate > 0.0)
    {
      float num2 = 1f / this.m_UpdateRate;
      this.m_Time += deltaTime;
      num1 = 0;
      while ((double) this.m_Time >= (double) num2)
      {
        this.m_Time -= num2;
        if (++num1 >= 3)
        {
          this.m_Time = 0.0f;
          break;
        }
      }
    }
    if (num1 > 0)
    {
      for (int loopIndex = 0; loopIndex < num1; ++loopIndex)
      {
        this.UpdateParticles1(timeVar, loopIndex);
        this.UpdateParticles2(timeVar);
      }
    }
    else
      this.SkipUpdateParticles();
  }

  public void SetupParticles()
  {
    this.m_ParticleTrees.Clear();
    if ((UnityEngine.Object) this.m_Root != (UnityEngine.Object) null)
      this.AppendParticleTree(this.m_Root);
    if (this.m_Roots != null)
    {
      for (int index = 0; index < this.m_Roots.Count; ++index)
      {
        Transform root = this.m_Roots[index];
        if (!((UnityEngine.Object) root == (UnityEngine.Object) null) && !this.m_ParticleTrees.Exists((Predicate<DynamicBone.ParticleTree>) (x => (UnityEngine.Object) x.m_Root == (UnityEngine.Object) root)))
          this.AppendParticleTree(root);
      }
    }
    this.m_ObjectScale = Mathf.Abs(this.transform.lossyScale.x);
    this.m_ObjectPrevPosition = this.transform.position;
    this.m_ObjectMove = Vector3.zero;
    for (int index = 0; index < this.m_ParticleTrees.Count; ++index)
    {
      DynamicBone.ParticleTree particleTree = this.m_ParticleTrees[index];
      this.AppendParticles(particleTree, particleTree.m_Root, -1, 0.0f);
    }
    this.UpdateParameters();
  }

  private void AppendParticleTree(Transform root)
  {
    if ((UnityEngine.Object) root == (UnityEngine.Object) null)
      return;
    this.m_ParticleTrees.Add(new DynamicBone.ParticleTree()
    {
      m_Root = root,
      m_RootWorldToLocalMatrix = root.worldToLocalMatrix
    });
  }

  private void AppendParticles(
    DynamicBone.ParticleTree pt,
    Transform b,
    int parentIndex,
    float boneLength)
  {
    DynamicBone.Particle particle = new DynamicBone.Particle();
    particle.m_Transform = b;
    particle.m_TransformNotNull = (UnityEngine.Object) b != (UnityEngine.Object) null;
    particle.m_ParentIndex = parentIndex;
    if ((UnityEngine.Object) b != (UnityEngine.Object) null)
    {
      particle.m_Position = particle.m_PrevPosition = b.position;
      particle.m_InitLocalPosition = b.localPosition;
      particle.m_InitLocalRotation = b.localRotation;
    }
    else
    {
      Transform transform = pt.m_Particles[parentIndex].m_Transform;
      if ((double) this.m_EndLength > 0.0)
      {
        Transform parent = transform.parent;
        particle.m_EndOffset = !((UnityEngine.Object) parent != (UnityEngine.Object) null) ? new Vector3(this.m_EndLength, 0.0f, 0.0f) : transform.InverseTransformPoint(transform.position * 2f - parent.position) * this.m_EndLength;
      }
      else
        particle.m_EndOffset = transform.InverseTransformPoint(this.transform.TransformDirection(this.m_EndOffset) + transform.position);
      particle.m_Position = particle.m_PrevPosition = transform.TransformPoint(particle.m_EndOffset);
      particle.m_InitLocalPosition = Vector3.zero;
      particle.m_InitLocalRotation = Quaternion.identity;
    }
    if (parentIndex >= 0)
    {
      boneLength += (pt.m_Particles[parentIndex].m_Transform.position - particle.m_Position).magnitude;
      particle.m_BoneLength = boneLength;
      pt.m_BoneTotalLength = Mathf.Max(pt.m_BoneTotalLength, boneLength);
      ++pt.m_Particles[parentIndex].m_ChildCount;
    }
    int count = pt.m_Particles.Count;
    pt.m_Particles.Add(particle);
    if (!((UnityEngine.Object) b != (UnityEngine.Object) null))
      return;
    for (int index = 0; index < b.childCount; ++index)
    {
      Transform child = b.GetChild(index);
      bool flag = false;
      if (this.m_Exclusions != null)
        flag = this.m_Exclusions.Contains(child);
      if (!flag)
        this.AppendParticles(pt, child, count, boneLength);
      else if ((double) this.m_EndLength > 0.0 || this.m_EndOffset != Vector3.zero)
        this.AppendParticles(pt, (Transform) null, count, boneLength);
    }
    if (b.childCount != 0 || (double) this.m_EndLength <= 0.0 && !(this.m_EndOffset != Vector3.zero))
      return;
    this.AppendParticles(pt, (Transform) null, count, boneLength);
  }

  public void UpdateParameters()
  {
    this.SetWeight(this.m_BlendWeight);
    for (int index = 0; index < this.m_ParticleTrees.Count; ++index)
      this.UpdateParameters(this.m_ParticleTrees[index]);
  }

  private void UpdateParameters(DynamicBone.ParticleTree pt)
  {
    pt.m_LocalGravity = pt.m_RootWorldToLocalMatrix.MultiplyVector(this.m_Gravity).normalized * this.m_Gravity.magnitude;
    for (int index = 0; index < pt.m_Particles.Count; ++index)
    {
      DynamicBone.Particle particle = pt.m_Particles[index];
      particle.m_Damping = this.m_Damping;
      particle.m_Elasticity = this.m_Elasticity;
      particle.m_Stiffness = this.m_Stiffness;
      particle.m_Inert = this.m_Inert;
      particle.m_Friction = this.m_Friction;
      particle.m_Radius = this.m_Radius;
      if ((double) pt.m_BoneTotalLength > 0.0)
      {
        float time = particle.m_BoneLength / pt.m_BoneTotalLength;
        if (this.m_DampingDistrib != null && this.m_DampingDistrib.keys.Length != 0)
          particle.m_Damping *= this.m_DampingDistrib.Evaluate(time);
        if (this.m_ElasticityDistrib != null && this.m_ElasticityDistrib.keys.Length != 0)
          particle.m_Elasticity *= this.m_ElasticityDistrib.Evaluate(time);
        if (this.m_StiffnessDistrib != null && this.m_StiffnessDistrib.keys.Length != 0)
          particle.m_Stiffness *= this.m_StiffnessDistrib.Evaluate(time);
        if (this.m_InertDistrib != null && this.m_InertDistrib.keys.Length != 0)
          particle.m_Inert *= this.m_InertDistrib.Evaluate(time);
        if (this.m_FrictionDistrib != null && this.m_FrictionDistrib.keys.Length != 0)
          particle.m_Friction *= this.m_FrictionDistrib.Evaluate(time);
        if (this.m_RadiusDistrib != null && this.m_RadiusDistrib.keys.Length != 0)
          particle.m_Radius *= this.m_RadiusDistrib.Evaluate(time);
      }
      particle.m_Damping = Mathf.Clamp01(particle.m_Damping);
      particle.m_Elasticity = Mathf.Clamp01(particle.m_Elasticity);
      particle.m_Stiffness = Mathf.Clamp01(particle.m_Stiffness);
      particle.m_Inert = Mathf.Clamp01(particle.m_Inert);
      particle.m_Friction = Mathf.Clamp01(particle.m_Friction);
      particle.m_Radius = Mathf.Max(particle.m_Radius, 0.0f);
    }
  }

  private void InitTransforms()
  {
    for (int index = 0; index < this.m_ParticleTrees.Count; ++index)
      this.InitTransforms(this.m_ParticleTrees[index]);
  }

  private void InitTransforms(DynamicBone.ParticleTree pt)
  {
    for (int index = 0; index < pt.m_Particles.Count; ++index)
    {
      DynamicBone.Particle particle = pt.m_Particles[index];
      if (particle.m_TransformNotNull)
      {
        particle.m_Transform.localPosition = particle.m_InitLocalPosition;
        particle.m_Transform.localRotation = particle.m_InitLocalRotation;
      }
    }
  }

  private void ResetParticlesPosition()
  {
    for (int index = 0; index < this.m_ParticleTrees.Count; ++index)
      this.ResetParticlesPosition(this.m_ParticleTrees[index]);
    this.m_ObjectPrevPosition = this.transform.position;
  }

  private void ResetParticlesPosition(DynamicBone.ParticleTree pt)
  {
    for (int index = 0; index < pt.m_Particles.Count; ++index)
    {
      DynamicBone.Particle particle = pt.m_Particles[index];
      if (particle.m_TransformNotNull)
      {
        particle.m_Position = particle.m_PrevPosition = particle.m_Transform.position;
      }
      else
      {
        Transform transform = pt.m_Particles[particle.m_ParentIndex].m_Transform;
        particle.m_Position = particle.m_PrevPosition = transform.TransformPoint(particle.m_EndOffset);
      }
      particle.m_isCollide = false;
    }
  }

  private void UpdateParticles1(float timeVar, int loopIndex)
  {
    for (int index = 0; index < this.m_ParticleTrees.Count; ++index)
      this.UpdateParticles1(this.m_ParticleTrees[index], timeVar, loopIndex);
  }

  private void UpdateParticles1(DynamicBone.ParticleTree pt, float timeVar, int loopIndex)
  {
    Vector3 gravity = this.m_Gravity;
    Vector3 normalized = this.m_Gravity.normalized;
    Vector3 vector3_1 = normalized * Mathf.Max(Vector3.Dot(pt.m_RestGravity, normalized), 0.0f);
    Vector3 vector3_2 = (gravity - vector3_1 + this.m_Force) * (this.m_ObjectScale * timeVar);
    Vector3 vector3_3 = loopIndex == 0 ? this.m_ObjectMove : Vector3.zero;
    for (int index = 0; index < pt.m_Particles.Count; ++index)
    {
      DynamicBone.Particle particle = pt.m_Particles[index];
      if (particle.m_ParentIndex >= 0)
      {
        Vector3 vector3_4 = particle.m_Position - particle.m_PrevPosition;
        Vector3 vector3_5 = vector3_3 * particle.m_Inert;
        particle.m_PrevPosition = particle.m_Position + vector3_5;
        float num = particle.m_Damping;
        if (particle.m_isCollide)
        {
          num += particle.m_Friction;
          if ((double) num > 1.0)
            num = 1f;
          particle.m_isCollide = false;
        }
        particle.m_Position += vector3_4 * (1f - num) + vector3_2 + vector3_5;
      }
      else
      {
        particle.m_PrevPosition = particle.m_Position;
        particle.m_Position = particle.m_TransformPosition;
      }
    }
  }

  private void UpdateParticles2(float timeVar)
  {
    for (int index = 0; index < this.m_ParticleTrees.Count; ++index)
      this.UpdateParticles2(this.m_ParticleTrees[index], timeVar);
  }

  private void UpdateParticles2(DynamicBone.ParticleTree pt, float timeVar)
  {
    Plane plane = new Plane();
    for (int index1 = 1; index1 < pt.m_Particles.Count; ++index1)
    {
      DynamicBone.Particle particle1 = pt.m_Particles[index1];
      DynamicBone.Particle particle2 = pt.m_Particles[particle1.m_ParentIndex];
      Vector3 vector3_1;
      float magnitude1;
      if (particle1.m_TransformNotNull)
      {
        vector3_1 = particle2.m_TransformPosition - particle1.m_TransformPosition;
        magnitude1 = vector3_1.magnitude;
      }
      else
      {
        vector3_1 = particle2.m_TransformLocalToWorldMatrix.MultiplyVector(particle1.m_EndOffset);
        magnitude1 = vector3_1.magnitude;
      }
      float num1 = Mathf.Lerp(1f, particle1.m_Stiffness, this.m_Weight);
      if ((double) num1 > 0.0 || (double) particle1.m_Elasticity > 0.0)
      {
        Matrix4x4 localToWorldMatrix = particle2.m_TransformLocalToWorldMatrix;
        localToWorldMatrix.SetColumn(3, (Vector4) particle2.m_Position);
        Vector3 vector3_2 = !particle1.m_TransformNotNull ? localToWorldMatrix.MultiplyPoint3x4(particle1.m_EndOffset) : localToWorldMatrix.MultiplyPoint3x4(particle1.m_TransformLocalPosition);
        Vector3 vector3_3 = vector3_2 - particle1.m_Position;
        particle1.m_Position += vector3_3 * (particle1.m_Elasticity * timeVar);
        if ((double) num1 > 0.0)
        {
          Vector3 vector3_4 = vector3_2 - particle1.m_Position;
          float magnitude2 = vector3_4.magnitude;
          float num2 = (float) ((double) magnitude1 * (1.0 - (double) num1) * 2.0);
          if ((double) magnitude2 > (double) num2)
            particle1.m_Position += vector3_4 * ((magnitude2 - num2) / magnitude2);
        }
      }
      if (this.m_EffectiveColliders != null)
      {
        float particleRadius = particle1.m_Radius * this.m_ObjectScale;
        for (int index2 = 0; index2 < this.m_EffectiveColliders.Count; ++index2)
        {
          DynamicBoneColliderBase effectiveCollider = this.m_EffectiveColliders[index2];
          particle1.m_isCollide |= effectiveCollider.Collide(ref particle1.m_Position, particleRadius);
        }
      }
      if (this.m_FreezeAxis != DynamicBone.FreezeAxis.None)
      {
        Vector3 normalized = (Vector3) particle2.m_TransformLocalToWorldMatrix.GetColumn((int) (this.m_FreezeAxis - 1)).normalized;
        plane.SetNormalAndPosition(normalized, particle2.m_Position);
        particle1.m_Position -= plane.normal * plane.GetDistanceToPoint(particle1.m_Position);
      }
      Vector3 vector3_5 = particle2.m_Position - particle1.m_Position;
      float magnitude3 = vector3_5.magnitude;
      if ((double) magnitude3 > 0.0)
        particle1.m_Position += vector3_5 * ((magnitude3 - magnitude1) / magnitude3);
    }
  }

  private void SkipUpdateParticles()
  {
    for (int index = 0; index < this.m_ParticleTrees.Count; ++index)
      this.SkipUpdateParticles(this.m_ParticleTrees[index]);
  }

  private void SkipUpdateParticles(DynamicBone.ParticleTree pt)
  {
    for (int index = 0; index < pt.m_Particles.Count; ++index)
    {
      DynamicBone.Particle particle1 = pt.m_Particles[index];
      if (particle1.m_ParentIndex >= 0)
      {
        particle1.m_PrevPosition += this.m_ObjectMove;
        particle1.m_Position += this.m_ObjectMove;
        DynamicBone.Particle particle2 = pt.m_Particles[particle1.m_ParentIndex];
        float num1 = !particle1.m_TransformNotNull ? particle2.m_TransformLocalToWorldMatrix.MultiplyVector(particle1.m_EndOffset).magnitude : (particle2.m_TransformPosition - particle1.m_TransformPosition).magnitude;
        float num2 = Mathf.Lerp(1f, particle1.m_Stiffness, this.m_Weight);
        if ((double) num2 > 0.0)
        {
          Matrix4x4 localToWorldMatrix = particle2.m_TransformLocalToWorldMatrix;
          localToWorldMatrix.SetColumn(3, (Vector4) particle2.m_Position);
          Vector3 vector3 = (!particle1.m_TransformNotNull ? localToWorldMatrix.MultiplyPoint3x4(particle1.m_EndOffset) : localToWorldMatrix.MultiplyPoint3x4(particle1.m_TransformLocalPosition)) - particle1.m_Position;
          float magnitude = vector3.magnitude;
          float num3 = (float) ((double) num1 * (1.0 - (double) num2) * 2.0);
          if ((double) magnitude > (double) num3)
            particle1.m_Position += vector3 * ((magnitude - num3) / magnitude);
        }
        Vector3 vector3_1 = particle2.m_Position - particle1.m_Position;
        float magnitude1 = vector3_1.magnitude;
        if ((double) magnitude1 > 0.0)
          particle1.m_Position += vector3_1 * ((magnitude1 - num1) / magnitude1);
      }
      else
      {
        particle1.m_PrevPosition = particle1.m_Position;
        particle1.m_Position = particle1.m_TransformPosition;
      }
    }
  }

  private static Vector3 MirrorVector(Vector3 v, Vector3 axis)
  {
    return v - axis * (Vector3.Dot(v, axis) * 2f);
  }

  private void ApplyParticlesToTransforms()
  {
    Vector3 right = Vector3.right;
    Vector3 up = Vector3.up;
    Vector3 forward = Vector3.forward;
    bool nx = false;
    bool ny = false;
    bool nz = false;
    for (int index = 0; index < this.m_ParticleTrees.Count; ++index)
      this.ApplyParticlesToTransforms(this.m_ParticleTrees[index], right, up, forward, nx, ny, nz);
  }

  private void ApplyParticlesToTransforms(
    DynamicBone.ParticleTree pt,
    Vector3 ax,
    Vector3 ay,
    Vector3 az,
    bool nx,
    bool ny,
    bool nz)
  {
    for (int index = 1; index < pt.m_Particles.Count; ++index)
    {
      DynamicBone.Particle particle1 = pt.m_Particles[index];
      DynamicBone.Particle particle2 = pt.m_Particles[particle1.m_ParentIndex];
      if (particle2.m_ChildCount <= 1)
      {
        Vector3 direction = !particle1.m_TransformNotNull ? particle1.m_EndOffset : particle1.m_Transform.localPosition;
        Quaternion rotation = Quaternion.FromToRotation(particle2.m_Transform.TransformDirection(direction), particle1.m_Position - particle2.m_Position);
        particle2.m_Transform.rotation = rotation * particle2.m_Transform.rotation;
      }
      if (particle1.m_TransformNotNull)
        particle1.m_Transform.position = particle1.m_Position;
    }
  }

  private static void AddPendingWork(DynamicBone db) => DynamicBone.s_PendingWorks.Add(db);

  private static void AddWorkToQueue(DynamicBone db) => DynamicBone.s_WorkQueueSemaphore.Release();

  private static DynamicBone GetWorkFromQueue()
  {
    int index = Interlocked.Increment(ref DynamicBone.s_WorkQueueIndex);
    return DynamicBone.s_EffectiveWorks[index];
  }

  private static void ThreadProc()
  {
    while (true)
    {
      do
      {
        DynamicBone.s_WorkQueueSemaphore.WaitOne();
        DynamicBone.GetWorkFromQueue().UpdateParticles();
      }
      while (Interlocked.Decrement(ref DynamicBone.s_RemainWorkCount) > 0);
      DynamicBone.s_AllWorksDoneEvent.Set();
    }
  }

  private static void InitThreadPool()
  {
    DynamicBone.s_AllWorksDoneEvent = new AutoResetEvent(false);
    DynamicBone.s_WorkQueueSemaphore = new Semaphore(0, int.MaxValue);
    int processorCount = Environment.ProcessorCount;
    for (int index = 0; index < processorCount; ++index)
      new Thread(new ThreadStart(DynamicBone.ThreadProc))
      {
        IsBackground = true
      }.Start();
  }

  private static void ExecuteWorks()
  {
    if (DynamicBone.s_PendingWorks.Count <= 0)
      return;
    DynamicBone.s_EffectiveWorks.Clear();
    for (int index = 0; index < DynamicBone.s_PendingWorks.Count; ++index)
    {
      DynamicBone pendingWork = DynamicBone.s_PendingWorks[index];
      if ((UnityEngine.Object) pendingWork != (UnityEngine.Object) null && pendingWork.enabled)
      {
        pendingWork.CheckDistance();
        if (pendingWork.IsNeedUpdate())
          DynamicBone.s_EffectiveWorks.Add(pendingWork);
      }
    }
    DynamicBone.s_PendingWorks.Clear();
    if (DynamicBone.s_EffectiveWorks.Count <= 0)
      return;
    if (DynamicBone.s_AllWorksDoneEvent == null)
      DynamicBone.InitThreadPool();
    int num = DynamicBone.s_RemainWorkCount = DynamicBone.s_EffectiveWorks.Count;
    DynamicBone.s_WorkQueueIndex = -1;
    for (int index = 0; index < num; ++index)
    {
      DynamicBone effectiveWork = DynamicBone.s_EffectiveWorks[index];
      effectiveWork.Prepare();
      DynamicBone.AddWorkToQueue(effectiveWork);
    }
    DynamicBone.s_AllWorksDoneEvent.WaitOne();
    for (int index = 0; index < num; ++index)
      DynamicBone.s_EffectiveWorks[index].ApplyParticlesToTransforms();
  }

  public enum UpdateMode
  {
    Normal,
    AnimatePhysics,
    UnscaledTime,
    Default,
  }

  public enum FreezeAxis
  {
    None,
    X,
    Y,
    Z,
  }

  private class Particle
  {
    public Transform m_Transform;
    public int m_ParentIndex;
    public int m_ChildCount;
    public float m_Damping;
    public float m_Elasticity;
    public float m_Stiffness;
    public float m_Inert;
    public float m_Friction;
    public float m_Radius;
    public float m_BoneLength;
    public bool m_isCollide;
    public bool m_TransformNotNull;
    public Vector3 m_Position;
    public Vector3 m_PrevPosition;
    public Vector3 m_EndOffset;
    public Vector3 m_InitLocalPosition;
    public Quaternion m_InitLocalRotation;
    public Vector3 m_TransformPosition;
    public Vector3 m_TransformLocalPosition;
    public Matrix4x4 m_TransformLocalToWorldMatrix;
  }

  private class ParticleTree
  {
    public Transform m_Root;
    public Vector3 m_LocalGravity;
    public Matrix4x4 m_RootWorldToLocalMatrix;
    public float m_BoneTotalLength;
    public List<DynamicBone.Particle> m_Particles = new List<DynamicBone.Particle>();
    public Vector3 m_RestGravity;
  }
}
