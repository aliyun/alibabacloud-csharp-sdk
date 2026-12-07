// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DAS20200116.Models
{
    public class GetInstanceInspectionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The details.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetInstanceInspectionsResponseBodyData Data { get; set; }
        public class GetInstanceInspectionsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of details.</para>
            /// </summary>
            [NameInMap("List")]
            [Validation(Required=false)]
            public List<GetInstanceInspectionsResponseBodyDataList> List { get; set; }
            public class GetInstanceInspectionsResponseBodyDataList : TeaModel {
                /// <summary>
                /// <para>The enabling status of autonomy features.</para>
                /// </summary>
                [NameInMap("AutoFunction")]
                [Validation(Required=false)]
                public GetInstanceInspectionsResponseBodyDataListAutoFunction AutoFunction { get; set; }
                public class GetInstanceInspectionsResponseBodyDataListAutoFunction : TeaModel {
                    /// <summary>
                    /// <para>The auto index creation and deletion status. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>0</b>: Disabled.</description></item>
                    /// <item><description><b>1</b>: Enabled.</description></item>
                    /// <item><description><b>2</b>: Not supported.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2</para>
                    /// </summary>
                    [NameInMap("AutoIndex")]
                    [Validation(Required=false)]
                    public int? AutoIndex { get; set; }

                    /// <summary>
                    /// <para>The automatic SQL throttling status. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>0</b>: Disabled.</description></item>
                    /// <item><description><b>1</b>: Enabled.</description></item>
                    /// <item><description><b>2</b>: Not supported.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2</para>
                    /// </summary>
                    [NameInMap("AutoLimitedSql")]
                    [Validation(Required=false)]
                    public int? AutoLimitedSql { get; set; }

                    /// <summary>
                    /// <para>The automatic fragment reclamation status. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>0</b>: Disabled.</description></item>
                    /// <item><description><b>1</b>: Enabled.</description></item>
                    /// <item><description><b>2</b>: Not supported.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("AutoResourceOptimize")]
                    [Validation(Required=false)]
                    public int? AutoResourceOptimize { get; set; }

                    /// <summary>
                    /// <para>The automatic elastic scaling status. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>0</b>: Disabled.</description></item>
                    /// <item><description><b>1</b>: Enabled.</description></item>
                    /// <item><description><b>2</b>: Not supported.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("AutoScale")]
                    [Validation(Required=false)]
                    public int? AutoScale { get; set; }

                    /// <summary>
                    /// <para>The event subscription status. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>0</b>: Disabled.</description></item>
                    /// <item><description><b>1</b>: Enabled.</description></item>
                    /// <item><description><b>2</b>: Not supported.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("EventSubscription")]
                    [Validation(Required=false)]
                    public int? EventSubscription { get; set; }

                }

                /// <summary>
                /// <para>The returned data.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{}</para>
                /// </summary>
                [NameInMap("Data")]
                [Validation(Required=false)]
                public Dictionary<string, object> Data { get; set; }

                /// <summary>
                /// <para>The DAS Enterprise Edition status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>0</b>: Disabled.</description></item>
                /// <item><description><b>1</b>: Enabled.</description></item>
                /// <item><description><b>2</b>: Not supported.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("EnableDasPro")]
                [Validation(Required=false)]
                public int? EnableDasPro { get; set; }

                /// <summary>
                /// <para>The end time of the task. The value is a UNIX timestamp in milliseconds.</para>
                /// <remarks>
                /// <para>The end time must be later than the start time.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>1608888296001</para>
                /// </summary>
                [NameInMap("EndTime")]
                [Validation(Required=false)]
                public long? EndTime { get; set; }

                /// <summary>
                /// <para>The creation time of the task. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1603247192000</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public long? GmtCreate { get; set; }

                /// <summary>
                /// <para>The instance information.</para>
                /// </summary>
                [NameInMap("Instance")]
                [Validation(Required=false)]
                public GetInstanceInspectionsResponseBodyDataListInstance Instance { get; set; }
                public class GetInstanceInspectionsResponseBodyDataListInstance : TeaModel {
                    /// <summary>
                    /// <para>The account ID. You can obtain the logon account ID on the <b>Security Settings</b> page of <b>Account Management</b> in the Alibaba Cloud Management Console.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>108398049688****</para>
                    /// </summary>
                    [NameInMap("AccountId")]
                    [Validation(Required=false)]
                    public string AccountId { get; set; }

                    /// <summary>
                    /// <para>The access mode of the instance. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>standard</b>: standard access mode.</description></item>
                    /// <item><description><b>safe</b>: database proxy mode.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>standard</para>
                    /// </summary>
                    [NameInMap("Category")]
                    [Validation(Required=false)]
                    public string Category { get; set; }

                    /// <summary>
                    /// <para>The CPU specifications. For example, a value of 8 indicates 8 CPU cores.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>8</para>
                    /// </summary>
                    [NameInMap("Cpu")]
                    [Validation(Required=false)]
                    public string Cpu { get; set; }

                    /// <summary>
                    /// <para>The database engine. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>MySQL</b></description></item>
                    /// <item><description><b>Redis</b></description></item>
                    /// <item><description><b>PolarDBMySQL</b></description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>MySQL</para>
                    /// </summary>
                    [NameInMap("Engine")]
                    [Validation(Required=false)]
                    public string Engine { get; set; }

                    /// <summary>
                    /// <para>The database engine version.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>8.0</para>
                    /// </summary>
                    [NameInMap("EngineVersion")]
                    [Validation(Required=false)]
                    public string EngineVersion { get; set; }

                    /// <summary>
                    /// <para>The instance name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>test-01</para>
                    /// </summary>
                    [NameInMap("InstanceAlias")]
                    [Validation(Required=false)]
                    public string InstanceAlias { get; set; }

                    /// <summary>
                    /// <para>The database service to which the instance belongs. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>RDS</b>: cloud instances.</description></item>
                    /// <item><description><b>ECS</b>: self-managed instances on ECS instances.</description></item>
                    /// <item><description><b>IDC</b>: self-managed instances in data centers.<remarks>
                    /// <para>IDC refers to a user data center.</para>
                    /// </remarks>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>RDS</para>
                    /// </summary>
                    [NameInMap("InstanceArea")]
                    [Validation(Required=false)]
                    public string InstanceArea { get; set; }

                    /// <summary>
                    /// <para>The instance type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>rds.mysql.s2.xlarge</para>
                    /// </summary>
                    [NameInMap("InstanceClass")]
                    [Validation(Required=false)]
                    public string InstanceClass { get; set; }

                    /// <summary>
                    /// <para>The instance ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>rm-bp10usoc1erj7****</para>
                    /// </summary>
                    [NameInMap("InstanceId")]
                    [Validation(Required=false)]
                    public string InstanceId { get; set; }

                    /// <summary>
                    /// <para>The memory size of the database. Unit: MB.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>32768</para>
                    /// </summary>
                    [NameInMap("Memory")]
                    [Validation(Required=false)]
                    public int? Memory { get; set; }

                    /// <summary>
                    /// <para>The network type of the instance.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>VPC</para>
                    /// </summary>
                    [NameInMap("NetworkType")]
                    [Validation(Required=false)]
                    public string NetworkType { get; set; }

                    /// <summary>
                    /// <para>The node ID of the instance.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>rm-bp10usoc1erj7****</para>
                    /// </summary>
                    [NameInMap("NodeId")]
                    [Validation(Required=false)]
                    public string NodeId { get; set; }

                    /// <summary>
                    /// <para>The region ID of the instance.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cn-hangzhou</para>
                    /// </summary>
                    [NameInMap("Region")]
                    [Validation(Required=false)]
                    public string Region { get; set; }

                    /// <summary>
                    /// <para>The storage capacity. Unit: GB.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>150</para>
                    /// </summary>
                    [NameInMap("Storage")]
                    [Validation(Required=false)]
                    public int? Storage { get; set; }

                    /// <summary>
                    /// <para>The UUID of the instance.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>hdm_3063db6792965c080a4bcb6e6304****</para>
                    /// </summary>
                    [NameInMap("Uuid")]
                    [Validation(Required=false)]
                    public string Uuid { get; set; }

                    /// <summary>
                    /// <para>The VPC ID of the instance.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>vpc-bp1knt7m55z9exoo7****</para>
                    /// </summary>
                    [NameInMap("VpcId")]
                    [Validation(Required=false)]
                    public string VpcId { get; set; }

                }

                /// <summary>
                /// <para>The inspection score.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("Score")]
                [Validation(Required=false)]
                public int? Score { get; set; }

                /// <summary>
                /// <para>The details of score deductions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{
                ///     &quot;BigTable&quot;: {
                ///         &quot;score&quot;: -8,
                ///         &quot;metric&quot;: &quot;BigTable&quot;,
                ///         &quot;module&quot;: &quot;InstanceStorage&quot;
                ///     },
                ///     &quot;SlowLogDanger&quot;: {
                ///         &quot;score&quot;: -30,
                ///         &quot;metric&quot;: &quot;SlowLogDanger&quot;,
                ///         &quot;module&quot;: &quot;InstanceSql&quot;
                ///     },
                ///     &quot;ThreadRunningWarning&quot;: {
                ///         &quot;score&quot;: -3,
                ///         &quot;metric&quot;: &quot;ThreadRunningWarning&quot;,
                ///         &quot;module&quot;: &quot;ThreadRunning&quot;
                ///     }
                /// }</para>
                /// </summary>
                [NameInMap("ScoreMap")]
                [Validation(Required=false)]
                public Dictionary<string, object> ScoreMap { get; set; }

                /// <summary>
                /// <para>The start time of the task. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1608888296000</para>
                /// </summary>
                [NameInMap("StartTime")]
                [Validation(Required=false)]
                public long? StartTime { get; set; }

                /// <summary>
                /// <para>The inspection task status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>0</b>: Pending execution.</description></item>
                /// <item><description><b>1</b>: Executing.</description></item>
                /// <item><description><b>2</b>: Inspection completed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("State")]
                [Validation(Required=false)]
                public int? State { get; set; }

                /// <summary>
                /// <para>The initiation type of the inspection task. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>0</b>: Automatic.</description></item>
                /// <item><description><b>1</b>: Manual.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("TaskType")]
                [Validation(Required=false)]
                public int? TaskType { get; set; }

            }

            /// <summary>
            /// <para>The page number. The value must be an integer greater than 0 and less than or equal to the maximum value of the Integer data type. Default value: 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNo")]
            [Validation(Required=false)]
            public long? PageNo { get; set; }

            /// <summary>
            /// <para>The maximum number of entries per page. Default value: 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public long? Total { get; set; }

        }

        /// <summary>
        /// <para>The returned message.</para>
        /// <remarks>
        /// <para>If the request is successful, Successful is returned. If the request fails, an error message such as an error code is returned.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B6D17591-B48B-4D31-9CD6-9B9796B2****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Specifies whether the request was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Successful.</description></item>
        /// <item><description><b>false</b>: Failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public string Success { get; set; }

    }

}
