// Decompiled with JetBrains decompiler
// Type: Protos.MatchTeamEnterLevelResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MatchTeamEnterLevelResponse : 
  IMessage<MatchTeamEnterLevelResponse>,
  IMessage,
  IEquatable<MatchTeamEnterLevelResponse>,
  IDeepCloneable<MatchTeamEnterLevelResponse>
{
  private static readonly MessageParser<MatchTeamEnterLevelResponse> _parser = new MessageParser<MatchTeamEnterLevelResponse>((Func<MatchTeamEnterLevelResponse>) (() => new MatchTeamEnterLevelResponse()));
  private UnknownFieldSet _unknownFields;
  public const int LeveLFieldNumber = 1;
  private int leveL_;

  [DebuggerNonUserCode]
  public static MessageParser<MatchTeamEnterLevelResponse> Parser
  {
    get => MatchTeamEnterLevelResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes[29];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MatchTeamEnterLevelResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public MatchTeamEnterLevelResponse()
  {
  }

  [DebuggerNonUserCode]
  public MatchTeamEnterLevelResponse(MatchTeamEnterLevelResponse other)
    : this()
  {
    this.leveL_ = other.leveL_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MatchTeamEnterLevelResponse Clone() => new MatchTeamEnterLevelResponse(this);

  [DebuggerNonUserCode]
  public int LeveL
  {
    get => this.leveL_;
    set => this.leveL_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MatchTeamEnterLevelResponse);

  [DebuggerNonUserCode]
  public bool Equals(MatchTeamEnterLevelResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.LeveL == other.LeveL && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.LeveL != 0)
      hashCode ^= this.LeveL.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.LeveL != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.LeveL);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.LeveL != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.LeveL);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MatchTeamEnterLevelResponse other)
  {
    if (other == null)
      return;
    if (other.LeveL != 0)
      this.LeveL = other.LeveL;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.LeveL = input.ReadInt32();
    }
  }
}
