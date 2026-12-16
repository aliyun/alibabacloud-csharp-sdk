// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class DeleteDataSourceRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the data source to delete. Call the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListDataSources">ListDataSources</a> operation and obtain the data source ID of the corresponding environment from <c>PagingInfo.DataSources[].DataSource[].Id</c>.</para>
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
