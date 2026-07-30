// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.IBattlePreLoad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.Map;

public interface IBattlePreLoad
{
  List<EnemySetSht> emySetShts { get; }

  List<SpawnerSht> enemySpawnerShts { get; }
}
