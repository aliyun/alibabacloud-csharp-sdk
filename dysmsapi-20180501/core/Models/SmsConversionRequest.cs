// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20180501.Models
{
    public class SmsConversionRequest : TeaModel {
        /// <summary>
        /// <para>The timestamp when the message was delivered to the recipient. The value must be a UNIX timestamp in milliseconds.</para>
        /// <list type="bullet">
        /// <item><description><para>If you do not specify this parameter, the current timestamp is used by default.</para>
        /// </description></item>
        /// <item><description><para>If you specify this parameter, the timestamp must be later than the time when the message was sent and earlier than the current timestamp.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1349055900000</para>
        /// </summary>
        [NameInMap("ConversionTime")]
        [Validation(Required=false)]
        public long? ConversionTime { get; set; }

        /// <summary>
        /// <para>Specifies whether the user replied to the message you sent. Set this parameter to true if the user replied to the message. Otherwise, set this parameter to false.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Delivered")]
        [Validation(Required=false)]
        public bool? Delivered { get; set; }

        /// <summary>
        /// <para>The message ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1008030300****</para>
        /// </summary>
        [NameInMap("MessageId")]
        [Validation(Required=false)]
        public string MessageId { get; set; }

        /// <summary>
        /// <para>The phone number of the recipient. The number must be in the format of country code + phone number. For more information about country codes, see <a href="https://help.aliyun.com/document_detail/158400.html">Country codes</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8521245567****</para>
        /// </summary>
        [NameInMap("To")]
        [Validation(Required=false)]
        public string To { get; set; }

    }

}
