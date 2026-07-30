// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.PlayerUnitPosFixer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer.ActionMessages;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class PlayerUnitPosFixer
{
  private const float AdjustSpeedThreshold = 999f;
  private const float TeleportThreshold = 1.5f;
  private const float PlatformTeleportThreshold = 0.8f;
  private const float MaxAdjustSpeed = 1.05f;
  private const float MinAdjustSpeed = 0.95f;
  private const float SpeedAdjustStep = 0.01f;
  private const float PlatformLerpSpeed = 8f;
  private const float NormalLerpSpeed = 5f;
  private const float PlatformDetectionRadius = 0.5f;
  private const float PlatformCheckInterval = 0.2f;
  private PlayerUnit playerUnit;
  private SpeedChange speedChangeAbility;
  private PlayerUnitPosFixer.FixState currentState;
  private Transform currentPlatform;
  private Vector3 lastPlatformPosition;
  private Vector3 platformPositionDelta;
  private float lastPlatformCheckTime;
  private Vector3 lastReportedPosition;
  private bool positionChanged;
  private List<Vector3> positionHistory = new List<Vector3>();
  private const int MaxHistoryLength = 10;
  private const float PathDeviationThreshold = 0.3f;
  private Collider platformCollider;
  private Vector3 playerOnPlatformPos;
  private InputFrameData data;
  private static Dictionary<CharacterLocomotion, PlayerUnitPosFixer> _fixerDic = new Dictionary<CharacterLocomotion, PlayerUnitPosFixer>();
  public static HashSet<CharacterLocomotion> DontUsePosFix = new HashSet<CharacterLocomotion>();
  public static bool UsePlayerPosFixer = true;

  public PlayerUnitPosFixer(PlayerUnit unit)
  {
    this.playerUnit = unit;
    this.speedChangeAbility = this.playerUnit.beObject.CharacterLocomotion.GetAbility<SpeedChange>();
    PlayerUnitPosFixer.DontUsePosFix = new HashSet<CharacterLocomotion>();
    PlayerUnitPosFixer._fixerDic[(CharacterLocomotion) unit.beObject.CharacterLocomotion] = this;
    this.lastPlatformCheckTime = Time.time;
  }

  public void SetData(InputFrameData data)
  {
    if (this.data != null && data != null)
    {
      this.positionChanged = (double) Vector3.Distance(this.data.playerPos, data.playerPos) > 0.0099999997764825821;
      if (this.positionChanged)
        this.AddToPositionHistory(this.data.playerPos);
      this.lastReportedPosition = this.data.playerPos;
    }
    else if (data != null)
    {
      this.positionChanged = true;
      this.lastReportedPosition = data.playerPos;
      this.AddToPositionHistory(data.playerPos);
    }
    this.data = data;
  }

  private void AddToPositionHistory(Vector3 position)
  {
    if (this.positionHistory.Count != 0 && (double) Vector3.Distance(position, this.positionHistory[this.positionHistory.Count - 1]) <= 0.10000000149011612)
      return;
    this.positionHistory.Add(position);
    if (this.positionHistory.Count <= 10)
      return;
    this.positionHistory.RemoveAt(0);
  }

  public static Vector3 Move(CharacterLocomotion l, Vector3 currentPos)
  {
    PlayerUnitPosFixer playerUnitPosFixer;
    return PlayerUnitPosFixer.DontUsePosFix.Contains(l) || !PlayerUnitPosFixer._fixerDic.TryGetValue(l, out playerUnitPosFixer) ? currentPos : playerUnitPosFixer.Move(currentPos);
  }

  private Vector3 Move(Vector3 currentPos)
  {
    if (this.data == null || !PlayerUnitPosFixer.UsePlayerPosFixer)
      return currentPos;
    this.CheckIfOnPlatform();
    Vector3 playerPos = this.data.playerPos;
    float num1 = Vector3.Distance(currentPos.WithY(0.0f), playerPos.WithY(0.0f));
    float num2 = Mathf.Abs(currentPos.y - playerPos.y);
    this.currentState = !((Object) this.currentPlatform != (Object) null) ? ((double) num1 > 1.5 || (double) num2 > 1.0 ? PlayerUnitPosFixer.FixState.Teleport : PlayerUnitPosFixer.FixState.Normal) : PlayerUnitPosFixer.FixState.OnPlatform;
    switch (this.currentState)
    {
      case PlayerUnitPosFixer.FixState.Normal:
        return this.HandleNormalState(currentPos);
      case PlayerUnitPosFixer.FixState.Teleport:
        return this.HandleTeleportState(currentPos);
      case PlayerUnitPosFixer.FixState.OnPlatform:
        return this.HandlePlatformState(currentPos);
      default:
        return currentPos;
    }
  }

  private Vector3 HandleNormalState(Vector3 currentPos)
  {
    Vector3 playerPos = this.data.playerPos;
    float num = Vector3.Distance(currentPos, playerPos);
    if ((double) num < 0.019999999552965164)
      return playerPos;
    float maxDistanceDelta = 5f * Time.deltaTime;
    if ((double) num <= (double) maxDistanceDelta)
      return playerPos;
    Vector3 vector3 = Vector3.MoveTowards(currentPos, playerPos, maxDistanceDelta);
    if ((double) Vector3.Distance(currentPos.WithY(0.0f), playerPos.WithY(0.0f)) < 0.10000000149011612 && (double) Mathf.Abs(currentPos.y - playerPos.y) > 0.30000001192092896)
    {
      vector3.x = playerPos.x;
      vector3.z = playerPos.z;
    }
    return vector3;
  }

  private Vector3 HandleTeleportState(Vector3 currentPos)
  {
    UltimateCharacterLocomotion characterLocomotion = this.playerUnit.beObject.CharacterLocomotion;
    Vector3 playerPos = this.data.playerPos;
    float a = Vector3.Distance(currentPos, playerPos);
    float num1 = Vector3.Distance(currentPos.WithY(0.0f), playerPos.WithY(0.0f));
    float num2 = Mathf.Abs(currentPos.y - playerPos.y);
    float num3 = 5f;
    float num4 = 7.5f;
    if (!this.IsPlayerInView(currentPos) && !this.IsPlayerInView(playerPos) || (double) a > (double) num3 || (double) num2 > 2.0 || (double) num1 > 3.0)
      return playerPos;
    float t = Mathf.Clamp01(num4 * Time.deltaTime / Mathf.Max(a, 0.0001f));
    return Vector3.Lerp(currentPos, playerPos, t);
  }

  private Vector3 HandlePlatformState(Vector3 currentPos)
  {
    return this.ShouldExitPlatform(this.data.playerPos, 2f) ? this.data.playerPos : this.currentPlatform.TransformPoint(this.playerOnPlatformPos);
  }

  private bool IsPositionOnHistoryPath(Vector3 position)
  {
    if (this.positionHistory.Count < 2)
      return false;
    for (int index = 0; index < this.positionHistory.Count - 1; ++index)
    {
      if ((double) this.DistancePointToLineSegment(position, this.positionHistory[index], this.positionHistory[index + 1]) < 0.30000001192092896)
        return true;
    }
    return false;
  }

  private float DistancePointToLineSegment(Vector3 point, Vector3 lineStart, Vector3 lineEnd)
  {
    Vector3 rhs = lineEnd - lineStart;
    float magnitude = rhs.magnitude;
    if ((double) magnitude == 0.0)
      return Vector3.Distance(point, lineStart);
    float num = Mathf.Clamp01(Vector3.Dot(point - lineStart, rhs) / (magnitude * magnitude));
    Vector3 b = lineStart + num * rhs;
    return Vector3.Distance(point, b);
  }

  private bool IsPlayerInView(Vector3 position)
  {
    if ((Object) Camera.main == (Object) null)
      return false;
    Vector3 viewportPoint = Camera.main.WorldToViewportPoint(position);
    return (double) viewportPoint.x >= 0.0 && (double) viewportPoint.x <= 1.0 && (double) viewportPoint.y >= 0.0 && (double) viewportPoint.y <= 1.0 && (double) viewportPoint.z > 0.0;
  }

  private float GetAdjustedSpeed(float dot)
  {
    if ((double) Mathf.Abs(dot) > 0.800000011920929)
      return 1.05f;
    return (double) Mathf.Abs(dot) < 0.20000000298023224 ? 0.95f : 1f;
  }

  private void CheckIfOnPlatform()
  {
    if (this.playerUnit == null || (Object) this.playerUnit.beObject == (Object) null || (Object) this.playerUnit.beObject.CharacterLocomotion == (Object) null)
      return;
    int num = (Object) this.currentPlatform == (Object) null ? 1 : 0;
    Transform platform = this.playerUnit.beObject.CharacterLocomotion.Platform;
    this.currentPlatform = !((Object) platform != (Object) null) || !platform.gameObject.CompareTag("MovingPlatform") ? (Transform) null : platform;
    if (num != 0 && (Object) this.currentPlatform != (Object) null)
    {
      this.playerOnPlatformPos = this.currentPlatform.InverseTransformPoint(this.playerUnit.beObject.transform.position);
      this.platformCollider = this.currentPlatform.GetComponent<Collider>();
    }
    if ((Object) this.currentPlatform != (Object) null)
      this.lastPlatformPosition = this.currentPlatform.position;
    this.platformPositionDelta = Vector3.zero;
  }

  public bool ShouldExitPlatform(Vector3 position, float tolerance = 0.0f)
  {
    if ((Object) this.currentPlatform == (Object) null || (Object) this.platformCollider == (Object) null)
      return false;
    Vector3 vector3_1 = this.currentPlatform.InverseTransformPoint(position);
    Bounds bounds = this.platformCollider.bounds;
    Vector3 vector3_2 = this.currentPlatform.InverseTransformPoint(bounds.center);
    Vector3 vector3_3 = bounds.extents + Vector3.one * tolerance;
    return (double) Mathf.Abs(vector3_1.x - vector3_2.x) > (double) vector3_3.x || (double) Mathf.Abs(vector3_1.y - vector3_2.y) > (double) vector3_3.y || (double) Mathf.Abs(vector3_1.z - vector3_2.z) > (double) vector3_3.z;
  }

  private enum FixState
  {
    Normal,
    Teleport,
    OnPlatform,
  }
}
