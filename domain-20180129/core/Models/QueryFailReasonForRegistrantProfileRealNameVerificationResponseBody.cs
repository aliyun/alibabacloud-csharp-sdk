// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Domain20180129.Models
{
    public class QueryFailReasonForRegistrantProfileRealNameVerificationResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of reasons for the real-name verification failure.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<QueryFailReasonForRegistrantProfileRealNameVerificationResponseBodyData> Data { get; set; }
        public class QueryFailReasonForRegistrantProfileRealNameVerificationResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The date of the verification. The format is YYYY-MM-DD HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2017-03-17 11:08:02</para>
            /// </summary>
            [NameInMap("Date")]
            [Validation(Required=false)]
            public string Date { get; set; }

            /// <summary>
            /// <para>The reason for the real-name verification failure.</para>
            /// <para>For more information about how to handle a real-name verification failure, see <a href="https://help.aliyun.com/document_detail/35885.html">Reasons for real-name verification failures and solutions</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Unqualified electronic information verification of the identity document</para>
            /// </summary>
            [NameInMap("FailReason")]
            [Validation(Required=false)]
            public string FailReason { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>548C407F-AEA2-4B5D-90DF-EC11EBB1D76F</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
