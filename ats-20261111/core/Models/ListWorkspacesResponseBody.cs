// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class ListWorkspacesResponseBody : TeaModel {
        /// <summary>
        /// <para>本次操作返回的业务数据，字段含义见下级参数。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListWorkspacesResponseBodyData Data { get; set; }
        public class ListWorkspacesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>是否还有下一页。为 true 时使用返回的 NextToken 继续查询。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("HasMore")]
            [Validation(Required=false)]
            public bool? HasMore { get; set; }

            /// <summary>
            /// <para>本页查询返回的记录列表。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Items")]
            [Validation(Required=false)]
            public List<ListWorkspacesResponseBodyDataItems> Items { get; set; }
            public class ListWorkspacesResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>客户VPC ID。</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-bp1example00000000001</para>
                /// </summary>
                [NameInMap("CustomerVpcId")]
                [Validation(Required=false)]
                public string CustomerVpcId { get; set; }

                /// <summary>
                /// <para>客户VPC地域。</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("CustomerVpcRegion")]
                [Validation(Required=false)]
                public string CustomerVpcRegion { get; set; }

                /// <summary>
                /// <para>对该条目内容或用途的说明。</para>
                /// 
                /// <b>Example:</b>
                /// <para>验证测试环境中的登录功能</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>名称。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>登录回归</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>地域 ID。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("RegionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>工作空间运行环境的汇总状态。</para>
                /// 
                /// <b>Example:</b>
                /// <para>READY</para>
                /// </summary>
                [NameInMap("RuntimeStatus")]
                [Validation(Required=false)]
                public string RuntimeStatus { get; set; }

                /// <summary>
                /// <para>测试网络。</para>
                /// </summary>
                [NameInMap("TestNetwork")]
                [Validation(Required=false)]
                public ListWorkspacesResponseBodyDataItemsTestNetwork TestNetwork { get; set; }
                public class ListWorkspacesResponseBodyDataItemsTestNetwork : TeaModel {
                    /// <summary>
                    /// <para>受影响的任务列表。</para>
                    /// </summary>
                    [NameInMap("AffectedTasks")]
                    [Validation(Required=false)]
                    public List<ListWorkspacesResponseBodyDataItemsTestNetworkAffectedTasks> AffectedTasks { get; set; }
                    public class ListWorkspacesResponseBodyDataItemsTestNetworkAffectedTasks : TeaModel {
                        /// <summary>
                        /// <para>名称。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>登录回归</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>任务 ID。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>f627f57a-8eda-5120-aa65-a5548a5e21f1</para>
                        /// </summary>
                        [NameInMap("TaskId")]
                        [Validation(Required=false)]
                        public string TaskId { get; set; }

                    }

                    /// <summary>
                    /// <para>模式。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SELECTED</para>
                    /// </summary>
                    [NameInMap("Mode")]
                    [Validation(Required=false)]
                    public string Mode { get; set; }

                    /// <summary>
                    /// <para>探测目标列表。</para>
                    /// </summary>
                    [NameInMap("ProbeTargets")]
                    [Validation(Required=false)]
                    public List<ListWorkspacesResponseBodyDataItemsTestNetworkProbeTargets> ProbeTargets { get; set; }
                    public class ListWorkspacesResponseBodyDataItemsTestNetworkProbeTargets : TeaModel {
                        /// <summary>
                        /// <para>探测目标的地址。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10.0.1.23</para>
                        /// </summary>
                        [NameInMap("Address")]
                        [Validation(Required=false)]
                        public string Address { get; set; }

                        /// <summary>
                        /// <para>最新尝试。</para>
                        /// </summary>
                        [NameInMap("LatestAttempt")]
                        [Validation(Required=false)]
                        public ListWorkspacesResponseBodyDataItemsTestNetworkProbeTargetsLatestAttempt LatestAttempt { get; set; }
                        public class ListWorkspacesResponseBodyDataItemsTestNetworkProbeTargetsLatestAttempt : TeaModel {
                            /// <summary>
                            /// <para>代码。</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>ResourceNotFound</para>
                            /// </summary>
                            [NameInMap("Code")]
                            [Validation(Required=false)]
                            public string Code { get; set; }

                            /// <summary>
                            /// <para>结束时刻，示例使用 ISO 8601 格式。</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2026-11-12T00:00:00Z</para>
                            /// </summary>
                            [NameInMap("FinishedAt")]
                            [Validation(Required=false)]
                            public string FinishedAt { get; set; }

                            /// <summary>
                            /// <para>是否历史。</para>
                            /// </summary>
                            [NameInMap("Historical")]
                            [Validation(Required=false)]
                            public bool? Historical { get; set; }

                            /// <summary>
                            /// <para>操作 ID。</para>
                            /// <para>This parameter is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>b192404c-4acf-58b3-97d9-5012b0773661</para>
                            /// </summary>
                            [NameInMap("OperationId")]
                            [Validation(Required=false)]
                            public string OperationId { get; set; }

                            /// <summary>
                            /// <para>开始时刻，示例使用 ISO 8601 格式。</para>
                            /// <para>This parameter is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2026-11-11T00:00:00Z</para>
                            /// </summary>
                            [NameInMap("StartedAt")]
                            [Validation(Required=false)]
                            public string StartedAt { get; set; }

                            /// <summary>
                            /// <para>当前资源或操作的处理状态。</para>
                            /// <para>This parameter is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>RUNNING</para>
                            /// </summary>
                            [NameInMap("Status")]
                            [Validation(Required=false)]
                            public string Status { get; set; }

                        }

                        /// <summary>
                        /// <para>TCP 探测的目标端口。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>443</para>
                        /// </summary>
                        [NameInMap("Port")]
                        [Validation(Required=false)]
                        public long? Port { get; set; }

                        /// <summary>
                        /// <para>目标 ID。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>a762c545-b02d-49e1-8ec7-5f820703b030</para>
                        /// </summary>
                        [NameInMap("TargetId")]
                        [Validation(Required=false)]
                        public string TargetId { get; set; }

                    }

                    /// <summary>
                    /// <para>就绪交换机 ID 列表。</para>
                    /// </summary>
                    [NameInMap("ReadySwitchIds")]
                    [Validation(Required=false)]
                    public List<string> ReadySwitchIds { get; set; }

                    /// <summary>
                    /// <para>修订版本。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("Revision")]
                    [Validation(Required=false)]
                    public long? Revision { get; set; }

                    /// <summary>
                    /// <para>路由错误。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>目标路由尚未就绪</para>
                    /// </summary>
                    [NameInMap("RouteError")]
                    [Validation(Required=false)]
                    public string RouteError { get; set; }

                    /// <summary>
                    /// <para>路由修订版本。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("RouteRevision")]
                    [Validation(Required=false)]
                    public long? RouteRevision { get; set; }

                    /// <summary>
                    /// <para>路由状态。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>READY</para>
                    /// </summary>
                    [NameInMap("RouteState")]
                    [Validation(Required=false)]
                    public string RouteState { get; set; }

                    /// <summary>
                    /// <para>安全分组 ID 列表。</para>
                    /// <para>This parameter is required.</para>
                    /// </summary>
                    [NameInMap("SecurityGroupIds")]
                    [Validation(Required=false)]
                    public List<string> SecurityGroupIds { get; set; }

                    /// <summary>
                    /// <para>交换机列表。</para>
                    /// <para>This parameter is required.</para>
                    /// </summary>
                    [NameInMap("Switches")]
                    [Validation(Required=false)]
                    public List<ListWorkspacesResponseBodyDataItemsTestNetworkSwitches> Switches { get; set; }
                    public class ListWorkspacesResponseBodyDataItemsTestNetworkSwitches : TeaModel {
                        /// <summary>
                        /// <para>网段。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>192.0.2.0/24</para>
                        /// </summary>
                        [NameInMap("Cidr")]
                        [Validation(Required=false)]
                        public string Cidr { get; set; }

                        /// <summary>
                        /// <para>交换机 ID。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>vsw-bp1example00000000001</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                    }

                    /// <summary>
                    /// <para>已验证路由修订版本。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("VerifiedRouteRevision")]
                    [Validation(Required=false)]
                    public long? VerifiedRouteRevision { get; set; }

                }

                /// <summary>
                /// <para>工作空间的唯一标识，可用于查询该空间下的测试资源。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>de608ced-5ecb-5e84-bb6a-ce3147af80f9</para>
                /// </summary>
                [NameInMap("WorkspaceId")]
                [Validation(Required=false)]
                public string WorkspaceId { get; set; }

            }

            /// <summary>
            /// <para>单页最多返回的记录数。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("MaxResults")]
            [Validation(Required=false)]
            public int? MaxResults { get; set; }

            /// <summary>
            /// <para>分页令牌。继续查询时沿用上一页返回的值，并保持筛选条件一致。</para>
            /// 
            /// <b>Example:</b>
            /// <para>eyJwYWdlIjoyfQ</para>
            /// </summary>
            [NameInMap("NextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

        }

        /// <summary>
        /// <para>请求的唯一标识，可用于定位本次调用。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>072a44b4-39bf-52c5-8427-55e9e2636c18</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
