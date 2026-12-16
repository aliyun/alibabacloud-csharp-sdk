// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class RemoveTaskInstanceDependenciesShrinkRequest : TeaModel {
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
        /// <para>The ID of the downstream task instance from which you want to remove upstream dependencies. You can obtain the ID from PagingInfo.TaskInstances[].Id in the response of <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListTaskInstances">ListTaskInstances</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The IDs of the upstream task instances from which you want to remove dependencies. You can specify up to 100 IDs at a time. You can obtain the IDs from PagingInfo.UpstreamTaskInstances[].TaskInstance.Id in the response of <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListUpstreamTaskInstances">ListUpstreamTaskInstances</a>.</para>
        /// </summary>
        [NameInMap("UpstreamTaskInstanceIds")]
        [Validation(Required=false)]
        public string UpstreamTaskInstanceIdsShrink { get; set; }

    }

}
