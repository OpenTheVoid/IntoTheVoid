// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.ItemAssist.Tracer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.ItemAssist;

public class Tracer : MonoBehaviour
{
  [Tooltip("How long until the tracer is destroyed.")]
  public float m_VisibleTime;
  [Tooltip("distance per frame tracer effect moves.")]
  public float speed = 100f;
  [Tooltip("Length of tracer.")]
  public float length = 0.3f;
  [Tooltip("Max distance tracer will go if no hits.")]
  public float maxDistance = 100f;
  [Tooltip("Scale tracer from start to Max Distance. Use 0 to 1 for Time.")]
  public AnimationCurve scaleOverDistance;
  [Tooltip("Optional trail effect behind the tracer.")]
  public Tracer trail;
  [Tooltip("Flip tracer direction")]
  public bool flip;
  private Transform m_Transform;
  private LineRenderer m_LineRenderer;
  private Vector3 startPoint;
  private Vector3 endPoint;
  private float visibleTime;
  private float widthMultiplier;
  private float currentPosition;

  private void Awake()
  {
    this.m_Transform = this.transform;
    this.m_LineRenderer = this.GetComponent<LineRenderer>();
    this.widthMultiplier = this.m_LineRenderer.widthMultiplier;
  }

  public void Initialize(Vector3 hitPoint)
  {
    this.startPoint = this.m_Transform.position;
    this.endPoint = hitPoint;
    this.currentPosition = 0.0f;
    this.m_LineRenderer.widthMultiplier = this.widthMultiplier;
    SchedulerBase.Schedule(this.m_VisibleTime, new Action(this.DestroyObject));
    if (!(bool) (UnityEngine.Object) this.trail)
      return;
    ObjectPoolBase.Instantiate(this.trail.gameObject, this.transform.position, this.transform.rotation).GetComponent<Tracer>().Initialize(hitPoint);
  }

  private void Update()
  {
    this.currentPosition += this.speed * Time.deltaTime;
    float num = Vector3.Distance(this.m_Transform.position, this.endPoint);
    this.m_LineRenderer.SetPosition(this.flip ? 0 : 2, Vector3.Lerp(this.m_Transform.position, this.endPoint, this.currentPosition / num));
    Vector3 vector3 = (this.endPoint - this.m_Transform.position).normalized * -this.length;
    this.m_LineRenderer.SetPosition(this.flip ? 2 : 0, (double) this.currentPosition - (double) this.length > (double) this.length ? Vector3.Lerp(this.m_Transform.position + vector3, this.endPoint, (this.currentPosition - this.length) / num) : this.m_Transform.position);
    this.m_LineRenderer.SetPosition(1, Vector3.Lerp(this.m_LineRenderer.GetPosition(0), this.m_LineRenderer.GetPosition(2), this.flip ? 0.25f : 0.75f));
    this.m_LineRenderer.widthMultiplier = this.widthMultiplier * this.scaleOverDistance.Evaluate(Vector3.Distance(this.m_Transform.position, this.m_LineRenderer.GetPosition(0)) / this.maxDistance);
  }

  private void DestroyObject() => ObjectPoolBase.Destroy(this.gameObject);
}
