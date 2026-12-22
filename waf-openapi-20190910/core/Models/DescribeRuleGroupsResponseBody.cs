// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class DescribeRuleGroupsResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>02E9A4B8-90FB-5F41-A049-*</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of rule groups.</para>
        /// </summary>
        [NameInMap("RuleGroups")]
        [Validation(Required=false)]
        public List<DescribeRuleGroupsResponseBodyRuleGroups> RuleGroups { get; set; }
        public class DescribeRuleGroupsResponseBodyRuleGroups : TeaModel {
            /// <summary>
            /// <para>The description of the rule group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>desc</para>
            /// </summary>
            [NameInMap("Desc")]
            [Validation(Required=false)]
            public string Desc { get; set; }

            /// <summary>
            /// <para>The list of domain names that reference the current rule group.</para>
            /// </summary>
            [NameInMap("DomainList")]
            [Validation(Required=false)]
            public List<string> DomainList { get; set; }

            /// <summary>
            /// <para>The name of the rule group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rule_group_test</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The ID of the rule group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>116562</para>
            /// </summary>
            [NameInMap("PolicyId")]
            [Validation(Required=false)]
            public long? PolicyId { get; set; }

            /// <summary>
            /// <para>The number of rules in the rule group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RuleCnt")]
            [Validation(Required=false)]
            public int? RuleCnt { get; set; }

            /// <summary>
            /// <para>The name of the rule template.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rule_group_test</para>
            /// </summary>
            [NameInMap("RuleGroupTemplateName")]
            [Validation(Required=false)]
            public string RuleGroupTemplateName { get; set; }

            /// <summary>
            /// <para>The time when the rule group was updated. The value is a UNIX timestamp accurate to seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1711445265</para>
            /// </summary>
            [NameInMap("RuleGroupUpdateTime")]
            [Validation(Required=false)]
            public long? RuleGroupUpdateTime { get; set; }

            /// <summary>
            /// <para>The rule group template.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1102</para>
            /// </summary>
            [NameInMap("TemplatePolicyId")]
            [Validation(Required=false)]
            public long? TemplatePolicyId { get; set; }

            /// <summary>
            /// <para>The type of the rule group. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>10</b>: system rule group</description></item>
            /// <item><description><b>1</b>: custom rule group</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public int? Type { get; set; }

            /// <summary>
            /// <para>The version number of the current configuration. This parameter is used to implement optimistic locking.</para>
            /// 
            /// <b>Example:</b>
            /// <para>11</para>
            /// </summary>
            [NameInMap("WafVersion")]
            [Validation(Required=false)]
            public long? WafVersion { get; set; }

        }

        /// <summary>
        /// <para>The execution status of the current request. Valid values: </para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: The task is waiting to be executed.  </description></item>
        /// <item><description><b>1</b>: The task is being executed.  </description></item>
        /// <item><description><b>2</b>: The task is completed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("TaskStatus")]
        [Validation(Required=false)]
        public int? TaskStatus { get; set; }

        /// <summary>
        /// <para>The total number of returned entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

        /// <summary>
        /// <para>The ID of the WAF request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("WafTaskId")]
        [Validation(Required=false)]
        public string WafTaskId { get; set; }

    }

}
