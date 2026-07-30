// Decompiled with JetBrains decompiler
// Type: BezierLaser
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (LineRenderer))]
public class BezierLaser : MonoBehaviour
{
  [SerializeField]
  private float speed = 1f;
  [SerializeField]
  public Transform target;
  [SerializeField]
  private int nodeCount;
  public Transform[] points;
  [SerializeField]
  private Vector2 uvAnimationRate = new Vector2(1f, 0.0f);
  private LineRenderer _renderer;
  private Material mat;
  private Func<float, Vector3> bezier;
  private bool ok;
  private Vector2 _uvOffset = Vector2.zero;

  public void SetTarget(Transform target) => this.target = target;

  public void SetControlPointLocalPosition(int index, Vector3 pos)
  {
    if (index < 0 || index >= this.points.Length)
      return;
    this.points[index].localPosition = pos;
  }

  public void UpdatePoint()
  {
    Transform[] points = this.points;
    Transform transform = points[points.Length - 1];
    if (!((UnityEngine.Object) this.target != (UnityEngine.Object) null))
      return;
    transform.position = this.target.position;
  }

  private void Update()
  {
    this.UpdatePoint();
    this.UpdateRender();
  }

  private void set_vertex_count(int count) => this._renderer.positionCount = count;

  private void UpdateRender()
  {
    for (int index = 0; index <= this.nodeCount; ++index)
    {
      Vector3 position = this.bezier((float) index / (float) this.nodeCount);
      this._renderer.SetPosition(index, position);
    }
  }

  private void Awake()
  {
    Transform transform = this.transform.Find("points");
    this.points = new Transform[transform.childCount];
    for (int index = 0; index < transform.childCount; ++index)
      this.points[index] = transform.GetChild(index);
    if (this.points.Length == 3)
      this.bezier = new Func<float, Vector3>(this.bezier2);
    else if (this.points.Length == 4)
    {
      this.bezier = new Func<float, Vector3>(this.bezier3);
    }
    else
    {
      if (this.points.Length != 5)
        throw new Exception("points.Length must be 3, 4 or 5");
      this.bezier = new Func<float, Vector3>(this.bezier4);
    }
    this._renderer = this.GetComponent<LineRenderer>();
    this.mat = this._renderer.material;
    if (!((UnityEngine.Object) this._renderer != (UnityEngine.Object) null) || !((UnityEngine.Object) this.mat != (UnityEngine.Object) null))
      return;
    this.ok = true;
  }

  private void Start()
  {
    this._renderer = this.gameObject.GetComponent<LineRenderer>();
    this.set_vertex_count(this.nodeCount + 1);
  }

  private void LateUpdate()
  {
    if (!this.ok)
      return;
    this._uvOffset += this.uvAnimationRate * Time.deltaTime;
    this.mat.mainTextureOffset = this._uvOffset;
  }

  public Vector3 bezier2(float t)
  {
    Vector3 position1 = this.points[0].position;
    Vector3 position2 = this.points[1].position;
    Vector3 position3 = this.points[2].position;
    Vector3 vector3_1 = position1 + (position2 - position1) * t;
    Vector3 vector3_2 = position2 + (position3 - position2) * t;
    return vector3_1 + (vector3_2 - vector3_1) * t;
  }

  private Vector3 bezier3(float t)
  {
    Vector3 position1 = this.points[0].position;
    Vector3 position2 = this.points[1].position;
    Vector3 position3 = this.points[2].position;
    Vector3 position4 = this.points[3].position;
    Vector3 vector3_1 = position1 + (position2 - position1) * t;
    Vector3 vector3_2 = position2 + (position3 - position2) * t;
    Vector3 vector3_3 = position3 + (position4 - position3) * t;
    Vector3 vector3_4 = vector3_1 + (vector3_2 - vector3_1) * t;
    Vector3 vector3_5 = vector3_2 + (vector3_3 - vector3_2) * t;
    return vector3_4 + (vector3_5 - vector3_4) * t;
  }

  private Vector3 bezier4(float t)
  {
    Vector3 position1 = this.points[0].position;
    Vector3 position2 = this.points[1].position;
    Vector3 position3 = this.points[2].position;
    Vector3 position4 = this.points[3].position;
    Vector3 position5 = this.points[4].position;
    Vector3 vector3_1 = position1 + (position2 - position1) * t;
    Vector3 vector3_2 = position2 + (position3 - position2) * t;
    Vector3 vector3_3 = position3 + (position4 - position3) * t;
    Vector3 vector3_4 = position4 + (position5 - position4) * t;
    Vector3 vector3_5 = vector3_1 + (vector3_2 - vector3_1) * t;
    Vector3 vector3_6 = vector3_2 + (vector3_3 - vector3_2) * t;
    Vector3 vector3_7 = vector3_3 + (vector3_4 - vector3_3) * t;
    return vector3_5 + (vector3_6 - vector3_5) * t;
  }
}
