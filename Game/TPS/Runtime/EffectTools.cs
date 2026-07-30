// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EffectTools
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using TPSFramework;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class EffectTools
{
  public static int ExcelID_WANGCAI = 20000050;
  public static int ExcelID_MECH = 16100062;

  public static void AddMaterial(BeObject beObject, int materialID, float duration)
  {
    if (materialID == 0 || (Object) beObject == (Object) null)
      return;
    string path = "";
    if (!ResourceSheetMananger.GetPath(materialID, ref path))
      return;
    ResourceManager.LoadAsset<Material>(AssetPathUtility.GetVFXMaterialAsset(path), (CallBack<Material>) (material => beObject.skinRenderGroup.AddMat(material, duration)));
  }

  public static void CreatHomingEffect(BeUnit beUnit, CharacterAsset charaAsset)
  {
    if ((Object) charaAsset == (Object) null || charaAsset.homingEffectID == 0 || charaAsset.homingEffectDuration == 0)
      return;
    int homingEffectId = charaAsset.homingEffectID;
    float homingEffectScale = charaAsset.homingEffectScale;
    int homingEffectDuration = charaAsset.homingEffectDuration;
    Vector3 position = beUnit.beObject.transform.position;
    Quaternion rotation = beUnit.beObject.transform.rotation;
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = homingEffectId,
      Position = position,
      Rotation = rotation,
      Scale = Vector3.one * homingEffectScale,
      Independent = true,
      ForceFollow = false,
      Parent = (GameObject) null,
      ForceFollowObject = (GameObject) null,
      PosOffset = Vector3.zero,
      DurationTime = (float) homingEffectDuration,
      OriginalCreator = beUnit
    };
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, (LoadSuccessesNextFrameCallBack) (effect =>
    {
      if (!(bool) (Object) effect || !(bool) (Object) beUnit.beObject)
        return;
      SkinnedMeshRenderer component1 = beUnit.beObject.transform.Find("DieMesh")?.GetComponent<SkinnedMeshRenderer>();
      if (!(bool) (Object) component1 || effect.transform.childCount <= 0)
        return;
      foreach (Transform transform in effect.transform.GetChild(0))
      {
        if (transform.name.StartsWith("DieShape"))
        {
          ParticleSystem component2 = transform.GetComponent<ParticleSystem>();
          if (!(bool) (Object) component2)
            break;
          ParticleSystem.ShapeModule shape = component2.shape;
          (shape).skinnedMeshRenderer = component1;
        }
      }
    }));
  }

  public static void CreateBeHitEffect(DamageProcessInfo damageInfo)
  {
    PerformanceInfo performanceInfo = damageInfo.performanceInfo;
    if (performanceInfo.EffectData.effectID == 0)
      return;
    BeObject beObject = damageInfo.Attacker?.beObject;
    if ((Object) beObject == (Object) null)
      return;
    BeUnit receiver = damageInfo.Receiver;
    if (receiver == null)
      return;
    Vector3 forward = beObject.gameObject.transform.position - performanceInfo.EffectData.position;
    int uid = receiver.UID;
    EffectCompose effectCompose = new EffectCompose();
    ref EffectCompose local1 = ref effectCompose;
    FollowEffectData effectData = performanceInfo.EffectData;
    int effectId = effectData.effectID;
    local1.ExcelID = effectId;
    ref EffectCompose local2 = ref effectCompose;
    effectData = performanceInfo.EffectData;
    Vector3 position = effectData.position;
    local2.Position = position;
    effectCompose.Rotation = Quaternion.LookRotation(forward);
    ref EffectCompose local3 = ref effectCompose;
    effectData = performanceInfo.EffectData;
    Vector3 scale = effectData.scale;
    local3.Scale = scale;
    effectCompose.Independent = true;
    effectCompose.ForceFollow = false;
    effectCompose.DurationTime = 1f;
    effectCompose.FollowRotation = false;
    ref EffectCompose local4 = ref effectCompose;
    effectData = performanceInfo.EffectData;
    BeUnit caster = effectData.Caster;
    local4.OriginalCreator = caster;
    EffectCompose compose = effectCompose;
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
  }

  public static void CreatDeadEffect(BeUnit beUnit, CharacterAsset charaAsset)
  {
    if ((Object) charaAsset == (Object) null || charaAsset.deadEffectID == 0 || charaAsset.deadEffectDuration == 0)
      return;
    int deadEffectId = charaAsset.deadEffectID;
    float deadEffectScale = charaAsset.deadEffectScale;
    int deadEffectDuration = charaAsset.deadEffectDuration;
    Vector3 position = beUnit.beObject.transform.position;
    Quaternion rotation = beUnit.beObject.transform.rotation;
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = deadEffectId,
      Position = position,
      Rotation = rotation,
      Scale = Vector3.one * deadEffectScale,
      Independent = true,
      ForceFollow = false,
      Parent = (GameObject) null,
      ForceFollowObject = (GameObject) null,
      PosOffset = Vector3.zero,
      DurationTime = (float) deadEffectDuration,
      OriginalCreator = beUnit
    };
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, (LoadSuccessesNextFrameCallBack) (effect =>
    {
      if (!(bool) (Object) effect || !(bool) (Object) beUnit.beObject)
        return;
      SkinnedMeshRenderer component1 = beUnit.beObject.transform.Find("DieMesh")?.GetComponent<SkinnedMeshRenderer>();
      if (!(bool) (Object) component1 || effect.transform.childCount <= 0)
        return;
      foreach (Transform transform in effect.transform.GetChild(0))
      {
        if (transform.name.StartsWith("DieShape"))
        {
          ParticleSystem component2 = transform.GetComponent<ParticleSystem>();
          if (!(bool) (Object) component2)
            break;
          ParticleSystem.ShapeModule shape = component2.shape;
          (shape).skinnedMeshRenderer = component1;
        }
      }
    }));
  }

  public static void CreateDecal(DamageProcessInfo damageInfo)
  {
    PerformanceInfo performanceInfo = damageInfo.performanceInfo;
    if (performanceInfo.SurfaceID == 0)
      return;
    BeUnit attacker = damageInfo.Attacker;
    if ((Object) attacker?.beObject == (Object) null)
      return;
    BeUnit receiver = damageInfo.Receiver;
    if (receiver == null || (Object) damageInfo.hurtBox == (Object) null)
      return;
    if (performanceInfo.SurfaceID < 60000000 && performanceInfo.SurfaceID > 0)
    {
      object[] objArray = new object[4]
      {
        (object) performanceInfo.SurfaceID,
        (object) attacker.ExcelID,
        (object) receiver.ExcelID,
        null
      };
      BaseUnit originalSkillOrBuff = damageInfo.originalSkillOrBuff;
      objArray[3] = (object) (originalSkillOrBuff != null ? originalSkillOrBuff.ExcelID : 0);
      LogManager.LogError(string.Format("贴花ID异常{0},攻击者{1},受击者{2},伤害来源{3}", objArray));
    }
    else
    {
      Vector3 hitPoint = damageInfo.hurtBox.hitPoint;
      if (!Util.IsPossiblyVisible(Singleton<CameraManager>.instance.MainCamera, hitPoint, 1.2f))
        return;
      Vector3 normal = attacker.beObject.gameObject.transform.position - hitPoint;
      MaterialType materialType = MaterialType.Null;
      if ((double) receiver.GetAttrValue(AttributeType.CurShd, AttributeStateType.Final, false) > 0.0)
        receiver.TryGetShieldMaterialType(out materialType);
      Singleton<SurfaceManager>.instance.SpawnEffect(performanceInfo.SurfaceID, hitPoint, normal, damageInfo.hurtBox.gameObject, (Object) receiver.beObject == (Object) null ? (GameObject) null : receiver.beObject.gameObject, damageInfo.HasFlag(DamageFlag.PlayDecalAudio), damageInfo.hitWeakness, materialType);
    }
  }

  public static async UniTask EnemyBornEffect(
    Vector3 spawnerPos,
    EnemySht enemySht,
    EnemyUnit enemyUnit,
    EnemyAsset objectAsset)
  {
    int bornEffect = objectAsset.bornEffect;
    int bornTime = objectAsset.bornTime;
    float bornScale = objectAsset.bornScale;
    bool scaleWithEnemy = objectAsset.scaleWithEnemy;
    if (bornEffect == 0)
      return;
    CommonEntityObject logic = (await EntityExtension.ShowCommonEntityAsync(bornEffect)).Logic as CommonEntityObject;
    if ((bool) (Object) logic)
    {
      logic.transform.position = spawnerPos;
      if (scaleWithEnemy)
        logic.transform.localScale = Vector3.one;
      logic.transform.localScale *= bornScale;
    }
    UniRx.Async.UniTaskExtensions.Forget(EffectTools.AsyncHideEntity(bornTime, logic));
    await UniTask.Delay(bornTime, cancellationToken: GameGlobalManager.Token.Token);
  }

  private static async UniTask AsyncHideEntity(int bornTime, CommonEntityObject bornObj)
  {
    await UniTask.Delay(bornTime + 1000, cancellationToken: GameGlobalManager.Token.Token);
    if (!((Object) bornObj != (Object) null))
      return;
    EntityExtension.HideCommonEntity((BaseObject) bornObj);
  }

  public static async UniTask EnemyWarningEffect(
    Vector3 spawnerPos,
    EnemySht enemySht,
    EnemyUnit enemyUnit,
    EnemyAsset objectAsset)
  {
    int showEffect = objectAsset.showEffect;
    int showTime = objectAsset.showTime;
    float showScale = objectAsset.showScale;
    bool scaleWithEnemy = objectAsset.scaleWithEnemy;
    if (showEffect != 0)
    {
      CommonEntityObject logic = (await EntityExtension.ShowCommonEntityAsync(showEffect)).Logic as CommonEntityObject;
      if ((bool) (Object) logic)
      {
        if (!enemyUnit.Invalid())
          enemyUnit.beObject.ChangeAIState(false);
        logic.transform.position = spawnerPos;
        if (scaleWithEnemy)
          logic.transform.localScale = Vector3.one;
        logic.transform.localScale *= showScale;
        UniRx.Async.UniTaskExtensions.Forget(EffectTools.AsyncHideEntity(showTime, logic));
      }
    }
    await UniTask.Delay(showTime, cancellationToken: GameGlobalManager.Token.Token);
    enemyUnit.SetStateMachine("STATE_SPAWNING");
  }

  public static void ChangeMaterial(BeObject beObject, MaterialValueType[] deadMaterialValueTypes)
  {
    if (deadMaterialValueTypes == null)
      return;
    foreach (MaterialValueType materialValueType in deadMaterialValueTypes)
    {
      string materialName = materialValueType.materialName;
      materialValueType.materialValueType.Play(beObject, materialName);
    }
  }
}
