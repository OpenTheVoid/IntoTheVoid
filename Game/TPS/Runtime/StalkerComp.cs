// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.StalkerComp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;

#nullable disable
namespace TPS.RunTime;

public class StalkerComp : IEnemyComponent
{
  private int emyLevelID;

  public SingleEnemyDrop drop { get; private set; }

  public StalkerComp(int levelID, SingleEnemyDrop enemyDrop)
  {
    this.emyLevelID = levelID;
    this.drop = enemyDrop;
  }

  public void Dispose() => this.drop = (SingleEnemyDrop) null;
}
