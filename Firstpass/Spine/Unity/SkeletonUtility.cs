// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SkeletonUtility
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

[ExecuteAlways]
[RequireComponent(typeof (ISkeletonAnimation))]
public sealed class SkeletonUtility : MonoBehaviour
{
  public Transform boneRoot;
  [HideInInspector]
  public SkeletonRenderer skeletonRenderer;
  [HideInInspector]
  public ISkeletonAnimation skeletonAnimation;
  [NonSerialized]
  public List<SkeletonUtilityBone> boneComponents = new List<SkeletonUtilityBone>();
  [NonSerialized]
  public List<SkeletonUtilityConstraint> constraintComponents = new List<SkeletonUtilityConstraint>();
  private bool hasOverrideBones;
  private bool hasConstraints;
  private bool needToReprocessBones;

  public static PolygonCollider2D AddBoundingBoxGameObject(
    Skeleton skeleton,
    string skinName,
    string slotName,
    string attachmentName,
    Transform parent,
    bool isTrigger = true)
  {
    Skin skin = string.IsNullOrEmpty(skinName) ? skeleton.data.defaultSkin : skeleton.data.FindSkin(skinName);
    if (skin == null)
    {
      Debug.LogError((object) $"Skin {skinName} not found!");
      return (PolygonCollider2D) null;
    }
    Attachment attachment = skin.GetAttachment(skeleton.FindSlotIndex(slotName), attachmentName);
    if (attachment == null)
    {
      Debug.LogFormat("Attachment in slot '{0}' named '{1}' not found in skin '{2}'.", new object[3]
      {
        (object) slotName,
        (object) attachmentName,
        (object) skin.name
      });
      return (PolygonCollider2D) null;
    }
    if (attachment is BoundingBoxAttachment box)
    {
      Spine.Slot slot = skeleton.FindSlot(slotName);
      return SkeletonUtility.AddBoundingBoxGameObject(box.Name, box, slot, parent, isTrigger);
    }
    Debug.LogFormat("Attachment '{0}' was not a Bounding Box.", new object[1]
    {
      (object) attachmentName
    });
    return (PolygonCollider2D) null;
  }

  public static PolygonCollider2D AddBoundingBoxGameObject(
    string name,
    BoundingBoxAttachment box,
    Spine.Slot slot,
    Transform parent,
    bool isTrigger = true)
  {
    GameObject gameObject = new GameObject("[BoundingBox]" + (string.IsNullOrEmpty(name) ? box.Name : name));
    Transform transform = gameObject.transform;
    transform.parent = parent;
    transform.localPosition = Vector3.zero;
    transform.localRotation = Quaternion.identity;
    transform.localScale = Vector3.one;
    return SkeletonUtility.AddBoundingBoxAsComponent(box, slot, gameObject, isTrigger);
  }

  public static PolygonCollider2D AddBoundingBoxAsComponent(
    BoundingBoxAttachment box,
    Spine.Slot slot,
    GameObject gameObject,
    bool isTrigger = true)
  {
    if (box == null)
      return (PolygonCollider2D) null;
    PolygonCollider2D collider = gameObject.AddComponent<PolygonCollider2D>();
    collider.isTrigger = isTrigger;
    SkeletonUtility.SetColliderPointsLocal(collider, slot, box);
    return collider;
  }

  public static void SetColliderPointsLocal(
    PolygonCollider2D collider,
    Spine.Slot slot,
    BoundingBoxAttachment box)
  {
    if (box == null)
      return;
    if (box.IsWeighted())
      Debug.LogWarning((object) "UnityEngine.PolygonCollider2D does not support weighted or animated points. Collider points will not be animated and may have incorrect orientation. If you want to use it as a collider, please remove weights and animations from the bounding box in Spine editor.");
    Vector2[] localVertices = box.GetLocalVertices(slot, (Vector2[]) null);
    collider.SetPath(0, localVertices);
  }

  public static Bounds GetBoundingBoxBounds(BoundingBoxAttachment boundingBox, float depth = 0.0f)
  {
    float[] vertices = boundingBox.Vertices;
    int length = vertices.Length;
    Bounds boundingBoxBounds = new Bounds();
    boundingBoxBounds.center = new Vector3(vertices[0], vertices[1], 0.0f);
    for (int index = 2; index < length; index += 2)
      boundingBoxBounds.Encapsulate(new Vector3(vertices[index], vertices[index + 1], 0.0f));
    Vector3 size = boundingBoxBounds.size with { z = depth };
    boundingBoxBounds.size = size;
    return boundingBoxBounds;
  }

  public static Rigidbody2D AddBoneRigidbody2D(
    GameObject gameObject,
    bool isKinematic = true,
    float gravityScale = 0.0f)
  {
    Rigidbody2D rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
    if ((UnityEngine.Object) rigidbody2D == (UnityEngine.Object) null)
    {
      rigidbody2D = gameObject.AddComponent<Rigidbody2D>();
      rigidbody2D.isKinematic = isKinematic;
      rigidbody2D.gravityScale = gravityScale;
    }
    return rigidbody2D;
  }

  public event SkeletonUtility.SkeletonUtilityDelegate OnReset;

  private void Update()
  {
    Skeleton skeleton = this.skeletonRenderer.skeleton;
    if (skeleton == null || !((UnityEngine.Object) this.boneRoot != (UnityEngine.Object) null))
      return;
    this.boneRoot.localScale = new Vector3(skeleton.scaleX, skeleton.scaleY, 1f);
  }

  public void ResubscribeEvents()
  {
    this.OnDisable();
    this.OnEnable();
  }

  private void OnEnable()
  {
    if ((UnityEngine.Object) this.skeletonRenderer == (UnityEngine.Object) null)
      this.skeletonRenderer = this.GetComponent<SkeletonRenderer>();
    if (this.skeletonAnimation == null)
      this.skeletonAnimation = this.GetComponent(typeof (ISkeletonAnimation)) as ISkeletonAnimation;
    this.skeletonRenderer.OnRebuild -= new SkeletonRenderer.SkeletonRendererDelegate(this.HandleRendererReset);
    this.skeletonRenderer.OnRebuild += new SkeletonRenderer.SkeletonRendererDelegate(this.HandleRendererReset);
    if (this.skeletonAnimation != null)
    {
      this.skeletonAnimation.UpdateLocal -= new UpdateBonesDelegate(this.UpdateLocal);
      this.skeletonAnimation.UpdateLocal += new UpdateBonesDelegate(this.UpdateLocal);
    }
    this.CollectBones();
  }

  private void Start() => this.CollectBones();

  private void OnDisable()
  {
    this.skeletonRenderer.OnRebuild -= new SkeletonRenderer.SkeletonRendererDelegate(this.HandleRendererReset);
    if (this.skeletonAnimation == null)
      return;
    this.skeletonAnimation.UpdateLocal -= new UpdateBonesDelegate(this.UpdateLocal);
    this.skeletonAnimation.UpdateWorld -= new UpdateBonesDelegate(this.UpdateWorld);
    this.skeletonAnimation.UpdateComplete -= new UpdateBonesDelegate(this.UpdateComplete);
  }

  private void HandleRendererReset(SkeletonRenderer r)
  {
    if (this.OnReset != null)
      this.OnReset();
    this.CollectBones();
  }

  public void RegisterBone(SkeletonUtilityBone bone)
  {
    if (this.boneComponents.Contains(bone))
      return;
    this.boneComponents.Add(bone);
    this.needToReprocessBones = true;
  }

  public void UnregisterBone(SkeletonUtilityBone bone) => this.boneComponents.Remove(bone);

  public void RegisterConstraint(SkeletonUtilityConstraint constraint)
  {
    if (this.constraintComponents.Contains(constraint))
      return;
    this.constraintComponents.Add(constraint);
    this.needToReprocessBones = true;
  }

  public void UnregisterConstraint(SkeletonUtilityConstraint constraint)
  {
    this.constraintComponents.Remove(constraint);
  }

  public void CollectBones()
  {
    Skeleton skeleton = this.skeletonRenderer.skeleton;
    if (skeleton == null)
      return;
    if ((UnityEngine.Object) this.boneRoot != (UnityEngine.Object) null)
    {
      List<object> objectList = new List<object>();
      ExposedList<IkConstraint> ikConstraints = skeleton.IkConstraints;
      int index1 = 0;
      for (int count = ikConstraints.Count; index1 < count; ++index1)
        objectList.Add((object) ikConstraints.Items[index1].target);
      ExposedList<TransformConstraint> transformConstraints = skeleton.TransformConstraints;
      int index2 = 0;
      for (int count = transformConstraints.Count; index2 < count; ++index2)
        objectList.Add((object) transformConstraints.Items[index2].target);
      List<SkeletonUtilityBone> boneComponents = this.boneComponents;
      int index3 = 0;
      for (int count = boneComponents.Count; index3 < count; ++index3)
      {
        SkeletonUtilityBone skeletonUtilityBone = boneComponents[index3];
        if (skeletonUtilityBone.bone != null)
        {
          this.hasOverrideBones |= skeletonUtilityBone.mode == SkeletonUtilityBone.Mode.Override;
          this.hasConstraints |= objectList.Contains((object) skeletonUtilityBone.bone);
        }
      }
      this.hasConstraints |= this.constraintComponents.Count > 0;
      if (this.skeletonAnimation != null)
      {
        this.skeletonAnimation.UpdateWorld -= new UpdateBonesDelegate(this.UpdateWorld);
        this.skeletonAnimation.UpdateComplete -= new UpdateBonesDelegate(this.UpdateComplete);
        if (this.hasOverrideBones || this.hasConstraints)
          this.skeletonAnimation.UpdateWorld += new UpdateBonesDelegate(this.UpdateWorld);
        if (this.hasConstraints)
          this.skeletonAnimation.UpdateComplete += new UpdateBonesDelegate(this.UpdateComplete);
      }
      this.needToReprocessBones = false;
    }
    else
    {
      this.boneComponents.Clear();
      this.constraintComponents.Clear();
    }
  }

  private void UpdateLocal(ISkeletonAnimation anim)
  {
    if (this.needToReprocessBones)
      this.CollectBones();
    List<SkeletonUtilityBone> boneComponents = this.boneComponents;
    if (boneComponents == null)
      return;
    int index = 0;
    for (int count = boneComponents.Count; index < count; ++index)
      boneComponents[index].transformLerpComplete = false;
    this.UpdateAllBones(SkeletonUtilityBone.UpdatePhase.Local);
  }

  private void UpdateWorld(ISkeletonAnimation anim)
  {
    this.UpdateAllBones(SkeletonUtilityBone.UpdatePhase.World);
    int index = 0;
    for (int count = this.constraintComponents.Count; index < count; ++index)
      this.constraintComponents[index].DoUpdate();
  }

  private void UpdateComplete(ISkeletonAnimation anim)
  {
    this.UpdateAllBones(SkeletonUtilityBone.UpdatePhase.Complete);
  }

  private void UpdateAllBones(SkeletonUtilityBone.UpdatePhase phase)
  {
    if ((UnityEngine.Object) this.boneRoot == (UnityEngine.Object) null)
      this.CollectBones();
    List<SkeletonUtilityBone> boneComponents = this.boneComponents;
    if (boneComponents == null)
      return;
    int index = 0;
    for (int count = boneComponents.Count; index < count; ++index)
      boneComponents[index].DoUpdate(phase);
  }

  public Transform GetBoneRoot()
  {
    if ((UnityEngine.Object) this.boneRoot != (UnityEngine.Object) null)
      return this.boneRoot;
    this.boneRoot = new GameObject("SkeletonUtility-SkeletonRoot").transform;
    this.boneRoot.parent = this.transform;
    this.boneRoot.localPosition = Vector3.zero;
    this.boneRoot.localRotation = Quaternion.identity;
    this.boneRoot.localScale = Vector3.one;
    return this.boneRoot;
  }

  public GameObject SpawnRoot(SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca)
  {
    this.GetBoneRoot();
    GameObject gameObject = this.SpawnBone(this.skeletonRenderer.skeleton.RootBone, this.boneRoot, mode, pos, rot, sca);
    this.CollectBones();
    return gameObject;
  }

  public GameObject SpawnHierarchy(SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca)
  {
    this.GetBoneRoot();
    GameObject gameObject = this.SpawnBoneRecursively(this.skeletonRenderer.skeleton.RootBone, this.boneRoot, mode, pos, rot, sca);
    this.CollectBones();
    return gameObject;
  }

  public GameObject SpawnBoneRecursively(
    Bone bone,
    Transform parent,
    SkeletonUtilityBone.Mode mode,
    bool pos,
    bool rot,
    bool sca)
  {
    GameObject gameObject = this.SpawnBone(bone, parent, mode, pos, rot, sca);
    ExposedList<Bone> children = bone.Children;
    int index = 0;
    for (int count = children.Count; index < count; ++index)
      this.SpawnBoneRecursively(children.Items[index], gameObject.transform, mode, pos, rot, sca);
    return gameObject;
  }

  public GameObject SpawnBone(
    Bone bone,
    Transform parent,
    SkeletonUtilityBone.Mode mode,
    bool pos,
    bool rot,
    bool sca)
  {
    GameObject gameObject = new GameObject(bone.Data.Name);
    Transform transform = gameObject.transform;
    transform.parent = parent;
    SkeletonUtilityBone skeletonUtilityBone = gameObject.AddComponent<SkeletonUtilityBone>();
    skeletonUtilityBone.hierarchy = this;
    skeletonUtilityBone.position = pos;
    skeletonUtilityBone.rotation = rot;
    skeletonUtilityBone.scale = sca;
    skeletonUtilityBone.mode = mode;
    skeletonUtilityBone.zPosition = true;
    skeletonUtilityBone.Reset();
    skeletonUtilityBone.bone = bone;
    skeletonUtilityBone.boneName = bone.Data.Name;
    skeletonUtilityBone.valid = true;
    if (mode != SkeletonUtilityBone.Mode.Override)
      return gameObject;
    if (rot)
      transform.localRotation = Quaternion.Euler(0.0f, 0.0f, skeletonUtilityBone.bone.AppliedRotation);
    if (pos)
      transform.localPosition = new Vector3(skeletonUtilityBone.bone.X, skeletonUtilityBone.bone.Y, 0.0f);
    transform.localScale = new Vector3(skeletonUtilityBone.bone.scaleX, skeletonUtilityBone.bone.scaleY, 0.0f);
    return gameObject;
  }

  public delegate void SkeletonUtilityDelegate();
}
