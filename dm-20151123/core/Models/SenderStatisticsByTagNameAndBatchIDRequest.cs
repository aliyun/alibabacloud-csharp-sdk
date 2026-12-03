// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class SenderStatisticsByTagNameAndBatchIDRequest : TeaModel {
        /// <summary>
        /// <para>The sender address. If you do not specify this parameter, all addresses are included.</para>
        /// 
        /// <b>Example:</b>
        /// <para>xxx</para>
        /// </summary>
        [NameInMap("AccountName")]
        [Validation(Required=false)]
        public string AccountName { get; set; }

        /// <summary>
        /// <para>For users with dedicated IP addresses, the dedicated IP address for which you want to query data. If you do not specify this parameter, data for all dedicated IP addresses is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>xxx.xxx.xxx.xxx</para>
        /// </summary>
        [NameInMap("DedicatedIp")]
        [Validation(Required=false)]
        public string DedicatedIp { get; set; }

        /// <summary>
        /// <para>For users with dedicated IP addresses, the ID of the dedicated IP pool for which you want to query data. If you do not specify this parameter, data for all dedicated IP pools is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>xxx</para>
        /// </summary>
        [NameInMap("DedicatedIpPoolId")]
        [Validation(Required=false)]
        public string DedicatedIpPoolId { get; set; }

        /// <summary>
        /// <para>The sender domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dmdomain.com</para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>The end time. The time span between the start time and the end time cannot exceed 31 days. Format: yyyy-MM-dd.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2019-09-29</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>For users with dedicated IP addresses, the email service provider (ESP) for which you want to query data. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>gmail.com</description></item>
        /// <item><description>yahoo.com</description></item>
        /// <item><description>outlook.com</description></item>
        /// <item><description>icloud.com</description></item>
        /// <item><description>others: data for ESPs other than the preceding ones.</description></item>
        /// </list>
        /// <para>If you do not specify this parameter, data for all ESPs is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gmail.com</para>
        /// </summary>
        [NameInMap("Esp")]
        [Validation(Required=false)]
        public string Esp { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The start time. The time cannot be more than 90 days in the past. Format: yyyy-MM-dd.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2019-09-29</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The email tag. If you do not specify this parameter, all tags are included.</para>
        /// 
        /// <b>Example:</b>
        /// <para>xxx</para>
        /// </summary>
        [NameInMap("TagName")]
        [Validation(Required=false)]
        public string TagName { get; set; }

    }

}
