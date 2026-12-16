// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetTaskInstanceLogRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the task instance. You can obtain the ID from the <c>PagingInfo.TaskInstances[].Id</c> parameter returned by the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListTaskInstances">ListTaskInstances</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The sequence number of the run to query. The value starts from <c>1</c>. You can call the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListTaskInstances">ListTaskInstances</a> operation by specifying the instance <c>Id</c> and obtain the sequence number from the <c>PagingInfo.TaskInstances[].RunNumber</c> parameter in the response. By default, the most recent run is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("RunNumber")]
        [Validation(Required=false)]
        public int? RunNumber { get; set; }

    }

}
