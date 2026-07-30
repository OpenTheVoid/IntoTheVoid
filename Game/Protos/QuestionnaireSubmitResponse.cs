// Decompiled with JetBrains decompiler
// Type: Protos.QuestionnaireSubmitResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class QuestionnaireSubmitResponse : 
  IMessage<QuestionnaireSubmitResponse>,
  IMessage,
  IEquatable<QuestionnaireSubmitResponse>,
  IDeepCloneable<QuestionnaireSubmitResponse>
{
  private static readonly MessageParser<QuestionnaireSubmitResponse> _parser = new MessageParser<QuestionnaireSubmitResponse>((Func<QuestionnaireSubmitResponse>) (() => new QuestionnaireSubmitResponse()));
  private UnknownFieldSet _unknownFields;
  public const int QuestionnaireIDFieldNumber = 1;
  private int questionnaireID_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<QuestionnaireSubmitResponse> Parser
  {
    get => QuestionnaireSubmitResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestionnaireReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => QuestionnaireSubmitResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public QuestionnaireSubmitResponse()
  {
  }

  [DebuggerNonUserCode]
  public QuestionnaireSubmitResponse(QuestionnaireSubmitResponse other)
    : this()
  {
    this.questionnaireID_ = other.questionnaireID_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public QuestionnaireSubmitResponse Clone() => new QuestionnaireSubmitResponse(this);

  [DebuggerNonUserCode]
  public int QuestionnaireID
  {
    get => this.questionnaireID_;
    set => this.questionnaireID_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as QuestionnaireSubmitResponse);

  [DebuggerNonUserCode]
  public bool Equals(QuestionnaireSubmitResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestionnaireID == other.QuestionnaireID && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.QuestionnaireID != 0)
      hashCode ^= this.QuestionnaireID.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.QuestionnaireID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.QuestionnaireID);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.QuestionnaireID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.QuestionnaireID);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(QuestionnaireSubmitResponse other)
  {
    if (other == null)
      return;
    if (other.QuestionnaireID != 0)
      this.QuestionnaireID = other.QuestionnaireID;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 8:
          this.QuestionnaireID = input.ReadInt32();
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
