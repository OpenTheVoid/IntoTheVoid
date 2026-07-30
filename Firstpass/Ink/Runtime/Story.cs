// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.Story
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

#nullable disable
namespace Ink.Runtime;

public class Story : Object
{
  public const int inkVersionCurrent = 20;
  private const int inkVersionMinimumCompatible = 18;
  private List<Container> _prevContainers = new List<Container>();
  private Container _mainContentContainer;
  private ListDefinitionsOrigin _listDefinitions;
  private Dictionary<string, Story.ExternalFunctionDef> _externals;
  private Dictionary<string, Story.VariableObserver> _variableObservers;
  private bool _hasValidatedExternals;
  private Container _temporaryEvaluationContainer;
  private StoryState _state;
  private bool _asyncContinueActive;
  private StoryState _stateSnapshotAtLastNewline;
  private bool _sawLookaheadUnsafeFunctionAfterNewline;
  private int _recursiveContinueCount;
  private bool _asyncSaving;
  private Profiler _profiler;

  public List<Choice> currentChoices
  {
    get
    {
      List<Choice> currentChoices = new List<Choice>();
      foreach (Choice currentChoice in this._state.currentChoices)
      {
        if (!currentChoice.isInvisibleDefault)
        {
          currentChoice.index = currentChoices.Count;
          currentChoices.Add(currentChoice);
        }
      }
      return currentChoices;
    }
  }

  public string currentText
  {
    get
    {
      this.IfAsyncWeCant("call currentText since it's a work in progress");
      string currentText = this.state.currentText;
      if (currentText.Contains("\n"))
        currentText = currentText.Replace("\n", "");
      return currentText;
    }
  }

  public List<string> currentTags
  {
    get
    {
      this.IfAsyncWeCant("call currentTags since it's a work in progress");
      return this.state.currentTags;
    }
  }

  public List<string> currentErrors => this.state.currentErrors;

  public List<string> currentWarnings => this.state.currentWarnings;

  public string currentFlowName => this.state.currentFlowName;

  public bool hasError => this.state.hasError;

  public bool hasWarning => this.state.hasWarning;

  public VariablesState variablesState => this.state.variablesState;

  public ListDefinitionsOrigin listDefinitions => this._listDefinitions;

  public StoryState state => this._state;

  public event ErrorHandler onError;

  public event Action onDidContinue;

  public event Action<Choice> onMakeChoice;

  public event Action<string, object[]> onEvaluateFunction;

  public event Action<string, object[], string, object> onCompleteEvaluateFunction;

  public event Action<string, object[]> onChoosePathString;

  public Profiler StartProfiling()
  {
    this.IfAsyncWeCant("start profiling");
    this._profiler = new Profiler();
    return this._profiler;
  }

  public void EndProfiling() => this._profiler = (Profiler) null;

  public Story(Container contentContainer, List<ListDefinition> lists = null)
  {
    this._mainContentContainer = contentContainer;
    if (lists != null)
      this._listDefinitions = new ListDefinitionsOrigin(lists);
    this._externals = new Dictionary<string, Story.ExternalFunctionDef>();
  }

  public Story(string jsonString)
    : this((Container) null)
  {
    Dictionary<string, object> dictionary = SimpleJson.TextToDictionary(jsonString);
    int num = (int) (dictionary["inkVersion"] ?? throw new Exception("ink version number not found. Are you sure it's a valid .ink.json file?"));
    if (num > 20)
      throw new Exception("Version of ink used to build story was newer than the current version of the engine");
    if (num < 18)
      throw new Exception("Version of ink used to build story is too old to be loaded by this version of the engine");
    object token = dictionary["root"];
    if (token == null)
      throw new Exception("Root node for ink not found. Are you sure it's a valid .ink.json file?");
    object obj;
    if (dictionary.TryGetValue("listDefs", out obj))
      this._listDefinitions = Json.JTokenToListDefinitions(obj);
    this._mainContentContainer = Json.JTokenToRuntimeObject(token) as Container;
    this.ResetState();
  }

  public string ToJson()
  {
    SimpleJson.Writer writer = new SimpleJson.Writer();
    this.ToJson(writer);
    return writer.ToString();
  }

  public void ToJson(Stream stream) => this.ToJson(new SimpleJson.Writer(stream));

  private void ToJson(SimpleJson.Writer writer)
  {
    writer.WriteObjectStart();
    writer.WriteProperty("inkVersion", 20);
    writer.WriteProperty("root", (Action<SimpleJson.Writer>) (w => Json.WriteRuntimeContainer(w, this._mainContentContainer)));
    if (this._listDefinitions != null)
    {
      writer.WritePropertyStart("listDefs");
      writer.WriteObjectStart();
      foreach (ListDefinition list in this._listDefinitions.lists)
      {
        writer.WritePropertyStart(list.name);
        writer.WriteObjectStart();
        foreach (KeyValuePair<InkListItem, int> keyValuePair in list.items)
        {
          InkListItem key = keyValuePair.Key;
          int content = keyValuePair.Value;
          writer.WriteProperty(key.itemName, content);
        }
        writer.WriteObjectEnd();
        writer.WritePropertyEnd();
      }
      writer.WriteObjectEnd();
      writer.WritePropertyEnd();
    }
    writer.WriteObjectEnd();
  }

  public void ResetState()
  {
    this.IfAsyncWeCant(nameof (ResetState));
    this._state = new StoryState(this);
    this._state.variablesState.variableChangedEvent += new VariablesState.VariableChanged(this.VariableStateDidChangeEvent);
    this.ResetGlobals();
  }

  private void ResetErrors() => this._state.ResetErrors();

  public void ResetCallstack()
  {
    this.IfAsyncWeCant(nameof (ResetCallstack));
    this._state.ForceEnd();
  }

  private void ResetGlobals()
  {
    if (this._mainContentContainer.namedContent.ContainsKey("global decl"))
    {
      Pointer currentPointer = this.state.currentPointer;
      this.ChoosePath(new Path("global decl"), false);
      this.ContinueInternal();
      this.state.currentPointer = currentPointer;
    }
    this.state.variablesState.SnapshotDefaultGlobals();
  }

  public void SwitchFlow(string flowName)
  {
    this.IfAsyncWeCant("switch flow");
    if (this._asyncSaving)
      throw new Exception("Story is already in background saving mode, can't switch flow to " + flowName);
    this.state.SwitchFlow_Internal(flowName);
  }

  public void RemoveFlow(string flowName) => this.state.RemoveFlow_Internal(flowName);

  public void SwitchToDefaultFlow() => this.state.SwitchToDefaultFlow_Internal();

  public string Continue()
  {
    this.ContinueAsync(0.0f);
    return this.currentText;
  }

  public bool canContinue => this.state.canContinue;

  public bool asyncContinueComplete => !this._asyncContinueActive;

  public void ContinueAsync(float millisecsLimitAsync)
  {
    if (!this._hasValidatedExternals)
      this.ValidateExternalBindings();
    this.ContinueInternal(millisecsLimitAsync);
  }

  private void ContinueInternal(float millisecsLimitAsync = 0.0f)
  {
    if (this._profiler != null)
      this._profiler.PreContinue();
    bool flag1 = (double) millisecsLimitAsync > 0.0;
    ++this._recursiveContinueCount;
    if (!this._asyncContinueActive)
    {
      this._asyncContinueActive = flag1;
      if (!this.canContinue)
        throw new Exception("Can't continue - should check canContinue before calling Continue");
      this._state.didSafeExit = false;
      this._state.ResetOutput();
      if (this._recursiveContinueCount == 1)
        this._state.variablesState.batchObservingVariableChanges = true;
    }
    Stopwatch stopwatch = new Stopwatch();
    stopwatch.Start();
    bool flag2 = false;
    this._sawLookaheadUnsafeFunctionAfterNewline = false;
    do
    {
      try
      {
        flag2 = this.ContinueSingleStep();
      }
      catch (StoryException ex)
      {
        this.AddError(ex.Message, useEndLineNumber: ex.useEndLineNumber);
        break;
      }
    }
    while (!flag2 && (!this._asyncContinueActive || (double) stopwatch.ElapsedMilliseconds <= (double) millisecsLimitAsync) && this.canContinue);
    stopwatch.Stop();
    if (flag2 || !this.canContinue)
    {
      if (this._stateSnapshotAtLastNewline != null)
        this.RestoreStateSnapshot();
      if (!this.canContinue)
      {
        if (this.state.callStack.canPopThread)
          this.AddError("Thread available to pop, threads should always be flat by the end of evaluation?");
        if (this.state.generatedChoices.Count == 0 && !this.state.didSafeExit && (Object) this._temporaryEvaluationContainer == (Object) null)
        {
          if (this.state.callStack.CanPop(new PushPopType?(PushPopType.Tunnel)))
            this.AddError("unexpectedly reached end of content. Do you need a '->->' to return from a tunnel?");
          else if (this.state.callStack.CanPop(new PushPopType?(PushPopType.Function)))
            this.AddError("unexpectedly reached end of content. Do you need a '~ return'?");
          else if (!this.state.callStack.canPop)
            this.AddError("ran out of content. Do you need a '-> DONE' or '-> END'?");
          else
            this.AddError("unexpectedly reached end of content for unknown reason. Please debug compiler!");
        }
      }
      this.state.didSafeExit = false;
      this._sawLookaheadUnsafeFunctionAfterNewline = false;
      if (this._recursiveContinueCount == 1)
        this._state.variablesState.batchObservingVariableChanges = false;
      this._asyncContinueActive = false;
      if (this.onDidContinue != null)
        this.onDidContinue();
    }
    --this._recursiveContinueCount;
    if (this._profiler != null)
      this._profiler.PostContinue();
    if (!this.state.hasError && !this.state.hasWarning)
      return;
    if (this.onError != null)
    {
      if (this.state.hasError)
      {
        foreach (string currentError in this.state.currentErrors)
          this.onError(currentError, ErrorType.Error);
      }
      if (this.state.hasWarning)
      {
        foreach (string currentWarning in this.state.currentWarnings)
          this.onError(currentWarning, ErrorType.Warning);
      }
      this.ResetErrors();
    }
    else
    {
      StringBuilder stringBuilder = new StringBuilder();
      stringBuilder.Append("Ink had ");
      if (this.state.hasError)
      {
        stringBuilder.Append(this.state.currentErrors.Count);
        stringBuilder.Append(this.state.currentErrors.Count == 1 ? " error" : " errors");
        if (this.state.hasWarning)
          stringBuilder.Append(" and ");
      }
      if (this.state.hasWarning)
      {
        stringBuilder.Append(this.state.currentWarnings.Count);
        stringBuilder.Append(this.state.currentWarnings.Count == 1 ? " warning" : " warnings");
      }
      stringBuilder.Append(". It is strongly suggested that you assign an error handler to story.onError. The first issue was: ");
      stringBuilder.Append(this.state.hasError ? this.state.currentErrors[0] : this.state.currentWarnings[0]);
      throw new StoryException(stringBuilder.ToString());
    }
  }

  private bool ContinueSingleStep()
  {
    if (this._profiler != null)
      this._profiler.PreStep();
    this.Step();
    if (this._profiler != null)
      this._profiler.PostStep();
    if (!this.canContinue && !this.state.callStack.elementIsEvaluateFromGame)
      this.TryFollowDefaultInvisibleChoice();
    if (this._profiler != null)
      this._profiler.PreSnapshot();
    if (!this.state.inStringEvaluation)
    {
      if (this._stateSnapshotAtLastNewline != null)
      {
        Story.OutputStateChange outputStateChange = this.CalculateNewlineOutputStateChange(this._stateSnapshotAtLastNewline.currentText, this.state.currentText, this._stateSnapshotAtLastNewline.currentTags.Count, this.state.currentTags.Count);
        if (outputStateChange == Story.OutputStateChange.ExtendedBeyondNewline || this._sawLookaheadUnsafeFunctionAfterNewline)
        {
          this.RestoreStateSnapshot();
          return true;
        }
        if (outputStateChange == Story.OutputStateChange.NewlineRemoved)
          this.DiscardSnapshot();
      }
      if (this.state.outputStreamEndsInNewline)
      {
        if (this.canContinue)
        {
          if (this._stateSnapshotAtLastNewline == null)
            this.StateSnapshot();
        }
        else
          this.DiscardSnapshot();
      }
    }
    if (this._profiler != null)
      this._profiler.PostSnapshot();
    return false;
  }

  private Story.OutputStateChange CalculateNewlineOutputStateChange(
    string prevText,
    string currText,
    int prevTagCount,
    int currTagCount)
  {
    bool flag = currText.Length >= prevText.Length && currText[prevText.Length - 1] == '\n';
    if (((prevTagCount != currTagCount ? 0 : (prevText.Length == currText.Length ? 1 : 0)) & (flag ? 1 : 0)) != 0)
      return Story.OutputStateChange.NoChange;
    if (!flag)
      return Story.OutputStateChange.NewlineRemoved;
    if (currTagCount > prevTagCount)
      return Story.OutputStateChange.ExtendedBeyondNewline;
    for (int length = prevText.Length; length < currText.Length; ++length)
    {
      switch (currText[length])
      {
        case '\t':
        case ' ':
          continue;
        default:
          return Story.OutputStateChange.ExtendedBeyondNewline;
      }
    }
    return Story.OutputStateChange.NoChange;
  }

  public string ContinueMaximally()
  {
    this.IfAsyncWeCant(nameof (ContinueMaximally));
    StringBuilder stringBuilder = new StringBuilder();
    while (this.canContinue)
      stringBuilder.Append(this.Continue());
    return stringBuilder.ToString();
  }

  public SearchResult ContentAtPath(Path path) => this.mainContentContainer.ContentAtPath(path);

  public Container KnotContainerWithName(string name)
  {
    INamedContent namedContent;
    return this.mainContentContainer.namedContent.TryGetValue(name, out namedContent) ? namedContent as Container : (Container) null;
  }

  public Pointer PointerAtPath(Path path)
  {
    if (path.length == 0)
      return Pointer.Null;
    Pointer pointer = new Pointer();
    int partialPathLength = path.length;
    SearchResult searchResult;
    if (path.lastComponent.isIndex)
    {
      partialPathLength = path.length - 1;
      searchResult = this.mainContentContainer.ContentAtPath(path, partialPathLength: partialPathLength);
      pointer.container = searchResult.container;
      pointer.index = path.lastComponent.index;
    }
    else
    {
      searchResult = this.mainContentContainer.ContentAtPath(path);
      pointer.container = searchResult.container;
      pointer.index = -1;
    }
    if (searchResult.obj == (Object) null || searchResult.obj == (Object) this.mainContentContainer && partialPathLength > 0)
      this.Error($"Failed to find content at path '{path?.ToString()}', and no approximation of it was possible.");
    else if (searchResult.approximate)
      this.Warning($"Failed to find content at path '{path?.ToString()}', so it was approximated to: '{searchResult.obj.path?.ToString()}'.");
    return pointer;
  }

  private void StateSnapshot()
  {
    this._stateSnapshotAtLastNewline = this._state;
    this._state = this._state.CopyAndStartPatching();
  }

  private void RestoreStateSnapshot()
  {
    this._stateSnapshotAtLastNewline.RestoreAfterPatch();
    this._state = this._stateSnapshotAtLastNewline;
    this._stateSnapshotAtLastNewline = (StoryState) null;
    if (this._asyncSaving)
      return;
    this._state.ApplyAnyPatch();
  }

  private void DiscardSnapshot()
  {
    if (!this._asyncSaving)
      this._state.ApplyAnyPatch();
    this._stateSnapshotAtLastNewline = (StoryState) null;
  }

  public StoryState CopyStateForBackgroundThreadSave()
  {
    this.IfAsyncWeCant("start saving on a background thread");
    if (this._asyncSaving)
      throw new Exception("Story is already in background saving mode, can't call CopyStateForBackgroundThreadSave again!");
    StoryState state = this._state;
    this._state = this._state.CopyAndStartPatching();
    this._asyncSaving = true;
    return state;
  }

  public void BackgroundSaveComplete()
  {
    if (this._stateSnapshotAtLastNewline == null)
      this._state.ApplyAnyPatch();
    this._asyncSaving = false;
  }

  private void Step()
  {
    bool flag1 = true;
    Pointer pointer = this.state.currentPointer;
    if (pointer.isNull)
      return;
    for (Container container = pointer.Resolve() as Container; (bool) (Object) container; container = pointer.Resolve() as Container)
    {
      this.VisitContainer(container, true);
      if (container.content.Count != 0)
        pointer = Pointer.StartOf(container);
      else
        break;
    }
    this.state.currentPointer = pointer;
    if (this._profiler != null)
      this._profiler.Step(this.state.callStack);
    Object contentObj = pointer.Resolve();
    bool flag2 = this.PerformLogicAndFlowControl(contentObj);
    if (this.state.currentPointer.isNull)
      return;
    if (flag2)
      flag1 = false;
    ChoicePoint choicePoint = contentObj as ChoicePoint;
    if ((bool) (Object) choicePoint)
    {
      Choice choice = this.ProcessChoice(choicePoint);
      if ((bool) (Object) choice)
        this.state.generatedChoices.Add(choice);
      contentObj = (Object) null;
      flag1 = false;
    }
    if (contentObj is Container)
      flag1 = false;
    if (flag1)
    {
      VariablePointerValue variablePointerValue = contentObj as VariablePointerValue;
      if ((bool) (Object) variablePointerValue && variablePointerValue.contextIndex == -1)
      {
        int contextIndex = this.state.callStack.ContextForVariableNamed(variablePointerValue.variableName);
        contentObj = (Object) new VariablePointerValue(variablePointerValue.variableName, contextIndex);
      }
      if (this.state.inExpressionEvaluation)
        this.state.PushEvaluationStack(contentObj);
      else
        this.state.PushToOutputStream(contentObj);
    }
    this.NextContent();
    ControlCommand controlCommand = contentObj as ControlCommand;
    if (!(bool) (Object) controlCommand || controlCommand.commandType != ControlCommand.CommandType.StartThread)
      return;
    this.state.callStack.PushThread();
  }

  private void VisitContainer(Container container, bool atStart)
  {
    if (!(!container.countingAtStartOnly | atStart))
      return;
    if (container.visitsShouldBeCounted)
      this.state.IncrementVisitCountForContainer(container);
    if (!container.turnIndexShouldBeCounted)
      return;
    this.state.RecordTurnIndexVisitToContainer(container);
  }

  private void VisitChangedContainersDueToDivert()
  {
    Pointer previousPointer = this.state.previousPointer;
    Pointer currentPointer = this.state.currentPointer;
    if (currentPointer.isNull || currentPointer.index == -1)
      return;
    this._prevContainers.Clear();
    if (!previousPointer.isNull)
    {
      if (!(previousPointer.Resolve() is Container container1))
        container1 = previousPointer.container;
      for (Container container2 = container1; (bool) (Object) container2; container2 = container2.parent as Container)
        this._prevContainers.Add(container2);
    }
    Object @object = currentPointer.Resolve();
    if (@object == (Object) null)
      return;
    Container parent = @object.parent as Container;
    bool flag = true;
    for (; (bool) (Object) parent && (!this._prevContainers.Contains(parent) || parent.countingAtStartOnly); parent = parent.parent as Container)
    {
      bool atStart = ((parent.content.Count <= 0 ? 0 : (@object == parent.content[0] ? 1 : 0)) & (flag ? 1 : 0)) != 0;
      if (!atStart)
        flag = false;
      this.VisitContainer(parent, atStart);
      @object = (Object) parent;
    }
  }

  private Choice ProcessChoice(ChoicePoint choicePoint)
  {
    bool flag = true;
    if (choicePoint.hasCondition && !this.IsTruthy(this.state.PopEvaluationStack()))
      flag = false;
    string str1 = "";
    string str2 = "";
    if (choicePoint.hasChoiceOnlyContent)
      str2 = (this.state.PopEvaluationStack() as StringValue).value;
    if (choicePoint.hasStartContent)
      str1 = (this.state.PopEvaluationStack() as StringValue).value;
    if (choicePoint.onceOnly && this.state.VisitCountForContainer(choicePoint.choiceTarget) > 0)
      flag = false;
    if (!flag)
      return (Choice) null;
    return new Choice()
    {
      targetPath = choicePoint.pathOnChoice,
      sourcePath = choicePoint.path.ToString(),
      isInvisibleDefault = choicePoint.isInvisibleDefault,
      threadAtGeneration = this.state.callStack.ForkThread(),
      text = (str1 + str2).Trim(' ', '\t')
    };
  }

  private bool IsTruthy(Object obj)
  {
    bool flag = false;
    if (!(obj is Value))
      return flag;
    Value obj1 = (Value) obj;
    if (!(obj1 is DivertTargetValue))
      return obj1.isTruthy;
    this.Error($"Shouldn't use a divert target (to {((DivertTargetValue) obj1).targetPath?.ToString()}) as a conditional value. Did you intend a function call 'likeThis()' or a read count check 'likeThis'? (no arrows)");
    return false;
  }

  private bool PerformLogicAndFlowControl(Object contentObj)
  {
    if (contentObj == (Object) null)
      return false;
    switch (contentObj)
    {
      case Divert _:
        Divert divert = (Divert) contentObj;
        if (divert.isConditional && !this.IsTruthy(this.state.PopEvaluationStack()))
          return true;
        if (divert.hasVariableTarget)
        {
          string variableDivertName = divert.variableDivertName;
          Object variableWithName = this.state.variablesState.GetVariableWithName(variableDivertName);
          if (variableWithName == (Object) null)
            this.Error($"Tried to divert using a target from a variable that could not be found ({variableDivertName})");
          else if (!(variableWithName is DivertTargetValue))
          {
            IntValue intValue = variableWithName as IntValue;
            string str = $"Tried to divert to a target from a variable, but the variable ({variableDivertName}) didn't contain a divert target, it ";
            this.Error(!(bool) (Object) intValue || intValue.value != 0 ? $"{str}contained '{variableWithName?.ToString()}'." : str + "was empty/null (the value 0).");
          }
          this.state.divertedPointer = this.PointerAtPath(((DivertTargetValue) variableWithName).targetPath);
        }
        else
        {
          if (divert.isExternal)
          {
            this.CallExternalFunction(divert.targetPathString, divert.externalArgs);
            return true;
          }
          this.state.divertedPointer = divert.targetPointer;
        }
        if (divert.pushesToStack)
          this.state.callStack.Push(divert.stackPushType, outputStreamLengthWithPushed: this.state.outputStream.Count);
        if (this.state.divertedPointer.isNull && !divert.isExternal)
        {
          if ((bool) (Object) divert && divert.debugMetadata.sourceName != null)
            this.Error("Divert target doesn't exist: " + divert.debugMetadata.sourceName);
          else
            this.Error("Divert resolution failed: " + divert?.ToString());
        }
        return true;
      case ControlCommand _:
        ControlCommand controlCommand1 = (ControlCommand) contentObj;
        switch (controlCommand1.commandType)
        {
          case ControlCommand.CommandType.EvalStart:
            this.Assert(!this.state.inExpressionEvaluation, "Already in expression evaluation?");
            this.state.inExpressionEvaluation = true;
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.EvalOutput:
            if (this.state.evaluationStack.Count > 0)
            {
              Object @object = this.state.PopEvaluationStack();
              if (!(@object is Void))
              {
                this.state.PushToOutputStream((Object) new StringValue(@object.ToString()));
                goto case ControlCommand.CommandType.NoOp;
              }
              goto case ControlCommand.CommandType.NoOp;
            }
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.EvalEnd:
            this.Assert(this.state.inExpressionEvaluation, "Not in expression evaluation mode");
            this.state.inExpressionEvaluation = false;
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.Duplicate:
            this.state.PushEvaluationStack(this.state.PeekEvaluationStack());
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.PopEvaluatedValue:
            this.state.PopEvaluationStack();
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.PopFunction:
          case ControlCommand.CommandType.PopTunnel:
            PushPopType key = controlCommand1.commandType == ControlCommand.CommandType.PopFunction ? PushPopType.Function : PushPopType.Tunnel;
            DivertTargetValue divertTargetValue1 = (DivertTargetValue) null;
            if (key == PushPopType.Tunnel)
            {
              Object @object = this.state.PopEvaluationStack();
              divertTargetValue1 = @object as DivertTargetValue;
              if ((Object) divertTargetValue1 == (Object) null)
                this.Assert(@object is Void, "Expected void if ->-> doesn't override target");
            }
            if (!this.state.TryExitFunctionEvaluationFromGame())
            {
              if (this.state.callStack.currentElement.type != key || !this.state.callStack.canPop)
              {
                Dictionary<PushPopType, string> dictionary = new Dictionary<PushPopType, string>();
                dictionary[PushPopType.Function] = "function return statement (~ return)";
                dictionary[PushPopType.Tunnel] = "tunnel onwards statement (->->)";
                string str = dictionary[this.state.callStack.currentElement.type];
                if (!this.state.callStack.canPop)
                  str = "end of flow (-> END or choice)";
                this.Error($"Found {dictionary[key]}, when expected {str}");
                goto case ControlCommand.CommandType.NoOp;
              }
              this.state.PopCallstack();
              if ((bool) (Object) divertTargetValue1)
              {
                this.state.divertedPointer = this.PointerAtPath(divertTargetValue1.targetPath);
                goto case ControlCommand.CommandType.NoOp;
              }
              goto case ControlCommand.CommandType.NoOp;
            }
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.BeginString:
            this.state.PushToOutputStream((Object) controlCommand1);
            this.Assert(this.state.inExpressionEvaluation, "Expected to be in an expression when evaluating a string");
            this.state.inExpressionEvaluation = false;
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.EndString:
            Stack<Object> objectStack = new Stack<Object>();
            int count = 0;
            for (int index = this.state.outputStream.Count - 1; index >= 0; --index)
            {
              Object @object = this.state.outputStream[index];
              ++count;
              ControlCommand controlCommand2 = @object as ControlCommand;
              if (!((Object) controlCommand2 != (Object) null) || controlCommand2.commandType != ControlCommand.CommandType.BeginString)
              {
                if (@object is StringValue)
                  objectStack.Push(@object);
              }
              else
                break;
            }
            this.state.PopFromOutputStream(count);
            StringBuilder stringBuilder = new StringBuilder();
            foreach (Object @object in objectStack)
              stringBuilder.Append(@object.ToString());
            this.state.inExpressionEvaluation = true;
            this.state.PushEvaluationStack((Object) new StringValue(stringBuilder.ToString()));
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.NoOp:
          case ControlCommand.CommandType.StartThread:
            return true;
          case ControlCommand.CommandType.ChoiceCount:
            this.state.PushEvaluationStack((Object) new IntValue(this.state.generatedChoices.Count));
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.Turns:
            this.state.PushEvaluationStack((Object) new IntValue(this.state.currentTurnIndex + 1));
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.TurnsSince:
          case ControlCommand.CommandType.ReadCount:
            Object object1 = this.state.PopEvaluationStack();
            if (!(object1 is DivertTargetValue))
            {
              string str = "";
              if (object1 is IntValue)
                str = ". Did you accidentally pass a read count ('knot_name') instead of a target ('-> knot_name')?";
              this.Error($"TURNS_SINCE expected a divert target (knot, stitch, label name), but saw {object1?.ToString()}{str}");
              goto case ControlCommand.CommandType.NoOp;
            }
            DivertTargetValue divertTargetValue2 = object1 as DivertTargetValue;
            Container correctObj = this.ContentAtPath(divertTargetValue2.targetPath).correctObj as Container;
            int intVal;
            if ((Object) correctObj != (Object) null)
            {
              intVal = controlCommand1.commandType != ControlCommand.CommandType.TurnsSince ? this.state.VisitCountForContainer(correctObj) : this.state.TurnsSinceForContainer(correctObj);
            }
            else
            {
              intVal = controlCommand1.commandType != ControlCommand.CommandType.TurnsSince ? 0 : -1;
              this.Warning($"Failed to find container for {controlCommand1.ToString()} lookup at {divertTargetValue2.targetPath.ToString()}");
            }
            this.state.PushEvaluationStack((Object) new IntValue(intVal));
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.Random:
            IntValue intValue1 = this.state.PopEvaluationStack() as IntValue;
            IntValue intValue2 = this.state.PopEvaluationStack() as IntValue;
            if ((Object) intValue2 == (Object) null)
              this.Error("Invalid value for minimum parameter of RANDOM(min, max)");
            if ((Object) intValue1 == (Object) null)
              this.Error("Invalid value for maximum parameter of RANDOM(min, max)");
            int num1;
            try
            {
              num1 = checked (intValue1.value - intValue2.value + 1);
            }
            catch (OverflowException ex)
            {
              num1 = int.MaxValue;
              this.Error("RANDOM was called with a range that exceeds the size that ink numbers can use.");
            }
            if (num1 <= 0)
              this.Error($"RANDOM was called with minimum as {intValue2.value.ToString()} and maximum as {intValue1.value.ToString()}. The maximum must be larger");
            int num2 = new Random(this.state.storySeed + this.state.previousRandom).Next();
            this.state.PushEvaluationStack((Object) new IntValue(num2 % num1 + intValue2.value));
            this.state.previousRandom = num2;
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.SeedRandom:
            IntValue intValue3 = this.state.PopEvaluationStack() as IntValue;
            if ((Object) intValue3 == (Object) null)
              this.Error("Invalid value passed to SEED_RANDOM");
            this.state.storySeed = intValue3.value;
            this.state.previousRandom = 0;
            this.state.PushEvaluationStack((Object) new Void());
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.VisitIndex:
            this.state.PushEvaluationStack((Object) new IntValue(this.state.VisitCountForContainer(this.state.currentPointer.container) - 1));
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.SequenceShuffleIndex:
            this.state.PushEvaluationStack((Object) new IntValue(this.NextSequenceShuffleIndex()));
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.Done:
            if (this.state.callStack.canPopThread)
            {
              this.state.callStack.PopThread();
              goto case ControlCommand.CommandType.NoOp;
            }
            this.state.didSafeExit = true;
            this.state.currentPointer = Pointer.Null;
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.End:
            this.state.ForceEnd();
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.ListFromInt:
            IntValue intValue4 = this.state.PopEvaluationStack() as IntValue;
            StringValue stringValue = this.state.PopEvaluationStack() as StringValue;
            if ((Object) intValue4 == (Object) null)
              throw new StoryException("Passed non-integer when creating a list element from a numerical value.");
            ListValue listValue1 = (ListValue) null;
            ListDefinition def;
            if (!this.listDefinitions.TryListGetDefinition(stringValue.value, out def))
              throw new StoryException("Failed to find LIST called " + stringValue.value);
            InkListItem singleItem;
            if (def.TryGetItemWithValue(intValue4.value, out singleItem))
              listValue1 = new ListValue(singleItem, intValue4.value);
            if ((Object) listValue1 == (Object) null)
              listValue1 = new ListValue();
            this.state.PushEvaluationStack((Object) listValue1);
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.ListRange:
            Value obj1 = this.state.PopEvaluationStack() as Value;
            Value obj2 = this.state.PopEvaluationStack() as Value;
            ListValue listValue2 = this.state.PopEvaluationStack() as ListValue;
            if ((Object) listValue2 == (Object) null || (Object) obj2 == (Object) null || (Object) obj1 == (Object) null)
              throw new StoryException("Expected list, minimum and maximum for LIST_RANGE");
            this.state.PushEvaluationStack((Object) new ListValue(listValue2.value.ListWithSubRange(obj2.valueObject, obj1.valueObject)));
            goto case ControlCommand.CommandType.NoOp;
          case ControlCommand.CommandType.ListRandom:
            ListValue listValue3 = this.state.PopEvaluationStack() as ListValue;
            InkList inkList = !((Object) listValue3 == (Object) null) ? listValue3.value : throw new StoryException("Expected list for LIST_RANDOM");
            InkList list;
            if (inkList.Count == 0)
            {
              list = new InkList();
            }
            else
            {
              int num3 = new Random(this.state.storySeed + this.state.previousRandom).Next();
              int num4 = num3 % inkList.Count;
              Dictionary<InkListItem, int>.Enumerator enumerator = inkList.GetEnumerator();
              for (int index = 0; index <= num4; ++index)
                enumerator.MoveNext();
              KeyValuePair<InkListItem, int> current = enumerator.Current;
              list = new InkList(current.Key.originName, this);
              list.Add(current.Key, current.Value);
              this.state.previousRandom = num3;
            }
            this.state.PushEvaluationStack((Object) new ListValue(list));
            goto case ControlCommand.CommandType.NoOp;
          default:
            this.Error("unhandled ControlCommand: " + controlCommand1?.ToString());
            goto case ControlCommand.CommandType.NoOp;
        }
      case VariableAssignment _:
        this.state.variablesState.Assign((VariableAssignment) contentObj, this.state.PopEvaluationStack());
        return true;
      case VariableReference _:
        VariableReference variableReference = (VariableReference) contentObj;
        Object object2;
        if (variableReference.pathForCount != null)
        {
          object2 = (Object) new IntValue(this.state.VisitCountForContainer(variableReference.containerForCount));
        }
        else
        {
          object2 = this.state.variablesState.GetVariableWithName(variableReference.name);
          if (object2 == (Object) null)
          {
            this.Warning($"Variable not found: '{variableReference.name}'. Using default value of 0 (false). This can happen with temporary variables if the declaration hasn't yet been hit. Globals are always given a default value on load if a value doesn't exist in the save state.");
            object2 = (Object) new IntValue(0);
          }
        }
        this.state.PushEvaluationStack(object2);
        return true;
      case NativeFunctionCall _:
        NativeFunctionCall nativeFunctionCall = (NativeFunctionCall) contentObj;
        List<Object> parameters = this.state.PopEvaluationStack(nativeFunctionCall.numberOfParameters);
        this.state.PushEvaluationStack(nativeFunctionCall.Call(parameters));
        return true;
      default:
        return false;
    }
  }

  public void ChoosePathString(string path, bool resetCallstack = true, params object[] arguments)
  {
    this.IfAsyncWeCant("call ChoosePathString right now");
    if (this.onChoosePathString != null)
      this.onChoosePathString(path, arguments);
    if (resetCallstack)
      this.ResetCallstack();
    else if (this.state.callStack.currentElement.type == PushPopType.Function)
    {
      string str = "";
      Container container = this.state.callStack.currentElement.currentPointer.container;
      if ((Object) container != (Object) null)
        str = $"({container.path.ToString()}) ";
      throw new Exception($"Story was running a function {str}when you called ChoosePathString({path}) - this is almost certainly not not what you want! Full stack trace: \n{this.state.callStack.callStackTrace}");
    }
    this.state.PassArgumentsToEvaluationStack(arguments);
    this.ChoosePath(new Path(path));
  }

  private void IfAsyncWeCant(string activityStr)
  {
    if (this._asyncContinueActive)
      throw new Exception($"Can't {activityStr}. Story is in the middle of a ContinueAsync(). Make more ContinueAsync() calls or a single Continue() call beforehand.");
  }

  public void ChoosePath(Path p, bool incrementingTurnIndex = true)
  {
    this.state.SetChosenPath(p, incrementingTurnIndex);
    this.VisitChangedContainersDueToDivert();
  }

  public void ChooseChoiceIndex(int choiceIdx)
  {
    List<Choice> currentChoices = this.currentChoices;
    this.Assert(choiceIdx >= 0 && choiceIdx < currentChoices.Count, "choice out of range");
    Choice choice = currentChoices[choiceIdx];
    if (this.onMakeChoice != null)
      this.onMakeChoice(choice);
    this.state.callStack.currentThread = choice.threadAtGeneration;
    this.ChoosePath(choice.targetPath);
  }

  public bool HasFunction(string functionName)
  {
    try
    {
      return (Object) this.KnotContainerWithName(functionName) != (Object) null;
    }
    catch
    {
      return false;
    }
  }

  public object EvaluateFunction(string functionName, params object[] arguments)
  {
    return this.EvaluateFunction(functionName, out string _, arguments);
  }

  public object EvaluateFunction(
    string functionName,
    out string textOutput,
    params object[] arguments)
  {
    if (this.onEvaluateFunction != null)
      this.onEvaluateFunction(functionName, arguments);
    this.IfAsyncWeCant("evaluate a function");
    if (functionName == null)
      throw new Exception("Function is null");
    Container funcContainer = !(functionName == string.Empty) && !(functionName.Trim() == string.Empty) ? this.KnotContainerWithName(functionName) : throw new Exception("Function is empty or white space.");
    if ((Object) funcContainer == (Object) null)
      throw new Exception($"Function doesn't exist: '{functionName}'");
    List<Object> objs = new List<Object>((IEnumerable<Object>) this.state.outputStream);
    this._state.ResetOutput();
    this.state.StartFunctionEvaluationFromGame(funcContainer, arguments);
    StringBuilder stringBuilder = new StringBuilder();
    while (this.canContinue)
      stringBuilder.Append(this.Continue());
    textOutput = stringBuilder.ToString();
    this._state.ResetOutput(objs);
    object function = this.state.CompleteFunctionEvaluationFromGame();
    if (this.onCompleteEvaluateFunction != null)
      this.onCompleteEvaluateFunction(functionName, arguments, textOutput, function);
    return function;
  }

  public Object EvaluateExpression(Container exprContainer)
  {
    int count1 = this.state.callStack.elements.Count;
    this.state.callStack.Push(PushPopType.Tunnel);
    this._temporaryEvaluationContainer = exprContainer;
    this.state.GoToStart();
    int count2 = this.state.evaluationStack.Count;
    this.Continue();
    this._temporaryEvaluationContainer = (Container) null;
    if (this.state.callStack.elements.Count > count1)
      this.state.PopCallstack();
    return this.state.evaluationStack.Count > count2 ? this.state.PopEvaluationStack() : (Object) null;
  }

  public bool allowExternalFunctionFallbacks { get; set; }

  public void CallExternalFunction(string funcName, int numberOfArguments)
  {
    Story.ExternalFunctionDef externalFunctionDef;
    bool flag = this._externals.TryGetValue(funcName, out externalFunctionDef);
    if (flag && !externalFunctionDef.lookaheadSafe && this._stateSnapshotAtLastNewline != null)
    {
      this._sawLookaheadUnsafeFunctionAfterNewline = true;
    }
    else
    {
      if (!flag)
      {
        if (this.allowExternalFunctionFallbacks)
        {
          Container container = this.KnotContainerWithName(funcName);
          this.Assert((Object) container != (Object) null, $"Trying to call EXTERNAL function '{funcName}' which has not been bound, and fallback ink function could not be found.");
          this.state.callStack.Push(PushPopType.Function, outputStreamLengthWithPushed: this.state.outputStream.Count);
          this.state.divertedPointer = Pointer.StartOf(container);
          return;
        }
        this.Assert(false, $"Trying to call EXTERNAL function '{funcName}' which has not been bound (and ink fallbacks disabled).");
      }
      List<object> objectList = new List<object>();
      for (int index = 0; index < numberOfArguments; ++index)
      {
        object valueObject = (this.state.PopEvaluationStack() as Value).valueObject;
        objectList.Add(valueObject);
      }
      objectList.Reverse();
      object val = externalFunctionDef.function(objectList.ToArray());
      Object @object;
      if (val != null)
      {
        @object = (Object) Value.Create(val);
        this.Assert(@object != (Object) null, "Could not create ink value from returned object of type " + val.GetType()?.ToString());
      }
      else
        @object = (Object) new Void();
      this.state.PushEvaluationStack(@object);
    }
  }

  public void BindExternalFunctionGeneral(
    string funcName,
    Story.ExternalFunction func,
    bool lookaheadSafe = true)
  {
    this.IfAsyncWeCant("bind an external function");
    this.Assert(!this._externals.ContainsKey(funcName), $"Function '{funcName}' has already been bound.");
    this._externals[funcName] = new Story.ExternalFunctionDef()
    {
      function = func,
      lookaheadSafe = lookaheadSafe
    };
  }

  private object TryCoerce<T>(object value)
  {
    switch (value)
    {
      case null:
        return (object) null;
      case T obj:
        return (object) obj;
      case float _ when typeof (T) == typeof (int):
        return (object) (int) Math.Round((double) (float) value);
      case int _ when typeof (T) == typeof (float):
        return (object) (float) (int) value;
      case int _ when typeof (T) == typeof (bool):
        return (object) ((int) value != 0);
      case bool _ when typeof (T) == typeof (int):
        return (object) ((bool) value ? 1 : 0);
      default:
        if (typeof (T) == typeof (string))
          return (object) value.ToString();
        this.Assert(false, $"Failed to cast {value.GetType().Name} to {typeof (T).Name}");
        return (object) null;
    }
  }

  public void BindExternalFunction(string funcName, Func<object> func, bool lookaheadSafe = false)
  {
    this.Assert(func != null, "Can't bind a null function");
    this.BindExternalFunctionGeneral(funcName, (Story.ExternalFunction) (args =>
    {
      this.Assert(args.Length == 0, "External function expected no arguments");
      return func();
    }), lookaheadSafe);
  }

  public void BindExternalFunction(string funcName, Action act, bool lookaheadSafe = false)
  {
    this.Assert(act != null, "Can't bind a null function");
    this.BindExternalFunctionGeneral(funcName, (Story.ExternalFunction) (args =>
    {
      this.Assert(args.Length == 0, "External function expected no arguments");
      act();
      return (object) null;
    }), lookaheadSafe);
  }

  public void BindExternalFunction<T>(string funcName, Func<T, object> func, bool lookaheadSafe = false)
  {
    this.Assert(func != null, "Can't bind a null function");
    this.BindExternalFunctionGeneral(funcName, (Story.ExternalFunction) (args =>
    {
      this.Assert(args.Length == 1, "External function expected one argument");
      return func((T) this.TryCoerce<T>(args[0]));
    }), lookaheadSafe);
  }

  public void BindExternalFunction<T>(string funcName, Action<T> act, bool lookaheadSafe = false)
  {
    this.Assert(act != null, "Can't bind a null function");
    this.BindExternalFunctionGeneral(funcName, (Story.ExternalFunction) (args =>
    {
      this.Assert(args.Length == 1, "External function expected one argument");
      act((T) this.TryCoerce<T>(args[0]));
      return (object) null;
    }), lookaheadSafe);
  }

  public void BindExternalFunction<T1, T2>(
    string funcName,
    Func<T1, T2, object> func,
    bool lookaheadSafe = false)
  {
    this.Assert(func != null, "Can't bind a null function");
    this.BindExternalFunctionGeneral(funcName, (Story.ExternalFunction) (args =>
    {
      this.Assert(args.Length == 2, "External function expected two arguments");
      return func((T1) this.TryCoerce<T1>(args[0]), (T2) this.TryCoerce<T2>(args[1]));
    }), lookaheadSafe);
  }

  public void BindExternalFunction<T1, T2>(string funcName, Action<T1, T2> act, bool lookaheadSafe = false)
  {
    this.Assert(act != null, "Can't bind a null function");
    this.BindExternalFunctionGeneral(funcName, (Story.ExternalFunction) (args =>
    {
      this.Assert(args.Length == 2, "External function expected two arguments");
      act((T1) this.TryCoerce<T1>(args[0]), (T2) this.TryCoerce<T2>(args[1]));
      return (object) null;
    }), lookaheadSafe);
  }

  public void BindExternalFunction<T1, T2, T3>(
    string funcName,
    Func<T1, T2, T3, object> func,
    bool lookaheadSafe = false)
  {
    this.Assert(func != null, "Can't bind a null function");
    this.BindExternalFunctionGeneral(funcName, (Story.ExternalFunction) (args =>
    {
      this.Assert(args.Length == 3, "External function expected three arguments");
      return func((T1) this.TryCoerce<T1>(args[0]), (T2) this.TryCoerce<T2>(args[1]), (T3) this.TryCoerce<T3>(args[2]));
    }), lookaheadSafe);
  }

  public void BindExternalFunction<T1, T2, T3>(
    string funcName,
    Action<T1, T2, T3> act,
    bool lookaheadSafe = false)
  {
    this.Assert(act != null, "Can't bind a null function");
    this.BindExternalFunctionGeneral(funcName, (Story.ExternalFunction) (args =>
    {
      this.Assert(args.Length == 3, "External function expected three arguments");
      act((T1) this.TryCoerce<T1>(args[0]), (T2) this.TryCoerce<T2>(args[1]), (T3) this.TryCoerce<T3>(args[2]));
      return (object) null;
    }), lookaheadSafe);
  }

  public void BindExternalFunction<T1, T2, T3, T4>(
    string funcName,
    Func<T1, T2, T3, T4, object> func,
    bool lookaheadSafe = false)
  {
    this.Assert(func != null, "Can't bind a null function");
    this.BindExternalFunctionGeneral(funcName, (Story.ExternalFunction) (args =>
    {
      this.Assert(args.Length == 4, "External function expected four arguments");
      return func((T1) this.TryCoerce<T1>(args[0]), (T2) this.TryCoerce<T2>(args[1]), (T3) this.TryCoerce<T3>(args[2]), (T4) this.TryCoerce<T4>(args[3]));
    }), lookaheadSafe);
  }

  public void BindExternalFunction<T1, T2, T3, T4>(
    string funcName,
    Action<T1, T2, T3, T4> act,
    bool lookaheadSafe = false)
  {
    this.Assert(act != null, "Can't bind a null function");
    this.BindExternalFunctionGeneral(funcName, (Story.ExternalFunction) (args =>
    {
      this.Assert(args.Length == 4, "External function expected four arguments");
      act((T1) this.TryCoerce<T1>(args[0]), (T2) this.TryCoerce<T2>(args[1]), (T3) this.TryCoerce<T3>(args[2]), (T4) this.TryCoerce<T4>(args[3]));
      return (object) null;
    }), lookaheadSafe);
  }

  public void UnbindExternalFunction(string funcName)
  {
    this.IfAsyncWeCant("unbind an external a function");
    this.Assert(this._externals.ContainsKey(funcName), $"Function '{funcName}' has not been bound.");
    this._externals.Remove(funcName);
  }

  public void ValidateExternalBindings()
  {
    HashSet<string> stringSet = new HashSet<string>();
    this.ValidateExternalBindings(this._mainContentContainer, stringSet);
    this._hasValidatedExternals = true;
    if (stringSet.Count == 0)
      this._hasValidatedExternals = true;
    else
      this.Error($"ERROR: Missing function binding for external{(stringSet.Count > 1 ? (object) "s" : (object) string.Empty)}: '{string.Join("', '", stringSet.ToArray<string>())}' {(this.allowExternalFunctionFallbacks ? (object) ", and no fallback ink function found." : (object) " (ink fallbacks disabled)")}");
  }

  private void ValidateExternalBindings(Container c, HashSet<string> missingExternals)
  {
    foreach (Object o in c.content)
    {
      Container container = o as Container;
      if ((Object) container == (Object) null || !container.hasValidName)
        this.ValidateExternalBindings(o, missingExternals);
    }
    foreach (KeyValuePair<string, INamedContent> keyValuePair in c.namedContent)
      this.ValidateExternalBindings(keyValuePair.Value as Object, missingExternals);
  }

  private void ValidateExternalBindings(Object o, HashSet<string> missingExternals)
  {
    Container c = o as Container;
    if ((bool) (Object) c)
    {
      this.ValidateExternalBindings(c, missingExternals);
    }
    else
    {
      Divert divert = o as Divert;
      if (!(bool) (Object) divert || !divert.isExternal)
        return;
      string targetPathString = divert.targetPathString;
      if (this._externals.ContainsKey(targetPathString))
        return;
      if (this.allowExternalFunctionFallbacks)
      {
        if (this.mainContentContainer.namedContent.ContainsKey(targetPathString))
          return;
        missingExternals.Add(targetPathString);
      }
      else
        missingExternals.Add(targetPathString);
    }
  }

  public void ObserveVariable(string variableName, Story.VariableObserver observer)
  {
    this.IfAsyncWeCant("observe a new variable");
    if (this._variableObservers == null)
      this._variableObservers = new Dictionary<string, Story.VariableObserver>();
    if (!this.state.variablesState.GlobalVariableExistsWithName(variableName))
      throw new Exception($"Cannot observe variable '{variableName}' because it wasn't declared in the ink story.");
    if (this._variableObservers.ContainsKey(variableName))
      this._variableObservers[variableName] += observer;
    else
      this._variableObservers[variableName] = observer;
  }

  public void ObserveVariables(IList<string> variableNames, Story.VariableObserver observer)
  {
    foreach (string variableName in (IEnumerable<string>) variableNames)
      this.ObserveVariable(variableName, observer);
  }

  public void RemoveVariableObserver(Story.VariableObserver observer = null, string specificVariableName = null)
  {
    this.IfAsyncWeCant("remove a variable observer");
    if (this._variableObservers == null)
      return;
    if (specificVariableName != null)
    {
      if (!this._variableObservers.ContainsKey(specificVariableName))
        return;
      if (observer != null)
      {
        this._variableObservers[specificVariableName] -= observer;
        if (this._variableObservers[specificVariableName] != null)
          return;
        this._variableObservers.Remove(specificVariableName);
      }
      else
        this._variableObservers.Remove(specificVariableName);
    }
    else
    {
      if (observer == null)
        return;
      foreach (string key in new List<string>((IEnumerable<string>) this._variableObservers.Keys))
      {
        this._variableObservers[key] -= observer;
        if (this._variableObservers[key] == null)
          this._variableObservers.Remove(key);
      }
    }
  }

  private void VariableStateDidChangeEvent(string variableName, Object newValueObj)
  {
    if (this._variableObservers == null)
      return;
    Story.VariableObserver variableObserver = (Story.VariableObserver) null;
    if (!this._variableObservers.TryGetValue(variableName, out variableObserver))
      return;
    Value obj = newValueObj is Value ? newValueObj as Value : throw new Exception("Tried to get the value of a variable that isn't a standard type");
    variableObserver(variableName, obj.valueObject);
  }

  public List<string> globalTags => this.TagsAtStartOfFlowContainerWithPathString("");

  public List<string> TagsForContentAtPath(string path)
  {
    return this.TagsAtStartOfFlowContainerWithPathString(path);
  }

  private List<string> TagsAtStartOfFlowContainerWithPathString(string pathString)
  {
    Container container = this.ContentAtPath(new Path(pathString)).container;
    while (true)
    {
      Object @object = container.content[0];
      if (@object is Container)
        container = (Container) @object;
      else
        break;
    }
    List<string> stringList = (List<string>) null;
    foreach (Object @object in container.content)
    {
      Tag tag = @object as Tag;
      if ((bool) (Object) tag)
      {
        if (stringList == null)
          stringList = new List<string>();
        stringList.Add(tag.text);
      }
      else
        break;
    }
    return stringList;
  }

  public virtual string BuildStringOfHierarchy()
  {
    StringBuilder sb = new StringBuilder();
    this.mainContentContainer.BuildStringOfHierarchy(sb, 0, this.state.currentPointer.Resolve());
    return sb.ToString();
  }

  private string BuildStringOfContainer(Container container)
  {
    StringBuilder sb = new StringBuilder();
    container.BuildStringOfHierarchy(sb, 0, this.state.currentPointer.Resolve());
    return sb.ToString();
  }

  private void NextContent()
  {
    this.state.previousPointer = this.state.currentPointer;
    if (!this.state.divertedPointer.isNull)
    {
      this.state.currentPointer = this.state.divertedPointer;
      this.state.divertedPointer = Pointer.Null;
      this.VisitChangedContainersDueToDivert();
      if (!this.state.currentPointer.isNull)
        return;
    }
    if (this.IncrementContentPointer())
      return;
    bool flag = false;
    if (this.state.callStack.CanPop(new PushPopType?(PushPopType.Function)))
    {
      this.state.PopCallstack(new PushPopType?(PushPopType.Function));
      if (this.state.inExpressionEvaluation)
        this.state.PushEvaluationStack((Object) new Void());
      flag = true;
    }
    else if (this.state.callStack.canPopThread)
    {
      this.state.callStack.PopThread();
      flag = true;
    }
    else
      this.state.TryExitFunctionEvaluationFromGame();
    if (!flag || this.state.currentPointer.isNull)
      return;
    this.NextContent();
  }

  private bool IncrementContentPointer()
  {
    bool flag = true;
    Pointer pointer = this.state.callStack.currentElement.currentPointer;
    ++pointer.index;
    while (pointer.index >= pointer.container.content.Count)
    {
      flag = false;
      Container parent = pointer.container.parent as Container;
      if ((bool) (Object) parent)
      {
        int index = parent.content.IndexOf((Object) pointer.container);
        if (index != -1)
        {
          pointer = new Pointer(parent, index);
          ++pointer.index;
          flag = true;
        }
        else
          break;
      }
      else
        break;
    }
    if (!flag)
      pointer = Pointer.Null;
    this.state.callStack.currentElement.currentPointer = pointer;
    return flag;
  }

  private bool TryFollowDefaultInvisibleChoice()
  {
    List<Choice> currentChoices = this._state.currentChoices;
    List<Choice> list = currentChoices.Where<Choice>((Func<Choice, bool>) (c => c.isInvisibleDefault)).ToList<Choice>();
    if (list.Count == 0 || currentChoices.Count > list.Count)
      return false;
    Choice choice = list[0];
    this.state.callStack.currentThread = choice.threadAtGeneration;
    if (this._stateSnapshotAtLastNewline != null)
      this.state.callStack.currentThread = this.state.callStack.ForkThread();
    this.ChoosePath(choice.targetPath, false);
    return true;
  }

  private int NextSequenceShuffleIndex()
  {
    IntValue intValue = this.state.PopEvaluationStack() as IntValue;
    if ((Object) intValue == (Object) null)
    {
      this.Error("expected number of elements in sequence for shuffle index");
      return 0;
    }
    Container container = this.state.currentPointer.container;
    int num1 = intValue.value;
    int num2 = (this.state.PopEvaluationStack() as IntValue).value;
    int num3 = num2 / num1;
    int num4 = num2 % num1;
    string str = container.path.ToString();
    int num5 = 0;
    foreach (char ch in str)
      num5 += (int) ch;
    Random random = new Random(num5 + num3 + this.state.storySeed);
    List<int> intList = new List<int>();
    for (int index = 0; index < num1; ++index)
      intList.Add(index);
    for (int index1 = 0; index1 <= num4; ++index1)
    {
      int index2 = random.Next() % intList.Count;
      int num6 = intList[index2];
      intList.RemoveAt(index2);
      if (index1 == num4)
        return num6;
    }
    throw new Exception("Should never reach here");
  }

  public void Error(string message, bool useEndLineNumber = false)
  {
    throw new StoryException(message)
    {
      useEndLineNumber = useEndLineNumber
    };
  }

  public void Warning(string message) => this.AddError(message, true);

  private void AddError(string message, bool isWarning = false, bool useEndLineNumber = false)
  {
    DebugMetadata currentDebugMetadata = this.currentDebugMetadata;
    string str1 = isWarning ? "WARNING" : "ERROR";
    if (currentDebugMetadata != null)
    {
      int num = useEndLineNumber ? currentDebugMetadata.endLineNumber : currentDebugMetadata.startLineNumber;
      message = $"RUNTIME {str1}: '{currentDebugMetadata.fileName}' line {num}: {message}";
    }
    else
    {
      Pointer currentPointer = this.state.currentPointer;
      if (!currentPointer.isNull)
      {
        string str2 = str1;
        currentPointer = this.state.currentPointer;
        Path path = currentPointer.path;
        string str3 = message;
        message = $"RUNTIME {str2}: ({path}): {str3}";
      }
      else
        message = $"RUNTIME {str1}: {message}";
    }
    this.state.AddError(message, isWarning);
    if (isWarning)
      return;
    this.state.ForceEnd();
  }

  private void Assert(bool condition, string message = null, params object[] formatParams)
  {
    if (!condition)
    {
      if (message == null)
        message = "Story assert";
      if (formatParams != null && ((IEnumerable<object>) formatParams).Count<object>() > 0)
        message = string.Format(message, formatParams);
      throw new Exception($"{message} {this.currentDebugMetadata?.ToString()}");
    }
  }

  private DebugMetadata currentDebugMetadata
  {
    get
    {
      Pointer currentPointer1 = this.state.currentPointer;
      if (!currentPointer1.isNull)
      {
        DebugMetadata debugMetadata = currentPointer1.Resolve().debugMetadata;
        if (debugMetadata != null)
          return debugMetadata;
      }
      for (int index = this.state.callStack.elements.Count - 1; index >= 0; --index)
      {
        Pointer currentPointer2 = this.state.callStack.elements[index].currentPointer;
        if (!currentPointer2.isNull && currentPointer2.Resolve() != (Object) null)
        {
          DebugMetadata debugMetadata = currentPointer2.Resolve().debugMetadata;
          if (debugMetadata != null)
            return debugMetadata;
        }
      }
      for (int index = this.state.outputStream.Count - 1; index >= 0; --index)
      {
        DebugMetadata debugMetadata = this.state.outputStream[index].debugMetadata;
        if (debugMetadata != null)
          return debugMetadata;
      }
      return (DebugMetadata) null;
    }
  }

  private int currentLineNumber
  {
    get
    {
      DebugMetadata currentDebugMetadata = this.currentDebugMetadata;
      return currentDebugMetadata != null ? currentDebugMetadata.startLineNumber : 0;
    }
  }

  public Container mainContentContainer
  {
    get
    {
      return (bool) (Object) this._temporaryEvaluationContainer ? this._temporaryEvaluationContainer : this._mainContentContainer;
    }
  }

  private enum OutputStateChange
  {
    NoChange,
    ExtendedBeyondNewline,
    NewlineRemoved,
  }

  public delegate object ExternalFunction(object[] args);

  public delegate void VariableObserver(string variableName, object newValue);

  private struct ExternalFunctionDef
  {
    public Story.ExternalFunction function;
    public bool lookaheadSafe;
  }
}
