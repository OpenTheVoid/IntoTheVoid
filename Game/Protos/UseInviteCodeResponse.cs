// Decompiled with JetBrains decompiler
// Type: Protos.UseInviteCodeResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class UseInviteCodeResponse : 
  IMessage<UseInviteCodeResponse>,
  IMessage,
  IEquatable<UseInviteCodeResponse>,
  IDeepCloneable<UseInviteCodeResponse>
{
  private static readonly MessageParser<UseInviteCodeResponse> _parser = new MessageParser<UseInviteCodeResponse>((Func<UseInviteCodeResponse>) (() => new UseInviteCodeResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ConvenerFieldNumber = 1;
  private string convener_ = "";
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<UseInviteCodeResponse> Parser => UseInviteCodeResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ConveneReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => UseInviteCodeResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public UseInviteCodeResponse()
  {
  }

  [DebuggerNonUserCode]
  public UseInviteCodeResponse(UseInviteCodeResponse other)
    : this()
  {
    this.convener_ = other.convener_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public UseInviteCodeResponse Clone() => new UseInviteCodeResponse(this);

  [DebuggerNonUserCode]
  public string Convener
  {
    get => this.convener_;
    set => this.convener_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as UseInviteCodeResponse);

  [DebuggerNonUserCode]
  public bool Equals(UseInviteCodeResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Convener != other.Convener) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Convener.Length != 0)
      hashCode ^= this.Convener.GetHashCode();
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
    if (this.Convener.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.Convener);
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
    if (this.Convener.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Convener);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(UseInviteCodeResponse other)
  {
    if (other == null)
      return;
    if (other.Convener.Length != 0)
      this.Convener = other.Convener;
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
          this.Convener = input.ReadString();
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
