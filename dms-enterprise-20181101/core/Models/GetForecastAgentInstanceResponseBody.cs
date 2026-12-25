// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class GetForecastAgentInstanceResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The error message returned if the request failed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>0C1CB646-1DE4-4AD0-B4A4-7D47DD52E931</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The Dify-related information.</para>
        /// </summary>
        [NameInMap("Root")]
        [Validation(Required=false)]
        public GetForecastAgentInstanceResponseBodyRoot Root { get; set; }
        public class GetForecastAgentInstanceResponseBodyRoot : TeaModel {
            /// <summary>
            /// <para>Indicates whether the budget name already exists.</para>
            /// 
            /// <b>Example:</b>
            /// <para>True</para>
            /// </summary>
            [NameInMap("Exists")]
            [Validation(Required=false)]
            public bool? Exists { get; set; }

            /// <summary>
            /// <para>The instance alias.</para>
            /// </summary>
            [NameInMap("Instances")]
            [Validation(Required=false)]
            public List<GetForecastAgentInstanceResponseBodyRootInstances> Instances { get; set; }
            public class GetForecastAgentInstanceResponseBodyRootInstances : TeaModel {
                /// <summary>
                /// <para>The current step number of the task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PRE_CHECK</para>
                /// </summary>
                [NameInMap("CurrentStep")]
                [Validation(Required=false)]
                public string CurrentStep { get; set; }

                /// <summary>
                /// <para>The failure message. This field is returned if the creation failed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>forecast agent provision failed, id</para>
                /// </summary>
                [NameInMap("FailureMessage")]
                [Validation(Required=false)]
                public string FailureMessage { get; set; }

                /// <summary>
                /// <para>The image version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>xuanwoali69a-80C320G-20250606-slave0527</para>
                /// </summary>
                [NameInMap("ImageVersion")]
                [Validation(Required=false)]
                public string ImageVersion { get; set; }

                /// <summary>
                /// <para>The unique identifier of the database backup client on the destination server for restoration.</para>
                /// <remarks>
                /// <para>You can call the <a href="~~DescribeUniBackupDatabase~~">DescribeUniBackupDatabase</a> operation to obtain this parameter.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <hr>
                /// </summary>
                [NameInMap("InstanceUuid")]
                [Validation(Required=false)]
                public string InstanceUuid { get; set; }

                /// <summary>
                /// <para>The DMS service region. For valid values, see <a href="https://help.aliyun.com/document_detail/198107.html">RegionID parameter description</a>.</para>
                /// <remarks>
                /// <para>Select the region closest to your application.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("RegionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>The filter condition for task running status groups.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ON_LINE</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The task ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>201806739596800</para>
                /// </summary>
                [NameInMap("TaskId")]
                [Validation(Required=false)]
                public string TaskId { get; set; }

            }

        }

        /// <summary>
        /// <para>Indicates whether the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
