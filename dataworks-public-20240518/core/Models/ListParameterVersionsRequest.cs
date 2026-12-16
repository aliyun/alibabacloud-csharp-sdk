// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListParameterVersionsRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the parameter whose version records you want to query. You can obtain the ID from the <c>PagingInfo.Parameters[].Id</c> field in the response of the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListParameters">ListParameters</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The page number. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The sort order by version number. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>Version Desc</c>: descending order.</description></item>
        /// <item><description><c>Version Asc</c>: ascending order.
        /// If you omit this parameter or specify only <c>Version</c>, the versions are sorted in descending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Version Desc</para>
        /// </summary>
        [NameInMap("SortBy")]
        [Validation(Required=false)]
        public string SortBy { get; set; }

    }

}
