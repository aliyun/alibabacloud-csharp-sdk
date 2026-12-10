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
            /// <para>当前运行环境的准备进度和云端状态。</para>
            /// </summary>
            [NameInMap("Provisioning")]
            [Validation(Required=false)]
            public GetWorkspaceResponseBodyDataProvisioning Provisioning { get; set; }
            public class GetWorkspaceResponseBodyDataProvisioning : TeaModel {
                /// <summary>
                /// <para>是否仍有准备步骤在执行或等待执行。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Active")]
                [Validation(Required=false)]
                public bool? Active { get; set; }

                /// <summary>
                /// <para>这条准备记录是否已归档。</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Archived")]
                [Validation(Required=false)]
                public bool? Archived { get; set; }

                /// <summary>
                /// <para>VPC 对等连接的准备进度。</para>
                /// </summary>
                [NameInMap("Peering")]
                [Validation(Required=false)]
                public GetWorkspaceResponseBodyDataProvisioningPeering Peering { get; set; }
                public class GetWorkspaceResponseBodyDataProvisioningPeering : TeaModel {
                    /// <summary>
                    /// <para>阻塞当前步骤的前置步骤标识。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>VPC</para>
                    /// </summary>
                    [NameInMap("BlockedBy")]
                    [Validation(Required=false)]
                    public string BlockedBy { get; set; }

                    /// <summary>
                    /// <para>补充说明当前进度的状态码。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>NAMESPACE_READY</para>
                    /// </summary>
                    [NameInMap("Detail")]
                    [Validation(Required=false)]
                    public string Detail { get; set; }

                    /// <summary>
                    /// <para>步骤或子项失败时的诊断信息。</para>
                    /// </summary>
                    [NameInMap("Issue")]
                    [Validation(Required=false)]
                    public GetWorkspaceResponseBodyDataProvisioningPeeringIssue Issue { get; set; }
                    public class GetWorkspaceResponseBodyDataProvisioningPeeringIssue : TeaModel {
                        /// <summary>
                        /// <para>发生错误时执行的操作。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ALLOCATE_CIDR</para>
                        /// </summary>
                        [NameInMap("Action")]
                        [Validation(Required=false)]
                        public string Action { get; set; }

                        /// <summary>
                        /// <para>本次操作的诊断错误码。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>CIDR_CONFLICT</para>
                        /// </summary>
                        [NameInMap("Code")]
                        [Validation(Required=false)]
                        public string Code { get; set; }

                        /// <summary>
                        /// <para>与候选网段重叠的地址段及其来源。</para>
                        /// </summary>
                        [NameInMap("Conflicts")]
                        [Validation(Required=false)]
                        public List<GetWorkspaceResponseBodyDataProvisioningPeeringIssueConflicts> Conflicts { get; set; }
                        public class GetWorkspaceResponseBodyDataProvisioningPeeringIssueConflicts : TeaModel {
                            /// <summary>
                            /// <para>发生重叠的 IPv4 网段。</para>
                            /// <para>This parameter is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>10.0.0.0/8</para>
                            /// </summary>
                            [NameInMap("Cidr")]
                            [Validation(Required=false)]
                            public string Cidr { get; set; }

                            /// <summary>
                            /// <para>冲突网段的来源：VPC、路由或已占用的地址段。</para>
                            /// <para>This parameter is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>ROUTE</para>
                            /// </summary>
                            [NameInMap("Source")]
                            [Validation(Required=false)]
                            public string Source { get; set; }

                            /// <summary>
                            /// <para>产生该路由的路由表 ID。</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>vtb-bp1example00000000001</para>
                            /// </summary>
                            [NameInMap("TableId")]
                            [Validation(Required=false)]
                            public string TableId { get; set; }

                        }

                        /// <summary>
                        /// <para>用于查询本次故障的诊断编号。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>9a8f246e-2767-4c38-bf44-b20b617a51c6</para>
                        /// </summary>
                        [NameInMap("DiagnosticId")]
                        [Validation(Required=false)]
                        public string DiagnosticId { get; set; }

                        /// <summary>
                        /// <para>操作失败的时间。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-12-01T08:15:00Z</para>
                        /// </summary>
                        [NameInMap("FailedAt")]
                        [Validation(Required=false)]
                        public string FailedAt { get; set; }

                        /// <summary>
                        /// <para>发生错误的操作子项标识。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>MODEL_CONNECTION</para>
                        /// </summary>
                        [NameInMap("Item")]
                        [Validation(Required=false)]
                        public string Item { get; set; }

                        /// <summary>
                        /// <para>分配中转网段所需的 IPv4 CIDR 前缀长度。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>24</para>
                        /// </summary>
                        [NameInMap("RequiredPrefix")]
                        [Validation(Required=false)]
                        public long? RequiredPrefix { get; set; }

                    }

                    /// <summary>
                    /// <para>该步骤下各个子项的执行进度。</para>
                    /// </summary>
                    [NameInMap("Items")]
                    [Validation(Required=false)]
                    public List<GetWorkspaceResponseBodyDataProvisioningPeeringItems> Items { get; set; }
                    public class GetWorkspaceResponseBodyDataProvisioningPeeringItems : TeaModel {
                        /// <summary>
                        /// <para>步骤或子项失败时的诊断信息。</para>
                        /// </summary>
                        [NameInMap("Issue")]
                        [Validation(Required=false)]
                        public GetWorkspaceResponseBodyDataProvisioningPeeringItemsIssue Issue { get; set; }
                        public class GetWorkspaceResponseBodyDataProvisioningPeeringItemsIssue : TeaModel {
                            /// <summary>
                            /// <para>发生错误时执行的操作。</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>ALLOCATE_CIDR</para>
                            /// </summary>
                            [NameInMap("Action")]
                            [Validation(Required=false)]
                            public string Action { get; set; }

                            /// <summary>
                            /// <para>本次操作的诊断错误码。</para>
                            /// <para>This parameter is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>CIDR_CONFLICT</para>
                            /// </summary>
                            [NameInMap("Code")]
                            [Validation(Required=false)]
                            public string Code { get; set; }

                            /// <summary>
                            /// <para>与候选网段重叠的地址段及其来源。</para>
                            /// </summary>
                            [NameInMap("Conflicts")]
                            [Validation(Required=false)]
                            public List<GetWorkspaceResponseBodyDataProvisioningPeeringItemsIssueConflicts> Conflicts { get; set; }
                            public class GetWorkspaceResponseBodyDataProvisioningPeeringItemsIssueConflicts : TeaModel {
                                /// <summary>
                                /// <para>发生重叠的 IPv4 网段。</para>
                                /// <para>This parameter is required.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>10.0.0.0/8</para>
                                /// </summary>
                                [NameInMap("Cidr")]
                                [Validation(Required=false)]
                                public string Cidr { get; set; }

                                /// <summary>
                                /// <para>冲突网段的来源：VPC、路由或已占用的地址段。</para>
                                /// <para>This parameter is required.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>ROUTE</para>
                                /// </summary>
                                [NameInMap("Source")]
                                [Validation(Required=false)]
                                public string Source { get; set; }

                                /// <summary>
                                /// <para>产生该路由的路由表 ID。</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>vtb-bp1example00000000001</para>
                                /// </summary>
                                [NameInMap("TableId")]
                                [Validation(Required=false)]
                                public string TableId { get; set; }

                            }

                            /// <summary>
                            /// <para>用于查询本次故障的诊断编号。</para>
                            /// <para>This parameter is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>9a8f246e-2767-4c38-bf44-b20b617a51c6</para>
                            /// </summary>
                            [NameInMap("DiagnosticId")]
                            [Validation(Required=false)]
                            public string DiagnosticId { get; set; }

                            /// <summary>
                            /// <para>操作失败的时间。</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2026-12-01T08:15:00Z</para>
                            /// </summary>
                            [NameInMap("FailedAt")]
                            [Validation(Required=false)]
                            public string FailedAt { get; set; }

                            /// <summary>
                            /// <para>发生错误的操作子项标识。</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>MODEL_CONNECTION</para>
                            /// </summary>
                            [NameInMap("Item")]
                            [Validation(Required=false)]
                            public string Item { get; set; }

                            /// <summary>
                            /// <para>分配中转网段所需的 IPv4 CIDR 前缀长度。</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>24</para>
                            /// </summary>
                            [NameInMap("RequiredPrefix")]
                            [Validation(Required=false)]
                            public long? RequiredPrefix { get; set; }

                        }

                        /// <summary>
                        /// <para>执行子项的名称。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>MODEL_CONNECTION</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>当前步骤或子项的状态。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>READY</para>
                        /// </summary>
                        [NameInMap("State")]
                        [Validation(Required=false)]
                        public string State { get; set; }

                    }

                    /// <summary>
                    /// <para>准备步骤的标识。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>WORKSPACE</para>
                    /// </summary>
                    [NameInMap("Kind")]
                    [Validation(Required=false)]
                    public string Kind { get; set; }

                    /// <summary>
                    /// <para>当前步骤或子项的状态。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>READY</para>
                    /// </summary>
                    [NameInMap("State")]
                    [Validation(Required=false)]
                    public string State { get; set; }

                    /// <summary>
                    /// <para>ATS 是否正在核验该步骤的云端状态。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("Verifying")]
                    [Validation(Required=false)]
                    public bool? Verifying { get; set; }

                }

                /// <summary>
                /// <para>运行环境最近一次核验的结果。</para>
                /// </summary>
                [NameInMap("Runtime")]
                [Validation(Required=false)]
                public GetWorkspaceResponseBodyDataProvisioningRuntime Runtime { get; set; }
                public class GetWorkspaceResponseBodyDataProvisioningRuntime : TeaModel {
                    /// <summary>
                    /// <para>当前是否允许重新准备运行环境。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("CanPrepare")]
                    [Validation(Required=false)]
                    public bool? CanPrepare { get; set; }

                    /// <summary>
                    /// <para>最后一次确认云端运行环境状态的时间。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-01T08:15:00Z</para>
                    /// </summary>
                    [NameInMap("ConfirmedAt")]
                    [Validation(Required=false)]
                    public string ConfirmedAt { get; set; }

                    /// <summary>
                    /// <para>用于查询本次故障的诊断编号。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>9a8f246e-2767-4c38-bf44-b20b617a51c6</para>
                    /// </summary>
                    [NameInMap("DiagnosticId")]
                    [Validation(Required=false)]
                    public string DiagnosticId { get; set; }

                    /// <summary>
                    /// <para>运行环境操作的错误码。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>NETWORK_DISABLED</para>
                    /// </summary>
                    [NameInMap("ErrorCode")]
                    [Validation(Required=false)]
                    public string ErrorCode { get; set; }

                    /// <summary>
                    /// <para>失败的运行环境操作 ID。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>9a8f246e-2767-4c38-bf44-b20b617a51c6</para>
                    /// </summary>
                    [NameInMap("FailedOperationId")]
                    [Validation(Required=false)]
                    public string FailedOperationId { get; set; }

                    /// <summary>
                    /// <para>运行环境的代次。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("Generation")]
                    [Validation(Required=false)]
                    public long? Generation { get; set; }

                    /// <summary>
                    /// <para>最近一次记录的云端状态。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Initialized</para>
                    /// </summary>
                    [NameInMap("LastStatus")]
                    [Validation(Required=false)]
                    public string LastStatus { get; set; }

                    /// <summary>
                    /// <para>当前公网工作空间的沙箱公网出口 IPv4，可用于配置被测服务的访问白名单。仅在当前运行环境的地址可核验时返回，重建后需核对地址。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>203.0.113.24</para>
                    /// </summary>
                    [NameInMap("PublicEgressIp")]
                    [Validation(Required=false)]
                    public string PublicEgressIp { get; set; }

                    /// <summary>
                    /// <para>当前步骤或子项的状态。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>READY</para>
                    /// </summary>
                    [NameInMap("State")]
                    [Validation(Required=false)]
                    public string State { get; set; }

                }

                /// <summary>
                /// <para>本次创建过程的主要步骤。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("Steps")]
                [Validation(Required=false)]
                public List<GetWorkspaceResponseBodyDataProvisioningSteps> Steps { get; set; }
                public class GetWorkspaceResponseBodyDataProvisioningSteps : TeaModel {
                    /// <summary>
                    /// <para>阻塞当前步骤的前置步骤标识。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>VPC</para>
                    /// </summary>
                    [NameInMap("BlockedBy")]
                    [Validation(Required=false)]
                    public string BlockedBy { get; set; }

                    /// <summary>
                    /// <para>补充说明当前进度的状态码。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>NAMESPACE_READY</para>
                    /// </summary>
                    [NameInMap("Detail")]
                    [Validation(Required=false)]
                    public string Detail { get; set; }

                    /// <summary>
                    /// <para>步骤或子项失败时的诊断信息。</para>
                    /// </summary>
                    [NameInMap("Issue")]
                    [Validation(Required=false)]
                    public GetWorkspaceResponseBodyDataProvisioningStepsIssue Issue { get; set; }
                    public class GetWorkspaceResponseBodyDataProvisioningStepsIssue : TeaModel {
                        /// <summary>
                        /// <para>发生错误时执行的操作。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ALLOCATE_CIDR</para>
                        /// </summary>
                        [NameInMap("Action")]
                        [Validation(Required=false)]
                        public string Action { get; set; }

                        /// <summary>
                        /// <para>本次操作的诊断错误码。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>CIDR_CONFLICT</para>
                        /// </summary>
                        [NameInMap("Code")]
                        [Validation(Required=false)]
                        public string Code { get; set; }

                        /// <summary>
                        /// <para>与候选网段重叠的地址段及其来源。</para>
                        /// </summary>
                        [NameInMap("Conflicts")]
                        [Validation(Required=false)]
                        public List<GetWorkspaceResponseBodyDataProvisioningStepsIssueConflicts> Conflicts { get; set; }
                        public class GetWorkspaceResponseBodyDataProvisioningStepsIssueConflicts : TeaModel {
                            /// <summary>
                            /// <para>发生重叠的 IPv4 网段。</para>
                            /// <para>This parameter is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>10.0.0.0/8</para>
                            /// </summary>
                            [NameInMap("Cidr")]
                            [Validation(Required=false)]
                            public string Cidr { get; set; }

                            /// <summary>
                            /// <para>冲突网段的来源：VPC、路由或已占用的地址段。</para>
                            /// <para>This parameter is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>ROUTE</para>
                            /// </summary>
                            [NameInMap("Source")]
                            [Validation(Required=false)]
                            public string Source { get; set; }

                            /// <summary>
                            /// <para>产生该路由的路由表 ID。</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>vtb-bp1example00000000001</para>
                            /// </summary>
                            [NameInMap("TableId")]
                            [Validation(Required=false)]
                            public string TableId { get; set; }

                        }

                        /// <summary>
                        /// <para>用于查询本次故障的诊断编号。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>9a8f246e-2767-4c38-bf44-b20b617a51c6</para>
                        /// </summary>
                        [NameInMap("DiagnosticId")]
                        [Validation(Required=false)]
                        public string DiagnosticId { get; set; }

                        /// <summary>
                        /// <para>操作失败的时间。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-12-01T08:15:00Z</para>
                        /// </summary>
                        [NameInMap("FailedAt")]
                        [Validation(Required=false)]
                        public string FailedAt { get; set; }

                        /// <summary>
                        /// <para>发生错误的操作子项标识。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>MODEL_CONNECTION</para>
                        /// </summary>
                        [NameInMap("Item")]
                        [Validation(Required=false)]
                        public string Item { get; set; }

                        /// <summary>
                        /// <para>分配中转网段所需的 IPv4 CIDR 前缀长度。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>24</para>
                        /// </summary>
                        [NameInMap("RequiredPrefix")]
                        [Validation(Required=false)]
                        public long? RequiredPrefix { get; set; }

                    }

                    /// <summary>
                    /// <para>该步骤下各个子项的执行进度。</para>
                    /// </summary>
                    [NameInMap("Items")]
                    [Validation(Required=false)]
                    public List<GetWorkspaceResponseBodyDataProvisioningStepsItems> Items { get; set; }
                    public class GetWorkspaceResponseBodyDataProvisioningStepsItems : TeaModel {
                        /// <summary>
                        /// <para>步骤或子项失败时的诊断信息。</para>
                        /// </summary>
                        [NameInMap("Issue")]
                        [Validation(Required=false)]
                        public GetWorkspaceResponseBodyDataProvisioningStepsItemsIssue Issue { get; set; }
                        public class GetWorkspaceResponseBodyDataProvisioningStepsItemsIssue : TeaModel {
                            /// <summary>
                            /// <para>发生错误时执行的操作。</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>ALLOCATE_CIDR</para>
                            /// </summary>
                            [NameInMap("Action")]
                            [Validation(Required=false)]
                            public string Action { get; set; }

                            /// <summary>
                            /// <para>本次操作的诊断错误码。</para>
                            /// <para>This parameter is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>CIDR_CONFLICT</para>
                            /// </summary>
                            [NameInMap("Code")]
                            [Validation(Required=false)]
                            public string Code { get; set; }

                            /// <summary>
                            /// <para>与候选网段重叠的地址段及其来源。</para>
                            /// </summary>
                            [NameInMap("Conflicts")]
                            [Validation(Required=false)]
                            public List<GetWorkspaceResponseBodyDataProvisioningStepsItemsIssueConflicts> Conflicts { get; set; }
                            public class GetWorkspaceResponseBodyDataProvisioningStepsItemsIssueConflicts : TeaModel {
                                /// <summary>
                                /// <para>发生重叠的 IPv4 网段。</para>
                                /// <para>This parameter is required.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>10.0.0.0/8</para>
                                /// </summary>
                                [NameInMap("Cidr")]
                                [Validation(Required=false)]
                                public string Cidr { get; set; }

                                /// <summary>
                                /// <para>冲突网段的来源：VPC、路由或已占用的地址段。</para>
                                /// <para>This parameter is required.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>ROUTE</para>
                                /// </summary>
                                [NameInMap("Source")]
                                [Validation(Required=false)]
                                public string Source { get; set; }

                                /// <summary>
                                /// <para>产生该路由的路由表 ID。</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>vtb-bp1example00000000001</para>
                                /// </summary>
                                [NameInMap("TableId")]
                                [Validation(Required=false)]
                                public string TableId { get; set; }

                            }

                            /// <summary>
                            /// <para>用于查询本次故障的诊断编号。</para>
                            /// <para>This parameter is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>9a8f246e-2767-4c38-bf44-b20b617a51c6</para>
                            /// </summary>
                            [NameInMap("DiagnosticId")]
                            [Validation(Required=false)]
                            public string DiagnosticId { get; set; }

                            /// <summary>
                            /// <para>操作失败的时间。</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2026-12-01T08:15:00Z</para>
                            /// </summary>
                            [NameInMap("FailedAt")]
                            [Validation(Required=false)]
                            public string FailedAt { get; set; }

                            /// <summary>
                            /// <para>发生错误的操作子项标识。</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>MODEL_CONNECTION</para>
                            /// </summary>
                            [NameInMap("Item")]
                            [Validation(Required=false)]
                            public string Item { get; set; }

                            /// <summary>
                            /// <para>分配中转网段所需的 IPv4 CIDR 前缀长度。</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>24</para>
                            /// </summary>
                            [NameInMap("RequiredPrefix")]
                            [Validation(Required=false)]
                            public long? RequiredPrefix { get; set; }

                        }

                        /// <summary>
                        /// <para>执行子项的名称。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>MODEL_CONNECTION</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>当前步骤或子项的状态。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>READY</para>
                        /// </summary>
                        [NameInMap("State")]
                        [Validation(Required=false)]
                        public string State { get; set; }

                    }

                    /// <summary>
                    /// <para>准备步骤的标识。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>WORKSPACE</para>
                    /// </summary>
                    [NameInMap("Kind")]
                    [Validation(Required=false)]
                    public string Kind { get; set; }

                    /// <summary>
                    /// <para>当前步骤或子项的状态。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>READY</para>
                    /// </summary>
                    [NameInMap("State")]
                    [Validation(Required=false)]
                    public string State { get; set; }

                    /// <summary>
                    /// <para>ATS 是否正在核验该步骤的云端状态。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("Verifying")]
                    [Validation(Required=false)]
                    public bool? Verifying { get; set; }

                }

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
