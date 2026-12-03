// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class ListWafManagedRulesRequest : TeaModel {
        /// <summary>
        /// <para>The attack type of the vulnerability prevention event. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>SQL injection</description></item>
        /// <item><description>cross-site scripting (XSS)</description></item>
        /// <item><description>code execute</description></item>
        /// <item><description>CRLF</description></item>
        /// <item><description>local file inclusion (LFI)</description></item>
        /// <item><description>remote file inclusion (RFI)</description></item>
        /// <item><description>webshell</description></item>
        /// <item><description>Cross-site request forgery</description></item>
        /// <item><description>Other</description></item>
        /// <item><description>SEMA</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>11</para>
        /// </summary>
        [NameInMap("AttackType")]
        [Validation(Required=false)]
        public int? AttackType { get; set; }

        /// <summary>
        /// <para>The ID of the WAF rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000001</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The ID of the WAF instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>esa-site-awmmx25y2igw</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The language type. The response is returned in this language. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>en</b>: English.</description></item>
        /// <item><description><b>zh</b>: Chinese.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Language")]
        [Validation(Required=false)]
        public string Language { get; set; }

        /// <summary>
        /// <para>The configuration of the managed rule set, in JSON string format.</para>
        /// <para>This parameter includes the AttackType, ProtectionLevel, Action, and ManagedRules sub-fields. When ProtectionLevel is set to -1 (custom mode), you must specify the status and action of each rule by using the ManagedRules array.</para>
        /// </summary>
        [NameInMap("ManagedRuleset")]
        [Validation(Required=false)]
        public ListWafManagedRulesRequestManagedRuleset ManagedRuleset { get; set; }
        public class ListWafManagedRulesRequestManagedRuleset : TeaModel {
            /// <summary>
            /// <para>The unified action to take when ProtectionLevel is greater than 0. This parameter cannot be empty in this case.</para>
            /// <para>Common valid values include monitor, deny, js, and captcha. The actual valid values depend on the instance quota.</para>
            /// 
            /// <b>Example:</b>
            /// <para>monitor</para>
            /// </summary>
            [NameInMap("Action")]
            [Validation(Required=false)]
            public string Action { get; set; }

            /// <summary>
            /// <para>The attack type encoding. The value cannot be 0.</para>
            /// <para>Example values: 11 (SQL injection), 12 (XSS), 13 (code execute), 14 (CRLF), 15 (local file inclusion (LFI)), 16 (remote file inclusion (RFI)), 17 (WebShell), 22 (command injection), 26 (SSRF), 27 (path traversal), 28 (protocol violation), and 31 (scanner behavior).</para>
            /// 
            /// <b>Example:</b>
            /// <para>11</para>
            /// </summary>
            [NameInMap("AttackType")]
            [Validation(Required=false)]
            public int? AttackType { get; set; }

            /// <summary>
            /// <para>The list of rule configurations in custom mode. This parameter is used only when ProtectionLevel is set to -1.</para>
            /// <para>Each element includes Id, Status, and Action, which are used to specify the enabled status and action of each managed rule.</para>
            /// </summary>
            [NameInMap("ManagedRules")]
            [Validation(Required=false)]
            public List<ListWafManagedRulesRequestManagedRulesetManagedRules> ManagedRules { get; set; }
            public class ListWafManagedRulesRequestManagedRulesetManagedRules : TeaModel {
                /// <summary>
                /// <para>The action to take for a single rule. This parameter takes effect only in custom mode (ProtectionLevel = -1).</para>
                /// <para>Common valid values include monitor, deny, js, and captcha. The actual valid values depend on the instance quota.</para>
                /// 
                /// <b>Example:</b>
                /// <para>js</para>
                /// </summary>
                [NameInMap("Action")]
                [Validation(Required=false)]
                public string Action { get; set; }

                /// <summary>
                /// <para>The unique ID of a single managed rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20611349</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The enabled status of the rule.</para>
                /// <para>Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

            /// <summary>
            /// <para>The protection level within the rule set.</para>
            /// <para>Valid values:</para>
            /// <list type="bullet">
            /// <item><description>-1: Custom mode. Specify rules one by one by using ManagedRules.</description></item>
            /// <item><description>1: Loose.</description></item>
            /// <item><description>2: Medium.</description></item>
            /// <item><description>3: Strict.</description></item>
            /// <item><description>4: Super strict.</description></item>
            /// </list>
            /// <para>When the value is -1, ManagedRules cannot be empty. When the value is greater than 0, Action cannot be empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>-1</para>
            /// </summary>
            [NameInMap("ProtectionLevel")]
            [Validation(Required=false)]
            public int? ProtectionLevel { get; set; }

        }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The page size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The currently saved protection level, which represents the existing configuration state in the database.</para>
        /// <para>Valid values:</para>
        /// <list type="bullet">
        /// <item><description>-1: Custom mode.</description></item>
        /// <item><description>1: Loose.</description></item>
        /// <item><description>2: Medium.</description></item>
        /// <item><description>3: Strict.</description></item>
        /// <item><description>4: Super strict.</description></item>
        /// </list>
        /// <para>Difference from ManagedRuleset.ProtectionLevel: This field represents the currently effective configuration, whereas ManagedRuleset.ProtectionLevel represents the target value passed in the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ProtectionLevel")]
        [Validation(Required=false)]
        public int? ProtectionLevel { get; set; }

        /// <summary>
        /// <para>The query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Status&quot;:&quot;on&quot;}</para>
        /// </summary>
        [NameInMap("QueryArgs")]
        [Validation(Required=false)]
        public ListWafManagedRulesRequestQueryArgs QueryArgs { get; set; }
        public class ListWafManagedRulesRequestQueryArgs : TeaModel {
            /// <summary>
            /// <para>The action.</para>
            /// 
            /// <b>Example:</b>
            /// <para>deny</para>
            /// </summary>
            [NameInMap("Action")]
            [Validation(Required=false)]
            public string Action { get; set; }

            /// <summary>
            /// <para>The rule ID or rule name for a fuzzy query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("IdNameLike")]
            [Validation(Required=false)]
            public string IdNameLike { get; set; }

            /// <summary>
            /// <para>The list of rule protection levels.</para>
            /// </summary>
            [NameInMap("ProtectionLevels")]
            [Validation(Required=false)]
            public List<int?> ProtectionLevels { get; set; }

            /// <summary>
            /// <para>The status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>on</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The site ID. You can obtain the site ID by calling the <a href="https://help.aliyun.com/document_detail/2850189.html">ListSites</a> operation.</para>
        /// <remarks>
        /// <para>You must specify SiteId when you call this operation. If you do not specify this parameter, the operation returns a 400 InvalidParameter error.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SiteId")]
        [Validation(Required=false)]
        public long? SiteId { get; set; }

    }

}
