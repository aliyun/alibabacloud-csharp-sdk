// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class DescribeDBClusterBranchesRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the PolarDB for MySQL cluster.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pc-bp1example</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>This parameter takes effect only when StatusOnly is set to false. Default value: 1. Minimum value: 1. If StatusOnly is set to true, this parameter is ignored and validated by the backend based on the query mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>This parameter takes effect only when StatusOnly is set to false. Default value: 30. Valid values: 1 to 100. If StatusOnly is set to true, this parameter is ignored and validated by the backend based on the query mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Specifies whether to query only the persistent control status. Default value: true. If you set this parameter to true, the kernel branch list is not queried. If you explicitly set this parameter to false, the branch list and pagination information are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("StatusOnly")]
        [Validation(Required=false)]
        public bool? StatusOnly { get; set; }

    }

}
