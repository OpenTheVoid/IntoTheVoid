// Decompiled with JetBrains decompiler
// Type: PixelCrushers.AnimatorSaver
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
[RequireComponent(typeof (Animator))]
public class AnimatorSaver : Saver
{
  private AnimatorSaver.Data m_data = new AnimatorSaver.Data();
  private Animator m_animator;

  private Animator animator
  {
    get
    {
      if ((UnityEngine.Object) this.m_animator == (UnityEngine.Object) null)
        this.m_animator = this.GetComponent<Animator>();
      return this.m_animator;
    }
  }

  private void CheckAnimator()
  {
    if ((UnityEngine.Object) this.animator == (UnityEngine.Object) null)
      return;
    if (this.m_data == null)
      this.m_data = new AnimatorSaver.Data();
    if (this.m_data.layers != null && this.m_data.layers.Length == this.animator.layerCount)
      return;
    this.m_data.layers = new AnimatorSaver.LayerData[this.animator.layerCount];
    for (int index = 0; index < this.animator.layerCount; ++index)
      this.m_data.layers[index] = new AnimatorSaver.LayerData();
  }

  public override string RecordData()
  {
    if ((UnityEngine.Object) this.animator == (UnityEngine.Object) null)
      return string.Empty;
    this.CheckAnimator();
    for (int layerIndex = 0; layerIndex < this.animator.layerCount; ++layerIndex)
    {
      AnimatorStateInfo animatorStateInfo = this.animator.GetCurrentAnimatorStateInfo(layerIndex);
      this.m_data.layers[layerIndex].hash = animatorStateInfo.fullPathHash;
      this.m_data.layers[layerIndex].time = animatorStateInfo.normalizedTime;
    }
    int index1 = 0;
    int index2 = 0;
    int index3 = 0;
    for (int index4 = 0; index4 < this.animator.parameterCount; ++index4)
    {
      AnimatorControllerParameter parameter = this.animator.parameters[index4];
      switch (parameter.type)
      {
        case AnimatorControllerParameterType.Float:
          float num = this.animator.GetFloat(parameter.name);
          if (index2 < this.m_data.floats.Count)
            this.m_data.floats[index2] = num;
          else
            this.m_data.floats.Add(num);
          ++index2;
          break;
        case AnimatorControllerParameterType.Int:
          int integer = this.animator.GetInteger(parameter.name);
          if (index3 < this.m_data.ints.Count)
            this.m_data.ints[index3] = integer;
          else
            this.m_data.ints.Add(integer);
          ++index3;
          break;
        case AnimatorControllerParameterType.Bool:
          bool flag = this.animator.GetBool(parameter.name);
          if (index1 < this.m_data.bools.Count)
            this.m_data.bools[index1] = flag;
          else
            this.m_data.bools.Add(flag);
          ++index1;
          break;
      }
    }
    return SaveSystem.Serialize((object) this.m_data);
  }

  public override void ApplyData(string s)
  {
    if (string.IsNullOrEmpty(s) || (UnityEngine.Object) this.animator == (UnityEngine.Object) null)
      return;
    SaveSystem.Deserialize<AnimatorSaver.Data>(s, this.m_data);
    if (this.m_data == null)
    {
      this.m_data = new AnimatorSaver.Data();
    }
    else
    {
      if (this.m_data.layers == null)
        return;
      for (int layer = 0; layer < this.animator.layerCount; ++layer)
      {
        if (layer < this.m_data.layers.Length)
          this.animator.Play(this.m_data.layers[layer].hash, layer, this.m_data.layers[layer].time);
      }
      int num1 = 0;
      int num2 = 0;
      int num3 = 0;
      for (int index = 0; index < this.animator.parameterCount; ++index)
      {
        AnimatorControllerParameter parameter = this.animator.parameters[index];
        switch (parameter.type)
        {
          case AnimatorControllerParameterType.Float:
            if (num2 < this.m_data.floats.Count)
            {
              this.animator.SetFloat(parameter.name, this.m_data.floats[num2++]);
              break;
            }
            break;
          case AnimatorControllerParameterType.Int:
            if (num3 < this.m_data.ints.Count)
            {
              this.animator.SetInteger(parameter.name, this.m_data.ints[num3++]);
              break;
            }
            break;
          case AnimatorControllerParameterType.Bool:
            if (num1 < this.m_data.bools.Count)
            {
              this.animator.SetBool(parameter.name, this.m_data.bools[num1++]);
              break;
            }
            break;
        }
      }
    }
  }

  [Serializable]
  public class LayerData
  {
    public int hash;
    public float time;
  }

  [Serializable]
  public class Data
  {
    public AnimatorSaver.LayerData[] layers;
    public List<bool> bools = new List<bool>();
    public List<float> floats = new List<float>();
    public List<int> ints = new List<int>();
  }
}
