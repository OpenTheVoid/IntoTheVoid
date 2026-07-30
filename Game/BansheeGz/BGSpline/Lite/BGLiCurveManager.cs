// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Lite.BGLiCurveManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
namespace BansheeGz.BGSpline.Lite;

public class BGLiCurveManager : Singleton<BGLiCurveManager>
{
  private Dictionary<int, BGLiCurveTRS> AllCurveTRSDic;

  public override void Init()
  {
    this.AllCurveTRSDic = new Dictionary<int, BGLiCurveTRS>();
    GameGlobalManager.s_OnApplicationUpdate += new Action<float>(this.Update);
    base.Init();
  }

  protected void Update(float timer)
  {
    foreach (KeyValuePair<int, BGLiCurveTRS> keyValuePair in this.AllCurveTRSDic)
    {
      keyValuePair.Value.Update();
      keyValuePair.Value.Curve.Update();
    }
  }

  protected void LateUpdate(float timer)
  {
    foreach (KeyValuePair<int, BGLiCurveTRS> keyValuePair in this.AllCurveTRSDic)
      keyValuePair.Value.Curve.LateUpdate();
  }

  protected void FixedUpdate(float timer)
  {
    foreach (KeyValuePair<int, BGLiCurveTRS> keyValuePair in this.AllCurveTRSDic)
      keyValuePair.Value.FixedUpdate();
  }

  public void NewSpline(int compUid, BGLiCurveTRS trs)
  {
    this.AllCurveTRSDic[compUid] = trs;
    trs.Curve.Start();
    trs.Math.Start();
  }

  public void DestorySpline(int compUid)
  {
    if (!this.AllCurveTRSDic.ContainsKey(compUid) || this.AllCurveTRSDic[compUid] == null)
      return;
    this.AllCurveTRSDic[compUid].Math.OnDestroy();
    this.AllCurveTRSDic.Remove(compUid);
  }

  public override void UnInit()
  {
    foreach (KeyValuePair<int, BGLiCurveTRS> keyValuePair in this.AllCurveTRSDic)
      keyValuePair.Value.Math.OnDestroy();
    base.UnInit();
  }
}
