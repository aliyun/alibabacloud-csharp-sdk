// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetWorkflowInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the workflow instance to query. Call <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListWorkflowInstances">ListWorkflowInstances</a> with <c>ProjectId</c> and <c>BizDate</c>, and obtain the ID from <c>PagingInfo.WorkflowInstances[].Id</c> in the response.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

    }

}
