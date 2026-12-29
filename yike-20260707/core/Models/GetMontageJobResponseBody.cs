// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class GetMontageJobResponseBody : TeaModel {
        /// <summary>
        /// <para>The intelligent video montage task information.</para>
        /// </summary>
        [NameInMap("MontageJob")]
        [Validation(Required=false)]
        public GetMontageJobResponseBodyMontageJob MontageJob { get; set; }
        public class GetMontageJobResponseBodyMontageJob : TeaModel {
            /// <summary>
            /// <para>The ID of the parent montage task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>montage_7a91****b5c6</para>
            /// </summary>
            [NameInMap("JobId")]
            [Validation(Required=false)]
            public string JobId { get; set; }

            /// <summary>
            /// <para>The ID of the editing project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6f2d****42aa</para>
            /// </summary>
            [NameInMap("ProjectId")]
            [Validation(Required=false)]
            public string ProjectId { get; set; }

            /// <summary>
            /// <para>The list of final videos. The value is a JSON array string that contains fields such as Url, MediaId, and Duration. The duration is measured in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;MediaId&quot;:&quot;92e2****23d2&quot;,&quot;Url&quot;:&quot;<a href="https://example.com/montage/output.mp4%22,%22Duration%22:30%7D%5D">https://example.com/montage/output.mp4&quot;,&quot;Duration&quot;:30}]</a></para>
            /// </summary>
            [NameInMap("ResultUrls")]
            [Validation(Required=false)]
            public string ResultUrls { get; set; }

            /// <summary>
            /// <para>The current stage of the task. Valid values: ShotsScript, MaterialSupplement, EditAssemble, and Completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Completed</para>
            /// </summary>
            [NameInMap("Stage")]
            [Validation(Required=false)]
            public string Stage { get; set; }

            /// <summary>
            /// <para>The status of the task. Valid values: Queued, Running, Succeeded, and Failed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Succeeded</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The list of timelines returned when only timelines are output. The value is a JSON array string that contains fields such as TimelineId and DownloadURL.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;TimelineId&quot;:&quot;92c5****20ab&quot;,&quot;DownloadURL&quot;:&quot;<a href="https://example.com/montage/timeline.json%22%7D%5D">https://example.com/montage/timeline.json&quot;}]</a></para>
            /// </summary>
            [NameInMap("Timelines")]
            [Validation(Required=false)]
            public string Timelines { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>07F3****BD42</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
