// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class AddProtectVpcListRequest : TeaModel {
        /// <summary>
        /// <para>The list of VPC-connected instance IDs to add.</para>
        /// <remarks>
        /// <para>Call the <a href="~~DescribeVpcList~~">DescribeVpcList</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;vpc-bp1vnpgotyzay6p5i****&quot;,&quot;vpc-bp1vnpgotyzay6p5i****&quot;]</para>
        /// </summary>
        [NameInMap("AddVpcInstanceIdList")]
        [Validation(Required=false)]
        public string AddVpcInstanceIdList { get; set; }

        /// <summary>
        /// <para>The list of VPC-connected instance IDs to delete.</para>
        /// <remarks>
        /// <para>Call the <a href="~~DescribeVpcList~~">DescribeVpcList</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;vpc-bp1vnpgotyzay6p5i****&quot;,&quot;vpc-bp1vnpgotyzay6p5i****&quot;]</para>
        /// </summary>
        [NameInMap("DelVpcInstanceIdList")]
        [Validation(Required=false)]
        public string DelVpcInstanceIdList { get; set; }

        /// <summary>
        /// <para>The ID of the member account in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>Call the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
