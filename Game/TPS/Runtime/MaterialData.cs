// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.MaterialData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections.Generic;
using System.Linq;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class MaterialData
{
  private readonly float _baseIce;
  private readonly float _baseStrength;
  private readonly Color _beHitGlossColor = GameConfigUtilities.CharacterHitMaterialRimColor;
  private readonly int _materialOriginQueue;
  private readonly Material _material;
  private readonly int _sharedMaterialID;
  private Dictionary<int, Sequence> _matPropertySequenceDic;
  private bool hasRimColor;
  private bool hasRimStrength;
  private Color? _OriginalRimColor;
  public float? _OriginalStrength;
  private const float Interval = 0.100000016f;
  private bool _rimPropertiesCached;
  private Color? _cachedRimColor;
  private float? _cachedRimStrength;

  public int SharedMaterialID => this._sharedMaterialID;

  public Material Material => this._material;

  public Color OriginalRimColor
  {
    get
    {
      if (!this._OriginalRimColor.HasValue)
        this._OriginalRimColor = new Color?(Singleton<MaterialDataManager>.instance.GetColor(this._sharedMaterialID, MaterialDataManager.RimColor));
      return this._OriginalRimColor.Value;
    }
  }

  public float OriginalStrength
  {
    get
    {
      if (!this._OriginalStrength.HasValue)
        this._OriginalStrength = new float?(Singleton<MaterialDataManager>.instance.GetFloat(this._sharedMaterialID, MaterialDataManager.RimStrength));
      return this._OriginalStrength.Value;
    }
  }

  public MaterialData(Material mat, Material sharedMaterial)
  {
    this._material = mat;
    this._material.DisableKeyword(MaterialDataManager.DissolveKey);
    this._sharedMaterialID = sharedMaterial.GetInstanceID();
    Singleton<MaterialDataManager>.instance.AddMaterial(sharedMaterial);
    this._matPropertySequenceDic = new Dictionary<int, Sequence>();
    this._materialOriginQueue = this._material.renderQueue;
    if ((Object) mat != (Object) null && mat.HasProperty(MaterialDataManager.RimStrength))
      this._baseStrength = mat.GetFloat(MaterialDataManager.RimStrength);
    if ((Object) mat != (Object) null && mat.HasProperty(MaterialDataManager.IceVal))
      this._baseIce = mat.GetFloat(MaterialDataManager.IceVal);
    this.hasRimColor = this._material.HasProperty(MaterialDataManager.RimColor);
    this.hasRimStrength = this._material.HasProperty(MaterialDataManager.RimStrength);
  }

  public void OnDead()
  {
    if (!(bool) (Object) this._material)
      return;
    this._material.SetFloat(MaterialDataManager.IceVal, this._baseIce);
    this._material.SetFloat(MaterialDataManager.RimStrength, this._baseStrength);
    this._material.DisableKeyword(MaterialDataManager.DissolveKey);
  }

  public void OnObjectDestroy()
  {
  }

  public void SetMatShader(string shaderName)
  {
    if (!(bool) (Object) this._material)
      return;
    this._material.shader = Shader.Find(shaderName);
  }

  private void KillTween()
  {
    if (this._matPropertySequenceDic == null)
      return;
    foreach (KeyValuePair<int, Sequence> keyValuePair in this._matPropertySequenceDic)
    {
      if (keyValuePair.Value != null && TweenExtensions.IsActive((Tween) keyValuePair.Value) && !TweenExtensions.IsComplete((Tween) keyValuePair.Value))
        TweenExtensions.Kill((Tween) keyValuePair.Value, true);
    }
    this._matPropertySequenceDic.Clear();
    this._matPropertySequenceDic = (Dictionary<int, Sequence>) null;
  }

  public void ResetMatProperty()
  {
    if ((Object) this._material == (Object) null)
      return;
    if (this._materialOriginQueue > 0)
      this._material.renderQueue = this._materialOriginQueue;
    if (this._matPropertySequenceDic != null)
    {
      foreach (KeyValuePair<int, Sequence> keyValuePair in this._matPropertySequenceDic)
      {
        if (TweenExtensions.IsActive((Tween) keyValuePair.Value))
          TweenExtensions.Pause<Sequence>(keyValuePair.Value);
      }
    }
    Singleton<MaterialDataManager>.instance.ResetMatProperty(this._sharedMaterialID, this._material);
  }

  public void ChangeRenderQueue(int targetQueue, string name = "")
  {
    if ((Object) this._material == (Object) null)
      return;
    int nameID = 0;
    if (!string.IsNullOrEmpty(name))
      nameID = Shader.PropertyToID(name);
    if (nameID != 0 && !this._material.HasProperty(nameID))
      return;
    this._material.renderQueue = targetQueue;
  }

  public void ChangeMatProperty(
    string name,
    float endValue,
    float duration,
    Ease easeType,
    float overShoot,
    float period)
  {
    if ((Object) this._material == (Object) null)
      return;
    int id = Shader.PropertyToID(name);
    if (!this._material.HasProperty(id))
      return;
    Singleton<MaterialDataManager>.instance.SaveFloat(this._sharedMaterialID, name);
    Sequence t;
    if (this._matPropertySequenceDic.TryGetValue(id, out t) && TweenExtensions.IsActive((Tween) t))
      TweenExtensions.Kill((Tween) t);
    Sequence sequence = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    if (easeType == Ease.Flash || easeType == Ease.InFlash || easeType == Ease.OutFlash)
      TweenSettingsExtensions.Append(sequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(ShortcutExtensions.DOFloat(this._material, endValue, id, duration / 1000f), easeType, overShoot, period));
    else
      TweenSettingsExtensions.Append(sequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(ShortcutExtensions.DOFloat(this._material, endValue, id, duration / 1000f), easeType));
    TweenExtensions.Play<Sequence>(sequence);
    TweenSettingsExtensions.SetAutoKill<Sequence>(sequence, false);
    this._matPropertySequenceDic[id] = sequence;
  }

  public void ChangeMatProperty(string name, float endValue, float duration, Ease easeType)
  {
    if ((Object) this._material == (Object) null)
      return;
    int id = Shader.PropertyToID(name);
    if (!this._material.HasProperty(id))
      return;
    Singleton<MaterialDataManager>.instance.SaveFloat(this._sharedMaterialID, name);
    Sequence t;
    if (this._matPropertySequenceDic.TryGetValue(id, out t) && TweenExtensions.IsActive((Tween) t))
      TweenExtensions.Kill((Tween) t);
    Sequence sequence = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    if (easeType == Ease.Flash || easeType == Ease.InFlash || easeType == Ease.OutFlash)
      TweenSettingsExtensions.Append(sequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(ShortcutExtensions.DOFloat(this._material, endValue, id, duration / 1000f), easeType, 15f, 1f));
    else
      TweenSettingsExtensions.Append(sequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(ShortcutExtensions.DOFloat(this._material, endValue, id, duration / 1000f), easeType));
    TweenExtensions.Play<Sequence>(sequence);
    this._matPropertySequenceDic[id] = sequence;
  }

  public void ChangeMatProperty(
    string name,
    float startValue,
    float endValue,
    float duration,
    Ease easeType)
  {
    if ((Object) this._material == (Object) null)
      return;
    int id = Shader.PropertyToID(name);
    if (!this._material.HasProperty(id))
      return;
    Singleton<MaterialDataManager>.instance.SaveFloat(this._sharedMaterialID, name);
    Sequence t;
    if (this._matPropertySequenceDic.TryGetValue(id, out t) && TweenExtensions.IsActive((Tween) t))
      TweenExtensions.Kill((Tween) t);
    this._material.SetFloat(id, startValue);
    Sequence sequence = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    TweenSettingsExtensions.Append(sequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(ShortcutExtensions.DOFloat(this._material, endValue, id, duration / 1000f), easeType));
    TweenExtensions.Play<Sequence>(sequence);
    this._matPropertySequenceDic[id] = sequence;
  }

  public void ChangeMatProperty(string name, Color color, float duration, Ease easeType)
  {
    if ((Object) this._material == (Object) null)
      return;
    int id = Shader.PropertyToID(name);
    if (!this._material.HasProperty(id))
      return;
    Singleton<MaterialDataManager>.instance.SaveColor(this._sharedMaterialID, name);
    Sequence t;
    if (this._matPropertySequenceDic.TryGetValue(id, out t) && TweenExtensions.IsActive((Tween) t))
      TweenExtensions.Kill((Tween) t);
    Sequence sequence = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    TweenSettingsExtensions.Append(sequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Color, Color, ColorOptions>>(ShortcutExtensions.DOColor(this._material, color, id, duration / 1000f), easeType));
    TweenExtensions.Play<Sequence>(sequence);
    this._matPropertySequenceDic[id] = sequence;
  }

  public void ChangeMatProperty(
    string name,
    Color color,
    float duration,
    Ease easeType,
    float overShoot,
    float period)
  {
    if ((Object) this._material == (Object) null)
      return;
    int id = Shader.PropertyToID(name);
    if (!this._material.HasProperty(id))
      return;
    Singleton<MaterialDataManager>.instance.SaveColor(this._sharedMaterialID, name);
    Sequence t;
    if (this._matPropertySequenceDic.TryGetValue(id, out t) && TweenExtensions.IsActive((Tween) t))
      TweenExtensions.Kill((Tween) t);
    Sequence sequence = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    if (easeType == Ease.Flash || easeType == Ease.InFlash || easeType == Ease.OutFlash)
      TweenSettingsExtensions.Append(sequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Color, Color, ColorOptions>>(ShortcutExtensions.DOColor(this._material, color, id, duration / 1000f), easeType, overShoot, period));
    else
      TweenSettingsExtensions.Append(sequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Color, Color, ColorOptions>>(ShortcutExtensions.DOColor(this._material, color, id, duration / 1000f), easeType));
    TweenExtensions.Play<Sequence>(sequence);
    this._matPropertySequenceDic[id] = sequence;
  }

  public void ChangeMatProperty(
    string name,
    Color startValue,
    Color endValue,
    float duration,
    Ease easeType)
  {
    if ((Object) this._material == (Object) null)
      return;
    int id = Shader.PropertyToID(name);
    if (!this._material.HasProperty(id))
      return;
    Singleton<MaterialDataManager>.instance.SaveColor(this._sharedMaterialID, name);
    Sequence t;
    if (this._matPropertySequenceDic.TryGetValue(id, out t) && TweenExtensions.IsActive((Tween) t))
      TweenExtensions.Kill((Tween) t);
    this._material.SetColor(id, startValue);
    Sequence sequence = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    TweenSettingsExtensions.Append(sequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Color, Color, ColorOptions>>(ShortcutExtensions.DOColor(this._material, endValue, id, duration / 1000f), easeType));
    TweenExtensions.Play<Sequence>(sequence);
    this._matPropertySequenceDic[id] = sequence;
  }

  public bool TryGetMatPropertyColor(string name, out Color color)
  {
    color = Color.black;
    if ((Object) this._material == (Object) null)
      return false;
    int id = Shader.PropertyToID(name);
    if (!this._material.HasProperty(id))
      return false;
    Singleton<MaterialDataManager>.instance.SaveColor(this._sharedMaterialID, name);
    color = this._material.GetColor(id);
    return true;
  }

  public void ChangeMatProperty(string nameID, Color color, float intensity)
  {
    if ((Object) this._material == (Object) null || !this._material.HasProperty(nameID))
      return;
    Singleton<MaterialDataManager>.instance.SaveColor(this._sharedMaterialID, nameID);
    float num = Mathf.Pow(2f, intensity);
    Color color1 = new Color(color.r * num, color.g * num, color.b * num);
    this._material.SetColor(nameID, color1);
  }

  public void ChangeMatProperty(int nameID, Color color)
  {
    if ((Object) this._material == (Object) null || !this._material.HasProperty(nameID))
      return;
    this._material.SetColor(nameID, color);
  }

  public void ChangeMatProperty(string name, Color color)
  {
    if ((Object) this._material == (Object) null)
      return;
    int id = Shader.PropertyToID(name);
    if (!this._material.HasProperty(id))
      return;
    Singleton<MaterialDataManager>.instance.SaveColor(this._sharedMaterialID, name);
    this.ChangeMatProperty(id, color);
  }

  public void ChangeMatProperty(string name, float value)
  {
    if ((Object) this._material == (Object) null)
      return;
    int id = Shader.PropertyToID(name);
    if (!this._material.HasProperty(id))
      return;
    Singleton<MaterialDataManager>.instance.SaveFloat(this._sharedMaterialID, name);
    this.ChangeMatProperty(id, value);
  }

  public void ChangeMatProperty(string name, int value)
  {
    if ((Object) this._material == (Object) null)
      return;
    int id = Shader.PropertyToID(name);
    if (!this._material.HasProperty(id))
      return;
    Singleton<MaterialDataManager>.instance.SaveInt(this._sharedMaterialID, name);
    this.ChangeMatProperty(id, value);
  }

  public void ChangeMatProperty(int nameID, float value)
  {
    if ((Object) this._material == (Object) null || !this._material.HasProperty(nameID))
      return;
    this._material.SetFloat(nameID, value);
  }

  public void ChangeMatProperty(int nameID, int value)
  {
    if ((Object) this._material == (Object) null)
      return;
    this._material.SetInt(nameID, value);
  }

  public void ChangeMatAlphaProperty(
    string name,
    float startValue,
    float endValue,
    float duration,
    Ease easeType)
  {
    if ((Object) this._material == (Object) null)
      return;
    int id = Shader.PropertyToID(name);
    if (!this._material.HasProperty(id))
      return;
    Color color = this._material.GetColor(id);
    Color startValue1 = new Color(color.r, color.g, color.b, startValue / (float) byte.MaxValue);
    Color endValue1 = new Color(color.r, color.g, color.b, endValue / (float) byte.MaxValue);
    this.ChangeMatProperty(name, startValue1, endValue1, duration, easeType);
  }

  public void ChangeMatProperty(string name, string texturePath, bool globalProperty)
  {
    if ((Object) this._material == (Object) null)
      return;
    int nameID = Shader.PropertyToID(name);
    if (!globalProperty)
    {
      if (!this._material.HasProperty(nameID))
        return;
    }
    else if (!((IEnumerable<int>) this._material.GetTexturePropertyNameIDs()).Contains<int>(nameID))
      return;
    Texture texture;
    bool isContain = SkinRender.MatTextureDic.TryGetValue(texturePath, out texture);
    if (!((Object) texture == (Object) null))
      return;
    ResourceManager.LoadAsset<Texture2D>(texturePath, (CallBack<Texture2D>) (temp =>
    {
      texture = (Texture) temp;
      Singleton<MaterialDataManager>.instance.SaveTexture(this._sharedMaterialID, name);
      if (!isContain)
        SkinRender.MatTextureDic[texturePath] = texture;
      this._material.SetTexture(nameID, texture);
    }));
  }

  private void SetIceVal(float x)
  {
    if (!((Object) this._material != (Object) null))
      return;
    this._material.SetFloat(MaterialDataManager.IceVal, x);
  }

  private void ResetIceValToDefault(float endValue)
  {
    if (!((Object) this._material != (Object) null))
      return;
    this._material.SetFloat(MaterialDataManager.IceVal, endValue);
  }

  public void ChangeCharacter(ref Sequence sequence)
  {
    if ((Object) this._material == (Object) null || !this._material.HasProperty(MaterialDataManager.IceVal))
      return;
    if (sequence == null)
    {
      Debug.LogWarning((object) "ChangeCharacter sequence is null");
    }
    else
    {
      TweenerCore<float, float, FloatOptions> t1 = DOTween.To((DOGetter<float>) (() => this._material.GetFloat(MaterialDataManager.IceVal)), new DOSetter<float>(this.SetIceVal), 1f, 0.2f);
      TweenSettingsExtensions.OnKill<TweenerCore<float, float, FloatOptions>>(t1, (TweenCallback) (() => this.ResetIceValToDefault(0.0f)));
      TweenerCore<float, float, FloatOptions> t2 = DOTween.To((DOGetter<float>) (() => this._material.GetFloat(MaterialDataManager.IceVal)), new DOSetter<float>(this.SetIceVal), this._baseIce, 0.2f);
      TweenSettingsExtensions.OnKill<TweenerCore<float, float, FloatOptions>>(t2, (TweenCallback) (() => this.ResetIceValToDefault(this._baseIce)));
      TweenSettingsExtensions.Insert(sequence, 0.0f, (Tween) t1);
      TweenSettingsExtensions.Insert(sequence, 0.2f, (Tween) t2);
    }
  }

  public void AddMatIceProperty()
  {
    if ((Object) this._material == (Object) null)
      return;
    this._material.SetFloat(MaterialDataManager.IceVal, 1f);
  }

  public void RemoveMatIceProperty(ref Sequence sequence)
  {
    if ((Object) this._material == (Object) null || !this._material.HasProperty(MaterialDataManager.IceVal))
      return;
    TweenSettingsExtensions.Insert(sequence, 0.0f, (Tween) DOTween.To((DOGetter<float>) (() => this._material.GetFloat(MaterialDataManager.IceVal)), new DOSetter<float>(this.SetIceVal), 0.0f, 0.2f));
  }

  public void BeHitRim(ref Sequence sequence)
  {
    if ((Object) this._material == (Object) null || !this._material.HasProperty(MaterialDataManager.RimStrength))
      return;
    this._material.SetColor(MaterialDataManager.RimColor, this._beHitGlossColor);
    float num = 0.3f;
    float duration1 = num / 2f;
    float duration2 = num / 2f;
    TweenSettingsExtensions.Insert(sequence, 0.0f, (Tween) ShortcutExtensions.DOFloat(this._material, 1f, MaterialDataManager.RimStrength, duration1));
    TweenSettingsExtensions.Insert(sequence, duration1 + num, (Tween) ShortcutExtensions.DOFloat(this._material, 0.0f, MaterialDataManager.RimStrength, duration2));
  }

  public void SetRimStrength(float rimStrength)
  {
    this.ChangeMatProperty(MaterialDataManager.RimStrength, rimStrength);
  }

  public void BeHitShieldRim(ref Sequence sequence)
  {
    if ((Object) this._material == (Object) null || !this._material.HasProperty(MaterialDataManager.RimStrength))
      return;
    float interval = 0.3f;
    float duration1 = interval / 2f;
    float duration2 = interval / 2f;
    TweenSettingsExtensions.Insert(sequence, 0.0f, (Tween) ShortcutExtensions.DOFloat(this._material, 0.0f, MaterialDataManager.RimStrength, duration1));
    TweenSettingsExtensions.AppendInterval(sequence, interval);
    TweenSettingsExtensions.Insert(sequence, interval + duration1, (Tween) ShortcutExtensions.DOFloat(this._material, 1f, MaterialDataManager.RimStrength, duration2));
  }

  public void Bling(ref Sequence sequence)
  {
    if ((Object) this._material == (Object) null)
      return;
    TweenSettingsExtensions.SetLoops<Sequence>(sequence, -1);
    TweenSettingsExtensions.Insert(sequence, 0.0f, (Tween) ShortcutExtensions.DOFloat(this._material, 1f, MaterialDataManager.RimStrength, 0.1f));
    TweenSettingsExtensions.Insert(sequence, 0.0f, (Tween) ShortcutExtensions.DOFloat(this._material, 0.0f, MaterialDataManager.RimMin, 0.1f));
    TweenSettingsExtensions.Insert(sequence, 0.1f, (Tween) ShortcutExtensions.DOFloat(this._material, 0.9f, MaterialDataManager.RimStrength, 1f));
    TweenSettingsExtensions.Insert(sequence, 0.1f, (Tween) ShortcutExtensions.DOFloat(this._material, 0.15f, MaterialDataManager.RimMin, 1f));
    TweenSettingsExtensions.Insert(sequence, 1.1f, (Tween) ShortcutExtensions.DOFloat(this._material, 1f, MaterialDataManager.RimStrength, 1f));
    TweenSettingsExtensions.Insert(sequence, 1.1f, (Tween) ShortcutExtensions.DOFloat(this._material, 0.0f, MaterialDataManager.RimMin, 1f));
  }

  public void Dissolve(ref Sequence sequence, DissolveConfigBase config)
  {
    if ((Object) this._material == (Object) null)
      return;
    float duration = config.Duration;
    TweenSettingsExtensions.Insert(sequence, 0.0f, (Tween) ShortcutExtensions.DOFloat(this._material, config.EndValue, MaterialDataManager.DissolveClipID, duration));
  }

  public void InverseDissolve(ref Sequence sequence, DissolveConfigBase config)
  {
    if ((Object) this._material == (Object) null)
      return;
    float endValue = config.EndValue;
    TweenerCore<float, float, FloatOptions> t = ShortcutExtensions.DOFloat(this._material, endValue, MaterialDataManager.DissolveClipID, config.Duration);
    TweenSettingsExtensions.OnKill<TweenerCore<float, float, FloatOptions>>(t, (TweenCallback) (() =>
    {
      if (!((Object) this._material != (Object) null))
        return;
      this._material.SetFloat(MaterialDataManager.DissolveClipID, endValue);
    }));
    TweenSettingsExtensions.OnPause<TweenerCore<float, float, FloatOptions>>(t, (TweenCallback) (() =>
    {
      if (!((Object) this._material != (Object) null))
        return;
      this._material.SetFloat(MaterialDataManager.DissolveClipID, endValue);
    }));
    TweenSettingsExtensions.Insert(sequence, 0.0f, (Tween) t);
  }

  public void ResetDissolve()
  {
    if (!(bool) (Object) this._material)
      return;
    this._material.DisableKeyword(MaterialDataManager.DissolveKey);
    this._material.SetInt(MaterialDataManager.DissolveInvKey, 0);
    this._material.SetFloat(MaterialDataManager.DissolveClipID, 0.0f);
  }

  public void DissolveComplete()
  {
    if (!(bool) (Object) this._material)
      return;
    this._material.DisableKeyword(MaterialDataManager.DissolveKey);
  }

  public void DissolveStart(DissolveConfigBase config)
  {
    if (config.dissolveWithMove)
      this.SetupWorldPositions(config);
    if (!(bool) (Object) this._material)
      return;
    this._material.EnableKeyword(MaterialDataManager.DissolveKey);
    if ((bool) (Object) config.noiseTex)
      this._material.SetTexture(MaterialDataManager.DissolveTexID, (Texture) config.noiseTex);
    if (!config.dissolveDef)
    {
      this.SetupWorldPositions(config);
    }
    else
    {
      this._material.SetFloat(MaterialDataManager.DissTexXID, config.dissolveTexScrollX);
      this._material.SetFloat(MaterialDataManager.DissTexYID, config.dissolveTexScrollY);
      this._material.SetFloat(MaterialDataManager.NoiseScaleID, config.dissolveTexScale);
    }
    this._material.SetColor(MaterialDataManager.DissolveColorID, config.dissolveColor);
    this._material.SetFloat(MaterialDataManager.DissolveSmoothID, config.dissolveSmooth);
    this._material.SetFloat(MaterialDataManager.DissolveEdgeID, config.dissolveEdgeWidth);
    if ((config.DissolveType & DissolveInteractionType.Noise) != (DissolveInteractionType) 0)
      this._material.SetInt(MaterialDataManager.DissolveDefKey, 1);
    else
      this._material.SetInt(MaterialDataManager.DissolveDefKey, 0);
    this.ReversePropertyDeal(this._material, config.DissolveInv);
    int num = (double) config.EndValue == 0.0 ? 1 : 0;
    this._material.SetFloat(MaterialDataManager.DissolveClipID, (float) num);
  }

  private void SetupWorldPositions(DissolveConfigBase config)
  {
    if (!(bool) (Object) this._material)
      return;
    Vector3 position1 = new Vector3(0.0f, 0.0f, 0.0f);
    Vector3 position2 = new Vector3(0.0f, 0.0f + config.dissolveHeight, 0.0f);
    Vector3 vector3_1 = config.rootObj.transform.TransformPoint(position1);
    Vector3 vector3_2 = config.rootObj.transform.TransformPoint(position2);
    this._material.SetVector(MaterialDataManager.FootID, (Vector4) vector3_1);
    this._material.SetVector(MaterialDataManager.HeadPosID, (Vector4) vector3_2);
  }

  protected virtual void ReversePropertyDeal(Material material, int disType)
  {
    if (!(bool) (Object) material)
      return;
    material.SetInt(MaterialDataManager.DissolveInvKey, disType);
  }

  public void ChangeRimMCColor(Color color)
  {
    if (!(bool) (Object) this._material)
      return;
    this._material.SetColor(MaterialDataManager.RimMCColor, color);
  }

  public void HurtBoxBeHitRim(Color color, float strength, ref Sequence mySequence)
  {
    if ((Object) this._material == (Object) null || !this.hasRimColor || !this.hasRimStrength)
      return;
    if (!this._rimPropertiesCached)
    {
      Singleton<MaterialDataManager>.instance.SaveColor(this._sharedMaterialID, MaterialDataManager.RimColor);
      Singleton<MaterialDataManager>.instance.SaveFloat(this._sharedMaterialID, MaterialDataManager.RimStrength);
      this._rimPropertiesCached = true;
    }
    if (!this._cachedRimColor.HasValue)
      this._cachedRimColor = new Color?(Singleton<MaterialDataManager>.instance.GetColor(this._sharedMaterialID, MaterialDataManager.RimColor));
    if (!this._cachedRimStrength.HasValue)
      this._cachedRimStrength = new float?(Singleton<MaterialDataManager>.instance.GetFloat(this._sharedMaterialID, MaterialDataManager.RimStrength));
    Color endValue1 = this._cachedRimColor.Value;
    float endValue2 = this._cachedRimStrength.Value;
    TweenerCore<Color, Color, ColorOptions> t1 = TweenSettingsExtensions.SetAutoKill<TweenerCore<Color, Color, ColorOptions>>(TweenSettingsExtensions.SetRecyclable<TweenerCore<Color, Color, ColorOptions>>(ShortcutExtensions.DOColor(this._material, color, MaterialDataManager.RimColor, 0.1f), true), false);
    TweenerCore<float, float, FloatOptions> t2 = TweenSettingsExtensions.SetAutoKill<TweenerCore<float, float, FloatOptions>>(TweenSettingsExtensions.SetRecyclable<TweenerCore<float, float, FloatOptions>>(ShortcutExtensions.DOFloat(this._material, strength, MaterialDataManager.RimStrength, 0.1f), true), false);
    TweenerCore<Color, Color, ColorOptions> t3 = TweenSettingsExtensions.SetAutoKill<TweenerCore<Color, Color, ColorOptions>>(TweenSettingsExtensions.SetRecyclable<TweenerCore<Color, Color, ColorOptions>>(ShortcutExtensions.DOColor(this._material, endValue1, MaterialDataManager.RimColor, 0.1f), true), false);
    TweenerCore<float, float, FloatOptions> t4 = TweenSettingsExtensions.SetAutoKill<TweenerCore<float, float, FloatOptions>>(TweenSettingsExtensions.SetRecyclable<TweenerCore<float, float, FloatOptions>>(ShortcutExtensions.DOFloat(this._material, endValue2, MaterialDataManager.RimStrength, 0.1f), true), false);
    TweenSettingsExtensions.Insert(mySequence, 0.0f, (Tween) t1);
    TweenSettingsExtensions.Insert(mySequence, 0.0f, (Tween) t2);
    TweenSettingsExtensions.Insert(mySequence, 0.200000018f, (Tween) t3);
    TweenSettingsExtensions.Insert(mySequence, 0.200000018f, (Tween) t4);
  }
}
