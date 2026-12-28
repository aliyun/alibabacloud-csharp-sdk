// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RocketMQ20220801.Models
{
    public class ListInstancesShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The filter condition for the query. If this parameter is not specified, all instances are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rmq-cn-7e22ody****</para>
        /// </summary>
        [NameInMap("filter")]
        [Validation(Required=false)]
        public string Filter { get; set; }

        /// <summary>
        /// <para>The page number of the returned results.</para>
        /// <para>Valid values: 1 to 100000000.</para>
        /// <para>If the specified value is less than 1, the system defaults to 1. If the specified value is greater than 100000000, the system defaults to 100000000.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page.</para>
        /// <para>Valid values: 10 to 200.</para>
        /// <para>If the specified value is less than 10, the system defaults to 10. If the specified value is greater than 200, the system defaults to 200.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the resource group to which the instance belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmx7caj******</para>
        /// </summary>
        [NameInMap("resourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The primary series code of the instance.</para>
        /// <para>Valid values:</para>
        /// <list type="bullet">
        /// <item><description>standard: Standard Edition.</description></item>
        /// <item><description>ultimate: Platinum Edition.</description></item>
        /// <item><description>professional: Professional Edition.</description></item>
        /// <item><description>dedicated: Exclusive Edition.</description></item>
        /// <item><description>shared: Shared Edition.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("seriesCodes")]
        [Validation(Required=false)]
        public string SeriesCodesShrink { get; set; }

        /// <summary>
        /// <para>The storage encryption key.</para>
        /// 
        /// <b>Example:</b>
        /// <para>key-abcdefgh12345678ijkl</para>
        /// </summary>
        [NameInMap("storageSecretKey")]
        [Validation(Required=false)]
        public string StorageSecretKey { get; set; }

        /// <summary>
        /// <para>The list of resource tags used to filter instances.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;key&quot;: &quot;rmq-test&quot;, &quot;value&quot;: &quot;test&quot;}]</para>
        /// </summary>
        [NameInMap("tags")]
        [Validation(Required=false)]
        public string Tags { get; set; }

    }

}
