// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class GetReportResponseBody : TeaModel {
        /// <summary>
        /// <para>本次操作返回的业务数据，字段含义见下级参数。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetReportResponseBodyData Data { get; set; }
        public class GetReportResponseBodyData : TeaModel {
            /// <summary>
            /// <para>可用性。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>available</para>
            /// </summary>
            [NameInMap("Availability")]
            [Validation(Required=false)]
            public string Availability { get; set; }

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
            /// <para>查询报告使用的业务数据，按该操作的请求结构传入。</para>
            /// </summary>
            [NameInMap("Payload")]
            [Validation(Required=false)]
            public Dictionary<string, object> Payload { get; set; }

            /// <summary>
            /// <para>发布时刻，示例使用 ISO 8601 格式。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-11T00:00:00Z</para>
            /// </summary>
            [NameInMap("PublishedAt")]
            [Validation(Required=false)]
            public string PublishedAt { get; set; }

            /// <summary>
            /// <para>用于识别不可用或失败原因的代码。</para>
            /// 
            /// <b>Example:</b>
            /// <para>ResourceNotFound</para>
            /// </summary>
            [NameInMap("ReasonCode")]
            [Validation(Required=false)]
            public string ReasonCode { get; set; }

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
            /// <para>报告类型。</para>
            /// 
            /// <b>Example:</b>
            /// <para>execution</para>
            /// </summary>
            [NameInMap("ReportType")]
            [Validation(Required=false)]
            public string ReportType { get; set; }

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
            /// <para>结构版本。</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("SchemaVersion")]
            [Validation(Required=false)]
            public long? SchemaVersion { get; set; }

            /// <summary>
            /// <para>任务引用。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("TaskRef")]
            [Validation(Required=false)]
            public GetReportResponseBodyDataTaskRef TaskRef { get; set; }
            public class GetReportResponseBodyDataTaskRef : TeaModel {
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
