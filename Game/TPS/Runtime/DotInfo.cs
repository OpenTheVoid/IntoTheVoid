// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DotInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Utility;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class DotInfo : IReference
{
  public float TimeStamp;
  public int Stack;
  public float Damage;
  public BeUnitSnapShot AttackerSnapShot;
  public int DirectUnitID;
  public BeUnitSnapShot ReceiverSnapShot;
  public BuffUnit SourceBuff;
  public ElementFlag ElementType;
  public float Duration;
  public float IntervalTime;
  public float CostHitPrice;
  public CollisionCastData CollisionCast;
  public DamageFlag DamageFlag;
  public DamageType DamageType;
  public float CritMult;
  public bool isDestroyed;
  private float intervalTimer;

  public float removeTimer { get; private set; }

  public void ResetTimers()
  {
    this.intervalTimer = 0.0f;
    this.isDestroyed = false;
    if ((double) this.Duration >= 0.0)
    {
      FormulaUtilities.ElementDotDuration elementDotDuration = FormulaCalculate.ElementDotDuration;
      elementDotDuration.Duration = (double) this.Duration;
      elementDotDuration.DotDuration = (double) this.GetDuration();
      this.removeTimer = (float) elementDotDuration.GetValue();
    }
    else
      this.removeTimer = (float) int.MaxValue;
  }

  public void Clear()
  {
    this.TimeStamp = 0.0f;
    this.Stack = 0;
    this.Damage = 0.0f;
    this.AttackerSnapShot?.Recycle();
    this.AttackerSnapShot = (BeUnitSnapShot) null;
    this.DirectUnitID = 0;
    this.ReceiverSnapShot?.Recycle();
    this.ReceiverSnapShot = (BeUnitSnapShot) null;
    this.SourceBuff = (BuffUnit) null;
    this.ElementType = ElementFlag.Null;
    this.Duration = 0.0f;
    this.IntervalTime = 0.0f;
    this.CostHitPrice = 0.0f;
    this.CollisionCast = (CollisionCastData) null;
    this.DamageFlag = DamageFlag.Null;
    this.DamageType = DamageType.Null;
    this.CritMult = 0.0f;
    this.isDestroyed = false;
    this.intervalTimer = 0.0f;
    this.removeTimer = 0.0f;
  }

  public void Update(float deltaTime)
  {
    if (this.isDestroyed)
      return;
    deltaTime *= 1000f;
    BuffSht buffSht = this.SourceBuff?.BuffSht;
    if (buffSht != null && buffSht.TimeStretch)
    {
      float num = (float) (this.ReceiverSnapShot?.owner?.TimeScale ?? 1.0);
      deltaTime *= num;
    }
    this.removeTimer -= deltaTime;
    this.intervalTimer += deltaTime;
    if ((double) this.IntervalTime >= 0.0 && (double) this.intervalTimer >= (double) this.IntervalTime && (double) this.removeTimer > -(double) this.IntervalTime)
    {
      this.intervalTimer -= this.IntervalTime;
      this.GiveDamage();
    }
    if ((double) this.removeTimer > 0.0)
      return;
    this.isDestroyed = true;
  }

  private float GetDuration()
  {
    if (this.AttackerSnapShot == null)
      return Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle ? 1f : 0.0f;
    AlliedUnit owner = this.AttackerSnapShot.owner as AlliedUnit;
    bool flag1 = owner == null;
    if (!flag1)
    {
      CampType? alliedType = owner.AlliedSht?.AlliedType;
      bool flag2;
      if (alliedType.HasValue)
      {
        switch (alliedType ?? default)
        {
          case CampType.Drone:
          case CampType.CharBuilding:
            flag2 = true;
            goto label_7;
        }
      }
      flag2 = false;
label_7:
      flag1 = !flag2;
    }
    if (flag1)
      return this.AttackerSnapShot.GetAttrValue(AttributeType.DotDuration);
    BeUnit originalCreator = owner.OriginalCreator;
    // ISSUE: explicit non-virtual call
    return originalCreator == null ? this.AttackerSnapShot.GetAttrValue(AttributeType.DotDuration) : (originalCreator.GetAttrValue(AttributeType.DotDuration, AttributeStateType.Final, false));
  }

  private void GiveDamage()
  {
    if (this.CollisionCast == null)
      this.SingleDamage();
    else
      this.ExtraAreaDamage();
  }

  private void SingleDamage()
  {
    BeUnit owner = this.ReceiverSnapShot.owner;
    if (!this.CheckValid(owner))
      return;
    DamageProcessInfo damageProcessInfo;
    if (!this.TryCreateDamageInfo(owner, out damageProcessInfo))
      damageProcessInfo?.Recycle();
    else if (!this.TryCreateHurtBoxes(owner, damageProcessInfo))
    {
      damageProcessInfo?.Recycle();
    }
    else
    {
      DamageProcessInfo damageInfo = this.InitDamageInfoByHurtBoxes(damageProcessInfo);
      Singleton<DotManager>.instance.CacheDamage(damageInfo);
      damageInfo.Recycle();
    }
  }

  private void ExtraAreaDamage()
  {
    if (this.CollisionCast == null)
      return;
    HashSet<Collider> colliderSet = IHashSetPool<Collider>.Get();
    if (!this.CollisionCast.TryGet(this, colliderSet))
    {
      IHashSetPool<Collider>.Release(colliderSet);
    }
    else
    {
      Dictionary<BeUnit, List<HurtBox>> dictionary = IDictionaryPool<BeUnit, List<HurtBox>>.Get();
      this.FilterTargetFromCollider(colliderSet, ref dictionary);
      BeUnit owner = this.AttackerSnapShot.owner;
      foreach (KeyValuePair<BeUnit, List<HurtBox>> keyValuePair in dictionary)
      {
        BeUnit key = keyValuePair.Key;
        if (this.CheckValid(key) && key.CheckCamp(owner, this.CollisionCast.Camp))
        {
          DamageProcessInfo damageProcessInfo;
          if (!this.TryCreateDamageInfo(key, out damageProcessInfo))
          {
            damageProcessInfo?.Recycle();
          }
          else
          {
            if (this.ElementType == ElementFlag.ELMT7)
            {
              damageProcessInfo.AddHurtBox(keyValuePair.Value);
              damageProcessInfo = this.InitDamageInfoByHurtBoxesOnlyDot(damageProcessInfo);
            }
            else
            {
              if (!this.TryCreateHurtBoxes(key, damageProcessInfo))
              {
                damageProcessInfo?.Recycle();
                return;
              }
              damageProcessInfo.AddHurtBox(keyValuePair.Value);
              damageProcessInfo = this.InitDamageInfoByHurtBoxes(damageProcessInfo);
            }
            Singleton<DotManager>.instance.CacheDamage(damageProcessInfo);
            damageProcessInfo.Recycle();
          }
        }
      }
      IDictionaryPool<BeUnit, List<HurtBox>>.Release(dictionary);
      IHashSetPool<Collider>.Release(colliderSet);
    }
  }

  private bool CheckValid(BeUnit receiver)
  {
    return receiver != null && receiver.ExcelID != 0 && !receiver.Invalid();
  }

  private bool TryCreateHurtBoxes(BeUnit receiver, DamageProcessInfo damageInfo)
  {
    HurtBox hurtBox;
    switch (receiver)
    {
      case EnemyUnit enemyUnit:
        hurtBox = enemyUnit.GetAttachPoint(TPSData.PointType.chest)?.BeHitBox;
        break;
      case InteractiveUnit interactiveUnit:
        hurtBox = interactiveUnit.GetAttachPoint(TPSData.PointType.chest)?.BeHitBox;
        break;
      default:
        hurtBox = receiver.beObject.GetPointGameObject(TPSData.PointType.chest).TryGetBeObject().HurtBox;
        break;
    }
    if ((Object) hurtBox == (Object) null)
      hurtBox = receiver.beObject.HurtBox;
    if ((Object) hurtBox == (Object) null)
      return false;
    hurtBox.hitPoint = hurtBox.GetPosition();
    hurtBox.hitNormal = Vector3.zero;
    hurtBox.hurtDis = 0.0f;
    damageInfo.AddHurtBox(hurtBox);
    return true;
  }

  private bool TryCreateDamageInfo(BeUnit receiver, out DamageProcessInfo damageProcessInfo)
  {
    damageProcessInfo = (DamageProcessInfo) null;
    if (this.AttackerSnapShot == null)
      return false;
    damageProcessInfo = ReferencePool.Acquire<DamageProcessInfo>();
    damageProcessInfo.Use();
    damageProcessInfo.attackerSnapShot = this.AttackerSnapShot.Use();
    damageProcessInfo.receiverSnapShot = Singleton<SnapShotManager>.instance.GetSnapShot(receiver);
    damageProcessInfo.directUnitID = this.DirectUnitID;
    damageProcessInfo.skillMult = 1f;
    damageProcessInfo.costHitPrice = this.CostHitPrice;
    damageProcessInfo.damageType = this.DamageType;
    damageProcessInfo.lossType = LossType.ElementDot;
    damageProcessInfo.sourceInfo = (IDamageSourceInfoBase) this.CreateSource();
    damageProcessInfo.elementInfo = this.CreateElementInfo();
    damageProcessInfo.criticalInfo = this.CreateCriticalInfo();
    damageProcessInfo.AddFlag(this.DamageFlag | DamageFlag.DontPlayHitAudio | DamageFlag.DontPlayWeaknessEffects | DamageFlag.DontShowGloss | DamageFlag.CanMaxDamage);
    return true;
  }

  private BuffSource CreateSource()
  {
    Vector3 position = this.ReceiverSnapShot.owner.beObject.transform.position;
    return new BuffSource(this.SourceBuff)
    {
      damageSourcePoint = position
    };
  }

  private ElementInfo CreateElementInfo()
  {
    ElementDamageInfo elementDamageInfo = new ElementDamageInfo()
    {
      OriginDamage = this.Damage
    };
    return new ElementInfo(new OneElement()
    {
      ElementFlag = this.ElementType,
      Damage = elementDamageInfo
    });
  }

  private CriticalInfo CreateCriticalInfo()
  {
    return new CriticalInfo() { critMult = this.CritMult };
  }

  private DamageProcessInfo InitDamageInfoByHurtBoxes(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo.HurtBoxes == null || ((IReadOnlyCollection<HurtBox>) damageProcessInfo.HurtBoxes).Count == 0)
      return damageProcessInfo;
    HurtBox hurtBox = damageProcessInfo.HurtBoxes[0];
    ElementInfo.ResetElement(damageProcessInfo);
    ElementInfo.UpdateRate(damageProcessInfo, hurtBox);
    damageProcessInfo.hurtBox = hurtBox;
    return damageProcessInfo;
  }

  private DamageProcessInfo InitDamageInfoByHurtBoxesOnlyDot(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo.HurtBoxes == null || ((IReadOnlyCollection<HurtBox>) damageProcessInfo.HurtBoxes).Count == 0)
      return damageProcessInfo;
    HurtBox hurtBox1 = damageProcessInfo.HurtBoxes[0];
    ElementInfo.ResetElement(damageProcessInfo);
    IReadOnlyList<OneElement> elements = damageProcessInfo.elementInfo.Elements;
    IReadOnlyList<HurtBox> hurtBoxes = damageProcessInfo.HurtBoxes;
    int count = ((IReadOnlyCollection<HurtBox>) hurtBoxes).Count;
    float num = hurtBox1.GetPriority(elements);
    for (int index = 1; index < count; ++index)
    {
      HurtBox hurtBox2 = hurtBoxes[index];
      if (!((Object) hurtBox2 == (Object) null))
      {
        float priority = hurtBox2.GetPriority(elements);
        if ((double) priority > (double) num)
        {
          hurtBox1 = hurtBox2;
          num = priority;
        }
      }
    }
    ElementInfo.UpdateRate(damageProcessInfo, hurtBox1);
    damageProcessInfo.hurtBox = hurtBox1;
    return damageProcessInfo;
  }

  private void FilterTargetFromCollider(
    HashSet<Collider> colliders,
    ref Dictionary<BeUnit, List<HurtBox>> dictionary)
  {
    if (colliders == null || colliders.Count == 0)
      return;
    BeObject beObject = this.AttackerSnapShot?.owner?.beObject;
    if ((Object) beObject == (Object) null)
      return;
    Vector3 vector3_1 = MathUtility.TransformPoint(beObject.gameObject.transform.position, beObject.gameObject.transform.rotation, this.CollisionCast.center);
    MyLayerMask impactLayers = this.CollisionCast.ImpactLayers;
    foreach (Collider collider in colliders)
    {
      if (!((Object) collider == (Object) null))
      {
        HurtBox cachedComponent = GameObjectExtensions.GetCachedComponent<HurtBox>(collider.gameObject);
        if (!((Object) cachedComponent == (Object) null))
        {
          Collider hurtCollider = cachedComponent.hurtCollider;
          if (!((Object) hurtCollider == (Object) null))
          {
            Vector3 center = hurtCollider.bounds.center;
            Vector3 vector3_2 = collider.ClosestPoint(vector3_1);
            if ((double) (vector3_2 - vector3_1).sqrMagnitude < (double) Mathf.Epsilon)
            {
              RaycastHit hitInfo;
              vector3_2 = Physics.Linecast(vector3_1, center, out hitInfo, (int) impactLayers) ? hitInfo.point : center;
            }
            cachedComponent.hitPoint = vector3_2;
            Vector3 vector3_3 = vector3_2 - vector3_1;
            float magnitude = vector3_3.magnitude;
            cachedComponent.hitNormal = vector3_3 / magnitude;
            cachedComponent.hurtDis = magnitude;
            BeUnit key = cachedComponent.TryGetOwnerBeObject()?.beUnit ?? collider.gameObject.TryGetBeUnit();
            if (key != null && !(key is EntityUnit))
            {
              List<HurtBox> hurtBoxList;
              if (dictionary.TryGetValue(key, out hurtBoxList))
                hurtBoxList.Add(cachedComponent);
              else
                dictionary.Add(key, new List<HurtBox>()
                {
                  cachedComponent
                });
            }
          }
        }
      }
    }
  }
}
