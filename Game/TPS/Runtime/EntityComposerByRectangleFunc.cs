// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityComposerByRectangleFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityComposerByRectangleFunc : EntityComposerFuncBase
{
  public SharedPFloat Width;
  public SharedPFloat Height;
  public SharedPInt WidthDivideCount;
  public SharedPInt HeightDivideCount;
  public SharedPInt LoopSize;
  public SharedPBool IsRemoveCenter;
  public TimeSetType TimerType;
  public SharedPFloat Time;
  private List<int> areaList;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.Width?.SafeSetReferenceID(uid);
    this.Height?.SafeSetReferenceID(uid);
    this.WidthDivideCount?.SafeSetReferenceID(uid);
    this.HeightDivideCount?.SafeSetReferenceID(uid);
    this.LoopSize?.SafeSetReferenceID(uid);
    this.IsRemoveCenter?.SafeSetReferenceID(uid);
    this.Time?.SafeSetReferenceID(uid);
  }

  public override IEntityComposerFunc Copy()
  {
    EntityComposerByRectangleFunc composerByRectangleFunc = ReferencePool.Acquire<EntityComposerByRectangleFunc>();
    composerByRectangleFunc.StartPosFunc = this.StartPosFunc?.Copy();
    composerByRectangleFunc.Offset = this.Offset?.Copy();
    composerByRectangleFunc.StartRotFunc = this.StartRotFunc?.Copy();
    composerByRectangleFunc.AfterRotFunc = this.AfterRotFunc?.Copy();
    composerByRectangleFunc.StartScaleFunc = this.StartScaleFunc?.Copy();
    composerByRectangleFunc.CountFunc = this.CountFunc?.Copy();
    composerByRectangleFunc.Width = this.Width?.Copy();
    composerByRectangleFunc.Height = this.Height?.Copy();
    composerByRectangleFunc.WidthDivideCount = this.WidthDivideCount?.Copy();
    composerByRectangleFunc.HeightDivideCount = this.HeightDivideCount?.Copy();
    composerByRectangleFunc.LoopSize = this.LoopSize?.Copy();
    composerByRectangleFunc.IsRemoveCenter = this.IsRemoveCenter?.Copy();
    composerByRectangleFunc.TimerType = this.TimerType;
    composerByRectangleFunc.Time = this.Time?.Copy();
    return (IEntityComposerFunc) composerByRectangleFunc;
  }

  public override void Clear()
  {
    base.Clear();
    SharedPFloat width = this.Width;
    if (width != null)
      ((IReference) width).Release();
    SharedPFloat height = this.Height;
    if (height != null)
      ((IReference) height).Release();
    SharedPInt widthDivideCount = this.WidthDivideCount;
    if (widthDivideCount != null)
      ((IReference) widthDivideCount).Release();
    SharedPInt heightDivideCount = this.HeightDivideCount;
    if (heightDivideCount != null)
      ((IReference) heightDivideCount).Release();
    SharedPInt loopSize = this.LoopSize;
    if (loopSize != null)
      ((IReference) loopSize).Release();
    SharedPBool isRemoveCenter = this.IsRemoveCenter;
    if (isRemoveCenter != null)
      ((IReference) isRemoveCenter).Release();
    this.areaList?.Clear();
    this.areaList = (List<int>) null;
    SharedPFloat time = this.Time;
    if (time == null)
      return;
    ((IReference) time).Release();
  }

  public override int GetRealCount()
  {
    IEntityGetCount countFunc = this.CountFunc;
    this.finalCount = countFunc != null ? countFunc.GetCount() : 0;
    return this.finalCount;
  }

  protected override void InternalCompose(int count)
  {
    base.InternalCompose(count);
    IEntityGetStartPos startPosFunc = this.StartPosFunc;
    Vector3 vector3_1 = startPosFunc != null ? startPosFunc.GetPos() : Vector3.zero;
    IEntityStartPosOffset offset = this.Offset;
    Vector3 vector3_2 = offset != null ? offset.OffsetPos() : Vector3.zero;
    IEntityGetStartRotation startRotFunc = this.StartRotFunc;
    Quaternion rotation = startRotFunc != null ? startRotFunc.GetRot() : Quaternion.identity;
    this.AfterRotFunc?.ChangeRotation(ref rotation);
    IEntityGetStartScale startScaleFunc = this.StartScaleFunc;
    Vector3 vector3_3 = startScaleFunc != null ? startScaleFunc.GetScale() : Vector3.one;
    SharedPFloat width = this.Width;
    float num1 = width != null ? width.GetValue() : 0.0f;
    SharedPFloat height = this.Height;
    float num2 = height != null ? height.GetValue() : 0.0f;
    SharedPInt widthDivideCount = this.WidthDivideCount;
    int num3 = widthDivideCount != null ? widthDivideCount.GetValue() : 0;
    SharedPInt heightDivideCount = this.HeightDivideCount;
    int num4 = heightDivideCount != null ? heightDivideCount.GetValue() : 0;
    float num5 = num1 / (float) num3;
    float num6 = num2 / (float) num4;
    int a = this.LoopSize.GetValue();
    if ((double) num1 <= 0.0 || (double) num2 <= 0.0 || num3 < 1 || num4 < 1 || a < 1)
    {
      LogManager.LogError("方形均匀散布的参数不合法");
    }
    else
    {
      int num7 = this.finalCount / a + 1;
      int count1 = num3 * num4;
      for (int index1 = 0; index1 < num7; ++index1)
      {
        int num8 = index1 * a;
        int b = this.finalCount - num8;
        int num9 = Mathf.Min(a, b);
        this.InitRandomList(count1);
        for (int index2 = 0; index2 < num9; ++index2)
        {
          int num10 = this.RandomWithOutPutBack();
          int num11 = (num10 - 1) % num3 + 1;
          float num12 = Mathf.Ceil((float) num10 / (float) num3);
          float num13 = Random.Range((float) num11 - 0.8f, (float) num11 - 0.2f) * num5;
          float num14 = Random.Range(num12 - 0.8f, num12 - 0.2f) * num6;
          Vector3 vector3_4 = rotation * new Vector3(num13 - num1 / 2f, num14 - num2 / 2f, 0.0f);
          int index3 = num8 + index2;
          this.m_PosArray[index3] = vector3_1 + vector3_2 + vector3_4;
          this.m_RotationArray[index3] = rotation;
          this.m_ScaleArray[index3] = vector3_3;
          SharedPFloat time = this.Time;
          float num15 = time != null ? time.GetValue() : 0.0f;
          if (this.TimerType == TimeSetType.赋值)
            this.m_TimerArray[index3] = num15 / 1000f;
          else if (this.TimerType == TimeSetType.递增)
            this.m_TimerArray[index3] = num15 / 1000f * (float) index3;
        }
      }
    }
  }

  private void InitRandomList(int count)
  {
    if (this.areaList == null)
      this.areaList = new List<int>();
    this.areaList.Clear();
    SharedPBool isRemoveCenter = this.IsRemoveCenter;
    bool flag = (isRemoveCenter != null ? (isRemoveCenter.GetValue() ? 1 : 0) : 0) != 0 && count % 2 == 1;
    for (int index = 0; index < count; ++index)
    {
      if (!flag || index != (count - 1) / 2)
        this.areaList.Add(index + 1);
    }
  }

  private int RandomWithOutPutBack()
  {
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.areaList))
    {
      SharedPInt widthDivideCount = this.WidthDivideCount;
      int num1 = widthDivideCount != null ? widthDivideCount.GetValue() : 0;
      SharedPInt heightDivideCount = this.HeightDivideCount;
      int num2 = heightDivideCount != null ? heightDivideCount.GetValue() : 0;
      this.InitRandomList(num1 * num2);
    }
    int index = Random.Range(0, this.areaList.Count);
    int area = this.areaList[index];
    this.areaList.RemoveAt(index);
    return area;
  }
}
