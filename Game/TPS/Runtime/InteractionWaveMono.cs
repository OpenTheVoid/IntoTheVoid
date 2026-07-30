// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.InteractionWaveMono
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class InteractionWaveMono : MonoBehaviour
{
  public SpawnerIncident[] IncidentJudge;
  public bool Repeatable;
  public bool RandomSpawnClick;
  public int RandomSpawnNum;

  public void SetName() => this.gameObject.name = "普普通通的交互物组";
}
