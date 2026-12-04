// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudfw20171207.Models
{
    public class ModifyControlPolicyPositionRequest : TeaModel {
        /// <summary>
        /// <para>The traffic direction of the IPv4 access control policy for the Internet Border firewall. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>in: inbound traffic.</description></item>
        /// <item><description>out: outbound traffic.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>in</para>
        /// </summary>
        [NameInMap("Direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

        /// <summary>
        /// <para>The language of the message to receive. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>zh (default): Chinese.</description></item>
        /// <item><description>en: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The new priority settings for the IPv4 access control policy for the Internet Border firewall.
        /// Policy priority is represented by a number. A value of 1 indicates the highest priority. A larger value indicates a lower priority.</para>
        /// <remarks>
        /// <para>The new priority value must be within the policy priority range of the existing IPv4 policies for the Internet Border firewall. Otherwise, an error occurs when you invoke this operation.
        /// Before invoking this operation, invoke the <a href="https://help.aliyun.com/document_detail/138862.html">DescribePolicyPriorUsed</a> operation to query the policy priority range of IPv4 policies for a specified traffic direction of the Internet Border firewall.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("NewOrder")]
        [Validation(Required=false)]
        public string NewOrder { get; set; }

        /// <summary>
        /// <para>The current priority of the IPv4 access control policy for the Internet Border firewall that you want to modify.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("OldOrder")]
        [Validation(Required=false)]
        public string OldOrder { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>The source IP address of the requester.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.0.XX.XX</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        [Obsolete]
        public string SourceIp { get; set; }

    }

}
