// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class UpdateTaskAsyncResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the asynchronous update operation. Pass this ID to the <c>OperationId</c> parameter of <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/GetUpdateTaskResult">GetUpdateTaskResult</a> to query the update result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e15ad21c-b0e9-4792-8f55-b037xxxxxxxx</para>
        /// </summary>
        [NameInMap("OperationId")]
        [Validation(Required=false)]
        public string OperationId { get; set; }

        /// <summary>
        /// <para>The unique ID of the request. You can use this ID to troubleshoot issues if an error occurs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000001</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
