// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Modules.SkeletonRagdoll
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Modules;

[RequireComponent(typeof (SkeletonRenderer))]
public class SkeletonRagdoll : MonoBehaviour
{
  private static Transform parentSpaceHelper;
  [Header("Hierarchy")]
  [SpineBone("", "", true, false)]
  public string startingBoneName = "";
  [SpineBone("", "", true, false)]
  public List<string> stopBoneNames = new List<string>();
  [Header("Parameters")]
  public bool applyOnStart;
  [Tooltip("Warning!  You will have to re-enable and tune mix values manually if attempting to remove the ragdoll system.")]
  public bool disableIK = true;
  public bool disableOtherConstraints;
  [Space(18f)]
  [Tooltip("Set RootRigidbody IsKinematic to true when Apply is called.")]
  public bool pinStartBone;
  [Tooltip("Enable Collision between adjacent ragdoll elements (IE: Neck and Head)")]
  public bool enableJointCollision;
  public bool useGravity = true;
  [Tooltip("If no BoundingBox Attachment is attached to a bone, this becomes the default Width or Radius of a Bone's ragdoll Rigidbody")]
  public float thickness = 0.125f;
  [Tooltip("Default rotational limit value.  Min is negative this value, Max is this value.")]
  public float rotationLimit = 20f;
  public float rootMass = 20f;
  [Tooltip("If your ragdoll seems unstable or uneffected by limits, try lowering this value.")]
  [Range(0.01f, 1f)]
  public float massFalloffFactor = 0.4f;
  [Tooltip("The layer assigned to all of the rigidbody parts.")]
  public int colliderLayer;
  [Range(0.0f, 1f)]
  public float mix = 1f;
  private ISkeletonAnimation targetSkeletonComponent;
  private Skeleton skeleton;
  private Dictionary<Bone, Transform> boneTable = new Dictionary<Bone, Transform>();
  private Transform ragdollRoot;
  private Vector3 rootOffset;
  private bool isActive;

  public Rigidbody RootRigidbody { get; private set; }

  public Bone StartingBone { get; private set; }

  public Vector3 RootOffset => this.rootOffset;

  public bool IsActive => this.isActive;

  private IEnumerator Start()
  {
    SkeletonRagdoll skeletonRagdoll = this;
    if ((Object) SkeletonRagdoll.parentSpaceHelper == (Object) null)
    {
      SkeletonRagdoll.parentSpaceHelper = new GameObject("Parent Space Helper").transform;
      SkeletonRagdoll.parentSpaceHelper.hideFlags = HideFlags.HideInHierarchy;
    }
    skeletonRagdoll.targetSkeletonComponent = skeletonRagdoll.GetComponent<SkeletonRenderer>() as ISkeletonAnimation;
    if (skeletonRagdoll.targetSkeletonComponent == null)
      Debug.LogError((object) "Attached Spine component does not implement ISkeletonAnimation. This script is not compatible.");
    skeletonRagdoll.skeleton = skeletonRagdoll.targetSkeletonComponent.Skeleton;
    if (skeletonRagdoll.applyOnStart)
    {
      yield return (object) null;
      skeletonRagdoll.Apply();
    }
  }

  public Rigidbody[] RigidbodyArray
  {
    get
    {
      if (!this.isActive)
        return new Rigidbody[0];
      Rigidbody[] rigidbodyArray = new Rigidbody[this.boneTable.Count];
      int index = 0;
      foreach (Transform transform in this.boneTable.Values)
      {
        rigidbodyArray[index] = transform.GetComponent<Rigidbody>();
        ++index;
      }
      return rigidbodyArray;
    }
  }

  public Vector3 EstimatedSkeletonPosition => this.RootRigidbody.position - this.rootOffset;

  public void Apply()
  {
    this.isActive = true;
    this.mix = 1f;
    this.StartingBone = this.skeleton.FindBone(this.startingBoneName);
    this.RecursivelyCreateBoneProxies(this.StartingBone);
    this.RootRigidbody = this.boneTable[this.StartingBone].GetComponent<Rigidbody>();
    this.RootRigidbody.isKinematic = this.pinStartBone;
    this.RootRigidbody.mass = this.rootMass;
    List<Collider> colliderList = new List<Collider>();
    foreach (KeyValuePair<Bone, Transform> keyValuePair in this.boneTable)
    {
      Bone key = keyValuePair.Key;
      Transform transform = keyValuePair.Value;
      colliderList.Add(transform.GetComponent<Collider>());
      Transform ragdollRoot;
      if (key == this.StartingBone)
      {
        this.ragdollRoot = new GameObject("RagdollRoot").transform;
        this.ragdollRoot.SetParent(this.transform, false);
        if (key == this.skeleton.RootBone)
        {
          this.ragdollRoot.localPosition = new Vector3(key.WorldX, key.WorldY, 0.0f);
          this.ragdollRoot.localRotation = Quaternion.Euler(0.0f, 0.0f, SkeletonRagdoll.GetPropagatedRotation(key));
        }
        else
        {
          this.ragdollRoot.localPosition = new Vector3(key.Parent.WorldX, key.Parent.WorldY, 0.0f);
          this.ragdollRoot.localRotation = Quaternion.Euler(0.0f, 0.0f, SkeletonRagdoll.GetPropagatedRotation(key.Parent));
        }
        ragdollRoot = this.ragdollRoot;
        this.rootOffset = transform.position - this.transform.position;
      }
      else
        ragdollRoot = this.boneTable[key.Parent];
      Rigidbody component = ragdollRoot.GetComponent<Rigidbody>();
      if ((Object) component != (Object) null)
      {
        HingeJoint hingeJoint = transform.gameObject.AddComponent<HingeJoint>();
        hingeJoint.connectedBody = component;
        Vector3 vector3 = ragdollRoot.InverseTransformPoint(transform.position);
        vector3.x *= 1f;
        hingeJoint.connectedAnchor = vector3;
        hingeJoint.axis = Vector3.forward;
        hingeJoint.GetComponent<Rigidbody>().mass = hingeJoint.connectedBody.mass * this.massFalloffFactor;
        hingeJoint.limits = new JointLimits()
        {
          min = -this.rotationLimit,
          max = this.rotationLimit
        };
        hingeJoint.useLimits = true;
        hingeJoint.enableCollision = this.enableJointCollision;
      }
    }
    for (int index1 = 0; index1 < colliderList.Count; ++index1)
    {
      for (int index2 = 0; index2 < colliderList.Count; ++index2)
      {
        if (index1 != index2)
          Physics.IgnoreCollision(colliderList[index1], colliderList[index2]);
      }
    }
    SkeletonUtilityBone[] componentsInChildren = this.GetComponentsInChildren<SkeletonUtilityBone>();
    if (componentsInChildren.Length != 0)
    {
      List<string> stringList = new List<string>();
      foreach (SkeletonUtilityBone skeletonUtilityBone in componentsInChildren)
      {
        if (skeletonUtilityBone.mode == SkeletonUtilityBone.Mode.Override)
        {
          stringList.Add(skeletonUtilityBone.gameObject.name);
          Object.Destroy((Object) skeletonUtilityBone.gameObject);
        }
      }
      if (stringList.Count > 0)
      {
        string message = "Destroyed Utility Bones: ";
        for (int index = 0; index < stringList.Count; ++index)
        {
          message += stringList[index];
          if (index != stringList.Count - 1)
            message += ",";
        }
        Debug.LogWarning((object) message);
      }
    }
    if (this.disableIK)
    {
      ExposedList<IkConstraint> ikConstraints = this.skeleton.IkConstraints;
      int index = 0;
      for (int count = ikConstraints.Count; index < count; ++index)
        ikConstraints.Items[index].mix = 0.0f;
    }
    if (this.disableOtherConstraints)
    {
      ExposedList<TransformConstraint> transformConstraints = this.skeleton.transformConstraints;
      int index3 = 0;
      for (int count = transformConstraints.Count; index3 < count; ++index3)
      {
        transformConstraints.Items[index3].rotateMix = 0.0f;
        transformConstraints.Items[index3].scaleMix = 0.0f;
        transformConstraints.Items[index3].shearMix = 0.0f;
        transformConstraints.Items[index3].translateMix = 0.0f;
      }
      ExposedList<PathConstraint> pathConstraints = this.skeleton.pathConstraints;
      int index4 = 0;
      for (int count = pathConstraints.Count; index4 < count; ++index4)
      {
        pathConstraints.Items[index4].rotateMix = 0.0f;
        pathConstraints.Items[index4].translateMix = 0.0f;
      }
    }
    this.targetSkeletonComponent.UpdateWorld += new UpdateBonesDelegate(this.UpdateSpineSkeleton);
  }

  public Coroutine SmoothMix(float target, float duration)
  {
    return this.StartCoroutine(this.SmoothMixCoroutine(target, duration));
  }

  private IEnumerator SmoothMixCoroutine(float target, float duration)
  {
    float startTime = Time.time;
    float startMix = this.mix;
    while ((double) this.mix > 0.0)
    {
      this.skeleton.SetBonesToSetupPose();
      this.mix = Mathf.SmoothStep(startMix, target, (Time.time - startTime) / duration);
      yield return (object) null;
    }
  }

  public void SetSkeletonPosition(Vector3 worldPosition)
  {
    if (!this.isActive)
    {
      Debug.LogWarning((object) "Can't call SetSkeletonPosition while Ragdoll is not active!");
    }
    else
    {
      Vector3 vector3 = worldPosition - this.transform.position;
      this.transform.position = worldPosition;
      foreach (Transform transform in this.boneTable.Values)
        transform.position -= vector3;
      this.UpdateSpineSkeleton((ISkeletonAnimation) null);
      this.skeleton.UpdateWorldTransform();
    }
  }

  public void Remove()
  {
    this.isActive = false;
    foreach (Component component in this.boneTable.Values)
      Object.Destroy((Object) component.gameObject);
    Object.Destroy((Object) this.ragdollRoot.gameObject);
    this.boneTable.Clear();
    this.targetSkeletonComponent.UpdateWorld -= new UpdateBonesDelegate(this.UpdateSpineSkeleton);
  }

  public Rigidbody GetRigidbody(string boneName)
  {
    Bone bone = this.skeleton.FindBone(boneName);
    return bone == null || !this.boneTable.ContainsKey(bone) ? (Rigidbody) null : this.boneTable[bone].GetComponent<Rigidbody>();
  }

  private void RecursivelyCreateBoneProxies(Bone b)
  {
    string name = b.data.name;
    if (this.stopBoneNames.Contains(name))
      return;
    GameObject gameObject = new GameObject(name);
    gameObject.layer = this.colliderLayer;
    Transform transform = gameObject.transform;
    this.boneTable.Add(b, transform);
    transform.parent = this.transform;
    transform.localPosition = new Vector3(b.WorldX, b.WorldY, 0.0f);
    transform.localRotation = Quaternion.Euler(0.0f, 0.0f, b.WorldRotationX - b.shearX);
    transform.localScale = new Vector3(b.WorldScaleX, b.WorldScaleY, 1f);
    if (this.AttachBoundingBoxRagdollColliders(b).Count == 0)
    {
      float length = b.Data.Length;
      if ((double) length == 0.0)
      {
        gameObject.AddComponent<SphereCollider>().radius = this.thickness * 0.5f;
      }
      else
      {
        BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
        boxCollider.size = new Vector3(length, this.thickness, this.thickness);
        boxCollider.center = new Vector3(length * 0.5f, 0.0f);
      }
    }
    gameObject.AddComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezePositionZ;
    foreach (Bone child in b.Children)
      this.RecursivelyCreateBoneProxies(child);
  }

  private void UpdateSpineSkeleton(ISkeletonAnimation skeletonRenderer)
  {
    bool flag1 = (double) this.skeleton.ScaleX < 0.0;
    bool flag2 = (double) this.skeleton.ScaleY < 0.0;
    bool flag3 = flag1 ^ flag2;
    bool flag4 = flag1 | flag2;
    foreach (KeyValuePair<Bone, Transform> keyValuePair in this.boneTable)
    {
      Bone key = keyValuePair.Key;
      Transform transform1 = keyValuePair.Value;
      bool flag5 = key == this.StartingBone;
      Transform transform2 = flag5 ? this.ragdollRoot : this.boneTable[key.Parent];
      Vector3 position1 = transform2.position;
      Quaternion rotation = transform2.rotation;
      SkeletonRagdoll.parentSpaceHelper.position = position1;
      SkeletonRagdoll.parentSpaceHelper.rotation = rotation;
      SkeletonRagdoll.parentSpaceHelper.localScale = transform2.localScale;
      Vector3 position2 = transform1.position;
      Vector3 vector3_1 = SkeletonRagdoll.parentSpaceHelper.InverseTransformDirection(transform1.right);
      Vector3 vector3_2 = SkeletonRagdoll.parentSpaceHelper.InverseTransformPoint(position2);
      float b = Mathf.Atan2(vector3_1.y, vector3_1.x) * 57.29578f;
      if (flag4)
      {
        if (flag5)
        {
          if (flag1)
            vector3_2.x *= -1f;
          if (flag2)
            vector3_2.y *= -1f;
          b *= flag3 ? -1f : 1f;
          if (flag1)
            b += 180f;
        }
        else if (flag3)
        {
          b *= -1f;
          vector3_2.y *= -1f;
        }
      }
      key.x = Mathf.Lerp(key.x, vector3_2.x, this.mix);
      key.y = Mathf.Lerp(key.y, vector3_2.y, this.mix);
      key.rotation = Mathf.Lerp(key.rotation, b, this.mix);
    }
  }

  private List<Collider> AttachBoundingBoxRagdollColliders(Bone b)
  {
    List<Collider> colliderList = new List<Collider>();
    GameObject gameObject = this.boneTable[b].gameObject;
    Skin skin = this.skeleton.Skin ?? this.skeleton.Data.DefaultSkin;
    List<Attachment> attachments = new List<Attachment>();
    foreach (Spine.Slot slot in this.skeleton.Slots)
    {
      if (slot.Bone == b)
      {
        skin.FindAttachmentsForSlot(this.skeleton.Slots.IndexOf(slot), attachments);
        foreach (Attachment attachment in attachments)
        {
          if (attachment is BoundingBoxAttachment boundingBox && attachment.Name.ToLower().Contains("ragdoll"))
          {
            BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
            Bounds boundingBoxBounds = SkeletonUtility.GetBoundingBoxBounds(boundingBox, this.thickness);
            boxCollider.center = boundingBoxBounds.center;
            boxCollider.size = boundingBoxBounds.size;
            colliderList.Add((Collider) boxCollider);
          }
        }
      }
    }
    return colliderList;
  }

  private static float GetPropagatedRotation(Bone b)
  {
    Bone parent = b.Parent;
    float appliedRotation = b.AppliedRotation;
    for (; parent != null; parent = parent.parent)
      appliedRotation += parent.AppliedRotation;
    return appliedRotation;
  }

  public class LayerFieldAttribute : PropertyAttribute
  {
  }
}
