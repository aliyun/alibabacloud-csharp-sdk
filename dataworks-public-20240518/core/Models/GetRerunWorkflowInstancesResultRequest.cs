// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetRerunWorkflowInstancesResultRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the asynchronous rerun operation. You can obtain the value from the <c>OperationId</c> parameter returned by the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/RerunWorkflowInstances">RerunWorkflowInstances</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e15ad21c-b0e9-4792-8f55-b037xxxxxxxx</para>
        /// </summary>
        [NameInMap("OperationId")]
        [Validation(Required=false)]
        public string OperationId { get; set; }

    }

}
