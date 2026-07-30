// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SkeletonDataAsset
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

[CreateAssetMenu(fileName = "New SkeletonDataAsset", menuName = "Spine/SkeletonData Asset")]
public class SkeletonDataAsset : ScriptableObject
{
  public AtlasAssetBase[] atlasAssets = new AtlasAssetBase[0];
  public float scale = 0.01f;
  public TextAsset skeletonJSON;
  [Tooltip("Use SkeletonDataModifierAssets to apply changes to the SkeletonData after being loaded, such as apply blend mode Materials to Attachments under slots with special blend modes.")]
  public List<SkeletonDataModifierAsset> skeletonDataModifiers = new List<SkeletonDataModifierAsset>();
  [SpineAnimation("", "", false, false)]
  public string[] fromAnimation = new string[0];
  [SpineAnimation("", "", false, false)]
  public string[] toAnimation = new string[0];
  public float[] duration = new float[0];
  public float defaultMix;
  public RuntimeAnimatorController controller;
  private SkeletonData skeletonData;
  private AnimationStateData stateData;

  public bool IsLoaded => this.skeletonData != null;

  private void Reset() => this.Clear();

  public static SkeletonDataAsset CreateRuntimeInstance(
    TextAsset skeletonDataFile,
    AtlasAssetBase atlasAsset,
    bool initialize,
    float scale = 0.01f)
  {
    return SkeletonDataAsset.CreateRuntimeInstance(skeletonDataFile, new AtlasAssetBase[1]
    {
      atlasAsset
    }, (initialize ? 1 : 0) != 0, scale);
  }

  public static SkeletonDataAsset CreateRuntimeInstance(
    TextAsset skeletonDataFile,
    AtlasAssetBase[] atlasAssets,
    bool initialize,
    float scale = 0.01f)
  {
    SkeletonDataAsset instance = ScriptableObject.CreateInstance<SkeletonDataAsset>();
    instance.Clear();
    instance.skeletonJSON = skeletonDataFile;
    instance.atlasAssets = atlasAssets;
    instance.scale = scale;
    if (initialize)
      instance.GetSkeletonData(true);
    return instance;
  }

  public void Clear()
  {
    this.skeletonData = (SkeletonData) null;
    this.stateData = (AnimationStateData) null;
  }

  public AnimationStateData GetAnimationStateData()
  {
    if (this.stateData != null)
      return this.stateData;
    this.GetSkeletonData(false);
    return this.stateData;
  }

  public SkeletonData GetSkeletonData(bool quiet)
  {
    if ((UnityEngine.Object) this.skeletonJSON == (UnityEngine.Object) null)
    {
      if (!quiet)
        Debug.LogError((object) ("Skeleton JSON file not set for SkeletonData asset: " + this.name), (UnityEngine.Object) this);
      this.Clear();
      return (SkeletonData) null;
    }
    if (this.skeletonData != null)
      return this.skeletonData;
    Atlas[] atlasArray = this.GetAtlasArray();
    AttachmentLoader attachmentLoader = atlasArray.Length == 0 ? (AttachmentLoader) new RegionlessAttachmentLoader() : (AttachmentLoader) new AtlasAttachmentLoader(atlasArray);
    float scale = this.scale;
    bool flag = this.skeletonJSON.name.ToLower().Contains(".skel");
    SkeletonData skeletonData;
    try
    {
      skeletonData = !flag ? SkeletonDataAsset.ReadSkeletonData(this.skeletonJSON.text, attachmentLoader, scale) : SkeletonDataAsset.ReadSkeletonData(this.skeletonJSON.bytes, attachmentLoader, scale);
    }
    catch (Exception ex)
    {
      if (!quiet)
        Debug.LogError((object) $"Error reading skeleton JSON file for SkeletonData asset: {this.name}\n{ex.Message}\n{ex.StackTrace}", (UnityEngine.Object) this);
      return (SkeletonData) null;
    }
    if (this.skeletonDataModifiers != null)
    {
      foreach (SkeletonDataModifierAsset skeletonDataModifier in this.skeletonDataModifiers)
      {
        if ((UnityEngine.Object) skeletonDataModifier != (UnityEngine.Object) null)
          skeletonDataModifier.Apply(skeletonData);
      }
    }
    this.InitializeWithData(skeletonData);
    return this.skeletonData;
  }

  internal void InitializeWithData(SkeletonData sd)
  {
    this.skeletonData = sd;
    this.stateData = new AnimationStateData(this.skeletonData);
    this.FillStateData();
  }

  public void FillStateData()
  {
    if (this.stateData == null)
      return;
    this.stateData.defaultMix = this.defaultMix;
    int index = 0;
    for (int length = this.fromAnimation.Length; index < length; ++index)
    {
      if (this.fromAnimation[index].Length != 0 && this.toAnimation[index].Length != 0)
        this.stateData.SetMix(this.fromAnimation[index], this.toAnimation[index], this.duration[index]);
    }
  }

  internal Atlas[] GetAtlasArray()
  {
    List<Atlas> atlasList = new List<Atlas>(this.atlasAssets.Length);
    for (int index = 0; index < this.atlasAssets.Length; ++index)
    {
      AtlasAssetBase atlasAsset = this.atlasAssets[index];
      if (!((UnityEngine.Object) atlasAsset == (UnityEngine.Object) null))
      {
        Atlas atlas = atlasAsset.GetAtlas();
        if (atlas != null)
          atlasList.Add(atlas);
      }
    }
    return atlasList.ToArray();
  }

  internal static SkeletonData ReadSkeletonData(
    byte[] bytes,
    AttachmentLoader attachmentLoader,
    float scale)
  {
    using (MemoryStream input = new MemoryStream(bytes))
      return new SkeletonBinary(attachmentLoader)
      {
        Scale = scale
      }.ReadSkeletonData((Stream) input);
  }

  internal static SkeletonData ReadSkeletonData(
    string text,
    AttachmentLoader attachmentLoader,
    float scale)
  {
    StringReader reader = new StringReader(text);
    return new SkeletonJson(attachmentLoader)
    {
      Scale = scale
    }.ReadSkeletonData((TextReader) reader);
  }
}
