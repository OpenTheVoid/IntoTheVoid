// Decompiled with JetBrains decompiler
// Type: Protos.AlertEventRefreshCheckResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class AlertEventRefreshCheckResponse : 
  IMessage<AlertEventRefreshCheckResponse>,
  IMessage,
  IEquatable<AlertEventRefreshCheckResponse>,
  IDeepCloneable<AlertEventRefreshCheckResponse>
{
  private static readonly MessageParser<AlertEventRefreshCheckResponse> _parser = new MessageParser<AlertEventRefreshCheckResponse>((Func<AlertEventRefreshCheckResponse>) (() => new AlertEventRefreshCheckResponse()));
  private UnknownFieldSet _unknownFields;
  public const int AlertTypeFieldNumber = 1;
  private string alertType_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<AlertEventRefreshCheckResponse> Parser
  {
    get => AlertEventRefreshCheckResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[245];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AlertEventRefreshCheckResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public AlertEventRefreshCheckResponse()
  {
  }

  [DebuggerNonUserCode]
  public AlertEventRefreshCheckResponse(AlertEventRefreshCheckResponse other)
    : this()
  {
    this.alertType_ = other.alertType_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AlertEventRefreshCheckResponse Clone() => new AlertEventRefreshCheckResponse(this);

  [DebuggerNonUserCode]
  public string AlertType
  {
    get => this.alertType_;
    set => this.alertType_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AlertEventRefreshCheckResponse);

  [DebuggerNonUserCode]
  public bool Equals(AlertEventRefreshCheckResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.AlertType != other.AlertType) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.AlertType.Length != 0)
      hashCode ^= this.AlertType.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.AlertType.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.AlertType);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.AlertType.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.AlertType);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AlertEventRefreshCheckResponse other)
  {
    if (other == null)
      return;
    if (other.AlertType.Length != 0)
      this.AlertType = other.AlertType;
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
        this.AlertType = input.ReadString();
    }
  }
}
