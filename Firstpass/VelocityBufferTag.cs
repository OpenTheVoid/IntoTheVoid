// Decompiled with JetBrains decompiler
// Type: VelocityBufferTag
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[AddComponentMenu("Playdead/VelocityBufferTag")]
public class VelocityBufferTag : MonoBehaviour
{
  private static List<Vector3> temporaryVertexStorage = new List<Vector3>(512 /*0x0200*/);
  public static List<VelocityBufferTag> activeObjects = new List<VelocityBufferTag>(128 /*0x80*/);
  private Transform _transform;
  [HideInInspector]
  [NonSerialized]
  public SkinnedMeshRenderer meshSmr;
  [HideInInspector]
  [NonSerialized]
  public bool meshSmrActive;
  [HideInInspector]
  [NonSerialized]
  public Mesh mesh;
  [HideInInspector]
  [NonSerialized]
  public Matrix4x4 localToWorldPrev;
  [HideInInspector]
  [NonSerialized]
  public Matrix4x4 localToWorldCurr;
  private const int framesNotRenderedSleepThreshold = 60;
  private int framesNotRendered = 60;

  public bool rendering => this.framesNotRendered < 60;

  private void Reset()
  {
    this._transform = this.transform;
    SkinnedMeshRenderer component1 = this.GetComponent<SkinnedMeshRenderer>();
    if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) this.mesh == (UnityEngine.Object) null || !this.meshSmrActive)
      {
        this.mesh = new Mesh();
        this.mesh.hideFlags = HideFlags.HideAndDontSave;
      }
      this.meshSmrActive = true;
      this.meshSmr = component1;
    }
    else
    {
      MeshFilter component2 = this.GetComponent<MeshFilter>();
      this.mesh = !((UnityEngine.Object) component2 != (UnityEngine.Object) null) ? (Mesh) null : component2.sharedMesh;
      this.meshSmrActive = false;
      this.meshSmr = (SkinnedMeshRenderer) null;
    }
    this.framesNotRendered = 60;
  }

  private void Awake() => this.Reset();

  private void TagUpdate(bool restart)
  {
    if (this.meshSmrActive && (UnityEngine.Object) this.meshSmr == (UnityEngine.Object) null)
      this.Reset();
    if (this.meshSmrActive)
    {
      if (restart)
      {
        this.meshSmr.BakeMesh(this.mesh);
        this.mesh.GetVertices(VelocityBufferTag.temporaryVertexStorage);
        this.mesh.SetNormals(VelocityBufferTag.temporaryVertexStorage);
      }
      else
      {
        this.mesh.GetVertices(VelocityBufferTag.temporaryVertexStorage);
        this.meshSmr.BakeMesh(this.mesh);
        this.mesh.SetNormals(VelocityBufferTag.temporaryVertexStorage);
      }
    }
    if (restart)
    {
      this.localToWorldCurr = this._transform.localToWorldMatrix;
      this.localToWorldPrev = this.localToWorldCurr;
    }
    else
    {
      this.localToWorldPrev = this.localToWorldCurr;
      this.localToWorldCurr = this._transform.localToWorldMatrix;
    }
  }

  private void LateUpdate()
  {
    if (this.framesNotRendered >= 60)
      return;
    ++this.framesNotRendered;
    this.TagUpdate(false);
  }

  private void OnWillRenderObject()
  {
    if ((UnityEngine.Object) Camera.current != (UnityEngine.Object) Camera.main)
      return;
    if (this.framesNotRendered >= 60)
      this.TagUpdate(true);
    this.framesNotRendered = 0;
  }

  private void OnEnable() => VelocityBufferTag.activeObjects.Add(this);

  private void OnDisable()
  {
    VelocityBufferTag.activeObjects.Remove(this);
    this.framesNotRendered = 60;
  }
}
