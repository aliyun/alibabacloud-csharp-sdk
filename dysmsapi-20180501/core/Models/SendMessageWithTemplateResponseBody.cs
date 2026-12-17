// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20180501.Models
{
    public class SendMessageWithTemplateResponseBody : TeaModel {
        /// <summary>
        /// <para>The message ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1**************3</para>
        /// </summary>
        [NameInMap("MessageId")]
        [Validation(Required=false)]
        public string MessageId { get; set; }

        /// <summary>
        /// <para>The details of the phone number.</para>
        /// </summary>
        [NameInMap("NumberDetail")]
        [Validation(Required=false)]
        public SendMessageWithTemplateResponseBodyNumberDetail NumberDetail { get; set; }
        public class SendMessageWithTemplateResponseBodyNumberDetail : TeaModel {
            /// <summary>
            /// <para>The carrier network to which the phone number belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>China Mobile</para>
            /// </summary>
            [NameInMap("Carrier")]
            [Validation(Required=false)]
            public string Carrier { get; set; }

            /// <summary>
            /// <para>The country to which the phone number belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>China</para>
            /// </summary>
            [NameInMap("Country")]
            [Validation(Required=false)]
            public string Country { get; set; }

            /// <summary>
            /// <para>The region to which the phone number belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Nanjing, Jiangsu</para>
            /// </summary>
            [NameInMap("Region")]
            [Validation(Required=false)]
            public string Region { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F655A8D5-B967-440B-8683-DAD6FF8D23D6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The submission status of the text message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("ResponseCode")]
        [Validation(Required=false)]
        public string ResponseCode { get; set; }

        /// <summary>
        /// <para>The detailed description of the text message submission status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The SMS Send Request was accepted</para>
        /// </summary>
        [NameInMap("ResponseDescription")]
        [Validation(Required=false)]
        public string ResponseDescription { get; set; }

        /// <summary>
        /// <para>The number of billed text message segments.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Segments")]
        [Validation(Required=false)]
        public string Segments { get; set; }

        /// <summary>
        /// <para>The phone number of the recipient. Format: country code + phone number. Example: 861503871****.</para>
        /// 
        /// <b>Example:</b>
        /// <para>861503871****</para>
        /// </summary>
        [NameInMap("To")]
        [Validation(Required=false)]
        public string To { get; set; }

    }

}
