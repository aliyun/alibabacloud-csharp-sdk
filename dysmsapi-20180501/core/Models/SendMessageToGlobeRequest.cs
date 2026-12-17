// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20180501.Models
{
    public class SendMessageToGlobeRequest : TeaModel {
        /// <summary>
        /// <para>The channel ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3790</para>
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
        /// <para>The content of the text message.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hello</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The task ID. The ID can be up to 255 characters in length. You can obtain the task ID from the TaskId field in the text message receipt.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123****789</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The recipient phone number. Format: <c>Country code+Phone number</c>. Example: 8521245567****.</para>
        /// <para>For more information about country codes, see <a href="https://www.alibabacloud.com/help/zh/short-message-service/latest/dialing-codes">Dialing codes</a>.</para>
        /// <remarks>
        /// <para>The SendMessageToGlobe operation does not support sending text messages to the Chinese mainland.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8521245567****</para>
        /// </summary>
        [NameInMap("To")]
        [Validation(Required=false)]
        public string To { get; set; }

        /// <summary>
        /// <para>The message type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>OTP: verification code message.</description></item>
        /// <item><description>NOTIFY: notification message.</description></item>
        /// <item><description>MKT: promotional message.</description></item>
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
