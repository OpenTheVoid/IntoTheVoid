// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Modules.SkeletonUtilityGroundConstraint
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Modules;

[ExecuteAlways]
[RequireComponent(typeof (SkeletonUtilityBone))]
public class SkeletonUtilityGroundConstraint : SkeletonUtilityConstraint
{
  [Tooltip("LayerMask for what objects to raycast against")]
  public LayerMask groundMask;
  [Tooltip("Use 2D")]
  public bool use2D;
  [Tooltip("Uses SphereCast for 3D mode and CircleCast for 2D mode")]
  public bool useRadius;
  [Tooltip("The Radius")]
  public float castRadius = 0.1f;
  [Tooltip("How high above the target bone to begin casting from")]
  public float castDistance = 5f;
  [Tooltip("X-Axis adjustment")]
  public float castOffset;
  [Tooltip("Y-Axis adjustment")]
  public float groundOffset;
  [Tooltip("How fast the target IK position adjusts to the ground.  Use smaller values to prevent snapping")]
  public float adjustSpeed = 5f;
  private Vector3 rayOrigin;
  private Vector3 rayDir = new Vector3(0.0f, -1f, 0.0f);
  private float hitY;
  private float lastHitY;

  protected override void OnEnable()
  {
    base.OnEnable();
    this.lastHitY = this.transform.position.y;
  }

  public override void DoUpdate()
  {
    this.rayOrigin = this.transform.position + new Vector3(this.castOffset, this.castDistance, 0.0f);
    this.hitY = float.MinValue;
    if (this.use2D)
    {
      RaycastHit2D raycastHit2D = !this.useRadius ? Physics2D.Raycast((Vector2) this.rayOrigin, (Vector2) this.rayDir, this.castDistance + this.groundOffset, (int) this.groundMask) : Physics2D.CircleCast((Vector2) this.rayOrigin, this.castRadius, (Vector2) this.rayDir, this.castDistance + this.groundOffset, (int) this.groundMask);
      if ((Object) raycastHit2D.collider != (Object) null)
      {
        this.hitY = raycastHit2D.point.y + this.groundOffset;
        if (Application.isPlaying)
          this.hitY = Mathf.MoveTowards(this.lastHitY, this.hitY, this.adjustSpeed * Time.deltaTime);
      }
      else if (Application.isPlaying)
        this.hitY = Mathf.MoveTowards(this.lastHitY, this.transform.position.y, this.adjustSpeed * Time.deltaTime);
    }
    else
    {
      RaycastHit hitInfo;
      if (!this.useRadius ? Physics.Raycast(this.rayOrigin, this.rayDir, out hitInfo, this.castDistance + this.groundOffset, (int) this.groundMask) : Physics.SphereCast(this.rayOrigin, this.castRadius, this.rayDir, out hitInfo, this.castDistance + this.groundOffset, (int) this.groundMask))
      {
        this.hitY = hitInfo.point.y + this.groundOffset;
        if (Application.isPlaying)
          this.hitY = Mathf.MoveTowards(this.lastHitY, this.hitY, this.adjustSpeed * Time.deltaTime);
      }
      else if (Application.isPlaying)
        this.hitY = Mathf.MoveTowards(this.lastHitY, this.transform.position.y, this.adjustSpeed * Time.deltaTime);
    }
    Vector3 position = this.transform.position;
    position.y = Mathf.Clamp(position.y, Mathf.Min(this.lastHitY, this.hitY), float.MaxValue);
    this.transform.position = position;
    this.bone.bone.X = this.transform.localPosition.x;
    this.bone.bone.Y = this.transform.localPosition.y;
    this.lastHitY = this.hitY;
  }

  private void OnDrawGizmos()
  {
    Vector3 vector3 = this.rayOrigin + this.rayDir * Mathf.Min(this.castDistance, this.rayOrigin.y - this.hitY);
    Vector3 to = this.rayOrigin + this.rayDir * this.castDistance;
    Gizmos.DrawLine(this.rayOrigin, vector3);
    if (this.useRadius)
    {
      Gizmos.DrawLine(new Vector3(vector3.x - this.castRadius, vector3.y - this.groundOffset, vector3.z), new Vector3(vector3.x + this.castRadius, vector3.y - this.groundOffset, vector3.z));
      Gizmos.DrawLine(new Vector3(to.x - this.castRadius, to.y, to.z), new Vector3(to.x + this.castRadius, to.y, to.z));
    }
    Gizmos.color = Color.red;
    Gizmos.DrawLine(vector3, to);
  }
}
