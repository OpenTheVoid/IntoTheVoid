// Decompiled with JetBrains decompiler
// Type: Exploder.PostprocessExplode
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Exploder;

internal class PostprocessExplode(Core Core) : Postprocess(Core)
{
  public override TaskType Type => TaskType.PostprocessExplode;

  public override void Init()
  {
    base.Init();
    if (!this.core.splitMeshIslands)
      this.core.postList = new List<MeshObject>((IEnumerable<MeshObject>) this.core.meshSet);
    int count = this.core.postList.Count;
    if (count == 0)
      return;
    FragmentPool.Instance.Reset(this.core.parameters);
    this.core.pool = FragmentPool.Instance.GetAvailableFragments(count);
    if (this.core.parameters.Callback == null)
      return;
    this.core.parameters.Callback((float) this.Watch.ElapsedMilliseconds, ExploderObject.ExplosionState.ExplosionStarted);
  }

  public override bool Run(float frameBudget)
  {
    int count = this.core.pool.Count;
    while (this.core.poolIdx < count)
    {
      Fragment fragment = this.core.pool[this.core.poolIdx];
      MeshObject post = this.core.postList[this.core.poolIdx];
      ++this.core.poolIdx;
      if ((bool) (Object) post.original)
      {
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
        if ((Object) post.original != (Object) this.core.parameters.ExploderGameObject)
        {
          ExploderUtils.SetActiveRecursively(post.original, false);
        }
        else
        {
          ExploderUtils.EnableCollider(post.original, false);
          ExploderUtils.SetVisible(post.original, false);
        }
        if ((bool) (Object) post.skinnedOriginal && (Object) post.skinnedOriginal != (Object) this.core.parameters.ExploderGameObject)
        {
          ExploderUtils.SetActiveRecursively(post.skinnedOriginal, false);
        }
        else
        {
          ExploderUtils.EnableCollider(post.skinnedOriginal, false);
          ExploderUtils.SetVisible(post.skinnedOriginal, false);
        }
        if ((bool) (Object) post.skinnedOriginal && (bool) (Object) post.bakeObject)
          Object.DestroyObject((Object) post.bakeObject, 1f);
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
        fragment.Explode(this.core.parameters);
        float force = this.core.parameters.Force;
        if ((bool) (Object) post.option && post.option.UseLocalForce)
          force = post.option.Force;
        fragment.ApplyExplosion(post.transform, post.mesh.centroid, force, post.original, this.core.parameters);
        if ((double) this.Watch.ElapsedMilliseconds > (double) frameBudget)
          return false;
      }
    }
    if (this.core.parameters.DestroyOriginalObject)
    {
      foreach (MeshObject post in this.core.postList)
      {
        if ((bool) (Object) post.original && !(bool) (Object) post.original.GetComponent<Fragment>())
          Object.Destroy((Object) post.original);
        if ((bool) (Object) post.skinnedOriginal)
          Object.Destroy((Object) post.skinnedOriginal);
      }
    }
    if (this.core.parameters.ExplodeSelf && !this.core.parameters.DestroyOriginalObject)
      ExploderUtils.SetActiveRecursively(this.core.parameters.ExploderGameObject, false);
    if (this.core.parameters.HideSelf)
      ExploderUtils.SetActiveRecursively(this.core.parameters.ExploderGameObject, false);
    this.Watch.Stop();
    return true;
  }
}
