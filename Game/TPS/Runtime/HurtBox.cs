// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.HurtBox
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[RequireComponent(typeof (Collider))]
public class HurtBox : MonoBehaviour
{
  public Collider hurtCollider;
  public GameObject FollowGameObject;
  public GameObject BindGameObject;
  public bool IKFollow;
  private AttachPointSht _attachPointSht;
  private BeObject _ownerGo;
  private static Color[] _glossColorArray;
  private const int ColorCount = 4;
  private bool _isRegisteredToJobsSystem;
  private int _jobsSystemIndex = -1;
  private HashSet<string> _sharedBoneNames;
  private Vector3 _cachedBoundsCenter;
  private int _lastBoundsUpdateFrame = -1;
  private Vector3 _lastClosestPointOrigin;
  private Vector3 _lastClosestPointResult;

  public Vector3 hitPoint { get; set; }

  public Vector3 hitNormal { get; set; }

  public float hurtDis { get; set; }

  public BeAttachPointUnit AttachPointUnit { get; set; }

  public string[] GlossPrefabName { get; set; }

  private bool showDamageText
  {
    get
    {
      BeAttachPointUnit attachPointUnit = this.AttachPointUnit;
      return attachPointUnit == null || attachPointUnit.ShowDamageText;
    }
  }

  public void Start() => this.RegisterToJobsSystem();

  public void OnDestroy()
  {
    this.UnregisterFromJobsSystem();
    this.ReleaseHurtBox();
  }

  public void Init(BeObject ownerBeObject)
  {
    this.hurtCollider = this.GetComponent<Collider>();
    this._ownerGo = ownerBeObject;
    UnitSurfaceIdentifier component = this.hurtCollider.gameObject.GetComponent<UnitSurfaceIdentifier>();
    if (!((Object) component != (Object) null))
      return;
    component.flag = this.AttachPointUnit?.attachPointSht?.MaterialType ?? default;
    component.show = this.AttachPointUnit?.attachPointSht?.MaterialTypeShow ?? default;
  }

  public AttachPointSht GetAttachPointSht() => this._attachPointSht;

  public void InitAttachPoint(AttachPointSht attachPointSht)
  {
    this._attachPointSht = attachPointSht;
    this.GlossPrefabName = this._attachPointSht.GlossPrefabName;
    HurtBox.InitGlossData();
  }

  public bool IsWeakness
  {
    get
    {
      AttachPointSht attachPointSht = this._attachPointSht;
      return attachPointSht != null && (double) attachPointSht.AttachFix >= 1.5;
    }
  }

  public void SetSharedBoneNames(HashSet<string> boneNames) => this._sharedBoneNames = boneNames;

  public void ShowGloss(DamageProcessInfo damageProcessInfo)
  {
    if ((Object) this._ownerGo == (Object) null || this._ownerGo.skinRenderGroup == null || this._attachPointSht == null || !this._attachPointSht.GlossBool || this._attachPointSht.GlossPrefabName == null)
      return;
    int colorTweenIndex = this.GetColorTweenIndex(damageProcessInfo);
    int[] numArray = IArrayPool<int>.Get(this._attachPointSht.GlossPrefabName.Length);
    try
    {
      for (int index = 0; index < this._attachPointSht.GlossPrefabName.Length; ++index)
        numArray[index] = colorTweenIndex;
      DamagePerformanceManager.ExecuteHurtBoxHitAnimation(this._ownerGo.skinRenderGroup, damageProcessInfo, this._attachPointSht.GlossPrefabName, numArray);
    }
    finally
    {
      IArrayPool<int>.Release(numArray);
    }
  }

  public bool CanShowGloss()
  {
    return !((Object) this._ownerGo == (Object) null) && this._ownerGo.skinRenderGroup != null && this._attachPointSht != null && this._attachPointSht.GlossBool && this._attachPointSht.GlossPrefabName != null;
  }

  public int GetColorTweenIndex(DamageProcessInfo damageProcessInfo)
  {
    int colorTweenIndex = 0;
    if (this.IsWeakness)
      colorTweenIndex = 2;
    return colorTweenIndex;
  }

  private static void InitGlossData()
  {
    if (HurtBox._glossColorArray != null)
      return;
    Color[] attachPointGlossColor = GameConfigUtilities.AttachPointGlossColor;
    if (attachPointGlossColor.Length < 4)
    {
      LogManager.LogError($"@策划 GameConfigUtilities.AttachPointGlossColor长度小于{4}");
    }
    else
    {
      float[] pointGlossIntensity = GameConfigUtilities.AttachPointGlossIntensity;
      if (pointGlossIntensity.Length < 4)
      {
        LogManager.LogError($"@策划 GameConfigUtilities.AttachPointGlossIntensity长度小于{4}");
      }
      else
      {
        HurtBox._glossColorArray = new Color[4];
        for (int index = 0; index < HurtBox._glossColorArray.Length; ++index)
          HurtBox._glossColorArray[index] = new Color(attachPointGlossColor[index].r * Mathf.Pow(2f, pointGlossIntensity[0]), attachPointGlossColor[index].g * Mathf.Pow(2f, pointGlossIntensity[0]), attachPointGlossColor[index].b * Mathf.Pow(2f, pointGlossIntensity[0]));
      }
    }
  }

  private void RegisterToJobsSystem()
  {
    if (this._isRegisteredToJobsSystem || (Object) this.FollowGameObject == (Object) null)
      return;
    Singleton<HurtBoxFollowManager>.GetInstance().RegisterHurtBoxDeferred(this, this.FollowGameObject.transform);
  }

  private void UnregisterFromJobsSystem()
  {
    if (!this._isRegisteredToJobsSystem)
      return;
    Singleton<HurtBoxFollowManager>.GetInstance().UnregisterHurtBoxDeferred(this);
  }

  public void SetJobsSystemActive(bool active)
  {
    if (!this._isRegisteredToJobsSystem)
      return;
    Singleton<HurtBoxFollowManager>.GetInstance()?.SetHurtBoxActive(this, active);
  }

  public void Clear() => this.ReleaseHurtBox();

  public void ReleaseHurtBox()
  {
    this.GlossPrefabName = (string[]) null;
    this._sharedBoneNames = (HashSet<string>) null;
  }

  public void SetOwnerBeObject(BeObject beObject)
  {
    if ((Object) this._ownerGo == (Object) beObject)
      return;
    this._ownerGo = beObject;
    if (!((Object) this.BindGameObject != (Object) null))
      return;
    this.BindGameObject.SetActive(true);
    if (!(bool) (Object) this._ownerGo)
      return;
    this._ownerGo.SetPointActiveByName(this.BindGameObject.name, true);
  }

  public void EnableCollider(bool enable)
  {
    if ((Object) this.hurtCollider == (Object) null)
      return;
    this.hurtCollider.enabled = enable;
  }

  public bool ShowOrHideDamageText() => this.showDamageText;

  public Vector3 GetClosestPoint(Vector3 origin)
  {
    if ((double) Vector3.SqrMagnitude(origin - this._lastClosestPointOrigin) < 9.9999997473787516E-05)
      return this._lastClosestPointResult;
    if ((Object) this.hurtCollider == (Object) null)
      return this.transform.position;
    Vector3 closestPoint = this.hurtCollider.ClosestPoint(origin);
    this._lastClosestPointOrigin = origin;
    this._lastClosestPointResult = closestPoint;
    return closestPoint;
  }

  public Vector3 GetCachedBoundsCenter()
  {
    if (Time.frameCount == this._lastBoundsUpdateFrame)
      return this._cachedBoundsCenter;
    this._cachedBoundsCenter = !((Object) this.hurtCollider != (Object) null) ? this.transform.position : this.hurtCollider.bounds.center;
    this._lastBoundsUpdateFrame = Time.frameCount;
    return this._cachedBoundsCenter;
  }

  public Vector3 GetPosition() => this.transform.position;

  public Vector3 GetHitPosition()
  {
    return !(this.hitPoint == Vector3.zero) ? this.hitPoint : this.GetPosition();
  }

  public Vector3 GetRotation() => this.transform.localEulerAngles;

  public BeObject TryGetOwnerBeObject() => this._ownerGo;

  public void ShowOrHideOn(bool show)
  {
    this.EnableCollider(show);
    if (!((Object) this.BindGameObject != (Object) null))
      return;
    this.BindGameObject.SetActive(show);
    if (!(bool) (Object) this._ownerGo)
      return;
    this._ownerGo.SetPointActiveByName(this.BindGameObject.name, show);
  }

  public float GetCapsuleColliderHeight()
  {
    return this.hurtCollider is CapsuleCollider hurtCollider ? hurtCollider.height : 0.0f;
  }

  public float GetCapsuleColliderRadius()
  {
    return this.hurtCollider is CapsuleCollider hurtCollider ? hurtCollider.radius : 0.0f;
  }

  public void DamageProcess(DamageProcessInfo damageProcessInfo)
  {
    this.AttachPointUnit?.DamageProcess(damageProcessInfo);
  }

  public void DamagePerformanceProcess(DamageProcessInfo damageProcessInfo)
  {
    this.AttachPointUnit?.DamagePerformanceProcess(damageProcessInfo);
  }

  public float GetPriority(IReadOnlyList<OneElement> elementInfos)
  {
    if (elementInfos == null || ((IReadOnlyCollection<OneElement>) elementInfos).Count == 0)
      return 0.0f;
    BeAttachPointUnit attachPointUnit = this.AttachPointUnit;
    if (attachPointUnit == null || attachPointUnit.IsFollowInvincible || attachPointUnit.IsSelfInvincible)
      return 0.0f;
    float attachFix = attachPointUnit.GetAttachFix();
    if (((IReadOnlyCollection<OneElement>) elementInfos).Count == 1)
    {
      OneElement elementInfo = elementInfos[0];
      return (attachPointUnit.GetElementRate(elementInfo.ElementFlag) + attachPointUnit.GetElementExtraRate(elementInfo.ElementFlag)) * attachFix;
    }
    float num1 = 0.0f;
    float num2 = 0.0f;
    bool flag = false;
    int num3 = 0;
    for (int count = ((IReadOnlyCollection<OneElement>) elementInfos).Count; num3 < count; ++num3)
    {
      OneElement elementInfo = elementInfos[num3];
      float originDamage = elementInfo.Damage.OriginDamage;
      if ((double) originDamage > 0.0)
      {
        flag = true;
        ElementFlag elementFlag = elementInfo.ElementFlag;
        float num4 = (attachPointUnit.GetElementRate(elementFlag) + attachPointUnit.GetElementExtraRate(elementFlag)) * attachFix;
        num1 += num4 * originDamage;
        num2 += originDamage;
      }
    }
    return !flag ? 0.0f : num1 / num2;
  }
}
