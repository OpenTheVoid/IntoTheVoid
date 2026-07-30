// Decompiled with JetBrains decompiler
// Type: Exploder.CrackedObject
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

#nullable disable
namespace Exploder;

internal class CrackedObject
{
  public List<Fragment> pool;
  private readonly Stopwatch watch;
  private readonly Quaternion initRot;
  private readonly Vector3 initPos;
  private readonly GameObject originalObject;
  private readonly ExploderParams parameters;
  private readonly FractureGrid fractureGrid;

  public CrackedObject(GameObject originalObject, ExploderParams parameters)
  {
    this.originalObject = originalObject;
    this.parameters = parameters;
    this.fractureGrid = new FractureGrid(this);
    this.initPos = originalObject.transform.position;
    this.initRot = originalObject.transform.rotation;
    this.watch = new Stopwatch();
  }

  public void CalculateFractureGrid() => this.fractureGrid.CreateGrid();

  public long Explode()
  {
    int count = this.pool.Count;
    int index = 0;
    if (count == 0)
      return 0;
    this.watch.Start();
    if (this.parameters.Callback != null)
      this.parameters.Callback(0.0f, ExploderObject.ExplosionState.ExplosionStarted);
    Vector3 vector3 = Vector3.zero;
    Quaternion quaternion = Quaternion.identity;
    if ((bool) (Object) this.originalObject)
    {
      vector3 = this.originalObject.transform.position - this.initPos;
      quaternion = this.originalObject.transform.rotation * Quaternion.Inverse(this.initRot);
    }
    while (index < count)
    {
      Fragment fragment = this.pool[index];
      ++index;
      if ((Object) this.originalObject != (Object) this.parameters.ExploderGameObject)
      {
        ExploderUtils.SetActiveRecursively(this.originalObject, false);
      }
      else
      {
        ExploderUtils.EnableCollider(this.originalObject, false);
        ExploderUtils.SetVisible(this.originalObject, false);
      }
      fragment.transform.position += vector3;
      fragment.transform.rotation *= quaternion;
      fragment.Explode(this.parameters);
    }
    if (this.parameters.DestroyOriginalObject && (bool) (Object) this.originalObject && !(bool) (Object) this.originalObject.GetComponent<Fragment>())
      Object.Destroy((Object) this.originalObject);
    if (this.parameters.ExplodeSelf && !this.parameters.DestroyOriginalObject)
      ExploderUtils.SetActiveRecursively(this.parameters.ExploderGameObject, false);
    if (this.parameters.HideSelf)
      ExploderUtils.SetActiveRecursively(this.parameters.ExploderGameObject, false);
    this.watch.Stop();
    return this.watch.ElapsedMilliseconds;
  }

  public long ExplodePartial(
    GameObject gameObject,
    Vector3 shotDir,
    Vector3 hitPosition,
    float bulletSize)
  {
    int count = this.pool.Count;
    int index = 0;
    if (count == 0)
      return 0;
    this.watch.Start();
    if (this.parameters.Callback != null)
      this.parameters.Callback(0.0f, ExploderObject.ExplosionState.ExplosionStarted);
    Vector3 zero = Vector3.zero;
    Quaternion identity = Quaternion.identity;
    if ((bool) (Object) this.originalObject)
    {
      Vector3 vector3 = this.originalObject.transform.position - this.initPos;
      Quaternion quaternion = this.originalObject.transform.rotation * Quaternion.Inverse(this.initRot);
    }
    CombineInstance[] combine = new CombineInstance[count];
    for (; index < count; ++index)
    {
      Fragment fragment = this.pool[index];
      combine[index].mesh = fragment.meshFilter.sharedMesh;
      combine[index].transform = fragment.transform.localToWorldMatrix;
    }
    Mesh mesh = new Mesh();
    mesh.CombineMeshes(combine, true, false);
    this.originalObject.GetComponent<MeshFilter>().mesh = mesh;
    this.watch.Stop();
    return this.watch.ElapsedMilliseconds;
  }
}
