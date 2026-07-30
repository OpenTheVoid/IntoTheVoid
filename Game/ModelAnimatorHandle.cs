// Decompiled with JetBrains decompiler
// Type: ModelAnimatorHandle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public static class ModelAnimatorHandle
{
  public const string MNeutral = "MNeutral";
  public const string MTalking = "MTalking";
  private static readonly Dictionary<ModelPart, string> partAniStrList = new Dictionary<ModelPart, string>();

  public static void SetPartAnimator(
    GameObject player,
    string bodyValue,
    string facialValue,
    bool mouthValue)
  {
    ModelAnimatorHandle.partAniStrList.Clear();
    if (!string.IsNullOrEmpty(bodyValue))
      ModelAnimatorHandle.partAniStrList.Add(ModelPart.Body, bodyValue);
    if (!string.IsNullOrEmpty(facialValue))
      ModelAnimatorHandle.partAniStrList.Add(ModelPart.Facial, bodyValue);
    ModelAnimatorHandle.partAniStrList.Add(ModelPart.Mouth, mouthValue ? "MTalking" : "MNeutral");
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Dictionary<ModelPart, string>>((object) player, "ChangeNpcAction", ModelAnimatorHandle.partAniStrList);
  }

  public static void SetBody(GameObject obj, string bodyValue)
  {
    ModelAnimatorHandle.partAniStrList.Clear();
    ModelAnimatorHandle.partAniStrList.Add(ModelPart.Body, bodyValue);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Dictionary<ModelPart, string>>((object) obj, "ChangeNpcAction", ModelAnimatorHandle.partAniStrList);
  }

  public static void SetMouth(GameObject obj, bool isMouth = true)
  {
    ModelAnimatorHandle.partAniStrList.Clear();
    string str = isMouth ? "MTalking" : "MNeutral";
    ModelAnimatorHandle.partAniStrList.Add(ModelPart.Mouth, str);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Dictionary<ModelPart, string>>((object) obj, "ChangeNpcAction", ModelAnimatorHandle.partAniStrList);
  }
}
