// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class DescribeDomainRuleGroupResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D7861F61-5B61-46CE-A47C-6B19160D5EB0</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The ID of the protection rule group bound to the domain name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1011</b>: the built-in strict rule group of WAF.</description></item>
        /// <item><description><b>1012</b>: the built-in medium rule group of WAF.</description></item>
        /// <item><description><b>1013</b>: the built-in loose rule group of WAF.</description></item>
        /// </list>
        /// <para>Other values indicate the IDs of custom rule groups.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1012</para>
        /// </summary>
        [NameInMap("RuleGroupId")]
        [Validation(Required=false)]
        public long? RuleGroupId { get; set; }

        /// <summary>
        /// <para>The status of the intelligent rule hosting feature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: disabled.</description></item>
        /// <item><description><b>1</b>: enabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("WafAiStatus")]
        [Validation(Required=false)]
        public int? WafAiStatus { get; set; }

    }

}
