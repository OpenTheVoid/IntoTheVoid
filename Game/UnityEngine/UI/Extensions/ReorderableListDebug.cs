// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ReorderableListDebug
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.Events;

#nullable disable
namespace UnityEngine.UI.Extensions;

public class ReorderableListDebug : MonoBehaviour
{
  public Text DebugLabel;

  private void Awake()
  {
    foreach (ReorderableList reorderableList in Object.FindObjectsOfType<ReorderableList>())
      reorderableList.OnElementDropped.AddListener(new UnityAction<ReorderableList.ReorderableListEventStruct>(this.ElementDropped));
  }

  private void ElementDropped(
    ReorderableList.ReorderableListEventStruct droppedStruct)
  {
    this.DebugLabel.text = "";
    Text debugLabel1 = this.DebugLabel;
    debugLabel1.text = $"{debugLabel1.text}Dropped Object: {droppedStruct.DroppedObject.name}\n";
    Text debugLabel2 = this.DebugLabel;
    debugLabel2.text = $"{debugLabel2.text}Is Clone ?: {droppedStruct.IsAClone.ToString()}\n";
    if (droppedStruct.IsAClone)
    {
      Text debugLabel3 = this.DebugLabel;
      debugLabel3.text = $"{debugLabel3.text}Source Object: {droppedStruct.SourceObject.name}\n";
    }
    this.DebugLabel.text += $"From {droppedStruct.FromList.name} at Index {droppedStruct.FromIndex} \n";
    this.DebugLabel.text += $"To {((Object) droppedStruct.ToList == (Object) null ? (object) "Empty space" : (object) droppedStruct.ToList.name)} at Index {droppedStruct.ToIndex} \n";
  }
}
