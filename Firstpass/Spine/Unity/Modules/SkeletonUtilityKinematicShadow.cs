// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Modules.SkeletonUtilityKinematicShadow
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Modules;

public class SkeletonUtilityKinematicShadow : MonoBehaviour
{
  [Tooltip("If checked, the hinge chain can inherit your root transform's velocity or position/rotation changes.")]
  public bool detachedShadow;
  public Transform parent;
  public bool hideShadow = true;
  public SkeletonUtilityKinematicShadow.PhysicsSystem physicsSystem = SkeletonUtilityKinematicShadow.PhysicsSystem.Physics3D;
  private GameObject shadowRoot;
  private readonly List<SkeletonUtilityKinematicShadow.TransformPair> shadowTable = new List<SkeletonUtilityKinematicShadow.TransformPair>();

  private void Start()
  {
    this.shadowRoot = UnityEngine.Object.Instantiate<GameObject>(this.gameObject);
    UnityEngine.Object.Destroy((UnityEngine.Object) this.shadowRoot.GetComponent<SkeletonUtilityKinematicShadow>());
    Transform transform = this.shadowRoot.transform;
    transform.position = this.transform.position;
    transform.rotation = this.transform.rotation;
    float num = Vector3.Distance(this.transform.position, this.transform.TransformPoint(Vector3.right));
    transform.localScale = Vector3.one;
    if (!this.detachedShadow)
      transform.parent = !((UnityEngine.Object) this.parent == (UnityEngine.Object) null) ? this.parent : this.transform.root;
    if (this.hideShadow)
      this.shadowRoot.hideFlags = HideFlags.HideInHierarchy;
    foreach (Joint componentsInChild in this.shadowRoot.GetComponentsInChildren<Joint>())
      componentsInChild.connectedAnchor *= num;
    SkeletonUtilityBone[] componentsInChildren1 = this.GetComponentsInChildren<SkeletonUtilityBone>();
    SkeletonUtilityBone[] componentsInChildren2 = this.shadowRoot.GetComponentsInChildren<SkeletonUtilityBone>();
    foreach (SkeletonUtilityBone skeletonUtilityBone1 in componentsInChildren1)
    {
      if (!((UnityEngine.Object) skeletonUtilityBone1.gameObject == (UnityEngine.Object) this.gameObject))
      {
        System.Type type = this.physicsSystem == SkeletonUtilityKinematicShadow.PhysicsSystem.Physics2D ? typeof (Rigidbody2D) : typeof (Rigidbody);
        foreach (SkeletonUtilityBone skeletonUtilityBone2 in componentsInChildren2)
        {
          if ((UnityEngine.Object) skeletonUtilityBone2.GetComponent(type) != (UnityEngine.Object) null && skeletonUtilityBone2.boneName == skeletonUtilityBone1.boneName)
          {
            this.shadowTable.Add(new SkeletonUtilityKinematicShadow.TransformPair()
            {
              dest = skeletonUtilityBone1.transform,
              src = skeletonUtilityBone2.transform
            });
            break;
          }
        }
      }
    }
    SkeletonUtilityKinematicShadow.DestroyComponents((Component[]) componentsInChildren2);
    SkeletonUtilityKinematicShadow.DestroyComponents((Component[]) this.GetComponentsInChildren<Joint>());
    SkeletonUtilityKinematicShadow.DestroyComponents((Component[]) this.GetComponentsInChildren<Rigidbody>());
    SkeletonUtilityKinematicShadow.DestroyComponents((Component[]) this.GetComponentsInChildren<Collider>());
  }

  private static void DestroyComponents(Component[] components)
  {
    int index = 0;
    for (int length = components.Length; index < length; ++index)
      UnityEngine.Object.Destroy((UnityEngine.Object) components[index]);
  }

  private void FixedUpdate()
  {
    if (this.physicsSystem == SkeletonUtilityKinematicShadow.PhysicsSystem.Physics2D)
    {
      Rigidbody2D component = this.shadowRoot.GetComponent<Rigidbody2D>();
      component.MovePosition((Vector2) this.transform.position);
      component.MoveRotation(this.transform.rotation.eulerAngles.z);
    }
    else
    {
      Rigidbody component = this.shadowRoot.GetComponent<Rigidbody>();
      component.MovePosition(this.transform.position);
      component.MoveRotation(this.transform.rotation);
    }
    int index = 0;
    for (int count = this.shadowTable.Count; index < count; ++index)
    {
      SkeletonUtilityKinematicShadow.TransformPair transformPair = this.shadowTable[index];
      transformPair.dest.localPosition = transformPair.src.localPosition;
      transformPair.dest.localRotation = transformPair.src.localRotation;
    }
  }

  private struct TransformPair
  {
    public Transform dest;
    public Transform src;
  }

  public enum PhysicsSystem
  {
    Physics2D,
    Physics3D,
  }
}
