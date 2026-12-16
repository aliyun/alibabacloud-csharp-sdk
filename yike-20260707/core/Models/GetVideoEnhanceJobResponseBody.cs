// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class GetVideoEnhanceJobResponseBody : TeaModel {
        /// <summary>
        /// <para><b>[Deprecated]</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{}]</para>
        /// </summary>
        [NameInMap("Artifacts")]
        [Validation(Required=false)]
        public List<GetVideoEnhanceJobResponseBodyArtifacts> Artifacts { get; set; }
        public class GetVideoEnhanceJobResponseBodyArtifacts : TeaModel {
            /// <summary>
            /// <para>The artifact ID, which is the media asset ID. This parameter is returned only when the status is completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>xxxx77i16crgqtn96ip914bmixxxx</para>
            /// </summary>
            [NameInMap("AssetId")]
            [Validation(Required=false)]
            public string AssetId { get; set; }

            /// <summary>
            /// <para>The artifact name, which remains consistent across calls.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_pre</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The artifact status. Valid values: generating, completed, and failed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>generating</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The Asset Type (video).</para>
            /// 
            /// <b>Example:</b>
            /// <para>video</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The job details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Job")]
        [Validation(Required=false)]
        public GetVideoEnhanceJobResponseBodyJob Job { get; set; }
        public class GetVideoEnhanceJobResponseBodyJob : TeaModel {
            /// <summary>
            /// <para>The output codec. Valid values: H264 and H265.</para>
            /// 
            /// <b>Example:</b>
            /// <para>H264</para>
            /// </summary>
            [NameInMap("Codec")]
            [Validation(Required=false)]
            public string Codec { get; set; }

            /// <summary>
            /// <para>The time when the task was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-06T02:06:00Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The task result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("EnhanceResult")]
            [Validation(Required=false)]
            public GetVideoEnhanceJobResponseBodyJobEnhanceResult EnhanceResult { get; set; }
            public class GetVideoEnhanceJobResponseBodyJobEnhanceResult : TeaModel {
                /// <summary>
                /// <para>The size of the output file, in bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>201</para>
                /// </summary>
                [NameInMap("FileSize")]
                [Validation(Required=false)]
                public long? FileSize { get; set; }

                /// <summary>
                /// <para>The URL of the output file.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://xxxxxx">http://xxxxxx</a></para>
                /// </summary>
                [NameInMap("OutputUrl")]
                [Validation(Required=false)]
                public string OutputUrl { get; set; }

                /// <summary>
                /// <para>The signed download URL.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://xxxxxx">http://xxxxxx</a></para>
                /// </summary>
                [NameInMap("SignedUrl")]
                [Validation(Required=false)]
                public string SignedUrl { get; set; }

            }

            /// <summary>
            /// <para>The error code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>400</para>
            /// </summary>
            [NameInMap("ErrorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>The error message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Task processing failed.</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The time when the task was completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-25T01:48:48Z</para>
            /// </summary>
            [NameInMap("FinishTime")]
            [Validation(Required=false)]
            public string FinishTime { get; set; }

            /// <summary>
            /// <para>The input configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;Type&quot;:&quot;Media&quot;,&quot;Media&quot;:&quot;xxxxxxxx&quot;}</para>
            /// </summary>
            [NameInMap("Input")]
            [Validation(Required=false)]
            public string Input { get; set; }

            /// <summary>
            /// <para>The job ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0123456789abcdef0123456789abcdef</para>
            /// </summary>
            [NameInMap("JobId")]
            [Validation(Required=false)]
            public string JobId { get; set; }

            /// <summary>
            /// <para>The output media asset ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>b2fae2e0ec6371f19b2ce6e7c4586001</para>
            /// </summary>
            [NameInMap("MediaId")]
            [Validation(Required=false)]
            public string MediaId { get; set; }

            /// <summary>
            /// <para>The enhancement model type. Valid value: WonderVSR-Pro.</para>
            /// 
            /// <b>Example:</b>
            /// <para>WonderVSR-Pro</para>
            /// </summary>
            [NameInMap("Model")]
            [Validation(Required=false)]
            public string Model { get; set; }

            /// <summary>
            /// <para>The job name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The output configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;Type&quot;:&quot;Media&quot;}</para>
            /// </summary>
            [NameInMap("Output")]
            [Validation(Required=false)]
            public string Output { get; set; }

            /// <summary>
            /// <para>The task progress. Valid values: 0 to 100.</para>
            /// 
            /// <b>Example:</b>
            /// <para>89</para>
            /// </summary>
            [NameInMap("Progress")]
            [Validation(Required=false)]
            public int? Progress { get; set; }

            /// <summary>
            /// <para>The job status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Init: Initialized.</description></item>
            /// <item><description>Processing: Running.</description></item>
            /// <item><description>Success: Succeeded.</description></item>
            /// <item><description>Fail: Failed.</description></item>
            /// <item><description>Cancelled: Canceled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Processing</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The time when the task was submitted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-09-09T03:29:24Z</para>
            /// </summary>
            [NameInMap("SubmitTime")]
            [Validation(Required=false)]
            public string SubmitTime { get; set; }

            /// <summary>
            /// <para>The short edge of the target resolution.</para>
            /// 
            /// <b>Example:</b>
            /// <para>720</para>
            /// </summary>
            [NameInMap("TargetShortEdge")]
            [Validation(Required=false)]
            public int? TargetShortEdge { get; set; }

            /// <summary>
            /// <para>The user pass-through data.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("UserData")]
            [Validation(Required=false)]
            public string UserData { get; set; }

        }

        /// <summary>
        /// <para><b>[Deprecated]</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("Polling")]
        [Validation(Required=false)]
        public int? Polling { get; set; }

        /// <summary>
        /// <para>RequestId</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>63E8B7C7-4812-46AD-0FA56029AC86</b></b></para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
