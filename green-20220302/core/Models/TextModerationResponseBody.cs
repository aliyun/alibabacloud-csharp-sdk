// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Green20220302.Models
{
    public class TextModerationResponseBody : TeaModel {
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
        /// <para>The moderation result data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TextModerationResponseBodyData Data { get; set; }
        public class TextModerationResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The account ID passed in the request parameters by the customer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("accountId")]
            [Validation(Required=false)]
            public string AccountId { get; set; }

            /// <summary>
            /// <para>The data ID of the moderated object.</para>
            /// <remarks>
            /// <para>If the dataId parameter is passed in the request parameters, the corresponding data ID is returned here.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>text1234</para>
            /// </summary>
            [NameInMap("dataId")]
            [Validation(Required=false)]
            public string DataId { get; set; }

            /// <summary>
            /// <para>The label description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Suspected advertising content</para>
            /// </summary>
            [NameInMap("descriptions")]
            [Validation(Required=false)]
            public string Descriptions { get; set; }

            /// <summary>
            /// <para>The device ID passed in the request parameters by the customer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>device-demo-001</para>
            /// </summary>
            [NameInMap("deviceId")]
            [Validation(Required=false)]
            public string DeviceId { get; set; }

            /// <summary>
            /// <para>The auxiliary reference information for the text.</para>
            /// </summary>
            [NameInMap("ext")]
            [Validation(Required=false)]
            public TextModerationResponseBodyDataExt Ext { get; set; }
            public class TextModerationResponseBodyDataExt : TeaModel {
                /// <summary>
                /// <para>The output content of the large language model.</para>
                /// </summary>
                [NameInMap("llmContent")]
                [Validation(Required=false)]
                public TextModerationResponseBodyDataExtLlmContent LlmContent { get; set; }
                public class TextModerationResponseBodyDataExtLlmContent : TeaModel {
                    /// <summary>
                    /// <para>The output content.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Normal. No risky content in the text</para>
                    /// </summary>
                    [NameInMap("outputText")]
                    [Validation(Required=false)]
                    public string OutputText { get; set; }

                }

            }

            /// <summary>
            /// <para>The labels. Multiple labels are separated by commas (,). Valid values:</para>
            /// <list type="bullet">
            /// <item><description>ad: advertising</description></item>
            /// <item><description>profanity: abuse</description></item>
            /// <item><description>contraband: contraband</description></item>
            /// <item><description>sexual_content: pornography</description></item>
            /// <item><description>violence: violence and terrorism</description></item>
            /// <item><description>nonsense: spamming</description></item>
            /// <item><description>spam: spam</description></item>
            /// <item><description>negative_content: negative scenario</description></item>
            /// <item><description>cyberbullying: cyberbullying</description></item>
            /// <item><description>C_customized: custom library hit</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>porn</para>
            /// </summary>
            [NameInMap("labels")]
            [Validation(Required=false)]
            public string Labels { get; set; }

            /// <summary>
            /// <para>The ID of the manual moderation task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>xxxxx-xxxxx</para>
            /// </summary>
            [NameInMap("manualTaskId")]
            [Validation(Required=false)]
            public string ManualTaskId { get; set; }

            /// <summary>
            /// <para>The JSON string for cause location. The string contains the following fields:</para>
            /// <ol>
            /// <item><description>riskTips: the fine-grained labels</description></item>
            /// <item><description>riskWords: the hit risk words</description></item>
            /// <item><description>adNums: the hit advertising accounts</description></item>
            /// <item><description>customizedWords: the hit custom words</description></item>
            /// <item><description>customizedLibs: the names of the hit custom word libraries</description></item>
            /// <item><description>riskLevel: the risk level, which is returned based on the risk level recommended by the system. Valid values:</description></item>
            /// </ol>
            /// <list type="bullet">
            /// <item><description>high: high risk</description></item>
            /// <item><description>medium: medium risk</description></item>
            /// <item><description>low: low risk</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;riskLevel&quot;:&quot;high&quot;,&quot;riskTips&quot;:&quot;Pornography_Vulgar words&quot;,&quot;riskWords&quot;:&quot;Pornographic services&quot;}</para>
            /// </summary>
            [NameInMap("reason")]
            [Validation(Required=false)]
            public string Reason { get; set; }

        }

        /// <summary>
        /// <para>The response message of the request.</para>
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
