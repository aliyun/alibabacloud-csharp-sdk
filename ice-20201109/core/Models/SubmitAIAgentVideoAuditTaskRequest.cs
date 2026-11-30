// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SubmitAIAgentVideoAuditTaskRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the AI agent.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>*<b><b><b>3b3d94abda22</b></b></b></para>
        /// </summary>
        [NameInMap("AIAgentId")]
        [Validation(Required=false)]
        public string AIAgentId { get; set; }

        /// <summary>
        /// <para>The moderation interval, in milliseconds. Valid values: 0 to 5000. Default value: 3000. If you set this parameter to 0, all captured frame data specified in CapturePolicies is sent to the large model in the corresponding agent at a time. If you set this parameter to a non-zero value, such as 3000, all captured frame data is sent to the large model in sequence at an interval of 3,000 milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3000</para>
        /// </summary>
        [NameInMap("AuditInterval")]
        [Validation(Required=false)]
        public int? AuditInterval { get; set; }

        /// <summary>
        /// <para>The callback configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Url&quot;:&quot;<a href="https://yourcallback%22,%22Token%22:%22yourtoken%22%7D">https://yourcallback&quot;,&quot;Token&quot;:&quot;yourtoken&quot;}</a></para>
        /// </summary>
        [NameInMap("CallbackConfig")]
        [Validation(Required=false)]
        public SubmitAIAgentVideoAuditTaskRequestCallbackConfig CallbackConfig { get; set; }
        public class SubmitAIAgentVideoAuditTaskRequestCallbackConfig : TeaModel {
            /// <summary>
            /// <para>The authentication token for the callback.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Bearer Token</para>
            /// </summary>
            [NameInMap("Token")]
            [Validation(Required=false)]
            public string Token { get; set; }

            /// <summary>
            /// <para>The URL where you want to receive callback notifications.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://yourcallback">https://yourcallback</a></para>
            /// </summary>
            [NameInMap("Url")]
            [Validation(Required=false)]
            public string Url { get; set; }

        }

        /// <summary>
        /// <para>The array of moderation policies. Each policy generates a model result.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("CapturePolicies")]
        [Validation(Required=false)]
        public List<SubmitAIAgentVideoAuditTaskRequestCapturePolicies> CapturePolicies { get; set; }
        public class SubmitAIAgentVideoAuditTaskRequestCapturePolicies : TeaModel {
            /// <summary>
            /// <para>The duration of a single frame capture, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Duration")]
            [Validation(Required=false)]
            public int? Duration { get; set; }

            /// <summary>
            /// <para>The number of frames to capture.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("FrameCount")]
            [Validation(Required=false)]
            public int? FrameCount { get; set; }

            /// <summary>
            /// <para>The text parameter used when you call the multimodal large model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Please analyze the scene in the video</para>
            /// </summary>
            [NameInMap("Prompt")]
            [Validation(Required=false)]
            public string Prompt { get; set; }

            /// <summary>
            /// <para>The time when frame capture is triggered, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public int? StartTime { get; set; }

        }

        /// <summary>
        /// <para>The input file.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public SubmitAIAgentVideoAuditTaskRequestInput Input { get; set; }
        public class SubmitAIAgentVideoAuditTaskRequestInput : TeaModel {
            /// <summary>
            /// <para>The information about the input file. OSS URLs are supported. The URL format is as follows:</para>
            /// <para>http(s)://{BucketName}.{Endpoint}/{ObjectName}</para>
            /// <para>Only OSS buckets in the same region as the service are supported. For example, the API service in the China (Shanghai) region supports only OSS buckets in the China (Shanghai) region.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://my-bucket.oss-cn-shanghai.aliyuncs.com/object-id.mp4">http://my-bucket.oss-cn-shanghai.aliyuncs.com/object-id.mp4</a></para>
            /// </summary>
            [NameInMap("Media")]
            [Validation(Required=false)]
            public string Media { get; set; }

            /// <summary>
            /// <para>The input type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>OSS: the URL of an OSS file.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>OSS</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The custom user data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Custom&quot;:&quot;hello&quot;}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
