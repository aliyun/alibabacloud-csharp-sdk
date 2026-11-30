// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Green20220302.Models
{
    public class MultiModalGuardResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public MultiModalGuardResponseBodyData Data { get; set; }
        public class MultiModalGuardResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The data ID of the detected object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>data1234</para>
            /// </summary>
            [NameInMap("DataId")]
            [Validation(Required=false)]
            public string DataId { get; set; }

            /// <summary>
            /// <para>The detection details.</para>
            /// </summary>
            [NameInMap("Detail")]
            [Validation(Required=false)]
            public List<MultiModalGuardResponseBodyDataDetail> Detail { get; set; }
            public class MultiModalGuardResponseBodyDataDetail : TeaModel {
                /// <summary>
                /// <para>The risk level. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>high: High risk. If a custom dictionary is hit, the risk level defaults to high.</description></item>
                /// <item><description>medium: Medium risk.</description></item>
                /// <item><description>low: Low risk.</description></item>
                /// <item><description>none: No risk detected.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>none</para>
                /// </summary>
                [NameInMap("Level")]
                [Validation(Required=false)]
                public string Level { get; set; }

                /// <summary>
                /// <para>The detection results.</para>
                /// </summary>
                [NameInMap("Result")]
                [Validation(Required=false)]
                public List<MultiModalGuardResponseBodyDataDetailResult> Result { get; set; }
                public class MultiModalGuardResponseBodyDataDetailResult : TeaModel {
                    /// <summary>
                    /// <para>The confidence score, ranging from 0 to 100, rounded to two decimal places.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("Confidence")]
                    [Validation(Required=false)]
                    public float? Confidence { get; set; }

                    /// <summary>
                    /// <para>The label description.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Suspected prohibited behavior</para>
                    /// </summary>
                    [NameInMap("Description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <para>The extended information of the detection results.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{}</para>
                    /// </summary>
                    [NameInMap("Ext")]
                    [Validation(Required=false)]
                    public object Ext { get; set; }

                    /// <summary>
                    /// <para>The label.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>contraband_act</para>
                    /// </summary>
                    [NameInMap("Label")]
                    [Validation(Required=false)]
                    public string Label { get; set; }

                    /// <summary>
                    /// <para>The risk level. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>high: High risk. If a custom dictionary is hit, the risk level defaults to high.</description></item>
                    /// <item><description>medium: Medium risk.</description></item>
                    /// <item><description>low: Low risk.</description></item>
                    /// <item><description>none: No risk detected.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>none</para>
                    /// </summary>
                    [NameInMap("Level")]
                    [Validation(Required=false)]
                    public string Level { get; set; }

                }

                /// <summary>
                /// <para>The moderation suggestion. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>block: Block the content.</description></item>
                /// <item><description>pass: Allow the content.</description></item>
                /// <item><description>watch: Monitor the content.</description></item>
                /// <item><description>mask: Mask the content.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>pass</para>
                /// </summary>
                [NameInMap("Suggestion")]
                [Validation(Required=false)]
                public string Suggestion { get; set; }

                /// <summary>
                /// <para>The detection type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>contentModeration: content compliance detection.</description></item>
                /// <item><description>promptAttack: prompt attack detection.</description></item>
                /// <item><description>sensitiveData: sensitive content detection.</description></item>
                /// <item><description>modelHallucination: model hallucination.</description></item>
                /// <item><description>maliciousFile: malicious file detection.</description></item>
                /// <item><description>maliciousUrl: malicious URL detection.</description></item>
                /// <item><description>waterMark: digital watermark identifier.</description></item>
                /// <item><description>customLabel: custom detection agent.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>contentModeration</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The moderation suggestion. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>block: Block the content.</description></item>
            /// <item><description>pass: Allow the content.</description></item>
            /// <item><description>watch: Monitor the content.</description></item>
            /// <item><description>mask: Mask the content.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>pass</para>
            /// </summary>
            [NameInMap("Suggestion")]
            [Validation(Required=false)]
            public string Suggestion { get; set; }

        }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAAAAA-BBBB-CCCCC-DDDD-EEEEEEEE****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
