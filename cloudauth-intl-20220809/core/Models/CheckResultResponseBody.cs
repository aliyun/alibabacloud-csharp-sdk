// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth_intl20220809.Models
{
    public class CheckResultResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The return message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>4EB35****87EBA1</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The return result.</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public CheckResultResponseBodyResult Result { get; set; }
        public class CheckResultResponseBodyResult : TeaModel {
            /// <summary>
            /// <para>The authentication result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Y</para>
            /// </summary>
            [NameInMap("EkycResult")]
            [Validation(Required=false)]
            public string EkycResult { get; set; }

            /// <summary>
            /// <para>The extended basic information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;certNo&quot;:&quot;610112******<b>0012&quot;,&quot;certName&quot;:&quot;zhang</b>&quot;}</para>
            /// </summary>
            [NameInMap("ExtBasicInfo")]
            [Validation(Required=false)]
            public string ExtBasicInfo { get; set; }

            /// <summary>
            /// <para>The face information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;facePassed&quot;:&quot;Y&quot;}</para>
            /// </summary>
            [NameInMap("ExtFaceInfo")]
            [Validation(Required=false)]
            public string ExtFaceInfo { get; set; }

            /// <summary>
            /// <para>The ID information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;ocrIdPassed&quot;:&quot;Y&quot;}</para>
            /// </summary>
            [NameInMap("ExtIdInfo")]
            [Validation(Required=false)]
            public string ExtIdInfo { get; set; }

            /// <summary>
            /// <para>The extended information, which is a JSON string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("ExtInfo")]
            [Validation(Required=false)]
            public string ExtInfo { get; set; }

            /// <summary>
            /// <para>The risk information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;ekycResultRisk&quot;:&quot;NoRisk&quot;}</para>
            /// </summary>
            [NameInMap("ExtRiskInfo")]
            [Validation(Required=false)]
            public string ExtRiskInfo { get; set; }

            /// <summary>
            /// <para>The detailed verification results of the data source. The following descriptions use the Indonesian data source as an example:</para>
            /// <list type="bullet">
            /// <item><description><b>govId, fullName, and dob</b>: A comparison score of 1.0 indicates that the information is completely consistent with the official data source. A score lower than 1.0 indicates inconsistency. </description></item>
            /// <item><description><b>selfiePhoto</b>: A comparison score greater than 0.8 indicates that the information is consistent with the official data source. A score lower than or equal to 0.8 indicates inconsistency. </description></item>
            /// <item><description><b>liveness</b>: A score higher than 0.95 indicates a liveness detection risk. </description></item>
            /// <item><description><b>imgManipulationScore</b>: A score higher than 0.95 indicates an image tampering risk.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///   &quot;govId&quot;: 1.0,
            ///   &quot;fullName&quot;: 1.0,
            ///   &quot;dob&quot;: 0.9,
            ///   &quot;selfiePhoto&quot;: 0.8777,
            ///   &quot;liveness&quot;: 0.1152,
            ///   &quot;imgManipulationScore&quot;: 0.2253
            /// }</para>
            /// </summary>
            [NameInMap("ExtSourceInfo")]
            [Validation(Required=false)]
            public string ExtSourceInfo { get; set; }

            /// <summary>
            /// <para>Specifies whether the authentication passed. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Y: Passed.</description></item>
            /// <item><description>N: Not passed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Y</para>
            /// </summary>
            [NameInMap("Passed")]
            [Validation(Required=false)]
            public string Passed { get; set; }

            /// <summary>
            /// <para>The sub-result code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("SubCode")]
            [Validation(Required=false)]
            public string SubCode { get; set; }

        }

    }

}
