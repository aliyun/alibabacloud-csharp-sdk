// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class SetSuccessTaskInstancesShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The comment.</para>
        /// 
        /// <b>Example:</b>
        /// <para>this is a comment</para>
        /// </summary>
        [NameInMap("Comment")]
        [Validation(Required=false)]
        public string Comment { get; set; }

        /// <summary>
        /// <para>The list of task instance IDs to be marked as successful. You can specify up to 100 IDs at a time. You can obtain the IDs from the <c>PagingInfo.TaskInstances[].Id</c> field in the response to the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListTaskInstances">ListTaskInstances</a> operation.</para>
        /// </summary>
        [NameInMap("Ids")]
        [Validation(Required=false)]
        public string IdsShrink { get; set; }

    }

}
