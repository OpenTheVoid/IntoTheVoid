// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CharacterFallRespawn
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using TPS.RunTime.Map;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CharacterFallRespawn : MonoBehaviour
{
  public void OnTriggerEnter(Collider other)
  {
    if (Singleton<MapManager>.instance.inChangingRoom)
      return;
    HurtBox component = other.GetComponent<HurtBox>();
    if (!((Object) component != (Object) null))
      return;
    BeObject ownerBeObject = component.TryGetOwnerBeObject();
    if ((Object) ownerBeObject == (Object) null)
    {
      int levelId = Singleton<LevelManager>.instance.levelID;
      Transform transform = other.transform;
      LogManager.LogError($"@策划 掉落重生失败: HurtBox{other.name} 的OwnerBeObject为空，请检查。parent.parent.name{transform.parent.parent.name} 触发位置 {transform.position} 关卡ID {levelId}");
    }
    else
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) ownerBeObject.gameObject, "OnTriggerFallRespawn", 1);
  }
}
