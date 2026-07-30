// Decompiled with JetBrains decompiler
// Type: CommonProjectilePredictionComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Character;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class CommonProjectilePredictionComponent : CommonComponentBase
{
  public SharedPFloat mSpeed;
  public SharedPVector3 mStartPos;
  public SharedPVector3 mPlayerPos;
  public SharedPFloat mTime;
  public SharedPVector3 mStartRot;
  public SharedPVector3 mPredictedPos;
  public SplineMoveComponent.IGetSpeedMult mSpeedMultFunc;
  public AnimationCurve mControlCurve;
  public AnimationCurve mDistanceCurve;
  public SharedPFloat mOffset;

  public override void EditorInit()
  {
    base.EditorInit();
    this.mControlCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
    this.mDistanceCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  }

  public override void OnAwake(int uid)
  {
    this.mSpeed?.SafeSetReferenceID(uid);
    this.mTime?.SafeSetReferenceID(uid);
    this.mStartPos?.SafeSetReferenceID(uid);
    this.mStartRot?.SafeSetReferenceID(uid);
    this.mPlayerPos?.SafeSetReferenceID(uid);
    this.mPredictedPos?.SafeSetReferenceID(uid);
    this.mOffset?.SafeSetReferenceID(uid);
    this.mSpeedMultFunc?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonProjectilePredictionComponent predictionComponent = ReferencePool.Acquire<CommonProjectilePredictionComponent>();
    predictionComponent.mSpeed = this.mSpeed?.Copy();
    predictionComponent.mStartPos = this.mStartPos?.Copy();
    predictionComponent.mStartRot = this.mStartRot?.Copy();
    predictionComponent.mTime = this.mTime?.Copy();
    predictionComponent.mPlayerPos = this.mPlayerPos?.Copy();
    predictionComponent.mPredictedPos = this.mPredictedPos?.Copy();
    predictionComponent.mOffset = this.mOffset?.Copy();
    predictionComponent.mSpeedMultFunc = this.mSpeedMultFunc?.Copy();
    predictionComponent.mControlCurve = this.mControlCurve;
    predictionComponent.mDistanceCurve = this.mDistanceCurve;
    return (IComponent) predictionComponent;
  }

  public override void Clear()
  {
    SharedPFloat mSpeed = this.mSpeed;
    if (mSpeed != null)
      ((IReference) mSpeed).Release();
    SharedPFloat mTime = this.mTime;
    if (mTime != null)
      ((IReference) mTime).Release();
    SharedPVector3 mStartPos = this.mStartPos;
    if (mStartPos != null)
      ((IReference) mStartPos).Release();
    SharedPVector3 mStartRot = this.mStartRot;
    if (mStartRot != null)
      ((IReference) mStartRot).Release();
    SharedPVector3 mPlayerPos = this.mPlayerPos;
    if (mPlayerPos != null)
      ((IReference) mPlayerPos).Release();
    SharedPVector3 mPredictedPos = this.mPredictedPos;
    if (mPredictedPos != null)
      ((IReference) mPredictedPos).Release();
    SharedPFloat mOffset = this.mOffset;
    if (mOffset != null)
      ((IReference) mOffset).Release();
    SplineMoveComponent.IGetSpeedMult mSpeedMultFunc = this.mSpeedMultFunc;
    if (mSpeedMultFunc == null)
      return;
    ((IReference) mSpeedMultFunc).Release();
  }

  public override bool OnEnter()
  {
    if (this.mControlCurve == null)
    {
      LogManager.LogError($"【弹道预测】 组件曲线未配置 id: {this.OwnerExcelID}");
      return false;
    }
    SplineMoveComponent.IGetSpeedMult mSpeedMultFunc = this.mSpeedMultFunc;
    float num1 = mSpeedMultFunc != null ? mSpeedMultFunc.GetSpeed(this.Caster) : 1f;
    WeightedRandomFast.Reset();
    float time = 0.05f;
    float num2 = 0.1f;
    for (int index = 0; index < 10; ++index)
    {
      WeightedRandomFast.AddInt((int) ((double) time * 100.0), (int) ((double) this.mControlCurve.Evaluate(time) * 100.0));
      time += num2;
    }
    float num3 = (float) WeightedRandomFast.GetInt() / 100f;
    if (Singleton<CharacterManager>.instance.Character == null || (Object) Singleton<CharacterManager>.instance.Character.beObject == (Object) null || (Object) Singleton<CharacterManager>.instance.Character.beObject.CharacterLocomotion == (Object) null)
      return false;
    UltimateCharacterLocomotion characterLocomotion = Singleton<CharacterManager>.instance.Character.beObject.CharacterLocomotion;
    Vector3 vector3_1 = characterLocomotion.Velocity.WithY(0.0f);
    Vector3 vector3_2 = this.mPlayerPos.Value;
    Vector3 vector3_3 = this.mStartPos.Value;
    float num4 = this.mSpeed.Value;
    Vector3 vector3_4 = vector3_2 - vector3_3;
    float magnitude = vector3_4.magnitude;
    this.mStartRot?.SetValue(vector3_4.normalized);
    Vector3 vector3_5 = characterLocomotion.Velocity;
    if ((double) vector3_5.magnitude > 0.0099999997764825821)
    {
      float num5 = (float) ((double) magnitude / ((double) num4 * (double) num1 - (double) vector3_1.magnitude) * 1000.0);
      Vector3 vector3_6 = vector3_2 + vector3_1 * num5 / 1000f + (1f + num3) * vector3_1 / 5f;
      vector3_5 = vector3_6 - vector3_3;
      this.mTime.Value = (float) ((double) vector3_5.magnitude / ((double) num4 * (double) num1 - (double) vector3_1.magnitude) * 1000.0);
      this.mPredictedPos.Value = vector3_6;
    }
    else
    {
      this.mTime.Value = (float) ((double) magnitude / ((double) num4 * (double) num1) * 1000.0);
      this.mPredictedPos.Value = this.mPlayerPos.Value;
    }
    return true;
  }

  private float CalOffset(float offset)
  {
    FormulaCalculate.BulletRateAmend.EnmLevel = !(this.Caster is EnemyUnit caster) ? 1.0 : (double) caster.GetAttrValue(AttributeType.Level, AttributeStateType.Final, false);
    FormulaCalculate.BulletRateAmend.HorizontalValue = (double) offset;
    FormulaUtilities.BulletRateAmend bulletRateAmend = FormulaCalculate.BulletRateAmend;
    LevelSht levelSht = Singleton<LevelManager>.GetInstance().levelSht;
    double num = levelSht != null ? (double) levelSht.HitOffset : 0.0;
    bulletRateAmend.HitOffset = num;
    return (float) FormulaCalculate.BulletRateAmend.GetValue();
  }

  public override bool OnExit() => true;
}
