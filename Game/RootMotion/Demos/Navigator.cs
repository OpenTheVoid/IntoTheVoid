// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.Navigator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.AI;

#nullable disable
namespace RootMotion.Demos;

[Serializable]
public class Navigator
{
  [Tooltip("Should this Navigator be actively seeking a path.")]
  public bool activeTargetSeeking;
  [Tooltip("Increase this value if the character starts running in a circle, not able to reach the corner because of a too large turning radius.")]
  public float cornerRadius = 0.5f;
  [Tooltip("Recalculate path if target position has moved by this distance from the position it was at when the path was originally calculated")]
  public float recalculateOnPathDistance = 1f;
  [Tooltip("Sample within this distance from sourcePosition.")]
  public float maxSampleDistance = 5f;
  [Tooltip("Interval of updating the path")]
  public float nextPathInterval = 3f;
  private Transform transform;
  private int cornerIndex;
  private Vector3[] corners = new Vector3[0];
  private NavMeshPath path;
  private Vector3 lastTargetPosition;
  private bool initiated;
  private float nextPathTime;

  public Vector3 normalizedDeltaPosition { get; private set; }

  public Navigator.State state { get; private set; }

  public void Initiate(Transform transform)
  {
    this.transform = transform;
    this.path = new NavMeshPath();
    this.initiated = true;
    this.cornerIndex = 0;
    this.corners = new Vector3[0];
    this.state = Navigator.State.Idle;
    this.lastTargetPosition = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
  }

  public void Update(Vector3 targetPosition)
  {
    if (!this.initiated)
    {
      Debug.LogError((object) "Trying to update an uninitiated Navigator.");
    }
    else
    {
      switch (this.state)
      {
        case Navigator.State.Idle:
          if (!this.activeTargetSeeking || (double) Time.time <= (double) this.nextPathTime)
            break;
          this.CalculatePath(targetPosition);
          break;
        case Navigator.State.Seeking:
          this.normalizedDeltaPosition = Vector3.zero;
          if (this.path.status == 0)
          {
            this.corners = this.path.corners;
            this.cornerIndex = 0;
            if (this.corners.Length == 0)
            {
              Debug.LogWarning((object) "Zero Corner Path", (UnityEngine.Object) this.transform);
              this.Stop();
            }
            else
              this.state = Navigator.State.OnPath;
          }
          if (this.path.status == (NavMeshPathStatus)1)
            Debug.LogWarning((object) "Path Partial", (UnityEngine.Object) this.transform);
          if (this.path.status != (NavMeshPathStatus)2)
            break;
          Debug.LogWarning((object) "Path Invalid", (UnityEngine.Object) this.transform);
          break;
        case Navigator.State.OnPath:
          if (this.activeTargetSeeking && (double) Time.time > (double) this.nextPathTime && (double) this.HorDistance(targetPosition, this.lastTargetPosition) > (double) this.recalculateOnPathDistance)
          {
            this.CalculatePath(targetPosition);
            break;
          }
          if (this.cornerIndex >= this.corners.Length)
            break;
          Vector3 vector3 = (this.corners[this.cornerIndex] - this.transform.position) with
          {
            y = 0.0f
          };
          double magnitude = (double) vector3.magnitude;
          this.normalizedDeltaPosition = magnitude <= 0.0 ? Vector3.zero : vector3 / vector3.magnitude;
          if (magnitude >= (double) this.cornerRadius)
            break;
          ++this.cornerIndex;
          if (this.cornerIndex < this.corners.Length)
            break;
          this.Stop();
          break;
      }
    }
  }

  private void CalculatePath(Vector3 targetPosition)
  {
    if (this.Find(targetPosition))
    {
      this.lastTargetPosition = targetPosition;
      this.state = Navigator.State.Seeking;
    }
    else
      this.Stop();
    this.nextPathTime = Time.time + this.nextPathInterval;
  }

  private bool Find(Vector3 targetPosition)
  {
    if ((double) this.HorDistance(this.transform.position, targetPosition) < (double) this.cornerRadius * 2.0)
      return false;
    if (NavMesh.CalculatePath(this.transform.position, targetPosition, -1, this.path))
      return true;
    NavMeshHit navMeshHit = new NavMeshHit();
    return NavMesh.SamplePosition(targetPosition, out navMeshHit, this.maxSampleDistance, -1) && NavMesh.CalculatePath(this.transform.position, (navMeshHit).position, -1, this.path);
  }

  private void Stop()
  {
    this.state = Navigator.State.Idle;
    this.normalizedDeltaPosition = Vector3.zero;
  }

  private float HorDistance(Vector3 p1, Vector3 p2)
  {
    return Vector2.Distance(new Vector2(p1.x, p1.z), new Vector2(p2.x, p2.z));
  }

  public void Visualize()
  {
    if (this.state == Navigator.State.Idle)
      Gizmos.color = Color.gray;
    if (this.state == Navigator.State.Seeking)
      Gizmos.color = Color.red;
    if (this.state == Navigator.State.OnPath)
      Gizmos.color = Color.green;
    if (this.corners.Length != 0 && this.state == Navigator.State.OnPath && this.cornerIndex == 0)
      Gizmos.DrawLine(this.transform.position, this.corners[0]);
    for (int index = 0; index < this.corners.Length; ++index)
      Gizmos.DrawSphere(this.corners[index], 0.1f);
    if (this.corners.Length > 1)
    {
      for (int index = 0; index < this.corners.Length - 1; ++index)
        Gizmos.DrawLine(this.corners[index], this.corners[index + 1]);
    }
    Gizmos.color = Color.white;
  }

  public enum State
  {
    Idle,
    Seeking,
    OnPath,
  }
}
