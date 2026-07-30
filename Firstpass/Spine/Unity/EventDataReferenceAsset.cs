// Decompiled with JetBrains decompiler
// Type: Spine.Unity.EventDataReferenceAsset
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity;

[CreateAssetMenu(menuName = "Spine/EventData Reference Asset", order = 100)]
public class EventDataReferenceAsset : ScriptableObject
{
  private const bool QuietSkeletonData = true;
  [SerializeField]
  protected SkeletonDataAsset skeletonDataAsset;
  [SerializeField]
  [SpineEvent("", "skeletonDataAsset", true, false, false)]
  protected string eventName;
  private EventData eventData;

  public EventData EventData
  {
    get
    {
      if (this.eventData == null)
        this.Initialize();
      return this.eventData;
    }
  }

  public void Initialize()
  {
    if ((Object) this.skeletonDataAsset == (Object) null)
      return;
    this.eventData = this.skeletonDataAsset.GetSkeletonData(true).FindEvent(this.eventName);
    if (this.eventData != null)
      return;
    Debug.LogWarningFormat("Event Data '{0}' not found in SkeletonData : {1}.", new object[2]
    {
      (object) this.eventName,
      (object) this.skeletonDataAsset.name
    });
  }

  public static implicit operator EventData(EventDataReferenceAsset asset) => asset.EventData;
}
