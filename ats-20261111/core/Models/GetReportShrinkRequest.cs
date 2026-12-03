// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class GetReportShrinkRequest : TeaModel {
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
        public string TaskRefShrink { get; set; }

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
