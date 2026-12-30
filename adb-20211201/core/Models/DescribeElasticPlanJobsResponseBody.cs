// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class DescribeElasticPlanJobsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of jobs.</para>
        /// </summary>
        [NameInMap("Jobs")]
        [Validation(Required=false)]
        public List<DescribeElasticPlanJobsResponseBodyJobs> Jobs { get; set; }
        public class DescribeElasticPlanJobsResponseBodyJobs : TeaModel {
            /// <summary>
            /// <para>The elastic resources.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>If Type is set to EXECUTOR, this parameter indicates the elastic resources of the current resource group.</description></item>
            /// <item><description>If Type is set to WORKER, this parameter indicates the total elastic storage resources of the current cluster.</description></item>
            /// </list>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>16ACU</para>
            /// </summary>
            [NameInMap("ElasticAcu")]
            [Validation(Required=false)]
            public string ElasticAcu { get; set; }

            /// <summary>
            /// <para>The name of the elastic plan.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("ElasticPlanName")]
            [Validation(Required=false)]
            public string ElasticPlanName { get; set; }

            /// <summary>
            /// <para>The end time of the job.</para>
            /// <remarks>
            /// <para>The time is in the yyyy-MM-ddTHH:mm:ssZ format.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>2022-01-01T12:01:00Z</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <para>The number of instances.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>If Type is set to EXECUTOR, this parameter indicates the current number of compute nodes.</description></item>
            /// <item><description>If Type is set to WORKER, this parameter indicates the number of storage replica sets in the current cluster.</description></item>
            /// </list>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("InstanceSize")]
            [Validation(Required=false)]
            public int? InstanceSize { get; set; }

            /// <summary>
            /// <para>The reserved resources.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>If Type is set to EXECUTOR, this parameter indicates the reserved resources of the current resource group.</description></item>
            /// <item><description>If Type is set to WORKER, this parameter indicates the total reserved storage resources of the current cluster.</description></item>
            /// </list>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>16ACU</para>
            /// </summary>
            [NameInMap("ReserveAcu")]
            [Validation(Required=false)]
            public string ReserveAcu { get; set; }

            /// <summary>
            /// <para>The name of the resource group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("ResourceGroupName")]
            [Validation(Required=false)]
            public string ResourceGroupName { get; set; }

            /// <summary>
            /// <para>The start time of the job.</para>
            /// <remarks>
            /// <para>The time is in the yyyy-MM-ddTHH:mm:ssZ format.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>2022-01-01T11:01:00Z</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

            /// <summary>
            /// <para>The job status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>RUNNING: The job is running.</description></item>
            /// <item><description>SUCCESSFUL: The job succeeded.</description></item>
            /// <item><description>FAILED: The job failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESSFUL</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The target specifications.</para>
            /// 
            /// <b>Example:</b>
            /// <para>32ACU</para>
            /// </summary>
            [NameInMap("TargetSize")]
            [Validation(Required=false)]
            public string TargetSize { get; set; }

            /// <summary>
            /// <para>The total resources.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>If Type is set to EXECUTOR, this parameter indicates the total compute resources of the resource group.</description></item>
            /// <item><description>If Type is set to WORKER, this parameter indicates the total storage resources of the cluster.</description></item>
            /// </list>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>32ACU</para>
            /// </summary>
            [NameInMap("TotalAcu")]
            [Validation(Required=false)]
            public string TotalAcu { get; set; }

            /// <summary>
            /// <para>The elastic plan job type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>EXECUTORE: The Interactive resource group type, which is the compute resource type.</description></item>
            /// <item><description>WORKER: The storage acceleration service (EIU).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>EXECUTOR</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A5C433C2-001F-58E3-99F5-3274C14DF8BD</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of jobs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>15</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
