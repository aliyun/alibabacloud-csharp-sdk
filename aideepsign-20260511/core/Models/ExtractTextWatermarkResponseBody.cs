// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AIDeepSign20260511.Models
{
    public class ExtractTextWatermarkResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether the request is successful. &quot;OK&quot; is returned if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The decision code. Valid values: 100: A watermark with the specified key is detected. 10: Insufficient evidence to draw a conclusion.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("DecisionCode")]
        [Validation(Required=false)]
        public int? DecisionCode { get; set; }

        /// <summary>
        /// <para>Indicates whether a watermark is detected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Detected")]
        [Validation(Required=false)]
        public bool? Detected { get; set; }

        /// <summary>
        /// <para>The extraction algorithm version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.12.0</para>
        /// </summary>
        [NameInMap("ExtractionVersion")]
        [Validation(Required=false)]
        public string ExtractionVersion { get; set; }

        /// <summary>
        /// <para>The HTTP status code. A value of 200 is returned if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public string HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The request-level description or error cause. For extraction operations, this is the decision description when the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The hierarchical hit statistics. Each element contains <c>Layer</c> (the watermark layer identifier), <c>Detected</c> (the number of candidate points in the layer), and <c>Matched</c> (the number of matched points in the layer).</para>
        /// </summary>
        [NameInMap("PointSummary")]
        [Validation(Required=false)]
        public List<ExtractTextWatermarkResponseBodyPointSummary> PointSummary { get; set; }
        public class ExtractTextWatermarkResponseBodyPointSummary : TeaModel {
            /// <summary>
            /// <para>The number of candidate points in the layer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>485</para>
            /// </summary>
            [NameInMap("Detected")]
            [Validation(Required=false)]
            public int? Detected { get; set; }

            /// <summary>
            /// <para>The watermark layer identifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>content_formal</para>
            /// </summary>
            [NameInMap("Layer")]
            [Validation(Required=false)]
            public string Layer { get; set; }

            /// <summary>
            /// <para>The number of matched points in the layer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>485</para>
            /// </summary>
            [NameInMap("Matched")]
            [Validation(Required=false)]
            public int? Matched { get; set; }

        }

        /// <summary>
        /// <para>The hit point details in JSON format. This parameter is returned when <c>IncludePoints</c> is set to <c>true</c>. The size of the returned data may be large.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{...}</para>
        /// </summary>
        [NameInMap("PointsDetailJson")]
        [Validation(Required=false)]
        public string PointsDetailJson { get; set; }

        /// <summary>
        /// <para>The probability of a suspected watermark. This parameter is returned only when the watermark is suspected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.42</para>
        /// </summary>
        [NameInMap("PossibleWatermarkProbability")]
        [Validation(Required=false)]
        public double? PossibleWatermarkProbability { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A1B2C3D4-E5F6-7890-ABCD-EF1234567890</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The decision scope.</para>
        /// 
        /// <b>Example:</b>
        /// <para>whole</para>
        /// </summary>
        [NameInMap("Scope")]
        [Validation(Required=false)]
        public string Scope { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The algorithm warnings.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;Some content is inconsistent with the watermark and may have been modified.&quot;]</para>
        /// </summary>
        [NameInMap("Warnings")]
        [Validation(Required=false)]
        public List<string> Warnings { get; set; }

    }

}
