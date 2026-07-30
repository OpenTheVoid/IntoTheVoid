// Decompiled with JetBrains decompiler
// Type: Ink.InkParser
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Parsed;
using Ink.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

#nullable disable
namespace Ink;

public class InkParser : StringParser
{
  private IFileHandler _fileHandler;
  private Ink.ErrorHandler _externalErrorHandler;
  private string _filename;
  public static readonly CharacterRange LatinBasic = CharacterRange.Define('A', 'z', (IEnumerable<char>) new CharacterSet().AddRange('[', '`'));
  public static readonly CharacterRange LatinExtendedA = CharacterRange.Define('Ā', 'ſ');
  public static readonly CharacterRange LatinExtendedB = CharacterRange.Define('ƀ', 'ɏ');
  public static readonly CharacterRange Greek = CharacterRange.Define('Ͱ', 'Ͽ', (IEnumerable<char>) new CharacterSet().AddRange('\u0378', '΅').AddCharacters("ʹ͵\u0378·\u038B\u038D\u03A2"));
  public static readonly CharacterRange Cyrillic = CharacterRange.Define('Ѐ', 'ӿ', (IEnumerable<char>) new CharacterSet().AddRange('҂', '҉'));
  public static readonly CharacterRange Armenian = CharacterRange.Define('\u0530', '֏', (IEnumerable<char>) new CharacterSet().AddCharacters("\u0530").AddRange('\u0557', '\u0560').AddRange('\u0588', '֎'));
  public static readonly CharacterRange Hebrew = CharacterRange.Define('\u0590', '\u05FF', (IEnumerable<char>) new CharacterSet());
  public static readonly CharacterRange Arabic = CharacterRange.Define('\u0600', 'ۿ', (IEnumerable<char>) new CharacterSet());
  public static readonly CharacterRange Korean = CharacterRange.Define('가', '\uD7AF', (IEnumerable<char>) new CharacterSet());
  public static readonly CharacterRange Latin1Supplement = CharacterRange.Define('\u0080', 'ÿ', (IEnumerable<char>) new CharacterSet());
  private bool _parsingChoice;
  private CharacterSet _runtimePathCharacterSet;
  private CharacterSet _nonTextPauseCharacters;
  private CharacterSet _nonTextEndCharacters;
  private CharacterSet _notTextEndCharactersChoice;
  private CharacterSet _notTextEndCharactersString;
  private List<InkParser.InfixOperator> _binaryOperators;
  private int _maxBinaryOpLength;
  private InkParser _rootParser;
  private HashSet<string> _openFilenames;
  private CharacterSet _identifierCharSet;
  private CharacterSet _sequenceTypeSymbols = new CharacterSet("!&~$");
  private StringParser.ParseRule[][] _statementRulesAtLevel;
  private StringParser.ParseRule[][] _statementBreakRulesAtLevel;
  private CharacterSet _endOfTagCharSet = new CharacterSet("#\n\r\\");
  private CharacterSet _inlineWhitespaceChars = new CharacterSet(" \t");

  public InkParser(
    string str,
    string filenameForMetadata = null,
    Ink.ErrorHandler externalErrorHandler = null,
    IFileHandler fileHandler = null)
    : this(str, filenameForMetadata, externalErrorHandler, (InkParser) null, fileHandler)
  {
  }

  private InkParser(
    string str,
    string inkFilename = null,
    Ink.ErrorHandler externalErrorHandler = null,
    InkParser rootParser = null,
    IFileHandler fileHandler = null)
    : base(str)
  {
    this._filename = inkFilename;
    this.RegisterExpressionOperators();
    this.GenerateStatementLevelRules();
    this.errorHandler = new StringParser.ErrorHandler(this.OnStringParserError);
    this._externalErrorHandler = externalErrorHandler;
    this._fileHandler = fileHandler ?? (IFileHandler) new DefaultFileHandler();
    if (rootParser == null)
    {
      this._rootParser = this;
      this._openFilenames = new HashSet<string>();
      if (inkFilename == null)
        return;
      this._openFilenames.Add(this._fileHandler.ResolveInkFilename(inkFilename));
    }
    else
      this._rootParser = rootParser;
  }

  public Ink.Parsed.Story Parse()
  {
    return new Ink.Parsed.Story(this.StatementsAtLevel(InkParser.StatementLevel.Top), this._rootParser != this);
  }

  protected List<T> SeparatedList<T>(
    StringParser.SpecificParseRule<T> mainRule,
    StringParser.ParseRule separatorRule)
    where T : class
  {
    T obj1 = this.Parse<T>(mainRule);
    if ((object) obj1 == null)
      return (List<T>) null;
    List<T> objList = new List<T>();
    objList.Add(obj1);
    int expectedRuleId;
    while (true)
    {
      expectedRuleId = this.BeginRule();
      if (separatorRule() != null)
      {
        T obj2 = this.Parse<T>(mainRule);
        if ((object) obj2 != null)
        {
          this.SucceedRule(expectedRuleId);
          objList.Add(obj2);
        }
        else
          goto label_6;
      }
      else
        break;
    }
    this.FailRule(expectedRuleId);
    goto label_8;
label_6:
    this.FailRule(expectedRuleId);
label_8:
    return objList;
  }

  protected override string PreProcessInputString(string str)
  {
    return new CommentEliminator(str).Process();
  }

  protected DebugMetadata CreateDebugMetadata(
    StringParserState.Element stateAtStart,
    StringParserState.Element stateAtEnd)
  {
    return new DebugMetadata()
    {
      startLineNumber = stateAtStart.lineIndex + 1,
      endLineNumber = stateAtEnd.lineIndex + 1,
      startCharacterNumber = stateAtStart.characterInLineIndex + 1,
      endCharacterNumber = stateAtEnd.characterInLineIndex + 1,
      fileName = this._filename
    };
  }

  protected override void RuleDidSucceed(
    object result,
    StringParserState.Element stateAtStart,
    StringParserState.Element stateAtEnd)
  {
    Ink.Parsed.Object object1 = result as Ink.Parsed.Object;
    if ((bool) object1)
    {
      object1.debugMetadata = this.CreateDebugMetadata(stateAtStart, stateAtEnd);
    }
    else
    {
      if (result is List<Ink.Parsed.Object> objectList)
      {
        foreach (Ink.Parsed.Object object2 in objectList)
        {
          if (!object2.hasOwnDebugMetadata)
            object2.debugMetadata = this.CreateDebugMetadata(stateAtStart, stateAtEnd);
        }
      }
      if (!(result is Ink.Parsed.Identifier identifier))
        return;
      identifier.debugMetadata = this.CreateDebugMetadata(stateAtStart, stateAtEnd);
    }
  }

  protected bool parsingStringExpression
  {
    get => this.GetFlag(1U);
    set => this.SetFlag(1U, value);
  }

  private void OnStringParserError(string message, int index, int lineIndex, bool isWarning)
  {
    string str = isWarning ? "WARNING:" : "ERROR:";
    string message1 = this._filename == null ? string.Format(str + " line {0}: {1}", (object) (lineIndex + 1), (object) message) : string.Format(str + " '{0}' line {1}: {2}", (object) this._filename, (object) (lineIndex + 1), (object) message);
    if (this._externalErrorHandler == null)
      throw new Exception(message1);
    this._externalErrorHandler(message1, isWarning ? ErrorType.Warning : ErrorType.Error);
  }

  protected Ink.Parsed.AuthorWarning AuthorWarning()
  {
    this.Whitespace();
    Ink.Parsed.Identifier identifier = this.Parse<Ink.Parsed.Identifier>(new StringParser.SpecificParseRule<Ink.Parsed.Identifier>(this.IdentifierWithMetadata));
    if (identifier == null || identifier.name != "TODO")
      return (Ink.Parsed.AuthorWarning) null;
    this.Whitespace();
    this.ParseString(":");
    this.Whitespace();
    return new Ink.Parsed.AuthorWarning(this.ParseUntilCharactersFromString("\n\r"));
  }

  private void ExtendIdentifierCharacterRanges(CharacterSet identifierCharSet)
  {
    foreach (CharacterRange allCharacterRange in InkParser.ListAllCharacterRanges())
      identifierCharSet.AddCharacters((IEnumerable<char>) allCharacterRange.ToCharacterSet());
  }

  public static CharacterRange[] ListAllCharacterRanges()
  {
    return new CharacterRange[10]
    {
      InkParser.LatinBasic,
      InkParser.LatinExtendedA,
      InkParser.LatinExtendedB,
      InkParser.Arabic,
      InkParser.Armenian,
      InkParser.Cyrillic,
      InkParser.Greek,
      InkParser.Hebrew,
      InkParser.Korean,
      InkParser.Latin1Supplement
    };
  }

  protected Ink.Parsed.Choice Choice()
  {
    bool flag1 = true;
    List<string> stringList = this.Interleave<string>(this.OptionalExclude(new StringParser.ParseRule(this.Whitespace)), this.String("*"));
    if (stringList == null)
    {
      stringList = this.Interleave<string>(this.OptionalExclude(new StringParser.ParseRule(this.Whitespace)), this.String("+"));
      if (stringList == null)
        return (Ink.Parsed.Choice) null;
      flag1 = false;
    }
    Ink.Parsed.Identifier identifier = this.Parse<Ink.Parsed.Identifier>(new StringParser.SpecificParseRule<Ink.Parsed.Identifier>(this.BracketedName));
    this.Whitespace();
    Ink.Parsed.Expression expression = this.Parse<Ink.Parsed.Expression>(new StringParser.SpecificParseRule<Ink.Parsed.Expression>(this.ChoiceCondition));
    this.Whitespace();
    this._parsingChoice = true;
    ContentList startContent = (ContentList) null;
    List<Ink.Parsed.Object> objects1 = this.Parse<List<Ink.Parsed.Object>>(new StringParser.SpecificParseRule<List<Ink.Parsed.Object>>(this.MixedTextAndLogic));
    if (objects1 != null)
      startContent = new ContentList(objects1);
    ContentList choiceOnlyContent = (ContentList) null;
    ContentList innerContent = (ContentList) null;
    bool flag2 = this.ParseString("[") != null;
    if (flag2)
    {
      List<Ink.Parsed.Object> objects2 = this.Parse<List<Ink.Parsed.Object>>(new StringParser.SpecificParseRule<List<Ink.Parsed.Object>>(this.MixedTextAndLogic));
      if (objects2 != null)
        choiceOnlyContent = new ContentList(objects2);
      this.Expect(this.String("]"), "closing ']' for weave-style option");
      List<Ink.Parsed.Object> objects3 = this.Parse<List<Ink.Parsed.Object>>(new StringParser.SpecificParseRule<List<Ink.Parsed.Object>>(this.MixedTextAndLogic));
      if (objects3 != null)
        innerContent = new ContentList(objects3);
    }
    this.Whitespace();
    List<Ink.Parsed.Object> objectList = this.Parse<List<Ink.Parsed.Object>>(new StringParser.SpecificParseRule<List<Ink.Parsed.Object>>(this.MultiDivert));
    this._parsingChoice = false;
    this.Whitespace();
    bool flag3 = !(bool) (Ink.Parsed.Object) startContent && !(bool) (Ink.Parsed.Object) innerContent && !(bool) (Ink.Parsed.Object) choiceOnlyContent;
    if (flag3 && objectList == null)
      this.Warning("Choice is completely empty. Interpretting as a default fallback choice. Add a divert arrow to remove this warning: * ->");
    else if (!(bool) (Ink.Parsed.Object) startContent & flag2 && !(bool) (Ink.Parsed.Object) choiceOnlyContent)
      this.Warning("Blank choice - if you intended a default fallback choice, use the `* ->` syntax");
    if (!(bool) (Ink.Parsed.Object) innerContent)
      innerContent = new ContentList();
    List<Ink.Parsed.Tag> listContent = this.Parse<List<Ink.Parsed.Tag>>(new StringParser.SpecificParseRule<List<Ink.Parsed.Tag>>(this.Tags));
    if (listContent != null)
      innerContent.AddContent<Ink.Parsed.Tag>(listContent);
    if (objectList != null)
    {
      foreach (Ink.Parsed.Object subContent in objectList)
      {
        Ink.Parsed.Divert divert = subContent as Ink.Parsed.Divert;
        if (!(bool) (Ink.Parsed.Object) divert || !divert.isEmpty)
          innerContent.AddContent<Ink.Parsed.Object>(subContent);
      }
    }
    innerContent.AddContent<Ink.Parsed.Text>(new Ink.Parsed.Text("\n"));
    return new Ink.Parsed.Choice(startContent, choiceOnlyContent, innerContent)
    {
      identifier = identifier,
      indentationDepth = stringList.Count,
      hasWeaveStyleInlineBrackets = flag2,
      condition = expression,
      onceOnly = flag1,
      isInvisibleDefault = flag3
    };
  }

  protected Ink.Parsed.Expression ChoiceCondition()
  {
    List<Ink.Parsed.Expression> conditionExpressions = this.Interleave<Ink.Parsed.Expression>(new StringParser.ParseRule(this.ChoiceSingleCondition), new StringParser.ParseRule(this.ChoiceConditionsSpace));
    if (conditionExpressions == null)
      return (Ink.Parsed.Expression) null;
    return conditionExpressions.Count == 1 ? conditionExpressions[0] : (Ink.Parsed.Expression) new MultipleConditionExpression(conditionExpressions);
  }

  protected object ChoiceConditionsSpace()
  {
    this.Newline();
    this.Whitespace();
    return (object) StringParser.ParseSuccess;
  }

  protected Ink.Parsed.Expression ChoiceSingleCondition()
  {
    if (this.ParseString("{") == null)
      return (Ink.Parsed.Expression) null;
    Ink.Parsed.Expression expr = this.Expect(new StringParser.ParseRule(this.Expression), "choice condition inside { }") as Ink.Parsed.Expression;
    this.DisallowIncrement((Ink.Parsed.Object) expr);
    this.Expect(this.String("}"), "closing '}' for choice condition");
    return expr;
  }

  protected Ink.Parsed.Gather Gather()
  {
    object obj = this.Parse<object>(new StringParser.SpecificParseRule<object>(this.GatherDashes));
    if (obj == null)
      return (Ink.Parsed.Gather) null;
    int indentationDepth = (int) obj;
    Ink.Parsed.Gather gather = new Ink.Parsed.Gather(this.Parse<Ink.Parsed.Identifier>(new StringParser.SpecificParseRule<Ink.Parsed.Identifier>(this.BracketedName)), indentationDepth);
    this.Newline();
    return gather;
  }

  protected object GatherDashes()
  {
    this.Whitespace();
    int num = 0;
    while (this.ParseDashNotArrow() != null)
    {
      ++num;
      this.Whitespace();
    }
    return num == 0 ? (object) null : (object) num;
  }

  protected object ParseDashNotArrow()
  {
    int expectedRuleId = this.BeginRule();
    return this.ParseString("->") == null && this.ParseSingleCharacter() == '-' ? this.SucceedRule(expectedRuleId) : this.FailRule(expectedRuleId);
  }

  protected Ink.Parsed.Identifier BracketedName()
  {
    if (this.ParseString("(") == null)
      return (Ink.Parsed.Identifier) null;
    this.Whitespace();
    Ink.Parsed.Identifier identifier = this.Parse<Ink.Parsed.Identifier>(new StringParser.SpecificParseRule<Ink.Parsed.Identifier>(this.IdentifierWithMetadata));
    if (identifier == null)
      return (Ink.Parsed.Identifier) null;
    this.Whitespace();
    this.Expect(this.String(")"), "closing ')' for bracketed name");
    return identifier;
  }

  public CommandLineInput CommandLineUserInput()
  {
    CommandLineInput commandLineInput = new CommandLineInput();
    this.Whitespace();
    if (this.ParseString("help") != null)
    {
      commandLineInput.isHelp = true;
      return commandLineInput;
    }
    if (this.ParseString("exit") != null || this.ParseString("quit") != null)
    {
      commandLineInput.isExit = true;
      return commandLineInput;
    }
    return (CommandLineInput) this.OneOf(new StringParser.ParseRule(this.DebugSource), new StringParser.ParseRule(this.DebugPathLookup), new StringParser.ParseRule(this.UserChoiceNumber), new StringParser.ParseRule(this.UserImmediateModeStatement));
  }

  private CommandLineInput DebugSource()
  {
    this.Whitespace();
    if (this.ParseString(nameof (DebugSource)) == null)
      return (CommandLineInput) null;
    this.Whitespace();
    string message = "character offset in parentheses, e.g. DebugSource(5)";
    if (this.Expect(this.String("("), message) == null)
      return (CommandLineInput) null;
    this.Whitespace();
    int? nullable = this.ParseInt();
    if (!nullable.HasValue)
    {
      this.Error(message);
      return (CommandLineInput) null;
    }
    this.Whitespace();
    this.Expect(this.String(")"), "closing parenthesis");
    return new CommandLineInput() { debugSource = nullable };
  }

  private CommandLineInput DebugPathLookup()
  {
    this.Whitespace();
    if (this.ParseString("DebugPath") == null)
      return (CommandLineInput) null;
    if (this.Whitespace() == null)
      return (CommandLineInput) null;
    string str = this.Expect(new StringParser.ParseRule(this.RuntimePath), "path") as string;
    return new CommandLineInput() { debugPathLookup = str };
  }

  private string RuntimePath()
  {
    if (this._runtimePathCharacterSet == null)
    {
      this._runtimePathCharacterSet = new CharacterSet(this.identifierCharSet);
      this._runtimePathCharacterSet.Add('-');
      this._runtimePathCharacterSet.Add('.');
    }
    return this.ParseCharactersFromCharSet(this._runtimePathCharacterSet);
  }

  private CommandLineInput UserChoiceNumber()
  {
    this.Whitespace();
    int? nullable = this.ParseInt();
    if (!nullable.HasValue)
      return (CommandLineInput) null;
    this.Whitespace();
    if (this.Parse<object>(new StringParser.SpecificParseRule<object>(this.EndOfLine)) == null)
      return (CommandLineInput) null;
    return new CommandLineInput() { choiceInput = nullable };
  }

  private CommandLineInput UserImmediateModeStatement()
  {
    object obj = this.OneOf(new StringParser.ParseRule(this.SingleDivert), new StringParser.ParseRule(this.TempDeclarationOrAssignment), new StringParser.ParseRule(this.Expression));
    return new CommandLineInput()
    {
      userImmediateModeStatement = obj
    };
  }

  protected Conditional InnerConditionalContent()
  {
    Ink.Parsed.Expression initialQueryExpression = this.Parse<Ink.Parsed.Expression>(new StringParser.SpecificParseRule<Ink.Parsed.Expression>(this.ConditionExpression));
    Conditional conditional = this.Parse<Conditional>((StringParser.SpecificParseRule<Conditional>) (() => this.InnerConditionalContent(initialQueryExpression)));
    return (Ink.Parsed.Object) conditional == (Ink.Parsed.Object) null ? (Conditional) null : conditional;
  }

  protected Conditional InnerConditionalContent(Ink.Parsed.Expression initialQueryExpression)
  {
    bool flag1 = (Ink.Parsed.Object) initialQueryExpression != (Ink.Parsed.Object) null;
    bool flag2 = this.Parse<object>(new StringParser.SpecificParseRule<object>(this.Newline)) == null;
    if (flag2 && !flag1)
      return (Conditional) null;
    List<ConditionalSingleBranch> branches;
    if (flag2)
    {
      branches = this.InlineConditionalBranches();
    }
    else
    {
      branches = this.MultilineConditionalBranches();
      if (branches == null)
      {
        if ((bool) (Ink.Parsed.Object) initialQueryExpression)
        {
          List<Ink.Parsed.Object> content = this.StatementsAtLevel(InkParser.StatementLevel.InnerBlock);
          if (content != null)
          {
            ConditionalSingleBranch conditionalSingleBranch = new ConditionalSingleBranch(content);
            branches = new List<ConditionalSingleBranch>();
            branches.Add(conditionalSingleBranch);
            ConditionalSingleBranch result = this.Parse<ConditionalSingleBranch>(new StringParser.SpecificParseRule<ConditionalSingleBranch>(this.SingleMultilineCondition));
            if ((bool) (Ink.Parsed.Object) result)
            {
              if (!result.isElse)
              {
                this.ErrorWithParsedObject("Expected an '- else:' clause here rather than an extra condition", (Ink.Parsed.Object) result);
                result.isElse = true;
              }
              branches.Add(result);
            }
          }
        }
        if (branches == null)
          return (Conditional) null;
      }
      else if (branches.Count == 1 && branches[0].isElse && (bool) (Ink.Parsed.Object) initialQueryExpression)
        branches.Insert(0, new ConditionalSingleBranch((List<Ink.Parsed.Object>) null)
        {
          isTrueBranch = true
        });
      if ((bool) (Ink.Parsed.Object) initialQueryExpression)
      {
        bool flag3 = false;
        for (int index = 0; index < branches.Count; ++index)
        {
          ConditionalSingleBranch result = branches[index];
          bool flag4 = index == branches.Count - 1;
          if ((bool) (Ink.Parsed.Object) result.ownExpression)
          {
            result.matchingEquality = true;
            flag3 = true;
          }
          else if (flag3 & flag4)
          {
            result.matchingEquality = true;
            result.isElse = true;
          }
          else if (!flag4 && branches.Count > 2)
            this.ErrorWithParsedObject("Only final branch can be an 'else'. Did you miss a ':'?", (Ink.Parsed.Object) result);
          else if (index == 0)
            result.isTrueBranch = true;
          else
            result.isElse = true;
        }
      }
      else
      {
        for (int index = 0; index < branches.Count; ++index)
        {
          ConditionalSingleBranch result1 = branches[index];
          bool flag5 = index == branches.Count - 1;
          if ((Ink.Parsed.Object) result1.ownExpression == (Ink.Parsed.Object) null)
          {
            if (flag5)
              result1.isElse = true;
            else if (result1.isElse)
            {
              ConditionalSingleBranch result2 = branches[branches.Count - 1];
              if (result2.isElse)
                this.ErrorWithParsedObject("Multiple 'else' cases. Can have a maximum of one, at the end.", (Ink.Parsed.Object) result2);
              else
                this.ErrorWithParsedObject("'else' case in conditional should always be the final one", (Ink.Parsed.Object) result1);
            }
            else
              this.ErrorWithParsedObject("Branch doesn't have condition. Are you missing a ':'? ", (Ink.Parsed.Object) result1);
          }
        }
        if (branches.Count == 1 && (Ink.Parsed.Object) branches[0].ownExpression == (Ink.Parsed.Object) null)
          this.ErrorWithParsedObject("Condition block with no conditions", (Ink.Parsed.Object) branches[0]);
      }
    }
    if (branches == null)
      return (Conditional) null;
    foreach (ConditionalSingleBranch conditionalSingleBranch in branches)
      conditionalSingleBranch.isInline = flag2;
    return new Conditional(initialQueryExpression, branches);
  }

  protected List<ConditionalSingleBranch> InlineConditionalBranches()
  {
    List<List<Ink.Parsed.Object>> objectListList = this.Interleave<List<Ink.Parsed.Object>>(new StringParser.ParseRule(this.MixedTextAndLogic), this.Exclude(this.String("|")), flatten: false);
    if (objectListList == null || objectListList.Count == 0)
      return (List<ConditionalSingleBranch>) null;
    List<ConditionalSingleBranch> conditionalSingleBranchList = new List<ConditionalSingleBranch>();
    if (objectListList.Count > 2)
    {
      this.Error("Expected one or two alternatives separated by '|' in inline conditional");
    }
    else
    {
      conditionalSingleBranchList.Add(new ConditionalSingleBranch(objectListList[0])
      {
        isTrueBranch = true
      });
      if (objectListList.Count > 1)
        conditionalSingleBranchList.Add(new ConditionalSingleBranch(objectListList[1])
        {
          isElse = true
        });
    }
    return conditionalSingleBranchList;
  }

  protected List<ConditionalSingleBranch> MultilineConditionalBranches()
  {
    this.MultilineWhitespace();
    List<object> source = this.OneOrMore(new StringParser.ParseRule(this.SingleMultilineCondition));
    if (source == null)
      return (List<ConditionalSingleBranch>) null;
    this.MultilineWhitespace();
    return source.Cast<ConditionalSingleBranch>().ToList<ConditionalSingleBranch>();
  }

  protected ConditionalSingleBranch SingleMultilineCondition()
  {
    this.Whitespace();
    if (this.ParseString("->") != null)
      return (ConditionalSingleBranch) null;
    if (this.ParseString("-") == null)
      return (ConditionalSingleBranch) null;
    this.Whitespace();
    Ink.Parsed.Expression expression = (Ink.Parsed.Expression) null;
    bool flag = this.Parse<object>(new StringParser.SpecificParseRule<object>(this.ElseExpression)) != null;
    if (!flag)
      expression = this.Parse<Ink.Parsed.Expression>(new StringParser.SpecificParseRule<Ink.Parsed.Expression>(this.ConditionExpression));
    List<Ink.Parsed.Object> content = this.StatementsAtLevel(InkParser.StatementLevel.InnerBlock);
    if ((Ink.Parsed.Object) expression == (Ink.Parsed.Object) null && content == null)
    {
      this.Error("expected content for the conditional branch following '-'");
      content = new List<Ink.Parsed.Object>();
      content.Add((Ink.Parsed.Object) new Ink.Parsed.Text(""));
    }
    this.MultilineWhitespace();
    return new ConditionalSingleBranch(content)
    {
      ownExpression = expression,
      isElse = flag
    };
  }

  protected Ink.Parsed.Expression ConditionExpression()
  {
    Ink.Parsed.Expression expr = this.Parse<Ink.Parsed.Expression>(new StringParser.SpecificParseRule<Ink.Parsed.Expression>(this.Expression));
    if ((Ink.Parsed.Object) expr == (Ink.Parsed.Object) null)
      return (Ink.Parsed.Expression) null;
    this.DisallowIncrement((Ink.Parsed.Object) expr);
    this.Whitespace();
    return this.ParseString(":") == null ? (Ink.Parsed.Expression) null : expr;
  }

  protected object ElseExpression()
  {
    if (this.ParseString("else") == null)
      return (object) null;
    this.Whitespace();
    return this.ParseString(":") == null ? (object) null : (object) StringParser.ParseSuccess;
  }

  private void TrimEndWhitespace(List<Ink.Parsed.Object> mixedTextAndLogicResults, bool terminateWithSpace)
  {
    if (mixedTextAndLogicResults.Count <= 0)
      return;
    int index = mixedTextAndLogicResults.Count - 1;
    Ink.Parsed.Object textAndLogicResult = mixedTextAndLogicResults[index];
    if (!(textAndLogicResult is Ink.Parsed.Text))
      return;
    Ink.Parsed.Text text = (Ink.Parsed.Text) textAndLogicResult;
    text.text = text.text.TrimEnd(' ', '\t');
    if (terminateWithSpace)
    {
      text.text += " ";
    }
    else
    {
      if (text.text.Length != 0)
        return;
      mixedTextAndLogicResults.RemoveAt(index);
      this.TrimEndWhitespace(mixedTextAndLogicResults, false);
    }
  }

  protected List<Ink.Parsed.Object> LineOfMixedTextAndLogic()
  {
    this.Parse<object>(new StringParser.SpecificParseRule<object>(this.Whitespace));
    List<Ink.Parsed.Object> list = this.Parse<List<Ink.Parsed.Object>>(new StringParser.SpecificParseRule<List<Ink.Parsed.Object>>(this.MixedTextAndLogic));
    bool flag = false;
    List<Ink.Parsed.Tag> source = this.Parse<List<Ink.Parsed.Tag>>(new StringParser.SpecificParseRule<List<Ink.Parsed.Tag>>(this.Tags));
    if (source != null)
    {
      if (list == null)
      {
        list = source.Cast<Ink.Parsed.Object>().ToList<Ink.Parsed.Object>();
        flag = true;
      }
      else
      {
        foreach (Ink.Parsed.Tag tag in source)
          list.Add((Ink.Parsed.Object) tag);
      }
    }
    if (list == null || list.Count == 0)
      return (List<Ink.Parsed.Object>) null;
    Ink.Parsed.Text text = list[0] as Ink.Parsed.Text;
    if ((bool) (Ink.Parsed.Object) text && text.text.StartsWith("return"))
      this.Warning("Do you need a '~' before 'return'? If not, perhaps use a glue: <> (since it's lowercase) or rewrite somehow?");
    if (list.Count == 0)
      return (List<Ink.Parsed.Object>) null;
    if (!(list[list.Count - 1] is Ink.Parsed.Divert))
      this.TrimEndWhitespace(list, false);
    if (!flag)
      list.Add((Ink.Parsed.Object) new Ink.Parsed.Text("\n"));
    this.Expect(new StringParser.ParseRule(this.EndOfLine), "end of line", new StringParser.ParseRule(this.SkipToNextLine));
    return list;
  }

  protected List<Ink.Parsed.Object> MixedTextAndLogic()
  {
    if (this.ParseObject(this.Spaced(this.String("~"))) != null)
      this.Error("You shouldn't use a '~' here - tildas are for logic that's on its own line. To do inline logic, use { curly braces } instead");
    List<Ink.Parsed.Object> mixedTextAndLogicResults = this.Interleave<Ink.Parsed.Object>(this.Optional(new StringParser.ParseRule(this.ContentText)), this.Optional(new StringParser.ParseRule(this.InlineLogicOrGlue)));
    if (!this._parsingChoice)
    {
      List<Ink.Parsed.Object> collection = this.Parse<List<Ink.Parsed.Object>>(new StringParser.SpecificParseRule<List<Ink.Parsed.Object>>(this.MultiDivert));
      if (collection != null)
      {
        if (mixedTextAndLogicResults == null)
          mixedTextAndLogicResults = new List<Ink.Parsed.Object>();
        this.TrimEndWhitespace(mixedTextAndLogicResults, true);
        mixedTextAndLogicResults.AddRange((IEnumerable<Ink.Parsed.Object>) collection);
      }
    }
    return mixedTextAndLogicResults ?? (List<Ink.Parsed.Object>) null;
  }

  protected Ink.Parsed.Text ContentText() => this.ContentTextAllowingEcapeChar();

  protected Ink.Parsed.Text ContentTextAllowingEcapeChar()
  {
    StringBuilder stringBuilder = (StringBuilder) null;
    while (true)
    {
      bool flag;
      do
      {
        string str = this.Parse<string>(new StringParser.SpecificParseRule<string>(this.ContentTextNoEscape));
        flag = this.ParseString("\\") != null;
        if (flag || str != null)
        {
          if (stringBuilder == null)
            stringBuilder = new StringBuilder();
          if (str != null)
            stringBuilder.Append(str);
        }
        else
          goto label_8;
      }
      while (!flag);
      char singleCharacter = this.ParseSingleCharacter();
      stringBuilder.Append(singleCharacter);
    }
label_8:
    return stringBuilder != null ? new Ink.Parsed.Text(stringBuilder.ToString()) : (Ink.Parsed.Text) null;
  }

  protected string ContentTextNoEscape()
  {
    if (this._nonTextPauseCharacters == null)
      this._nonTextPauseCharacters = new CharacterSet("-<");
    if (this._nonTextEndCharacters == null)
    {
      this._nonTextEndCharacters = new CharacterSet("{}|\n\r\\#");
      this._notTextEndCharactersChoice = new CharacterSet(this._nonTextEndCharacters);
      this._notTextEndCharactersChoice.AddCharacters("[]");
      this._notTextEndCharactersString = new CharacterSet(this._nonTextEndCharacters);
      this._notTextEndCharactersString.AddCharacters("\"");
    }
    return this.ParseUntil((StringParser.ParseRule) (() => this.OneOf(new StringParser.ParseRule(this.ParseDivertArrow), new StringParser.ParseRule(this.ParseThreadArrow), new StringParser.ParseRule(this.EndOfLine), new StringParser.ParseRule(this.Glue))), this._nonTextPauseCharacters, !this.parsingStringExpression ? (!this._parsingChoice ? this._nonTextEndCharacters : this._notTextEndCharactersChoice) : this._notTextEndCharactersString) ?? (string) null;
  }

  protected List<Ink.Parsed.Object> MultiDivert()
  {
    this.Whitespace();
    Ink.Parsed.Divert divert1 = this.Parse<Ink.Parsed.Divert>(new StringParser.SpecificParseRule<Ink.Parsed.Divert>(this.StartThread));
    if ((bool) (Ink.Parsed.Object) divert1)
      return new List<Ink.Parsed.Object>() { (Ink.Parsed.Object) divert1 };
    List<object> objectList1 = this.Interleave<object>(new StringParser.ParseRule(this.ParseDivertArrowOrTunnelOnwards), new StringParser.ParseRule(this.DivertIdentifierWithArguments));
    if (objectList1 == null)
      return (List<Ink.Parsed.Object>) null;
    List<Ink.Parsed.Object> objectList2 = new List<Ink.Parsed.Object>();
    for (int index = 0; index < objectList1.Count; ++index)
    {
      if (index % 2 == 0)
      {
        if ((string) objectList1[index] == "->->")
        {
          if ((index == 0 || index == objectList1.Count - 1 ? 1 : (index == objectList1.Count - 2 ? 1 : 0)) == 0)
            this.Error("Tunnel onwards '->->' must only come at the begining or the start of a divert");
          TunnelOnwards tunnelOnwards = new TunnelOnwards();
          if (index < objectList1.Count - 1)
          {
            Ink.Parsed.Divert divert2 = objectList1[index + 1] as Ink.Parsed.Divert;
            tunnelOnwards.divertAfter = divert2;
          }
          objectList2.Add((Ink.Parsed.Object) tunnelOnwards);
          break;
        }
      }
      else
      {
        Ink.Parsed.Divert divert3 = objectList1[index] as Ink.Parsed.Divert;
        if (index < objectList1.Count - 1)
          divert3.isTunnel = true;
        objectList2.Add((Ink.Parsed.Object) divert3);
      }
    }
    if (objectList2.Count == 0 && objectList1.Count == 1)
    {
      objectList2.Add((Ink.Parsed.Object) new Ink.Parsed.Divert((Ink.Parsed.Object) null)
      {
        isEmpty = true
      });
      if (!this._parsingChoice)
        this.Error("Empty diverts (->) are only valid on choices");
    }
    return objectList2;
  }

  protected Ink.Parsed.Divert StartThread()
  {
    this.Whitespace();
    if (this.ParseThreadArrow() == null)
      return (Ink.Parsed.Divert) null;
    this.Whitespace();
    Ink.Parsed.Divert divert = this.Expect(new StringParser.ParseRule(this.DivertIdentifierWithArguments), "target for new thread", (StringParser.ParseRule) (() => (object) new Ink.Parsed.Divert((Ink.Parsed.Object) null))) as Ink.Parsed.Divert;
    divert.isThread = true;
    return divert;
  }

  protected Ink.Parsed.Divert DivertIdentifierWithArguments()
  {
    this.Whitespace();
    List<Ink.Parsed.Identifier> components = this.Parse<List<Ink.Parsed.Identifier>>(new StringParser.SpecificParseRule<List<Ink.Parsed.Identifier>>(this.DotSeparatedDivertPathComponents));
    if (components == null)
      return (Ink.Parsed.Divert) null;
    this.Whitespace();
    List<Ink.Parsed.Expression> arguments = this.Parse<List<Ink.Parsed.Expression>>(new StringParser.SpecificParseRule<List<Ink.Parsed.Expression>>(this.ExpressionFunctionCallArguments));
    this.Whitespace();
    return new Ink.Parsed.Divert(new Ink.Parsed.Path(components), arguments);
  }

  protected Ink.Parsed.Divert SingleDivert()
  {
    List<Ink.Parsed.Object> objectList = this.Parse<List<Ink.Parsed.Object>>(new StringParser.SpecificParseRule<List<Ink.Parsed.Object>>(this.MultiDivert));
    if (objectList == null)
      return (Ink.Parsed.Divert) null;
    if (objectList.Count != 1)
      return (Ink.Parsed.Divert) null;
    if (objectList[0] is TunnelOnwards)
      return (Ink.Parsed.Divert) null;
    Ink.Parsed.Divert divert = objectList[0] as Ink.Parsed.Divert;
    return divert.isTunnel ? (Ink.Parsed.Divert) null : divert;
  }

  private List<Ink.Parsed.Identifier> DotSeparatedDivertPathComponents()
  {
    return this.Interleave<Ink.Parsed.Identifier>(this.Spaced(new StringParser.ParseRule(this.IdentifierWithMetadata)), this.Exclude(this.String(".")));
  }

  protected string ParseDivertArrowOrTunnelOnwards()
  {
    int num = 0;
    while (this.ParseString("->") != null)
      ++num;
    switch (num)
    {
      case 0:
        return (string) null;
      case 1:
        return "->";
      case 2:
        return "->->";
      default:
        this.Error("Unexpected number of arrows in divert. Should only have '->' or '->->'");
        return "->->";
    }
  }

  protected string ParseDivertArrow() => this.ParseString("->");

  protected string ParseThreadArrow() => this.ParseString("<-");

  protected Ink.Parsed.Object TempDeclarationOrAssignment()
  {
    this.Whitespace();
    bool tempKeyword = this.ParseTempKeyword();
    this.Whitespace();
    Ink.Parsed.Identifier identifier = !tempKeyword ? this.Parse<Ink.Parsed.Identifier>(new StringParser.SpecificParseRule<Ink.Parsed.Identifier>(this.IdentifierWithMetadata)) : (Ink.Parsed.Identifier) this.Expect(new StringParser.ParseRule(this.IdentifierWithMetadata), "variable name");
    if (identifier == null)
      return (Ink.Parsed.Object) null;
    this.Whitespace();
    bool isInc = this.ParseString("+") != null;
    bool flag = this.ParseString("-") != null;
    if (isInc & flag)
      this.Error("Unexpected sequence '+-'");
    if (this.ParseString("=") == null)
    {
      if (tempKeyword)
        this.Error("Expected '='");
      return (Ink.Parsed.Object) null;
    }
    Ink.Parsed.Expression expression = (Ink.Parsed.Expression) this.Expect(new StringParser.ParseRule(this.Expression), "value expression to be assigned");
    if (isInc | flag)
      return (Ink.Parsed.Object) new IncDecExpression(identifier, expression, isInc);
    return (Ink.Parsed.Object) new Ink.Parsed.VariableAssignment(identifier, expression)
    {
      isNewTemporaryDeclaration = tempKeyword
    };
  }

  protected void DisallowIncrement(Ink.Parsed.Object expr)
  {
    if (!(expr is IncDecExpression))
      return;
    this.Error("Can't use increment/decrement here. It can only be used on a ~ line");
  }

  protected bool ParseTempKeyword()
  {
    int expectedRuleId = this.BeginRule();
    if (this.Parse<string>(new StringParser.SpecificParseRule<string>(this.Identifier)) == "temp")
    {
      this.SucceedRule(expectedRuleId);
      return true;
    }
    this.FailRule(expectedRuleId);
    return false;
  }

  protected Return ReturnStatement()
  {
    this.Whitespace();
    if (this.Parse<string>(new StringParser.SpecificParseRule<string>(this.Identifier)) != "return")
      return (Return) null;
    this.Whitespace();
    return new Return(this.Parse<Ink.Parsed.Expression>(new StringParser.SpecificParseRule<Ink.Parsed.Expression>(this.Expression)));
  }

  protected Ink.Parsed.Expression Expression() => this.Expression(0);

  protected Ink.Parsed.Expression Expression(int minimumPrecedence)
  {
    this.Whitespace();
    Ink.Parsed.Expression expr = this.ExpressionUnary();
    if ((Ink.Parsed.Object) expr == (Ink.Parsed.Object) null)
      return (Ink.Parsed.Expression) null;
    this.Whitespace();
    int expectedRuleId;
    while (true)
    {
      expectedRuleId = this.BeginRule();
      InkParser.InfixOperator infixOp = this.ParseInfixOperator();
      if (infixOp != null && infixOp.precedence > minimumPrecedence)
      {
        object result = this.Expect((StringParser.ParseRule) (() => (object) this.ExpressionInfixRight(expr, infixOp)), $"right side of '{infixOp.type}' expression");
        if (result != null)
          expr = this.SucceedRule(expectedRuleId, result) as Ink.Parsed.Expression;
        else
          break;
      }
      else
        goto label_7;
    }
    this.FailRule(expectedRuleId);
    return (Ink.Parsed.Expression) null;
label_7:
    this.FailRule(expectedRuleId);
    this.Whitespace();
    return expr;
  }

  protected Ink.Parsed.Expression ExpressionUnary()
  {
    Ink.Parsed.Expression expression = this.Parse<Ink.Parsed.Expression>(new StringParser.SpecificParseRule<Ink.Parsed.Expression>(this.ExpressionDivertTarget));
    if ((Ink.Parsed.Object) expression != (Ink.Parsed.Object) null)
      return expression;
    string op = (string) this.OneOf(this.String("-"), this.String("!")) ?? this.Parse<string>(new StringParser.SpecificParseRule<string>(this.ExpressionNot));
    this.Whitespace();
    Ink.Parsed.Expression inner = this.OneOf(new StringParser.ParseRule(this.ExpressionList), new StringParser.ParseRule(this.ExpressionParen), new StringParser.ParseRule(this.ExpressionFunctionCall), new StringParser.ParseRule(this.ExpressionVariableName), new StringParser.ParseRule(this.ExpressionLiteral)) as Ink.Parsed.Expression;
    if ((Ink.Parsed.Object) inner == (Ink.Parsed.Object) null && op != null)
      inner = this.ExpressionUnary();
    if ((Ink.Parsed.Object) inner == (Ink.Parsed.Object) null)
      return (Ink.Parsed.Expression) null;
    if (op != null)
      inner = UnaryExpression.WithInner(inner, op);
    this.Whitespace();
    string str = (string) this.OneOf(this.String("++"), this.String("--"));
    if (str != null)
    {
      bool isInc = str == "++";
      if (!(inner is Ink.Parsed.VariableReference))
        this.Error($"can only increment and decrement variables, but saw '{inner?.ToString()}'");
      else
        inner = (Ink.Parsed.Expression) new IncDecExpression(((Ink.Parsed.VariableReference) inner).identifier, isInc);
    }
    return inner;
  }

  protected string ExpressionNot()
  {
    string str = this.Identifier();
    return str == "not" ? str : (string) null;
  }

  protected Ink.Parsed.Expression ExpressionLiteral()
  {
    return (Ink.Parsed.Expression) this.OneOf(new StringParser.ParseRule(this.ExpressionFloat), new StringParser.ParseRule(this.ExpressionInt), new StringParser.ParseRule(this.ExpressionBool), new StringParser.ParseRule(this.ExpressionString));
  }

  protected Ink.Parsed.Expression ExpressionDivertTarget()
  {
    this.Whitespace();
    Ink.Parsed.Divert divert = this.Parse<Ink.Parsed.Divert>(new StringParser.SpecificParseRule<Ink.Parsed.Divert>(this.SingleDivert));
    if ((Ink.Parsed.Object) divert == (Ink.Parsed.Object) null)
      return (Ink.Parsed.Expression) null;
    if (divert.isThread)
      return (Ink.Parsed.Expression) null;
    this.Whitespace();
    return (Ink.Parsed.Expression) new DivertTarget(divert);
  }

  protected Ink.Parsed.Number ExpressionInt()
  {
    int? nullable = this.ParseInt();
    return !nullable.HasValue ? (Ink.Parsed.Number) null : new Ink.Parsed.Number((object) nullable.Value);
  }

  protected Ink.Parsed.Number ExpressionFloat()
  {
    float? nullable = this.ParseFloat();
    return !nullable.HasValue ? (Ink.Parsed.Number) null : new Ink.Parsed.Number((object) nullable.Value);
  }

  protected StringExpression ExpressionString()
  {
    if (this.ParseString("\"") == null)
      return (StringExpression) null;
    this.parsingStringExpression = true;
    List<Ink.Parsed.Object> content = this.Parse<List<Ink.Parsed.Object>>(new StringParser.SpecificParseRule<List<Ink.Parsed.Object>>(this.MixedTextAndLogic));
    this.Expect(this.String("\""), "close quote for string expression");
    this.parsingStringExpression = false;
    if (content == null)
    {
      content = new List<Ink.Parsed.Object>();
      content.Add((Ink.Parsed.Object) new Ink.Parsed.Text(""));
    }
    else if (content.Exists((Predicate<Ink.Parsed.Object>) (c => c is Ink.Parsed.Divert)))
      this.Error("String expressions cannot contain diverts (->)");
    return new StringExpression(content);
  }

  protected Ink.Parsed.Number ExpressionBool()
  {
    switch (this.Parse<string>(new StringParser.SpecificParseRule<string>(this.Identifier)))
    {
      case "true":
        return new Ink.Parsed.Number((object) true);
      case "false":
        return new Ink.Parsed.Number((object) false);
      default:
        return (Ink.Parsed.Number) null;
    }
  }

  protected Ink.Parsed.Expression ExpressionFunctionCall()
  {
    Ink.Parsed.Identifier functionName = this.Parse<Ink.Parsed.Identifier>(new StringParser.SpecificParseRule<Ink.Parsed.Identifier>(this.IdentifierWithMetadata));
    if (functionName == null)
      return (Ink.Parsed.Expression) null;
    this.Whitespace();
    List<Ink.Parsed.Expression> arguments = this.Parse<List<Ink.Parsed.Expression>>(new StringParser.SpecificParseRule<List<Ink.Parsed.Expression>>(this.ExpressionFunctionCallArguments));
    return arguments == null ? (Ink.Parsed.Expression) null : (Ink.Parsed.Expression) new FunctionCall(functionName, arguments);
  }

  protected List<Ink.Parsed.Expression> ExpressionFunctionCallArguments()
  {
    if (this.ParseString("(") == null)
      return (List<Ink.Parsed.Expression>) null;
    List<Ink.Parsed.Expression> expressionList = this.Interleave<Ink.Parsed.Expression>(new StringParser.ParseRule(this.Expression), this.Exclude(this.String(","))) ?? new List<Ink.Parsed.Expression>();
    this.Whitespace();
    this.Expect(this.String(")"), "closing ')' for function call");
    return expressionList;
  }

  protected Ink.Parsed.Expression ExpressionVariableName()
  {
    List<Ink.Parsed.Identifier> pathIdentifiers = this.Interleave<Ink.Parsed.Identifier>(new StringParser.ParseRule(this.IdentifierWithMetadata), this.Exclude(this.Spaced(this.String("."))));
    return pathIdentifiers == null || Ink.Parsed.Story.IsReservedKeyword(pathIdentifiers[0].name) ? (Ink.Parsed.Expression) null : (Ink.Parsed.Expression) new Ink.Parsed.VariableReference(pathIdentifiers);
  }

  protected Ink.Parsed.Expression ExpressionParen()
  {
    if (this.ParseString("(") == null)
      return (Ink.Parsed.Expression) null;
    Ink.Parsed.Expression expression = this.Parse<Ink.Parsed.Expression>(new StringParser.SpecificParseRule<Ink.Parsed.Expression>(this.Expression));
    if ((Ink.Parsed.Object) expression == (Ink.Parsed.Object) null)
      return (Ink.Parsed.Expression) null;
    this.Whitespace();
    this.Expect(this.String(")"), "closing parenthesis ')' for expression");
    return expression;
  }

  protected Ink.Parsed.Expression ExpressionInfixRight(Ink.Parsed.Expression left, InkParser.InfixOperator op)
  {
    this.Whitespace();
    Ink.Parsed.Expression right = this.Parse<Ink.Parsed.Expression>((StringParser.SpecificParseRule<Ink.Parsed.Expression>) (() => this.Expression(op.precedence)));
    return (bool) (Ink.Parsed.Object) right ? (Ink.Parsed.Expression) new BinaryExpression(left, right, op.type) : (Ink.Parsed.Expression) null;
  }

  private InkParser.InfixOperator ParseInfixOperator()
  {
    foreach (InkParser.InfixOperator binaryOperator in this._binaryOperators)
    {
      int expectedRuleId = this.BeginRule();
      if (this.ParseString(binaryOperator.type) != null)
      {
        if (!binaryOperator.requireWhitespace || this.Whitespace() != null)
          return (InkParser.InfixOperator) this.SucceedRule(expectedRuleId, (object) binaryOperator);
        this.FailRule(expectedRuleId);
      }
      else
        this.FailRule(expectedRuleId);
    }
    return (InkParser.InfixOperator) null;
  }

  protected List ExpressionList()
  {
    this.Whitespace();
    if (this.ParseString("(") == null)
      return (List) null;
    this.Whitespace();
    List<Ink.Parsed.Identifier> itemIdentifierList = this.SeparatedList<Ink.Parsed.Identifier>(new StringParser.SpecificParseRule<Ink.Parsed.Identifier>(this.ListMember), this.Spaced(this.String(",")));
    this.Whitespace();
    return this.ParseString(")") == null ? (List) null : new List(itemIdentifierList);
  }

  protected Ink.Parsed.Identifier ListMember()
  {
    this.Whitespace();
    Ink.Parsed.Identifier identifier1 = this.Parse<Ink.Parsed.Identifier>(new StringParser.SpecificParseRule<Ink.Parsed.Identifier>(this.IdentifierWithMetadata));
    if (identifier1 == null)
      return (Ink.Parsed.Identifier) null;
    if (this.ParseString(".") != null)
    {
      Ink.Parsed.Identifier identifier2 = this.Expect(new StringParser.ParseRule(this.IdentifierWithMetadata), "element name within the set " + identifier1?.ToString()) as Ink.Parsed.Identifier;
      identifier1.name = $"{identifier1.name}.{identifier2?.name}";
    }
    this.Whitespace();
    return identifier1;
  }

  private void RegisterExpressionOperators()
  {
    this._maxBinaryOpLength = 0;
    this._binaryOperators = new List<InkParser.InfixOperator>();
    this.RegisterBinaryOperator("&&", 1);
    this.RegisterBinaryOperator("||", 1);
    this.RegisterBinaryOperator("and", 1, true);
    this.RegisterBinaryOperator("or", 1, true);
    this.RegisterBinaryOperator("==", 2);
    this.RegisterBinaryOperator(">=", 2);
    this.RegisterBinaryOperator("<=", 2);
    this.RegisterBinaryOperator("<", 2);
    this.RegisterBinaryOperator(">", 2);
    this.RegisterBinaryOperator("!=", 2);
    this.RegisterBinaryOperator("?", 3);
    this.RegisterBinaryOperator("has", 3, true);
    this.RegisterBinaryOperator("!?", 3);
    this.RegisterBinaryOperator("hasnt", 3, true);
    this.RegisterBinaryOperator("^", 3);
    this.RegisterBinaryOperator("+", 4);
    this.RegisterBinaryOperator("-", 5);
    this.RegisterBinaryOperator("*", 6);
    this.RegisterBinaryOperator("/", 7);
    this.RegisterBinaryOperator("%", 8);
    this.RegisterBinaryOperator("mod", 8, true);
  }

  private void RegisterBinaryOperator(string op, int precedence, bool requireWhitespace = false)
  {
    this._binaryOperators.Add(new InkParser.InfixOperator(op, precedence, requireWhitespace));
    this._maxBinaryOpLength = Math.Max(this._maxBinaryOpLength, op.Length);
  }

  protected object IncludeStatement()
  {
    this.Whitespace();
    if (this.ParseString("INCLUDE") == null)
      return (object) null;
    this.Whitespace();
    string str1 = ((string) this.Expect((StringParser.ParseRule) (() => (object) this.ParseUntilCharactersFromString("\n\r")), "filename for include statement")).TrimEnd(' ', '\t');
    string fullFilename = this._rootParser._fileHandler.ResolveInkFilename(str1);
    if (this.FilenameIsAlreadyOpen(fullFilename))
    {
      this.Error($"Recursive INCLUDE detected: '{fullFilename}' is already open.");
      this.ParseUntilCharactersFromString("\r\n");
      return (object) new IncludedFile((Ink.Parsed.Story) null);
    }
    this.AddOpenFilename(fullFilename);
    Ink.Parsed.Story includedStory = (Ink.Parsed.Story) null;
    string str2 = (string) null;
    try
    {
      str2 = this._rootParser._fileHandler.LoadInkFileContents(fullFilename);
    }
    catch
    {
      this.Error($"Failed to load: '{str1}'");
    }
    if (str2 != null)
      includedStory = new InkParser(str2, str1, this._externalErrorHandler, this._rootParser).Parse();
    this.RemoveOpenFilename(fullFilename);
    return (object) new IncludedFile(includedStory);
  }

  private bool FilenameIsAlreadyOpen(string fullFilename)
  {
    return this._rootParser._openFilenames.Contains(fullFilename);
  }

  private void AddOpenFilename(string fullFilename)
  {
    this._rootParser._openFilenames.Add(fullFilename);
  }

  private void RemoveOpenFilename(string fullFilename)
  {
    this._rootParser._openFilenames.Remove(fullFilename);
  }

  protected Knot KnotDefinition()
  {
    InkParser.FlowDecl flowDecl = this.Parse<InkParser.FlowDecl>(new StringParser.SpecificParseRule<InkParser.FlowDecl>(this.KnotDeclaration));
    if (flowDecl == null)
      return (Knot) null;
    this.Expect(new StringParser.ParseRule(this.EndOfLine), "end of line after knot name definition", new StringParser.ParseRule(this.SkipToNextLine));
    List<Ink.Parsed.Object> topLevelObjects = this.Expect((StringParser.ParseRule) (() => (object) this.StatementsAtLevel(InkParser.StatementLevel.Knot)), "at least one line within the knot", new StringParser.ParseRule(this.KnotStitchNoContentRecoveryRule)) as List<Ink.Parsed.Object>;
    return new Knot(flowDecl.name, topLevelObjects, flowDecl.arguments, flowDecl.isFunction);
  }

  protected InkParser.FlowDecl KnotDeclaration()
  {
    this.Whitespace();
    if (this.KnotTitleEquals() == null)
      return (InkParser.FlowDecl) null;
    this.Whitespace();
    Ink.Parsed.Identifier identifier1 = this.Parse<Ink.Parsed.Identifier>(new StringParser.SpecificParseRule<Ink.Parsed.Identifier>(this.IdentifierWithMetadata));
    bool flag = identifier1?.name == "function";
    Ink.Parsed.Identifier identifier2;
    if (flag)
    {
      this.Expect(new StringParser.ParseRule(this.Whitespace), "whitespace after the 'function' keyword");
      identifier2 = this.Parse<Ink.Parsed.Identifier>(new StringParser.SpecificParseRule<Ink.Parsed.Identifier>(this.IdentifierWithMetadata));
    }
    else
      identifier2 = identifier1;
    if (identifier2 == null)
    {
      this.Error("Expected the name of the " + (flag ? "function" : "knot"));
      identifier2 = new Ink.Parsed.Identifier() { name = "" };
    }
    this.Whitespace();
    List<FlowBase.Argument> objList = this.Parse<List<FlowBase.Argument>>(new StringParser.SpecificParseRule<List<FlowBase.Argument>>(this.BracketedKnotDeclArguments));
    this.Whitespace();
    this.Parse<string>(new StringParser.SpecificParseRule<string>(this.KnotTitleEquals));
    return new InkParser.FlowDecl()
    {
      name = identifier2,
      arguments = objList,
      isFunction = flag
    };
  }

  protected string KnotTitleEquals()
  {
    string charactersFromString = this.ParseCharactersFromString("=");
    return charactersFromString == null || charactersFromString.Length <= 1 ? (string) null : charactersFromString;
  }

  protected object StitchDefinition()
  {
    InkParser.FlowDecl flowDecl = this.Parse<InkParser.FlowDecl>(new StringParser.SpecificParseRule<InkParser.FlowDecl>(this.StitchDeclaration));
    if (flowDecl == null)
      return (object) null;
    this.Expect(new StringParser.ParseRule(this.EndOfLine), "end of line after stitch name", new StringParser.ParseRule(this.SkipToNextLine));
    List<Ink.Parsed.Object> topLevelObjects = this.Expect((StringParser.ParseRule) (() => (object) this.StatementsAtLevel(InkParser.StatementLevel.Stitch)), "at least one line within the stitch", new StringParser.ParseRule(this.KnotStitchNoContentRecoveryRule)) as List<Ink.Parsed.Object>;
    return (object) new Stitch(flowDecl.name, topLevelObjects, flowDecl.arguments, flowDecl.isFunction);
  }

  protected InkParser.FlowDecl StitchDeclaration()
  {
    this.Whitespace();
    if (this.ParseString("=") == null)
      return (InkParser.FlowDecl) null;
    if (this.ParseString("=") != null)
      return (InkParser.FlowDecl) null;
    this.Whitespace();
    bool flag = this.ParseString("function") != null;
    if (flag)
      this.Whitespace();
    Ink.Parsed.Identifier identifier = this.Parse<Ink.Parsed.Identifier>(new StringParser.SpecificParseRule<Ink.Parsed.Identifier>(this.IdentifierWithMetadata));
    if (identifier == null)
      return (InkParser.FlowDecl) null;
    this.Whitespace();
    List<FlowBase.Argument> objList = this.Parse<List<FlowBase.Argument>>(new StringParser.SpecificParseRule<List<FlowBase.Argument>>(this.BracketedKnotDeclArguments));
    this.Whitespace();
    return new InkParser.FlowDecl()
    {
      name = identifier,
      arguments = objList,
      isFunction = flag
    };
  }

  protected object KnotStitchNoContentRecoveryRule()
  {
    this.ParseUntil(new StringParser.ParseRule(this.KnotDeclaration), new CharacterSet("="));
    return (object) new List<Ink.Parsed.Object>()
    {
      (Ink.Parsed.Object) new Ink.Parsed.Text("<ERROR IN FLOW>")
    };
  }

  protected List<FlowBase.Argument> BracketedKnotDeclArguments()
  {
    if (this.ParseString("(") == null)
      return (List<FlowBase.Argument>) null;
    List<FlowBase.Argument> objList = this.Interleave<FlowBase.Argument>(this.Spaced(new StringParser.ParseRule(this.FlowDeclArgument)), this.Exclude(this.String(",")));
    this.Expect(this.String(")"), "closing ')' for parameter list");
    if (objList == null)
      objList = new List<FlowBase.Argument>();
    return objList;
  }

  protected FlowBase.Argument FlowDeclArgument()
  {
    Ink.Parsed.Identifier identifier1 = this.Parse<Ink.Parsed.Identifier>(new StringParser.SpecificParseRule<Ink.Parsed.Identifier>(this.IdentifierWithMetadata));
    this.Whitespace();
    string divertArrow = this.ParseDivertArrow();
    this.Whitespace();
    Ink.Parsed.Identifier identifier2 = this.Parse<Ink.Parsed.Identifier>(new StringParser.SpecificParseRule<Ink.Parsed.Identifier>(this.IdentifierWithMetadata));
    if (identifier1 == null && identifier2 == null)
      return (FlowBase.Argument) null;
    FlowBase.Argument obj = new FlowBase.Argument();
    if (divertArrow != null)
      obj.isDivertTarget = true;
    if (identifier1 != null && identifier1.name == "ref")
    {
      if (identifier2 == null)
        this.Error("Expected an parameter name after 'ref'");
      obj.identifier = identifier2;
      obj.isByReference = true;
    }
    else
    {
      obj.identifier = !obj.isDivertTarget ? identifier1 : identifier2;
      if (obj.identifier == null)
        this.Error("Expected an parameter name");
      obj.isByReference = false;
    }
    return obj;
  }

  protected Ink.Parsed.ExternalDeclaration ExternalDeclaration()
  {
    this.Whitespace();
    Ink.Parsed.Identifier identifier1 = this.Parse<Ink.Parsed.Identifier>(new StringParser.SpecificParseRule<Ink.Parsed.Identifier>(this.IdentifierWithMetadata));
    if (identifier1 == null || identifier1.name != "EXTERNAL")
      return (Ink.Parsed.ExternalDeclaration) null;
    this.Whitespace();
    if (!(this.Expect(new StringParser.ParseRule(this.IdentifierWithMetadata), "name of external function") is Ink.Parsed.Identifier identifier2))
      identifier2 = new Ink.Parsed.Identifier();
    Ink.Parsed.Identifier identifier3 = identifier2;
    this.Whitespace();
    if (!(this.Expect(new StringParser.ParseRule(this.BracketedKnotDeclArguments), $"declaration of arguments for EXTERNAL, even if empty, i.e. 'EXTERNAL {identifier3?.ToString()}()'") is List<FlowBase.Argument> source))
      source = new List<FlowBase.Argument>();
    List<string> list = source.Select<FlowBase.Argument, string>((Func<FlowBase.Argument, string>) (arg => arg.identifier?.name)).ToList<string>();
    return new Ink.Parsed.ExternalDeclaration(identifier3, list);
  }

  protected Ink.Parsed.Object LogicLine()
  {
    this.Whitespace();
    if (this.ParseString("~") == null)
      return (Ink.Parsed.Object) null;
    this.Whitespace();
    Ink.Parsed.Object @object = this.Expect((StringParser.ParseRule) (() => this.OneOf(new StringParser.ParseRule(this.ReturnStatement), new StringParser.ParseRule(this.TempDeclarationOrAssignment), new StringParser.ParseRule(this.Expression))), "expression after '~'", new StringParser.ParseRule(this.SkipToNextLine)) as Ink.Parsed.Object;
    if (@object == (Ink.Parsed.Object) null)
      return (Ink.Parsed.Object) new ContentList();
    if (@object is Ink.Parsed.Expression && !(@object is FunctionCall) && !(@object is IncDecExpression))
    {
      Ink.Parsed.VariableReference variableReference = @object as Ink.Parsed.VariableReference;
      if ((bool) (Ink.Parsed.Object) variableReference && variableReference.name == "include")
        this.Error("'~ include' is no longer the correct syntax - please use 'INCLUDE your_filename.ink', without the tilda, and in block capitals.");
      else
        this.Error("Logic following a '~' can't be that type of expression. It can only be something like:\n\t~ return\n\t~ var x = blah\n\t~ x++\n\t~ myFunction()");
    }
    FunctionCall functionCall = @object as FunctionCall;
    if ((bool) (Ink.Parsed.Object) functionCall)
      functionCall.shouldPopReturnedValue = true;
    if ((Ink.Parsed.Object) @object.Find<FunctionCall>() != (Ink.Parsed.Object) null)
      @object = (Ink.Parsed.Object) new ContentList(new Ink.Parsed.Object[2]
      {
        @object,
        (Ink.Parsed.Object) new Ink.Parsed.Text("\n")
      });
    this.Expect(new StringParser.ParseRule(this.EndOfLine), "end of line", new StringParser.ParseRule(this.SkipToNextLine));
    return @object;
  }

  protected Ink.Parsed.Object VariableDeclaration()
  {
    this.Whitespace();
    if (this.Parse<string>(new StringParser.SpecificParseRule<string>(this.Identifier)) != "VAR")
      return (Ink.Parsed.Object) null;
    this.Whitespace();
    Ink.Parsed.Identifier identifier = this.Expect(new StringParser.ParseRule(this.IdentifierWithMetadata), "variable name") as Ink.Parsed.Identifier;
    this.Whitespace();
    this.Expect(this.String("="), "the '=' for an assignment of a value, e.g. '= 5' (initial values are mandatory)");
    this.Whitespace();
    Ink.Parsed.Expression assignedExpression = this.Expect(new StringParser.ParseRule(this.Expression), "initial value for ") as Ink.Parsed.Expression;
    if (!(bool) (Ink.Parsed.Object) assignedExpression)
      return (Ink.Parsed.Object) null;
    switch (assignedExpression)
    {
      case Ink.Parsed.Number _:
      case StringExpression _:
      case DivertTarget _:
      case Ink.Parsed.VariableReference _:
      case List _:
label_5:
        if (this.Parse<string>(new StringParser.SpecificParseRule<string>(this.ListElementDefinitionSeparator)) != null)
          this.Error("Unexpected ','. If you're trying to declare a new list, use the LIST keyword, not VAR");
        else if (assignedExpression is StringExpression && !(assignedExpression as StringExpression).isSingleString)
          this.Error("Constant strings cannot contain any logic.");
        return (Ink.Parsed.Object) new Ink.Parsed.VariableAssignment(identifier, assignedExpression)
        {
          isGlobalDeclaration = true
        };
      default:
        this.Error("initial value for a variable must be a number, constant, list or divert target");
        goto label_5;
    }
  }

  protected Ink.Parsed.VariableAssignment ListDeclaration()
  {
    this.Whitespace();
    if (this.Parse<string>(new StringParser.SpecificParseRule<string>(this.Identifier)) != "LIST")
      return (Ink.Parsed.VariableAssignment) null;
    this.Whitespace();
    Ink.Parsed.Identifier identifier = this.Expect(new StringParser.ParseRule(this.IdentifierWithMetadata), "list name") as Ink.Parsed.Identifier;
    this.Whitespace();
    this.Expect(this.String("="), "the '=' for an assignment of the list definition");
    this.Whitespace();
    Ink.Parsed.ListDefinition listDef = this.Expect(new StringParser.ParseRule(this.ListDefinition), "list item names") as Ink.Parsed.ListDefinition;
    if (!(bool) (Ink.Parsed.Object) listDef)
      return (Ink.Parsed.VariableAssignment) null;
    listDef.identifier = identifier;
    return new Ink.Parsed.VariableAssignment(identifier, listDef);
  }

  protected Ink.Parsed.ListDefinition ListDefinition()
  {
    this.AnyWhitespace();
    List<Ink.Parsed.ListElementDefinition> elements = this.SeparatedList<Ink.Parsed.ListElementDefinition>(new StringParser.SpecificParseRule<Ink.Parsed.ListElementDefinition>(this.ListElementDefinition), new StringParser.ParseRule(this.ListElementDefinitionSeparator));
    return elements == null ? (Ink.Parsed.ListDefinition) null : new Ink.Parsed.ListDefinition(elements);
  }

  protected string ListElementDefinitionSeparator()
  {
    this.AnyWhitespace();
    if (this.ParseString(",") == null)
      return (string) null;
    this.AnyWhitespace();
    return ",";
  }

  protected Ink.Parsed.ListElementDefinition ListElementDefinition()
  {
    bool inInitialList = this.ParseString("(") != null;
    bool flag = inInitialList;
    this.Whitespace();
    Ink.Parsed.Identifier identifier = this.Parse<Ink.Parsed.Identifier>(new StringParser.SpecificParseRule<Ink.Parsed.Identifier>(this.IdentifierWithMetadata));
    if (identifier == null)
      return (Ink.Parsed.ListElementDefinition) null;
    this.Whitespace();
    if (inInitialList && this.ParseString(")") != null)
    {
      flag = false;
      this.Whitespace();
    }
    int? explicitValue = new int?();
    if (this.ParseString("=") != null)
    {
      this.Whitespace();
      Ink.Parsed.Number number = this.Expect(new StringParser.ParseRule(this.ExpressionInt), "value to be assigned to list item") as Ink.Parsed.Number;
      if ((Ink.Parsed.Object) number != (Ink.Parsed.Object) null)
        explicitValue = new int?((int) number.value);
      if (flag)
      {
        this.Whitespace();
        if (this.ParseString(")") != null)
          flag = false;
      }
    }
    if (flag)
      this.Error("Expected closing ')'");
    return new Ink.Parsed.ListElementDefinition(identifier, inInitialList, explicitValue);
  }

  protected Ink.Parsed.Object ConstDeclaration()
  {
    this.Whitespace();
    if (this.Parse<string>(new StringParser.SpecificParseRule<string>(this.Identifier)) != "CONST")
      return (Ink.Parsed.Object) null;
    this.Whitespace();
    Ink.Parsed.Identifier name = this.Expect(new StringParser.ParseRule(this.IdentifierWithMetadata), "constant name") as Ink.Parsed.Identifier;
    this.Whitespace();
    this.Expect(this.String("="), "the '=' for an assignment of a value, e.g. '= 5' (initial values are mandatory)");
    this.Whitespace();
    Ink.Parsed.Expression expression = this.Expect(new StringParser.ParseRule(this.Expression), "initial value for ") as Ink.Parsed.Expression;
    switch (expression)
    {
      case Ink.Parsed.Number _:
      case DivertTarget _:
      case StringExpression _:
        if (expression is StringExpression && !(expression as StringExpression).isSingleString)
        {
          this.Error("Constant strings cannot contain any logic.");
          break;
        }
        break;
      default:
        this.Error("initial value for a constant must be a number or divert target");
        break;
    }
    Ink.Parsed.Expression assignedExpression = expression;
    return (Ink.Parsed.Object) new ConstantDeclaration(name, assignedExpression);
  }

  protected Ink.Parsed.Object InlineLogicOrGlue()
  {
    return (Ink.Parsed.Object) this.OneOf(new StringParser.ParseRule(this.InlineLogic), new StringParser.ParseRule(this.Glue));
  }

  protected Ink.Parsed.Glue Glue()
  {
    return this.ParseString("<>") != null ? new Ink.Parsed.Glue(new Ink.Runtime.Glue()) : (Ink.Parsed.Glue) null;
  }

  protected Ink.Parsed.Object InlineLogic()
  {
    if (this.ParseString("{") == null)
      return (Ink.Parsed.Object) null;
    this.Whitespace();
    Ink.Parsed.Object expr = (Ink.Parsed.Object) this.Expect(new StringParser.ParseRule(this.InnerLogic), "some kind of logic, conditional or sequence within braces: { ... }");
    if (expr == (Ink.Parsed.Object) null)
      return (Ink.Parsed.Object) null;
    this.DisallowIncrement(expr);
    ContentList contentList = expr as ContentList;
    if (!(bool) (Ink.Parsed.Object) contentList)
      contentList = new ContentList(new Ink.Parsed.Object[1]{ expr });
    this.Whitespace();
    this.Expect(this.String("}"), "closing brace '}' for inline logic");
    return (Ink.Parsed.Object) contentList;
  }

  protected Ink.Parsed.Object InnerLogic()
  {
    this.Whitespace();
    SequenceType? nullable = (SequenceType?) this.ParseObject(new StringParser.ParseRule(this.SequenceTypeAnnotation));
    if (nullable.HasValue)
    {
      List<ContentList> elementContentLists = (List<ContentList>) this.Expect(new StringParser.ParseRule(this.InnerSequenceObjects), "sequence elements (for cycle/stoping etc)");
      return elementContentLists == null ? (Ink.Parsed.Object) null : (Ink.Parsed.Object) new Sequence(elementContentLists, nullable.Value);
    }
    Ink.Parsed.Expression initialQueryExpression = this.Parse<Ink.Parsed.Expression>(new StringParser.SpecificParseRule<Ink.Parsed.Expression>(this.ConditionExpression));
    if ((bool) (Ink.Parsed.Object) initialQueryExpression)
      return (Ink.Parsed.Object) this.Expect((StringParser.ParseRule) (() => (object) this.InnerConditionalContent(initialQueryExpression)), "conditional content following query");
    StringParser.ParseRule[] parseRuleArray = new StringParser.ParseRule[3]
    {
      new StringParser.ParseRule(this.InnerConditionalContent),
      new StringParser.ParseRule(this.InnerSequence),
      new StringParser.ParseRule(this.InnerExpression)
    };
    foreach (StringParser.ParseRule rule in parseRuleArray)
    {
      int expectedRuleId = this.BeginRule();
      Ink.Parsed.Object result = this.ParseObject(rule) as Ink.Parsed.Object;
      if ((bool) result)
      {
        if (this.Peek(this.Spaced(this.String("}"))) != null)
          return (Ink.Parsed.Object) this.SucceedRule(expectedRuleId, (object) result);
        this.FailRule(expectedRuleId);
      }
      else
        this.FailRule(expectedRuleId);
    }
    return (Ink.Parsed.Object) null;
  }

  protected Ink.Parsed.Object InnerExpression()
  {
    Ink.Parsed.Expression expression = this.Parse<Ink.Parsed.Expression>(new StringParser.SpecificParseRule<Ink.Parsed.Expression>(this.Expression));
    if ((bool) (Ink.Parsed.Object) expression)
      expression.outputWhenComplete = true;
    return (Ink.Parsed.Object) expression;
  }

  protected Ink.Parsed.Identifier IdentifierWithMetadata()
  {
    string str = this.Identifier();
    if (str == null)
      return (Ink.Parsed.Identifier) null;
    return new Ink.Parsed.Identifier()
    {
      name = str,
      debugMetadata = (DebugMetadata) null
    };
  }

  protected string Identifier()
  {
    string charactersFromCharSet = this.ParseCharactersFromCharSet(this.identifierCharSet);
    if (charactersFromCharSet == null)
      return (string) null;
    bool flag = true;
    foreach (char ch in charactersFromCharSet)
    {
      if (ch < '0' || ch > '9')
      {
        flag = false;
        break;
      }
    }
    return flag ? (string) null : charactersFromCharSet;
  }

  private CharacterSet identifierCharSet
  {
    get
    {
      if (this._identifierCharSet == null)
      {
        (this._identifierCharSet = new CharacterSet()).AddRange('A', 'Z').AddRange('a', 'z').AddRange('0', '9').Add('_');
        this.ExtendIdentifierCharacterRanges(this._identifierCharSet);
      }
      return this._identifierCharSet;
    }
  }

  protected Sequence InnerSequence()
  {
    this.Whitespace();
    SequenceType sequenceType = SequenceType.Stopping;
    SequenceType? nullable = (SequenceType?) this.Parse<object>(new StringParser.SpecificParseRule<object>(this.SequenceTypeAnnotation));
    if (nullable.HasValue)
      sequenceType = nullable.Value;
    List<ContentList> elementContentLists = this.Parse<List<ContentList>>(new StringParser.SpecificParseRule<List<ContentList>>(this.InnerSequenceObjects));
    return elementContentLists == null || elementContentLists.Count <= 1 ? (Sequence) null : new Sequence(elementContentLists, sequenceType);
  }

  protected object SequenceTypeAnnotation()
  {
    SequenceType? nullable = (SequenceType?) this.Parse<object>(new StringParser.SpecificParseRule<object>(this.SequenceTypeSymbolAnnotation));
    if (!nullable.HasValue)
      nullable = (SequenceType?) this.Parse<object>(new StringParser.SpecificParseRule<object>(this.SequenceTypeWordAnnotation));
    if (!nullable.HasValue)
      return (object) null;
    switch (nullable.Value)
    {
      case SequenceType.Stopping:
      case SequenceType.Cycle:
      case SequenceType.Shuffle:
      case SequenceType.Stopping | SequenceType.Shuffle:
      case SequenceType.Once:
      case SequenceType.Shuffle | SequenceType.Once:
        return (object) nullable;
      default:
        this.Error("Sequence type combination not supported: " + nullable.Value.ToString());
        return (object) SequenceType.Stopping;
    }
  }

  protected object SequenceTypeSymbolAnnotation()
  {
    if (this._sequenceTypeSymbols == null)
      this._sequenceTypeSymbols = new CharacterSet("!&~$ ");
    SequenceType sequenceType = (SequenceType) 0;
    string charactersFromCharSet = this.ParseCharactersFromCharSet(this._sequenceTypeSymbols);
    if (charactersFromCharSet == null)
      return (object) null;
    foreach (char ch in charactersFromCharSet)
    {
      switch (ch)
      {
        case '!':
          sequenceType |= SequenceType.Once;
          break;
        case '$':
          sequenceType |= SequenceType.Stopping;
          break;
        case '&':
          sequenceType |= SequenceType.Cycle;
          break;
        case '~':
          sequenceType |= SequenceType.Shuffle;
          break;
      }
    }
    return sequenceType == (SequenceType) 0 ? (object) null : (object) sequenceType;
  }

  protected object SequenceTypeWordAnnotation()
  {
    List<SequenceType?> nullableList = this.Interleave<SequenceType?>(new StringParser.ParseRule(this.SequenceTypeSingleWord), this.Exclude(new StringParser.ParseRule(this.Whitespace)));
    if (nullableList == null || nullableList.Count == 0)
      return (object) null;
    if (this.ParseString(":") == null)
      return (object) null;
    SequenceType sequenceType = (SequenceType) 0;
    foreach (SequenceType? nullable in nullableList)
      sequenceType |= nullable.Value;
    return (object) sequenceType;
  }

  protected object SequenceTypeSingleWord()
  {
    SequenceType? nullable = new SequenceType?();
    Ink.Parsed.Identifier identifier = this.Parse<Ink.Parsed.Identifier>(new StringParser.SpecificParseRule<Ink.Parsed.Identifier>(this.IdentifierWithMetadata));
    if (identifier != null)
    {
      switch (identifier.name)
      {
        case "once":
          nullable = new SequenceType?(SequenceType.Once);
          break;
        case "cycle":
          nullable = new SequenceType?(SequenceType.Cycle);
          break;
        case "shuffle":
          nullable = new SequenceType?(SequenceType.Shuffle);
          break;
        case "stopping":
          nullable = new SequenceType?(SequenceType.Stopping);
          break;
      }
    }
    return !nullable.HasValue ? (object) null : (object) nullable;
  }

  protected List<ContentList> InnerSequenceObjects()
  {
    return (this.Parse<object>(new StringParser.SpecificParseRule<object>(this.Newline)) != null ? 1 : 0) == 0 ? this.Parse<List<ContentList>>(new StringParser.SpecificParseRule<List<ContentList>>(this.InnerInlineSequenceObjects)) : this.Parse<List<ContentList>>(new StringParser.SpecificParseRule<List<ContentList>>(this.InnerMultilineSequenceObjects));
  }

  protected List<ContentList> InnerInlineSequenceObjects()
  {
    List<object> objectList = this.Interleave<object>(this.Optional(new StringParser.ParseRule(this.MixedTextAndLogic)), this.String("|"), flatten: false);
    if (objectList == null)
      return (List<ContentList>) null;
    List<ContentList> contentListList = new List<ContentList>();
    bool flag = false;
    foreach (object obj in objectList)
    {
      if (obj as string == "|")
      {
        if (!flag)
          contentListList.Add(new ContentList());
        flag = false;
      }
      else
      {
        if (!(obj is List<Ink.Parsed.Object> objects))
          this.Error($"Expected content, but got {obj?.ToString()} (this is an ink compiler bug!)");
        else
          contentListList.Add(new ContentList(objects));
        flag = true;
      }
    }
    if (!flag)
      contentListList.Add(new ContentList());
    return contentListList;
  }

  protected List<ContentList> InnerMultilineSequenceObjects()
  {
    this.MultilineWhitespace();
    List<object> source = this.OneOrMore(new StringParser.ParseRule(this.SingleMultilineSequenceElement));
    return source == null ? (List<ContentList>) null : source.Cast<ContentList>().ToList<ContentList>();
  }

  protected ContentList SingleMultilineSequenceElement()
  {
    this.Whitespace();
    if (this.ParseString("->") != null)
      return (ContentList) null;
    if (this.ParseString("-") == null)
      return (ContentList) null;
    this.Whitespace();
    List<Ink.Parsed.Object> objects = this.StatementsAtLevel(InkParser.StatementLevel.InnerBlock);
    if (objects == null)
      this.MultilineWhitespace();
    else
      objects.Insert(0, (Ink.Parsed.Object) new Ink.Parsed.Text("\n"));
    return new ContentList(objects);
  }

  protected List<Ink.Parsed.Object> StatementsAtLevel(InkParser.StatementLevel level)
  {
    if (level == InkParser.StatementLevel.InnerBlock && this.Parse<object>(new StringParser.SpecificParseRule<object>(this.GatherDashes)) != null)
      this.Error("You can't use a gather (the dashes) within the { curly braces } context. For multi-line sequences and conditions, you should only use one dash.");
    return this.Interleave<Ink.Parsed.Object>(this.Optional(new StringParser.ParseRule(this.MultilineWhitespace)), (StringParser.ParseRule) (() => this.StatementAtLevel(level)), (StringParser.ParseRule) (() => this.StatementsBreakForLevel(level)));
  }

  protected object StatementAtLevel(InkParser.StatementLevel level)
  {
    object obj = this.OneOf(this._statementRulesAtLevel[(int) level]);
    if (level == InkParser.StatementLevel.Top && obj is Return)
      this.Error("should not have return statement outside of a knot");
    return obj;
  }

  protected object StatementsBreakForLevel(InkParser.StatementLevel level)
  {
    this.Whitespace();
    return this.OneOf(this._statementBreakRulesAtLevel[(int) level]) ?? (object) null;
  }

  private void GenerateStatementLevelRules()
  {
    List<InkParser.StatementLevel> list = Enum.GetValues(typeof (InkParser.StatementLevel)).Cast<InkParser.StatementLevel>().ToList<InkParser.StatementLevel>();
    this._statementRulesAtLevel = new StringParser.ParseRule[list.Count][];
    this._statementBreakRulesAtLevel = new StringParser.ParseRule[list.Count][];
    foreach (InkParser.StatementLevel index in list)
    {
      List<StringParser.ParseRule> parseRuleList1 = new List<StringParser.ParseRule>();
      List<StringParser.ParseRule> parseRuleList2 = new List<StringParser.ParseRule>();
      parseRuleList1.Add(this.Line(new StringParser.ParseRule(this.MultiDivert)));
      if (index >= InkParser.StatementLevel.Top)
        parseRuleList1.Add(new StringParser.ParseRule(this.KnotDefinition));
      parseRuleList1.Add(this.Line(new StringParser.ParseRule(this.Choice)));
      parseRuleList1.Add(this.Line(new StringParser.ParseRule(this.AuthorWarning)));
      if (index > InkParser.StatementLevel.InnerBlock)
        parseRuleList1.Add(new StringParser.ParseRule(this.Gather));
      if (index >= InkParser.StatementLevel.Knot)
        parseRuleList1.Add(new StringParser.ParseRule(this.StitchDefinition));
      parseRuleList1.Add(this.Line(new StringParser.ParseRule(this.ListDeclaration)));
      parseRuleList1.Add(this.Line(new StringParser.ParseRule(this.VariableDeclaration)));
      parseRuleList1.Add(this.Line(new StringParser.ParseRule(this.ConstDeclaration)));
      parseRuleList1.Add(this.Line(new StringParser.ParseRule(this.ExternalDeclaration)));
      parseRuleList1.Add(this.Line(new StringParser.ParseRule(this.IncludeStatement)));
      parseRuleList1.Add(new StringParser.ParseRule(this.LogicLine));
      parseRuleList1.Add(new StringParser.ParseRule(this.LineOfMixedTextAndLogic));
      if (index <= InkParser.StatementLevel.Knot)
        parseRuleList2.Add(new StringParser.ParseRule(this.KnotDeclaration));
      if (index <= InkParser.StatementLevel.Stitch)
        parseRuleList2.Add(new StringParser.ParseRule(this.StitchDeclaration));
      if (index <= InkParser.StatementLevel.InnerBlock)
      {
        parseRuleList2.Add(new StringParser.ParseRule(this.ParseDashNotArrow));
        parseRuleList2.Add(this.String("}"));
      }
      this._statementRulesAtLevel[(int) index] = parseRuleList1.ToArray();
      this._statementBreakRulesAtLevel[(int) index] = parseRuleList2.ToArray();
    }
  }

  protected object SkipToNextLine()
  {
    this.ParseUntilCharactersFromString("\n\r");
    this.ParseNewline();
    return (object) StringParser.ParseSuccess;
  }

  protected StringParser.ParseRule Line(StringParser.ParseRule inlineRule)
  {
    return (StringParser.ParseRule) (() =>
    {
      object obj = this.ParseObject(inlineRule);
      if (obj == null)
        return (object) null;
      this.Expect(new StringParser.ParseRule(this.EndOfLine), "end of line", new StringParser.ParseRule(this.SkipToNextLine));
      return obj;
    });
  }

  protected Ink.Parsed.Tag Tag()
  {
    this.Whitespace();
    if (this.ParseString("#") == null)
      return (Ink.Parsed.Tag) null;
    this.Whitespace();
    StringBuilder stringBuilder = new StringBuilder();
    while (true)
    {
      char singleCharacter;
      do
      {
        string charactersFromCharSet = this.ParseUntilCharactersFromCharSet(this._endOfTagCharSet);
        stringBuilder.Append(charactersFromCharSet);
        if (this.ParseString("\\") != null)
          singleCharacter = this.ParseSingleCharacter();
        else
          goto label_6;
      }
      while (singleCharacter == char.MinValue);
      stringBuilder.Append(singleCharacter);
    }
label_6:
    return new Ink.Parsed.Tag(new Ink.Runtime.Tag(stringBuilder.ToString().Trim()));
  }

  protected List<Ink.Parsed.Tag> Tags()
  {
    List<object> source = this.OneOrMore(new StringParser.ParseRule(this.Tag));
    return source == null ? (List<Ink.Parsed.Tag>) null : source.Cast<Ink.Parsed.Tag>().ToList<Ink.Parsed.Tag>();
  }

  protected object EndOfLine()
  {
    return this.OneOf(new StringParser.ParseRule(this.Newline), new StringParser.ParseRule(this.EndOfFile));
  }

  protected object Newline()
  {
    this.Whitespace();
    return this.ParseNewline() == null ? (object) null : (object) StringParser.ParseSuccess;
  }

  protected object EndOfFile()
  {
    this.Whitespace();
    return !this.endOfInput ? (object) null : (object) StringParser.ParseSuccess;
  }

  protected object MultilineWhitespace()
  {
    List<object> objectList = this.OneOrMore(new StringParser.ParseRule(this.Newline));
    if (objectList == null)
      return (object) null;
    return objectList.Count >= 1 ? (object) StringParser.ParseSuccess : (object) null;
  }

  protected object Whitespace()
  {
    return this.ParseCharactersFromCharSet(this._inlineWhitespaceChars) != null ? (object) StringParser.ParseSuccess : (object) null;
  }

  protected StringParser.ParseRule Spaced(StringParser.ParseRule rule)
  {
    return (StringParser.ParseRule) (() =>
    {
      this.Whitespace();
      object obj = this.ParseObject(rule);
      if (obj == null)
        return (object) null;
      this.Whitespace();
      return obj;
    });
  }

  protected object AnyWhitespace()
  {
    bool flag = false;
    while (true)
    {
      if (this.OneOf(new StringParser.ParseRule(this.Whitespace), new StringParser.ParseRule(this.MultilineWhitespace)) != null)
        flag = true;
      else
        break;
    }
    return !flag ? (object) null : (object) StringParser.ParseSuccess;
  }

  protected StringParser.ParseRule MultiSpaced(StringParser.ParseRule rule)
  {
    return (StringParser.ParseRule) (() =>
    {
      this.AnyWhitespace();
      object obj = this.ParseObject(rule);
      if (obj == null)
        return (object) null;
      this.AnyWhitespace();
      return obj;
    });
  }

  protected enum CustomFlags
  {
    ParsingString = 1,
  }

  protected class InfixOperator
  {
    public string type;
    public int precedence;
    public bool requireWhitespace;

    public InfixOperator(string type, int precedence, bool requireWhitespace)
    {
      this.type = type;
      this.precedence = precedence;
      this.requireWhitespace = requireWhitespace;
    }

    public override string ToString() => this.type;
  }

  protected class NameWithMetadata
  {
    public string name;
    public DebugMetadata metadata;
  }

  protected class FlowDecl
  {
    public Ink.Parsed.Identifier name;
    public List<FlowBase.Argument> arguments;
    public bool isFunction;
  }

  protected enum StatementLevel
  {
    InnerBlock,
    Stitch,
    Knot,
    Top,
  }
}
