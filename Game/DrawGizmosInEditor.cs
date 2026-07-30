// Decompiled with JetBrains decompiler
// Type: DrawGizmosInEditor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class DrawGizmosInEditor : MonoBehaviour
{
  public bool drawOnSelected;
  public Vector3 offset = Vector3.zero;
  public Quaternion rotation = Quaternion.identity;
  public Vector3 scale = Vector3.one;
  [SerializeField]
  private DrawGizmosInEditor.DrawMeshGizmos[] drawMeshGizmos;

  public void OnDrawGizmos()
  {
    if (this.drawOnSelected || LinqExtensions.IsNullOrEmpty<DrawGizmosInEditor.DrawMeshGizmos>((IList<DrawGizmosInEditor.DrawMeshGizmos>) this.drawMeshGizmos))
      return;
    foreach (DrawGizmosInEditor.DrawMeshGizmos drawMeshGizmo in this.drawMeshGizmos)
    {
      Vector3 position = this.transform.position + this.offset + drawMeshGizmo.offset;
      Quaternion rotation = drawMeshGizmo.rotation * this.rotation * this.transform.rotation;
      Vector3 scale = new Vector3(this.transform.localScale.x * this.scale.x * drawMeshGizmo.scale.x, this.transform.localScale.y * this.scale.y * drawMeshGizmo.scale.y, this.transform.localScale.z * this.scale.z * drawMeshGizmo.scale.z);
      Gizmos.DrawMesh(drawMeshGizmo.mesh, position, rotation, scale);
    }
  }

  public void OnDrawGizmosSelected()
  {
    if (!this.drawOnSelected || LinqExtensions.IsNullOrEmpty<DrawGizmosInEditor.DrawMeshGizmos>((IList<DrawGizmosInEditor.DrawMeshGizmos>) this.drawMeshGizmos))
      return;
    foreach (DrawGizmosInEditor.DrawMeshGizmos drawMeshGizmo in this.drawMeshGizmos)
    {
      Vector3 position = this.transform.position + this.offset + drawMeshGizmo.offset;
      Quaternion rotation = drawMeshGizmo.rotation * this.rotation * this.transform.rotation;
      Vector3 scale = new Vector3(this.transform.localScale.x * this.scale.x * drawMeshGizmo.scale.x, this.transform.localScale.y * this.scale.y * drawMeshGizmo.scale.y, this.transform.localScale.z * this.scale.z * drawMeshGizmo.scale.z);
      Gizmos.DrawMesh(drawMeshGizmo.mesh, position, rotation, scale);
    }
  }

  [Serializable]
  private class DrawMeshGizmos
  {
    public Mesh mesh;
    public Vector3 offset = Vector3.zero;
    public Quaternion rotation = Quaternion.identity;
    public Vector3 scale = Vector3.one;
  }
}
