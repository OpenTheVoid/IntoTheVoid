// Decompiled with JetBrains decompiler
// Type: TowerRemoveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Protos;
using TPS.Lua;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class TowerRemoveComponent : EntityComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) ReferencePool.Acquire<TowerRemoveComponent>();

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    if (this.m_Entity.OriginalCreator is AlliedUnit originalCreator)
    {
      if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
        return Singleton<WheelManager>.instance.Remove(originalCreator);
      if (originalCreator.OriginalCreator == Singleton<CharacterManager>.instance.Character)
      {
        ItemData itemData;
        bool towerSeqId = Singleton<AlliedManager>.instance.GetTowerSeqID(originalCreator.UID, out itemData);
        Vector3 beObjectPos = originalCreator.beObject.GetBeObjectPos();
        RoomManagerDemo.SendActionSubMsg<CS_CreateTower>(new CS_CreateTower()
        {
          Remove = true,
          CreatorNetId = Singleton<RoomManagerDemo>.instance.myNetworkedId,
          Pos = new v3()
          {
            X = beObjectPos.x,
            Y = beObjectPos.y,
            Z = beObjectPos.z
          },
          SeqId = towerSeqId ? (itemData != null ? itemData.SeqID : 0) : 0
        });
        return Singleton<WheelManager>.instance.Remove(originalCreator);
      }
    }
    return base.OnEnter();
  }

  public override bool OnExit() => base.OnExit();
}
