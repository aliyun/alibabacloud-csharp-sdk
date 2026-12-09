// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20190315.Models
{
    public class DescribeDBResourceGroupResponseBody : TeaModel {
        /// <summary>
        /// <para>The cluster ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>am-bp1ub9grke1****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The list of resource group information.</para>
        /// </summary>
        [NameInMap("GroupsInfo")]
        [Validation(Required=false)]
        public List<DescribeDBResourceGroupResponseBodyGroupsInfo> GroupsInfo { get; set; }
        public class DescribeDBResourceGroupResponseBodyGroupsInfo : TeaModel {
            /// <summary>
            /// <para>The resource group mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Disable</b> (default): standard mode</description></item>
            /// <item><description><b>AutoScale</b>: auto scaling mode</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>AutoScale</para>
            /// </summary>
            [NameInMap("ClusterMode")]
            [Validation(Required=false)]
            public string ClusterMode { get; set; }

            /// <summary>
            /// <para>The resource specifications of a single cluster, in ACUs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>16ACU</para>
            /// </summary>
            [NameInMap("ClusterSizeResource")]
            [Validation(Required=false)]
            public string ClusterSizeResource { get; set; }

            /// <summary>
            /// <para>The endpoint of the resource group.</para>
            /// <remarks>
            /// <para>This parameter is returned only when Engine is set to SparkWarehouse.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>amv-bp1nw64y******.ads.aliyuncs.com</para>
            /// </summary>
            [NameInMap("ConnectionString")]
            [Validation(Required=false)]
            public string ConnectionString { get; set; }

            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-10-09 16:57:35.241</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The minimum elastic computing resources, in ACUs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>16ACU</para>
            /// </summary>
            [NameInMap("ElasticMinComputeResource")]
            [Validation(Required=false)]
            public string ElasticMinComputeResource { get; set; }

            /// <summary>
            /// <para>The resource group engine. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>AnalyticDB</b> (default): AnalyticDB for MySQL engine</description></item>
            /// <item><description><b>SparkWarehouse</b>: SparkWarehouse engine</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>AnalyticDB</para>
            /// </summary>
            [NameInMap("Engine")]
            [Validation(Required=false)]
            public string Engine { get; set; }

            /// <summary>
            /// <para>The configuration parameters for Spark applications, which apply to all Spark jobs executed in this resource group. To configure parameters for a specific Spark job, you can set them in the code when submitting the job.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;spark.adb.version&quot;:&quot;3.5&quot;}</para>
            /// </summary>
            [NameInMap("EngineParams")]
            [Validation(Required=false)]
            public Dictionary<string, object> EngineParams { get; set; }

            /// <summary>
            /// <para>The name of the resource group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>USER_DEFAULT</para>
            /// </summary>
            [NameInMap("GroupName")]
            [Validation(Required=false)]
            public string GroupName { get; set; }

            /// <summary>
            /// <para>The query type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>interactive</b> (default): interactive query mode</description></item>
            /// <item><description><b>batch</b>: batch query mode</description></item>
            /// <item><description><b>Job</b>: offline query mode</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>interactive</para>
            /// </summary>
            [NameInMap("GroupType")]
            [Validation(Required=false)]
            public string GroupType { get; set; }

            /// <summary>
            /// <para>The list of database accounts bound to the resource group.</para>
            /// </summary>
            [NameInMap("GroupUserList")]
            [Validation(Required=false)]
            public List<string> GroupUserList { get; set; }

            /// <summary>
            /// <para>The list of database accounts bound to the resource group. Multiple accounts are separated by commas (,).</para>
            /// 
            /// <b>Example:</b>
            /// <para>testb,testc</para>
            /// </summary>
            [NameInMap("GroupUsers")]
            [Validation(Required=false)]
            public string GroupUsers { get; set; }

            /// <summary>
            /// <para>The maximum number of clusters that can run in the resource group. The maximum value is 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("MaxClusterCount")]
            [Validation(Required=false)]
            public int? MaxClusterCount { get; set; }

            /// <summary>
            /// <para>The maximum reserved computing resources, in ACUs.</para>
            /// <list type="bullet">
            /// <item><description>When GroupType is set to <b>Interactive</b>, the maximum reserved computing resources is the currently unallocated resources of the cluster, and the step size is 16 ACUs.</description></item>
            /// <item><description>When GroupType is set to <b>Job</b>, the maximum reserved computing resources is the currently unallocated resources of the cluster, and the step size is 8 ACUs.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>32ACU</para>
            /// </summary>
            [NameInMap("MaxComputeResource")]
            [Validation(Required=false)]
            public string MaxComputeResource { get; set; }

            /// <summary>
            /// <para>The minimum number of clusters that must run in the resource group. The minimum value is 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("MinClusterCount")]
            [Validation(Required=false)]
            public int? MinClusterCount { get; set; }

            /// <summary>
            /// <para>The minimum reserved computing resources, in ACUs.</para>
            /// <list type="bullet">
            /// <item><description>When GroupType is set to <b>Interactive</b>, the minimum reserved computing resources is 16 ACUs.</description></item>
            /// <item><description>When GroupType is set to <b>Job</b>, the minimum reserved computing resources is 0 ACUs.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0ACU</para>
            /// </summary>
            [NameInMap("MinComputeResource")]
            [Validation(Required=false)]
            public string MinComputeResource { get; set; }

            /// <summary>
            /// <para>The number of nodes. Each node provides 16 cores and 64 GB of resources.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("NodeNum")]
            [Validation(Required=false)]
            public int? NodeNum { get; set; }

            /// <summary>
            /// <para>The port number of the resource group.</para>
            /// <remarks>
            /// <para>This parameter is returned only when Engine is set to SparkWarehouse.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>3306</para>
            /// </summary>
            [NameInMap("Port")]
            [Validation(Required=false)]
            public string Port { get; set; }

            /// <summary>
            /// <para>The number of running clusters in the resource group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("RunningClusterCount")]
            [Validation(Required=false)]
            public int? RunningClusterCount { get; set; }

            /// <summary>
            /// <para>The status of the resource group. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Pending</b>: creating</description></item>
            /// <item><description><b>Running</b>: running</description></item>
            /// <item><description><b>Scaling</b>: scaling</description></item>
            /// <item><description><b>Deleting</b>: deleting</description></item>
            /// <item><description><b>Deleted</b>: deleted</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The update time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-11-09 16:57:35.241</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1AD222E9-E606-4A42-BF6D-8A4442913CEF</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
