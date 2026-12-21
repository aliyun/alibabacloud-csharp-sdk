// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SasRasp20240727.Models
{
    public class DescribeSasApplicationsRequest : TeaModel {
        /// <summary>
        /// <para>The name of the application group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>open-iam</para>
        /// </summary>
        [NameInMap("ApplicationName")]
        [Validation(Required=false)]
        public string ApplicationName { get; set; }

        /// <summary>
        /// <para>Specifies whether to exclude application groups that have IP tasks. When determining whether an IP task exists, the access mode and rule enabling status are not distinguished. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Exclude.</description></item>
        /// <item><description>false: Do not exclude.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("ExcludeHasIpTask")]
        [Validation(Required=false)]
        public bool? ExcludeHasIpTask { get; set; }

        /// <summary>
        /// <para>A compatibility parameter. Specifying this parameter does not affect pagination or the number of returned entries. Pagination is controlled by PageNumber and PageSize.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>A compatibility parameter. This parameter does not take effect.</para>
        /// 
        /// <b>Example:</b>
        /// <para>null</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of application groups to return on each page. Valid values: 1 to 100. Default value: 10.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The protection pattern. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>monitor: Monitoring.</description></item>
        /// <item><description>block: Blocking.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>block</para>
        /// </summary>
        [NameInMap("ProtectionMode")]
        [Validation(Required=false)]
        public string ProtectionMode { get; set; }

        /// <summary>
        /// <para>The protection status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enabled.</description></item>
        /// <item><description>false: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ProtectionSwitch")]
        [Validation(Required=false)]
        public bool? ProtectionSwitch { get; set; }

        /// <summary>
        /// <para>The application language.</para>
        /// 
        /// <b>Example:</b>
        /// <para>php</para>
        /// </summary>
        [NameInMap("RaspType")]
        [Validation(Required=false)]
        public string RaspType { get; set; }

        /// <summary>
        /// <para>The sort field. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>authorizedProcess: The number of authorized processes.</description></item>
        /// <item><description>accessedProcess: The number of accessed processes.</description></item>
        /// <item><description>attackCount: The attack statistics.</description></item>
        /// </list>
        /// <para>The number of processes is counted based on active instances. The attack statistics indicate the number of alerts in the last 30 days. If this parameter is not specified, the application groups are sorted in descending order of creation time, with the most recently created application groups displayed first. If a sort field is specified, a maximum of 10,000 matched application groups are sorted and paginated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>attackCount</para>
        /// </summary>
        [NameInMap("SortField")]
        [Validation(Required=false)]
        public string SortField { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>asc: Ascending order.</description></item>
        /// <item><description>desc: Descending order.</description></item>
        /// </list>
        /// <para>Default value: desc.</para>
        /// 
        /// <b>Example:</b>
        /// <para>desc</para>
        /// </summary>
        [NameInMap("SortOrder")]
        [Validation(Required=false)]
        public string SortOrder { get; set; }

    }

}
