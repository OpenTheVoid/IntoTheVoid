// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.BeginEndActions.FadeMaterials
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character.Identifiers;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.BeginEndActions;

[Serializable]
public class FadeMaterials : BeginEndAction
{
  [Tooltip("The name of the material property that should be faded.")]
  [SerializeField]
  protected string m_ColorPropertyName = "_Color";
  [Tooltip("The alpha color that the materials should fade to.")]
  [SerializeField]
  protected float m_TargetAlpha;
  [Tooltip("The speed of the fade.")]
  [SerializeField]
  protected float m_FadeSpeed = 0.02f;
  [Tooltip("Should the fade be reverted when the action stops?")]
  [SerializeField]
  protected bool m_RevertFadeOnStop;
  private int m_ColorID;
  private GameObject m_Character;
  private bool m_Active;
  private FadeMaterials m_BeginFadeMaterials;
  private List<Material> m_Materials = new List<Material>();
  private HashSet<Material> m_ActiveMaterials = new HashSet<Material>();
  private Dictionary<Material, OriginalMaterialValue> m_OriginalMaterialValuesMap = new Dictionary<Material, OriginalMaterialValue>();

  public string ColorPropertyName
  {
    get => this.m_ColorPropertyName;
    set => this.m_ColorPropertyName = value;
  }

  public float TargetAlpha
  {
    get => this.m_TargetAlpha;
    set => this.m_TargetAlpha = value;
  }

  public float FadeSpeed
  {
    get => this.m_FadeSpeed;
    set => this.m_FadeSpeed = value;
  }

  public List<Material> Materials => this.m_Materials;

  public HashSet<Material> ActiveMaterials => this.m_ActiveMaterials;

  public Dictionary<Material, OriginalMaterialValue> OriginalMaterialValuesMap
  {
    get => this.m_OriginalMaterialValuesMap;
  }

  public override void Initialize(
    GameObject character,
    MagicItem magicItem,
    bool beginAction,
    int index)
  {
    base.Initialize(character, magicItem, beginAction, index);
    this.m_Character = character;
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_Character, "OnCharacterChangePerspectives", new Action<bool>(this.OnChangePerspectives));
  }

  public override void Start(Transform origin)
  {
    if (this.m_ColorID == 0)
    {
      this.m_ColorID = Shader.PropertyToID(this.m_ColorPropertyName);
      if (!this.m_BeginAction && this.m_MagicItem.BeginActions != null)
      {
        for (int index = 0; index < this.m_MagicItem.BeginActions.Length; ++index)
        {
          if (this.m_MagicItem.BeginActions[index] is FadeMaterials)
          {
            this.m_BeginFadeMaterials = this.m_MagicItem.BeginActions[index] as FadeMaterials;
            break;
          }
        }
      }
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool, bool>((object) this.m_Character, "OnCharacterIndependentFade", true, true);
    if (this.m_BeginFadeMaterials == null)
    {
      if (this.m_OriginalMaterialValuesMap.Count > 0)
      {
        for (int index = 0; index < this.m_Materials.Count; ++index)
        {
          GenericObjectPool.Return<OriginalMaterialValue>(this.m_OriginalMaterialValuesMap[this.m_Materials[index]]);
          this.m_OriginalMaterialValuesMap.Remove(this.m_Materials[index]);
        }
      }
      this.m_Materials.Clear();
      this.m_ActiveMaterials.Clear();
      this.EnableRendererFade();
    }
    else
    {
      this.m_Materials = this.m_BeginFadeMaterials.Materials;
      this.m_ActiveMaterials = this.m_BeginFadeMaterials.ActiveMaterials;
      this.m_OriginalMaterialValuesMap = this.m_BeginFadeMaterials.OriginalMaterialValuesMap;
    }
    this.m_Active = true;
  }

  private void EnableRendererFade()
  {
    Renderer[] componentsInChildren = this.m_Character.GetComponentsInChildren<Renderer>(false);
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      if (!((UnityEngine.Object) GameObjectExtensions.GetCachedComponent<IgnoreFadeIdentifier>(componentsInChildren[index].gameObject) != (UnityEngine.Object) null))
      {
        foreach (Material material in componentsInChildren[index].materials)
        {
          if (!this.m_ActiveMaterials.Contains(material) && material.HasProperty(this.m_ColorID))
          {
            this.m_Materials.Add(material);
            this.m_ActiveMaterials.Add(material);
            OriginalMaterialValue originalMaterialValue = GenericObjectPool.Get<OriginalMaterialValue>();
            originalMaterialValue.Initialize(material, this.m_ColorID, material.HasProperty(OriginalMaterialValue.ModeID));
            this.m_OriginalMaterialValuesMap.Add(material, originalMaterialValue);
            material.SetFloat(OriginalMaterialValue.ModeID, 2f);
            material.SetInt(OriginalMaterialValue.SrcBlendID, 5);
            material.SetInt(OriginalMaterialValue.DstBlendID, 10);
            material.EnableKeyword(OriginalMaterialValue.AlphaBlendString);
            material.renderQueue = 3000;
            if (this.m_Active)
            {
              Color color = material.GetColor(this.m_ColorID) with
              {
                a = this.m_Materials[0].GetColor(this.m_ColorID).a
              };
              material.SetColor(this.m_ColorID, color);
            }
          }
        }
      }
    }
  }

  public override void Update()
  {
    if (!this.m_Active)
      return;
    bool flag = false;
    for (int index = 0; index < this.m_Materials.Count; ++index)
    {
      Color color = this.m_Materials[index].GetColor(this.m_ColorID);
      color.a = Mathf.MoveTowards(color.a, this.m_TargetAlpha, this.m_FadeSpeed);
      this.m_Materials[index].SetColor(this.m_ColorID, color);
      if ((double) color.a != (double) this.m_TargetAlpha)
        flag = true;
    }
    this.m_Active = flag;
  }

  public override void Stop()
  {
    if (!this.m_Active)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool, bool>((object) this.m_Character, "OnCharacterIndependentFade", false, false);
    this.m_Active = false;
    if (!this.m_RevertFadeOnStop)
      return;
    FadeMaterials fadeMaterials = this.m_BeginFadeMaterials != null ? this.m_BeginFadeMaterials : this;
    Dictionary<Material, OriginalMaterialValue> materialValuesMap = fadeMaterials.OriginalMaterialValuesMap;
    List<Material> materials = fadeMaterials.Materials;
    for (int index = 0; index < materials.Count; ++index)
    {
      OriginalMaterialValue originalMaterialValue;
      if (materialValuesMap.TryGetValue(materials[index], out originalMaterialValue))
      {
        materials[index].SetColor(this.m_ColorID, originalMaterialValue.Color);
        if (originalMaterialValue.ContainsMode)
        {
          materials[index].SetFloat(OriginalMaterialValue.ModeID, originalMaterialValue.Mode);
          materials[index].SetInt(OriginalMaterialValue.SrcBlendID, originalMaterialValue.SrcBlend);
          materials[index].SetInt(OriginalMaterialValue.DstBlendID, originalMaterialValue.DstBlend);
        }
        if (!originalMaterialValue.AlphaBlend)
          materials[index].DisableKeyword(OriginalMaterialValue.AlphaBlendString);
        materials[index].renderQueue = originalMaterialValue.RenderQueue;
      }
    }
  }

  private void OnChangePerspectives(bool firstPersonPerspective)
  {
    if (firstPersonPerspective || !this.m_Active)
      return;
    this.EnableRendererFade();
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_Character, "OnCharacterChangePerspectives", new Action<bool>(this.OnChangePerspectives));
  }
}
