// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.CurveJobManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine.Jobs;

#nullable disable
namespace TPS.RunTime.Curve;

public class CurveJobManager : Singleton<CurveJobManager>
{
  private NativeList<CurveCreateData> mCreateDatas;
  private TransformAccessArray mCreateTransforms;
  private List<CurveJob> mCurveJobs;
  private NativeList<int> mCloseCurveUIDs;

  public override void Init()
  {
    GameGlobalManager.s_OnApplicationUpdate += new Action<float>(this.Update);
    this.mCreateDatas = new NativeList<CurveCreateData>(0, (Allocator.Persistent));
    base.Init();
  }

  protected void Update(float timer)
  {
    if (this.mCreateDatas.Length > 0)
    {
      TransformAccessArray transformAccessArray = new TransformAccessArray(this.mCreateDatas.Length);
      int num = 0;
      while (num < this.mCreateDatas.Length)
        ++num;
      NativeArray<CurveTRS> nativeArray = new NativeArray<CurveTRS>(this.mCreateDatas.Length, Allocator.Persistent);
      IJobParallelForExtensions.Schedule<CurveCreateJob>(new CurveCreateJob()
      {
        Curves = nativeArray,
        CreateDatas = this.mCreateDatas
      }, this.mCreateDatas.Length, 16 /*0x10*/).Complete();
      this.mCreateDatas.Clear();
      this.mCurveJobs.Add(new CurveJob()
      {
        Curves = nativeArray,
        Transforms = transformAccessArray
      });
    }
    if (this.mCurveJobs.Count <= 0)
      return;
    NativeList<JobHandle> nativeList = new NativeList<JobHandle>(this.mCurveJobs.Count * 2, (Allocator.Temp));
    for (int index = 0; index < this.mCurveJobs.Count; ++index)
      nativeList[index] = IJobParallelForTransformExtensions.Schedule<CurveJob>(this.mCurveJobs[index], this.mCurveJobs[index].Transforms);
    JobHandle.CompleteAll((nativeList));
    nativeList.Dispose();
  }

  public void CreateCurve(CurveCreateData data) => this.mCreateDatas.Add(ref data);

  public void CloseCurve(int UID) => this.mCloseCurveUIDs.Add(ref UID);

  public override void UnInit()
  {
    this.mCreateDatas.Dispose();
    this.mCurveJobs.Clear();
    this.mCloseCurveUIDs.Dispose();
    base.UnInit();
  }
}
