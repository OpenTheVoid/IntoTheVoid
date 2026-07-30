// Decompiled with JetBrains decompiler
// Type: CommonBreakTimeSpecialEffectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class CommonBreakTimeSpecialEffectComponent : CommonComponentBase
{
  public SharedPInt EffectID;
  public SharedPFloat BlendIn;
  public SharedPFloat Duration;
  public SharedPFloat BlendOut;
  public SharedPInt UpCount;
  private int curState;
  private const int maxState = 3;
  private List<EffectData> effects;
  private List<Material> mats;
  private readonly int nameID = Shader.PropertyToID("_Color");
  private Color targetColor;
  private Dictionary<Material, Color> orinColorDic;
  private Dictionary<int, Vector3> orinScaleDic;
  private Sequence stateSeq;
  private Sequence colorSeq;
  private Sequence scaleSeq;

  public override void OnAwake(int uid)
  {
    this.EffectID?.SafeSetReferenceID(uid);
    this.BlendIn?.SafeSetReferenceID(uid);
    this.Duration?.SafeSetReferenceID(uid);
    this.BlendOut?.SafeSetReferenceID(uid);
    this.UpCount?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonBreakTimeSpecialEffectComponent specialEffectComponent = ReferencePool.Acquire<CommonBreakTimeSpecialEffectComponent>();
    specialEffectComponent.EffectID = this.EffectID?.Copy();
    specialEffectComponent.BlendIn = this.BlendIn?.Copy();
    specialEffectComponent.Duration = this.Duration?.Copy();
    specialEffectComponent.BlendOut = this.BlendOut?.Copy();
    specialEffectComponent.UpCount = this.UpCount?.Copy();
    return (IComponent) specialEffectComponent;
  }

  public override void Clear()
  {
    SharedPInt effectId = this.EffectID;
    if (effectId != null)
      ((IReference) effectId).Release();
    SharedPFloat blendIn = this.BlendIn;
    if (blendIn != null)
      ((IReference) blendIn).Release();
    SharedPFloat duration = this.Duration;
    if (duration != null)
      ((IReference) duration).Release();
    SharedPFloat blendOut = this.BlendOut;
    if (blendOut != null)
      ((IReference) blendOut).Release();
    SharedPInt upCount = this.UpCount;
    if (upCount == null)
      return;
    ((IReference) upCount).Release();
  }

  public override bool OnEnter()
  {
    BeUnit originalCreator = this.Self.OriginalCreator;
    if (originalCreator == null)
    {
      LogManager.LogError("@策划 特效拥有者为空");
      return false;
    }
    SharedPInt effectId = this.EffectID;
    int num1 = effectId != null ? effectId.GetValue() : 0;
    if (LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) this.effects))
    {
      this.effects = new List<EffectData>();
      foreach (int followTargetEffect in Singleton<EffectManager>.instance.GetBeFollowTargetEffects(originalCreator))
      {
        EffectData effectData = Singleton<EffectManager>.GetInstance().GetEffectData(followTargetEffect);
        if (effectData != null && effectData.ExcelID == num1)
          this.effects.Add(effectData);
      }
    }
    if (LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) this.effects))
      return false;
    if (LinqExtensions.IsNullOrEmpty<Material>((IList<Material>) this.mats))
    {
      this.mats = new List<Material>();
      foreach (EffectData effect in this.effects)
      {
        foreach (Renderer componentsInChild in effect.BeObject.GetComponentsInChildren<Renderer>())
          this.mats.Add(componentsInChild.material);
      }
    }
    if (LinqExtensions.IsNullOrEmpty<Material>((IList<Material>) this.mats))
    {
      LogManager.LogError($"@策划 特效拥有者{originalCreator.beObject.name}的脆弱时刻特殊特效{num1}上找不到Material");
      return false;
    }
    if (this.orinColorDic == null)
      this.orinColorDic = new Dictionary<Material, Color>();
    if (this.orinScaleDic == null)
      this.orinScaleDic = new Dictionary<int, Vector3>();
    int curState = this.curState;
    SharedPInt upCount = this.UpCount;
    int num2 = upCount != null ? upCount.GetValue() : 1;
    this.curState = curState + num2;
    this.curState = Mathf.Min(this.curState, 3);
    this.targetColor = this.GetColorByState(this.curState);
    this.TakeStateEffect();
    foreach (Material mat in this.mats)
    {
      if (mat.HasProperty(this.nameID) && !this.orinColorDic.ContainsKey(mat))
        this.orinColorDic.Add(mat, mat.GetColor(this.nameID));
      this.TakeColorEffect(mat);
    }
    foreach (EffectData effect in this.effects)
    {
      if (!((Object) effect?.BeObject == (Object) null))
      {
        if (!this.orinScaleDic.ContainsKey(effect.BeObject.ExcelID))
          this.orinScaleDic.Add(effect.BeObject.ExcelID, effect.BeObject.transform.localScale);
        this.TakeScaleEffect(effect.BeObject);
      }
    }
    return true;
  }

  public override bool OnExit()
  {
    this.curState = 0;
    this.effects?.Clear();
    this.effects = (List<EffectData>) null;
    this.mats?.Clear();
    this.mats = (List<Material>) null;
    this.targetColor = Color.black;
    this.stateSeq = (Sequence) null;
    this.colorSeq = (Sequence) null;
    this.scaleSeq = (Sequence) null;
    return true;
  }

  private void TakeStateEffect()
  {
    SharedPFloat blendIn = this.BlendIn;
    float duration1 = blendIn != null ? blendIn.GetValue() / 1000f : 0.0f;
    SharedPFloat blendOut = this.BlendOut;
    float num1 = blendOut != null ? blendOut.GetValue() / 1000f : 0.0f;
    SharedPFloat duration2 = this.Duration;
    float num2 = duration2 != null ? duration2.GetValue() / 1000f : 0.5f;
    int curState = this.curState;
    int endValue = 0;
    float atPosition = duration1 + num1 + num2 - num1;
    Sequence stateSeq = this.stateSeq;
    if (stateSeq != null)
      TweenExtensions.Rewind((Tween) stateSeq);
    this.stateSeq = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    // ISSUE: method pointer
    // ISSUE: method pointer
    TweenSettingsExtensions.Append(this.stateSeq, (Tween) DOTween.To(new DOGetter<int>(this.\u003CTakeStateEffect\u003Eg__GetState\u007C19_0), new DOSetter<int>(this.\u003CTakeStateEffect\u003Eg__SetState\u007C19_1), curState, duration1));
    // ISSUE: method pointer
    // ISSUE: method pointer
    TweenSettingsExtensions.Insert(this.stateSeq, atPosition, (Tween) DOTween.To(new DOGetter<int>(this.\u003CTakeStateEffect\u003Eg__GetState\u007C19_0), new DOSetter<int>(this.\u003CTakeStateEffect\u003Eg__SetState\u007C19_1), endValue, num1 * (float) this.curState));
    TweenExtensions.Play<Sequence>(this.stateSeq);
  }

  [CompilerGenerated]
  private int \u003CTakeStateEffect\u003Eg__GetState\u007C19_0()
  {
    return this.curState;
  }

  [CompilerGenerated]
  private void \u003CTakeStateEffect\u003Eg__SetState\u007C19_1(int value)
  {
    this.curState = value;
  }

  private void TakeColorEffect(Material mat)
  {
    if (!mat.HasProperty(this.nameID))
      return;
    SharedPFloat blendIn = this.BlendIn;
    float duration1 = blendIn != null ? blendIn.GetValue() / 1000f : 0.0f;
    SharedPFloat blendOut = this.BlendOut;
    float num1 = blendOut != null ? blendOut.GetValue() / 1000f : 0.0f;
    SharedPFloat duration2 = this.Duration;
    float num2 = duration2 != null ? duration2.GetValue() / 1000f : 0.5f;
    Color targetColor = this.targetColor;
    Color endValue = this.orinColorDic[mat];
    float atPosition = duration1 + num1 + num2 - num1;
    Sequence colorSeq = this.colorSeq;
    if (colorSeq != null)
      TweenExtensions.Rewind((Tween) colorSeq);
    this.colorSeq = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    TweenSettingsExtensions.Append(this.colorSeq, (Tween) DOTween.To(new DOGetter<Color>(GetColor), new DOSetter<Color>(SetColor), targetColor, duration1));
    TweenSettingsExtensions.Insert(this.colorSeq, atPosition, (Tween) DOTween.To(new DOGetter<Color>(GetColor), new DOSetter<Color>(SetColor), endValue, num1 * (float) this.curState));
    TweenExtensions.Play<Sequence>(this.colorSeq);

    Color GetColor() => mat.GetColor(this.nameID);

    void SetColor(Color color) => mat.SetColor(this.nameID, color);
  }

  private void TakeScaleEffect(EffectObject effectObject)
  {
    SharedPFloat blendIn = this.BlendIn;
    float duration1 = blendIn != null ? blendIn.GetValue() / 1000f : 0.0f;
    SharedPFloat blendOut = this.BlendOut;
    float num1 = blendOut != null ? blendOut.GetValue() / 1000f : 0.0f;
    SharedPFloat duration2 = this.Duration;
    float num2 = duration2 != null ? duration2.GetValue() / 1000f : 0.5f;
    Vector3 endValue1 = this.orinScaleDic[effectObject.ExcelID] * (float) (1.0 + (double) this.curState * 0.20000000298023224);
    Vector3 endValue2 = this.orinScaleDic[effectObject.ExcelID];
    float atPosition = duration1 + num1 + num2 - num1;
    Sequence scaleSeq = this.scaleSeq;
    if (scaleSeq != null)
      TweenExtensions.Rewind((Tween) scaleSeq);
    this.scaleSeq = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    TweenSettingsExtensions.Append(this.scaleSeq, (Tween) DOTween.To(new DOGetter<Vector3>(GetScale), new DOSetter<Vector3>(SetScale), endValue1, duration1));
    TweenSettingsExtensions.Insert(this.scaleSeq, atPosition, (Tween) DOTween.To(new DOGetter<Vector3>(GetScale), new DOSetter<Vector3>(SetScale), endValue2, num1 * (float) this.curState));
    TweenExtensions.Play<Sequence>(this.scaleSeq);

    Vector3 GetScale() => effectObject.transform.localScale;

    void SetScale(Vector3 scale) => effectObject.transform.localScale = scale;
  }

  private Color GetColorByState(int state)
  {
    Color colorByState = Color.black;
    switch (state)
    {
      case 1:
        colorByState = new Color(1f * Mathf.Pow(2f, 3f), 0.5803922f * Mathf.Pow(2f, 3f), 0.223529413f * Mathf.Pow(2f, 3f));
        break;
      case 2:
        colorByState = new Color(1f * Mathf.Pow(2f, 3f), 0.2901961f * Mathf.Pow(2f, 3f), 0.113725491f * Mathf.Pow(2f, 3f));
        break;
      case 3:
        colorByState = new Color(0.905882359f * Mathf.Pow(2f, 3f), 0.0f, 0.0f);
        break;
      default:
        LogManager.LogError($"@策划 脆弱时刻特殊特效未实现该阶段颜色,阶段:{this.curState}");
        break;
    }
    return colorByState;
  }
}
