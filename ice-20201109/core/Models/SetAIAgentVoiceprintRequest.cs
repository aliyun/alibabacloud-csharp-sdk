// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SetAIAgentVoiceprintRequest : TeaModel {
        /// <summary>
        /// <para>The input media.</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public SetAIAgentVoiceprintRequestInput Input { get; set; }
        public class SetAIAgentVoiceprintRequestInput : TeaModel {
            /// <summary>
            /// <para>The access URL.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://my-bucket.oss-cn-hangzhou.aliyuncs.com/audio/sample.wav">https://my-bucket.oss-cn-hangzhou.aliyuncs.com/audio/sample.wav</a></para>
            /// </summary>
            [NameInMap("Data")]
            [Validation(Required=false)]
            public string Data { get; set; }

            /// <summary>
            /// <para>The audio file type. Only wav is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>wav</para>
            /// </summary>
            [NameInMap("Format")]
            [Validation(Required=false)]
            public string Format { get; set; }

            /// <summary>
            /// <para>The access type of the audio media. The system verifies file accessibility through HEAD/GET requests. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>url: an HTTP URL of the audio file.</description></item>
            /// <item><description>oss: Alibaba Cloud OSS object storage. The following formats are supported:<ol>
            /// <item><description><para>OSS URI format: oss://bucket-name/object-key</para>
            /// <para>Example: oss://my-bucket/audio/sample.wav</para>
            /// </description></item>
            /// <item><description><para>OSS public endpoint: http(s)://${bucket}.oss-${region}.aliyuncs.com/${object}</para>
            /// <para>Example: <a href="https://my-bucket.oss-cn-hangzhou.aliyuncs.com/audio/sample.wav">https://my-bucket.oss-cn-hangzhou.aliyuncs.com/audio/sample.wav</a></para>
            /// </description></item>
            /// </ol>
            /// </description></item>
            /// </list>
            /// <remarks>
            /// <para>The OSS bucket must be in the same region as the service. Otherwise, access fails.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>url</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of a voiceprint. Generate this ID based on your business rules. Character length: 1-127.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vp_1699123456_8527</para>
        /// </summary>
        [NameInMap("VoiceprintId")]
        [Validation(Required=false)]
        public string VoiceprintId { get; set; }

    }

}
