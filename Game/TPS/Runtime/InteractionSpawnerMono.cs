// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.InteractionSpawnerMono
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class InteractionSpawnerMono : MonoBehaviour
{
  public int EntityId;
  public int InteractionId;
  public bool HighPriorityObject;

  public void SetName()
  {
    if (this.EntityId > 0)
    {
      EntitySht entitySht = Singleton<ExcelDataLoader>.instance.Get<EntitySht>(this.EntityId);
      if (entitySht != null)
      {
        this.gameObject.name = $"实体_{this.EntityId}_{entitySht.Name}";
        return;
      }
    }
    if (this.InteractionId > 0)
    {
      InteractionLevelSht interactionLevelSht = Singleton<ExcelDataLoader>.instance.Get<InteractionLevelSht>(this.InteractionId);
      if (interactionLevelSht != null)
      {
        this.gameObject.name = $"交互物_{this.InteractionId}_{interactionLevelSht.NAME}";
        return;
      }
    }
    this.gameObject.name = "Unknown";
  }
}
