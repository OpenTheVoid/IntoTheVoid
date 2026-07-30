// Decompiled with JetBrains decompiler
// Type: Follower
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class Follower : MonoBehaviour
{
  public bool constraintActive;
  [SerializeField]
  private Transform mfollow;
  [Header("Position")]
  [SerializeField]
  private bool followPosition = true;
  [SerializeField]
  private float _positionSmoothing = -1f;
  [Header("Rotation")]
  [SerializeField]
  private bool followRotation = true;
  [SerializeField]
  private float rotationSmoothing = -1f;
  [SerializeField]
  private Vector3 offsetPosition;
  [SerializeField]
  private bool mChildFollow;
  [SerializeField]
  private bool isFollowTeam;
  private Vector3 localOffset;
  private Quaternion offsetRotation;
  [SerializeField]
  private bool LockPosX;
  [SerializeField]
  private bool LockPosY;
  [SerializeField]
  private bool LockPosZ;
  [SerializeField]
  private bool LockRotX;
  [SerializeField]
  private bool LockRotY;
  [SerializeField]
  private bool LockRotZ;
  [SerializeField]
  private Transform mfollowRotation;

  private Follower.FollowType mType { get; set; }

  public void Destroy()
  {
    this.mfollow = (Transform) null;
    this.constraintActive = false;
  }

  private void LateUpdate()
  {
    if (this.mType != Follower.FollowType.LateUpdate)
      return;
    this.Follow();
  }

  private Transform TryGetTeam()
  {
    if (this.isFollowTeam)
    {
      TeamUnit teamUnit = Singleton<TeamManager>.GetInstance().TeamUnit;
      if (teamUnit != null && (UnityEngine.Object) teamUnit.beObject != (UnityEngine.Object) null && (UnityEngine.Object) teamUnit.beObject.gameObject != (UnityEngine.Object) null)
        return teamUnit.beObject.gameObject.transform;
    }
    return this.mfollow.transform;
  }

  private Vector3 TryGetTeamPos()
  {
    if (this.isFollowTeam)
    {
      TeamUnit teamUnit = Singleton<TeamManager>.GetInstance().TeamUnit;
      if (teamUnit != null && (UnityEngine.Object) teamUnit.beObject != (UnityEngine.Object) null && (UnityEngine.Object) teamUnit.beObject.gameObject != (UnityEngine.Object) null)
        return teamUnit.beObject.GetPointPos(TPSData.PointType.chest);
    }
    return this.mfollow.position;
  }

  private Vector3 TryGetOffset()
  {
    return !this.mChildFollow ? this.offsetPosition : this.mfollow.transform.TransformDirection(this.localOffset);
  }

  private void Follow()
  {
    if (!this.constraintActive)
      return;
    Vector3 vector3_1 = Vector3.zero;
    Quaternion quaternion1 = Quaternion.identity;
    bool flag = false;
    if (this.isFollowTeam)
    {
      TeamManager instance = Singleton<TeamManager>.GetInstance();
      if (instance != null)
      {
        TeamUnit teamUnit = instance.TeamUnit;
        if (teamUnit != null && (UnityEngine.Object) teamUnit.beObject != (UnityEngine.Object) null && (UnityEngine.Object) teamUnit.beObject.gameObject != (UnityEngine.Object) null)
        {
          this.mfollow = teamUnit.beObject.gameObject.transform;
          vector3_1 = teamUnit.beObject.GetPointPos(TPSData.PointType.chest);
          quaternion1 = this.mfollow.rotation;
          flag = true;
        }
      }
    }
    else if ((UnityEngine.Object) this.mfollow != (UnityEngine.Object) null)
    {
      vector3_1 = this.mfollow.position;
      quaternion1 = this.mfollow.rotation;
      flag = true;
    }
    if (!flag || (UnityEngine.Object) this.mfollow == (UnityEngine.Object) null)
      return;
    Vector3 position = this.transform.position;
    if (this.followPosition)
    {
      Vector3 vector3_2 = this.mChildFollow ? this.mfollow.TransformDirection(this.localOffset) : this.offsetPosition;
      Vector3 vector3_3 = (double) Math.Abs(this._positionSmoothing - -1f) < 1.0 / 1000.0 ? vector3_1 + vector3_2 : Vector3.Lerp(position, vector3_1 + vector3_2, Time.deltaTime * this._positionSmoothing);
      if (this.LockPosX)
        vector3_3.x = position.x;
      if (this.LockPosY)
        vector3_3.y = position.y;
      if (this.LockPosZ)
        vector3_3.z = position.z;
      this.transform.position = vector3_3;
    }
    if (!this.followRotation)
      return;
    Quaternion quaternion2;
    if ((UnityEngine.Object) this.mfollowRotation == (UnityEngine.Object) null)
    {
      Quaternion b = Quaternion.Euler(quaternion1.eulerAngles + this.offsetRotation.eulerAngles);
      quaternion2 = !Mathf.Approximately(this.rotationSmoothing, -1f) ? Quaternion.Slerp(this.transform.rotation, b, Time.deltaTime * this.rotationSmoothing) : b;
    }
    else
      quaternion2 = this.mfollowRotation.rotation;
    if (this.LockRotX || this.LockRotY || this.LockRotZ)
    {
      Vector3 eulerAngles1 = this.transform.eulerAngles;
      Vector3 eulerAngles2 = quaternion2.eulerAngles;
      if (this.LockRotX)
        eulerAngles2.x = eulerAngles1.x;
      if (this.LockRotY)
        eulerAngles2.y = eulerAngles1.y;
      if (this.LockRotZ)
        eulerAngles2.z = eulerAngles1.z;
      this.transform.eulerAngles = eulerAngles2;
    }
    else
      this.transform.rotation = quaternion2;
  }

  private void Update()
  {
    if (this.mType != Follower.FollowType.Update)
      return;
    this.Follow();
  }

  public void SetTranslationOffset(Vector3 offset)
  {
    this.offsetPosition = offset;
    if (!this.mChildFollow)
      return;
    this.localOffset = this.mfollow.transform.InverseTransformDirection(offset);
  }

  public void SetRotationOffset(Quaternion rotation, bool forceOffset = false)
  {
    if (!forceOffset && this.followRotation)
      return;
    this.offsetRotation = rotation;
  }

  public void SetPositionSmoothing(float positionSmoothing)
  {
    this._positionSmoothing = positionSmoothing;
  }

  public void SetRotationSmoothing(float rotationSmoothing)
  {
    this.rotationSmoothing = rotationSmoothing;
  }

  public void SetPosLock(bool lockPosX, bool lockPosY, bool lockPosZ)
  {
    this.LockPosX = lockPosX;
    this.LockPosY = lockPosY;
    this.LockPosZ = lockPosZ;
  }

  public void SetRotLock(bool lockRotX, bool lockRotY, bool lockRotZ)
  {
    this.LockRotX = lockRotX;
    this.LockRotY = lockRotY;
    this.LockRotZ = lockRotZ;
  }

  public void SetFollow(
    Transform follow,
    bool childFollow = false,
    Follower.FollowType type = Follower.FollowType.LateUpdate,
    GameObject followRotation = null)
  {
    this.mfollow = follow;
    this.mType = type;
    this.mChildFollow = childFollow;
    if ((bool) (UnityEngine.Object) followRotation)
      this.mfollowRotation = followRotation.transform;
    this.offsetPosition = Vector3.zero;
    this.offsetRotation = Quaternion.identity;
  }

  public void SetFollow(bool _followPosition, bool _followRotation)
  {
    this.followPosition = _followPosition;
    this.followRotation = _followRotation;
  }

  public void SetFollowTeam(bool _followTeam) => this.isFollowTeam = _followTeam;

  public void ForceUpdate() => this.Follow();

  public enum FollowType
  {
    Update,
    LateUpdate,
  }
}
