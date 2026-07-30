// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.LODI_MonoBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace FIMSpace.FOptimizing;

[Serializable]
public sealed class LODI_MonoBehaviour : ILODInstance
{
  internal int index = -1;
  internal string LODName = "";
  [HideInInspector]
  public bool SetDisabled;
  [SerializeField]
  [HideInInspector]
  private int ver;
  [HideInInspector]
  [SerializeField]
  private bool _Locked;
  [SerializeField]
  [HideInInspector]
  private MonoBehaviour cmp;
  public bool BaseLOD;
  public UnityEvent Event;
  public List<LODI_MonoBehaviour.ParameterHelper> Parameters;
  public List<LODI_MonoBehaviour.ParameterHelper> NotSupported;
  internal bool DrawNotSupported;
  public static readonly int intId = "int".GetHashCode();
  public static readonly int floatId = "float".GetHashCode();
  public static readonly int boolId = "bool".GetHashCode();
  public static readonly int colorId = "Color".GetHashCode();

  public int Index
  {
    get => this.index;
    set => this.index = value;
  }

  public string Name
  {
    get => this.LODName;
    set => this.LODName = value;
  }

  public bool CustomEditor => true;

  public bool Disable
  {
    get => this.SetDisabled;
    set => this.SetDisabled = value;
  }

  public bool DrawDisableOption => true;

  public bool SupportingTransitions => true;

  public bool DrawLowererSlider => false;

  public float QualityLowerer
  {
    get => 1f;
    set
    {
      NotImplementedException implementedException = new NotImplementedException();
    }
  }

  public string HeaderText => "MonoBehaviour LOD Settings";

  public float ToCullDelay => 0.0f;

  public bool SupportVersions => true;

  public int DrawingVersion
  {
    get => this.ver;
    set => this.ver = value;
  }

  public bool LockSettings
  {
    get => this._Locked;
    set => this._Locked = value;
  }

  public Texture Icon => (Texture) null;

  public Component TargetComponent => (Component) this.cmp;

  public void SetSameValuesAsComponent(Component component)
  {
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      Debug.LogError((object) "[OPTIMIZERS] Given component is null instead of MonoBehaviour!");
    MonoBehaviour monoBehaviour = component as MonoBehaviour;
    this.cmp = monoBehaviour;
    if (this.DrawingVersion != 0)
      return;
    int num = (UnityEngine.Object) monoBehaviour != (UnityEngine.Object) null ? 1 : 0;
  }

  public void ApplySettingsToTheComponent(
    Component component,
    ILODInstance initialSettingsReference)
  {
    if (this.DrawingVersion == 0)
    {
      if (!(initialSettingsReference is LODI_MonoBehaviour))
      {
        Debug.Log((object) "[OPTIMIZERS] Target LOD is not MonoBehaviour LOD or is null");
        return;
      }
      if (this.Parameters != null)
      {
        for (int index = 0; index < this.Parameters.Count; ++index)
        {
          if (this.Parameters[index].Change || this.BaseLOD)
          {
            FieldInfo field = component.GetType().GetField(this.Parameters[index].ParamName);
            if (field != (FieldInfo) null)
            {
              if (this.Parameters[index].TypeID == LODI_MonoBehaviour.intId)
                field.SetValue((object) component, (object) this.Parameters[index].Int);
              else if (this.Parameters[index].TypeID == LODI_MonoBehaviour.floatId)
                field.SetValue((object) component, (object) this.Parameters[index].Float);
              else if (this.Parameters[index].TypeID == LODI_MonoBehaviour.boolId)
                field.SetValue((object) component, (object) this.Parameters[index].Bool);
              else if (this.Parameters[index].TypeID == LODI_MonoBehaviour.colorId)
                field.SetValue((object) component, (object) this.Parameters[index].Color);
            }
          }
        }
      }
    }
    if (this.Event != null)
      this.Event.Invoke();
    FLOD.ApplyEnableDisableState((ILODInstance) this, component);
  }

  public void AssignAutoSettingsAsForLODLevel(int lodIndex, int lodCount, Component component)
  {
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      Debug.Log((object) "<color=red>[OPTIMIZERS]</color> Given component for reference values is null or is not MonoBehaviour Component!");
    this.SetSameValuesAsComponent(component);
    this.Name = "LOD" + (lodIndex + 2).ToString();
  }

  public void AssignSettingsAsForCulled(Component component)
  {
    FLOD.AssignDefaultCulledParams((ILODInstance) this);
    this.SetSameValuesAsComponent(component);
  }

  public void AssignSettingsAsForNearest(Component component)
  {
    FLOD.AssignDefaultNearestParams((ILODInstance) this);
    this.SetSameValuesAsComponent(component);
    if (this.Parameters == null)
      return;
    for (int index = 0; index < this.Parameters.Count; ++index)
      this.Parameters[index].Change = true;
  }

  public void AssignSettingsAsForHidden(Component component)
  {
    FLOD.AssignDefaultHiddenParams((ILODInstance) this);
  }

  public ILODInstance GetCopy()
  {
    LODI_MonoBehaviour copy = this.MemberwiseClone() as LODI_MonoBehaviour;
    copy.Parameters = new List<LODI_MonoBehaviour.ParameterHelper>();
    if (this.Parameters != null)
    {
      for (int index = 0; index < this.Parameters.Count; ++index)
      {
        LODI_MonoBehaviour.ParameterHelper parameterHelper = new LODI_MonoBehaviour.ParameterHelper(this.Parameters[index].ParamName, this.Parameters[index].ParamType);
        parameterHelper.SetValue(this.Parameters[index].TypeID, this.Parameters[index].GetValue(this.Parameters[index].TypeID));
        parameterHelper.Change = this.Parameters[index].Change;
        copy.Parameters.Add(parameterHelper);
      }
    }
    return (ILODInstance) copy;
  }

  public void InterpolateBetween(ILODInstance lodA, ILODInstance lodB, float transitionToB)
  {
    FLOD.DoBaseInterpolation((ILODInstance) this, lodA, lodB, transitionToB);
    if (this.DrawingVersion == 1)
      return;
    LODI_MonoBehaviour lodiMonoBehaviour1 = lodA as LODI_MonoBehaviour;
    LODI_MonoBehaviour lodiMonoBehaviour2 = lodB as LODI_MonoBehaviour;
    this.BaseLOD = lodiMonoBehaviour2.BaseLOD;
    if (this.Parameters == null)
      return;
    for (int index = 0; index < this.Parameters.Count; ++index)
    {
      if (lodiMonoBehaviour2.Parameters[index].Change)
        this.Parameters[index].Change = true;
      if (!lodiMonoBehaviour1.BaseLOD && !lodiMonoBehaviour1.Parameters[index].Change)
        this.Parameters[index].SetValue(this.Parameters[index].TypeID, lodiMonoBehaviour2.Parameters[index].GetValue(this.Parameters[index].TypeID));
      else if (this.Parameters[index].TypeID == LODI_MonoBehaviour.intId)
        this.Parameters[index].Int = (int) Mathf.Lerp((float) lodiMonoBehaviour1.Parameters[index].Int, (float) lodiMonoBehaviour2.Parameters[index].Int, transitionToB);
      else if (this.Parameters[index].TypeID == LODI_MonoBehaviour.floatId)
        this.Parameters[index].Float = Mathf.Lerp(lodiMonoBehaviour1.Parameters[index].Float, lodiMonoBehaviour2.Parameters[index].Float, transitionToB);
      else if (this.Parameters[index].TypeID == LODI_MonoBehaviour.boolId)
        this.Parameters[index].Bool = (double) transitionToB <= 0.5 ? lodiMonoBehaviour1.Parameters[index].Bool : lodiMonoBehaviour2.Parameters[index].Bool;
      else if (this.Parameters[index].TypeID == LODI_MonoBehaviour.colorId)
        this.Parameters[index].Color = Color.Lerp(lodiMonoBehaviour1.Parameters[index].Color, lodiMonoBehaviour2.Parameters[index].Color, transitionToB);
    }
  }

  public void AssignToggler(ILODInstance reference)
  {
  }

  public void Simplify()
  {
    if (this.Parameters == null)
      this.Parameters = new List<LODI_MonoBehaviour.ParameterHelper>();
    else
      this.Parameters.Clear();
    if (this.NotSupported == null)
      this.NotSupported = new List<LODI_MonoBehaviour.ParameterHelper>();
    else
      this.NotSupported.Clear();
    this.DrawingVersion = 1;
  }

  [Serializable]
  public class ParameterHelper
  {
    public bool Change;
    public int ParamID;
    public int TypeID;
    public string ParamName;
    public string ParamType;
    public bool Supported = true;
    public int Int;
    public float Float;
    public Vector2 Vec2;
    public Vector3 Vec3;
    public Color Color;
    public bool Bool;

    public ParameterHelper(string name, string type)
    {
      this.ParamID = name.GetHashCode();
      this.ParamName = name;
      this.TypeID = type.GetHashCode();
      this.ParamType = type;
      this.Supported = true;
    }

    public void SetValue(int valueId, object value)
    {
      if (valueId == LODI_MonoBehaviour.intId)
        this.Int = (int) value;
      else if (valueId == LODI_MonoBehaviour.floatId)
        this.Float = (float) value;
      else if (valueId == LODI_MonoBehaviour.boolId)
      {
        this.Bool = (bool) value;
      }
      else
      {
        if (valueId != LODI_MonoBehaviour.colorId)
          return;
        this.Color = (Color) value;
      }
    }

    public object GetValue(int valueId)
    {
      if (valueId == LODI_MonoBehaviour.intId)
        return (object) this.Int;
      if (valueId == LODI_MonoBehaviour.floatId)
        return (object) this.Float;
      if (valueId == LODI_MonoBehaviour.boolId)
        return (object) this.Bool;
      return valueId == LODI_MonoBehaviour.colorId ? (object) this.Color : (object) null;
    }

    public void DrawParameter()
    {
    }
  }
}
