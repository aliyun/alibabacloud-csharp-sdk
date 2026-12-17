// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20180501.Models
{
    public class QueryMessageResponseBody : TeaModel {
        /// <summary>
        /// <para>The delivery status code of the SMS message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DELIVERED</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The description of the SMS delivery status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("ErrorDescription")]
        [Validation(Required=false)]
        public string ErrorDescription { get; set; }

        /// <summary>
        /// <para>The content of the SMS message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hello!</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The message ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1008030xxx3003</para>
        /// </summary>
        [NameInMap("MessageId")]
        [Validation(Required=false)]
        public string MessageId { get; set; }

        /// <summary>
        /// <para>The number details.</para>
        /// </summary>
        [NameInMap("NumberDetail")]
        [Validation(Required=false)]
        public QueryMessageResponseBodyNumberDetail NumberDetail { get; set; }
        public class QueryMessageResponseBodyNumberDetail : TeaModel {
            /// <summary>
            /// <para>The carrier network to which the number belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CMI</para>
            /// </summary>
            [NameInMap("Carrier")]
            [Validation(Required=false)]
            public string Carrier { get; set; }

            /// <summary>
            /// <para>The country to which the number belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>China</para>
            /// </summary>
            [NameInMap("Country")]
            [Validation(Required=false)]
            public string Country { get; set; }

            /// <summary>
            /// <para>The region to which the number belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HongKong</para>
            /// </summary>
            [NameInMap("Region")]
            [Validation(Required=false)]
            public string Region { get; set; }

        }

        /// <summary>
        /// <para>The time when the carrier receipt is received for the sent SMS message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Mon, 24 Dec 2018 16:58:22 +0800</para>
        /// </summary>
        [NameInMap("ReceiveDate")]
        [Validation(Required=false)]
        public string ReceiveDate { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F655A8D5-B967-440B-8683-DAD6FF8D28D0</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The submission status of the SMS message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("ResponseCode")]
        [Validation(Required=false)]
        public string ResponseCode { get; set; }

        /// <summary>
        /// <para>The detailed description of the SMS submission status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The SMS Send Request was accepted</para>
        /// </summary>
        [NameInMap("ResponseDescription")]
        [Validation(Required=false)]
        public string ResponseDescription { get; set; }

        /// <summary>
        /// <para>The time when the SMS message is forwarded to the carrier.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Mon, 24 Dec 2018 16:58:22 +0800</para>
        /// </summary>
        [NameInMap("SendDate")]
        [Validation(Required=false)]
        public string SendDate { get; set; }

        /// <summary>
        /// <para>The delivery status of the SMS message. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Delivered.</description></item>
        /// <item><description>2: Delivery failed. </description></item>
        /// <item><description>3: Delivering.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The recipient number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6581xxx810</para>
        /// </summary>
        [NameInMap("To")]
        [Validation(Required=false)]
        public string To { get; set; }

    }

}
