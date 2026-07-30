// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TrackManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class TrackManager : Singleton<TrackManager>
{
  public TrackData_Quest QuestData { get; private set; }

  public TrackData_Manual ManualData { get; private set; }

  public override void Init()
  {
    base.Init();
    Singleton<TrackSystem>.GetInstance();
    this.QuestData = new TrackData_Quest();
    this.QuestData.Init();
    this.ManualData = new TrackData_Manual();
    this.ManualData.Init();
  }

  public override void UnInit()
  {
    this.QuestData?.UnInit();
    this.ManualData?.UnInit();
    this.QuestData = (TrackData_Quest) null;
    this.ManualData = (TrackData_Manual) null;
    base.UnInit();
  }

  public void Clear()
  {
    this.QuestData?.Clear();
    this.ManualData?.Clear();
  }

  public void StartManualNavigation(BeUnit unit) => this.ManualData?.SetTarget(unit);

  public void StartManualNavigation(int levelID) => this.ManualData?.SetTarget(levelID);

  public void StopManualNavigation() => this.ManualData?.ClearTarget();
}
