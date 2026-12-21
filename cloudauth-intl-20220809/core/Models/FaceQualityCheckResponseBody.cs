// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth_intl20220809.Models
{
    public class FaceQualityCheckResponseBody : TeaModel {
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
        /// <para>The returned message.</para>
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
        /// <para>01A1E753-4906-5161-B1E5-80EB688D5920</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The returned result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;Passed&quot;: &quot;Y&quot;,
        ///     &quot;ExtFaceInfo&quot;: {
        ///       &quot;FaceQualityScore&quot;: 74.39,
        ///       &quot;SharpnessScore&quot;: 79.59,
        ///       &quot;KaOcclusionScore&quot;: 100,
        ///       &quot;OcclusionScore&quot;: 99.99,
        ///       &quot;IlluminationScore&quot;: 79.3
        ///     },
        ///     &quot;SubCode&quot;: &quot;200&quot;,
        ///     &quot;TransactionId&quot;: &quot;shsf35a86887d3c3e9**********&quot;
        ///   }</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public FaceQualityCheckResponseBodyResult Result { get; set; }
        public class FaceQualityCheckResponseBodyResult : TeaModel {
            /// <summary>
            /// <para>The related result information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///   &quot;FaceQualityScore&quot;: 76.69,
            ///   &quot;SharpnessScore&quot;: 60.78,
            ///   &quot;KaOcclusionScore&quot;: 100,
            ///   &quot;OcclusionScore&quot;: 99.99,
            ///   &quot;IlluminationScore&quot;: 97.43
            /// }</para>
            /// </summary>
            [NameInMap("ExtFaceInfo")]
            [Validation(Required=false)]
            public FaceQualityCheckResponseBodyResultExtFaceInfo ExtFaceInfo { get; set; }
            public class FaceQualityCheckResponseBodyResultExtFaceInfo : TeaModel {
                /// <summary>
                /// <para>The overall quality score.</para>
                /// 
                /// <b>Example:</b>
                /// <para>39.04</para>
                /// </summary>
                [NameInMap("FaceQualityScore")]
                [Validation(Required=false)]
                public double? FaceQualityScore { get; set; }

                /// <summary>
                /// <para>The illumination score.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.02</para>
                /// </summary>
                [NameInMap("IlluminationScore")]
                [Validation(Required=false)]
                public double? IlluminationScore { get; set; }

                /// <summary>
                /// <para>The key area occlusion score.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("KaOcclusionScore")]
                [Validation(Required=false)]
                public double? KaOcclusionScore { get; set; }

                /// <summary>
                /// <para>The occlusion score.</para>
                /// 
                /// <b>Example:</b>
                /// <para>50.26</para>
                /// </summary>
                [NameInMap("OcclusionScore")]
                [Validation(Required=false)]
                public double? OcclusionScore { get; set; }

                /// <summary>
                /// <para>The sharpness score.</para>
                /// 
                /// <b>Example:</b>
                /// <para>86.47</para>
                /// </summary>
                [NameInMap("SharpnessScore")]
                [Validation(Required=false)]
                public double? SharpnessScore { get; set; }

            }

            /// <summary>
            /// <para>Indicates whether the authentication is passed. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Y: Passed.</description></item>
            /// <item><description>N: Failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Y</para>
            /// </summary>
            [NameInMap("Passed")]
            [Validation(Required=false)]
            public string Passed { get; set; }

            /// <summary>
            /// <para>The description of the authentication result.</para>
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
            /// <para>shsf35a86887d3c3e937a2fed304764e</para>
            /// </summary>
            [NameInMap("TransactionId")]
            [Validation(Required=false)]
            public string TransactionId { get; set; }

        }

    }

}
