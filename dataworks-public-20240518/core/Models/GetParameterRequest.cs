// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetParameterRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the parameter to query. You can obtain the ID from the PagingInfo.Parameters[].Id field in the response of the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListParameters">ListParameters</a> operation.</para>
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
