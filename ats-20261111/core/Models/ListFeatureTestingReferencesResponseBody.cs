// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class ListFeatureTestingReferencesResponseBody : TeaModel {
        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListFeatureTestingReferencesResponseBodyData Data { get; set; }
        public class ListFeatureTestingReferencesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("HasMore")]
            [Validation(Required=false)]
            public bool? HasMore { get; set; }

            /// <summary>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Items")]
            [Validation(Required=false)]
            public List<ListFeatureTestingReferencesResponseBodyDataItems> Items { get; set; }
            public class ListFeatureTestingReferencesResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("ConversationId")]
                [Validation(Required=false)]
                public string ConversationId { get; set; }

                [NameInMap("ExecutionId")]
                [Validation(Required=false)]
                public string ExecutionId { get; set; }

                /// <summary>
                /// <para>功能目录中的真实功能 UUID。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("FeatureId")]
                [Validation(Required=false)]
                public string FeatureId { get; set; }

                /// <summary>
                /// <para>确认任务时保存的功能修订。</para>
                /// </summary>
                [NameInMap("FeatureRevision")]
                [Validation(Required=false)]
                public long? FeatureRevision { get; set; }

                /// <summary>
                /// <para>task_scope 读取已确认任务，execution 读取已持久化执行范围中的引用。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("ReferenceType")]
                [Validation(Required=false)]
                public string ReferenceType { get; set; }

                [NameInMap("ReportId")]
                [Validation(Required=false)]
                public string ReportId { get; set; }

                /// <summary>
                /// <para>执行报告当前的修订号。</para>
                /// </summary>
                [NameInMap("ReportRevision")]
                [Validation(Required=false)]
                public long? ReportRevision { get; set; }

                /// <summary>
                /// <para>已确认的会话任务 ID。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("TaskId")]
                [Validation(Required=false)]
                public string TaskId { get; set; }

            }

            /// <summary>
            /// <para>本页最多返回的条数，默认 20。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("MaxResults")]
            [Validation(Required=false)]
            public int? MaxResults { get; set; }

            /// <summary>
            /// <para>同一 Action 和筛选条件下上一页返回的游标。</para>
            /// </summary>
            [NameInMap("NextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

        }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
