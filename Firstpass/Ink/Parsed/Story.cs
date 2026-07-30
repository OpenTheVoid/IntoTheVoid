// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Story
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace Ink.Parsed;

public class Story(List<Object> toplevelObjects, bool isInclude = false) : FlowBase(topLevelObjects: toplevelObjects, isIncludedStory: isInclude)
{
  public Dictionary<string, Expression> constants;
  public Dictionary<string, ExternalDeclaration> externals;
  public bool countAllVisits;
  private ErrorHandler _errorHandler;
  private bool _hadError;
  private bool _hadWarning;
  private HashSet<Container> _dontFlattenContainers = new HashSet<Container>();
  private Dictionary<string, ListDefinition> _listDefs;

  public override FlowLevel flowLevel => FlowLevel.Story;

  internal bool hadError => this._hadError;

  internal bool hadWarning => this._hadWarning;

  protected override void PreProcessTopLevelObjects(List<Object> topLevelContent)
  {
    List<FlowBase> flowBaseList = new List<FlowBase>();
    int index = 0;
    while (index < topLevelContent.Count)
    {
      Object object1 = topLevelContent[index];
      if (object1 is IncludedFile)
      {
        IncludedFile includedFile = (IncludedFile) object1;
        topLevelContent.RemoveAt(index);
        if ((bool) (Object) includedFile.includedStory)
        {
          List<Object> collection = new List<Object>();
          Story includedStory = includedFile.includedStory;
          if (includedStory.content != null)
          {
            foreach (Object object2 in includedStory.content)
            {
              if (object2 is FlowBase)
                flowBaseList.Add((FlowBase) object2);
              else
                collection.Add(object2);
            }
            collection.Add((Object) new Ink.Parsed.Text("\n"));
            topLevelContent.InsertRange(index, (IEnumerable<Object>) collection);
            index += collection.Count;
          }
        }
      }
      else
        ++index;
    }
    topLevelContent.AddRange((IEnumerable<Object>) flowBaseList.ToArray());
  }

  public Ink.Runtime.Story ExportRuntime(ErrorHandler errorHandler = null)
  {
    this._errorHandler = errorHandler;
    this.constants = new Dictionary<string, Expression>();
    foreach (ConstantDeclaration source in this.FindAll<ConstantDeclaration>())
    {
      Expression expression = (Expression) null;
      if (this.constants.TryGetValue(source.constantName, out expression) && !expression.Equals((object) source.expression))
        this.Error($"CONST '{source.constantName}' has been redefined with a different value. Multiple definitions of the same CONST are valid so long as they contain the same value. Initial definition was on {expression.debugMetadata}.", (Object) source);
      this.constants[source.constantName] = source.expression;
    }
    this._listDefs = new Dictionary<string, ListDefinition>();
    foreach (ListDefinition listDefinition in this.FindAll<ListDefinition>())
      this._listDefs[listDefinition.identifier?.name] = listDefinition;
    this.externals = new Dictionary<string, ExternalDeclaration>();
    this.ResolveWeavePointNaming();
    Container runtimeObject = this.runtimeObject as Container;
    Container container = new Container();
    container.AddContent((Ink.Runtime.Object) ControlCommand.EvalStart());
    List<Ink.Runtime.ListDefinition> lists = new List<Ink.Runtime.ListDefinition>();
    foreach (KeyValuePair<string, VariableAssignment> variableDeclaration in this.variableDeclarations)
    {
      string key = variableDeclaration.Key;
      VariableAssignment variableAssignment = variableDeclaration.Value;
      if (variableAssignment.isGlobalDeclaration)
      {
        if ((Object) variableAssignment.listDefinition != (Object) null)
        {
          this._listDefs[key] = variableAssignment.listDefinition;
          container.AddContent(variableAssignment.listDefinition.runtimeObject);
          lists.Add(variableAssignment.listDefinition.runtimeListDefinition);
        }
        else
          variableAssignment.expression.GenerateIntoContainer(container);
        container.AddContent((Ink.Runtime.Object) new Ink.Runtime.VariableAssignment(key, true)
        {
          isGlobal = true
        });
      }
    }
    container.AddContent((Ink.Runtime.Object) ControlCommand.EvalEnd());
    container.AddContent((Ink.Runtime.Object) ControlCommand.End());
    if (this.variableDeclarations.Count > 0)
    {
      container.name = "global decl";
      runtimeObject.AddToNamedContentOnly((Ink.Runtime.INamedContent) container);
    }
    runtimeObject.AddContent((Ink.Runtime.Object) ControlCommand.Done());
    Ink.Runtime.Story story = new Ink.Runtime.Story(runtimeObject, lists);
    this.runtimeObject = (Ink.Runtime.Object) story;
    if (this._hadError)
      return (Ink.Runtime.Story) null;
    this.FlattenContainersIn(runtimeObject);
    this.ResolveReferences(this);
    if (this._hadError)
      return (Ink.Runtime.Story) null;
    story.ResetState();
    return story;
  }

  public ListDefinition ResolveList(string listName)
  {
    ListDefinition listDefinition;
    return !this._listDefs.TryGetValue(listName, out listDefinition) ? (ListDefinition) null : listDefinition;
  }

  public ListElementDefinition ResolveListItem(string listName, string itemName, Object source = null)
  {
    ListDefinition listDefinition1 = (ListDefinition) null;
    if (listName != null)
      return !this._listDefs.TryGetValue(listName, out listDefinition1) ? (ListElementDefinition) null : listDefinition1.ItemNamed(itemName);
    ListElementDefinition elementDefinition1 = (ListElementDefinition) null;
    ListDefinition listDefinition2 = (ListDefinition) null;
    foreach (KeyValuePair<string, ListDefinition> listDef in this._listDefs)
    {
      ListDefinition listDefinition3 = listDef.Value;
      ListElementDefinition elementDefinition2 = listDefinition3.ItemNamed(itemName);
      if ((bool) (Object) elementDefinition2)
      {
        if ((Object) elementDefinition1 != (Object) null)
        {
          this.Error($"Ambiguous item name '{itemName}' found in multiple sets, including {listDefinition2.identifier?.ToString()} and {listDefinition3.identifier?.ToString()}", source);
        }
        else
        {
          elementDefinition1 = elementDefinition2;
          listDefinition2 = listDefinition3;
        }
      }
    }
    return elementDefinition1;
  }

  private void FlattenContainersIn(Container container)
  {
    HashSet<Container> containerSet = new HashSet<Container>();
    foreach (Ink.Runtime.Object @object in container.content)
    {
      Container container1 = @object as Container;
      if ((bool) (Ink.Runtime.Object) container1)
        containerSet.Add(container1);
    }
    if (container.namedContent != null)
    {
      foreach (KeyValuePair<string, Ink.Runtime.INamedContent> keyValuePair in container.namedContent)
      {
        Container container2 = keyValuePair.Value as Container;
        if ((bool) (Ink.Runtime.Object) container2)
          containerSet.Add(container2);
      }
    }
    foreach (Container container3 in containerSet)
    {
      this.TryFlattenContainer(container3);
      this.FlattenContainersIn(container3);
    }
  }

  private void TryFlattenContainer(Container container)
  {
    if (container.namedContent.Count > 0 || container.hasValidName || this._dontFlattenContainers.Contains(container))
      return;
    Container parent = container.parent as Container;
    if (!(bool) (Ink.Runtime.Object) parent)
      return;
    int index = parent.content.IndexOf((Ink.Runtime.Object) container);
    parent.content.RemoveAt(index);
    DebugMetadata ownDebugMetadata = container.ownDebugMetadata;
    foreach (Ink.Runtime.Object contentObj in container.content)
    {
      contentObj.parent = (Ink.Runtime.Object) null;
      if (ownDebugMetadata != null && contentObj.ownDebugMetadata == null)
        contentObj.debugMetadata = ownDebugMetadata;
      parent.InsertContent(contentObj, index);
      ++index;
    }
  }

  public override void Error(string message, Object source = null, bool isWarning = false)
  {
    ErrorType type = isWarning ? ErrorType.Warning : ErrorType.Error;
    StringBuilder stringBuilder = new StringBuilder();
    if (source is AuthorWarning)
    {
      stringBuilder.Append("TODO: ");
      type = ErrorType.Author;
    }
    else if (isWarning)
      stringBuilder.Append("WARNING: ");
    else
      stringBuilder.Append("ERROR: ");
    if ((bool) source && source.debugMetadata != null && source.debugMetadata.startLineNumber >= 1)
    {
      if (source.debugMetadata.fileName != null)
        stringBuilder.AppendFormat("'{0}' ", (object) source.debugMetadata.fileName);
      stringBuilder.AppendFormat("line {0}: ", (object) source.debugMetadata.startLineNumber);
    }
    stringBuilder.Append(message);
    message = stringBuilder.ToString();
    if (this._errorHandler == null)
      throw new Exception(message);
    this._hadError = type == ErrorType.Error;
    this._hadWarning = type == ErrorType.Warning;
    this._errorHandler(message, type);
  }

  public void ResetError()
  {
    this._hadError = false;
    this._hadWarning = false;
  }

  public bool IsExternal(string namedFuncTarget) => this.externals.ContainsKey(namedFuncTarget);

  public void AddExternal(ExternalDeclaration decl)
  {
    if (this.externals.ContainsKey(decl.name))
      this.Error($"Duplicate EXTERNAL definition of '{decl.name}'", (Object) decl);
    else
      this.externals[decl.name] = decl;
  }

  public void DontFlattenContainer(Container container)
  {
    this._dontFlattenContainers.Add(container);
  }

  private void NameConflictError(
    Object obj,
    string name,
    Object existingObj,
    string typeNameToPrint)
  {
    obj.Error($"{typeNameToPrint} '{name}': name has already been used for a {existingObj.typeName.ToLower()} on {existingObj.debugMetadata?.ToString()}");
  }

  public static bool IsReservedKeyword(string name)
  {
    switch (name)
    {
      case "CONST":
      case "LIST":
      case "VAR":
      case "else":
      case "false":
      case "function":
      case "not":
      case "return":
      case "temp":
      case "true":
        return true;
      default:
        return false;
    }
  }

  public void CheckForNamingCollisions(
    Object obj,
    Identifier identifier,
    Story.SymbolType symbolType,
    string typeNameOverride = null)
  {
    string typeNameToPrint = typeNameOverride ?? obj.typeName;
    if (Story.IsReservedKeyword(identifier?.name))
      obj.Error($"'{this.name}' cannot be used for the name of a {typeNameToPrint.ToLower()} because it's a reserved keyword");
    else if (FunctionCall.IsBuiltIn(identifier?.name))
    {
      obj.Error($"'{this.name}' cannot be used for the name of a {typeNameToPrint.ToLower()} because it's a built in function");
    }
    else
    {
      FlowBase existingObj1 = this.ContentWithNameAtLevel(identifier?.name, new FlowLevel?(FlowLevel.Knot)) as FlowBase;
      if ((bool) (Object) existingObj1 && ((Object) existingObj1 != obj || symbolType == Story.SymbolType.Arg))
      {
        this.NameConflictError(obj, identifier?.name, (Object) existingObj1, typeNameToPrint);
      }
      else
      {
        if (symbolType < Story.SymbolType.List)
          return;
        foreach (KeyValuePair<string, ListDefinition> listDef in this._listDefs)
        {
          string key = listDef.Key;
          ListDefinition existingObj2 = listDef.Value;
          if (identifier?.name == key && obj != (Object) existingObj2 && (Object) existingObj2.variableAssignment != obj)
            this.NameConflictError(obj, identifier?.name, (Object) existingObj2, typeNameToPrint);
          if (!(obj is ListElementDefinition))
          {
            foreach (ListElementDefinition itemDefinition in existingObj2.itemDefinitions)
            {
              if (identifier?.name == itemDefinition.name)
                this.NameConflictError(obj, identifier?.name, (Object) itemDefinition, typeNameToPrint);
            }
          }
        }
        if (symbolType <= Story.SymbolType.Var)
          return;
        VariableAssignment existingObj3 = (VariableAssignment) null;
        if (this.variableDeclarations.TryGetValue(identifier?.name, out existingObj3) && (Object) existingObj3 != obj && existingObj3.isGlobalDeclaration && (Object) existingObj3.listDefinition == (Object) null)
          this.NameConflictError(obj, identifier?.name, (Object) existingObj3, typeNameToPrint);
        if (symbolType < Story.SymbolType.SubFlowAndWeave)
          return;
        Object existingObj4 = new Path(identifier).ResolveFromContext(obj);
        if ((bool) existingObj4 && existingObj4 != obj)
        {
          this.NameConflictError(obj, identifier?.name, existingObj4, typeNameToPrint);
        }
        else
        {
          if (symbolType < Story.SymbolType.Arg || symbolType == Story.SymbolType.Arg)
            return;
          FlowBase flowBase = obj as FlowBase;
          if ((Object) flowBase == (Object) null)
            flowBase = obj.ClosestFlowBase();
          if (!(bool) (Object) flowBase || !flowBase.hasParameters)
            return;
          foreach (FlowBase.Argument obj1 in flowBase.arguments)
          {
            if (obj1.identifier?.name == identifier?.name)
            {
              obj.Error($"{typeNameToPrint} '{this.name}': Name has already been used for a argument to {flowBase.identifier?.ToString()} on {flowBase.debugMetadata?.ToString()}");
              break;
            }
          }
        }
      }
    }
  }

  public enum SymbolType : uint
  {
    Knot,
    List,
    ListItem,
    Var,
    SubFlowAndWeave,
    Arg,
    Temp,
  }
}
