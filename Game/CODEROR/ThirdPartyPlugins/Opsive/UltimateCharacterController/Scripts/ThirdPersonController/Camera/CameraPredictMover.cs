// Decompiled with JetBrains decompiler
// Type: CODEROR.ThirdPartyPlugins.Opsive.UltimateCharacterController.Scripts.ThirdPersonController.Camera.CameraPredictMover
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System;
using TPS.RunTime.Battle;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace CODEROR.ThirdPartyPlugins.Opsive.UltimateCharacterController.Scripts.ThirdPersonController.Camera;

public class CameraPredictMover
{
  public CameraPosPredict Predictor;
  private UnityEngine.Camera cam;
  private CharacterLayerManager layerMgr;
  public GameObject zzrpos;
  public CameraPredictMover.Status status;
  public bool IsUpRayHitTrans;
  public float camYWhenUpRayHit;
  public Action OnBackToNormalMode;
  private const int FutureFrame = 3;
  public int CDFrame;
  public int protectTime;
  public Vector3 rRate = Vector3.one;
  public Vector3 startRRate = Vector3.one;
  public Vector3 targetRRate = Vector3.one;
  public float rRateLerpTime;
  private Vector3 lastEnterFixingModeHeroPos;
  private Vector3 headPos;
  private bool hasHead;
  private Vector3 camTransPos;
  private Vector3 lookPositionOrigin;
  private Transform chaTrans;
  private bool specialHuachan;
  private UltimateCharacterLocomotion ucl;
  private int willSetUpRayHitTransNull;
  private CameraPredictMover.StartStatus startStatus;
  private int startCountDown = 100;
  private int underGroundFrameCount;
  public float lerpSpeed = 2f;
  public float lerpTime;
  private Vector3 m_SmoothPositionVelocityZZR2;
  public bool IsObstruction;
  private int smoothBackTimer;

  public CameraPredictMover(UnityEngine.Camera cam, CharacterLayerManager layerMgr)
  {
    this.cam = cam;
    this.layerMgr = layerMgr;
    this.Predictor = new CameraPosPredict();
    this.status = CameraPredictMover.Status.Obstruction;
  }

  public bool AllowSphere => this.status == CameraPredictMover.Status.Obstruction || !this.hasHead;

  public bool AllowSphere2 => this.status == CameraPredictMover.Status.Fixing;

  private bool PointIsInCamView(Vector3 p)
  {
    Vector3 screenPoint = this.cam.WorldToScreenPoint(p);
    float width = (float) Screen.width;
    float height = (float) Screen.height;
    return (double) screenPoint.x >= 0.0 && (double) screenPoint.x <= (double) width && (double) screenPoint.y >= 0.0 && (double) screenPoint.y <= (double) height && (double) screenPoint.z > 0.0;
  }

  public void EnterNormalMode()
  {
    if (this.status == CameraPredictMover.Status.Normal)
      return;
    CameraPredictMoverUtils.Log("Enter NormalMode -----------------------");
    this.status = CameraPredictMover.Status.Normal;
    Action backToNormalMode = this.OnBackToNormalMode;
    if (backToNormalMode == null)
      return;
    backToNormalMode();
  }

  public Vector3 GetCurRRate()
  {
    if (this.status == CameraPredictMover.Status.Normal)
      return Vector3.one;
    this.rRateLerpTime += Time.deltaTime * this.lerpSpeed;
    if ((double) this.rRateLerpTime > 1.0)
      this.rRateLerpTime = 1f;
    this.rRate = Vector3.Lerp(this.startRRate, this.targetRRate, this.rRateLerpTime);
    return this.rRate;
  }

  private void EnterFixingMode(Vector3 p, Vector3 destPos, Vector3 futurePos)
  {
    if (this.status == CameraPredictMover.Status.Fixing)
      return;
    this.lastEnterFixingModeHeroPos = this.Predictor.HeroCurPosition;
    float num = (destPos - this.headPos).magnitude / (p - this.headPos).magnitude;
    if ((double) num < 0.7)
      num = 0.7f;
    if ((double) num > 1.0)
      num = 1f;
    this.targetRRate = new Vector3(num, this.targetRRate.y, num);
    this.startRRate = Vector3.one;
    this.rRateLerpTime = 0.0f;
    if ((double) this.rRate.x > 1.0)
      this.rRate = Vector3.one;
    this.lerpTime = 0.0f;
    CameraPredictMoverUtils.Log("Enter FixingMode -----------------------");
    this.IsObstruction = false;
    this.status = CameraPredictMover.Status.Fixing;
  }

  public void UpdateData(
    Transform chaTrans,
    Vector3 headPos,
    Vector3 camTransPos,
    bool hasHead,
    Vector3 lookPositionOrigin)
  {
    this.Predictor.RecordPos(chaTrans.position, this.camTransPos, headPos);
    this.camTransPos = camTransPos;
    this.headPos = headPos;
    this.hasHead = hasHead;
    this.lookPositionOrigin = lookPositionOrigin;
    this.chaTrans = chaTrans;
  }

  private void DelaySetUpRayHitTransNull()
  {
    int upRayHitTransNull = this.willSetUpRayHitTransNull;
    if (upRayHitTransNull != 0 && upRayHitTransNull <= 2)
      return;
    this.willSetUpRayHitTransNull = 2;
  }

  private void TickStartStatus()
  {
    if (this.startStatus == CameraPredictMover.StartStatus.Pending)
    {
      this.startStatus = CameraPredictMover.StartStatus.WillStart;
      this.startCountDown = 100;
    }
    if (this.startCountDown <= 0)
      return;
    --this.startCountDown;
    if (this.startCountDown != 0)
      return;
    this.startStatus = CameraPredictMover.StartStatus.Start;
  }

  public void PreMove()
  {
    --this.CDFrame;
    if (this.CDFrame > 0)
      return;
    if (FightDataManager.GameState < GameState.GameFight && FightDataManager.GameState != GameState.Null)
    {
      this.startStatus = CameraPredictMover.StartStatus.Pending;
    }
    else
    {
      this.TickStartStatus();
      if (this.startStatus != CameraPredictMover.StartStatus.Start)
        return;
      if (!this.hasHead)
      {
        this.EnterNormalMode();
      }
      else
      {
        if (this.status == CameraPredictMover.Status.Obstruction && this.IsUpRayHitTrans)
          return;
        if (this.willSetUpRayHitTransNull > 0)
        {
          --this.willSetUpRayHitTransNull;
          if (this.willSetUpRayHitTransNull == 0)
            this.IsUpRayHitTrans = false;
        }
        (Vector3, Vector3, Vector3) tuple = this.Predictor.CalPredictPos(3);
        Vector3 vector3_1 = tuple.Item2;
        Vector3 vector = tuple.Item3 - vector3_1;
        Vector3 vector3_2 = vector - Vector3.Project(vector, this.chaTrans.forward) + vector3_1;
        this.DelaySetUpRayHitTransNull();
      }
    }
  }

  public void Move(ref Vector3 targetPos)
  {
    --this.CDFrame;
    if (this.CDFrame > 0 || FightDataManager.GameState < GameState.GameFight && FightDataManager.GameState != GameState.Null || this.startStatus != CameraPredictMover.StartStatus.Start)
      return;
    if (!this.hasHead)
      this.EnterNormalMode();
    else if (GameEntry.Procedure.CurrentProcedure is ProcedureCity && (double) this.camTransPos.y < (double) this.chaTrans.position.y)
    {
      ++this.underGroundFrameCount;
      if (this.underGroundFrameCount <= 100)
        return;
      this.EnterObstruction();
      targetPos.y = this.chaTrans.position.y + 0.1f;
      this.underGroundFrameCount = 0;
    }
    else
    {
      this.underGroundFrameCount = 0;
      (Vector3 vector3_1, Vector3 vector3_2, Vector3 _) = this.Predictor.CalPredictPos(3);
      Vector3 normalized = (vector3_1 - targetPos).normalized;
      if (this.status == CameraPredictMover.Status.Normal)
      {
        if (this.IsUpRayHitTrans)
          return;
        (Vector3 to, Vector3 vector3_3, Vector3 _) = this.Predictor.CalPredictPos(7);
        Vector3 vector3_4 = to - targetPos;
        normalized = vector3_4.normalized;
        vector3_3.y += 0.5f;
        CameraPredictRaycast.HitResult hitResult1 = new CameraPredictRaycast.HitResult();
        bool flag;
        CameraPredictRaycast.HitResult hitResult2;
        if ((double) this.headPos.y - (double) this.Predictor.HeroCurPosition.y < 0.699999988079071)
        {
          (flag, hitResult2, _) = CameraPredictRaycast.Cast4(this.cam, this.layerMgr.IgnoreInvisibleCharacterWaterLayers, vector3_3 + Vector3.up * 1.5f, to, normalized, true, 20);
          this.specialHuachan = true;
        }
        else
        {
          (flag, hitResult2, _) = CameraPredictRaycast.Cast4(this.cam, this.layerMgr.IgnoreInvisibleCharacterWaterLayers, this.headPos, this.camTransPos, normalized, true, 20);
          this.specialHuachan = false;
        }
        if (flag)
        {
          vector3_4 = this.Predictor.HeroCurPosition - this.lastEnterFixingModeHeroPos;
          double magnitude = (double) vector3_4.magnitude;
          if ((double) hitResult2.HitPoint.y > (double) vector3_2.y + 0.5)
          {
            Vector3 p = targetPos;
            Vector3 hitPoint = hitResult2.HitPoint;
            vector3_4 = hitResult2.HitPoint - targetPos;
            Vector3 vector3_5 = vector3_4.normalized * 0.1f;
            Vector3 destPos = hitPoint + vector3_5;
            Vector3 futurePos = to;
            this.EnterFixingMode(p, destPos, futurePos);
            if (this.specialHuachan)
            {
              this.lerpSpeed = 4f;
              this.targetRRate = new Vector3(1f, 0.7f, 1f);
            }
            else
              this.lerpSpeed = 2f;
            CameraPredictMoverUtils.Log("FixingMode B ---------------------");
          }
          else
            this.EnterObstruction();
        }
      }
      if (this.status == CameraPredictMover.Status.Fixing)
      {
        this.lerpTime += this.lerpSpeed * Time.deltaTime;
        if ((double) this.lerpTime > 1.0)
          this.lerpTime = 1f;
        if ((double) this.lerpTime >= 0.99)
          this.EnterObstruction();
        this.lerpTime += this.lerpSpeed * Time.deltaTime;
        if ((double) this.lerpTime > 1.0)
          this.lerpTime = 1f;
        if (!this.specialHuachan || this.PointIsInCamView(this.headPos))
          return;
        this.EnterSmoothBack();
      }
      else if (this.status == CameraPredictMover.Status.Obstruction)
      {
        if (this.specialHuachan && !this.PointIsInCamView(this.headPos))
        {
          this.EnterSmoothBack();
        }
        else
        {
          --this.protectTime;
          if (this.IsObstruction)
            return;
          bool flag = CameraPredictRaycast.Cast4(this.cam, this.layerMgr.IgnoreInvisibleCharacterWaterLayers, this.headPos, this.lookPositionOrigin, normalized, false, 20).Item3;
          if (!this.specialHuachan && flag || this.protectTime >= 0)
            return;
          this.EnterSmoothBack();
        }
      }
      else
      {
        if (this.status != CameraPredictMover.Status.SmoothBack)
          return;
        --this.smoothBackTimer;
        this.lerpTime += this.lerpSpeed * Time.deltaTime;
        if ((double) Vector3.Distance(targetPos, this.camTransPos) >= 0.10000000149011612 && this.smoothBackTimer > 0 || (double) this.rRateLerpTime <= 0.99000000953674316)
          return;
        this.rRate = Vector3.one;
        this.EnterNormalMode();
      }
    }
  }

  public void EnterObstruction()
  {
    if (this.status == CameraPredictMover.Status.Obstruction)
      return;
    CameraPredictMoverUtils.Log("Enter Obstruction------------------------------");
    this.lerpTime = 1f;
    this.rRate = this.targetRRate;
    this.rRateLerpTime = 1f;
    this.protectTime = !this.specialHuachan ? 30 : 1;
    this.status = CameraPredictMover.Status.Obstruction;
  }

  public void EnterSmoothBack()
  {
    if (this.status == CameraPredictMover.Status.SmoothBack)
      return;
    this.smoothBackTimer = 10;
    this.lerpTime = 0.0f;
    this.lerpSpeed = 2f;
    this.rRateLerpTime = 0.0f;
    this.targetRRate = Vector3.one;
    this.startRRate = this.rRate;
    this.status = CameraPredictMover.Status.SmoothBack;
    CameraPredictMoverUtils.Log("Enter SmoothBack ------------------------------");
    this.m_SmoothPositionVelocityZZR2 = Vector3.zero;
  }

  public enum Status
  {
    Normal,
    Fixing,
    Obstruction,
    SmoothBack,
  }

  private enum StartStatus
  {
    Pending,
    WillStart,
    Start,
  }
}
