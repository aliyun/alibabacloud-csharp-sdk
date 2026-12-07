// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class TriggerSQLJobDiagnosisResponseBody : TeaModel {
        /// <summary>
        /// <para>The information about the real-time diagnostic task.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public TriggerSQLJobDiagnosisResponseBodyData Data { get; set; }
        public class TriggerSQLJobDiagnosisResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the real-time diagnostic task. You can use this ID to call GetSQLJobDiagnosis to query the results.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5f6db3ed-0331-30a1-b657-b64621d1eb15</para>
            /// </summary>
            [NameInMap("jobInsightId")]
            [Validation(Required=false)]
            public string JobInsightId { get; set; }

        }

        /// <summary>
        /// <para>The error code. This parameter is empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NO_PERMISSION</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message. This parameter is empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Access denied.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The status code in the response body. This parameter is empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique ID of the request, which can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4C10A9B2-301D-4D8F-A772-7EC99C000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
