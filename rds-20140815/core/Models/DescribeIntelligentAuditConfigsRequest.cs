// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class DescribeIntelligentAuditConfigsRequest : TeaModel {
        /// <summary>
        /// <para>The configuration status filter for discovery mode. If this parameter is not specified, the server processes it as ACTIVE by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ACTIVE</para>
        /// </summary>
        [NameInMap("AuditStatus")]
        [Validation(Required=false)]
        public string AuditStatus { get; set; }

        /// <summary>
        /// <para>The list of instance IDs. Separate multiple IDs with commas. You can specify up to 100 instance IDs. If this parameter is left empty, the system discovers the instances for which SQL analysis is enabled in the current region under the current account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-uf6wjk5xxxxxxx,rm-bp1xxxxxxx</para>
        /// </summary>
        [NameInMap("DBInstanceNames")]
        [Validation(Required=false)]
        public string DBInstanceNames { get; set; }

        /// <summary>
        /// <para>The maximum number of instances per page in discovery mode. If this parameter is not specified, the server processes it as 100 by default. The maximum value is 500.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination cursor for discovery mode. Do not specify this parameter in the first request. For subsequent requests, pass the NextToken value returned in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-token-from-previous-response</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The region ID. This parameter is required in discovery mode and recommended in specified instance mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
