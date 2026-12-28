// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20180501.Models
{
    public class SendRcsMessageShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The RCS agent ID used to send the message. Specify the platform agent ID under the current account. The ID must be exactly 20 Unicode code points in length and cannot consist entirely of whitespace characters. Do not specify the ID assigned by the supplier.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RCSAGENT000000000001</para>
        /// </summary>
        [NameInMap("AgentId")]
        [Validation(Required=false)]
        public string AgentId { get; set; }

        /// <summary>
        /// <para>The message content. You must specify the Type parameter and the corresponding content. If you use an SDK, pass the content object. If you construct an RPC request, serialize the content into a UTF-8 JSON string and encode it once according to the signature rules. The maximum size of the content after platform conversion is 250,000 bytes, which includes buttons, links, and escape characters, but excludes the media files themselves and the Extra parameter.</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public string ContentShrink { get; set; }

        /// <summary>
        /// <para>The custom business string, such as an order ID or transaction ID, up to 256 Unicode code points. The downstream status receipt returns this value as-is in the root-level extra field. Do not use it to deduplicate send requests.</para>
        /// 
        /// <b>Example:</b>
        /// <para>APPT-001</para>
        /// </summary>
        [NameInMap("Extra")]
        [Validation(Required=false)]
        public string Extra { get; set; }

        /// <summary>
        /// <para>The international mobile phone number of the recipient. Specify the country or region code and the mobile phone number. The number must contain 2 to 15 digits, cannot start with 0, and can be prefixed with a plus sign (+). Do not include spaces, hyphens, parentheses, or the 00 prefix. Mobile phone numbers in the Chinese mainland (+86) are not supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>+12025550123</para>
        /// </summary>
        [NameInMap("Recipient")]
        [Validation(Required=false)]
        public string Recipient { get; set; }

    }

}
