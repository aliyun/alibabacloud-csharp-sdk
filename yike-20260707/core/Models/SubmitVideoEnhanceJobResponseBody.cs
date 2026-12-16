// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class SubmitVideoEnhanceJobResponseBody : TeaModel {
        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{}]</para>
        /// </summary>
        [NameInMap("Artifacts")]
        [Validation(Required=false)]
        public List<SubmitVideoEnhanceJobResponseBodyArtifacts> Artifacts { get; set; }
        public class SubmitVideoEnhanceJobResponseBodyArtifacts : TeaModel {
            /// <summary>
            /// <para>The ID of the artifact, which is the media asset ID. This parameter is returned when the artifact status is completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1980</para>
            /// </summary>
            [NameInMap("AssetId")]
            [Validation(Required=false)]
            public string AssetId { get; set; }

            /// <summary>
            /// <para>The name of the artifact. The name remains consistent across calls.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_00x</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The status of the artifact. Valid values: generating, completed, and failed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>generating</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The asset type. Valid value: video.</para>
            /// 
            /// <b>Example:</b>
            /// <para>image</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The task details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Job")]
        [Validation(Required=false)]
        public SubmitVideoEnhanceJobResponseBodyJob Job { get; set; }
        public class SubmitVideoEnhanceJobResponseBodyJob : TeaModel {
            /// <summary>
            /// <para>The output codec. Valid values: <c>H264</c> and <c>H265</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>H264</para>
            /// </summary>
            [NameInMap("Codec")]
            [Validation(Required=false)]
            public string Codec { get; set; }

            /// <summary>
            /// <para>The ID of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0123456789abcdef0123456789abcdef</para>
            /// </summary>
            [NameInMap("JobId")]
            [Validation(Required=false)]
            public string JobId { get; set; }

            /// <summary>
            /// <para>The media asset ID in Wanjing Yike.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c77204b0b30671f1a21be7f6c5496302</para>
            /// </summary>
            [NameInMap("MediaId")]
            [Validation(Required=false)]
            public string MediaId { get; set; }

            /// <summary>
            /// <para>The enhancement model type. Valid value: <c>WonderVSR-Pro</c>. This parameter is returned only if the Model parameter is specified when the task is submitted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>WonderVSR-Pro</para>
            /// </summary>
            [NameInMap("Model")]
            [Validation(Required=false)]
            public string Model { get; set; }

            /// <summary>
            /// <para>The name of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The status of the task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Init: The task is initialized.</description></item>
            /// <item><description>Processing: The task is running.</description></item>
            /// <item><description>Success: The task is successful.</description></item>
            /// <item><description>Fail: The task failed.</description></item>
            /// <item><description>Cancelled: The task is canceled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Processing</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The target short edge of the resolution.</para>
            /// 
            /// <b>Example:</b>
            /// <para>720</para>
            /// </summary>
            [NameInMap("TargetShortEdge")]
            [Validation(Required=false)]
            public int? TargetShortEdge { get; set; }

        }

        /// <summary>
        /// <para>The ID of the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ag_3e761e9d1140c42a1b7****</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>63E8B7C7-4812-46AD-0FA56029AC86</b></b></para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
