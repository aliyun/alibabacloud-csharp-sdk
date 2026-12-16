// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class UpdateTaskInstancesShrinkRequest : TeaModel {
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
        /// <para>The list of task instances to update. You can specify up to 50 items at a time. For each item, specify the instance ID and the attributes to update.</para>
        /// </summary>
        [NameInMap("TaskInstances")]
        [Validation(Required=false)]
        public string TaskInstancesShrink { get; set; }

    }

}
