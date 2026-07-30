// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ColorPicker.ColorPickerPresets
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine.Events;

#nullable disable
namespace UnityEngine.UI.Extensions.ColorPicker;

public class ColorPickerPresets : MonoBehaviour
{
  public ColorPickerControl picker;
  [SerializeField]
  protected GameObject presetPrefab;
  [SerializeField]
  protected int maxPresets = 16 /*0x10*/;
  [SerializeField]
  protected Color[] predefinedPresets;
  protected List<Color> presets = new List<Color>();
  public Image createPresetImage;
  public Transform createButton;
  [SerializeField]
  public ColorPickerPresets.SaveType saveMode;
  [SerializeField]
  protected string playerPrefsKey;

  public virtual string JsonFilePath
  {
    get => $"{Application.persistentDataPath}/{this.playerPrefsKey}.json";
  }

  protected virtual void Reset()
  {
    this.playerPrefsKey = "colorpicker_" + this.GetInstanceID().ToString();
  }

  protected virtual void Awake()
  {
    this.picker.onHSVChanged.AddListener(new UnityAction<float, float, float>(this.HSVChanged));
    this.picker.onValueChanged.AddListener(new UnityAction<Color>(this.ColorChanged));
    this.picker.CurrentColor = Color.white;
    this.presetPrefab.SetActive(false);
    this.presets.AddRange((IEnumerable<Color>) this.predefinedPresets);
    this.LoadPresets(this.saveMode);
  }

  public virtual void CreatePresetButton() => this.CreatePreset(this.picker.CurrentColor);

  public virtual void LoadPresets(ColorPickerPresets.SaveType saveType)
  {
    string json = "";
    switch (saveType)
    {
      case ColorPickerPresets.SaveType.None:
        if (!string.IsNullOrEmpty(json))
        {
          try
          {
            this.presets.AddRange((IEnumerable<Color>) JsonUtility.FromJson<ColorPickerPresets.JsonColor>(json).GetColors());
          }
          catch (Exception ex)
          {
            Debug.LogException(ex);
          }
        }
        using (List<Color>.Enumerator enumerator = this.presets.GetEnumerator())
        {
          while (enumerator.MoveNext())
            this.CreatePreset(enumerator.Current, true);
          break;
        }
      case ColorPickerPresets.SaveType.PlayerPrefs:
        if (PlayerPrefs.HasKey(this.playerPrefsKey))
        {
          json = PlayerPrefs.GetString(this.playerPrefsKey);
          goto case ColorPickerPresets.SaveType.None;
        }
        goto case ColorPickerPresets.SaveType.None;
      case ColorPickerPresets.SaveType.JsonFile:
        if (File.Exists(this.JsonFilePath))
        {
          json = File.ReadAllText(this.JsonFilePath);
          goto case ColorPickerPresets.SaveType.None;
        }
        goto case ColorPickerPresets.SaveType.None;
      default:
        throw new NotImplementedException(saveType.ToString());
    }
  }

  public virtual void SavePresets(ColorPickerPresets.SaveType saveType)
  {
    if (this.presets == null || this.presets.Count <= 0)
    {
      Debug.LogError((object) ("presets cannot be null or empty: " + (this.presets == null ? "NULL" : "EMPTY")));
    }
    else
    {
      ColorPickerPresets.JsonColor jsonColor = new ColorPickerPresets.JsonColor();
      jsonColor.SetColors(this.presets.ToArray());
      string json = JsonUtility.ToJson((object) jsonColor);
      switch (saveType)
      {
        case ColorPickerPresets.SaveType.None:
          Debug.LogWarning((object) "Called SavePresets with SaveType = None...");
          break;
        case ColorPickerPresets.SaveType.PlayerPrefs:
          PlayerPrefs.SetString(this.playerPrefsKey, json);
          break;
        case ColorPickerPresets.SaveType.JsonFile:
          File.WriteAllText(this.JsonFilePath, json);
          break;
        default:
          throw new NotImplementedException(saveType.ToString());
      }
    }
  }

  public virtual void CreatePreset(Color color, bool loading)
  {
    this.createButton.gameObject.SetActive(this.presets.Count < this.maxPresets);
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.presetPrefab, this.presetPrefab.transform.parent);
    gameObject.transform.SetAsLastSibling();
    gameObject.SetActive(true);
    gameObject.GetComponent<Image>().color = color;
    this.createPresetImage.color = Color.white;
    if (loading)
      return;
    this.presets.Add(color);
    this.SavePresets(this.saveMode);
  }

  public virtual void CreatePreset(Color color) => this.CreatePreset(color, false);

  public virtual void PresetSelect(Image sender) => this.picker.CurrentColor = sender.color;

  protected virtual void HSVChanged(float h, float s, float v)
  {
    this.createPresetImage.color = HSVUtil.ConvertHsvToRgb((double) h * 360.0, (double) s, (double) v, 1f);
  }

  protected virtual void ColorChanged(Color color) => this.createPresetImage.color = color;

  public enum SaveType
  {
    None,
    PlayerPrefs,
    JsonFile,
  }

  protected class JsonColor
  {
    public Color32[] colors;

    public void SetColors(Color[] colorsIn)
    {
      this.colors = new Color32[colorsIn.Length];
      for (int index = 0; index < colorsIn.Length; ++index)
        this.colors[index] = (Color32) colorsIn[index];
    }

    public Color[] GetColors()
    {
      Color[] colors = new Color[this.colors.Length];
      for (int index = 0; index < this.colors.Length; ++index)
        colors[index] = (Color) this.colors[index];
      return colors;
    }
  }
}
