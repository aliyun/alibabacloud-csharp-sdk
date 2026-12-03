// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ddoscoo20200101.Models
{
    public class DescribeWebPreciseAccessRuleResponseBody : TeaModel {
        /// <summary>
        /// <para>The accurate access control rules for website services.</para>
        /// </summary>
        [NameInMap("PreciseAccessConfigList")]
        [Validation(Required=false)]
        public List<DescribeWebPreciseAccessRuleResponseBodyPreciseAccessConfigList> PreciseAccessConfigList { get; set; }
        public class DescribeWebPreciseAccessRuleResponseBodyPreciseAccessConfigList : TeaModel {
            /// <summary>
            /// <para>The domain name of the website.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://www.aliyun.com">www.aliyun.com</a></para>
            /// </summary>
            [NameInMap("Domain")]
            [Validation(Required=false)]
            public string Domain { get; set; }

            /// <summary>
            /// <para>The list of rules.</para>
            /// </summary>
            [NameInMap("RuleList")]
            [Validation(Required=false)]
            public List<DescribeWebPreciseAccessRuleResponseBodyPreciseAccessConfigListRuleList> RuleList { get; set; }
            public class DescribeWebPreciseAccessRuleResponseBodyPreciseAccessConfigListRuleList : TeaModel {
                /// <summary>
                /// <para>The action performed on matched requests. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>accept</b>: allow</description></item>
                /// <item><description><b>block</b>: block</description></item>
                /// <item><description><b>challenge</b>: challenge</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>accept</para>
                /// </summary>
                [NameInMap("Action")]
                [Validation(Required=false)]
                public string Action { get; set; }

                [NameInMap("CaseInsensitive")]
                [Validation(Required=false)]
                public bool? CaseInsensitive { get; set; }

                /// <summary>
                /// <para>The list of match conditions.</para>
                /// </summary>
                [NameInMap("ConditionList")]
                [Validation(Required=false)]
                public List<DescribeWebPreciseAccessRuleResponseBodyPreciseAccessConfigListRuleListConditionList> ConditionList { get; set; }
                public class DescribeWebPreciseAccessRuleResponseBodyPreciseAccessConfigListRuleListConditionList : TeaModel {
                    /// <summary>
                    /// <para>The match content.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1.1.1.1</para>
                    /// </summary>
                    [NameInMap("Content")]
                    [Validation(Required=false)]
                    public string Content { get; set; }

                    /// <summary>
                    /// <para>The match conditions of the rule. The structure is as follows:</para>
                    /// <remarks>
                    /// <para>If multiple match conditions are configured, the conditions are connected by the AND logical operator.</para>
                    /// </remarks>
                    /// <list type="bullet">
                    /// <item><description><para><b>field</b>: String. The match field.</para>
                    /// </description></item>
                    /// <item><description><para><b>match_method</b>: String. The match method.</para>
                    /// <remarks>
                    /// <para>For more information about the valid values of <b>field</b> and <b>match_method</b>, see the supplementary description below the request parameter table.</para>
                    /// </remarks>
                    /// </description></item>
                    /// <item><description><para><b>content</b>: String. The match content.</para>
                    /// </description></item>
                    /// <item><description><para><b>header_name</b>: String. The name of the header field. This parameter takes effect only when <b>field</b> is set to <b>header</b>.</para>
                    /// </description></item>
                    /// </list>
                    /// </summary>
                    [NameInMap("ContentList")]
                    [Validation(Required=false)]
                    public List<string> ContentList { get; set; }

                    /// <summary>
                    /// <para>The match field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ip</para>
                    /// </summary>
                    [NameInMap("Field")]
                    [Validation(Required=false)]
                    public string Field { get; set; }

                    /// <summary>
                    /// <para>The name of the custom HTTP header field.</para>
                    /// <remarks>
                    /// <para>This parameter takes effect only when <b>Field</b> is set to <b>header</b>.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>null</para>
                    /// </summary>
                    [NameInMap("HeaderName")]
                    [Validation(Required=false)]
                    public string HeaderName { get; set; }

                    /// <summary>
                    /// <para>The logical operator.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>belong</para>
                    /// </summary>
                    [NameInMap("MatchMethod")]
                    [Validation(Required=false)]
                    public string MatchMethod { get; set; }

                }

                /// <summary>
                /// <para>The expiration timestamp of the rule. Unit: seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1598889600</para>
                /// </summary>
                [NameInMap("ExpirePeriod")]
                [Validation(Required=false)]
                public long? ExpirePeriod { get; set; }

                /// <summary>
                /// <para>The validity period of the rule. Unit: seconds. This parameter takes effect only when the match action of the rule is block (<b>action</b> is <b>block</b>). Access requests are blocked within the validity period. A value of <b>0</b> indicates that the rule permanently takes effect.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Expires")]
                [Validation(Required=false)]
                public long? Expires { get; set; }

                /// <summary>
                /// <para>The name of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>testrule</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The source of the rule. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>manual</b>: manually added (default)</description></item>
                /// <item><description><b>clover</b>: automatically generated</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>manual</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>209EEFBF-B0C7-441E-8C28-D0945A57A638</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
