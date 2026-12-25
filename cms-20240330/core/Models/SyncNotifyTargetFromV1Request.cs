// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class SyncNotifyTargetFromV1Request : TeaModel {
        /// <summary>
        /// <para>The merge strategy used when synchronizing notification recipients. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>MERGE_BY_ID</c>: Merges by identifier. Webhooks are merged by a combination of identifier and type.</description></item>
        /// <item><description><c>MERGE_BY_NAME</c>: Merges by the preceding rules first, and then by name.</description></item>
        /// </list>
        /// <para>Default value: <c>MERGE_BY_ID</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MERGE_BY_ID</para>
        /// </summary>
        [NameInMap("mergeStrategy")]
        [Validation(Required=false)]
        public string MergeStrategy { get; set; }

    }

}
