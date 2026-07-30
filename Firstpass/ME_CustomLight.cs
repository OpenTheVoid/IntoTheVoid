// Decompiled with JetBrains decompiler
// Type: ME_CustomLight
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
[ExecuteInEditMode]
public class ME_CustomLight : MonoBehaviour
{
  private static int MaxLightsCount = 10;
  private Texture2D PointLightAttenuation;
  private List<Light> sceneLights;

  private void Awake()
  {
    Shader.SetGlobalTexture("ME_PointLightAttenuation", (Texture) this.PointLightAttenuation);
    Shader.SetGlobalVectorArray("ME_LightPositions", this.ListToArrayWithMaxCount((List<Vector4>) null, ME_CustomLight.MaxLightsCount));
    Shader.SetGlobalVectorArray("ME_LightColors", this.ListToArrayWithMaxCount((List<Vector4>) null, ME_CustomLight.MaxLightsCount));
    this.sceneLights = ((IEnumerable<Light>) Object.FindObjectsOfType<Light>()).ToList<Light>();
    this.PointLightAttenuation = this.GeneratePointAttenuationTexture();
    Shader.SetGlobalTexture("ME_PointLightAttenuation", (Texture) this.PointLightAttenuation);
  }

  private void Update()
  {
    List<Light> allLights = this.GetAllLights();
    int num = 0;
    List<Vector4> vector4List1 = new List<Vector4>();
    List<Vector4> vector4List2 = new List<Vector4>();
    Shader.SetGlobalInt("ME_LightCount", num + this.FillDirectionalLights(allLights, vector4List1, vector4List2) + this.FillPointLights(this.SortPointLightsByDistance(allLights), vector4List1, vector4List2));
    Shader.SetGlobalVectorArray("ME_LightPositions", this.ListToArrayWithMaxCount(vector4List1, ME_CustomLight.MaxLightsCount));
    Shader.SetGlobalVectorArray("ME_LightColors", this.ListToArrayWithMaxCount(vector4List2, ME_CustomLight.MaxLightsCount));
    Shader.SetGlobalColor("ME_AmbientColor", this.SampleLightProbesUp(this.transform.position, 0.5f));
  }

  private void OnDisable()
  {
    Shader.SetGlobalInt("ME_LightCount", 0);
    Shader.SetGlobalVectorArray("ME_LightPositions", new Vector4[1]
    {
      Vector4.zero
    });
    Shader.SetGlobalVectorArray("ME_LightColors", new Vector4[1]
    {
      Vector4.zero
    });
    Shader.SetGlobalColor("ME_AmbientColor", Color.black);
  }

  private List<Light> GetAllLights()
  {
    List<Light> list = ((IEnumerable<Light>) this.transform.root.GetComponentsInChildren<Light>()).ToList<Light>();
    foreach (Light sceneLight in this.sceneLights)
    {
      if ((Object) sceneLight != (Object) null)
        list.Add(sceneLight);
    }
    return list;
  }

  private int FillDirectionalLights(
    List<Light> lights,
    List<Vector4> lightPositions,
    List<Vector4> lightColors)
  {
    int num = 0;
    for (int index = 0; index < lights.Count; ++index)
    {
      if (lights[index].isActiveAndEnabled && lights[index].type == LightType.Directional)
      {
        Vector3 vector3 = -lights[index].transform.forward;
        lightPositions.Add(new Vector4(vector3.x, vector3.y, vector3.z, 0.0f));
        Color color = lights[index].color * lights[index].intensity;
        lightColors.Add(new Vector4(color.r, color.g, color.b, 0.0f));
        ++num;
      }
    }
    return num;
  }

  private int FillPointLights(
    List<Light> lights,
    List<Vector4> lightPositions,
    List<Vector4> lightColors)
  {
    int num = 0;
    for (int index = 0; index < lights.Count; ++index)
    {
      if (lights[index].isActiveAndEnabled && lights[index].type == LightType.Point)
      {
        Vector3 position = lights[index].transform.position;
        lightPositions.Add(new Vector4(position.x, position.y, position.z, lights[index].range));
        Color color = lights[index].color * lights[index].intensity;
        lightColors.Add(new Vector4(color.r, color.g, color.b, 1f));
        ++num;
      }
    }
    return num;
  }

  private Vector4[] ListToArrayWithMaxCount(List<Vector4> list, int count)
  {
    Vector4[] arrayWithMaxCount = new Vector4[count];
    for (int index = 0; index < count; ++index)
      arrayWithMaxCount[index] = list == null || list.Count <= index ? Vector4.zero : list[index];
    return arrayWithMaxCount;
  }

  private List<Light> SortPointLightsByDistance(List<Light> lights)
  {
    Vector3 position = this.transform.position;
    SortedDictionary<float, Light> sortedDictionary = new SortedDictionary<float, Light>();
    foreach (Light light in lights)
    {
      float key = (position - light.transform.position).magnitude + Random.Range(-10000f, 10000f) / 1000000f;
      if (!sortedDictionary.ContainsKey(key))
        sortedDictionary.Add(key, light);
    }
    return sortedDictionary.Values.ToList<Light>();
  }

  public Color SampleLightProbesUp(Vector3 pos, float grayScaleFactor)
  {
    SphericalHarmonicsL2 probe;
    LightProbes.GetInterpolatedProbe(pos, (Renderer) null, out probe);
    Vector4 a1 = new Vector4(probe[0, 3], probe[0, 1], probe[0, 2], probe[0, 0] - probe[0, 6]);
    Vector4 a2 = new Vector4(probe[1, 3], probe[1, 1], probe[1, 2], probe[1, 0] - probe[1, 6]);
    Vector4 a3 = new Vector4(probe[2, 3], probe[2, 1], probe[2, 2], probe[2, 0] - probe[2, 6]);
    Vector4 a4 = new Vector4(probe[0, 4], probe[0, 6], probe[0, 5] * 3f, probe[0, 7]);
    Vector4 a5 = new Vector4(probe[1, 4], probe[1, 6], probe[1, 5] * 3f, probe[1, 7]);
    Vector4 a6 = new Vector4(probe[2, 4], probe[2, 6], probe[2, 5] * 3f, probe[2, 7]);
    Vector3 vector3_1 = new Vector3(probe[0, 8], probe[2, 8], probe[1, 8]);
    Vector4 b1 = new Vector4(0.0f, 1f, 0.0f, 1f);
    Color black1 = Color.black with
    {
      r = Vector4.Dot(a1, b1),
      g = Vector4.Dot(a2, b1),
      b = Vector4.Dot(a3, b1)
    };
    Vector4 b2 = new Vector4(b1.x * b1.y, b1.y * b1.z, b1.z * b1.z, b1.z * b1.x);
    Color black2 = Color.black with
    {
      r = Vector4.Dot(a4, b2),
      g = Vector4.Dot(a5, b2),
      b = Vector4.Dot(a6, b2)
    };
    double num1 = (double) b1.x * (double) b1.x - (double) b1.y * (double) b1.y;
    Vector3 vector3_2 = vector3_1 * (float) num1;
    Color color1 = new Color(vector3_2.x, vector3_2.y, vector3_2.z);
    Color a7 = black1 + black2 + color1;
    float num2 = (float) ((double) a7.r * 0.33000001311302185 + (double) a7.g * 0.33000001311302185 + (double) a7.b * 0.33000001311302185);
    Color color2 = Color.Lerp(a7, Color.white * num2, grayScaleFactor);
    return QualitySettings.activeColorSpace == ColorSpace.Gamma ? (black1 + black2 + color1).gamma : color2;
  }

  private Texture2D GeneratePointAttenuationTexture()
  {
    Texture2D attenuationTexture = new Texture2D(256 /*0x0100*/, 1);
    attenuationTexture.wrapMode = TextureWrapMode.Clamp;
    for (int x = 0; x < 256 /*0x0100*/; ++x)
    {
      float num1 = (float) x / 256f;
      float num2 = Mathf.Clamp01((float) (1.0 / (1.0 + 25.0 * (double) num1 * (double) num1)) * Mathf.Clamp01((float) ((1.0 - (double) num1) * 5.0)));
      attenuationTexture.SetPixel(x, 0, Color.white * num2);
    }
    attenuationTexture.Apply();
    return attenuationTexture;
  }
}
