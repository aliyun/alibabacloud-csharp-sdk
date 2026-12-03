// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.NAS20170626.Models
{
    public class DescribeRegionsRequest : TeaModel {
        /// <summary>
        /// <para>The file system type.</para>
        /// <para>Valid values:</para>
        /// <list type="bullet">
        /// <item><description>all: all types</description></item>
        /// <item><description>standard: General-purpose NAS (default)</description></item>
        /// <item><description>extreme: Extreme NAS</description></item>
        /// <item><description>cpfs: CPFS</description></item>
        /// <item><description>bmcpfs: CPFS for Lingjun</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>standard</para>
        /// </summary>
        [NameInMap("FileSystemType")]
        [Validation(Required=false)]
        public string FileSystemType { get; set; }

        /// <summary>
        /// <para>The page number of the list.</para>
        /// <para>Starting value (default value): 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of regions per page in a paging query.</para>
        /// <para>Valid values: 1 to 100.</para>
        /// <para>Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

    }

}
