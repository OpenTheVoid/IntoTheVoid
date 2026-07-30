// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.EmySpawnerData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;

#nullable disable
namespace TPS.Spawner;

public class EmySpawnerData : SpawnerDataBase
{
  public EnemySetSht emySetSht;
  public int index = -1;
  public int fixedEmyLv = -1;

  public int m_credit { get; private set; }

  public EmySpawnerData(
    SpawnerSht sht,
    AreaCtrlInter area,
    RoomBase room,
    int credit,
    EnemySetSht setSht,
    LevelType levelType,
    int index = -1,
    int fixedEmyLv = -1)
    : base(sht, area, room, levelType)
  {
    if (setSht == null)
    {
      LogManager.SpawnerLogError("EmySpawnerData 数据初始化错误 setSht==null");
    }
    else
    {
      this.spawnerType = SpawnerType.EnemySpawner;
      this.m_credit = credit;
      this.emySetSht = setSht;
      this.posType = SpawnerPosType.Bonds;
      this.targetTrans = Singleton<CharacterManager>.instance.CharacterObj.transform;
      this.autoSpawner = this.spawnerSht.StartCondition == 0;
      this.index = index;
      this.fixedEmyLv = fixedEmyLv;
    }
  }

  public override void Disposoe()
  {
    base.Disposoe();
    this.emySetSht = (EnemySetSht) null;
  }
}
