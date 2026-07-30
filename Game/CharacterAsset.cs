// Decompiled with JetBrains decompiler
// Type: CharacterAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Input;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
public class CharacterAsset : SerializedScriptableObject
{
  public int id;
  public float scale = 1f;
  public float colliderSpace = 0.01f;
  public float MotorDamping;
  public float MotorAirborneDamping;
  public float AimSwitchMoveTime = 200f;
  public float RunBrakeCd = 0.2f;
  public float Mass;
  public float SlopeLimit;
  public float JumpSlopeLimit = 90f;
  public float GravityMagnitude = 9.8f;
  public float ExternalForceAirDamping = 0.1f;
  public bool SupportAutoFire = true;
  public bool SupportFocusStateAutoFire = true;
  public float MotorRotationSpeed = 30f;
  public int BackMargin = 30;
  public float City_Mass;
  public float City_SlopeLimit;
  public float City_GravityMagnitude = 9.8f;
  public float City_ExternalForceAirDamping = 0.1f;
  public float City_BodyTitleWeight = 1f;
  public float ForceDamping;
  public float ForceHold;
  public float JumpForce;
  public float AirborneJumpForce;
  public bool FixedInputJumpType;
  public int AirJumpCD;
  public float CameraPosSmoothingInAir;
  public float CameraPosSmoothingDampingInAir;
  public bool PreventSlopeLimitJump;
  public float City_MotorRotationSpeed = 6f;
  public float City_ForceDamping;
  public float City_ForceHold;
  public float City_JumpForce;
  public float City_AirborneJumpForce;
  public bool City_FixedInputJumpType;
  public int City_AirJumpCD;
  public float City_CameraPosSmoothingInAir;
  public float City_CameraPosSmoothingDampingInAir;
  public bool City_PreventSlopeLimitJump;
  public float MinFallHeight;
  public float MaxGravityAmount;
  public float MinSlideLimit;
  public float MaxSlideLimit;
  public float Multiplier;
  public float MaxSlideSpeed;
  public Vector3 leftWpPosition;
  public Vector3 leftWpLocalEulerAngles;
  public Vector3 leftWpScale = Vector3.one;
  public Vector3 rightWpPosition;
  public Vector3 rightWpLocalEulerAngles;
  public Vector3 rightWpScale = Vector3.one;
  public Vector3 fakeLeftWpPosition;
  public Vector3 fakeLeftWpLocalEulerAngles;
  public Vector3 fakeLeftWpScale = Vector3.one;
  public Vector3 fakeRightWpPosition;
  public Vector3 fakeRightWpLocalEulerAngles;
  public Vector3 fakeRightWpScale = Vector3.one;
  [FormerlySerializedAs("LookMode")]
  public PlayerInput.LookVectorMode lookMode = PlayerInput.LookVectorMode.Raw;
  public int RunIndex;
  public CameraInfo RunInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 80f
  };
  public int RunCameraShaker;
  public int RunJumpIndex;
  public CameraInfo RunJumpInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 80f
  };
  public int RunFallIndex;
  [FormerlySerializedAs("runningFallState")]
  public CameraInfo RunFallInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 80f
  };
  public int WalkIndex;
  public CameraInfo WalkInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 70f
  };
  public int WalkJumpIndex;
  public CameraInfo WalkJumpInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 70f
  };
  public int WalkFallIndex;
  public CameraInfo WalkFallInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 70f
  };
  public int FireIndex;
  public CameraInfo FireInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 70f
  };
  public int FireJumpIndex;
  public CameraInfo FireJumpInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 70f
  };
  [FormerlySerializedAs("focusFallStateIndex")]
  public int FireFallIndex;
  [FormerlySerializedAs("focusFallState")]
  public CameraInfo FireFallInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 70f
  };
  public int CityIndex;
  public CameraInfo CityInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 80f
  };
  public int CityJumpIndex;
  public CameraInfo CityJumpInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 80f
  };
  public int CityFallIndex;
  public CameraInfo CityFallInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 80f
  };
  public int PDAIndex = -1;
  public CameraInfo PDAInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 80f
  };
  public int RiderIndex;
  public CameraInfo RiderInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 80f
  };
  public int RiderJumpIndex;
  public CameraInfo RiderJumpInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 80f
  };
  public int RiderFallIndex;
  public CameraInfo RiderFallInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 80f
  };
  public int RiderFocusIndex;
  public CameraInfo RiderFocusInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 80f
  };
  public int RiderFocusJumpIndex;
  public CameraInfo RiderFocusJumpInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 80f
  };
  public int RiderFocusFallIndex;
  public CameraInfo RiderFocusFallInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 80f
  };
  public int FlightIndex;
  public CameraInfo FlightInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 80f
  };
  public int FlightJumpIndex;
  public CameraInfo FlightJumpInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 80f
  };
  public int FlightFallIndex;
  public CameraInfo FlightFallInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 80f
  };
  public ModelType type;
  public Dictionary<TPSData.PointType, string> pointMapping;
  public string[] pointName;
  public float effectScale;
  public int jumpEffectID;
  public int jumpEffectTimer;
  public TPSData.PointType jumpEffectPoint;
  public bool jumpEffectFollow;
  public int airJumpEffectID;
  public int airJumpEffectTimer;
  public TPSData.PointType airJumpEffectPoint;
  public bool airJumpEffectFollow;
  public int fallEffectID;
  public int fallEffectTimer;
  public TPSData.PointType fallEffectPoint;
  public bool fallEffectFollow;
  public CharacterAsset.RunningEffect[] runningEffectIDArray = new CharacterAsset.RunningEffect[1];
  public Dictionary<int, CharacterAsset.RunningEffect[]> SuitRunningEffectIDArray;
  public float HitWeightRatio = 0.35f;
  public Dictionary<int, int> commonEntityDic;
  public Dictionary<int, int> entityDic;
  public Dictionary<int, int> resDic;
  public WidgetItem[] WidgetItems;
  public List<string> widget1;
  public List<string> widget2;
  public List<string> widget3;
  public List<string> widget4;
  public float buffPointRotSpeed = 10f;
  public float buffPointOffset = 1f;
  public float entityPointRotSpeed = 10f;
  public float entityPointOffset = 1f;
  public float FootOffset = 0.3f;
  public int MoveDirectionFrameCount = 5;
  public bool playStepSE;
  public bool playLandSE;
  public bool playCitySE;
  public int beHitCameraShakeID;
  public int beHitStrongCameraShakeID;
  public int deadTime;
  public int deadEffectID;
  public float deadEffectScale = 1f;
  public int deadEffectDuration;
  public int deadMaterialID;
  public MaterialValueType[] deadMaterialValueType;
  public int homingTime = 50;
  public int homingEffectID = 61231280;
  public float homingEffectScale = 1f;
  public int homingEffectDuration = 500;
  public int homingMaterialID = 61230153;
  public MaterialValueType[] homingMaterialValueType;
  public float HeightOverride = 2f;
  public float MinPitchLimit = -72f;
  public float MaxPitchLimit = 72f;
  public float MinYawLimit = -180f;
  public float MaxYawLimit = 180f;
  public float CollisionRadius = 0.05f;
  public Vector3 CollisionAnchorOffset = new Vector3(0.12f, 2.01f, -0.17f);
  public float ClipIntensity = 1f;
  public float ClipDist = 1f;
  public float BodyTiltBlendIn;
  public float BodyTiltBlendOut;

  public void CopyBase()
  {
    this.City_Mass = this.Mass;
    this.City_SlopeLimit = this.SlopeLimit;
    this.City_GravityMagnitude = this.GravityMagnitude;
    this.City_ExternalForceAirDamping = this.ExternalForceAirDamping;
  }

  public void CopyJump()
  {
    this.City_ForceDamping = this.ForceDamping;
    this.City_ForceHold = this.ForceHold;
    this.City_JumpForce = this.JumpForce;
    this.City_AirborneJumpForce = this.AirborneJumpForce;
    this.City_FixedInputJumpType = this.FixedInputJumpType;
    this.City_AirJumpCD = this.AirJumpCD;
    this.City_CameraPosSmoothingInAir = this.CameraPosSmoothingInAir;
    this.City_CameraPosSmoothingDampingInAir = this.CameraPosSmoothingDampingInAir;
    this.City_PreventSlopeLimitJump = this.PreventSlopeLimitJump;
  }

  private void ChangeModelType()
  {
    string key = this.type.ToString();
    this.pointName = ModelConfig.ENM_MODELPONIT_T2PS[key];
    Dictionary<TPSData.PointType, string> dictionary;
    if (ModelConfig.ENM_MODELPONIT_MAPPING.TryGetValue(key, out dictionary))
      this.pointMapping = dictionary;
    else
      Debug.LogError((object) $"类型不对{this.type}");
  }

  public void PresetWidgetItems()
  {
    this.WidgetItems = new WidgetItem[10]
    {
      new WidgetItem() { ItemName = "widgetItem1" },
      new WidgetItem() { ItemName = "widgetItem2" },
      new WidgetItem() { ItemName = "widgetItem3" },
      new WidgetItem() { ItemName = "widgetItem4" },
      new WidgetItem() { ItemName = "widgetItem5" },
      new WidgetItem() { ItemName = "widgetItem6" },
      new WidgetItem() { ItemName = "widgetItem7" },
      new WidgetItem() { ItemName = "widgetItem8" },
      new WidgetItem() { ItemName = "widgetItem9" },
      new WidgetItem() { ItemName = "widgetItem10" }
    };
  }

  private IEnumerable GetAllWidget()
  {
    ValueDropdownList<string> allWidget = new ValueDropdownList<string>();
    CharacterSht characterSht = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(this.id);
    string path = "";
    if (ResourceSheetMananger.GetPath(characterSht.Prefab, ref path))
    {
      Object @object = Resources.Load(path);
      if (@object != (Object) null)
      {
        foreach (Transform transform in ((GameObject) @object).transform)
          allWidget.Add(transform.name, transform.name);
      }
    }
    return (IEnumerable) allWidget;
  }

  public class RunningEffect
  {
    public int ID = 61230414;
    public TPSData.PointType PointType = TPSData.PointType.fixedChest;
    public bool NotFollow;
  }
}
