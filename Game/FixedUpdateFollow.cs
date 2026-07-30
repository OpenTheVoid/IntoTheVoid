// Decompiled with JetBrains decompiler
// Type: FixedUpdateFollow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class FixedUpdateFollow : MonoBehaviour
{
  public FixedUpdateFollow.UpdateType updateType;
  public string PointName = "WeaponFX";
  [SerializeField]
  public GameObject follow;
  [Header("偏移设置")]
  [SerializeField]
  public Vector3 positionOffset = Vector3.zero;
  [SerializeField]
  public Vector3 rotationOffset = Vector3.zero;
  [SerializeField]
  public bool scaleOffsetWithFollow = true;
  [SerializeField]
  public bool useReferenceRotation;
  [SerializeField]
  public Quaternion referenceRotation = Quaternion.identity;
  public bool useGlobalRot;
  public Vector3 globalRot;
  [SerializeField]
  public bool isMirror;
  private bool needBodyIkListener;
  private bool needAimIkListener;
  private CharacterObject bindIKTarget;
  private bool hadRegisterIKEvent;
  public bool isFollowRot;
  private Transform rootObj;

  public Transform originParent { private set; get; }

  public bool hadSetFollowData { get; set; }

  private void Awake() => this.hadSetFollowData = false;

  private void OnDestroy()
  {
    this.RmvAimEvent();
    this.hadSetFollowData = false;
  }

  public void Clear()
  {
    this.follow = (GameObject) null;
    this.RmvAimEvent();
  }

  public void ShowOrHide(bool active) => this.gameObject.CustomActive(active);

  private bool IsValidObject(UnityEngine.Object obj)
  {
    return obj != (UnityEngine.Object) null && !obj.Equals((object) null);
  }

  public void SetFollowData(
    GameObject parent,
    FixedUpdateFollow.UpdateType upType,
    bool setScaleOne = true,
    bool followRot = true,
    bool useRefRot = false,
    Quaternion refQua = default (Quaternion))
  {
    if ((UnityEngine.Object) parent == (UnityEngine.Object) null)
      return;
    this.isFollowRot = followRot;
    NamePointConfig component = parent.GetComponent<NamePointConfig>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      return;
    this.rootObj = parent.transform;
    Transform trans;
    if (!string.IsNullOrEmpty(this.PointName) && component.TryGetOrAddPointObj(this.PointName, out trans))
      this.follow = trans.gameObject;
    if (!(bool) (UnityEngine.Object) this.follow)
      this.follow = parent;
    this.referenceRotation = refQua;
    this.useReferenceRotation = useRefRot;
    this.SetFollow(upType, setScaleOne);
  }

  private void SetFollow(FixedUpdateFollow.UpdateType upType, bool setScaleOne)
  {
    if (!this.IsValid())
    {
      if (!this.IsValidObject((UnityEngine.Object) this) || !this.IsValidObject((UnityEngine.Object) this.gameObject))
        return;
      this.gameObject.SetActive(false);
    }
    else
    {
      try
      {
        if ((UnityEngine.Object) this.originParent == (UnityEngine.Object) null)
          this.originParent = this.transform.parent;
        this.hadSetFollowData = true;
        if (upType == FixedUpdateFollow.UpdateType.ByParent)
        {
          this.updateType = FixedUpdateFollow.UpdateType.ByParent;
          GameObject gameObject = this.gameObject;
          gameObject.transform.SetParent(this.follow.transform);
          gameObject.transform.localPosition = Vector3.zero;
          gameObject.transform.localRotation = Quaternion.identity;
        }
        else
        {
          this.RmvAimEvent();
          this.bindIKTarget = this.transform.GetComponentInParent<CharacterObject>();
          if (upType == FixedUpdateFollow.UpdateType.BodyIKUpdate || upType == FixedUpdateFollow.UpdateType.AimIKUpdate)
          {
            if (!(bool) (UnityEngine.Object) this.bindIKTarget || this.bindIKTarget.beUnit.IsNetworkedPlayer() && Singleton<RoomManagerDemo>.instance.IsInTown)
              upType = FixedUpdateFollow.UpdateType.LateUpdate;
            else
              this.AddIKEvent(upType);
          }
          this.updateType = upType;
        }
      }
      catch (Exception ex)
      {
        LogManager.LogError(ex.Message);
      }
      finally
      {
        if (setScaleOne)
          this.gameObject.transform.localScale = Vector3.one;
        else if ((UnityEngine.Object) this.follow != (UnityEngine.Object) null && (UnityEngine.Object) this.follow.transform.parent != (UnityEngine.Object) null)
        {
          Vector3 lossyScale1 = this.follow.transform.parent.lossyScale;
          Vector3 lossyScale2 = this.transform.parent.lossyScale;
          this.transform.localScale = new Vector3(lossyScale1.x / lossyScale2.x, lossyScale1.y / lossyScale2.y, lossyScale1.z / lossyScale2.z);
        }
      }
    }
  }

  private void AddIKEvent(FixedUpdateFollow.UpdateType upType)
  {
    if (this.hadRegisterIKEvent)
      return;
    this.hadRegisterIKEvent = true;
    this.needBodyIkListener = upType == FixedUpdateFollow.UpdateType.BodyIKUpdate;
    this.needAimIkListener = upType == FixedUpdateFollow.UpdateType.AimIKUpdate;
    string beforeName;
    string afterName;
    this.GetIKEventName(out beforeName, out afterName);
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>(beforeName, new Action<CharacterObject>(this.OnIKEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>(afterName, new Action<CharacterObject>(this.OnIKEvent));
  }

  private void GetIKEventName(out string beforeName, out string afterName)
  {
    beforeName = this.needBodyIkListener ? "CharBeforeRefreshIK" : "CharAimBeforeRefreshIK";
    afterName = this.needBodyIkListener ? "CharAfterRefreshIK" : "CharAimAfterRefreshIK";
  }

  private void RmvAimEvent()
  {
    if (!this.hadRegisterIKEvent)
      return;
    string beforeName;
    string afterName;
    this.GetIKEventName(out beforeName, out afterName);
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>(beforeName, new Action<CharacterObject>(this.OnIKEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>(afterName, new Action<CharacterObject>(this.OnIKEvent));
    this.needBodyIkListener = false;
    this.needAimIkListener = false;
    this.hadRegisterIKEvent = false;
  }

  public void TryGetFollowGameObject()
  {
    if ((UnityEngine.Object) this.follow != (UnityEngine.Object) null)
      return;
    NamePointConfig componentInParent = this.transform.GetComponentInParent<NamePointConfig>();
    if ((UnityEngine.Object) componentInParent == (UnityEngine.Object) null)
      return;
    Transform trans = (Transform) null;
    if (componentInParent.TryGetOrAddPointObj(this.PointName, out trans))
      this.follow = trans.gameObject;
    this.updateType = FixedUpdateFollow.UpdateType.LateUpdate;
  }

  private void FixedUpdate()
  {
    if (this.updateType != FixedUpdateFollow.UpdateType.FixUpdate)
      return;
    this._Follow();
  }

  private void Update()
  {
    if (this.updateType != FixedUpdateFollow.UpdateType.Update)
      return;
    this._Follow();
  }

  private void OnAnimatorMove() => this._Follow();

  private void LateUpdate()
  {
    switch (this.updateType)
    {
      case FixedUpdateFollow.UpdateType.AimIKUpdate:
      case FixedUpdateFollow.UpdateType.BodyIKUpdate:
        if ((bool) (UnityEngine.Object) this.bindIKTarget && (this.updateType == FixedUpdateFollow.UpdateType.AimIKUpdate ? (this.bindIKTarget.AimIKEnabled ? 1 : 0) : (this.bindIKTarget.BodyIKEnable ? 1 : 0)) == 0)
        {
          this._Follow();
          return;
        }
        break;
    }
    if (this.updateType != FixedUpdateFollow.UpdateType.LateUpdate)
      return;
    this._Follow();
  }

  private bool IsValid()
  {
    return this.IsValidObject((UnityEngine.Object) this.follow) && this.IsValidObject((UnityEngine.Object) this.follow.transform) && this.IsValidObject((UnityEngine.Object) this) && this.IsValidObject((UnityEngine.Object) this.gameObject);
  }

  private void _Follow()
  {
    if (!this.IsValid())
      return;
    Vector3 position1;
    Quaternion rotation1;
    this.follow.transform.GetPositionAndRotation(out position1, out rotation1);
    Vector3 vector3 = this.positionOffset;
    if (this.scaleOffsetWithFollow && (UnityEngine.Object) this.follow != (UnityEngine.Object) null)
    {
      Vector3 lossyScale = this.follow.transform.lossyScale;
      vector3 = new Vector3(vector3.x * lossyScale.x, vector3.y * lossyScale.y, vector3.z * lossyScale.z);
    }
    Quaternion quaternion1 = this.isFollowRot ? rotation1 : Quaternion.identity;
    if (this.useReferenceRotation)
    {
      Transform transform = (bool) (UnityEngine.Object) this.bindIKTarget ? this.bindIKTarget.transform : ((bool) (UnityEngine.Object) this.follow ? this.rootObj : (Transform) null);
      quaternion1 = !((UnityEngine.Object) transform != (UnityEngine.Object) null) ? this.referenceRotation : transform.rotation * this.referenceRotation;
    }
    Vector3 position2 = position1 + quaternion1 * vector3;
    if (this.isMirror && (UnityEngine.Object) this.rootObj != (UnityEngine.Object) null)
    {
      Vector3 position3 = this.rootObj.InverseTransformPoint(position2);
      position3.x = -position3.x;
      position2 = this.rootObj.TransformPoint(position3);
    }
    Quaternion rotation2 = this.transform.rotation;
    if (this.isFollowRot)
    {
      Quaternion quaternion2 = rotation1;
      if (this.useReferenceRotation)
      {
        Transform transform = (bool) (UnityEngine.Object) this.bindIKTarget ? this.bindIKTarget.transform : ((bool) (UnityEngine.Object) this.follow ? this.follow.transform.root : (Transform) null);
        quaternion2 = !((UnityEngine.Object) transform != (UnityEngine.Object) null) ? this.referenceRotation : transform.rotation * this.referenceRotation;
      }
      rotation2 = quaternion2 * Quaternion.Euler(this.rotationOffset);
      this.gameObject.transform.SetPositionAndRotation(position2, rotation2);
    }
    else if (this.useGlobalRot && (bool) (UnityEngine.Object) this.rootObj)
      rotation2 = this.rootObj.rotation * Quaternion.Euler(this.globalRot);
    this.gameObject.transform.SetPositionAndRotation(position2, rotation2);
  }

  private void OnIKEvent(CharacterObject chara)
  {
    if ((UnityEngine.Object) this.bindIKTarget == (UnityEngine.Object) null || !this.bindIKTarget.Equals((object) chara))
      return;
    switch (this.updateType)
    {
      case FixedUpdateFollow.UpdateType.AimIKUpdate:
      case FixedUpdateFollow.UpdateType.BodyIKUpdate:
        this.IkUpdate(chara);
        break;
    }
  }

  private void IkUpdate(CharacterObject chara)
  {
    if (!this.IsValid())
      return;
    Vector3 position1;
    Quaternion rotation1;
    this.follow.transform.GetPositionAndRotation(out position1, out rotation1);
    Vector3 vector3 = this.positionOffset;
    if (this.scaleOffsetWithFollow && (UnityEngine.Object) this.follow != (UnityEngine.Object) null)
    {
      Vector3 lossyScale = this.follow.transform.lossyScale;
      vector3 = new Vector3(vector3.x * lossyScale.x, vector3.y * lossyScale.y, vector3.z * lossyScale.z);
    }
    Quaternion quaternion1 = this.isFollowRot ? rotation1 : Quaternion.identity;
    if (this.useReferenceRotation)
    {
      Transform transform = (bool) (UnityEngine.Object) this.bindIKTarget ? this.bindIKTarget.transform : ((bool) (UnityEngine.Object) this.follow ? this.follow.transform.root : (Transform) null);
      quaternion1 = !((UnityEngine.Object) transform != (UnityEngine.Object) null) ? this.referenceRotation : transform.rotation * this.referenceRotation;
    }
    Vector3 position2 = position1 + quaternion1 * vector3;
    if (this.isMirror && (UnityEngine.Object) this.rootObj != (UnityEngine.Object) null)
    {
      Vector3 position3 = this.rootObj.InverseTransformPoint(position2);
      position3.x = -position3.x;
      position2 = this.rootObj.TransformPoint(position3);
    }
    Quaternion rotation2 = this.transform.rotation;
    if (this.isFollowRot)
    {
      Quaternion quaternion2 = rotation1;
      if (this.useReferenceRotation)
      {
        Transform transform = (bool) (UnityEngine.Object) this.bindIKTarget ? this.bindIKTarget.transform : ((bool) (UnityEngine.Object) this.follow ? this.follow.transform.root : (Transform) null);
        quaternion2 = !((UnityEngine.Object) transform != (UnityEngine.Object) null) ? this.referenceRotation : transform.rotation * this.referenceRotation;
      }
      rotation2 = quaternion2 * Quaternion.Euler(this.rotationOffset);
    }
    else if (this.useGlobalRot && (bool) (UnityEngine.Object) this.rootObj)
      rotation2 = this.rootObj.rotation * Quaternion.Euler(this.globalRot);
    this.gameObject.transform.SetPositionAndRotation(position2, rotation2);
    if (!this.IsValidObject((UnityEngine.Object) this.originParent))
      return;
    this.gameObject.CustomActive(this.originParent.gameObject.activeSelf);
  }

  public enum UpdateType
  {
    Update,
    FixUpdate,
    LateUpdate,
    AimIKUpdate,
    BodyIKUpdate,
    ByParent,
  }
}
