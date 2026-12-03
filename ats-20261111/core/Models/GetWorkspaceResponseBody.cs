// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class GetWorkspaceResponseBody : TeaModel {
        /// <summary>
        /// <para>本次操作返回的业务数据，字段含义见下级参数。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetWorkspaceResponseBodyData Data { get; set; }
        public class GetWorkspaceResponseBodyData : TeaModel {
            /// <summary>
            /// <para>当前对象或工作空间支持的操作能力。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Capabilities")]
            [Validation(Required=false)]
            public GetWorkspaceResponseBodyDataCapabilities Capabilities { get; set; }
            public class GetWorkspaceResponseBodyDataCapabilities : TeaModel {
                /// <summary>
                /// <para>操作列表。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("Actions")]
                [Validation(Required=false)]
                public List<string> Actions { get; set; }

                /// <summary>
                /// <para>对象类型列表。</para>
                /// </summary>
                [NameInMap("ObjectTypes")]
                [Validation(Required=false)]
                public List<GetWorkspaceResponseBodyDataCapabilitiesObjectTypes> ObjectTypes { get; set; }
                public class GetWorkspaceResponseBodyDataCapabilitiesObjectTypes : TeaModel {
                    /// <summary>
                    /// <para>测试对象所属类型，用于区分 Web 应用、服务、智能体或技能。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>web_app</para>
                    /// </summary>
                    [NameInMap("ObjectType")]
                    [Validation(Required=false)]
                    public string ObjectType { get; set; }

                    /// <summary>
                    /// <para>是否支持基于该对象生成测试用例。</para>
                    /// <para>This parameter is required.</para>
                    /// </summary>
                    [NameInMap("SupportsCaseGeneration")]
                    [Validation(Required=false)]
                    public bool? SupportsCaseGeneration { get; set; }

                    /// <summary>
                    /// <para>是否支持通过对话发起测试。</para>
                    /// <para>This parameter is required.</para>
                    /// </summary>
                    [NameInMap("SupportsConversationTesting")]
                    [Validation(Required=false)]
                    public bool? SupportsConversationTesting { get; set; }

                    /// <summary>
                    /// <para>是否支持使用结构化测试任务。</para>
                    /// <para>This parameter is required.</para>
                    /// </summary>
                    [NameInMap("SupportsStructuredTesting")]
                    [Validation(Required=false)]
                    public bool? SupportsStructuredTesting { get; set; }

                }

                /// <summary>
                /// <para>协议版本。</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.0</para>
                /// </summary>
                [NameInMap("ProtocolVersion")]
                [Validation(Required=false)]
                public string ProtocolVersion { get; set; }

                /// <summary>
                /// <para>运行时输入版本。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("RuntimeInputVersion")]
                [Validation(Required=false)]
                public long? RuntimeInputVersion { get; set; }

                /// <summary>
                /// <para>是否支持事件恢复。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("SupportsEventResume")]
                [Validation(Required=false)]
                public bool? SupportsEventResume { get; set; }

                /// <summary>
                /// <para>上传用途列表。</para>
                /// </summary>
                [NameInMap("UploadPurposes")]
                [Validation(Required=false)]
                public List<string> UploadPurposes { get; set; }

            }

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
            /// <para>限制。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Limits")]
            [Validation(Required=false)]
            public GetWorkspaceResponseBodyDataLimits Limits { get; set; }
            public class GetWorkspaceResponseBodyDataLimits : TeaModel {
                /// <summary>
                /// <para>最大输入字符数。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("MaxInputCharacters")]
                [Validation(Required=false)]
                public long? MaxInputCharacters { get; set; }

                /// <summary>
                /// <para>最大响应字节数，单位为字节。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("MaxResponseBytes")]
                [Validation(Required=false)]
                public long? MaxResponseBytes { get; set; }

                /// <summary>
                /// <para>单页最多返回的记录数。</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("MaxResults")]
                [Validation(Required=false)]
                public long? MaxResults { get; set; }

                /// <summary>
                /// <para>流最大秒数，单位为秒。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("StreamMaxSeconds")]
                [Validation(Required=false)]
                public long? StreamMaxSeconds { get; set; }

            }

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
            /// <para>工作空间私网接入准备状态。</para>
            /// </summary>
            [NameInMap("PrivateNetworkSetup")]
            [Validation(Required=false)]
            public GetWorkspaceResponseBodyDataPrivateNetworkSetup PrivateNetworkSetup { get; set; }
            public class GetWorkspaceResponseBodyDataPrivateNetworkSetup : TeaModel {
                /// <summary>
                /// <para>探测或业务流量使用的源地址网段，采用 CIDR 表示。</para>
                /// </summary>
                [NameInMap("SourceCidrs")]
                [Validation(Required=false)]
                public List<string> SourceCidrs { get; set; }

                /// <summary>
                /// <para>状态。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PREPARING</para>
                /// </summary>
                [NameInMap("State")]
                [Validation(Required=false)]
                public string State { get; set; }

            }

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
            /// <para>修订版本。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Revision")]
            [Validation(Required=false)]
            public string Revision { get; set; }

            /// <summary>
            /// <para>测试网络。</para>
            /// </summary>
            [NameInMap("TestNetwork")]
            [Validation(Required=false)]
            public GetWorkspaceResponseBodyDataTestNetwork TestNetwork { get; set; }
            public class GetWorkspaceResponseBodyDataTestNetwork : TeaModel {
                /// <summary>
                /// <para>受影响的任务列表。</para>
                /// </summary>
                [NameInMap("AffectedTasks")]
                [Validation(Required=false)]
                public List<GetWorkspaceResponseBodyDataTestNetworkAffectedTasks> AffectedTasks { get; set; }
                public class GetWorkspaceResponseBodyDataTestNetworkAffectedTasks : TeaModel {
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
                public List<GetWorkspaceResponseBodyDataTestNetworkProbeTargets> ProbeTargets { get; set; }
                public class GetWorkspaceResponseBodyDataTestNetworkProbeTargets : TeaModel {
                    /// <summary>
                    /// <para>地址。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>app.example.com</para>
                    /// </summary>
                    [NameInMap("Address")]
                    [Validation(Required=false)]
                    public string Address { get; set; }

                    /// <summary>
                    /// <para>最新尝试。</para>
                    /// </summary>
                    [NameInMap("LatestAttempt")]
                    [Validation(Required=false)]
                    public GetWorkspaceResponseBodyDataTestNetworkProbeTargetsLatestAttempt LatestAttempt { get; set; }
                    public class GetWorkspaceResponseBodyDataTestNetworkProbeTargetsLatestAttempt : TeaModel {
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
                        /// <para>This parameter is required.</para>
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
                /// <para>This parameter is required.</para>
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
                /// <para>This parameter is required.</para>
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
                public List<GetWorkspaceResponseBodyDataTestNetworkSwitches> Switches { get; set; }
                public class GetWorkspaceResponseBodyDataTestNetworkSwitches : TeaModel {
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
                    /// <para>所引用资源的标识，须与引用类型匹配。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>124f1851-aa33-5046-9089-7cbf1149338e</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                }

                /// <summary>
                /// <para>已验证路由修订版本。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("VerifiedRouteRevision")]
                [Validation(Required=false)]
                public long? VerifiedRouteRevision { get; set; }

            }

            /// <summary>
            /// <para>工作空间 ID。使用目标工作空间的标识，可从 ListWorkspaces 的返回结果获取。</para>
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
