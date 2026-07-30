// Decompiled with JetBrains decompiler
// Type: TPS.GameCheat.Runtime.SpawnEnemyParameterCase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.GameCheat.Runtime;

public class SpawnEnemyParameterCase : ICommandParameter
{
  public int id;
  public int level;

  public SpawnEnemyParameterCase(int id, int level)
  {
    this.id = id;
    this.level = level;
  }

  public string Parameter => $" {this.id.ToString()} {this.level.ToString()}";
}
