// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class GetTrackListByMailFromAndTagNameRequest : TeaModel {
        /// <summary>
        /// <para>The sender address.</para>
        /// <remarks>
        /// <para>If you do not specify this parameter, all addresses are queried. If TagName is specified, this parameter cannot be empty.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:e-service@amegroups.cn">e-service@amegroups.cn</a></para>
        /// </summary>
        [NameInMap("AccountName")]
        [Validation(Required=false)]
        public string AccountName { get; set; }

        /// <summary>
        /// <para>The ID of the configuration set.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a3xxxfee-f95e-459c-a15e-fd5xxxxxx1ba</para>
        /// </summary>
        [NameInMap("ConfigSetId")]
        [Validation(Required=false)]
        public string ConfigSetId { get; set; }

        /// <summary>
        /// <para>The dedicated IP address. For users with dedicated IP addresses, this parameter is used to query data for a specific dedicated IP address.</para>
        /// <para>If you do not specify this parameter, all data is queried by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>115.124.21.89</para>
        /// </summary>
        [NameInMap("DedicatedIp")]
        [Validation(Required=false)]
        public string DedicatedIp { get; set; }

        /// <summary>
        /// <para>The ID of the dedicated IP pool. For users with dedicated IP addresses, this parameter is used to query data for a specific dedicated IP pool.</para>
        /// <para>If you do not specify this parameter, all data is queried by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>55xxxcff-ff22-4c00-854b-8997xxxxxx3a</para>
        /// </summary>
        [NameInMap("DedicatedIpPoolId")]
        [Validation(Required=false)]
        public string DedicatedIpPoolId { get; set; }

        /// <summary>
        /// <para>The end time. The time span between the start time and the end time cannot exceed 15 days. Format: yyyy-MM-dd.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2019-09-29</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The Email Service Provider (ESP). For users with dedicated IP addresses, this parameter is used to query data for a specific ESP. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>gmail.com</description></item>
        /// <item><description>yahoo.com</description></item>
        /// <item><description>outlook.com</description></item>
        /// <item><description>icloud.com</description></item>
        /// <item><description>others: Data of ESPs other than the preceding ones.</description></item>
        /// </list>
        /// <para>If you do not specify this parameter, all data is queried by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gmail.com</para>
        /// </summary>
        [NameInMap("Esp")]
        [Validation(Required=false)]
        public string Esp { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> The value is 0 for the first query and fixed to 1 for subsequent queries. A value of 1 indicates a paging query in chronological order.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b>[Deprecated]</b></para>
        /// </summary>
        [NameInMap("Offset")]
        [Validation(Required=false)]
        public string Offset { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> Used for pagination. Do not set this parameter for the first query. For subsequent queries, set this parameter to the value of OffsetCreateTime in the previous response.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b>[Deprecated]</b></para>
        /// </summary>
        [NameInMap("OffsetCreateTime")]
        [Validation(Required=false)]
        public string OffsetCreateTime { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b></para>
        /// 
        /// <b>Example:</b>
        /// <para><b>[Deprecated]</b></para>
        /// </summary>
        [NameInMap("OffsetCreateTimeDesc")]
        [Validation(Required=false)]
        public string OffsetCreateTimeDesc { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public string PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public string PageSize { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The start time. The time cannot be earlier than 30 days ago. Format: yyyy-MM-dd.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2019-09-29</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The email tag. If you do not specify this parameter, all tags are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Subscription</para>
        /// </summary>
        [NameInMap("TagName")]
        [Validation(Required=false)]
        public string TagName { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b></para>
        /// 
        /// <b>Example:</b>
        /// <para><b>[Deprecated]</b></para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public string Total { get; set; }

    }

}
