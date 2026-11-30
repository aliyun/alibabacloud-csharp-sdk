// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListSnapshotJobsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of jobs.</para>
        /// </summary>
        [NameInMap("Jobs")]
        [Validation(Required=false)]
        public List<ListSnapshotJobsResponseBodyJobs> Jobs { get; set; }
        public class ListSnapshotJobsResponseBodyJobs : TeaModel {
            /// <summary>
            /// <para>Specifies whether to capture snapshots asynchronously.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Async")]
            [Validation(Required=false)]
            public bool? Async { get; set; }

            /// <summary>
            /// <para>The number of snapshots.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The creation time. The time is in ISO 8601 format and uses UTC (ending with Z).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-07-12T16:17:54Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The time when the job was completed. The time is in ISO 8601 format and uses UTC (ending with Z).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-07-12T16:30:54Z</para>
            /// </summary>
            [NameInMap("FinishTime")]
            [Validation(Required=false)]
            public string FinishTime { get; set; }

            /// <summary>
            /// <para>The job input.</para>
            /// </summary>
            [NameInMap("Input")]
            [Validation(Required=false)]
            public ListSnapshotJobsResponseBodyJobsInput Input { get; set; }
            public class ListSnapshotJobsResponseBodyJobsInput : TeaModel {
                /// <summary>
                /// <para>The input media. If Type is set to OSS, enter the OSS URL. If Type is set to Media, enter the media asset ID.
                /// The OSS URL must follow these rules:</para>
                /// <list type="bullet">
                /// <item><description><para>OSS://bucket/object</para>
                /// </description></item>
                /// <item><description><para>http(s)://bucket.oss-[RegionId].aliyuncs.com/object</para>
                /// </description></item>
                /// </list>
                /// <para>In the URLs, bucket is the name of the OSS bucket that resides in the same region as the current project, and object is the file path.</para>
                /// 
                /// <b>Example:</b>
                /// <para>oss://bucket/object.mp4</para>
                /// </summary>
                [NameInMap("Media")]
                [Validation(Required=false)]
                public string Media { get; set; }

                /// <summary>
                /// <para>The input type. Valid values:</para>
                /// <ol>
                /// <item><description>OSS: URL of an OSS object</description></item>
                /// <item><description>Media: media asset ID</description></item>
                /// </ol>
                /// 
                /// <b>Example:</b>
                /// <para>OSS</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The job ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para><b><b>20b48fb04483915d4f2cd8ac</b></b></para>
            /// </summary>
            [NameInMap("JobId")]
            [Validation(Required=false)]
            public string JobId { get; set; }

            /// <summary>
            /// <para>The last modification time. The time is in ISO 8601 format and uses UTC (ending with Z).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-07-12T16:30:54Z</para>
            /// </summary>
            [NameInMap("ModifiedTime")]
            [Validation(Required=false)]
            public string ModifiedTime { get; set; }

            /// <summary>
            /// <para>The job name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SampleJob</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The job output.</para>
            /// </summary>
            [NameInMap("Output")]
            [Validation(Required=false)]
            public ListSnapshotJobsResponseBodyJobsOutput Output { get; set; }
            public class ListSnapshotJobsResponseBodyJobsOutput : TeaModel {
                /// <summary>
                /// <para>The output media. If Type is set to OSS, enter the OSS URL. If Type is set to Media, enter the media asset ID.
                /// The OSS URL must follow these rules:</para>
                /// <list type="bullet">
                /// <item><description><para>OSS://bucket/object</para>
                /// </description></item>
                /// <item><description><para>http(s)://bucket.oss-[RegionId].aliyuncs.com/object</para>
                /// </description></item>
                /// </list>
                /// <para>In the URLs, bucket is the name of the OSS bucket that resides in the same region as the current project, and object is the file path.</para>
                /// <list type="bullet">
                /// <item><description><para>When capturing multiple static snapshots, the object must contain the &quot;{Count}&quot; placeholder.</para>
                /// </description></item>
                /// <item><description><para>When capturing sprite snapshots, the object must contain the &quot;{TileCount}&quot; placeholder.</para>
                /// </description></item>
                /// <item><description><para>For WebVTT snapshots, the object extension must be &quot;.vtt&quot;.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://test-bucket.oss-cn-shanghai.aliyuncs.com/output-%7BCount%7D.jpg">http://test-bucket.oss-cn-shanghai.aliyuncs.com/output-{Count}.jpg</a></para>
                /// </summary>
                [NameInMap("Media")]
                [Validation(Required=false)]
                public string Media { get; set; }

                /// <summary>
                /// <para>The output type. Valid values:</para>
                /// <ol>
                /// <item><description>OSS: URL of an OSS object</description></item>
                /// <item><description>Media: media asset ID</description></item>
                /// </ol>
                /// 
                /// <b>Example:</b>
                /// <para>OSS</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The pipeline ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para><b><b>20b48fb04483915d4f2cd8ac</b></b></para>
            /// </summary>
            [NameInMap("PipelineId")]
            [Validation(Required=false)]
            public string PipelineId { get; set; }

            /// <summary>
            /// <para>The job status.</para>
            /// <list type="bullet">
            /// <item><description><para><b>Success</b>: Success.</para>
            /// </description></item>
            /// <item><description><para><b>Fail</b>: Failed.</para>
            /// </description></item>
            /// <item><description><para><b>Init</b>: Submitted.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Success</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The time when the job was submitted. The time is in ISO 8601 format and uses UTC (ending with Z).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-07-12T16:17:54Z</para>
            /// </summary>
            [NameInMap("SubmitTime")]
            [Validation(Required=false)]
            public string SubmitTime { get; set; }

            /// <summary>
            /// <para>The template ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para><b><b>20b48fb04483915d4f2cd8ac</b></b></para>
            /// </summary>
            [NameInMap("TemplateId")]
            [Validation(Required=false)]
            public string TemplateId { get; set; }

            /// <summary>
            /// <para>The trigger source of the request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>API</para>
            /// </summary>
            [NameInMap("TriggerSource")]
            [Validation(Required=false)]
            public string TriggerSource { get; set; }

            /// <summary>
            /// <para>The job type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sprite</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The pagination token for querying the next page.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>20b48fb04483915d4f2cd8ac</b></b></para>
        /// </summary>
        [NameInMap("NextPageToken")]
        [Validation(Required=false)]
        public string NextPageToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>11-DB8D-4A9A-875B-275798</b></b></b></para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
