// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class GetSessionResponseBody : TeaModel {
        /// <summary>
        /// <para>本次操作返回的业务数据，字段含义见下级参数。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetSessionResponseBodyData Data { get; set; }
        public class GetSessionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>活跃运行 ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>bdcda07b-ec15-5ca6-9326-4a5e61cdf194</para>
            /// </summary>
            [NameInMap("ActiveRunId")]
            [Validation(Required=false)]
            public string ActiveRunId { get; set; }

            /// <summary>
            /// <para>是否归档。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Archived")]
            [Validation(Required=false)]
            public bool? Archived { get; set; }

            /// <summary>
            /// <para>会话归档时间。仅在已归档且有时间记录时返回。</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-11T00:00:00Z</para>
            /// </summary>
            [NameInMap("ArchivedAt")]
            [Validation(Required=false)]
            public string ArchivedAt { get; set; }

            /// <summary>
            /// <para>当前对象或工作空间支持的操作能力。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Capabilities")]
            [Validation(Required=false)]
            public GetSessionResponseBodyDataCapabilities Capabilities { get; set; }
            public class GetSessionResponseBodyDataCapabilities : TeaModel {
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
                public List<GetSessionResponseBodyDataCapabilitiesObjectTypes> ObjectTypes { get; set; }
                public class GetSessionResponseBodyDataCapabilitiesObjectTypes : TeaModel {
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
            /// <para>创建时刻，示例使用 ISO 8601 格式。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-11T00:00:00Z</para>
            /// </summary>
            [NameInMap("CreatedAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>是否还有下一页。为 true 时使用返回的 NextToken 继续查询。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("HasMore")]
            [Validation(Required=false)]
            public bool? HasMore { get; set; }

            /// <summary>
            /// <para>当前会话水位。重建指定轮快照后使用 RequestedRun.LastSequence 续流。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("LastSequence")]
            [Validation(Required=false)]
            public string LastSequence { get; set; }

            /// <summary>
            /// <para>最新运行 ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>ae8679b3-1e19-5c9d-8a66-759a44e8e3c7</para>
            /// </summary>
            [NameInMap("LatestRunId")]
            [Validation(Required=false)]
            public string LatestRunId { get; set; }

            /// <summary>
            /// <para>当前生命周期版本标签。归档或删除前原样回传，保留标签内的引号。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>&quot;lifecycle-1&quot;</para>
            /// </summary>
            [NameInMap("LifecycleETag")]
            [Validation(Required=false)]
            public string LifecycleETag { get; set; }

            /// <summary>
            /// <para>从旧到新排列的近期消息。空会话返回空数组。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Messages")]
            [Validation(Required=false)]
            public List<GetSessionResponseBodyDataMessages> Messages { get; set; }
            public class GetSessionResponseBodyDataMessages : TeaModel {
                /// <summary>
                /// <para>创建时刻，示例使用 ISO 8601 格式。</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-11T00:00:00Z</para>
                /// </summary>
                [NameInMap("CreatedAt")]
                [Validation(Required=false)]
                public string CreatedAt { get; set; }

                /// <summary>
                /// <para>不透明字符串。适用于用户及服务端分配的助手消息标识。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7a048d11-7db9-51e0-ae5d-2014369051d6</para>
                /// </summary>
                [NameInMap("MessageId")]
                [Validation(Required=false)]
                public string MessageId { get; set; }

                /// <summary>
                /// <para>角色。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>user</para>
                /// </summary>
                [NameInMap("Role")]
                [Validation(Required=false)]
                public string Role { get; set; }

                /// <summary>
                /// <para>运行 ID。</para>
                /// 
                /// <b>Example:</b>
                /// <para>1cf936e7-dad9-5e91-97aa-b50a6c958174</para>
                /// </summary>
                [NameInMap("RunId")]
                [Validation(Required=false)]
                public string RunId { get; set; }

                /// <summary>
                /// <para>仅补充输入消息携带，状态变化时按 InputId 更新对应消息。</para>
                /// </summary>
                [NameInMap("RuntimeInput")]
                [Validation(Required=false)]
                public GetSessionResponseBodyDataMessagesRuntimeInput RuntimeInput { get; set; }
                public class GetSessionResponseBodyDataMessagesRuntimeInput : TeaModel {
                    /// <summary>
                    /// <para>调用方提交的补充输入标识。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3be6bfba-66b0-524a-8e02-c5a88f5b71dc</para>
                    /// </summary>
                    [NameInMap("InputId")]
                    [Validation(Required=false)]
                    public string InputId { get; set; }

                    /// <summary>
                    /// <para>该输入在目标轮内的受理顺序，从 1 开始。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("Ordinal")]
                    [Validation(Required=false)]
                    public long? Ordinal { get; set; }

                    /// <summary>
                    /// <para>服务端提供的处理说明，有值时返回。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>继续执行</para>
                    /// </summary>
                    [NameInMap("Reply")]
                    [Validation(Required=false)]
                    public string Reply { get; set; }

                    /// <summary>
                    /// <para>这条补充输入的处理状态。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>accepted</para>
                    /// </summary>
                    [NameInMap("Status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                }

                /// <summary>
                /// <para>文本。</para>
                /// 
                /// <b>Example:</b>
                /// <para>验证登录是否成功</para>
                /// </summary>
                [NameInMap("Text")]
                [Validation(Required=false)]
                public string Text { get; set; }

            }

            /// <summary>
            /// <para>会话的新任务使用的模型档位。无法确定时省略。</para>
            /// 
            /// <b>Example:</b>
            /// <para>fast</para>
            /// </summary>
            [NameInMap("ModelTier")]
            [Validation(Required=false)]
            public string ModelTier { get; set; }

            /// <summary>
            /// <para>HasMore 为 true 时返回。在同一会话或相同列表筛选条件下原样续页。</para>
            /// 
            /// <b>Example:</b>
            /// <para>eyJwYWdlIjoyfQ</para>
            /// </summary>
            [NameInMap("NextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

            /// <summary>
            /// <para>待处理中断。</para>
            /// </summary>
            [NameInMap("PendingInterrupt")]
            [Validation(Required=false)]
            public GetSessionResponseBodyDataPendingInterrupt PendingInterrupt { get; set; }
            public class GetSessionResponseBodyDataPendingInterrupt : TeaModel {
                /// <summary>
                /// <para>AnswerSchema 为领域提供的 JSON Schema。原样读取自定义属性名和值，用于验证 resolved 时的 Payload。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("AnswerSchema")]
                [Validation(Required=false)]
                public Dictionary<string, object> AnswerSchema { get; set; }

                /// <summary>
                /// <para>本次执行确认需要核对的授权范围。</para>
                /// </summary>
                [NameInMap("AuthorizationScope")]
                [Validation(Required=false)]
                public GetSessionResponseBodyDataPendingInterruptAuthorizationScope AuthorizationScope { get; set; }
                public class GetSessionResponseBodyDataPendingInterruptAuthorizationScope : TeaModel {
                    /// <summary>
                    /// <para>本次请求执行的动作。</para>
                    /// <para>This parameter is required.</para>
                    /// </summary>
                    [NameInMap("Actions")]
                    [Validation(Required=false)]
                    public List<string> Actions { get; set; }

                    /// <summary>
                    /// <para>执行所用环境。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>staging</para>
                    /// </summary>
                    [NameInMap("Environment")]
                    [Validation(Required=false)]
                    public string Environment { get; set; }

                    /// <summary>
                    /// <para>允许修改的资产标识，可为空数组。</para>
                    /// <para>This parameter is required.</para>
                    /// </summary>
                    [NameInMap("ModificationAssets")]
                    [Validation(Required=false)]
                    public List<string> ModificationAssets { get; set; }

                    /// <summary>
                    /// <para>模板授权覆盖的轮数，有值时返回。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("RoundCount")]
                    [Validation(Required=false)]
                    public long? RoundCount { get; set; }

                    /// <summary>
                    /// <para>授权范围模板摘要，有值时返回。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>b852c87ce9332466257a5514f3955783ab51372e707a6da8026cd14e8c865d9c</para>
                    /// </summary>
                    [NameInMap("ScopeTemplateDigest")]
                    [Validation(Required=false)]
                    public string ScopeTemplateDigest { get; set; }

                    /// <summary>
                    /// <para>被授权的目标标识。</para>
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
                /// <para>本次待办绑定的业务测试任务。使用 Id 读取 GetTestingTask。</para>
                /// </summary>
                [NameInMap("BusinessTaskRef")]
                [Validation(Required=false)]
                public GetSessionResponseBodyDataPendingInterruptBusinessTaskRef BusinessTaskRef { get; set; }
                public class GetSessionResponseBodyDataPendingInterruptBusinessTaskRef : TeaModel {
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

                    /// <summary>
                    /// <para>该业务任务在本次绑定时的计划版本，有持久化版本时返回。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("PlanRevision")]
                    [Validation(Required=false)]
                    public long? PlanRevision { get; set; }

                    /// <summary>
                    /// <para>类型。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>testing_task</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>决策类别。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>confirm</para>
                /// </summary>
                [NameInMap("DecisionKind")]
                [Validation(Required=false)]
                public string DecisionKind { get; set; }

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
                /// <para>本次执行确认采用的默认策略。</para>
                /// </summary>
                [NameInMap("ExecutionStrategy")]
                [Validation(Required=false)]
                public GetSessionResponseBodyDataPendingInterruptExecutionStrategy ExecutionStrategy { get; set; }
                public class GetSessionResponseBodyDataPendingInterruptExecutionStrategy : TeaModel {
                    /// <summary>
                    /// <para>并行用例数。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2</para>
                    /// </summary>
                    [NameInMap("CaseConcurrency")]
                    [Validation(Required=false)]
                    public long? CaseConcurrency { get; set; }

                    /// <summary>
                    /// <para>执行超时，单位为秒，可含小数且必须大于零。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>60</para>
                    /// </summary>
                    [NameInMap("TimeoutSeconds")]
                    [Validation(Required=false)]
                    public double? TimeoutSeconds { get; set; }

                }

                /// <summary>
                /// <para>过期时刻，示例使用 ISO 8601 格式。</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-12T00:00:00Z</para>
                /// </summary>
                [NameInMap("ExpiresAt")]
                [Validation(Required=false)]
                public string ExpiresAt { get; set; }

                /// <summary>
                /// <para>中断 ID。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>13d81395-d3b1-5966-828e-a579284fe723</para>
                /// </summary>
                [NameInMap("InterruptId")]
                [Validation(Required=false)]
                public string InterruptId { get; set; }

                /// <summary>
                /// <para>本次待办绑定的业务计划版本。可与报告引用的 PlanRevision 匹配。</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("PlanRevision")]
                [Validation(Required=false)]
                public long? PlanRevision { get; set; }

                /// <summary>
                /// <para>范围摘要值。</para>
                /// 
                /// <b>Example:</b>
                /// <para>b852c87ce9332466257a5514f3955783ab51372e707a6da8026cd14e8c865d9c</para>
                /// </summary>
                [NameInMap("ScopeDigest")]
                [Validation(Required=false)]
                public string ScopeDigest { get; set; }

                /// <summary>
                /// <para>范围修订版本。</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ScopeRevision")]
                [Validation(Required=false)]
                public long? ScopeRevision { get; set; }

                /// <summary>
                /// <para>目标任务引用。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("TargetTaskRef")]
                [Validation(Required=false)]
                public GetSessionResponseBodyDataPendingInterruptTargetTaskRef TargetTaskRef { get; set; }
                public class GetSessionResponseBodyDataPendingInterruptTargetTaskRef : TeaModel {
                    /// <summary>
                    /// <para>业务任务 ID。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>63921e09-38ec-515f-b50f-7c914f1f10e0</para>
                    /// </summary>
                    [NameInMap("BusinessTaskId")]
                    [Validation(Required=false)]
                    public string BusinessTaskId { get; set; }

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

                    /// <summary>
                    /// <para>会话 ID。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>b2a5b118-684c-513f-80c0-5265081790a8</para>
                    /// </summary>
                    [NameInMap("SessionId")]
                    [Validation(Required=false)]
                    public string SessionId { get; set; }

                    /// <summary>
                    /// <para>类型。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>conversation_task</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

            }

            /// <summary>
            /// <para>请求的运行。</para>
            /// </summary>
            [NameInMap("RequestedRun")]
            [Validation(Required=false)]
            public GetSessionResponseBodyDataRequestedRun RequestedRun { get; set; }
            public class GetSessionResponseBodyDataRequestedRun : TeaModel {
                /// <summary>
                /// <para>本轮持久化绑定的业务测试任务。无已验证的绑定时返回空数组。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("BusinessTaskRefs")]
                [Validation(Required=false)]
                public List<GetSessionResponseBodyDataRequestedRunBusinessTaskRefs> BusinessTaskRefs { get; set; }
                public class GetSessionResponseBodyDataRequestedRunBusinessTaskRefs : TeaModel {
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

                    /// <summary>
                    /// <para>该业务任务在本次绑定时的计划版本，有持久化版本时返回。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("PlanRevision")]
                    [Validation(Required=false)]
                    public long? PlanRevision { get; set; }

                    /// <summary>
                    /// <para>类型。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>testing_task</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>同一读视图中指定轮次的水位，替换本地快照后用作续读 AfterSequence。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("LastSequence")]
                [Validation(Required=false)]
                public string LastSequence { get; set; }

                /// <summary>
                /// <para>终态时提供。</para>
                /// 
                /// <b>Example:</b>
                /// <para>success</para>
                /// </summary>
                [NameInMap("Outcome")]
                [Validation(Required=false)]
                public string Outcome { get; set; }

                /// <summary>
                /// <para>此轮受理时固定的目录范围与目标信息。仅提交结构化范围时返回。</para>
                /// </summary>
                [NameInMap("ResolvedScopes")]
                [Validation(Required=false)]
                public List<GetSessionResponseBodyDataRequestedRunResolvedScopes> ResolvedScopes { get; set; }
                public class GetSessionResponseBodyDataRequestedRunResolvedScopes : TeaModel {
                    /// <summary>
                    /// <para>本轮受理时的对象功能目录修订号。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>12</para>
                    /// </summary>
                    [NameInMap("CatalogRevision")]
                    [Validation(Required=false)]
                    public long? CatalogRevision { get; set; }

                    /// <summary>
                    /// <para>This parameter is required.</para>
                    /// </summary>
                    [NameInMap("Features")]
                    [Validation(Required=false)]
                    public List<GetSessionResponseBodyDataRequestedRunResolvedScopesFeatures> Features { get; set; }
                    public class GetSessionResponseBodyDataRequestedRunResolvedScopesFeatures : TeaModel {
                        /// <summary>
                        /// <para>本轮固定的功能点 ID。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>124f1851-aa33-5046-9089-7cbf1149338e</para>
                        /// </summary>
                        [NameInMap("FeatureId")]
                        [Validation(Required=false)]
                        public string FeatureId { get; set; }

                        /// <summary>
                        /// <para>该功能点所属的模块 ID。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>9a8f246e-2767-4c38-bf44-b20b617a51c6</para>
                        /// </summary>
                        [NameInMap("ModuleId")]
                        [Validation(Required=false)]
                        public string ModuleId { get; set; }

                        /// <summary>
                        /// <para>本轮受理时记录的模块名称。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>订单查询</para>
                        /// </summary>
                        [NameInMap("ModuleName")]
                        [Validation(Required=false)]
                        public string ModuleName { get; set; }

                        /// <summary>
                        /// <para>本轮受理时记录的功能点名称。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>按订单号查询</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>本轮受理时固定的功能点修订号。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3</para>
                        /// </summary>
                        [NameInMap("Revision")]
                        [Validation(Required=false)]
                        public long? Revision { get; set; }

                        /// <summary>
                        /// <para>This parameter is required.</para>
                        /// </summary>
                        [NameInMap("TargetScope")]
                        [Validation(Required=false)]
                        public GetSessionResponseBodyDataRequestedRunResolvedScopesFeaturesTargetScope TargetScope { get; set; }
                        public class GetSessionResponseBodyDataRequestedRunResolvedScopesFeaturesTargetScope : TeaModel {
                            [NameInMap("Apis")]
                            [Validation(Required=false)]
                            public List<GetSessionResponseBodyDataRequestedRunResolvedScopesFeaturesTargetScopeApis> Apis { get; set; }
                            public class GetSessionResponseBodyDataRequestedRunResolvedScopesFeaturesTargetScopeApis : TeaModel {
                                /// <summary>
                                /// <para>该接口操作绑定的接入配置键，有值时返回。</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>daily</para>
                                /// </summary>
                                [NameInMap("AccessConfigKey")]
                                [Validation(Required=false)]
                                public string AccessConfigKey { get; set; }

                                /// <summary>
                                /// <para>该接口操作绑定的接入配置 ID，有值时返回。</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>de608ced-5ecb-4bd9-94b4-6eb1f7613d10</para>
                                /// </summary>
                                [NameInMap("ConfigId")]
                                [Validation(Required=false)]
                                public string ConfigId { get; set; }

                                [NameInMap("DocumentedOnly")]
                                [Validation(Required=false)]
                                public bool? DocumentedOnly { get; set; }

                                /// <summary>
                                /// <para>该接口操作的 HTTP 方法。</para>
                                /// <para>This parameter is required.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>GET</para>
                                /// </summary>
                                [NameInMap("Method")]
                                [Validation(Required=false)]
                                public string Method { get; set; }

                                /// <summary>
                                /// <para>关联接口操作的标识，有值时返回。</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>GetOrder</para>
                                /// </summary>
                                [NameInMap("OperationId")]
                                [Validation(Required=false)]
                                public string OperationId { get; set; }

                                /// <summary>
                                /// <para>该接口操作的相对路径，可以包含路径参数。</para>
                                /// <para>This parameter is required.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>/orders/{orderId}</para>
                                /// </summary>
                                [NameInMap("Path")]
                                [Validation(Required=false)]
                                public string Path { get; set; }

                                /// <summary>
                                /// <para>该接口操作绑定的目标 ID，有值时返回。</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>de608ced-5ecb-4b9b-94b4-6eb1f7613d09</para>
                                /// </summary>
                                [NameInMap("TargetId")]
                                [Validation(Required=false)]
                                public string TargetId { get; set; }

                            }

                            /// <summary>
                            /// <para>固定范围引用的接入配置 ID 列表。</para>
                            /// </summary>
                            [NameInMap("ConfigIds")]
                            [Validation(Required=false)]
                            public List<string> ConfigIds { get; set; }

                            [NameInMap("Scenarios")]
                            [Validation(Required=false)]
                            public List<GetSessionResponseBodyDataRequestedRunResolvedScopesFeaturesTargetScopeScenarios> Scenarios { get; set; }
                            public class GetSessionResponseBodyDataRequestedRunResolvedScopesFeaturesTargetScopeScenarios : TeaModel {
                                /// <summary>
                                /// <para>该业务场景的执行约束列表。</para>
                                /// </summary>
                                [NameInMap("Constraints")]
                                [Validation(Required=false)]
                                public List<string> Constraints { get; set; }

                                /// <summary>
                                /// <para>业务场景的预期结果，有值时返回。</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>返回指定订单的详情</para>
                                /// </summary>
                                [NameInMap("Expected")]
                                [Validation(Required=false)]
                                public string Expected { get; set; }

                                /// <summary>
                                /// <para>本轮固定的业务场景 ID。</para>
                                /// <para>This parameter is required.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>order-query-by-id</para>
                                /// </summary>
                                [NameInMap("Id")]
                                [Validation(Required=false)]
                                public string Id { get; set; }

                                /// <summary>
                                /// <para>本轮固定的业务场景名称。</para>
                                /// <para>This parameter is required.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>查询已存在的订单</para>
                                /// </summary>
                                [NameInMap("Name")]
                                [Validation(Required=false)]
                                public string Name { get; set; }

                                [NameInMap("Operations")]
                                [Validation(Required=false)]
                                public List<GetSessionResponseBodyDataRequestedRunResolvedScopesFeaturesTargetScopeScenariosOperations> Operations { get; set; }
                                public class GetSessionResponseBodyDataRequestedRunResolvedScopesFeaturesTargetScopeScenariosOperations : TeaModel {
                                    /// <summary>
                                    /// <para>该接口操作绑定的接入配置键，有值时返回。</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>daily</para>
                                    /// </summary>
                                    [NameInMap("AccessConfigKey")]
                                    [Validation(Required=false)]
                                    public string AccessConfigKey { get; set; }

                                    /// <summary>
                                    /// <para>该接口操作绑定的接入配置 ID，有值时返回。</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>de608ced-5ecb-4bd9-94b4-6eb1f7613d10</para>
                                    /// </summary>
                                    [NameInMap("ConfigId")]
                                    [Validation(Required=false)]
                                    public string ConfigId { get; set; }

                                    [NameInMap("DocumentedOnly")]
                                    [Validation(Required=false)]
                                    public bool? DocumentedOnly { get; set; }

                                    /// <summary>
                                    /// <para>该接口操作的 HTTP 方法。</para>
                                    /// <para>This parameter is required.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>GET</para>
                                    /// </summary>
                                    [NameInMap("Method")]
                                    [Validation(Required=false)]
                                    public string Method { get; set; }

                                    /// <summary>
                                    /// <para>关联接口操作的标识，有值时返回。</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>GetOrder</para>
                                    /// </summary>
                                    [NameInMap("OperationId")]
                                    [Validation(Required=false)]
                                    public string OperationId { get; set; }

                                    /// <summary>
                                    /// <para>该接口操作的相对路径，可以包含路径参数。</para>
                                    /// <para>This parameter is required.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>/orders/{orderId}</para>
                                    /// </summary>
                                    [NameInMap("Path")]
                                    [Validation(Required=false)]
                                    public string Path { get; set; }

                                    /// <summary>
                                    /// <para>该接口操作绑定的目标 ID，有值时返回。</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>de608ced-5ecb-4b9b-94b4-6eb1f7613d09</para>
                                    /// </summary>
                                    [NameInMap("TargetId")]
                                    [Validation(Required=false)]
                                    public string TargetId { get; set; }

                                }

                                /// <summary>
                                /// <para>该业务场景必须验证的断言列表。</para>
                                /// </summary>
                                [NameInMap("RequiredAssertions")]
                                [Validation(Required=false)]
                                public List<string> RequiredAssertions { get; set; }

                            }

                            /// <summary>
                            /// <para>固定范围引用的目标 ID 列表。</para>
                            /// </summary>
                            [NameInMap("TargetIds")]
                            [Validation(Required=false)]
                            public List<string> TargetIds { get; set; }

                        }

                    }

                    /// <summary>
                    /// <para>提交轮次时选用的范围模式，取值为 modules 或 features。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>modules</para>
                    /// </summary>
                    [NameInMap("Mode")]
                    [Validation(Required=false)]
                    public string Mode { get; set; }

                    /// <summary>
                    /// <para>固定范围包含的模块 ID 列表。</para>
                    /// <para>This parameter is required.</para>
                    /// </summary>
                    [NameInMap("ModuleIds")]
                    [Validation(Required=false)]
                    public List<string> ModuleIds { get; set; }

                    /// <summary>
                    /// <para>本轮固定范围所关联的测试对象 ID。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>de608ced-5ecb-48d9-94b4-6eb1f7613d12</para>
                    /// </summary>
                    [NameInMap("ObjectId")]
                    [Validation(Required=false)]
                    public string ObjectId { get; set; }

                    /// <summary>
                    /// <para>本轮固定范围所关联的对象类型。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>service</para>
                    /// </summary>
                    [NameInMap("ObjectType")]
                    [Validation(Required=false)]
                    public string ObjectType { get; set; }

                }

                /// <summary>
                /// <para>运行 ID。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1cf936e7-dad9-5e91-97aa-b50a6c958174</para>
                /// </summary>
                [NameInMap("RunId")]
                [Validation(Required=false)]
                public string RunId { get; set; }

                /// <summary>
                /// <para>当前资源或操作的处理状态。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>accepted</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>任务引用列表。</para>
                /// </summary>
                [NameInMap("TaskRefs")]
                [Validation(Required=false)]
                public List<GetSessionResponseBodyDataRequestedRunTaskRefs> TaskRefs { get; set; }
                public class GetSessionResponseBodyDataRequestedRunTaskRefs : TeaModel {
                    /// <summary>
                    /// <para>业务任务 ID。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>63921e09-38ec-515f-b50f-7c914f1f10e0</para>
                    /// </summary>
                    [NameInMap("BusinessTaskId")]
                    [Validation(Required=false)]
                    public string BusinessTaskId { get; set; }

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

                    /// <summary>
                    /// <para>会话 ID。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>b2a5b118-684c-513f-80c0-5265081790a8</para>
                    /// </summary>
                    [NameInMap("SessionId")]
                    [Validation(Required=false)]
                    public string SessionId { get; set; }

                    /// <summary>
                    /// <para>类型。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>conversation_task</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

            }

            /// <summary>
            /// <para>资源引用列表。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("ResourceRefs")]
            [Validation(Required=false)]
            public GetSessionResponseBodyDataResourceRefs ResourceRefs { get; set; }
            public class GetSessionResponseBodyDataResourceRefs : TeaModel {
                /// <summary>
                /// <para>附件列表。</para>
                /// </summary>
                [NameInMap("Attachments")]
                [Validation(Required=false)]
                public List<GetSessionResponseBodyDataResourceRefsAttachments> Attachments { get; set; }
                public class GetSessionResponseBodyDataResourceRefsAttachments : TeaModel {
                    /// <summary>
                    /// <para>上传 ID。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>62911584-31ea-5300-a449-e1d87f2cb843</para>
                    /// </summary>
                    [NameInMap("UploadId")]
                    [Validation(Required=false)]
                    public string UploadId { get; set; }

                    /// <summary>
                    /// <para>用量。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>test_input</para>
                    /// </summary>
                    [NameInMap("Usage")]
                    [Validation(Required=false)]
                    public string Usage { get; set; }

                }

                /// <summary>
                /// <para>会话历次运行累计引用的知识文件和目录。</para>
                /// </summary>
                [NameInMap("KnowledgeRefs")]
                [Validation(Required=false)]
                public List<GetSessionResponseBodyDataResourceRefsKnowledgeRefs> KnowledgeRefs { get; set; }
                public class GetSessionResponseBodyDataResourceRefsKnowledgeRefs : TeaModel {
                    /// <summary>
                    /// <para>相对于知识库根目录的路径。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>regression/login</para>
                    /// </summary>
                    [NameInMap("DirectoryPath")]
                    [Validation(Required=false)]
                    public string DirectoryPath { get; set; }

                    /// <summary>
                    /// <para>文件 ID。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>e558484f-2726-5c7c-8d7f-917dec4c80eb</para>
                    /// </summary>
                    [NameInMap("FileId")]
                    [Validation(Required=false)]
                    public string FileId { get; set; }

                    /// <summary>
                    /// <para>知识库 ID。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>bb8ffd40-5fad-5833-872b-13cd89778b3e</para>
                    /// </summary>
                    [NameInMap("KnowledgeBaseId")]
                    [Validation(Required=false)]
                    public string KnowledgeBaseId { get; set; }

                }

                /// <summary>
                /// <para>测试对象引用列表。</para>
                /// </summary>
                [NameInMap("TestObjectRefs")]
                [Validation(Required=false)]
                public List<GetSessionResponseBodyDataResourceRefsTestObjectRefs> TestObjectRefs { get; set; }
                public class GetSessionResponseBodyDataResourceRefsTestObjectRefs : TeaModel {
                    /// <summary>
                    /// <para>引用内容的摘要，用于核对所引用的版本。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>b852c87ce9332466257a5514f3955783ab51372e707a6da8026cd14e8c865d9c</para>
                    /// </summary>
                    [NameInMap("Digest")]
                    [Validation(Required=false)]
                    public string Digest { get; set; }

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
                    /// <para>测试对象引用类型。current_object 表示当前对象，agent_snapshot 表示指定版本的智能体快照。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>current_object</para>
                    /// </summary>
                    [NameInMap("RefType")]
                    [Validation(Required=false)]
                    public string RefType { get; set; }

                    /// <summary>
                    /// <para>修订版本。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("Revision")]
                    [Validation(Required=false)]
                    public long? Revision { get; set; }

                }

            }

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
            /// <para>会话 ID。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>b2a5b118-684c-513f-80c0-5265081790a8</para>
            /// </summary>
            [NameInMap("SessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

            /// <summary>
            /// <para>任务列表。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Tasks")]
            [Validation(Required=false)]
            public List<GetSessionResponseBodyDataTasks> Tasks { get; set; }
            public class GetSessionResponseBodyDataTasks : TeaModel {
                /// <summary>
                /// <para>业务任务引用。</para>
                /// </summary>
                [NameInMap("BusinessTaskRef")]
                [Validation(Required=false)]
                public GetSessionResponseBodyDataTasksBusinessTaskRef BusinessTaskRef { get; set; }
                public class GetSessionResponseBodyDataTasksBusinessTaskRef : TeaModel {
                    /// <summary>
                    /// <para>业务任务 ID。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>63921e09-38ec-515f-b50f-7c914f1f10e0</para>
                    /// </summary>
                    [NameInMap("BusinessTaskId")]
                    [Validation(Required=false)]
                    public string BusinessTaskId { get; set; }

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

                    /// <summary>
                    /// <para>会话 ID。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>b2a5b118-684c-513f-80c0-5265081790a8</para>
                    /// </summary>
                    [NameInMap("SessionId")]
                    [Validation(Required=false)]
                    public string SessionId { get; set; }

                    /// <summary>
                    /// <para>类型。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>conversation_task</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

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
                /// <para>处理阶段。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>running</para>
                /// </summary>
                [NameInMap("Stage")]
                [Validation(Required=false)]
                public string Stage { get; set; }

                /// <summary>
                /// <para>任务引用。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("TaskRef")]
                [Validation(Required=false)]
                public GetSessionResponseBodyDataTasksTaskRef TaskRef { get; set; }
                public class GetSessionResponseBodyDataTasksTaskRef : TeaModel {
                    /// <summary>
                    /// <para>业务任务 ID。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>63921e09-38ec-515f-b50f-7c914f1f10e0</para>
                    /// </summary>
                    [NameInMap("BusinessTaskId")]
                    [Validation(Required=false)]
                    public string BusinessTaskId { get; set; }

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

                    /// <summary>
                    /// <para>会话 ID。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>b2a5b118-684c-513f-80c0-5265081790a8</para>
                    /// </summary>
                    [NameInMap("SessionId")]
                    [Validation(Required=false)]
                    public string SessionId { get; set; }

                    /// <summary>
                    /// <para>类型。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>conversation_task</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

            }

            /// <summary>
            /// <para>会话的新任务使用的思考选项。无法确定时省略。</para>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("ThinkingOption")]
            [Validation(Required=false)]
            public string ThinkingOption { get; set; }

            /// <summary>
            /// <para>标题。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>登录回归</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

            /// <summary>
            /// <para>更新时刻，示例使用 ISO 8601 格式。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-11T00:00:00Z</para>
            /// </summary>
            [NameInMap("UpdatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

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
