// Decompiled with JetBrains decompiler
// Type: PostProcessingBehavior
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MyTimeline;
using OccaSoftware.LSPP.Runtime;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

#nullable disable
public class PostProcessingBehavior : PlayableBehaviour
{
  public Dictionary<string, Dictionary<string, FieldInfoProperty>> postProcessingProperty;
  public Volume volume;

  public override void OnGraphStart(Playable playable)
  {
    this.SetPostProcessingData(new Action<VolumeComponent, FieldInfo, FieldInfoProperty>(this.SetProfileOriginValue));
  }

  public override void OnGraphStop(Playable playable)
  {
    this.SetPostProcessingData(new Action<VolumeComponent, FieldInfo, FieldInfoProperty>(this.ResetProfileValue));
  }

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    this.SetPostProcessingData(new Action<VolumeComponent, FieldInfo, FieldInfoProperty>(this.SetProfileValue));
  }

  public override void PrepareFrame(Playable playable, FrameData info)
  {
    int num1 = 0;
    int inputPort1 = -1;
    int inputPort2 = -1;
    bool flag = false;
    float weight = 1f;
    for (int index = 0; index < PlayableExtensions.GetInputCount<Playable>(playable); ++index)
    {
      float inputWeight = PlayableExtensions.GetInputWeight<Playable>(playable, index);
      ScriptPlayable<PostProcessingBehavior> input1 = (ScriptPlayable<PostProcessingBehavior>) PlayableExtensions.GetInput<Playable>(playable, index);
      if (input1.GetBehaviour() != null && PlayableExtensions.GetPlayState<Playable>(playable) == PlayState.Playing && (double) inputWeight > 0.0)
      {
        inputPort1 = inputPort2;
        inputPort2 = index;
        weight = inputWeight;
        if (++num1 == 2)
        {
          Playable input2 = PlayableExtensions.GetInput<Playable>(playable, inputPort1);
          flag = PlayableExtensions.GetTime<ScriptPlayable<PostProcessingBehavior>>(input1) >= PlayableExtensions.GetTime<Playable>(input2);
          if (PlayableExtensions.GetTime<ScriptPlayable<PostProcessingBehavior>>(input1) == PlayableExtensions.GetTime<Playable>(input2))
          {
            flag = PlayableExtensions.GetDuration<ScriptPlayable<PostProcessingBehavior>>(input1) < PlayableExtensions.GetDuration<Playable>(input2);
            break;
          }
          break;
        }
      }
    }
    if (num1 == 1 && (double) weight < 1.0 && PlayableExtensions.GetTime<Playable>(PlayableExtensions.GetInput<Playable>(playable, inputPort2)) > PlayableExtensions.GetDuration<Playable>(PlayableExtensions.GetInput<Playable>(playable, inputPort2)) / 2.0)
      flag = true;
    if (flag)
    {
      int num2 = inputPort2;
      int num3 = inputPort1;
      inputPort1 = num2;
      inputPort2 = num3;
      weight = 1f - weight;
    }
    if (inputPort1 < 0 && inputPort2 < 0)
      return;
    Volume volume = new Volume();
    Dictionary<string, Dictionary<string, FieldInfoProperty>> dictionary1 = new Dictionary<string, Dictionary<string, FieldInfoProperty>>();
    ScriptPlayable<PostProcessingBehavior> input;
    if (inputPort1 >= 0)
    {
      input = (ScriptPlayable<PostProcessingBehavior>) PlayableExtensions.GetInput<Playable>(playable, inputPort1);
      PostProcessingBehavior behaviour = input.GetBehaviour();
      dictionary1 = behaviour.postProcessingProperty;
      volume = behaviour.volume;
    }
    Dictionary<string, Dictionary<string, FieldInfoProperty>> dictionary2 = new Dictionary<string, Dictionary<string, FieldInfoProperty>>();
    if (inputPort2 >= 0)
    {
      input = (ScriptPlayable<PostProcessingBehavior>) PlayableExtensions.GetInput<Playable>(playable, inputPort2);
      PostProcessingBehavior behaviour = input.GetBehaviour();
      dictionary2 = behaviour.postProcessingProperty;
      if ((UnityEngine.Object) volume == (UnityEngine.Object) null)
        volume = behaviour.volume;
    }
    if ((UnityEngine.Object) volume == (UnityEngine.Object) null || (UnityEngine.Object) volume.profile == (UnityEngine.Object) null || volume.profile.components == null || dictionary1.Count == 0 || dictionary2.Count == 0)
      return;
    foreach (VolumeComponent component in volume.profile.components)
    {
      Dictionary<string, FieldInfoProperty> dictionary3;
      Dictionary<string, FieldInfoProperty> dictionary4;
      if (dictionary1.TryGetValue(component.name, out dictionary3) && dictionary2.TryGetValue(component.name, out dictionary4))
      {
        foreach (FieldInfo field in component.GetType().GetFields())
        {
          FieldInfoProperty fieldInfoPropertyA;
          FieldInfoProperty fieldInfoPropertyB;
          if (dictionary3.TryGetValue(field.Name, out fieldInfoPropertyA) && dictionary4.TryGetValue(field.Name, out fieldInfoPropertyB))
            this.SetProfileValue(component, field, fieldInfoPropertyA, fieldInfoPropertyB, weight);
        }
      }
    }
  }

  private void SetPostProcessingData(
    Action<VolumeComponent, FieldInfo, FieldInfoProperty> action)
  {
    if ((UnityEngine.Object) this.volume == (UnityEngine.Object) null || (UnityEngine.Object) this.volume.profile == (UnityEngine.Object) null || this.volume.profile.components == null || this.postProcessingProperty == null || this.postProcessingProperty.Count == 0)
      return;
    foreach (VolumeComponent component in this.volume.profile.components)
    {
      Dictionary<string, FieldInfoProperty> dictionary;
      if (this.postProcessingProperty.TryGetValue(component.name, out dictionary))
      {
        foreach (FieldInfo field in component.GetType().GetFields())
        {
          FieldInfoProperty fieldInfoProperty;
          if (dictionary.TryGetValue(field.Name, out fieldInfoProperty) && action != null)
            action(component, field, fieldInfoProperty);
        }
      }
    }
  }

  private void SetProfileValue(
    VolumeComponent profile,
    FieldInfo fieldInfo,
    FieldInfoProperty fieldInfoPropertyA,
    FieldInfoProperty fieldInfoPropertyB,
    float weight)
  {
    if ((UnityEngine.Object) profile == (UnityEngine.Object) null || fieldInfo == (FieldInfo) null || fieldInfoPropertyA == null || fieldInfoPropertyB == null)
      return;
    switch (fieldInfo.GetValue((object) profile))
    {
      case IntParameter intParameter:
        intParameter.value = (int) Mathf.Lerp((float) fieldInfoPropertyA.IntValue, (float) fieldInfoPropertyB.IntValue, weight);
        break;
      case FloatParameter floatParameter:
        floatParameter.value = Mathf.Lerp(fieldInfoPropertyA.FloatValue, fieldInfoPropertyB.FloatValue, weight);
        break;
      case ColorParameter colorParameter:
        colorParameter.value = Color.Lerp(fieldInfoPropertyA.ColorValue, fieldInfoPropertyB.ColorValue, weight);
        break;
      case Vector2Parameter vector2Parameter:
        vector2Parameter.value = Vector2.Lerp(fieldInfoPropertyA.Vector2Value, fieldInfoPropertyB.Vector2Value, weight);
        break;
      case Vector3Parameter vector3Parameter:
        vector3Parameter.value = Vector3.Lerp(fieldInfoPropertyA.Vector3Value, fieldInfoPropertyB.Vector3Value, weight);
        break;
      case Vector4Parameter vector4Parameter:
        vector4Parameter.value = Vector4.Lerp(fieldInfoPropertyA.Vector4Value, fieldInfoPropertyB.Vector4Value, weight);
        break;
    }
  }

  private void SetProfileValue(
    VolumeComponent profile,
    FieldInfo fieldInfo,
    FieldInfoProperty fieldInfoProperty)
  {
    if ((UnityEngine.Object) profile == (UnityEngine.Object) null || fieldInfo == (FieldInfo) null || fieldInfoProperty == null)
      return;
    switch (fieldInfo.GetValue((object) profile))
    {
      case IntParameter intParameter:
        intParameter.value = fieldInfoProperty.IntValue;
        break;
      case FloatParameter floatParameter:
        floatParameter.value = fieldInfoProperty.FloatValue;
        break;
      case ColorParameter colorParameter:
        colorParameter.value = fieldInfoProperty.ColorValue;
        break;
      case Vector2Parameter vector2Parameter:
        vector2Parameter.value = fieldInfoProperty.Vector2Value;
        break;
      case Vector3Parameter vector3Parameter:
        vector3Parameter.value = fieldInfoProperty.Vector3Value;
        break;
      case Vector4Parameter vector4Parameter:
        vector4Parameter.value = fieldInfoProperty.Vector4Value;
        break;
      case BoolParameter boolParameter:
        boolParameter.value = fieldInfoProperty.BoolValue;
        break;
      case TextureParameter textureParameter:
        textureParameter.value = fieldInfoProperty.TextureValue;
        break;
      case TextureCurveParameter textureCurveParameter:
        textureCurveParameter.value = fieldInfoProperty.TextureCurveValue;
        break;
      case FalloffBasisParameter falloffBasisParameter:
        ((VolumeParameter<FalloffBasis>) falloffBasisParameter).value = fieldInfoProperty.FalloffBasis;
        break;
      case MotionBlurModeParameter blurModeParameter:
        blurModeParameter.value = fieldInfoProperty.MotionBlurMode;
        break;
      case FilmGrainLookupParameter grainLookupParameter:
        grainLookupParameter.value = fieldInfoProperty.FilmGrainLookup;
        break;
      case TonemappingModeParameter tonemappingModeParameter:
        tonemappingModeParameter.value = fieldInfoProperty.TonemappingMode;
        break;
      case DepthOfFieldModeParameter fieldModeParameter:
        fieldModeParameter.value = fieldInfoProperty.DepthOfFieldMode;
        break;
      case HalfTone.HalfToneModeParameter toneModeParameter:
        toneModeParameter.value = fieldInfoProperty.HalfTonePostType;
        break;
      case MotionBlurQualityParameter qualityParameter:
        qualityParameter.value = fieldInfoProperty.MotionBlurQuality;
        break;
    }
  }

  private void SetProfileOriginValue(
    VolumeComponent profile,
    FieldInfo fieldInfo,
    FieldInfoProperty fieldInfoProperty)
  {
    if ((UnityEngine.Object) profile == (UnityEngine.Object) null || fieldInfo == (FieldInfo) null || fieldInfoProperty == null)
      return;
    switch (fieldInfo.GetValue((object) profile))
    {
      case IntParameter intParameter:
        fieldInfoProperty.OriginInt = intParameter.value;
        break;
      case FloatParameter floatParameter:
        fieldInfoProperty.OriginFloat = floatParameter.value;
        break;
      case ColorParameter colorParameter:
        fieldInfoProperty.OriginColor = colorParameter.value;
        break;
      case Vector2Parameter vector2Parameter:
        fieldInfoProperty.OriginVector2 = vector2Parameter.value;
        break;
      case Vector3Parameter vector3Parameter:
        fieldInfoProperty.OriginVector3 = vector3Parameter.value;
        break;
      case Vector4Parameter vector4Parameter:
        fieldInfoProperty.OriginVector4 = vector4Parameter.value;
        break;
      case BoolParameter boolParameter:
        fieldInfoProperty.OriginBool = boolParameter.value;
        break;
      case TextureParameter textureParameter:
        fieldInfoProperty.OriginTexture = textureParameter.value;
        break;
      case TextureCurveParameter textureCurveParameter:
        fieldInfoProperty.OriginTextureCurve = textureCurveParameter.value;
        break;
      case FalloffBasisParameter falloffBasisParameter:
        fieldInfoProperty.OriginFalloffBasis = ((VolumeParameter<FalloffBasis>) falloffBasisParameter).value;
        break;
      case MotionBlurModeParameter blurModeParameter:
        fieldInfoProperty.OriginMotionBlurMode = blurModeParameter.value;
        break;
      case FilmGrainLookupParameter grainLookupParameter:
        fieldInfoProperty.OriginFilmGrainLookup = grainLookupParameter.value;
        break;
      case TonemappingModeParameter tonemappingModeParameter:
        fieldInfoProperty.OriginTonemappingMode = tonemappingModeParameter.value;
        break;
      case DepthOfFieldModeParameter fieldModeParameter:
        fieldInfoProperty.OriginDepthOfFieldMode = fieldModeParameter.value;
        break;
      case HalfTone.HalfToneModeParameter toneModeParameter:
        fieldInfoProperty.OriginPostTypes = toneModeParameter.value;
        break;
      case MotionBlurQualityParameter qualityParameter:
        fieldInfoProperty.OriginMotionBlurQuality = qualityParameter.value;
        break;
    }
  }

  private void ResetProfileValue(
    VolumeComponent profile,
    FieldInfo fieldInfo,
    FieldInfoProperty fieldInfoProperty)
  {
    if ((UnityEngine.Object) profile == (UnityEngine.Object) null || fieldInfo == (FieldInfo) null || fieldInfoProperty == null)
      return;
    switch (fieldInfo.GetValue((object) profile))
    {
      case IntParameter intParameter:
        intParameter.value = fieldInfoProperty.OriginInt;
        break;
      case FloatParameter floatParameter:
        floatParameter.value = fieldInfoProperty.OriginFloat;
        break;
      case ColorParameter colorParameter:
        colorParameter.value = fieldInfoProperty.OriginColor;
        break;
      case Vector2Parameter vector2Parameter:
        vector2Parameter.value = fieldInfoProperty.OriginVector2;
        break;
      case Vector3Parameter vector3Parameter:
        vector3Parameter.value = fieldInfoProperty.OriginVector3;
        break;
      case Vector4Parameter vector4Parameter:
        vector4Parameter.value = fieldInfoProperty.OriginVector4;
        break;
      case BoolParameter boolParameter:
        boolParameter.value = fieldInfoProperty.OriginBool;
        break;
      case TextureParameter textureParameter:
        textureParameter.value = fieldInfoProperty.OriginTexture;
        break;
      case TextureCurveParameter textureCurveParameter:
        textureCurveParameter.value = fieldInfoProperty.OriginTextureCurve;
        break;
      case FalloffBasisParameter falloffBasisParameter:
        ((VolumeParameter<FalloffBasis>) falloffBasisParameter).value = fieldInfoProperty.OriginFalloffBasis;
        break;
      case MotionBlurModeParameter blurModeParameter:
        blurModeParameter.value = fieldInfoProperty.OriginMotionBlurMode;
        break;
      case FilmGrainLookupParameter grainLookupParameter:
        grainLookupParameter.value = fieldInfoProperty.OriginFilmGrainLookup;
        break;
      case TonemappingModeParameter tonemappingModeParameter:
        tonemappingModeParameter.value = fieldInfoProperty.OriginTonemappingMode;
        break;
      case DepthOfFieldModeParameter fieldModeParameter:
        fieldModeParameter.value = fieldInfoProperty.OriginDepthOfFieldMode;
        break;
      case HalfTone.HalfToneModeParameter toneModeParameter:
        toneModeParameter.value = fieldInfoProperty.OriginPostTypes;
        break;
      case MotionBlurQualityParameter qualityParameter:
        qualityParameter.value = fieldInfoProperty.OriginMotionBlurQuality;
        break;
    }
  }
}
