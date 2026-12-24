// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class CreateHoneypotRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the honeypot image.</para>
        /// <remarks>
        /// <para>You can obtain this value from the <b>HoneypotImageId</b> field returned by the <a href="~~ListAvailableHoneypot~~">ListAvailableHoneypot</a> operation.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sha256:ebc4c102ac407d53733c2373e8888a733ddce86f163ccbe7492ae1cbf26****</para>
        /// </summary>
        [NameInMap("HoneypotImageId")]
        [Validation(Required=false)]
        public string HoneypotImageId { get; set; }

        /// <summary>
        /// <para>The name of the honeypot image.</para>
        /// <remarks>
        /// <para>You can obtain this value from the <b>HoneypotImageName</b> field returned by the <a href="~~ListAvailableHoneypot~~">ListAvailableHoneypot</a> operation.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HoneyPotImageName</para>
        /// </summary>
        [NameInMap("HoneypotImageName")]
        [Validation(Required=false)]
        public string HoneypotImageName { get; set; }

        /// <summary>
        /// <para>The custom name of the honeypot.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ruoyi</para>
        /// </summary>
        [NameInMap("HoneypotName")]
        [Validation(Required=false)]
        public string HoneypotName { get; set; }

        /// <summary>
        /// <para>The custom configurations of the honeypot. The value is in JSON format and includes the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>trojan_git</b>: the Git countermeasure. Valid values:<list type="bullet">
        /// <item><description><b>zip</b>: Git source code package</description></item>
        /// <item><description><b>web</b>: .git folder leak</description></item>
        /// <item><description><b>close</b>: shutdown</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>trojan_git_addr</b>: the endpoint for the Git countermeasure</description></item>
        /// <item><description><b>trojan_git.zip</b>: the trojan package for the Git countermeasure</description></item>
        /// <item><description><b>burp</b>: the Burp countermeasure. Valid values:<list type="bullet">
        /// <item><description><b>open</b>: enabled</description></item>
        /// <item><description><b>close</b>: shutdown</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>portrait_option</b>: the tracing configuration. Valid values:<list type="bullet">
        /// <item><description><b>false</b>: disabled</description></item>
        /// <item><description><b>true</b>: enabled</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;trojan_git&quot;:&quot;close&quot;,&quot;burp&quot;:&quot;close&quot;,&quot;portrait_option&quot;:&quot;false&quot;}</para>
        /// </summary>
        [NameInMap("Meta")]
        [Validation(Required=false)]
        public string Meta { get; set; }

        /// <summary>
        /// <para>The ID of the honeypot management node.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~ListHoneypotNode~~">ListHoneypotNode</a> operation to obtain this value.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a882e590-b87b-45a6-87b9-d0a3e5a0****</para>
        /// </summary>
        [NameInMap("NodeId")]
        [Validation(Required=false)]
        public string NodeId { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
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
