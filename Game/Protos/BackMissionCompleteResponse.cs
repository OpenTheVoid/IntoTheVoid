// Decompiled with JetBrains decompiler
// Type: Protos.BackMissionCompleteResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BackMissionCompleteResponse : 
  IMessage<BackMissionCompleteResponse>,
  IMessage,
  IEquatable<BackMissionCompleteResponse>,
  IDeepCloneable<BackMissionCompleteResponse>
{
  private static readonly MessageParser<BackMissionCompleteResponse> _parser = new MessageParser<BackMissionCompleteResponse>((Func<BackMissionCompleteResponse>) (() => new BackMissionCompleteResponse()));
  private UnknownFieldSet _unknownFields;
  public const int BackMissionInfoFieldNumber = 1;
  private BackMissionInfo backMissionInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<BackMissionCompleteResponse> Parser
  {
    get => BackMissionCompleteResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => BackReflection.Descriptor.MessageTypes[8];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BackMissionCompleteResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public BackMissionCompleteResponse()
  {
  }

  [DebuggerNonUserCode]
  public BackMissionCompleteResponse(BackMissionCompleteResponse other)
    : this()
  {
    this.backMissionInfo_ = other.backMissionInfo_ != null ? other.backMissionInfo_.Clone() : (BackMissionInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BackMissionCompleteResponse Clone() => new BackMissionCompleteResponse(this);

  [DebuggerNonUserCode]
  public BackMissionInfo BackMissionInfo
  {
    get => this.backMissionInfo_;
    set => this.backMissionInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BackMissionCompleteResponse);

  [DebuggerNonUserCode]
  public bool Equals(BackMissionCompleteResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.BackMissionInfo, (object) other.BackMissionInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.backMissionInfo_ != null)
      hashCode ^= this.BackMissionInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.backMissionInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.BackMissionInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.backMissionInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.BackMissionInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BackMissionCompleteResponse other)
  {
    if (other == null)
      return;
    if (other.backMissionInfo_ != null)
    {
      if (this.backMissionInfo_ == null)
        this.BackMissionInfo = new BackMissionInfo();
      this.BackMissionInfo.MergeFrom(other.BackMissionInfo);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
      {
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      }
      else
      {
        if (this.backMissionInfo_ == null)
          this.BackMissionInfo = new BackMissionInfo();
        input.ReadMessage((IMessage) this.BackMissionInfo);
      }
    }
  }
}
