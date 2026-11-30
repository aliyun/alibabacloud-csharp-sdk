// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListDynamicImageJobsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of tasks.</para>
        /// </summary>
        [NameInMap("Jobs")]
        [Validation(Required=false)]
        public List<ListDynamicImageJobsResponseBodyJobs> Jobs { get; set; }
        public class ListDynamicImageJobsResponseBodyJobs : TeaModel {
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
            /// <para>The task completion time. The time is in ISO 8601 format and uses UTC (ending with Z).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-07-12T16:30:54Z</para>
            /// </summary>
            [NameInMap("FinishTime")]
            [Validation(Required=false)]
            public string FinishTime { get; set; }

            /// <summary>
            /// <para>The task input.</para>
            /// </summary>
            [NameInMap("Input")]
            [Validation(Required=false)]
            public ListDynamicImageJobsResponseBodyJobsInput Input { get; set; }
            public class ListDynamicImageJobsResponseBodyJobsInput : TeaModel {
                /// <summary>
                /// <para>The input media. OSS URLs and media asset IDs are supported. OSS URL formats:</para>
                /// <list type="bullet">
                /// <item><description>OSS://bucket/object</description></item>
                /// <item><description>http(s)://bucket.oss-[regionId].aliyuncs.com/object
                /// In the URLs, bucket is the name of the OSS bucket that resides in the same region as the current project, and object is the file path.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>oss://bucket/object</para>
                /// </summary>
                [NameInMap("Media")]
                [Validation(Required=false)]
                public string Media { get; set; }

                /// <summary>
                /// <para>The input type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>OSS: the OSS file URL.</description></item>
                /// <item><description>Media: the media asset ID.</description></item>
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
            /// <para>The animated image task ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para><b><b>cdb3e74639973036bc84</b></b></para>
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
            /// <para>The task name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SampleJob</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The task output.</para>
            /// </summary>
            [NameInMap("Output")]
            [Validation(Required=false)]
            public ListDynamicImageJobsResponseBodyJobsOutput Output { get; set; }
            public class ListDynamicImageJobsResponseBodyJobsOutput : TeaModel {
                /// <summary>
                /// <para>The output media. If Type is set to OSS, enter an OSS URL. If Type is set to Media, enter a media asset ID. OSS URL formats:</para>
                /// <list type="bullet">
                /// <item><description>OSS://bucket/object</description></item>
                /// <item><description>http(s)://bucket.oss-[RegionId].aliyuncs.com/object
                /// In the URLs, bucket is the name of the OSS bucket that resides in the same region as the current project, and object is the file path.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para><b><b>cdb3e74639973036bc84</b></b></para>
                /// </summary>
                [NameInMap("Media")]
                [Validation(Required=false)]
                public string Media { get; set; }

                /// <summary>
                /// <para>The output type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>OSS: the OSS file URL.</description></item>
                /// <item><description>Media: the media asset ID.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Media</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The pipeline ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para><b><b>cdb3e74639973036bc84</b></b></para>
            /// </summary>
            [NameInMap("PipelineId")]
            [Validation(Required=false)]
            public string PipelineId { get; set; }

            /// <summary>
            /// <para>The task status.</para>
            /// <list type="bullet">
            /// <item><description><para><b>Success</b>: Succeeded.</para>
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
            /// <para>The task submission time. The time is in ISO 8601 format and uses UTC (ending with Z).</para>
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
            /// <para><b><b>cdb3e74639973036bc84</b></b></para>
            /// </summary>
            [NameInMap("TemplateId")]
            [Validation(Required=false)]
            public string TemplateId { get; set; }

            /// <summary>
            /// <para>The request trigger source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>API</para>
            /// </summary>
            [NameInMap("TriggerSource")]
            [Validation(Required=false)]
            public string TriggerSource { get; set; }

        }

        /// <summary>
        /// <para>The pagination token for the next page.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>cdb3e74639973036bc84</b></b></para>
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
