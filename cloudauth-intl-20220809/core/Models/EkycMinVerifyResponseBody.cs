// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth_intl20220809.Models
{
    public class EkycMinVerifyResponseBody : TeaModel {
        /// <summary>
        /// <para>The response code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>86C40EC3-5940-5F47-995C-BFE90B70E540</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The response result.</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public EkycMinVerifyResponseBodyResult Result { get; set; }
        public class EkycMinVerifyResponseBodyResult : TeaModel {
            /// <summary>
            /// <para>The face verification results in JSON string format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///   &quot;facePassed&quot;: &quot;Y&quot;,
            ///   &quot;faceAttack&quot;: &quot;N&quot;,
            ///   &quot;faceComparisonScore&quot;: 92.5,
            ///   &quot;faceQuality&quot;: 85.2,
            ///   &quot;faceOcclusion&quot;: &quot;N&quot;
            /// }</para>
            /// </summary>
            [NameInMap("ExtFaceInfo")]
            [Validation(Required=false)]
            public string ExtFaceInfo { get; set; }

            /// <summary>
            /// <para>The ID document OCR and anti-spoofing results in JSON string format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///   &quot;ocrIdPassed&quot;: &quot;Y&quot;,
            ///   &quot;ocrIdInfoData&quot;: {
            ///     &quot;01&quot;: {
            ///       &quot;ocrIdPassed&quot;: &quot;Y&quot;,
            ///       &quot;ocrIdInfo&quot;: {
            ///         &quot;name&quot;: &quot;zhang*&quot;,
            ///         &quot;id_number&quot;: &quot;11010119900101****&quot;
            ///       },
            ///       &quot;spoofInfo&quot;: {
            ///         &quot;spoofResult&quot;: &quot;N&quot;,
            ///         &quot;spoofType&quot;: []
            ///       }
            ///     }
            ///   }
            /// }</para>
            /// </summary>
            [NameInMap("ExtIdInfo")]
            [Validation(Required=false)]
            public string ExtIdInfo { get; set; }

            /// <summary>
            /// <para>The verification details of the authoritative data source in JSON string format. This parameter is returned only when Authorize is set to T and the corresponding data source is actually called.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///   &quot;authorityPassed&quot;: &quot;Y&quot;,
            ///   &quot;authorityComparisonScore&quot;: 88.6
            /// }</para>
            /// </summary>
            [NameInMap("ExtSourceInfo")]
            [Validation(Required=false)]
            public string ExtSourceInfo { get; set; }

            /// <summary>
            /// <para>Indicates whether the authentication is passed. Valid values:</para>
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
            /// <para>The description of the authentication result. For more information, see the description of Result.SubCode authentication result subcodes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("SubCode")]
            [Validation(Required=false)]
            public string SubCode { get; set; }

            /// <summary>
            /// <para>The unique identifier of the authentication request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>hk573be80f944d95ac812e0*******a8</para>
            /// </summary>
            [NameInMap("TransactionId")]
            [Validation(Required=false)]
            public string TransactionId { get; set; }

        }

    }

}
