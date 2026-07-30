// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.TownOptUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class TownOptUnit
{
  public BeObject _beObject;
  public PlayerUnit unit;
  private AimIK _aimIK;
  private GrounderFBBIK _grounderBipedIK;
  private FullBodyBipedIK _fullBodyBipedIK;
  private Camera cam;
  private bool inited;
  public int factor;
  public float Distance;
  private const int frameCd = 30;
  private int lastChangeFrame;
  public bool isActive;
  private Vector3 lastPos;
  private int willDiableLocoMoveFrame = 50;
  public bool isInCamView;
  private DynamicBone dynbone;
  private bool ok;

  public QualityLevel QualityLevel { private set; get; }

  public TownOptUnit(PlayerUnit unit, BeObject beObject)
  {
    this.unit = unit;
    this._beObject = beObject;
    this._aimIK = beObject.GetComponentInChildren<AimIK>();
    this._grounderBipedIK = beObject.GetComponentInChildren<GrounderFBBIK>();
    this._fullBodyBipedIK = beObject.GetComponentInChildren<FullBodyBipedIK>();
    this.dynbone = beObject.gameObject.GetComponent<DynamicBone>();
    this._aimIK.enabled = false;
    this._fullBodyBipedIK.enabled = false;
  }

  public void ShouldDoLocoMove() => this.willDiableLocoMoveFrame = 50;

  public void Update()
  {
    if (!this.inited)
    {
      this.cam = Camera.main;
      if ((Object) this.cam != (Object) null)
        this.inited = true;
    }
    if (!this.inited)
      return;
    Vector3 position = this._beObject.transform.position;
    if ((double) Vector3.Distance(position, this.lastPos) <= 0.0099999997764825821)
    {
      --this.willDiableLocoMoveFrame;
      if (this.willDiableLocoMoveFrame <= 0)
      {
        this.isActive = false;
        this.willDiableLocoMoveFrame = 0;
      }
    }
    else
    {
      this.ShouldDoLocoMove();
      this.isActive = true;
    }
    this.lastPos = position;
    this.isInCamView = this.IsInCameraView();
  }

  private bool IsPointInView(Vector3 worldPoint)
  {
    Vector4 vector4 = this.cam.projectionMatrix * this.cam.worldToCameraMatrix * new Vector4(worldPoint.x, worldPoint.y, worldPoint.z, 1f);
    Vector3 vector3 = new Vector3(vector4.x / vector4.w, vector4.y / vector4.w, vector4.z / vector4.w);
    return (double) vector3.x >= -1.0 && (double) vector3.x <= 1.0 && (double) vector3.y >= -1.0 && (double) vector3.y <= 1.0 && (double) vector3.z >= 0.0 && (double) vector3.z <= 1.0;
  }

  private bool IsInCameraView()
  {
    return this.IsPointInView(this._beObject.transform.position + Vector3.up * 1.5f);
  }

  public void OnChangeToHigh()
  {
    if (this.unit == null)
      return;
    if ((bool) (Object) this._beObject)
      this._beObject.Visible = true;
    if ((bool) (Object) this._grounderBipedIK)
      this._grounderBipedIK.enabled = true;
    if ((bool) (Object) this._fullBodyBipedIK)
      this._fullBodyBipedIK.enabled = false;
    if ((bool) (Object) this._aimIK)
      this._aimIK.enabled = false;
    if (this.unit.townPathMoveScheduler != null)
      this.unit.townPathMoveScheduler.ForceSetPos = false;
    if ((bool) (Object) this.unit.beObject && (bool) (Object) this.unit.beObject.CharacterLocomotion)
    {
      this.unit.beObject.CharacterLocomotion.AllowHorizontalCollisionDetection = true;
      this.unit.beObject.CharacterLocomotion.ManualMove = false;
    }
    if (!((Object) this.dynbone != (Object) null))
      return;
    this.dynbone.enabled = true;
    this.dynbone.m_UpdateRate = 60f;
  }

  public void OnChangeToMid()
  {
    if (this.unit == null)
      return;
    if ((bool) (Object) this._beObject)
      this._beObject.Visible = true;
    if ((bool) (Object) this._grounderBipedIK)
      this._grounderBipedIK.enabled = true;
    if ((bool) (Object) this._fullBodyBipedIK)
      this._fullBodyBipedIK.enabled = false;
    if ((bool) (Object) this._aimIK)
      this._aimIK.enabled = false;
    if (this.unit.townPathMoveScheduler != null)
      this.unit.townPathMoveScheduler.ForceSetPos = false;
    if ((bool) (Object) this.unit.beObject && (bool) (Object) this.unit.beObject.CharacterLocomotion)
    {
      this.unit.beObject.CharacterLocomotion.AllowHorizontalCollisionDetection = true;
      this.unit.beObject.CharacterLocomotion.ManualMove = false;
    }
    if (!((Object) this.dynbone != (Object) null))
      return;
    this.dynbone.enabled = true;
    this.dynbone.m_UpdateRate = 20f;
  }

  public void OnChangeToLow()
  {
    if (this.unit == null)
      return;
    if ((bool) (Object) this._beObject)
      this._beObject.Visible = false;
    if ((bool) (Object) this._grounderBipedIK)
      this._grounderBipedIK.enabled = false;
    if ((bool) (Object) this._fullBodyBipedIK)
      this._fullBodyBipedIK.enabled = false;
    if ((bool) (Object) this._aimIK)
      this._aimIK.enabled = false;
    if (this.unit.townPathMoveScheduler != null)
      this.unit.townPathMoveScheduler.ForceSetPos = true;
    if ((bool) (Object) this.unit.beObject && (bool) (Object) this.unit.beObject.CharacterLocomotion)
    {
      this.unit.beObject.CharacterLocomotion.AllowHorizontalCollisionDetection = false;
      this.unit.beObject.CharacterLocomotion.ManualMove = true;
    }
    if (!((Object) this.dynbone != (Object) null))
      return;
    this.dynbone.enabled = false;
  }

  public void OnChangeQuality()
  {
    switch (this.QualityLevel)
    {
      case QualityLevel.Low:
        this.OnChangeToLow();
        break;
      case QualityLevel.Mid:
        this.OnChangeToMid();
        break;
      case QualityLevel.High:
        this.OnChangeToHigh();
        break;
    }
  }

  public void SetQuality(QualityLevel level, TownOptUnitSetQualityChan chan)
  {
    if (this.QualityLevel == level || this.isActive && Time.frameCount - this.lastChangeFrame < 30)
      return;
    this.lastChangeFrame = Time.frameCount;
    this.QualityLevel = level;
    chan.Add(this);
  }
}
