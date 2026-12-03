// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class GetVideoRemakeRenderJobResponseBody : TeaModel {
        /// <summary>
        /// <para>The job details. The results are returned incrementally as the job progresses through stages. Artifacts that are not yet generated may be empty.</para>
        /// </summary>
        [NameInMap("Job")]
        [Validation(Required=false)]
        public GetVideoRemakeRenderJobResponseBodyJob Job { get; set; }
        public class GetVideoRemakeRenderJobResponseBodyJob : TeaModel {
            /// <summary>
            /// <para>The error code. This field is empty if the job is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>InvalidMediaDuration</para>
            /// </summary>
            [NameInMap("ErrorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>The error message. This field is empty if the job is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Video remake preparing failed</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The ID of the viral video remake job.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0123456789abcdef0123456789abcdef</para>
            /// </summary>
            [NameInMap("JobId")]
            [Validation(Required=false)]
            public string JobId { get; set; }

            /// <summary>
            /// <para>The task result of the node, which includes partially or fully generated artifacts. Artifacts that are not yet generated are empty.</para>
            /// </summary>
            [NameInMap("JobResult")]
            [Validation(Required=false)]
            public GetVideoRemakeRenderJobResponseBodyJobJobResult JobResult { get; set; }
            public class GetVideoRemakeRenderJobResponseBodyJobJobResult : TeaModel {
                /// <summary>
                /// <para>The download URL of the JSON file for the content comprehension result.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example-bucket.oss-cn-shanghai.aliyuncs.com/comprehension-result.json">https://example-bucket.oss-cn-shanghai.aliyuncs.com/comprehension-result.json</a></para>
                /// </summary>
                [NameInMap("ComprehensionResult")]
                [Validation(Required=false)]
                public string ComprehensionResult { get; set; }

                /// <summary>
                /// <para>The rendered video result. This field is empty if no valid video is generated.</para>
                /// </summary>
                [NameInMap("Output")]
                [Validation(Required=false)]
                public GetVideoRemakeRenderJobResponseBodyJobJobResultOutput Output { get; set; }
                public class GetVideoRemakeRenderJobResponseBodyJobJobResultOutput : TeaModel {
                    /// <summary>
                    /// <para>The ID of the online editing project. You can use this ID to perform secondary editing on the rendered video. This field may be empty.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>8239345231244512***</para>
                    /// </summary>
                    [NameInMap("EditingProjectId")]
                    [Validation(Required=false)]
                    public string EditingProjectId { get; set; }

                    /// <summary>
                    /// <para>The voiceover language of the rendered video.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>zh</para>
                    /// </summary>
                    [NameInMap("Language")]
                    [Validation(Required=false)]
                    public string Language { get; set; }

                    /// <summary>
                    /// <para>The download URL of the rendered video.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para><a href="https://xxxx.mp4">https://xxxx.mp4</a></para>
                    /// </summary>
                    [NameInMap("MediaUrl")]
                    [Validation(Required=false)]
                    public string MediaUrl { get; set; }

                }

                /// <summary>
                /// <para>The download URL of the JSON file for the creative script.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/creative-script.json">https://example.com/creative-script.json</a></para>
                /// </summary>
                [NameInMap("ScriptResult")]
                [Validation(Required=false)]
                public string ScriptResult { get; set; }

            }

            /// <summary>
            /// <para>The remake type specified when the job was submitted. Valid values: structure-remake (structure remake) and element-remake (element remake).</para>
            /// 
            /// <b>Example:</b>
            /// <para>element-remake</para>
            /// </summary>
            [NameInMap("RemakeType")]
            [Validation(Required=false)]
            public string RemakeType { get; set; }

            /// <summary>
            /// <para>The current generation stage. Valid values: Preparing (preparation), Analyzing (content comprehension), Generating (creative script generation), and Rendering (rendering).</para>
            /// 
            /// <b>Example:</b>
            /// <para>Rendering</para>
            /// </summary>
            [NameInMap("Stage")]
            [Validation(Required=false)]
            public string Stage { get; set; }

            /// <summary>
            /// <para>The job status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Executing</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The user-defined data. The user data specified when the job was submitted is returned as is.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///   &quot;NotifyAddress&quot;: &quot;<a href="https://example.com/callback">https://example.com/callback</a>&quot;
            /// }</para>
            /// </summary>
            [NameInMap("UserData")]
            [Validation(Required=false)]
            public string UserData { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345678-1234-4321-ABCD-123456789012</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
