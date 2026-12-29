// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class DescribeDBClusterBranchesResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether the branch feature is enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("BranchEnabled")]
        [Validation(Required=false)]
        public bool? BranchEnabled { get; set; }

        /// <summary>
        /// <para>Indicates whether the proxy connection pool is disabled due to the branch feature.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ConnectionPoolDisabled")]
        [Validation(Required=false)]
        public bool? ConnectionPoolDisabled { get; set; }

        /// <summary>
        /// <para>The ID of the PolarDB for MySQL cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pc-bp1example</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>This field is returned only when StatusOnly is set to false. An empty array in list mode has a different meaning from the absence of this field in status mode.</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public List<DescribeDBClusterBranchesResponseBodyItems> Items { get; set; }
        public class DescribeDBClusterBranchesResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The name and letter case returned by the backend are retained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dev</para>
            /// </summary>
            [NameInMap("BranchName")]
            [Validation(Required=false)]
            public string BranchName { get; set; }

        }

        /// <summary>
        /// <para>This field is returned only in branch list mode. It is not returned in status query mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>This field is returned only in branch list mode. It is not returned in status query mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F45FFACC-8A34-4D8C-8D98-4313C73D3529</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The status of the branch feature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ON: Enabled.</description></item>
        /// <item><description>OFF: Disabled.</description></item>
        /// <item><description>UNKNOWN: The control status cannot be determined.
        /// The backend status is retained, and UNKNOWN is not converted to OFF.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ON</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>This field is returned only in branch list mode. It is not returned in status query mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
