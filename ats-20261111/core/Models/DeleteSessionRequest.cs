// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class DeleteSessionRequest : TeaModel {
        /// <summary>
        /// <para>GetSession、ListSessions 或最近一次写入返回的 LifecycleETag（含双引号）。删除时必填。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;lifecycle-1&quot;</para>
        /// </summary>
        [NameInMap("ExpectedLifecycleETag")]
        [Validation(Required=false)]
        public string ExpectedLifecycleETag { get; set; }

        /// <summary>
        /// <para>CreateSession 返回的 Data.SessionId。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>65b027f1-b896-4ca8-aabb-0c97be3592df</para>
        /// </summary>
        [NameInMap("SessionId")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

        /// <summary>
        /// <para>从授权工作空间配置或 ListWorkspaces 取得的 UUID。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10508330-906a-4b02-94e8-665fe94085a1</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
