// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.VariablesState
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using System.Collections.Generic;

#nullable disable
namespace Ink.Runtime;

public class VariablesState : IEnumerable<string>, IEnumerable
{
  public StatePatch patch;
  private bool _batchObservingVariableChanges;
  public static bool dontSaveDefaultValues = true;
  private Dictionary<string, Object> _globalVariables;
  private Dictionary<string, Object> _defaultGlobalVariables;
  private CallStack _callStack;
  private HashSet<string> _changedVariablesForBatchObs;
  private ListDefinitionsOrigin _listDefsOrigin;

  public event VariablesState.VariableChanged variableChangedEvent;

  public bool batchObservingVariableChanges
  {
    get => this._batchObservingVariableChanges;
    set
    {
      this._batchObservingVariableChanges = value;
      if (value)
      {
        this._changedVariablesForBatchObs = new HashSet<string>();
      }
      else
      {
        if (this._changedVariablesForBatchObs != null)
        {
          foreach (string variablesForBatchOb in this._changedVariablesForBatchObs)
          {
            Object globalVariable = this._globalVariables[variablesForBatchOb];
            this.variableChangedEvent(variablesForBatchOb, globalVariable);
          }
        }
        this._changedVariablesForBatchObs = (HashSet<string>) null;
      }
    }
  }

  public CallStack callStack
  {
    get => this._callStack;
    set => this._callStack = value;
  }

  public object this[string variableName]
  {
    get
    {
      Object @object;
      if (this.patch != null && this.patch.TryGetGlobal(variableName, out @object))
        return (@object as Value).valueObject;
      return this._globalVariables.TryGetValue(variableName, out @object) || this._defaultGlobalVariables.TryGetValue(variableName, out @object) ? (@object as Value).valueObject : (object) null;
    }
    set
    {
      if (!this._defaultGlobalVariables.ContainsKey(variableName))
        throw new StoryException($"Cannot assign to a variable ({variableName}) that hasn't been declared in the story");
      Value obj = Value.Create(value);
      if ((Object) obj == (Object) null)
      {
        if (value == null)
          throw new Exception("Cannot pass null to VariableState");
        throw new Exception("Invalid value passed to VariableState: " + value.ToString());
      }
      this.SetGlobal(variableName, (Object) obj);
    }
  }

  IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this.GetEnumerator();

  public IEnumerator<string> GetEnumerator()
  {
    return (IEnumerator<string>) this._globalVariables.Keys.GetEnumerator();
  }

  public VariablesState(CallStack callStack, ListDefinitionsOrigin listDefsOrigin)
  {
    this._globalVariables = new Dictionary<string, Object>();
    this._callStack = callStack;
    this._listDefsOrigin = listDefsOrigin;
  }

  public void ApplyPatch()
  {
    foreach (KeyValuePair<string, Object> global in this.patch.globals)
      this._globalVariables[global.Key] = global.Value;
    if (this._changedVariablesForBatchObs != null)
    {
      foreach (string changedVariable in this.patch.changedVariables)
        this._changedVariablesForBatchObs.Add(changedVariable);
    }
    this.patch = (StatePatch) null;
  }

  public void SetJsonToken(Dictionary<string, object> jToken)
  {
    this._globalVariables.Clear();
    foreach (KeyValuePair<string, Object> defaultGlobalVariable in this._defaultGlobalVariables)
    {
      object token;
      this._globalVariables[defaultGlobalVariable.Key] = !jToken.TryGetValue(defaultGlobalVariable.Key, out token) ? defaultGlobalVariable.Value : Json.JTokenToRuntimeObject(token);
    }
  }

  public void WriteJson(SimpleJson.Writer writer)
  {
    writer.WriteObjectStart();
    foreach (KeyValuePair<string, Object> globalVariable in this._globalVariables)
    {
      string key = globalVariable.Key;
      Object object1 = globalVariable.Value;
      Object object2;
      if (!VariablesState.dontSaveDefaultValues || !this._defaultGlobalVariables.TryGetValue(key, out object2) || !this.RuntimeObjectsEqual(object1, object2))
      {
        writer.WritePropertyStart(key);
        Json.WriteRuntimeObject(writer, object1);
        writer.WritePropertyEnd();
      }
    }
    writer.WriteObjectEnd();
  }

  public bool RuntimeObjectsEqual(Object obj1, Object obj2)
  {
    if (obj1.GetType() != obj2.GetType())
      return false;
    BoolValue boolValue = obj1 as BoolValue;
    if ((Object) boolValue != (Object) null)
      return boolValue.value == ((Value<bool>) obj2).value;
    IntValue intValue = obj1 as IntValue;
    if ((Object) intValue != (Object) null)
      return intValue.value == ((Value<int>) obj2).value;
    FloatValue floatValue = obj1 as FloatValue;
    if ((Object) floatValue != (Object) null)
      return (double) floatValue.value == (double) ((Value<float>) obj2).value;
    Value obj3 = obj1 as Value;
    Value obj4 = obj2 as Value;
    if ((Object) obj3 != (Object) null)
      return obj3.valueObject.Equals(obj4.valueObject);
    throw new Exception("FastRoughDefinitelyEquals: Unsupported runtime object type: " + obj1.GetType()?.ToString());
  }

  public Object GetVariableWithName(string name) => this.GetVariableWithName(name, -1);

  public Object TryGetDefaultVariableValue(string name)
  {
    Object defaultVariableValue = (Object) null;
    this._defaultGlobalVariables.TryGetValue(name, out defaultVariableValue);
    return defaultVariableValue;
  }

  public bool GlobalVariableExistsWithName(string name)
  {
    if (this._globalVariables.ContainsKey(name))
      return true;
    return this._defaultGlobalVariables != null && this._defaultGlobalVariables.ContainsKey(name);
  }

  private Object GetVariableWithName(string name, int contextIndex)
  {
    Object variableWithName = this.GetRawVariableWithName(name, contextIndex);
    VariablePointerValue pointer = variableWithName as VariablePointerValue;
    if ((bool) (Object) pointer)
      variableWithName = this.ValueAtVariablePointer(pointer);
    return variableWithName;
  }

  private Object GetRawVariableWithName(string name, int contextIndex)
  {
    Object variableWithName = (Object) null;
    if (contextIndex == 0 || contextIndex == -1)
    {
      if (this.patch != null && this.patch.TryGetGlobal(name, out variableWithName) || this._globalVariables.TryGetValue(name, out variableWithName) || this._defaultGlobalVariables != null && this._defaultGlobalVariables.TryGetValue(name, out variableWithName))
        return variableWithName;
      ListValue itemListWithName = this._listDefsOrigin.FindSingleItemListWithName(name);
      if ((bool) (Object) itemListWithName)
        return (Object) itemListWithName;
    }
    variableWithName = this._callStack.GetTemporaryVariableWithName(name, contextIndex);
    return variableWithName;
  }

  public Object ValueAtVariablePointer(VariablePointerValue pointer)
  {
    return this.GetVariableWithName(pointer.variableName, pointer.contextIndex);
  }

  public void Assign(VariableAssignment varAss, Object value)
  {
    string variableName = varAss.variableName;
    int contextIndex = -1;
    bool flag = !varAss.isNewDeclaration ? this.GlobalVariableExistsWithName(variableName) : varAss.isGlobal;
    if (varAss.isNewDeclaration)
    {
      VariablePointerValue varPointer = value as VariablePointerValue;
      if ((bool) (Object) varPointer)
        value = (Object) this.ResolveVariablePointer(varPointer);
    }
    else
    {
      VariablePointerValue variableWithName;
      do
      {
        variableWithName = this.GetRawVariableWithName(variableName, contextIndex) as VariablePointerValue;
        if ((bool) (Object) variableWithName)
        {
          variableName = variableWithName.variableName;
          contextIndex = variableWithName.contextIndex;
          flag = contextIndex == 0;
        }
      }
      while ((bool) (Object) variableWithName);
    }
    if (flag)
      this.SetGlobal(variableName, value);
    else
      this._callStack.SetTemporaryVariable(variableName, value, varAss.isNewDeclaration, contextIndex);
  }

  public void SnapshotDefaultGlobals()
  {
    this._defaultGlobalVariables = new Dictionary<string, Object>((IDictionary<string, Object>) this._globalVariables);
  }

  private void RetainListOriginsForAssignment(Object oldValue, Object newValue)
  {
    ListValue listValue1 = oldValue as ListValue;
    ListValue listValue2 = newValue as ListValue;
    if (!(bool) (Object) listValue1 || !(bool) (Object) listValue2 || listValue2.value.Count != 0)
      return;
    listValue2.value.SetInitialOriginNames(listValue1.value.originNames);
  }

  public void SetGlobal(string variableName, Object value)
  {
    Object oldValue = (Object) null;
    if (this.patch == null || !this.patch.TryGetGlobal(variableName, out oldValue))
      this._globalVariables.TryGetValue(variableName, out oldValue);
    ListValue.RetainListOriginsForAssignment(oldValue, value);
    if (this.patch != null)
      this.patch.SetGlobal(variableName, value);
    else
      this._globalVariables[variableName] = value;
    if (this.variableChangedEvent == null || value.Equals((object) oldValue))
      return;
    if (this.batchObservingVariableChanges)
    {
      if (this.patch != null)
      {
        this.patch.AddChangedVariable(variableName);
      }
      else
      {
        if (this._changedVariablesForBatchObs == null)
          return;
        this._changedVariablesForBatchObs.Add(variableName);
      }
    }
    else
      this.variableChangedEvent(variableName, value);
  }

  private VariablePointerValue ResolveVariablePointer(VariablePointerValue varPointer)
  {
    int contextIndex = varPointer.contextIndex;
    if (contextIndex == -1)
      contextIndex = this.GetContextIndexOfVariableNamed(varPointer.variableName);
    VariablePointerValue variableWithName = this.GetRawVariableWithName(varPointer.variableName, contextIndex) as VariablePointerValue;
    return (bool) (Object) variableWithName ? variableWithName : new VariablePointerValue(varPointer.variableName, contextIndex);
  }

  private int GetContextIndexOfVariableNamed(string varName)
  {
    return this.GlobalVariableExistsWithName(varName) ? 0 : this._callStack.currentElementIndex;
  }

  public delegate void VariableChanged(string variableName, Object newValue);
}
