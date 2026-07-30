// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventBeHitEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Utility;
using DG.Tweening;
using DG.Tweening.Core;
using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.UI;



#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventBeHitEffect : IGameEvent
{
  private CommonEntityData _effect_hit;
  private CommonEntityData _effect_hitShield;
  private CommonEntityData _effectLowHpWarning;
  private Queue<GameEventBeHitEffect.DirLongTimeEffect> dirLongTimeEffectData;
  private CoroutineHandle updateHandle;
  private bool isMoribund;
  private TeamUnit teamUnit;
  private CharacterUnit curChara;
  private Image[] hitChilds;
  private Sequence[] hitSeq;
  private Image[] hitShieldChilds;
  private Sequence[] hitShieldSeq;

  public override string GameEventTag => nameof (GameEventBeHitEffect);

  private static int RES_CHARACTER_HIT_UI => 61231020;

  private static int RES_CHARACTER_HIT_SHIELD_UI => 61231030;

  private static int RES_CHARACTER_HIT_TARGET_UI => 61231019;

  private static int RES_LOW_HP_WARNING => 61231021;

  private Transform Parent => Singleton<SkillUIManager>.instance.GetScreenEffectCanvas();

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this.teamUnit = baseUnit as TeamUnit;
    if (this.teamUnit == null)
      return;
    if ((UnityEngine.Object) this.Parent == (UnityEngine.Object) null)
      Opsive.Shared.Events.EventHandler.RegisterEvent("OnLoadCF2", new Action(this.Wait));
    else
      this.Wait();
  }

  private void Wait()
  {
    this.CreateEffects();
    this.StartUpdate();
    Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>(this.GameEventTag, new Action<DamageProcessInfo>(this.EventListenImplement));
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterUnit>("OnCharaShow", new Action<CharacterUnit>(this.ChangeCharacter));
    Opsive.Shared.Events.EventHandler.RegisterEvent<DialogueType>("EnterDialogue", new Action<DialogueType>(this.DisableHpWarningEffect));
    Opsive.Shared.Events.EventHandler.RegisterEvent<DialogueType>("ExitDialogue", new Action<DialogueType>(this.EnableHpWarningEffect));
    Opsive.Shared.Events.EventHandler.RegisterEvent("GameEnd", new Action(this.GameEnd));
  }

  public override void UnInit()
  {
    if (this.curChara != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, float, float>((object) this.curChara, "OnAttrValueChange", new Action<int, float, float>(this.EventListenHp));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>(this.GameEventTag, new Action<DamageProcessInfo>(this.EventListenImplement));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterUnit>("OnCharaShow", new Action<CharacterUnit>(this.ChangeCharacter));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DialogueType>("EnterDialogue", new Action<DialogueType>(this.DisableHpWarningEffect));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DialogueType>("ExitDialogue", new Action<DialogueType>(this.EnableHpWarningEffect));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("GameEnd", new Action(this.GameEnd));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OnLoadCF2", new Action(this.Wait));
    Timing.KillCoroutines(this.updateHandle);
    this.RemoveAllDirLongTimeEffectData();
    if (this._effect_hit != null)
    {
      EntityExtension.HideEntityWithLoading(this._effect_hit.Id);
      this._effect_hit = (CommonEntityData) null;
    }
    if (this._effect_hitShield != null)
    {
      EntityExtension.HideEntityWithLoading(this._effect_hitShield.Id);
      this._effect_hitShield = (CommonEntityData) null;
    }
    if (this._effectLowHpWarning != null)
    {
      EntityExtension.HideEntityWithLoading(this._effectLowHpWarning.Id);
      this._effectLowHpWarning = (CommonEntityData) null;
    }
    this.hitChilds = (Image[]) null;
    this.hitShieldChilds = (Image[]) null;
    if (this.hitSeq != null)
    {
      for (int index = 0; index < this.hitSeq.Length; ++index)
      {
        if (this.hitSeq[index] != null && TweenExtensions.IsActive((Tween) this.hitSeq[index]))
          TweenExtensions.Kill((Tween) this.hitSeq[index]);
        this.hitSeq[index] = (Sequence) null;
      }
      this.hitSeq = (Sequence[]) null;
    }
    if (this.hitShieldSeq == null)
      return;
    for (int index = 0; index < this.hitShieldSeq.Length; ++index)
    {
      if (this.hitShieldSeq[index] != null && TweenExtensions.IsActive((Tween) this.hitShieldSeq[index]))
        TweenExtensions.Kill((Tween) this.hitShieldSeq[index]);
      this.hitShieldSeq[index] = (Sequence) null;
    }
    this.hitShieldSeq = (Sequence[]) null;
  }

  private void ChangeCharacter(CharacterUnit characterUnit)
  {
    if (characterUnit.IsNetworkedPlayer())
      return;
    if (this.curChara != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, float, float>((object) this.curChara, "OnAttrValueChange", new Action<int, float, float>(this.EventListenHp));
    if (characterUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, float, float>((object) characterUnit, "OnAttrValueChange", new Action<int, float, float>(this.EventListenHp));
    this.curChara = characterUnit;
    this.RefreshLowHpWarningEffect(characterUnit);
  }

  private void EventListenImplement(DamageProcessInfo damageProcessInfo)
  {
    if (this.curChara != damageProcessInfo.Receiver)
      return;
    this.TakeEnemyDirEffect(damageProcessInfo);
    this.TakeEnemyDirLongTimeEffect(damageProcessInfo);
  }

  private void CreateEffects()
  {
    this._effect_hit = EntityExtension.ShowCommonEntity(GameEventBeHitEffect.RES_CHARACTER_HIT_UI, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.SetParent(this.Parent);
      RectTransform transform = entity.transform as RectTransform;
      entity.transform.localPosition = Vector3.zero;
      entity.transform.localScale = Vector3.one;
      transform.offsetMin = Vector2.zero;
      transform.offsetMax = Vector2.zero;
      this.hitChilds = entity.transform.GetComponentsInChildren<Image>(true);
      this.hitSeq = new Sequence[this.hitChilds.Length];
      if (this.hitChilds == null)
        return;
      foreach (Component hitChild in this.hitChilds)
        hitChild.gameObject.UICustomActive(false);
    }));
    this._effect_hitShield = EntityExtension.ShowCommonEntity(GameEventBeHitEffect.RES_CHARACTER_HIT_SHIELD_UI, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.SetParent(this.Parent);
      RectTransform transform = entity.transform as RectTransform;
      entity.transform.localPosition = Vector3.zero;
      entity.transform.localScale = Vector3.one;
      transform.offsetMin = Vector2.zero;
      transform.offsetMax = Vector2.zero;
      this.hitShieldChilds = entity.transform.GetComponentsInChildren<Image>(true);
      this.hitShieldSeq = new Sequence[this.hitShieldChilds.Length];
      if (this.hitShieldChilds == null)
        return;
      foreach (Component hitShieldChild in this.hitShieldChilds)
        hitShieldChild.gameObject.UICustomActive(false);
    }));
    this._effectLowHpWarning = EntityExtension.ShowCommonEntity(GameEventBeHitEffect.RES_LOW_HP_WARNING, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.SetParent(this.Parent);
      entity.transform.localPosition = Vector3.zero;
      entity.transform.localScale = Vector3.one;
      entity.Visible = false;
      RectTransform transform = entity.transform as RectTransform;
      transform.offsetMin = Vector2.zero;
      transform.offsetMax = Vector2.zero;
    }));
  }

  private void StartUpdate()
  {
    this.dirLongTimeEffectData = new Queue<GameEventBeHitEffect.DirLongTimeEffect>();
    this.updateHandle = Timing.CallContinuously((float) int.MaxValue, new Action(this.UpdateEnemyDirLongTimeEffect));
  }

  private void EventListenHp(int attr, float finalValue, float changedValue)
  {
    switch (attr)
    {
      case 1:
      case 2:
        float attrValue = this.curChara.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
        this.LowHpWarningEffect(finalValue, attrValue);
        break;
    }
  }

  private void TakeEnemyDirEffect(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo.attackerSnapShot == null || damageProcessInfo.attackerSnapShot.attackerPosition == Vector3.positiveInfinity)
      return;
    Vector3 from = damageProcessInfo.attackerSnapShot.attackerPosition - Singleton<CharacterManager>.instance.CharacterObj.BeObject.transform.position;
    Vector3 forward = Singleton<CameraManager>.instance.MainCamera.transform.forward;
    from.y = 0.0f;
    forward.y = 0.0f;
    int areaID;
    if (!this.TryGetEnemyDirEffectAreaNum(Vector3.SignedAngle(from, forward, Vector3.up), out areaID))
      return;
    if ((damageProcessInfo.lossType & LossType.LossTheHp) != LossType.Null)
    {
      this.HitArea(areaID);
    }
    else
    {
      if ((damageProcessInfo.lossType & LossType.LossTheShield) == LossType.Null)
        return;
      this.HitShieldArea(areaID);
    }
  }

  private void HitArea(int areaID)
  {
    if (this.hitSeq == null)
      return;
    if (this.hitSeq.Length < areaID)
    {
      LogManager.LogError($"@策划 子物体数量不对，找不到区域编号为{areaID}的子物体，请检查预制体");
    }
    else
    {
      Image hitChild = this.hitChilds[areaID - 1];
      if ((UnityEngine.Object) hitChild != (UnityEngine.Object) null)
        hitChild.gameObject.UICustomActive(true);
      Sequence t = this.hitSeq[areaID - 1];
      if (t != null)
      {
        if (TweenExtensions.IsActive((Tween) t))
          TweenExtensions.Restart((Tween) t);
        else
          this.NewSequence(areaID, hitChild);
      }
      else
        this.NewSequence(areaID, hitChild);
    }
  }

  private void NewSequence(int areaID, Image hitChild)
  {
    Sequence sequence = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    TweenSettingsExtensions.OnPause<Sequence>(TweenSettingsExtensions.Append(sequence, (Tween) TweenSettingsExtensions.OnKill<Tweener>(DOTween.To((DOSetter<float>) (x =>
    {
      if (!(bool) (UnityEngine.Object) hitChild)
        return;
      hitChild.SetAlpha(x);
    }), 0.0f, 1f, 0.125f), (TweenCallback) (() =>
    {
      if (!(bool) (UnityEngine.Object) hitChild || !((UnityEngine.Object) hitChild.gameObject != (UnityEngine.Object) null))
        return;
      hitChild.gameObject.UICustomActive(false);
    }))), (TweenCallback) (() =>
    {
      if (!(bool) (UnityEngine.Object) hitChild || !((UnityEngine.Object) hitChild.gameObject != (UnityEngine.Object) null))
        return;
      hitChild.gameObject.UICustomActive(false);
    }));
    TweenSettingsExtensions.Append(sequence, (Tween) TweenSettingsExtensions.OnPause<Tweener>(TweenSettingsExtensions.OnKill<Tweener>(DOTween.To((DOSetter<float>) (x =>
    {
      if (!(bool) (UnityEngine.Object) hitChild)
        return;
      hitChild.SetAlpha(x);
    }), 1f, 0.0f, 0.125f), (TweenCallback) (() =>
    {
      if (!(bool) (UnityEngine.Object) hitChild || !((UnityEngine.Object) hitChild.gameObject != (UnityEngine.Object) null))
        return;
      hitChild.gameObject.UICustomActive(false);
    })), (TweenCallback) (() =>
    {
      if (!(bool) (UnityEngine.Object) hitChild || !((UnityEngine.Object) hitChild.gameObject != (UnityEngine.Object) null))
        return;
      hitChild.gameObject.UICustomActive(false);
    })));
    TweenSettingsExtensions.OnPause<Sequence>(TweenSettingsExtensions.OnKill<Sequence>(TweenSettingsExtensions.OnComplete<Sequence>(sequence, (TweenCallback) (() =>
    {
      if (!(bool) (UnityEngine.Object) hitChild || !((UnityEngine.Object) hitChild.gameObject != (UnityEngine.Object) null))
        return;
      hitChild.gameObject.UICustomActive(false);
    })), (TweenCallback) (() =>
    {
      if (!(bool) (UnityEngine.Object) hitChild || !((UnityEngine.Object) hitChild.gameObject != (UnityEngine.Object) null))
        return;
      hitChild.gameObject.UICustomActive(false);
    })), (TweenCallback) (() =>
    {
      if (!(bool) (UnityEngine.Object) hitChild || !((UnityEngine.Object) hitChild.gameObject != (UnityEngine.Object) null))
        return;
      hitChild.gameObject.UICustomActive(false);
    }));
    TweenExtensions.Play<Sequence>(sequence);
    this.hitSeq[areaID - 1] = sequence;
  }

  private void HitShieldArea(int areaID)
  {
    if (this.hitShieldSeq == null)
      return;
    if (this.hitShieldSeq.Length < areaID)
    {
      LogManager.LogError($"@策划 子物体数量不对，找不到区域编号为{areaID}的子物体，请检查预制体");
    }
    else
    {
      Image hitShieldChild = this.hitShieldChilds[areaID - 1];
      if ((UnityEngine.Object) hitShieldChild != (UnityEngine.Object) null)
        hitShieldChild.gameObject.UICustomActive(true);
      Sequence t = this.hitShieldSeq[areaID - 1];
      if (t != null)
      {
        if (TweenExtensions.IsActive((Tween) t))
          TweenExtensions.Restart((Tween) t);
        else
          this.NewHitShieldSeq(areaID, hitShieldChild);
      }
      else
        this.NewHitShieldSeq(areaID, hitShieldChild);
    }
  }

  private void NewHitShieldSeq(int areaID, Image hitChild)
  {
    Sequence sequence = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    TweenSettingsExtensions.Append(sequence, (Tween) TweenSettingsExtensions.OnPause<Tweener>(TweenSettingsExtensions.OnKill<Tweener>(DOTween.To((DOSetter<float>) (x =>
    {
      if (!((UnityEngine.Object) hitChild != (UnityEngine.Object) null))
        return;
      hitChild.SetAlpha(x);
    }), 0.0f, 1f, 0.125f), (TweenCallback) (() =>
    {
      if (!(bool) (UnityEngine.Object) hitChild || !((UnityEngine.Object) hitChild.gameObject != (UnityEngine.Object) null))
        return;
      hitChild.gameObject.UICustomActive(false);
    })), (TweenCallback) (() =>
    {
      if (!(bool) (UnityEngine.Object) hitChild || !((UnityEngine.Object) hitChild.gameObject != (UnityEngine.Object) null))
        return;
      hitChild.gameObject.UICustomActive(false);
    })));
    TweenSettingsExtensions.Append(sequence, (Tween) TweenSettingsExtensions.OnPause<Tweener>(TweenSettingsExtensions.OnKill<Tweener>(DOTween.To((DOSetter<float>) (x =>
    {
      if (!((UnityEngine.Object) hitChild != (UnityEngine.Object) null))
        return;
      hitChild.SetAlpha(x);
    }), 1f, 0.0f, 0.125f), (TweenCallback) (() =>
    {
      if (!(bool) (UnityEngine.Object) hitChild || !((UnityEngine.Object) hitChild.gameObject != (UnityEngine.Object) null))
        return;
      hitChild.gameObject.UICustomActive(false);
    })), (TweenCallback) (() =>
    {
      if (!(bool) (UnityEngine.Object) hitChild || !((UnityEngine.Object) hitChild.gameObject != (UnityEngine.Object) null))
        return;
      hitChild.gameObject.UICustomActive(false);
    })));
    TweenSettingsExtensions.OnPause<Sequence>(TweenSettingsExtensions.OnKill<Sequence>(TweenSettingsExtensions.OnComplete<Sequence>(sequence, (TweenCallback) (() =>
    {
      if (!((UnityEngine.Object) hitChild != (UnityEngine.Object) null) || !((UnityEngine.Object) hitChild.gameObject != (UnityEngine.Object) null))
        return;
      hitChild.gameObject.UICustomActive(false);
    })), (TweenCallback) (() =>
    {
      if (!((UnityEngine.Object) hitChild != (UnityEngine.Object) null) || !((UnityEngine.Object) hitChild.gameObject != (UnityEngine.Object) null))
        return;
      hitChild.gameObject.UICustomActive(false);
    })), (TweenCallback) (() =>
    {
      if (!(bool) (UnityEngine.Object) hitChild || !((UnityEngine.Object) hitChild.gameObject != (UnityEngine.Object) null))
        return;
      hitChild.gameObject.UICustomActive(false);
    }));
    TweenExtensions.Play<Sequence>(sequence);
    this.hitShieldSeq[areaID - 1] = sequence;
  }

  private void TakeEnemyDirLongTimeEffect(DamageProcessInfo damageProcessInfo)
  {
    BeUnit attacker = damageProcessInfo?.Attacker;
    if (attacker == null || this.dirLongTimeEffectData == null)
      return;
    if (this.dirLongTimeEffectData.Count > 4)
    {
      this.RefreshOldestEnemyDirLongTimeEffectData(attacker);
    }
    else
    {
      CommonEntityData commonEntityData = EntityExtension.ShowCommonEntity(GameEventBeHitEffect.RES_CHARACTER_HIT_TARGET_UI, (TPSFramework.CreateBeObjectSuccessCallback) (entity => entity.transform.SetParent(this.Parent)));
      this.dirLongTimeEffectData.Enqueue(new GameEventBeHitEffect.DirLongTimeEffect()
      {
        Entity = commonEntityData,
        Attacker = attacker,
        Timer = 2f
      });
    }
  }

  private void RefreshOldestEnemyDirLongTimeEffectData(BeUnit attacker)
  {
    if (this.dirLongTimeEffectData == null || this.dirLongTimeEffectData.Count == 0)
      return;
    GameEventBeHitEffect.DirLongTimeEffect dirLongTimeEffect = this.dirLongTimeEffectData.Dequeue();
    dirLongTimeEffect.SetAttacker(attacker);
    dirLongTimeEffect.SetTimer(2f);
    this.dirLongTimeEffectData.Enqueue(dirLongTimeEffect);
  }

  private void RemoveAllDirLongTimeEffectData()
  {
    if (this.dirLongTimeEffectData == null)
      return;
    for (int index = 0; index < this.dirLongTimeEffectData.Count; ++index)
      this.dirLongTimeEffectData.Dequeue().Clear();
    this.dirLongTimeEffectData?.Clear();
    this.dirLongTimeEffectData = (Queue<GameEventBeHitEffect.DirLongTimeEffect>) null;
  }

  private void UpdateEnemyDirLongTimeEffect()
  {
    foreach (GameEventBeHitEffect.DirLongTimeEffect data in this.dirLongTimeEffectData)
    {
      SelfUnit character = Singleton<CharacterManager>.instance.Character;
      bool active = this.ShowCond(data, (CharacterUnit) character);
      data.ShowHide(active);
      if (active)
      {
        data.Update(Time.deltaTime);
        Vector3 position = character.beObject.transform.position;
        Vector3 v = data.Attacker.beObject.transform.position - position;
        Vector3 forward = Singleton<CameraManager>.instance.MainCamera.transform.forward;
        float z = Vector3.SignedAngle(v.WithY(0.0f), forward.WithY(0.0f), Vector3.up);
        data.Root.localPosition = Vector3.zero;
        data.Root.localEulerAngles = data.Root.localEulerAngles.WithZ(z);
      }
    }
  }

  private bool ShowCond(GameEventBeHitEffect.DirLongTimeEffect data, CharacterUnit chara)
  {
    return !((UnityEngine.Object) data.Entity?.BeObject == (UnityEngine.Object) null) && !((UnityEngine.Object) data.Root == (UnityEngine.Object) null) && chara != null && !chara.Invalid() && data.Attacker != null && !data.Attacker.Invalid() && (double) data.Timer > 0.0;
  }

  private void RefreshLowHpWarningEffect(CharacterUnit character)
  {
    this.LowHpWarningEffect(character.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false), character.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false));
  }

  private void LowHpWarningEffect(float curHp, float maxHp)
  {
    float num = curHp / maxHp;
    if ((double) num < 0.20000000298023224)
      this.ShowLowHpWarningEffect();
    else
      this.HideLowHpWarningEffect();
    if ((double) curHp <= 0.0)
      this.HideLowHpWarningEffect();
    if ((double) num >= 0.5)
    {
      this.isMoribund = false;
    }
    else
    {
      if ((double) num > 0.30000001192092896 || this.isMoribund)
        return;
      Singleton<AudioManager>.instance.PlayBeUnitVoc(61250255, gameObject: this.curChara.beObject.gameObject, beUnit: (BeUnit) this.curChara);
      this.isMoribund = true;
    }
  }

  private void ShowLowHpWarningEffect()
  {
    if (this._effectLowHpWarning == null || (UnityEngine.Object) this._effectLowHpWarning.BeObject == (UnityEngine.Object) null)
      return;
    this._effectLowHpWarning.BeObject.Visible = true;
  }

  private void HideLowHpWarningEffect()
  {
    if (this._effectLowHpWarning == null || (UnityEngine.Object) this._effectLowHpWarning.BeObject == (UnityEngine.Object) null)
      return;
    this._effectLowHpWarning.BeObject.Visible = false;
  }

  private void EnableHpWarningEffect(DialogueType dialogue)
  {
    if (dialogue != DialogueType.Out || this._effectLowHpWarning == null || (UnityEngine.Object) this._effectLowHpWarning.BeObject == (UnityEngine.Object) null)
      return;
    this._effectLowHpWarning.BeObject.gameObject.UICustomActive(true);
  }

  private void GameEnd()
  {
    if (this._effectLowHpWarning == null)
      return;
    EntityExtension.HideEntityWithLoading(this._effectLowHpWarning.Id);
    this._effectLowHpWarning = (CommonEntityData) null;
  }

  private void DisableHpWarningEffect(DialogueType dialogue)
  {
    if (dialogue != DialogueType.Out || this._effectLowHpWarning == null || (UnityEngine.Object) this._effectLowHpWarning.BeObject == (UnityEngine.Object) null)
      return;
    this._effectLowHpWarning.BeObject.gameObject.UICustomActive(false);
  }

  private bool TryGetEnemyDirEffectAreaNum(float angle, out int areaID)
  {
    areaID = 0;
    if ((double) angle < 80.0)
    {
      if ((double) angle < -80.0)
      {
        if ((double) angle < -120.0)
        {
          if ((double) angle >= -180.0)
          {
            areaID = 5;
            return true;
          }
        }
        else
        {
          if ((double) angle < -100.0)
          {
            areaID = 4;
            return true;
          }
          areaID = 3;
          return true;
        }
      }
      else
      {
        if ((double) angle < 0.0)
        {
          if ((double) angle < -60.0)
          {
            areaID = 2;
            return true;
          }
          areaID = 1;
          return true;
        }
        if ((double) angle < 60.0)
        {
          areaID = 1;
          return true;
        }
        areaID = 8;
        return true;
      }
    }
    else
    {
      if ((double) angle < 120.0)
      {
        if ((double) angle < 100.0)
        {
          areaID = 7;
          return true;
        }
        areaID = 6;
        return true;
      }
      if ((double) angle <= 180.0)
      {
        areaID = 5;
        return true;
      }
    }
    return false;
  }

  private struct DirLongTimeEffect
  {
    public CommonEntityData Entity;
    private Transform m_Root;
    public BeUnit Attacker;
    public float Timer;

    public Transform Root
    {
      get
      {
        if (this.Entity == null || (UnityEngine.Object) this.Entity.BeObject == (UnityEngine.Object) null)
          return (Transform) null;
        if ((UnityEngine.Object) this.m_Root == (UnityEngine.Object) null && this.Entity.BeObject.transform.childCount > 0)
          this.m_Root = this.Entity.BeObject.transform.GetChild(0);
        return this.m_Root;
      }
    }

    public void SetAttacker(BeUnit attacker) => this.Attacker = attacker;

    public void SetTimer(float value) => this.Timer = value;

    public void Update(float deltaTime) => this.Timer -= deltaTime;

    public void ShowHide(bool active)
    {
      if (!(bool) (UnityEngine.Object) this.Root)
        return;
      this.Root.gameObject.UICustomActive(active);
    }

    public void Clear()
    {
      if (this.Entity != null)
      {
        EntityExtension.HideEntityWithLoading(this.Entity.Id);
        this.Entity = (CommonEntityData) null;
      }
      this.m_Root = (Transform) null;
      this.Attacker = (BeUnit) null;
    }
  }
}
