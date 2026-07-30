// Decompiled with JetBrains decompiler
// Type: CommonPlayAudioComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.OdinInspector;
using System.Collections;
using TPS.RunTime;
using TPSData;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class CommonPlayAudioComponent : CommonComponentBase
{
  public SharedPInt ResID;
  public int StaticResID;
  public SharedPInt Index;
  public SharedPBeUnit target;
  public SharedPInt IndexUnitID;
  public SharedPInt DynamicsID;
  public TPSData.PointType PointType;
  public SharedPVector3 Position;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (CommonPlayAudioComponent));

  public override void EditorInit()
  {
    this.Index = SharedPInt.EditorAcquire(-1);
    this.DynamicsID = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.ResID?.SafeSetReferenceID(uid);
    this.target?.SafeSetReferenceID(uid);
    this.Index?.SafeSetReferenceID(uid);
    this.Position?.SafeSetReferenceID(uid);
    this.IndexUnitID?.SafeSetReferenceID(uid);
    this.DynamicsID?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonPlayAudioComponent playAudioComponent = ReferencePool.Acquire<CommonPlayAudioComponent>();
    playAudioComponent.ResID = this.ResID?.Copy();
    playAudioComponent.target = this.target?.Copy();
    playAudioComponent.Index = this.Index?.Copy();
    playAudioComponent.StaticResID = this.StaticResID;
    playAudioComponent.PointType = this.PointType;
    playAudioComponent.Position = this.Position?.Copy();
    playAudioComponent.IndexUnitID = this.IndexUnitID?.Copy();
    playAudioComponent.DynamicsID = this.DynamicsID?.Copy();
    return (IComponent) playAudioComponent;
  }

  public override void Clear()
  {
    SharedPInt resId = this.ResID;
    if (resId != null)
      ((IReference) resId).Release();
    SharedPBeUnit target = this.target;
    if (target != null)
      ((IReference) target).Release();
    SharedPInt index = this.Index;
    if (index != null)
      ((IReference) index).Release();
    SharedPVector3 position = this.Position;
    if (position != null)
      ((IReference) position).Release();
    SharedPInt indexUnitId = this.IndexUnitID;
    if (indexUnitId != null)
      ((IReference) indexUnitId).Release();
    SharedPInt dynamicsId = this.DynamicsID;
    if (dynamicsId == null)
      return;
    ((IReference) dynamicsId).Release();
  }

  private static IEnumerable GetAudioID()
  {
    ValueDropdownList<int> audioId = new ValueDropdownList<int>();
    foreach (ResourceSht resourceSht in Singleton<ExcelDataLoader>.instance.GetList<ResourceSht>())
    {
      if (resourceSht.ResourceType == ResourceType.Audio)
        audioId.Add($"{resourceSht.Name}_{resourceSht.ID}", resourceSht.ID);
    }
    return (IEnumerable) audioId;
  }

  public override bool IsStateless => true;

  public override void OnEnter(BaseUnit context)
  {
    if (context == null)
      return;
    int uid = context.UID;
    using (CommonPlayAudioComponent.s_PreparePerfMarker.Auto())
    {
      SharedPInt resId = this.ResID;
      int resID = resId != null ? resId.GetValue(uid) : this.StaticResID;
      BeUnit casterFromContext = CommonComponentBase.GetCasterFromContext(context);
      BeUnit targetValue = this.target == null ? CommonComponentBase.GetOwnerFromContext(context, this.Type) : this.target.GetValue(uid);
      int castID = casterFromContext != null ? casterFromContext.ExcelID : 16100038;
      SharedPInt dynamicsId = this.DynamicsID;
      int dynamicsID = dynamicsId != null ? dynamicsId.GetValue(uid) : 0;
      if (this.IndexUnitID != null)
      {
        int num = this.IndexUnitID.GetValue(uid);
        if (num != 0)
          castID = num;
      }
      this.PostAudioEvent(resID, castID, targetValue, dynamicsID, uid, casterFromContext);
    }
  }

  private void PostAudioEvent(
    int resID,
    int castID,
    BeUnit targetValue,
    int dynamicsID,
    int uid,
    BeUnit caster)
  {
    GameObject pointGameObject = targetValue == null || (Object) targetValue.beObject == (Object) null ? (GameObject) null : targetValue.beObject.GetPointGameObject(this.PointType);
    if (this.Index == null)
      Singleton<AudioManager>.instance.PlayBeUnitVoice(resID, castID, pointGameObject, dynamicsID: dynamicsID, beUnit: caster);
    else
      Singleton<AudioManager>.instance.PlayBeUnitVoice(resID, castID, pointGameObject, this.Index.GetValue(uid), dynamicsID: dynamicsID, beUnit: caster);
  }

  public interface IAudioComponent : 
    IDynamicParams<CommonPlayAudioComponent.IAudioComponent>,
    IDynamicReference,
    IDynamicCopy<CommonPlayAudioComponent.IAudioComponent>,
    IReference,
    IDynamicEditorInit
  {
    void PostAudioEvent(int castID, GameObject gameObject);
  }

  public class EffectAudio : 
    CommonPlayAudioComponent.IAudioComponent,
    IDynamicParams<CommonPlayAudioComponent.IAudioComponent>,
    IDynamicReference,
    IDynamicCopy<CommonPlayAudioComponent.IAudioComponent>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPInt ResID;
    public int StaticResID;
    public SharedPInt Index;

    private static IEnumerable GetAudioID()
    {
      ValueDropdownList<int> audioId = new ValueDropdownList<int>();
      foreach (ResourceSht resourceSht in Singleton<ExcelDataLoader>.instance.GetList<ResourceSht>())
      {
        if (resourceSht.ResourceType == ResourceType.Audio)
          audioId.Add($"{resourceSht.Name}_{resourceSht.ID}", resourceSht.ID);
      }
      return (IEnumerable) audioId;
    }

    public void SafeSetReferenceID(int uid)
    {
      this.ResID?.SafeSetReferenceID(uid);
      this.Index?.SafeSetReferenceID(uid);
    }

    public CommonPlayAudioComponent.IAudioComponent Copy()
    {
      CommonPlayAudioComponent.EffectAudio effectAudio = ReferencePool.Acquire<CommonPlayAudioComponent.EffectAudio>();
      effectAudio.ResID = this.ResID?.Copy();
      effectAudio.StaticResID = this.StaticResID;
      effectAudio.Index = this.Index?.Copy();
      return (CommonPlayAudioComponent.IAudioComponent) effectAudio;
    }

    public void Clear()
    {
      SharedPInt resId = this.ResID;
      if (resId != null)
        ((IReference) resId).Release();
      SharedPInt index = this.Index;
      if (index == null)
        return;
      ((IReference) index).Release();
    }

    public void PostAudioEvent(int castID, GameObject gameObject)
    {
      SharedPInt resId = this.ResID;
      int resID = resId != null ? resId.Value : this.StaticResID;
      if (this.Index == null)
        Singleton<AudioManager>.instance.PlayBeUnitVoice(resID, castID, gameObject);
      else
        Singleton<AudioManager>.instance.PlayBeUnitVoice(resID, castID, gameObject, this.Index.Value);
    }

    public void EditorInit()
    {
    }
  }
}
