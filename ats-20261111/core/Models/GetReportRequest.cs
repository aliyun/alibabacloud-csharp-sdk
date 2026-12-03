// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class GetReportRequest : TeaModel {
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
        public GetReportRequestTaskRef TaskRef { get; set; }
        public class GetReportRequestTaskRef : TeaModel {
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
