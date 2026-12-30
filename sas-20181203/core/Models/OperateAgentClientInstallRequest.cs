// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class OperateAgentClientInstallRequest : TeaModel {
        /// <summary>
        /// <para>The IDs of the server instances on which you want to install the Security Center agent. Separate multiple instance IDs with commas (,).</para>
        /// <remarks>
        /// <para>You must specify either <b>InstanceIds</b> or <b>Uuids</b> to call this operation. If you specify <b>InstanceIds</b>, you must also specify <b>Region</b> and <b>Os</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>i-uf6j8vq9l4r5ntht****</para>
        /// </summary>
        [NameInMap("InstanceIds")]
        [Validation(Required=false)]
        public string InstanceIds { get; set; }

        /// <summary>
        /// <para>The language of the request and response. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese</description></item>
        /// <item><description><b>en</b>: English</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The operating system of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>linux</b>: Linux</para>
        /// </description></item>
        /// <item><description><para><b>windows</b>: Windows</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>linux</para>
        /// </summary>
        [NameInMap("Os")]
        [Validation(Required=false)]
        public string Os { get; set; }

        /// <summary>
        /// <para>The region where the server resides. Valid values include but are not limited to:</para>
        /// <list type="bullet">
        /// <item><description><para>cn-hangzhou: Hangzhou</para>
        /// </description></item>
        /// <item><description><para>cn-beijing: Beijing</para>
        /// </description></item>
        /// <item><description><para>cn-shanghai: Shanghai</para>
        /// </description></item>
        /// <item><description><para>cn-zhangjiakou: Zhangjiakou</para>
        /// </description></item>
        /// <item><description><para>cn-shenzhen: Shenzhen</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("Region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder. The member accounts are Alibaba Cloud accounts.</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain the value of this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The UUIDs of the servers on which you want to install the agent. Separate multiple UUIDs with commas (,).</para>
        /// <remarks>
        /// <para>You must specify either <b>InstanceIds</b> or <b>Uuids</b> to call this operation.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1587bedb-fdb4-48c4-9330-************</para>
        /// </summary>
        [NameInMap("Uuids")]
        [Validation(Required=false)]
        public string Uuids { get; set; }

    }

}
