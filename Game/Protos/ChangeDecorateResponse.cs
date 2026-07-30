// Decompiled with JetBrains decompiler
// Type: Protos.ChangeDecorateResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ChangeDecorateResponse : 
  IMessage<ChangeDecorateResponse>,
  IMessage,
  IEquatable<ChangeDecorateResponse>,
  IDeepCloneable<ChangeDecorateResponse>
{
  private static readonly MessageParser<ChangeDecorateResponse> _parser = new MessageParser<ChangeDecorateResponse>((Func<ChangeDecorateResponse>) (() => new ChangeDecorateResponse()));
  private UnknownFieldSet _unknownFields;
  public const int InfoFieldNumber = 1;
  private DecorateInfo info_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ChangeDecorateResponse> Parser => ChangeDecorateResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => DecorateReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ChangeDecorateResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ChangeDecorateResponse()
  {
  }

  [DebuggerNonUserCode]
  public ChangeDecorateResponse(ChangeDecorateResponse other)
    : this()
  {
    this.info_ = other.info_ != null ? other.info_.Clone() : (DecorateInfo) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ChangeDecorateResponse Clone() => new ChangeDecorateResponse(this);

  [DebuggerNonUserCode]
  public DecorateInfo Info
  {
    get => this.info_;
    set => this.info_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ChangeDecorateResponse);

  [DebuggerNonUserCode]
  public bool Equals(ChangeDecorateResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Info, (object) other.Info) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.info_ != null)
      hashCode ^= this.Info.GetHashCode();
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
    if (this.info_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Info);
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
    if (this.info_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Info);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ChangeDecorateResponse other)
  {
    if (other == null)
      return;
    if (other.info_ != null)
    {
      if (this.info_ == null)
        this.Info = new DecorateInfo();
      this.Info.MergeFrom(other.Info);
    }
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
        case 10:
          if (this.info_ == null)
            this.Info = new DecorateInfo();
          input.ReadMessage((IMessage) this.Info);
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
