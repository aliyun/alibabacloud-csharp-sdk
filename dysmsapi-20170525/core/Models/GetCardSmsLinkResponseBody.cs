// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class GetCardSmsLinkResponseBody : TeaModel {
        /// <summary>
        /// <para>The request status code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>OK: The request is successful.</description></item>
        /// <item><description>For other error codes, see <a href="https://help.aliyun.com/document_detail/101346.html">Error codes</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetCardSmsLinkResponseBodyData Data { get; set; }
        public class GetCardSmsLinkResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The mobile phone numbers that support card messages.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;1390000****&quot;,&quot;1370000****&quot;]</para>
            /// </summary>
            [NameInMap("CardPhoneNumbers")]
            [Validation(Required=false)]
            public string CardPhoneNumbers { get; set; }

            /// <summary>
            /// <para>The text message signatures used to apply for the short links of the card messages. When sending messages, the signature, recipient mobile phone number, and short link must correspond to each other one by one.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;Alibaba Cloud&quot;,&quot;Alibaba Cloud 2&quot;]</para>
            /// </summary>
            [NameInMap("CardSignNames")]
            [Validation(Required=false)]
            public string CardSignNames { get; set; }

            /// <summary>
            /// <para>The short links for the card messages.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;mw2m.cn/LAaGGa&quot;,&quot;mw2m.cn/LAAaes&quot;]</para>
            /// </summary>
            [NameInMap("CardSmsLinks")]
            [Validation(Required=false)]
            public string CardSmsLinks { get; set; }

            /// <summary>
            /// <para>The review status of the card message template. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Under review.</description></item>
            /// <item><description><b>1</b>: Approved.</description></item>
            /// <item><description><b>2</b>: Rejected.</description></item>
            /// </list>
            /// <remarks>
            /// <para>Messages that are not approved fall back to standard text messages.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("CardTmpState")]
            [Validation(Required=false)]
            public int? CardTmpState { get; set; }

            /// <summary>
            /// <para>The mobile phone numbers that do not support card messages.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1390000****</para>
            /// </summary>
            [NameInMap("NotMediaMobiles")]
            [Validation(Required=false)]
            public string NotMediaMobiles { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CC89A90C-978F-46AC-B80D-54738371E7CA</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the API call is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The call is successful.</description></item>
        /// <item><description><b>false</b>: The call fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
