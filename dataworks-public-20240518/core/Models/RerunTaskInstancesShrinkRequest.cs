// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class RerunTaskInstancesShrinkRequest : TeaModel {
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
        /// <para>The list of IDs of the task instances to rerun. You can specify up to 100 IDs at a time. You can obtain the IDs from the PagingInfo.TaskInstances[].Id field in the response of the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListTaskInstances">ListTaskInstances</a> operation.</para>
        /// </summary>
        [NameInMap("Ids")]
        [Validation(Required=false)]
        public string IdsShrink { get; set; }

        /// <summary>
        /// <para>Specifies whether to refresh the task configuration before rerunning the instance. A value of true indicates that the latest configuration of the task is used. Default value: false, which indicates that the current configuration of the instance is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("UseLatestConfig")]
        [Validation(Required=false)]
        public bool? UseLatestConfig { get; set; }

    }

}
