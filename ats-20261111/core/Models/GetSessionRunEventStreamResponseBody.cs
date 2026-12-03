// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class GetSessionRunEventStreamResponseBody : TeaModel {
        /// <summary>
        /// <para>按 type 读取条件字段。AG-UI 字段使用原生大小写。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Event")]
        [Validation(Required=false)]
        public GetSessionRunEventStreamResponseBodyEvent Event { get; set; }
        public class GetSessionRunEventStreamResponseBodyEvent : TeaModel {
            /// <summary>
            /// <para>RUN_ERROR 必填，本轮失败的错误码。</para>
            /// 
            /// <b>Example:</b>
            /// <para>ResourceNotFound</para>
            /// </summary>
            [NameInMap("code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>TEXT_MESSAGE_CONTENT 必填。按顺序把本段文本追加到相同 messageId。</para>
            /// 
            /// <b>Example:</b>
            /// <para>开始执行</para>
            /// </summary>
            [NameInMap("delta")]
            [Validation(Required=false)]
            public string Delta { get; set; }

            /// <summary>
            /// <para>RUN_ERROR 必填，给调用方展示的错误信息。</para>
            /// 
            /// <b>Example:</b>
            /// <para>登录用例已完成</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>TEXT_MESSAGE_START、TEXT_MESSAGE_CONTENT、TEXT_MESSAGE_END 必填。不透明字符串。</para>
            /// 
            /// <b>Example:</b>
            /// <para>7a048d11-7db9-51e0-ae5d-2014369051d6</para>
            /// </summary>
            [NameInMap("messageId")]
            [Validation(Required=false)]
            public string MessageId { get; set; }

            /// <summary>
            /// <para>MESSAGES_SNAPSHOT 必填，按顺序用以下消息替换本地消息。</para>
            /// </summary>
            [NameInMap("messages")]
            [Validation(Required=false)]
            public List<GetSessionRunEventStreamResponseBodyEventMessages> Messages { get; set; }
            public class GetSessionRunEventStreamResponseBodyEventMessages : TeaModel {
                /// <summary>
                /// <para>内容。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>验证登录流程</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>不透明消息标识。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>124f1851-aa33-5046-9089-7cbf1149338e</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>补充输入的公开处理状态。</para>
                /// </summary>
                [NameInMap("metadata")]
                [Validation(Required=false)]
                public GetSessionRunEventStreamResponseBodyEventMessagesMetadata Metadata { get; set; }
                public class GetSessionRunEventStreamResponseBodyEventMessagesMetadata : TeaModel {
                    /// <summary>
                    /// <para>按 inputId 关联这条补充的处理状态。</para>
                    /// </summary>
                    [NameInMap("runtimeInput")]
                    [Validation(Required=false)]
                    public GetSessionRunEventStreamResponseBodyEventMessagesMetadataRuntimeInput RuntimeInput { get; set; }
                    public class GetSessionRunEventStreamResponseBodyEventMessagesMetadataRuntimeInput : TeaModel {
                        /// <summary>
                        /// <para>调用方提交的补充输入标识。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3be6bfba-66b0-524a-8e02-c5a88f5b71dc</para>
                        /// </summary>
                        [NameInMap("inputId")]
                        [Validation(Required=false)]
                        public string InputId { get; set; }

                        /// <summary>
                        /// <para>该输入在目标轮内的受理顺序，从 1 开始。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("ordinal")]
                        [Validation(Required=false)]
                        public long? Ordinal { get; set; }

                        /// <summary>
                        /// <para>服务端提供的处理说明，有值时返回。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>继续执行</para>
                        /// </summary>
                        [NameInMap("reply")]
                        [Validation(Required=false)]
                        public string Reply { get; set; }

                        /// <summary>
                        /// <para>这条补充输入的处理状态。</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>accepted</para>
                        /// </summary>
                        [NameInMap("status")]
                        [Validation(Required=false)]
                        public string Status { get; set; }

                    }

                }

                /// <summary>
                /// <para>角色。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>user</para>
                /// </summary>
                [NameInMap("role")]
                [Validation(Required=false)]
                public string Role { get; set; }

            }

            /// <summary>
            /// <para>CUSTOM 必填。ats.snapshot_required 要求用指定 RunId 调 GetSession 重建快照后续读。</para>
            /// 
            /// <b>Example:</b>
            /// <para>ats.snapshot_required</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>RUN_FINISHED 必填，表示本轮已结束。</para>
            /// </summary>
            [NameInMap("outcome")]
            [Validation(Required=false)]
            public GetSessionRunEventStreamResponseBodyEventOutcome Outcome { get; set; }
            public class GetSessionRunEventStreamResponseBodyEventOutcome : TeaModel {
                /// <summary>
                /// <para>类型。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>success</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>RUN_STARTED 使用的 AG-UI 协议版本。</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.0</para>
            /// </summary>
            [NameInMap("protocolVersion")]
            [Validation(Required=false)]
            public string ProtocolVersion { get; set; }

            /// <summary>
            /// <para>TEXT_MESSAGE_START 必填，助手消息为 assistant。</para>
            /// 
            /// <b>Example:</b>
            /// <para>assistant</para>
            /// </summary>
            [NameInMap("role")]
            [Validation(Required=false)]
            public string Role { get; set; }

            /// <summary>
            /// <para>RUN_STARTED 和 RUN_FINISHED 必填，等于外层 RunId。</para>
            /// 
            /// <b>Example:</b>
            /// <para>1cf936e7-dad9-5e91-97aa-b50a6c958174</para>
            /// </summary>
            [NameInMap("runId")]
            [Validation(Required=false)]
            public string RunId { get; set; }

            /// <summary>
            /// <para>STATE_SNAPSHOT 必填。存在待确认事项时读取 PendingInterrupt。</para>
            /// </summary>
            [NameInMap("snapshot")]
            [Validation(Required=false)]
            public GetSessionRunEventStreamResponseBodyEventSnapshot Snapshot { get; set; }
            public class GetSessionRunEventStreamResponseBodyEventSnapshot : TeaModel {
                /// <summary>
                /// <para>待处理中断。</para>
                /// </summary>
                [NameInMap("PendingInterrupt")]
                [Validation(Required=false)]
                public GetSessionRunEventStreamResponseBodyEventSnapshotPendingInterrupt PendingInterrupt { get; set; }
                public class GetSessionRunEventStreamResponseBodyEventSnapshotPendingInterrupt : TeaModel {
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
                    public GetSessionRunEventStreamResponseBodyEventSnapshotPendingInterruptAuthorizationScope AuthorizationScope { get; set; }
                    public class GetSessionRunEventStreamResponseBodyEventSnapshotPendingInterruptAuthorizationScope : TeaModel {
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
                    public GetSessionRunEventStreamResponseBodyEventSnapshotPendingInterruptBusinessTaskRef BusinessTaskRef { get; set; }
                    public class GetSessionRunEventStreamResponseBodyEventSnapshotPendingInterruptBusinessTaskRef : TeaModel {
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
                    public GetSessionRunEventStreamResponseBodyEventSnapshotPendingInterruptExecutionStrategy ExecutionStrategy { get; set; }
                    public class GetSessionRunEventStreamResponseBodyEventSnapshotPendingInterruptExecutionStrategy : TeaModel {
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
                    public GetSessionRunEventStreamResponseBodyEventSnapshotPendingInterruptTargetTaskRef TargetTaskRef { get; set; }
                    public class GetSessionRunEventStreamResponseBodyEventSnapshotPendingInterruptTargetTaskRef : TeaModel {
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

            }

            /// <summary>
            /// <para>STEP_STARTED 和 STEP_FINISHED 必填，标识对应步骤。</para>
            /// 
            /// <b>Example:</b>
            /// <para>验证登录</para>
            /// </summary>
            [NameInMap("stepName")]
            [Validation(Required=false)]
            public string StepName { get; set; }

            /// <summary>
            /// <para>RUN_STARTED 和 RUN_FINISHED 必填，等于外层 SessionId。</para>
            /// 
            /// <b>Example:</b>
            /// <para>7922d0a1-17cc-581e-b11f-b4158aa5602e</para>
            /// </summary>
            [NameInMap("threadId")]
            [Validation(Required=false)]
            public string ThreadId { get; set; }

            /// <summary>
            /// <para>AG-UI 事件类型，区分大小写。下列字段按事件类型出现。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RUN_STARTED</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>CUSTOM 的可选恢复提示。</para>
            /// </summary>
            [NameInMap("value")]
            [Validation(Required=false)]
            public GetSessionRunEventStreamResponseBodyEventValue Value { get; set; }
            public class GetSessionRunEventStreamResponseBodyEventValue : TeaModel {
                /// <summary>
                /// <para>获取有界快照的 Action。</para>
                /// 
                /// <b>Example:</b>
                /// <para>GetSession</para>
                /// </summary>
                [NameInMap("action")]
                [Validation(Required=false)]
                public string Action { get; set; }

            }

        }

        /// <summary>
        /// <para>协议版本。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.0</para>
        /// </summary>
        [NameInMap("ProtocolVersion")]
        [Validation(Required=false)]
        public string ProtocolVersion { get; set; }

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
        /// <para>与 SSE id 相同的持久化会话事件序号（十进制字符串），过滤后允许跳号。心跳没有 Sequence。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Sequence")]
        [Validation(Required=false)]
        public string Sequence { get; set; }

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

}
