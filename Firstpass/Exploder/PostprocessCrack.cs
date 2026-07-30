// Decompiled with JetBrains decompiler
// Type: Exploder.PostprocessCrack
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Exploder;

internal class PostprocessCrack(Core Core) : Postprocess(Core)
{
  private CrackedObject crackedObject;

  public override TaskType Type => TaskType.PostprocessCrack;

  public override void Init()
  {
    base.Init();
    FragmentPool.Instance.ResetTransform();
    FragmentPool.Instance.Reset(this.core.parameters);
    this.crackedObject = (CrackedObject) null;
    if (this.core.meshSet.Count <= 0)
      return;
    if (!this.core.splitMeshIslands)
      this.core.postList = new List<MeshObject>((IEnumerable<MeshObject>) this.core.meshSet);
    this.crackedObject = this.core.crackManager.Create((bool) (Object) this.core.postList[0].skinnedOriginal ? this.core.postList[0].skinnedOriginal : this.core.postList[0].original, this.core.parameters);
    this.crackedObject.pool = FragmentPool.Instance.GetAvailableFragments(this.core.postList.Count);
  }

  public override bool Run(float frameBudget)
  {
    if (this.crackedObject == null)
      return true;
    int count = this.crackedObject.pool.Count;
    while (this.core.poolIdx < count)
    {
      Fragment fragment = this.crackedObject.pool[this.core.poolIdx];
      MeshObject post = this.core.postList[this.core.poolIdx];
      ++this.core.poolIdx;
      if ((bool) (Object) post.original)
      {
        ExploderUtils.SetActiveRecursively(fragment.gameObject, false);
        Mesh unityMesh = post.mesh.ToUnityMesh();
        fragment.AssignMesh(unityMesh);
        if ((bool) (Object) post.option && (bool) (Object) post.option.FragmentMaterial)
          fragment.meshRenderer.sharedMaterial = post.option.FragmentMaterial;
        else if ((Object) this.core.parameters.FragmentOptions.FragmentMaterial != (Object) null)
          fragment.meshRenderer.sharedMaterial = this.core.parameters.FragmentOptions.FragmentMaterial;
        else
          fragment.meshRenderer.sharedMaterial = post.material;
        unityMesh.RecalculateBounds();
        Transform parent = fragment.transform.parent;
        fragment.transform.parent = post.parent;
        fragment.transform.position = post.position;
        fragment.transform.rotation = post.rotation;
        fragment.transform.localScale = post.localScale;
        fragment.transform.parent = (Transform) null;
        fragment.transform.parent = parent;
        fragment.Cracked = true;
        bool flag = (bool) (Object) post.option && post.option.Plane2D;
        bool use2Dcollision = this.core.parameters.Use2DCollision;
        if (!this.core.parameters.FragmentOptions.DisableColliders)
        {
          if (this.core.parameters.FragmentOptions.MeshColliders && !use2Dcollision)
          {
            if (!flag)
              fragment.meshCollider.sharedMesh = unityMesh;
          }
          else if (this.core.parameters.Use2DCollision)
          {
            MeshUtils.GeneratePolygonCollider(fragment.polygonCollider2D, unityMesh);
          }
          else
          {
            BoxCollider boxCollider1 = fragment.boxCollider;
            Bounds bounds = unityMesh.bounds;
            Vector3 center = bounds.center;
            boxCollider1.center = center;
            BoxCollider boxCollider2 = fragment.boxCollider;
            bounds = unityMesh.bounds;
            Vector3 extents = bounds.extents;
            boxCollider2.size = extents;
          }
        }
        float force = this.core.parameters.Force;
        if ((bool) (Object) post.option && post.option.UseLocalForce)
          force = post.option.Force;
        fragment.ApplyExplosion(post.transform, post.mesh.centroid, force, post.original, this.core.parameters);
        if ((double) this.Watch.ElapsedMilliseconds > (double) frameBudget)
          return false;
      }
    }
    this.crackedObject.CalculateFractureGrid();
    this.Watch.Stop();
    return true;
  }
}
