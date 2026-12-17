// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ens20171110.Models
{
    public class DescribeSDGShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The page number of the paging query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page for the paging query.</para>
        /// <para>Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The IDs of the SDGs to query. By default, all SDGs are queried.</para>
        /// </summary>
        [NameInMap("SDGIds")]
        [Validation(Required=false)]
        public string SDGIdsShrink { get; set; }

        /// <summary>
        /// <para>Specifies whether to query SDGs that use the same base disk as the specified SDG.</para>
        /// <para>Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Queries SDGs that use the same base disk. In this case, you must specify only one SDG ID in SDGIds.</description></item>
        /// <item><description><b>false</b> (default): Does not filter by base disk and queries based on SDGIds.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("SameDiskId")]
        [Validation(Required=false)]
        public bool? SameDiskId { get; set; }

    }

}
