// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class GetTestingTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>本次操作返回的业务数据，字段含义见下级参数。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetTestingTaskResponseBodyData Data { get; set; }
        public class GetTestingTaskResponseBodyData : TeaModel {
            /// <summary>
            /// <para>执行完成后清理阶段的状态。</para>
            /// 
            /// <b>Example:</b>
            /// <para>PENDING</para>
            /// </summary>
            [NameInMap("CleanupStatus")]
            [Validation(Required=false)]
            public string CleanupStatus { get; set; }

            /// <summary>
            /// <para>对话 ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>f82b63b0-3703-54e8-9fde-1b967ef09b8e</para>
            /// </summary>
            [NameInMap("ConversationId")]
            [Validation(Required=false)]
            public string ConversationId { get; set; }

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
            /// <para>执行结果评估阶段的状态。</para>
            /// 
            /// <b>Example:</b>
            /// <para>PENDING</para>
            /// </summary>
            [NameInMap("EvaluationStatus")]
            [Validation(Required=false)]
            public string EvaluationStatus { get; set; }

            /// <summary>
            /// <para>测试执行阶段的状态。</para>
            /// 
            /// <b>Example:</b>
            /// <para>RUNNING</para>
            /// </summary>
            [NameInMap("ExecutionStatus")]
            [Validation(Required=false)]
            public string ExecutionStatus { get; set; }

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
            /// <para>阶段。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>EXECUTE</para>
            /// </summary>
            [NameInMap("Phase")]
            [Validation(Required=false)]
            public string Phase { get; set; }

            /// <summary>
            /// <para>准备错误。</para>
            /// </summary>
            [NameInMap("PreparationError")]
            [Validation(Required=false)]
            public Dictionary<string, object> PreparationError { get; set; }

            /// <summary>
            /// <para>准备状态。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>READY</para>
            /// </summary>
            [NameInMap("PreparationStatus")]
            [Validation(Required=false)]
            public string PreparationStatus { get; set; }

            /// <summary>
            /// <para>就绪范围。</para>
            /// </summary>
            [NameInMap("ReadyScope")]
            [Validation(Required=false)]
            public GetTestingTaskResponseBodyDataReadyScope ReadyScope { get; set; }
            public class GetTestingTaskResponseBodyDataReadyScope : TeaModel {
                /// <summary>
                /// <para>轮 ID。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cc072db3-afe0-5850-9dc4-b56223c28a20</para>
                /// </summary>
                [NameInMap("RoundId")]
                [Validation(Required=false)]
                public string RoundId { get; set; }

                /// <summary>
                /// <para>范围摘要值。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>b852c87ce9332466257a5514f3955783ab51372e707a6da8026cd14e8c865d9c</para>
                /// </summary>
                [NameInMap("ScopeDigest")]
                [Validation(Required=false)]
                public string ScopeDigest { get; set; }

                /// <summary>
                /// <para>范围修订版本。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ScopeRevision")]
                [Validation(Required=false)]
                public long? ScopeRevision { get; set; }

            }

            /// <summary>
            /// <para>报告引用列表。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("ReportRefs")]
            [Validation(Required=false)]
            public List<GetTestingTaskResponseBodyDataReportRefs> ReportRefs { get; set; }
            public class GetTestingTaskResponseBodyDataReportRefs : TeaModel {
                /// <summary>
                /// <para>引用内容的摘要，用于核对所引用的版本。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>b852c87ce9332466257a5514f3955783ab51372e707a6da8026cd14e8c865d9c</para>
                /// </summary>
                [NameInMap("Digest")]
                [Validation(Required=false)]
                public string Digest { get; set; }

                /// <summary>
                /// <para>该报告是否为当前计划的任务级主报告。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("IsPrimary")]
                [Validation(Required=false)]
                public bool? IsPrimary { get; set; }

                /// <summary>
                /// <para>报告所属的业务计划版本。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("PlanRevision")]
                [Validation(Required=false)]
                public long? PlanRevision { get; set; }

                /// <summary>
                /// <para>报告 ID。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dd16db5f-5870-5714-ba84-04815d924c4b</para>
                /// </summary>
                [NameInMap("ReportId")]
                [Validation(Required=false)]
                public string ReportId { get; set; }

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
                /// <para>任务引用。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("TaskRef")]
                [Validation(Required=false)]
                public GetTestingTaskResponseBodyDataReportRefsTaskRef TaskRef { get; set; }
                public class GetTestingTaskResponseBodyDataReportRefsTaskRef : TeaModel {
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
                    /// <para>对话 ID。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>f82b63b0-3703-54e8-9fde-1b967ef09b8e</para>
                    /// </summary>
                    [NameInMap("ConversationId")]
                    [Validation(Required=false)]
                    public string ConversationId { get; set; }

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

            }

            /// <summary>
            /// <para>要求的输入列表。</para>
            /// </summary>
            [NameInMap("RequiredInputs")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> RequiredInputs { get; set; }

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
            /// <para>当前资源或操作的处理状态。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RUNNING</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>目标 ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>a762c545-b02d-49e1-8ec7-5f820703b030</para>
            /// </summary>
            [NameInMap("TargetId")]
            [Validation(Required=false)]
            public string TargetId { get; set; }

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

            /// <summary>
            /// <para>判定。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PASS</para>
            /// </summary>
            [NameInMap("Verdict")]
            [Validation(Required=false)]
            public string Verdict { get; set; }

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
