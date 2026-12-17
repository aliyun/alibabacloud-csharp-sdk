// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20180501.Models
{
    public class BatchSendMessageToGlobeRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the text message channel.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sms-djnfjn344</para>
        /// </summary>
        [NameInMap("ChannelId")]
        [Validation(Required=false)]
        public string ChannelId { get; set; }

        /// <summary>
        /// <para>The sender ID. Sender IDs are supported and can contain only digits and letters. A sender ID that contains letters can be up to 11 characters in length, and a sender ID that contains only digits can be up to 15 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alicloud321</para>
        /// </summary>
        [NameInMap("From")]
        [Validation(Required=false)]
        public string From { get; set; }

        /// <summary>
        /// <para>The message content.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;message to 931520581****&quot;,&quot;message to 931530581****&quot;,&quot;message to 931540581****&quot;,&quot;message to 931550581****&quot;]</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The task ID. The value can be up to 255 characters in length. You can obtain the task ID from the TaskId field in the text message receipt.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123789****</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The recipient number. The number format is: country code + phone number.</para>
        /// <para>For more information about country codes, see <a href="https://www.alibabacloud.com/help/zh/short-message-service/latest/dialing-codes">Dialing codes</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;931520581****&quot;,&quot;931530581****&quot;,&quot;931540581****&quot;,&quot;931550581****&quot;]</para>
        /// </summary>
        [NameInMap("To")]
        [Validation(Required=false)]
        public string To { get; set; }

        /// <summary>
        /// <para>The message type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>NOTIFY</b>: notification message.</para>
        /// </description></item>
        /// <item><description><para><b>MKT</b>: promotional message.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>NOTIFY</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The validity period of the text message. Unit: seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>600</para>
        /// </summary>
        [NameInMap("ValidityPeriod")]
        [Validation(Required=false)]
        public long? ValidityPeriod { get; set; }

    }

}
