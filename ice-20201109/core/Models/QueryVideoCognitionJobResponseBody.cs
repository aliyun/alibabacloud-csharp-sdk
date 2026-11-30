// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class QueryVideoCognitionJobResponseBody : TeaModel {
        /// <summary>
        /// <para>The input media asset information of the task.</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public QueryVideoCognitionJobResponseBodyInput Input { get; set; }
        public class QueryVideoCognitionJobResponseBodyInput : TeaModel {
            /// <summary>
            /// <para>The URL of the input file.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example-bucket.oss-cn-hangzhou.aliyuncs.com/test/video.mp4">https://example-bucket.oss-cn-hangzhou.aliyuncs.com/test/video.mp4</a></para>
            /// </summary>
            [NameInMap("Media")]
            [Validation(Required=false)]
            public string Media { get; set; }

            /// <summary>
            /// <para>The type of the input file. Valid values: OSS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OSS</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The status of the task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Success</b>: The task is processed successfully.</para>
        /// </description></item>
        /// <item><description><para><b>Fail</b>: The task fails to be processed.</para>
        /// </description></item>
        /// <item><description><para><b>Processing</b>: The task is being processed.</para>
        /// </description></item>
        /// <item><description><para><b>Submitted</b>: The task is submitted and waiting to be processed.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("JobStatus")]
        [Validation(Required=false)]
        public string JobStatus { get; set; }

        /// <summary>
        /// <para>The extended parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;directOssAccess&quot;:true}</para>
        /// </summary>
        [NameInMap("Params")]
        [Validation(Required=false)]
        public string Params { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>11-DB8D-4A9A-875B-275798</b></b></b></para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        [NameInMap("Results")]
        [Validation(Required=false)]
        public QueryVideoCognitionJobResponseBodyResults Results { get; set; }
        public class QueryVideoCognitionJobResponseBodyResults : TeaModel {
            [NameInMap("result")]
            [Validation(Required=false)]
            public List<QueryVideoCognitionJobResponseBodyResultsResult> Result { get; set; }
            public class QueryVideoCognitionJobResponseBodyResultsResult : TeaModel {
                [NameInMap("Data")]
                [Validation(Required=false)]
                public string Data { get; set; }

                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the smart tagging template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>S00000101-100040</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

        /// <summary>
        /// <para>The custom user information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;userId&quot;:&quot;123432412831&quot;}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
