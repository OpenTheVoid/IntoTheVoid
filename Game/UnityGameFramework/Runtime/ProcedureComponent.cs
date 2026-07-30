// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ProcedureComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Fsm;
using GameFramework.Procedure;
using System;
using System.Collections;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Procedure")]
public sealed class ProcedureComponent : GameFrameworkComponent
{
  private IProcedureManager m_ProcedureManager;
  private ProcedureBase m_EntranceProcedure;
  [SerializeField]
  private string[] m_AvailableProcedureTypeNames;
  [SerializeField]
  private string m_EntranceProcedureTypeName;

  public ProcedureBase CurrentProcedure => this.m_ProcedureManager.CurrentProcedure;

  public float CurrentProcedureTime => this.m_ProcedureManager.CurrentProcedureTime;

  protected override void Awake()
  {
    base.Awake();
    this.m_ProcedureManager = GameFrameworkEntry.GetModule<IProcedureManager>();
    if (this.m_ProcedureManager != null)
      return;
    Log.Fatal("Procedure manager is invalid.");
  }

  private IEnumerator Start()
  {
    ProcedureBase[] procedureBaseArray = new ProcedureBase[this.m_AvailableProcedureTypeNames.Length];
    for (int index = 0; index < this.m_AvailableProcedureTypeNames.Length; ++index)
    {
      System.Type type = Utility.Assembly.GetType(this.m_AvailableProcedureTypeNames[index]);
      if (type == (System.Type) null)
      {
        Log.Error<string>("Can not find procedure type '{0}'.", this.m_AvailableProcedureTypeNames[index]);
        yield break;
      }
      procedureBaseArray[index] = (ProcedureBase) Activator.CreateInstance(type);
      if (procedureBaseArray[index] == null)
      {
        Log.Error<string>("Can not create procedure instance '{0}'.", this.m_AvailableProcedureTypeNames[index]);
        yield break;
      }
      if (this.m_EntranceProcedureTypeName == this.m_AvailableProcedureTypeNames[index])
        this.m_EntranceProcedure = procedureBaseArray[index];
    }
    if (this.m_EntranceProcedure == null)
    {
      Log.Error("Entrance procedure is invalid.");
    }
    else
    {
      this.m_ProcedureManager.Initialize(GameFrameworkEntry.GetModule<IFsmManager>(), procedureBaseArray);
      yield return (object) new WaitForEndOfFrame();
      this.m_ProcedureManager.StartProcedure(this.m_EntranceProcedure.GetType());
    }
  }

  public bool HasProcedure<T>() where T : ProcedureBase
  {
    return this.m_ProcedureManager.HasProcedure<T>();
  }

  public bool HasProcedure(System.Type procedureType)
  {
    return this.m_ProcedureManager.HasProcedure(procedureType);
  }

  public ProcedureBase GetProcedure<T>() where T : ProcedureBase
  {
    return this.m_ProcedureManager.GetProcedure<T>();
  }

  public ProcedureBase GetProcedure(System.Type procedureType)
  {
    return this.m_ProcedureManager.GetProcedure(procedureType);
  }
}
