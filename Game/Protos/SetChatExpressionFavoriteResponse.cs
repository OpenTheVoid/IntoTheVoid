// Decompiled with JetBrains decompiler
// Type: Protos.SetChatExpressionFavoriteResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SetChatExpressionFavoriteResponse : 
  IMessage<SetChatExpressionFavoriteResponse>,
  IMessage,
  IEquatable<SetChatExpressionFavoriteResponse>,
  IDeepCloneable<SetChatExpressionFavoriteResponse>
{
  private static readonly MessageParser<SetChatExpressionFavoriteResponse> _parser = new MessageParser<SetChatExpressionFavoriteResponse>((Func<SetChatExpressionFavoriteResponse>) (() => new SetChatExpressionFavoriteResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ExpressionIdFieldNumber = 1;
  private int expressionId_;
  public const int CancelFieldNumber = 2;
  private bool cancel_;

  [DebuggerNonUserCode]
  public static MessageParser<SetChatExpressionFavoriteResponse> Parser
  {
    get => SetChatExpressionFavoriteResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes[17];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetChatExpressionFavoriteResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetChatExpressionFavoriteResponse()
  {
  }

  [DebuggerNonUserCode]
  public SetChatExpressionFavoriteResponse(SetChatExpressionFavoriteResponse other)
    : this()
  {
    this.expressionId_ = other.expressionId_;
    this.cancel_ = other.cancel_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetChatExpressionFavoriteResponse Clone() => new SetChatExpressionFavoriteResponse(this);

  [DebuggerNonUserCode]
  public int ExpressionId
  {
    get => this.expressionId_;
    set => this.expressionId_ = value;
  }

  [DebuggerNonUserCode]
  public bool Cancel
  {
    get => this.cancel_;
    set => this.cancel_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as SetChatExpressionFavoriteResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(SetChatExpressionFavoriteResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ExpressionId == other.ExpressionId && this.Cancel == other.Cancel && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.ExpressionId != 0)
      hashCode ^= this.ExpressionId.GetHashCode();
    if (this.Cancel)
      hashCode ^= this.Cancel.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ExpressionId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ExpressionId);
    }
    if (this.Cancel)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteBool(this.Cancel);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ExpressionId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ExpressionId);
    if (this.Cancel)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetChatExpressionFavoriteResponse other)
  {
    if (other == null)
      return;
    if (other.ExpressionId != 0)
      this.ExpressionId = other.ExpressionId;
    if (other.Cancel)
      this.Cancel = other.Cancel;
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
          this.ExpressionId = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Cancel = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
