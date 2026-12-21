// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth_intl20220809.Models
{
    public class FaceSearchResponseBody : TeaModel {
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
        /// <para>01A2106E-8705-599A-8435-E2F11C18D96C</para>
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
        ///     &quot;TransactionId&quot;: &quot;hksb7ba1b28130d24e015d694361****&quot;
        ///   }</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public FaceSearchResponseBodyResult Result { get; set; }
        public class FaceSearchResponseBodyResult : TeaModel {
            /// <summary>
            /// <para>The duplicate face search result. This parameter is returned when a similar face is retrieved.</para>
            /// <para>The returned fields are defined as follows:</para>
            /// <list type="bullet">
            /// <item><description>faceGroupCode: the code of the face library to which the similar face belongs.</description></item>
            /// <item><description>faceId: the ID of the similar face.</description></item>
            /// <item><description>merchantUserId: the unique user ID of the similar face.</description></item>
            /// <item><description>score: the similarity score of the similar face.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>[
            ///     {
            ///         &quot;faceGroupCode&quot;: &quot;sg7<b><b>uzt&quot;,
            ///         &quot;faceId&quot;: &quot;f5a921</b></b><em><b>9e792ec84c8f0ca592a&quot;,
            ///         &quot;merchantUserId&quot;: &quot;fa</b></em>*01&quot;
            ///     }
            /// ]</para>
            /// </summary>
            [NameInMap("DuplicateFace")]
            [Validation(Required=false)]
            public string DuplicateFace { get; set; }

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
            public FaceSearchResponseBodyResultExtFaceInfo ExtFaceInfo { get; set; }
            public class FaceSearchResponseBodyResultExtFaceInfo : TeaModel {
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
            /// <para>Indicates whether the authentication is passed.</para>
            /// <list type="bullet">
            /// <item><description>Y: passed.</description></item>
            /// <item><description>N: not passed.</description></item>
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
            /// <para>hksb7ba1b28130d24e015d694361****</para>
            /// </summary>
            [NameInMap("TransactionId")]
            [Validation(Required=false)]
            public string TransactionId { get; set; }

        }

    }

}
