// Decompiled with JetBrains decompiler
// Type: Protos.BroadcastInfoResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BroadcastInfoResponse : 
  IMessage<BroadcastInfoResponse>,
  IMessage,
  IEquatable<BroadcastInfoResponse>,
  IDeepCloneable<BroadcastInfoResponse>
{
  private static readonly MessageParser<BroadcastInfoResponse> _parser = new MessageParser<BroadcastInfoResponse>((Func<BroadcastInfoResponse>) (() => new BroadcastInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ContentFieldNumber = 1;
  private string content_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<BroadcastInfoResponse> Parser => BroadcastInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[183];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BroadcastInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public BroadcastInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public BroadcastInfoResponse(BroadcastInfoResponse other)
    : this()
  {
    this.content_ = other.content_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BroadcastInfoResponse Clone() => new BroadcastInfoResponse(this);

  [DebuggerNonUserCode]
  public string Content
  {
    get => this.content_;
    set => this.content_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BroadcastInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(BroadcastInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Content != other.Content) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Content.Length != 0)
      hashCode ^= this.Content.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Content.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.Content);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Content.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Content);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BroadcastInfoResponse other)
  {
    if (other == null)
      return;
    if (other.Content.Length != 0)
      this.Content = other.Content;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.Content = input.ReadString();
    }
  }
}
