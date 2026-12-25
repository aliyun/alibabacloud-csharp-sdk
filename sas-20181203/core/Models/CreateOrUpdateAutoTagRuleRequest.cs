// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class CreateOrUpdateAutoTagRuleRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to perform a backend check. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: yes</description></item>
        /// <item><description><b>false</b>: no</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("CheckAll")]
        [Validation(Required=false)]
        public bool? CheckAll { get; set; }

        /// <summary>
        /// <para>The expression of the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;groups&quot;:&quot;0&quot;,&quot;fieldValueType&quot;:&quot;string&quot;,&quot;field&quot;:&quot;internetIp&quot;,&quot;operator&quot;:&quot;equals&quot;,&quot;value&quot;:&quot;12.0.0.1&quot;}]</para>
        /// </summary>
        [NameInMap("Expression")]
        [Validation(Required=false)]
        public string Expression { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in a resource folder (Alibaba Cloud account). You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain the parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The description of the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>describe</para>
        /// </summary>
        [NameInMap("RuleDesc")]
        [Validation(Required=false)]
        public string RuleDesc { get; set; }

        /// <summary>
        /// <para>The rule ID. You can call the <a href="~~ListAutoTagRules~~">ListAutoTagRules</a> operation to obtain the value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>300566</para>
        /// </summary>
        [NameInMap("RuleId")]
        [Validation(Required=false)]
        public long? RuleId { get; set; }

        /// <summary>
        /// <para>The rule name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>text-001</para>
        /// </summary>
        [NameInMap("RuleName")]
        [Validation(Required=false)]
        public string RuleName { get; set; }

        /// <summary>
        /// <para>The tagging content.</para>
        /// <list type="bullet">
        /// <item><description>If TagType is set to group, set this parameter to {&quot;groupId&quot;:XXX}, where XXX is the group ID. You can call the <a href="~~DescribeGroupStruct~~">DescribeGroupStruct</a> operation to obtain the value.</description></item>
        /// <item><description>If TagType is set to tag, set this parameter to {&quot;tagId&quot;:XXX}, where XXX is the tag ID. You can call the <a href="~~DescribeGroupedTags~~">DescribeGroupedTags</a> operation to obtain the value.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;tagId&quot;:7804789}</para>
        /// </summary>
        [NameInMap("TagContext")]
        [Validation(Required=false)]
        public string TagContext { get; set; }

        /// <summary>
        /// <para>The tagging type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>group</b>: group</description></item>
        /// <item><description><b>tag</b>: tag</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tag</para>
        /// </summary>
        [NameInMap("TagType")]
        [Validation(Required=false)]
        public string TagType { get; set; }

    }

}
