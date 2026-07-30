// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EnemyGroupAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EnemyGroupAsset : SerializedScriptableObject
{
  public bool EnableBoxSettings;
  public AreaShape areaShape;
  public Vector3 BoxCenter = Vector3.zero;
  public Vector3 BoxSize = Vector3.one;
  public Vector3 BoxRotation = Vector3.zero;
  public Vector3 SphereCenter = Vector3.zero;
  public float SphereRadius;
  public bool EnableEnemySpawnBox;
  public Vector3 EnemySpawnBoxCenter = Vector3.zero;
  public Vector3 EnemySpawnBoxSize = Vector3.one;
  public Vector3 EnemySpawnBoxRotation = Vector3.zero;
  public bool EnableEnemyDestroyBox;
  public Vector3 EnemyDestroyBoxCenter = Vector3.zero;
  public Vector3 EnemyDestroyBoxSize = Vector3.one;
  public Vector3 EnemyDestroyBoxRotation = Vector3.zero;
  [Header("FarEnemy配置")]
  public bool EnableFarEnemy;
  public float MinFarEmyDis;
  public float MaxFarEmyDis;
  [Header("是否启动FarWave")]
  public bool FarEnemyByWave;
  [Header("FarEnemyWave直径配置")]
  public float FraWaveDiameter;
  public int Lvl_Ordinary;
  public int Lvl_Elite;
  public int Lvl_Epic;
  public int Lvl_Puny;
  public IWaveSpawnerNode[] WaveSpawners;

  public bool IsNeedCheckFarEnemyRange()
  {
    return this.EnableFarEnemy && (double) this.MinFarEmyDis > 0.0 && (double) this.MinFarEmyDis < (double) this.MaxFarEmyDis;
  }

  public bool IsNeedCheckEnemySpawnBox() => this.EnableEnemySpawnBox;

  public bool IsPointInEnemySpawnBox(Vector3 point)
  {
    if (!this.EnableEnemySpawnBox)
      return true;
    Vector3 vector3_1 = Quaternion.Euler(-this.EnemySpawnBoxRotation) * (point - this.EnemySpawnBoxCenter);
    Vector3 vector3_2 = this.EnemySpawnBoxSize * 0.5f;
    return (double) Mathf.Abs(vector3_1.x) <= (double) vector3_2.x && (double) Mathf.Abs(vector3_1.y) <= (double) vector3_2.y && (double) Mathf.Abs(vector3_1.z) <= (double) vector3_2.z;
  }

  public bool IsNeedCheckEnemyDestroyBox() => this.EnableEnemyDestroyBox;

  public bool IsPointInEnemyDestroyBox(Vector3 point)
  {
    if (!this.EnableEnemyDestroyBox)
      return false;
    Vector3 vector3_1 = Quaternion.Euler(-this.EnemyDestroyBoxRotation) * (point - this.EnemyDestroyBoxCenter);
    Vector3 vector3_2 = this.EnemyDestroyBoxSize * 0.5f;
    return (double) Mathf.Abs(vector3_1.x) <= (double) vector3_2.x && (double) Mathf.Abs(vector3_1.y) <= (double) vector3_2.y && (double) Mathf.Abs(vector3_1.z) <= (double) vector3_2.z;
  }

  public Vector3 GetRandomPositionInSpawnBox()
  {
    if (!this.EnableEnemySpawnBox)
      return Vector3.zero;
    Vector3 vector3_1 = this.EnemySpawnBoxSize * 0.5f;
    Vector3 vector3_2 = new Vector3(Random.Range(-vector3_1.x, vector3_1.x), Random.Range(-vector3_1.y, vector3_1.y), Random.Range(-vector3_1.z, vector3_1.z));
    return this.EnemySpawnBoxCenter + Quaternion.Euler(this.EnemySpawnBoxRotation) * vector3_2;
  }

  public Vector3[] GetEnemySpawnBoxBounds()
  {
    if (!this.EnableEnemySpawnBox)
      return (Vector3[]) null;
    Vector3 vector3_1 = this.EnemySpawnBoxSize * 0.5f;
    Quaternion quaternion = Quaternion.Euler(this.EnemySpawnBoxRotation);
    Vector3[] enemySpawnBoxBounds = new Vector3[8];
    int index1 = 0;
    for (int index2 = -1; index2 <= 1; index2 += 2)
    {
      for (int index3 = -1; index3 <= 1; index3 += 2)
      {
        for (int index4 = -1; index4 <= 1; index4 += 2)
        {
          Vector3 vector3_2 = new Vector3(vector3_1.x * (float) index2, vector3_1.y * (float) index3, vector3_1.z * (float) index4);
          enemySpawnBoxBounds[index1] = this.EnemySpawnBoxCenter + quaternion * vector3_2;
          ++index1;
        }
      }
    }
    return enemySpawnBoxBounds;
  }

  public Vector3[] GetEnemyDestroyBoxBounds()
  {
    if (!this.EnableEnemyDestroyBox)
      return (Vector3[]) null;
    Vector3 vector3_1 = this.EnemyDestroyBoxSize * 0.5f;
    Quaternion quaternion = Quaternion.Euler(this.EnemyDestroyBoxRotation);
    Vector3[] destroyBoxBounds = new Vector3[8];
    int index1 = 0;
    for (int index2 = -1; index2 <= 1; index2 += 2)
    {
      for (int index3 = -1; index3 <= 1; index3 += 2)
      {
        for (int index4 = -1; index4 <= 1; index4 += 2)
        {
          Vector3 vector3_2 = new Vector3(vector3_1.x * (float) index2, vector3_1.y * (float) index3, vector3_1.z * (float) index4);
          destroyBoxBounds[index1] = this.EnemyDestroyBoxCenter + quaternion * vector3_2;
          ++index1;
        }
      }
    }
    return destroyBoxBounds;
  }
}
