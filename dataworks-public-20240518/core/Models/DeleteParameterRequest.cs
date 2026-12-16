// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class DeleteParameterRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the parameter to delete. You can obtain the ID from the <c>PagingInfo.Parameters[].Id</c> field returned by the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListParameters">ListParameters</a> operation. Before deletion, you must remove task references to this parameter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

    }

}
