// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class DescribeAuditStoragePriceRequest : TeaModel {
        /// <summary>
        /// <para>The assumed storage capacity used for estimation, in GB. 1 GB = 2^30 bytes. Valid values: 0 to 1000000000, with up to 9 decimal places. If this parameter is not passed, the most recent billable usage sample is used. If no sample is available, the estimated amount is not returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.5</para>
        /// </summary>
        [NameInMap("AssumedStorageGB")]
        [Validation(Required=false)]
        public float? AssumedStorageGB { get; set; }

        /// <summary>
        /// <para>The instance ID. It must be an ApsaraDB RDS for MySQL instance that is owned by or authorized for the current caller. The region is determined by the access domain name. Example: rm-example.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-example</para>
        /// </summary>
        [NameInMap("DBInstanceId")]
        [Validation(Required=false)]
        public string DBInstanceId { get; set; }

        /// <summary>
        /// <para>The estimation duration, in hours. Valid values: 1 to 8760. Default value: 24. This parameter specifies the estimation interval assuming constant capacity, not the actual billing cycle.</para>
        /// 
        /// <b>Example:</b>
        /// <para>720</para>
        /// </summary>
        [NameInMap("EstimateHours")]
        [Validation(Required=false)]
        public int? EstimateHours { get; set; }

    }

}
