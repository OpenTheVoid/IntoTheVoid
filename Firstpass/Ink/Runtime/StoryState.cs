// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.StoryState
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

#nullable disable
namespace Ink.Runtime;

public class StoryState
{
  public const int kInkSaveStateVersion = 9;
  private const int kMinCompatibleLoadVersion = 8;
  private string _currentText;
  private List<string> _currentTags;
  private Dictionary<string, int> _visitCounts;
  private Dictionary<string, int> _turnIndices;
  private bool _outputStreamTextDirty = true;
  private bool _outputStreamTagsDirty = true;
  private StatePatch _patch;
  private Flow _currentFlow;
  private Dictionary<string, Flow> _namedFlows;
  private const string kDefaultFlowName = "DEFAULT_FLOW";

  public event Action onDidLoadState;

  public string ToJson()
  {
    SimpleJson.Writer writer = new SimpleJson.Writer();
    this.WriteJson(writer);
    return writer.ToString();
  }

  public void ToJson(Stream stream) => this.WriteJson(new SimpleJson.Writer(stream));

  public void LoadJson(string json)
  {
    this.LoadJsonObj(SimpleJson.TextToDictionary(json));
    if (this.onDidLoadState == null)
      return;
    this.onDidLoadState();
  }

  public int VisitCountAtPathString(string pathString)
  {
    int count;
    if (this._patch != null)
    {
      Container container = this.story.ContentAtPath(new Path(pathString)).container;
      if ((Object) container == (Object) null)
        throw new Exception("Content at path not found: " + pathString);
      if (this._patch.TryGetVisitCount(container, out count))
        return count;
    }
    return this._visitCounts.TryGetValue(pathString, out count) ? count : 0;
  }

  public int VisitCountForContainer(Container container)
  {
    if (!container.visitsShouldBeCounted)
    {
      this.story.Error($"Read count for target ({container.name} - on {container.debugMetadata?.ToString()}) unknown.");
      return 0;
    }
    int count = 0;
    if (this._patch != null && this._patch.TryGetVisitCount(container, out count))
      return count;
    this._visitCounts.TryGetValue(container.path.ToString(), out count);
    return count;
  }

  public void IncrementVisitCountForContainer(Container container)
  {
    if (this._patch != null)
    {
      int count = this.VisitCountForContainer(container) + 1;
      this._patch.SetVisitCount(container, count);
    }
    else
    {
      int num1 = 0;
      string key = container.path.ToString();
      this._visitCounts.TryGetValue(key, out num1);
      int num2 = num1 + 1;
      this._visitCounts[key] = num2;
    }
  }

  public void RecordTurnIndexVisitToContainer(Container container)
  {
    if (this._patch != null)
      this._patch.SetTurnIndex(container, this.currentTurnIndex);
    else
      this._turnIndices[container.path.ToString()] = this.currentTurnIndex;
  }

  public int TurnsSinceForContainer(Container container)
  {
    if (!container.turnIndexShouldBeCounted)
      this.story.Error($"TURNS_SINCE() for target ({container.name} - on {container.debugMetadata?.ToString()}) unknown.");
    int index = 0;
    return this._patch != null && this._patch.TryGetTurnIndex(container, out index) || this._turnIndices.TryGetValue(container.path.ToString(), out index) ? this.currentTurnIndex - index : -1;
  }

  public int callstackDepth => this.callStack.depth;

  public List<Object> outputStream => this._currentFlow.outputStream;

  public List<Choice> currentChoices
  {
    get => this.canContinue ? new List<Choice>() : this._currentFlow.currentChoices;
  }

  public List<Choice> generatedChoices => this._currentFlow.currentChoices;

  public List<string> currentErrors { get; private set; }

  public List<string> currentWarnings { get; private set; }

  public VariablesState variablesState { get; private set; }

  public CallStack callStack => this._currentFlow.callStack;

  public List<Object> evaluationStack { get; private set; }

  public Pointer divertedPointer { get; set; }

  public int currentTurnIndex { get; private set; }

  public int storySeed { get; set; }

  public int previousRandom { get; set; }

  public bool didSafeExit { get; set; }

  public Story story { get; set; }

  public string currentPathString
  {
    get
    {
      Pointer currentPointer = this.currentPointer;
      return currentPointer.isNull ? (string) null : currentPointer.path.ToString();
    }
  }

  public Pointer currentPointer
  {
    get => this.callStack.currentElement.currentPointer;
    set => this.callStack.currentElement.currentPointer = value;
  }

  public Pointer previousPointer
  {
    get => this.callStack.currentThread.previousPointer;
    set => this.callStack.currentThread.previousPointer = value;
  }

  public bool canContinue => !this.currentPointer.isNull && !this.hasError;

  public bool hasError => this.currentErrors != null && this.currentErrors.Count > 0;

  public bool hasWarning => this.currentWarnings != null && this.currentWarnings.Count > 0;

  public string currentText
  {
    get
    {
      if (this._outputStreamTextDirty)
      {
        StringBuilder stringBuilder = new StringBuilder();
        foreach (Object @object in this.outputStream)
        {
          StringValue stringValue = @object as StringValue;
          if ((Object) stringValue != (Object) null)
            stringBuilder.Append(stringValue.value);
        }
        this._currentText = this.CleanOutputWhitespace(stringBuilder.ToString());
        this._outputStreamTextDirty = false;
      }
      return this._currentText;
    }
  }

  private string CleanOutputWhitespace(string str)
  {
    StringBuilder stringBuilder = new StringBuilder(str.Length);
    int num1 = -1;
    int num2 = 0;
    for (int index = 0; index < str.Length; ++index)
    {
      char ch = str[index];
      int num3 = ch == ' ' ? 1 : (ch == '\t' ? 1 : 0);
      if (num3 != 0 && num1 == -1)
        num1 = index;
      if (num3 == 0)
      {
        if (ch != '\n' && num1 > 0 && num1 != num2)
          stringBuilder.Append(' ');
        num1 = -1;
      }
      if (ch == '\n')
        num2 = index + 1;
      if (num3 == 0)
        stringBuilder.Append(ch);
    }
    return stringBuilder.ToString();
  }

  public List<string> currentTags
  {
    get
    {
      if (this._outputStreamTagsDirty)
      {
        this._currentTags = new List<string>();
        foreach (Object @object in this.outputStream)
        {
          Tag tag = @object as Tag;
          if ((Object) tag != (Object) null)
            this._currentTags.Add(tag.text);
        }
        this._outputStreamTagsDirty = false;
      }
      return this._currentTags;
    }
  }

  public string currentFlowName => this._currentFlow.name;

  public bool inExpressionEvaluation
  {
    get => this.callStack.currentElement.inExpressionEvaluation;
    set => this.callStack.currentElement.inExpressionEvaluation = value;
  }

  public StoryState(Story story)
  {
    this.story = story;
    this._currentFlow = new Flow("DEFAULT_FLOW", story);
    this.OutputStreamDirty();
    this.evaluationStack = new List<Object>();
    this.variablesState = new VariablesState(this.callStack, story.listDefinitions);
    this._visitCounts = new Dictionary<string, int>();
    this._turnIndices = new Dictionary<string, int>();
    this.currentTurnIndex = -1;
    this.storySeed = new Random(DateTime.Now.Millisecond).Next() % 100;
    this.previousRandom = 0;
    this.GoToStart();
  }

  public void GoToStart()
  {
    this.callStack.currentElement.currentPointer = Pointer.StartOf(this.story.mainContentContainer);
  }

  internal void SwitchFlow_Internal(string flowName)
  {
    if (flowName == null)
      throw new Exception("Must pass a non-null string to Story.SwitchFlow");
    if (this._namedFlows == null)
    {
      this._namedFlows = new Dictionary<string, Flow>();
      this._namedFlows["DEFAULT_FLOW"] = this._currentFlow;
    }
    if (flowName == this._currentFlow.name)
      return;
    Flow flow;
    if (!this._namedFlows.TryGetValue(flowName, out flow))
    {
      flow = new Flow(flowName, this.story);
      this._namedFlows[flowName] = flow;
    }
    this._currentFlow = flow;
    this.variablesState.callStack = this._currentFlow.callStack;
    this.OutputStreamDirty();
  }

  internal void SwitchToDefaultFlow_Internal()
  {
    if (this._namedFlows == null)
      return;
    this.SwitchFlow_Internal("DEFAULT_FLOW");
  }

  internal void RemoveFlow_Internal(string flowName)
  {
    switch (flowName)
    {
      case null:
        throw new Exception("Must pass a non-null string to Story.DestroyFlow");
      case "DEFAULT_FLOW":
        throw new Exception("Cannot destroy default flow");
      default:
        if (this._currentFlow.name == flowName)
          this.SwitchToDefaultFlow_Internal();
        this._namedFlows.Remove(flowName);
        break;
    }
  }

  public StoryState CopyAndStartPatching()
  {
    StoryState storyState = new StoryState(this.story);
    storyState._patch = new StatePatch(this._patch);
    storyState._currentFlow.name = this._currentFlow.name;
    storyState._currentFlow.callStack = new CallStack(this._currentFlow.callStack);
    storyState._currentFlow.currentChoices.AddRange((IEnumerable<Choice>) this._currentFlow.currentChoices);
    storyState._currentFlow.outputStream.AddRange((IEnumerable<Object>) this._currentFlow.outputStream);
    storyState.OutputStreamDirty();
    if (this._namedFlows != null)
    {
      storyState._namedFlows = new Dictionary<string, Flow>();
      foreach (KeyValuePair<string, Flow> namedFlow in this._namedFlows)
        storyState._namedFlows[namedFlow.Key] = namedFlow.Value;
      storyState._namedFlows[this._currentFlow.name] = storyState._currentFlow;
    }
    if (this.hasError)
    {
      storyState.currentErrors = new List<string>();
      storyState.currentErrors.AddRange((IEnumerable<string>) this.currentErrors);
    }
    if (this.hasWarning)
    {
      storyState.currentWarnings = new List<string>();
      storyState.currentWarnings.AddRange((IEnumerable<string>) this.currentWarnings);
    }
    storyState.variablesState = this.variablesState;
    storyState.variablesState.callStack = storyState.callStack;
    storyState.variablesState.patch = storyState._patch;
    storyState.evaluationStack.AddRange((IEnumerable<Object>) this.evaluationStack);
    if (!this.divertedPointer.isNull)
      storyState.divertedPointer = this.divertedPointer;
    storyState.previousPointer = this.previousPointer;
    storyState._visitCounts = this._visitCounts;
    storyState._turnIndices = this._turnIndices;
    storyState.currentTurnIndex = this.currentTurnIndex;
    storyState.storySeed = this.storySeed;
    storyState.previousRandom = this.previousRandom;
    storyState.didSafeExit = this.didSafeExit;
    return storyState;
  }

  public void RestoreAfterPatch()
  {
    this.variablesState.callStack = this.callStack;
    this.variablesState.patch = this._patch;
  }

  public void ApplyAnyPatch()
  {
    if (this._patch == null)
      return;
    this.variablesState.ApplyPatch();
    foreach (KeyValuePair<Container, int> visitCount in this._patch.visitCounts)
      this.ApplyCountChanges(visitCount.Key, visitCount.Value, true);
    foreach (KeyValuePair<Container, int> turnIndex in this._patch.turnIndices)
      this.ApplyCountChanges(turnIndex.Key, turnIndex.Value, false);
    this._patch = (StatePatch) null;
  }

  private void ApplyCountChanges(Container container, int newCount, bool isVisit)
  {
    (isVisit ? this._visitCounts : this._turnIndices)[container.path.ToString()] = newCount;
  }

  private void WriteJson(SimpleJson.Writer writer)
  {
    writer.WriteObjectStart();
    writer.WritePropertyStart("flows");
    writer.WriteObjectStart();
    if (this._namedFlows != null)
    {
      foreach (KeyValuePair<string, Flow> namedFlow in this._namedFlows)
        writer.WriteProperty(namedFlow.Key, new Action<SimpleJson.Writer>(namedFlow.Value.WriteJson));
    }
    else
      writer.WriteProperty(this._currentFlow.name, new Action<SimpleJson.Writer>(this._currentFlow.WriteJson));
    writer.WriteObjectEnd();
    writer.WritePropertyEnd();
    writer.WriteProperty("currentFlowName", this._currentFlow.name);
    writer.WriteProperty("variablesState", new Action<SimpleJson.Writer>(this.variablesState.WriteJson));
    writer.WriteProperty("evalStack", (Action<SimpleJson.Writer>) (w => Json.WriteListRuntimeObjs(w, this.evaluationStack)));
    if (!this.divertedPointer.isNull)
      writer.WriteProperty("currentDivertTarget", this.divertedPointer.path.componentsString);
    writer.WriteProperty("visitCounts", (Action<SimpleJson.Writer>) (w => Json.WriteIntDictionary(w, this._visitCounts)));
    writer.WriteProperty("turnIndices", (Action<SimpleJson.Writer>) (w => Json.WriteIntDictionary(w, this._turnIndices)));
    writer.WriteProperty("turnIdx", this.currentTurnIndex);
    writer.WriteProperty("storySeed", this.storySeed);
    writer.WriteProperty("previousRandom", this.previousRandom);
    writer.WriteProperty("inkSaveVersion", 9);
    writer.WriteProperty("inkFormatVersion", 20);
    writer.WriteObjectEnd();
  }

  private void LoadJsonObj(Dictionary<string, object> jObject)
  {
    object obj1 = (object) null;
    if (!jObject.TryGetValue("inkSaveVersion", out obj1))
      throw new Exception("ink save format incorrect, can't load.");
    if ((int) obj1 < 8)
      throw new Exception($"Ink save format isn't compatible with the current version (saw '{obj1?.ToString()}', but minimum is {8.ToString()}), so can't load.");
    object obj2 = (object) null;
    if (jObject.TryGetValue("flows", out obj2))
    {
      Dictionary<string, object> dictionary = (Dictionary<string, object>) obj2;
      if (dictionary.Count == 1)
        this._namedFlows = (Dictionary<string, Flow>) null;
      else if (this._namedFlows == null)
        this._namedFlows = new Dictionary<string, Flow>();
      else
        this._namedFlows.Clear();
      foreach (KeyValuePair<string, object> keyValuePair in dictionary)
      {
        string key = keyValuePair.Key;
        Dictionary<string, object> jObject1 = (Dictionary<string, object>) keyValuePair.Value;
        Flow flow = new Flow(key, this.story, jObject1);
        if (dictionary.Count == 1)
          this._currentFlow = new Flow(key, this.story, jObject1);
        else
          this._namedFlows[key] = flow;
      }
      if (this._namedFlows != null && this._namedFlows.Count > 1)
        this._currentFlow = this._namedFlows[(string) jObject["currentFlowName"]];
    }
    else
    {
      this._namedFlows = (Dictionary<string, Flow>) null;
      this._currentFlow.name = "DEFAULT_FLOW";
      this._currentFlow.callStack.SetJsonToken((Dictionary<string, object>) jObject["callstackThreads"], this.story);
      this._currentFlow.outputStream = Json.JArrayToRuntimeObjList((List<object>) jObject["outputStream"]);
      this._currentFlow.currentChoices = Json.JArrayToRuntimeObjList<Choice>((List<object>) jObject["currentChoices"]);
      object jChoiceThreads = (object) null;
      jObject.TryGetValue("choiceThreads", out jChoiceThreads);
      this._currentFlow.LoadFlowChoiceThreads((Dictionary<string, object>) jChoiceThreads, this.story);
    }
    this.OutputStreamDirty();
    this.variablesState.SetJsonToken((Dictionary<string, object>) jObject["variablesState"]);
    this.variablesState.callStack = this._currentFlow.callStack;
    this.evaluationStack = Json.JArrayToRuntimeObjList((List<object>) jObject["evalStack"]);
    object obj3;
    if (jObject.TryGetValue("currentDivertTarget", out obj3))
      this.divertedPointer = this.story.PointerAtPath(new Path(obj3.ToString()));
    this._visitCounts = Json.JObjectToIntDictionary((Dictionary<string, object>) jObject["visitCounts"]);
    this._turnIndices = Json.JObjectToIntDictionary((Dictionary<string, object>) jObject["turnIndices"]);
    this.currentTurnIndex = (int) jObject["turnIdx"];
    this.storySeed = (int) jObject["storySeed"];
    object obj4 = (object) null;
    if (jObject.TryGetValue("previousRandom", out obj4))
      this.previousRandom = (int) obj4;
    else
      this.previousRandom = 0;
  }

  public void ResetErrors()
  {
    this.currentErrors = (List<string>) null;
    this.currentWarnings = (List<string>) null;
  }

  public void ResetOutput(List<Object> objs = null)
  {
    this.outputStream.Clear();
    if (objs != null)
      this.outputStream.AddRange((IEnumerable<Object>) objs);
    this.OutputStreamDirty();
  }

  public void PushToOutputStream(Object obj)
  {
    StringValue single = obj as StringValue;
    if ((bool) (Object) single)
    {
      List<StringValue> stringValueList = this.TrySplittingHeadTailWhitespace(single);
      if (stringValueList != null)
      {
        foreach (Object @object in stringValueList)
          this.PushToOutputStreamIndividual(@object);
        this.OutputStreamDirty();
        return;
      }
    }
    this.PushToOutputStreamIndividual(obj);
    this.OutputStreamDirty();
  }

  public void PopFromOutputStream(int count)
  {
    this.outputStream.RemoveRange(this.outputStream.Count - count, count);
    this.OutputStreamDirty();
  }

  private List<StringValue> TrySplittingHeadTailWhitespace(StringValue single)
  {
    string str1 = single.value;
    int length1 = -1;
    int num1 = -1;
    for (int index = 0; index < str1.Length; ++index)
    {
      switch (str1[index])
      {
        case '\t':
        case ' ':
          continue;
        case '\n':
          if (length1 == -1)
            length1 = index;
          num1 = index;
          continue;
        default:
          goto label_7;
      }
    }
label_7:
    int num2 = -1;
    int num3 = -1;
    for (int index = str1.Length - 1; index >= 0; --index)
    {
      switch (str1[index])
      {
        case '\t':
        case ' ':
          continue;
        case '\n':
          if (num2 == -1)
            num2 = index;
          num3 = index;
          continue;
        default:
          goto label_14;
      }
    }
label_14:
    if (length1 == -1 && num2 == -1)
      return (List<StringValue>) null;
    List<StringValue> stringValueList = new List<StringValue>();
    int startIndex = 0;
    int num4 = str1.Length;
    if (length1 != -1)
    {
      if (length1 > 0)
      {
        StringValue stringValue = new StringValue(str1.Substring(0, length1));
        stringValueList.Add(stringValue);
      }
      stringValueList.Add(new StringValue("\n"));
      startIndex = num1 + 1;
    }
    if (num2 != -1)
      num4 = num3;
    if (num4 > startIndex)
    {
      string str2 = str1.Substring(startIndex, num4 - startIndex);
      stringValueList.Add(new StringValue(str2));
    }
    if (num2 != -1 && num3 > num1)
    {
      stringValueList.Add(new StringValue("\n"));
      if (num2 < str1.Length - 1)
      {
        int length2 = str1.Length - num2 - 1;
        StringValue stringValue = new StringValue(str1.Substring(num2 + 1, length2));
        stringValueList.Add(stringValue);
      }
    }
    return stringValueList;
  }

  private void PushToOutputStreamIndividual(Object obj)
  {
    Glue glue = obj as Glue;
    StringValue stringValue = obj as StringValue;
    bool flag = true;
    if ((bool) (Object) glue)
    {
      this.TrimNewlinesFromOutputStream();
      flag = true;
    }
    else if ((bool) (Object) stringValue)
    {
      int val1 = -1;
      CallStack.Element currentElement = this.callStack.currentElement;
      if (currentElement.type == PushPopType.Function)
        val1 = currentElement.functionStartInOuputStream;
      int val2 = -1;
      for (int index = this.outputStream.Count - 1; index >= 0; --index)
      {
        Object @object = this.outputStream[index];
        ControlCommand controlCommand = @object as ControlCommand;
        if ((bool) (Object) (@object as Glue))
        {
          val2 = index;
          break;
        }
        if ((bool) (Object) controlCommand && controlCommand.commandType == ControlCommand.CommandType.BeginString)
        {
          if (index >= val1)
          {
            val1 = -1;
            break;
          }
          break;
        }
      }
      if ((val2 == -1 || val1 == -1 ? (val2 == -1 ? val1 : val2) : Math.Min(val1, val2)) != -1)
      {
        if (stringValue.isNewline)
          flag = false;
        else if (stringValue.isNonWhitespace)
        {
          if (val2 > -1)
            this.RemoveExistingGlue();
          if (val1 > -1)
          {
            List<CallStack.Element> elements = this.callStack.elements;
            for (int index = elements.Count - 1; index >= 0; --index)
            {
              CallStack.Element element = elements[index];
              if (element.type == PushPopType.Function)
                element.functionStartInOuputStream = -1;
              else
                break;
            }
          }
        }
      }
      else if (stringValue.isNewline && (this.outputStreamEndsInNewline || !this.outputStreamContainsContent))
        flag = false;
    }
    if (!flag)
      return;
    this.outputStream.Add(obj);
    this.OutputStreamDirty();
  }

  private void TrimNewlinesFromOutputStream()
  {
    int num = -1;
    for (int index = this.outputStream.Count - 1; index >= 0; --index)
    {
      Object @object = this.outputStream[index];
      ControlCommand controlCommand = @object as ControlCommand;
      StringValue stringValue = @object as StringValue;
      if (!(bool) (Object) controlCommand && (!(bool) (Object) stringValue || !stringValue.isNonWhitespace))
      {
        if ((bool) (Object) stringValue && stringValue.isNewline)
          num = index;
      }
      else
        break;
    }
    if (num >= 0)
    {
      int index = num;
      while (index < this.outputStream.Count)
      {
        if ((bool) (Object) (this.outputStream[index] as StringValue))
          this.outputStream.RemoveAt(index);
        else
          ++index;
      }
    }
    this.OutputStreamDirty();
  }

  private void RemoveExistingGlue()
  {
    for (int index = this.outputStream.Count - 1; index >= 0; --index)
    {
      switch (this.outputStream[index])
      {
        case Glue _:
          this.outputStream.RemoveAt(index);
          break;
        case ControlCommand _:
          goto label_5;
      }
    }
label_5:
    this.OutputStreamDirty();
  }

  public bool outputStreamEndsInNewline
  {
    get
    {
      if (this.outputStream.Count > 0)
      {
        for (int index = this.outputStream.Count - 1; index >= 0 && !(this.outputStream[index] is ControlCommand); --index)
        {
          StringValue stringValue = this.outputStream[index] as StringValue;
          if ((bool) (Object) stringValue)
          {
            if (stringValue.isNewline)
              return true;
            if (stringValue.isNonWhitespace)
              break;
          }
        }
      }
      return false;
    }
  }

  public bool outputStreamContainsContent
  {
    get
    {
      foreach (Object @object in this.outputStream)
      {
        if (@object is StringValue)
          return true;
      }
      return false;
    }
  }

  public bool inStringEvaluation
  {
    get
    {
      for (int index = this.outputStream.Count - 1; index >= 0; --index)
      {
        ControlCommand controlCommand = this.outputStream[index] as ControlCommand;
        if ((bool) (Object) controlCommand && controlCommand.commandType == ControlCommand.CommandType.BeginString)
          return true;
      }
      return false;
    }
  }

  public void PushEvaluationStack(Object obj)
  {
    ListValue listValue = obj as ListValue;
    if ((bool) (Object) listValue)
    {
      InkList inkList = listValue.value;
      if (inkList.originNames != null)
      {
        if (inkList.origins == null)
          inkList.origins = new List<ListDefinition>();
        inkList.origins.Clear();
        foreach (string originName in inkList.originNames)
        {
          ListDefinition def = (ListDefinition) null;
          this.story.listDefinitions.TryListGetDefinition(originName, out def);
          if (!inkList.origins.Contains(def))
            inkList.origins.Add(def);
        }
      }
    }
    this.evaluationStack.Add(obj);
  }

  public Object PopEvaluationStack()
  {
    Object evaluation = this.evaluationStack[this.evaluationStack.Count - 1];
    this.evaluationStack.RemoveAt(this.evaluationStack.Count - 1);
    return evaluation;
  }

  public Object PeekEvaluationStack() => this.evaluationStack[this.evaluationStack.Count - 1];

  public List<Object> PopEvaluationStack(int numberOfObjects)
  {
    if (numberOfObjects > this.evaluationStack.Count)
      throw new Exception("trying to pop too many objects");
    List<Object> range = this.evaluationStack.GetRange(this.evaluationStack.Count - numberOfObjects, numberOfObjects);
    this.evaluationStack.RemoveRange(this.evaluationStack.Count - numberOfObjects, numberOfObjects);
    return range;
  }

  public void ForceEnd()
  {
    this.callStack.Reset();
    this._currentFlow.currentChoices.Clear();
    this.currentPointer = Pointer.Null;
    this.previousPointer = Pointer.Null;
    this.didSafeExit = true;
  }

  private void TrimWhitespaceFromFunctionEnd()
  {
    int num = this.callStack.currentElement.functionStartInOuputStream;
    if (num == -1)
      num = 0;
    for (int index = this.outputStream.Count - 1; index >= num; --index)
    {
      Object @object = this.outputStream[index];
      StringValue stringValue = @object as StringValue;
      ControlCommand controlCommand = @object as ControlCommand;
      if ((bool) (Object) stringValue)
      {
        if ((bool) (Object) controlCommand || !stringValue.isNewline && !stringValue.isInlineWhitespace)
          break;
        this.outputStream.RemoveAt(index);
        this.OutputStreamDirty();
      }
    }
  }

  public void PopCallstack(PushPopType? popType = null)
  {
    if (this.callStack.currentElement.type == PushPopType.Function)
      this.TrimWhitespaceFromFunctionEnd();
    this.callStack.Pop(popType);
  }

  public void SetChosenPath(Path path, bool incrementingTurnIndex)
  {
    this._currentFlow.currentChoices.Clear();
    Pointer pointer = this.story.PointerAtPath(path);
    if (!pointer.isNull && pointer.index == -1)
      pointer.index = 0;
    this.currentPointer = pointer;
    if (!incrementingTurnIndex)
      return;
    ++this.currentTurnIndex;
  }

  public void StartFunctionEvaluationFromGame(Container funcContainer, params object[] arguments)
  {
    this.callStack.Push(PushPopType.FunctionEvaluationFromGame, this.evaluationStack.Count);
    this.callStack.currentElement.currentPointer = Pointer.StartOf(funcContainer);
    this.PassArgumentsToEvaluationStack(arguments);
  }

  public void PassArgumentsToEvaluationStack(params object[] arguments)
  {
    if (arguments == null)
      return;
    for (int index = 0; index < arguments.Length; ++index)
    {
      if (!(arguments[index] is int) && !(arguments[index] is float) && !(arguments[index] is string) && !(arguments[index] is InkList))
        throw new ArgumentException("ink arguments when calling EvaluateFunction / ChoosePathStringWithParameters must be int, float, string or InkList. Argument was " + (arguments[index] == null ? "null" : arguments[index].GetType().Name));
      this.PushEvaluationStack((Object) Value.Create(arguments[index]));
    }
  }

  public bool TryExitFunctionEvaluationFromGame()
  {
    if (this.callStack.currentElement.type != PushPopType.FunctionEvaluationFromGame)
      return false;
    this.currentPointer = Pointer.Null;
    this.didSafeExit = true;
    return true;
  }

  public object CompleteFunctionEvaluationFromGame()
  {
    if (this.callStack.currentElement.type != PushPopType.FunctionEvaluationFromGame)
      throw new Exception("Expected external function evaluation to be complete. Stack trace: " + this.callStack.callStackTrace);
    int heightWhenPushed = this.callStack.currentElement.evaluationStackHeightWhenPushed;
    Object object1 = (Object) null;
    while (this.evaluationStack.Count > heightWhenPushed)
    {
      Object object2 = this.PopEvaluationStack();
      if (object1 == (Object) null)
        object1 = object2;
    }
    this.PopCallstack(new PushPopType?(PushPopType.FunctionEvaluationFromGame));
    if (!(bool) object1)
      return (object) null;
    if (object1 is Void)
      return (object) null;
    Value obj = object1 as Value;
    return obj.valueType == ValueType.DivertTarget ? (object) obj.valueObject.ToString() : obj.valueObject;
  }

  public void AddError(string message, bool isWarning)
  {
    if (!isWarning)
    {
      if (this.currentErrors == null)
        this.currentErrors = new List<string>();
      this.currentErrors.Add(message);
    }
    else
    {
      if (this.currentWarnings == null)
        this.currentWarnings = new List<string>();
      this.currentWarnings.Add(message);
    }
  }

  private void OutputStreamDirty()
  {
    this._outputStreamTextDirty = true;
    this._outputStreamTagsDirty = true;
  }
}
