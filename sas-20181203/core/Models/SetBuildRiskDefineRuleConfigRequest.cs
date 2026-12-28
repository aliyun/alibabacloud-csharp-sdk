// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class SetBuildRiskDefineRuleConfigRequest : TeaModel {
        /// <summary>
        /// <para>The risk items for the risk scan configuration of image build instructions. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>classKey</b>: the value of the ClassKey field in RuleTree</description></item>
        /// <item><description><b>ruleList</b>: the value of the RuleKey field in RuleList<remarks>
        /// <para>Call the <a href="~~GetBuildRiskDefineRuleConfig~~">GetBuildRiskDefineRuleConfig</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[
        ///     {
        ///         &quot;classKey&quot;: &quot;other&quot;,
        ///         &quot;ruleList&quot;: [
        ///             &quot;add&quot;,
        ///             &quot;apk&quot;
        ///         ]
        ///     }
        /// ]</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public string Config { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder, which is an Alibaba Cloud account.</para>
        /// <remarks>
        /// <para>Invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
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
