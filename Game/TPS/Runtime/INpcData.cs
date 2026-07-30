// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.INpcData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public interface INpcData
{
  bool HasNpcEvent(int npcID, NPCEventType eventType);

  void SetNpcState(int npcID, NPCStateType stateType);

  bool HasNpcState(int npcID, NPCStateType stateType);

  void RmvNpcEvent(int npcID, NPCEventType eventType);

  bool GetNpcMoveTargetPos(int npcID, out Vector3 vec);
}
