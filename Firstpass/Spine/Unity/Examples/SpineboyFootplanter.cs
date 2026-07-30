// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SpineboyFootplanter
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class SpineboyFootplanter : MonoBehaviour
{
  public float timeScale = 0.5f;
  [SpineBone("", "", true, false)]
  public string nearBoneName;
  [SpineBone("", "", true, false)]
  public string farBoneName;
  [Header("Settings")]
  public Vector2 footSize;
  public float footRayRaise = 2f;
  public float comfyDistance = 1f;
  public float centerOfGravityXOffset = -0.25f;
  public float feetTooFarApartThreshold = 3f;
  public float offBalanceThreshold = 1.4f;
  public float minimumSpaceBetweenFeet = 0.5f;
  public float maxNewStepDisplacement = 2f;
  public float shuffleDistance = 1f;
  public float baseLerpSpeed = 3.5f;
  public SpineboyFootplanter.FootMovement forward;
  public SpineboyFootplanter.FootMovement backward;
  [Header("Debug")]
  [SerializeField]
  private float balance;
  [SerializeField]
  private float distanceBetweenFeet;
  [SerializeField]
  protected SpineboyFootplanter.Foot nearFoot;
  [SerializeField]
  protected SpineboyFootplanter.Foot farFoot;
  private Skeleton skeleton;
  private Bone nearFootBone;
  private Bone farFootBone;
  private RaycastHit2D[] hits = new RaycastHit2D[1];

  public float Balance => this.balance;

  private void Start()
  {
    Time.timeScale = this.timeScale;
    Vector3 position = this.transform.position;
    this.nearFoot.worldPos = (Vector2) position;
    this.nearFoot.worldPos.x -= this.comfyDistance;
    this.nearFoot.worldPosPrev = this.nearFoot.worldPosNext = this.nearFoot.worldPos;
    this.farFoot.worldPos = (Vector2) position;
    this.farFoot.worldPos.x += this.comfyDistance;
    this.farFoot.worldPosPrev = this.farFoot.worldPosNext = this.farFoot.worldPos;
    SkeletonAnimation component = this.GetComponent<SkeletonAnimation>();
    this.skeleton = component.Skeleton;
    component.UpdateLocal += new UpdateBonesDelegate(this.UpdateLocal);
    this.nearFootBone = this.skeleton.FindBone(this.nearBoneName);
    this.farFootBone = this.skeleton.FindBone(this.farBoneName);
    this.nearFoot.lerp = 1f;
    this.farFoot.lerp = 1f;
  }

  private void UpdateLocal(ISkeletonAnimation animated)
  {
    Transform transform = this.transform;
    Vector2 position = (Vector2) transform.position;
    float centerOfGravityX = position.x + this.centerOfGravityXOffset;
    this.nearFoot.UpdateDistance(centerOfGravityX);
    this.farFoot.UpdateDistance(centerOfGravityX);
    this.balance = this.nearFoot.displacementFromCenter + this.farFoot.displacementFromCenter;
    this.distanceBetweenFeet = Mathf.Abs(this.nearFoot.worldPos.x - this.farFoot.worldPos.x);
    if ((double) this.distanceBetweenFeet > (double) this.feetTooFarApartThreshold | (double) Mathf.Abs(this.balance) > (double) this.offBalanceThreshold)
    {
      SpineboyFootplanter.Foot foot1;
      SpineboyFootplanter.Foot foot2;
      if ((double) this.nearFoot.distanceFromCenter > (double) this.farFoot.distanceFromCenter)
      {
        foot1 = this.nearFoot;
        foot2 = this.farFoot;
      }
      else
      {
        foot1 = this.farFoot;
        foot2 = this.nearFoot;
      }
      if (!foot1.IsStepInProgress && foot2.IsPrettyMuchDoneStepping)
      {
        float newDisplacement = SpineboyFootplanter.Foot.GetNewDisplacement(foot2.displacementFromCenter, this.comfyDistance, this.minimumSpaceBetweenFeet, this.maxNewStepDisplacement, this.forward, this.backward);
        foot1.StartNewStep(newDisplacement, centerOfGravityX, position.y, this.footRayRaise, this.hits, this.footSize);
      }
    }
    float deltaTime = Time.deltaTime;
    float stepSpeed = this.baseLerpSpeed + (float) (((double) Mathf.Abs(this.balance) - 0.60000002384185791) * 2.5);
    this.nearFoot.UpdateStepProgress(deltaTime, stepSpeed, this.shuffleDistance, this.forward, this.backward);
    this.farFoot.UpdateStepProgress(deltaTime, stepSpeed, this.shuffleDistance, this.forward, this.backward);
    this.nearFootBone.SetLocalPosition(transform.InverseTransformPoint((Vector3) this.nearFoot.worldPos));
    this.farFootBone.SetLocalPosition(transform.InverseTransformPoint((Vector3) this.farFoot.worldPos));
  }

  private void OnDrawGizmos()
  {
    if (!Application.isPlaying)
      return;
    Gizmos.color = Color.green;
    Gizmos.DrawSphere((Vector3) this.nearFoot.worldPos, 0.15f);
    Gizmos.DrawWireSphere((Vector3) this.nearFoot.worldPosNext, 0.15f);
    Gizmos.color = Color.magenta;
    Gizmos.DrawSphere((Vector3) this.farFoot.worldPos, 0.15f);
    Gizmos.DrawWireSphere((Vector3) this.farFoot.worldPosNext, 0.15f);
  }

  [Serializable]
  public class FootMovement
  {
    public AnimationCurve xMoveCurve;
    public AnimationCurve raiseCurve;
    public float maxRaise;
    public float minDistanceCompensate;
    public float maxDistanceCompensate;
  }

  [Serializable]
  public class Foot
  {
    public Vector2 worldPos;
    public float displacementFromCenter;
    public float distanceFromCenter;
    [Space]
    public float lerp;
    public Vector2 worldPosPrev;
    public Vector2 worldPosNext;

    public bool IsStepInProgress => (double) this.lerp < 1.0;

    public bool IsPrettyMuchDoneStepping => (double) this.lerp > 0.699999988079071;

    public void UpdateDistance(float centerOfGravityX)
    {
      this.displacementFromCenter = this.worldPos.x - centerOfGravityX;
      this.distanceFromCenter = Mathf.Abs(this.displacementFromCenter);
    }

    public void StartNewStep(
      float newDistance,
      float centerOfGravityX,
      float tentativeY,
      float footRayRaise,
      RaycastHit2D[] hits,
      Vector2 footSize)
    {
      this.lerp = 0.0f;
      this.worldPosPrev = this.worldPos;
      float x = centerOfGravityX - newDistance;
      this.worldPosNext = Physics2D.BoxCast(new Vector2(x, tentativeY + footRayRaise), footSize, 0.0f, Vector2.down, new ContactFilter2D()
      {
        useTriggers = false
      }, hits) > 0 ? hits[0].point : new Vector2(x, tentativeY);
    }

    public void UpdateStepProgress(
      float deltaTime,
      float stepSpeed,
      float shuffleDistance,
      SpineboyFootplanter.FootMovement forwardMovement,
      SpineboyFootplanter.FootMovement backwardMovement)
    {
      if (!this.IsStepInProgress)
        return;
      this.lerp += deltaTime * stepSpeed;
      double f = (double) this.worldPosNext.x - (double) this.worldPosPrev.x;
      float num1 = Mathf.Sign((float) f);
      float num2 = Mathf.Abs((float) f);
      SpineboyFootplanter.FootMovement footMovement = (double) num1 > 0.0 ? forwardMovement : backwardMovement;
      this.worldPos.x = Mathf.Lerp(this.worldPosPrev.x, this.worldPosNext.x, footMovement.xMoveCurve.Evaluate(this.lerp));
      float num3 = Mathf.Lerp(this.worldPosPrev.y, this.worldPosNext.y, this.lerp);
      if ((double) num2 > (double) shuffleDistance)
      {
        float num4 = Mathf.Clamp(num2 * 0.5f, 1f, 2f);
        this.worldPos.y = num3 + footMovement.raiseCurve.Evaluate(this.lerp) * footMovement.maxRaise * num4;
      }
      else
      {
        this.lerp += Time.deltaTime;
        this.worldPos.y = num3;
      }
      if ((double) this.lerp <= 1.0)
        return;
      this.lerp = 1f;
    }

    public static float GetNewDisplacement(
      float otherLegDisplacementFromCenter,
      float comfyDistance,
      float minimumFootDistanceX,
      float maxNewStepDisplacement,
      SpineboyFootplanter.FootMovement forwardMovement,
      SpineboyFootplanter.FootMovement backwardMovement)
    {
      SpineboyFootplanter.FootMovement footMovement = (double) Mathf.Sign(otherLegDisplacementFromCenter) < 0.0 ? forwardMovement : backwardMovement;
      float num = UnityEngine.Random.Range(footMovement.minDistanceCompensate, footMovement.maxDistanceCompensate);
      float f = otherLegDisplacementFromCenter * num;
      if ((double) Mathf.Abs(f) > (double) maxNewStepDisplacement || (double) Mathf.Abs(otherLegDisplacementFromCenter) < (double) minimumFootDistanceX)
        f = comfyDistance * Mathf.Sign(f) * num;
      return f;
    }
  }
}
