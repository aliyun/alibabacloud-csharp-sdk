// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CloneDataSourceRequest : TeaModel {
        /// <summary>
        /// <para>The name of the new data source. The name can contain letters, digits, and underscores (_), must start with a letter, and can be up to 60 characters in length. The name must be unique within the workspace and environment of the source data source.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo_holo_datasource</para>
        /// </summary>
        [NameInMap("CloneDataSourceName")]
        [Validation(Required=false)]
        public string CloneDataSourceName { get; set; }

        /// <summary>
        /// <para>The ID of the data source to clone. Call the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListDataSources">ListDataSources</a> operation and select the data source ID for the corresponding environment from <c>PagingInfo.DataSources[].DataSource[].Id</c>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1603612</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

    }

}
