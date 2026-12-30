// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EPG20260715.Models
{
    public class GetEgressProxyRuleGroupAttributeResponseBody : TeaModel {
        /// <summary>
        /// <para>The time when the egress rule group was created. The time is displayed in UTC in the yyyy-MM-ddTHH:mm:ssZ format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2025-10-16T15:34:56Z</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The description of the egress proxy rule group. The description must be 2 to 256 characters in length, and can contain Chinese characters, letters, digits, hyphens (-), forward slashes (/), periods (.), and underscores (_).</para>
        /// 
        /// <b>Example:</b>
        /// <para>testEpg</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The ID of the egress IP pool associated with the egress proxy rule group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eppool-gw80d96a96ca0b00****</para>
        /// </summary>
        [NameInMap("EgressProxyIpPoolId")]
        [Validation(Required=false)]
        public string EgressProxyIpPoolId { get; set; }

        /// <summary>
        /// <para>The ID of the egress proxy rule group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eprg-uf60966a9633667c****</para>
        /// </summary>
        [NameInMap("EgressProxyRuleGroupId")]
        [Validation(Required=false)]
        public string EgressProxyRuleGroupId { get; set; }

        /// <summary>
        /// <para>The name of the egress proxy rule group. The name must be 2 to 128 characters in length, and must start with a letter or a Chinese character. It can contain digits, periods (.), underscores (_), and hyphens (-).</para>
        /// 
        /// <b>Example:</b>
        /// <para>testEpg</para>
        /// </summary>
        [NameInMap("EgressProxyRuleGroupName")]
        [Validation(Required=false)]
        public string EgressProxyRuleGroupName { get; set; }

        /// <summary>
        /// <para>The list of egress proxy rules. The rules are grouped by effective phase and sorted by priority in ascending order within the same phase.</para>
        /// </summary>
        [NameInMap("EgressProxyRules")]
        [Validation(Required=false)]
        public GetEgressProxyRuleGroupAttributeResponseBodyEgressProxyRules EgressProxyRules { get; set; }
        public class GetEgressProxyRuleGroupAttributeResponseBodyEgressProxyRules : TeaModel {
            /// <summary>
            /// <para>The list of rules for the PostResponse stage (after the response is returned).</para>
            /// </summary>
            [NameInMap("PostResponse")]
            [Validation(Required=false)]
            public List<GetEgressProxyRuleGroupAttributeResponseBodyEgressProxyRulesPostResponse> PostResponse { get; set; }
            public class GetEgressProxyRuleGroupAttributeResponseBodyEgressProxyRulesPostResponse : TeaModel {
                /// <summary>
                /// <para>The action to perform on the matched traffic after the rule is hit. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>Allow</b>: allows the traffic that matches the rule to pass through.</para>
                /// </description></item>
                /// <item><description><para><b>Deny</b>: denies the traffic that matches the rule.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Allow</para>
                /// </summary>
                [NameInMap("Action")]
                [Validation(Required=false)]
                public string Action { get; set; }

                /// <summary>
                /// <para>The list of matching conditions for the rule. Each condition consists of a condition key (ConditionKey), an operator (ConditionOperator), and condition values (ConditionValues). The combination of a condition key and an operator must be unique within the same rule.</para>
                /// </summary>
                [NameInMap("Conditions")]
                [Validation(Required=false)]
                public List<GetEgressProxyRuleGroupAttributeResponseBodyEgressProxyRulesPostResponseConditions> Conditions { get; set; }
                public class GetEgressProxyRuleGroupAttributeResponseBodyEgressProxyRulesPostResponseConditions : TeaModel {
                    /// <summary>
                    /// <para>The key of the matching condition. The value must match the effective phase of the rule and be used with the corresponding category of operator (ConditionOperator). Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><b>request:SourceIp</b>: the source IP address of the request. Used with IP address operators. Supported in the PreDns and PreRequest phases.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:DestinationDomain</b>: the destination domain name of the request. Used with string operators. Supported in the PreDns and PreRequest phases.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Http:Uri</b>: the URI of the HTTP request. Used with string operators. Supported in the PreRequest phase.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Http:Method</b>: the HTTP request method. Used with string operators. Supported in the PreRequest phase.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Http:UserAgent</b>: the User-Agent of the HTTP request. Used with string operators. Supported in the PreRequest phase.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Http:ContentType</b>: the Content-Type of the HTTP request. Used with string operators. Supported in the PreRequest phase.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Http:Header</b>: the HTTP request header. Used with string operators. Supported in the PreRequest phase. When used, append the header name to the key in the format of request:Http:Header/<HeaderName>.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Protocol</b>: the request protocol. Used with string operators. Supported in the PreRequest phase.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>request:DestinationDomain</para>
                    /// </summary>
                    [NameInMap("ConditionKey")]
                    [Validation(Required=false)]
                    public string ConditionKey { get; set; }

                    /// <summary>
                    /// <para>The operator of the matching condition. Must be used with a condition key (ConditionKey). Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><b>StringEquals</b>: exact string equality.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringNotEquals</b>: string inequality.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringEqualsIgnoreCase</b>: case-insensitive exact string equality.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringNotEqualsIgnoreCase</b>: case-insensitive string inequality.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringPrefixMatch</b>: string prefix match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringPrefixMatchIgnoreCase</b>: case-insensitive string prefix match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringPrefixNotMatch</b>: string prefix mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringPrefixNotMatchIgnoreCase</b>: case-insensitive string prefix mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringSuffixMatch</b>: string suffix match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringSuffixMatchIgnoreCase</b>: case-insensitive string suffix match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringSuffixNotMatch</b>: string suffix mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringSuffixNotMatchIgnoreCase</b>: case-insensitive string suffix mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringRegexMatch</b>: string regular expression match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringRegexNotMatch</b>: string regular expression mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringWildcardMatch</b>: string wildcard match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringWildcardMatchIgnoreCase</b>: case-insensitive string wildcard match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringWildcardNotMatch</b>: string wildcard mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringWildcardNotMatchIgnoreCase</b>: case-insensitive string wildcard mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>IpAddress</b>: the source IP address belongs to the specified IP address or CIDR block.</para>
                    /// </description></item>
                    /// <item><description><para><b>NotIpAddress</b>: the source IP address does not belong to the specified IP address or CIDR block.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>StringEquals</para>
                    /// </summary>
                    [NameInMap("ConditionOperator")]
                    [Validation(Required=false)]
                    public string ConditionOperator { get; set; }

                    /// <summary>
                    /// <para>The list of condition values.</para>
                    /// </summary>
                    [NameInMap("ConditionValues")]
                    [Validation(Required=false)]
                    public List<string> ConditionValues { get; set; }

                }

                /// <summary>
                /// <para>The time when the egress proxy rule was created. The time is displayed in UTC in the yyyy-MM-ddTHH:mm:ssZ format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-01-15T11:58:34Z</para>
                /// </summary>
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public string CreateTime { get; set; }

                /// <summary>
                /// <para>The description of the egress proxy rule. The description must be 2 to 256 characters in length, and can contain Chinese characters, letters, digits, hyphens (-), forward slashes (/), periods (.), and underscores (_).</para>
                /// 
                /// <b>Example:</b>
                /// <para>testEpg</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The ID of the egress proxy rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>epr-gw80bb6a91dbb775****</para>
                /// </summary>
                [NameInMap("EgressProxyRuleId")]
                [Validation(Required=false)]
                public string EgressProxyRuleId { get; set; }

                /// <summary>
                /// <para>The name of the egress proxy rule. The name must be 2 to 128 characters in length, and must start with a letter or a Chinese character. It can contain digits, periods (.), underscores (_), and hyphens (-).</para>
                /// 
                /// <b>Example:</b>
                /// <para>testEpg</para>
                /// </summary>
                [NameInMap("EgressProxyRuleName")]
                [Validation(Required=false)]
                public string EgressProxyRuleName { get; set; }

                /// <summary>
                /// <para>The priority of the egress proxy rule within its phase. Valid values: 1 to 1000. A smaller value indicates a higher priority. Rule priorities must be unique within the same phase of a rule group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("Priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

            }

            /// <summary>
            /// <para>The list of rules in the PreDns phase (before DNS resolution).</para>
            /// </summary>
            [NameInMap("PreDns")]
            [Validation(Required=false)]
            public List<GetEgressProxyRuleGroupAttributeResponseBodyEgressProxyRulesPreDns> PreDns { get; set; }
            public class GetEgressProxyRuleGroupAttributeResponseBodyEgressProxyRulesPreDns : TeaModel {
                /// <summary>
                /// <para>The action to perform on the matched traffic after the rule is hit. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>Allow</b>: allows the traffic that matches the rule to pass through.</para>
                /// </description></item>
                /// <item><description><para><b>Deny</b>: denies the traffic that matches the rule.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Allow</para>
                /// </summary>
                [NameInMap("Action")]
                [Validation(Required=false)]
                public string Action { get; set; }

                /// <summary>
                /// <para>The list of matching conditions for the rule. Each condition consists of a condition key (ConditionKey), an operator (ConditionOperator), and condition values (ConditionValues). The combination of a condition key and an operator must be unique within the same rule.</para>
                /// </summary>
                [NameInMap("Conditions")]
                [Validation(Required=false)]
                public List<GetEgressProxyRuleGroupAttributeResponseBodyEgressProxyRulesPreDnsConditions> Conditions { get; set; }
                public class GetEgressProxyRuleGroupAttributeResponseBodyEgressProxyRulesPreDnsConditions : TeaModel {
                    /// <summary>
                    /// <para>The key of the matching condition. The value must match the effective phase of the rule and be used with the corresponding category of operator (ConditionOperator). Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><b>request:SourceIp</b>: the source IP address of the request. Used with IP address operators. Supported in the PreDns and PreRequest phases.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:DestinationDomain</b>: the destination domain name of the request. Used with string operators. Supported in the PreDns and PreRequest phases.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Http:Uri</b>: the URI of the HTTP request. Used with string operators. Supported in the PreRequest phase.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Http:Method</b>: the HTTP request method. Used with string operators. Supported in the PreRequest phase.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Http:UserAgent</b>: the User-Agent of the HTTP request. Used with string operators. Supported in the PreRequest phase.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Http:ContentType</b>: the Content-Type of the HTTP request. Used with string operators. Supported in the PreRequest phase.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Http:Header</b>: the HTTP request header. Used with string operators. Supported in the PreRequest phase. When used, append the header name to the key in the format of request:Http:Header/<HeaderName>.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Protocol</b>: the request protocol. Used with string operators. Supported in the PreRequest phase.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>request:DestinationDomain</para>
                    /// </summary>
                    [NameInMap("ConditionKey")]
                    [Validation(Required=false)]
                    public string ConditionKey { get; set; }

                    /// <summary>
                    /// <para>The operator of the matching condition. Must be used with a condition key (ConditionKey). Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><b>StringEquals</b>: exact string equality.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringNotEquals</b>: string inequality.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringEqualsIgnoreCase</b>: case-insensitive exact string equality.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringNotEqualsIgnoreCase</b>: case-insensitive string inequality.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringPrefixMatch</b>: string prefix match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringPrefixMatchIgnoreCase</b>: case-insensitive string prefix match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringPrefixNotMatch</b>: string prefix mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringPrefixNotMatchIgnoreCase</b>: case-insensitive string prefix mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringSuffixMatch</b>: string suffix match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringSuffixMatchIgnoreCase</b>: case-insensitive string suffix match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringSuffixNotMatch</b>: string suffix mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringSuffixNotMatchIgnoreCase</b>: case-insensitive string suffix mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringRegexMatch</b>: string regular expression match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringRegexNotMatch</b>: string regular expression mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringWildcardMatch</b>: string wildcard match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringWildcardMatchIgnoreCase</b>: case-insensitive string wildcard match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringWildcardNotMatch</b>: string wildcard mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringWildcardNotMatchIgnoreCase</b>: case-insensitive string wildcard mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>IpAddress</b>: the source IP address belongs to the specified IP address or CIDR block.</para>
                    /// </description></item>
                    /// <item><description><para><b>NotIpAddress</b>: the source IP address does not belong to the specified IP address or CIDR block.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>StringEquals</para>
                    /// </summary>
                    [NameInMap("ConditionOperator")]
                    [Validation(Required=false)]
                    public string ConditionOperator { get; set; }

                    /// <summary>
                    /// <para>The list of condition values.</para>
                    /// </summary>
                    [NameInMap("ConditionValues")]
                    [Validation(Required=false)]
                    public List<string> ConditionValues { get; set; }

                }

                /// <summary>
                /// <para>The time when the egress proxy rule was created. The time is displayed in UTC in the yyyy-MM-ddTHH:mm:ssZ format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2024-08-19T03:34:29Z</para>
                /// </summary>
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public string CreateTime { get; set; }

                /// <summary>
                /// <para>The description of the egress proxy rule. The description must be 2 to 256 characters in length, and can contain Chinese characters, letters, digits, hyphens (-), forward slashes (/), periods (.), and underscores (_).</para>
                /// 
                /// <b>Example:</b>
                /// <para>testEpg</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The ID of the egress proxy rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>epr-gw80bb6a91dbb775****</para>
                /// </summary>
                [NameInMap("EgressProxyRuleId")]
                [Validation(Required=false)]
                public string EgressProxyRuleId { get; set; }

                /// <summary>
                /// <para>The name of the egress proxy rule. The name must be 2 to 128 characters in length, and must start with a letter or a Chinese character. It can contain digits, periods (.), underscores (_), and hyphens (-).</para>
                /// 
                /// <b>Example:</b>
                /// <para>testEpg</para>
                /// </summary>
                [NameInMap("EgressProxyRuleName")]
                [Validation(Required=false)]
                public string EgressProxyRuleName { get; set; }

                /// <summary>
                /// <para>The priority of the egress proxy rule within its phase. Valid values: 1 to 1000. A smaller value indicates a higher priority. Rule priorities must be unique within the same phase of a rule group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

            }

            /// <summary>
            /// <para>The list of rules in the PreRequest phase (before request forwarding).</para>
            /// </summary>
            [NameInMap("PreRequest")]
            [Validation(Required=false)]
            public List<GetEgressProxyRuleGroupAttributeResponseBodyEgressProxyRulesPreRequest> PreRequest { get; set; }
            public class GetEgressProxyRuleGroupAttributeResponseBodyEgressProxyRulesPreRequest : TeaModel {
                /// <summary>
                /// <para>The action to perform on the matched traffic after the rule is hit. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>Allow</b>: allows the traffic that matches the rule to pass through.</para>
                /// </description></item>
                /// <item><description><para><b>Deny</b>: denies the traffic that matches the rule.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Allow</para>
                /// </summary>
                [NameInMap("Action")]
                [Validation(Required=false)]
                public string Action { get; set; }

                /// <summary>
                /// <para>The list of matching conditions for the rule. Each condition consists of a condition key (ConditionKey), an operator (ConditionOperator), and condition values (ConditionValues). The combination of a condition key and an operator must be unique within the same rule.</para>
                /// </summary>
                [NameInMap("Conditions")]
                [Validation(Required=false)]
                public List<GetEgressProxyRuleGroupAttributeResponseBodyEgressProxyRulesPreRequestConditions> Conditions { get; set; }
                public class GetEgressProxyRuleGroupAttributeResponseBodyEgressProxyRulesPreRequestConditions : TeaModel {
                    /// <summary>
                    /// <para>The key of the matching condition. The value must match the effective phase of the rule and be used with the corresponding category of operator (ConditionOperator). Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><b>request:SourceIp</b>: the source IP address of the request. Used with IP address operators. Supported in the PreDns and PreRequest phases.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:DestinationDomain</b>: the destination domain name of the request. Used with string operators. Supported in the PreDns and PreRequest phases.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Http:Uri</b>: the URI of the HTTP request. Used with string operators. Supported in the PreRequest phase.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Http:Method</b>: the HTTP request method. Used with string operators. Supported in the PreRequest phase.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Http:UserAgent</b>: the User-Agent of the HTTP request. Used with string operators. Supported in the PreRequest phase.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Http:ContentType</b>: the Content-Type of the HTTP request. Used with string operators. Supported in the PreRequest phase.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Http:Header</b>: the HTTP request header. Used with string operators. Supported in the PreRequest phase. When used, append the header name to the key in the format of request:Http:Header/<HeaderName>.</para>
                    /// </description></item>
                    /// <item><description><para><b>request:Protocol</b>: the request protocol. Used with string operators. Supported in the PreRequest phase.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>request:DestinationDomain</para>
                    /// </summary>
                    [NameInMap("ConditionKey")]
                    [Validation(Required=false)]
                    public string ConditionKey { get; set; }

                    /// <summary>
                    /// <para>The operator of the matching condition. Must be used with a condition key (ConditionKey). Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><b>StringEquals</b>: exact string equality.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringNotEquals</b>: string inequality.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringEqualsIgnoreCase</b>: case-insensitive exact string equality.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringNotEqualsIgnoreCase</b>: case-insensitive string inequality.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringPrefixMatch</b>: string prefix match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringPrefixMatchIgnoreCase</b>: case-insensitive string prefix match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringPrefixNotMatch</b>: string prefix mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringPrefixNotMatchIgnoreCase</b>: case-insensitive string prefix mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringSuffixMatch</b>: string suffix match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringSuffixMatchIgnoreCase</b>: case-insensitive string suffix match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringSuffixNotMatch</b>: string suffix mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringSuffixNotMatchIgnoreCase</b>: case-insensitive string suffix mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringRegexMatch</b>: string regular expression match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringRegexNotMatch</b>: string regular expression mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringWildcardMatch</b>: string wildcard match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringWildcardMatchIgnoreCase</b>: case-insensitive string wildcard match.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringWildcardNotMatch</b>: string wildcard mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>StringWildcardNotMatchIgnoreCase</b>: case-insensitive string wildcard mismatch.</para>
                    /// </description></item>
                    /// <item><description><para><b>IpAddress</b>: the source IP address belongs to the specified IP address or CIDR block.</para>
                    /// </description></item>
                    /// <item><description><para><b>NotIpAddress</b>: the source IP address does not belong to the specified IP address or CIDR block.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>StringEquals</para>
                    /// </summary>
                    [NameInMap("ConditionOperator")]
                    [Validation(Required=false)]
                    public string ConditionOperator { get; set; }

                    /// <summary>
                    /// <para>The list of condition values.</para>
                    /// </summary>
                    [NameInMap("ConditionValues")]
                    [Validation(Required=false)]
                    public List<string> ConditionValues { get; set; }

                }

                /// <summary>
                /// <para>The time when the egress proxy rule was created. The time is displayed in UTC in the yyyy-MM-ddTHH:mm:ssZ format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2024-12-20T15:58:33Z</para>
                /// </summary>
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public string CreateTime { get; set; }

                /// <summary>
                /// <para>The description of the egress proxy rule. The description must be 2 to 256 characters in length, and can contain Chinese characters, letters, digits, hyphens (-), forward slashes (/), periods (.), and underscores (_).</para>
                /// 
                /// <b>Example:</b>
                /// <para>testEpg</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The ID of the egress proxy rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>epr-gw80bb6a91dbb775****</para>
                /// </summary>
                [NameInMap("EgressProxyRuleId")]
                [Validation(Required=false)]
                public string EgressProxyRuleId { get; set; }

                /// <summary>
                /// <para>The name of the egress proxy rule. The name must be 2 to 128 characters in length, and must start with a letter or a Chinese character. It can contain digits, periods (.), underscores (_), and hyphens (-).</para>
                /// 
                /// <b>Example:</b>
                /// <para>testEpg</para>
                /// </summary>
                [NameInMap("EgressProxyRuleName")]
                [Validation(Required=false)]
                public string EgressProxyRuleName { get; set; }

                /// <summary>
                /// <para>The priority of the egress proxy rule within its phase. Valid values: 1 to 1000. A smaller value indicates a higher priority. Rule priorities must be unique within the same phase of a rule group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

            }

        }

        /// <summary>
        /// <para>The forwarding policy. This field is not returned when the forwarding mode is Direct and no upstream proxy is associated.</para>
        /// </summary>
        [NameInMap("ForwardPolicy")]
        [Validation(Required=false)]
        public GetEgressProxyRuleGroupAttributeResponseBodyForwardPolicy ForwardPolicy { get; set; }
        public class GetEgressProxyRuleGroupAttributeResponseBodyForwardPolicy : TeaModel {
            /// <summary>
            /// <para>The forwarding mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Direct: direct forwarding</description></item>
            /// <item><description>UpstreamProxy: forwarding through an upstream proxy</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Direct</para>
            /// </summary>
            [NameInMap("Mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The list of associated upstream proxies.</para>
            /// </summary>
            [NameInMap("UpstreamProxies")]
            [Validation(Required=false)]
            public List<GetEgressProxyRuleGroupAttributeResponseBodyForwardPolicyUpstreamProxies> UpstreamProxies { get; set; }
            public class GetEgressProxyRuleGroupAttributeResponseBodyForwardPolicyUpstreamProxies : TeaModel {
                /// <summary>
                /// <para>The ID of the upstream proxy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>epus-bp1ab2cd3ef4gh****</para>
                /// </summary>
                [NameInMap("EgressProxyUpstreamId")]
                [Validation(Required=false)]
                public string EgressProxyUpstreamId { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A05AB5-5BED-56ED-8EE9-304FBC2F8537</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmzvr2nr****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The status of the egress rule group. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Provisioning</b>: creating</para>
        /// </description></item>
        /// <item><description><para><b>Available</b>: available</para>
        /// </description></item>
        /// <item><description><para><b>Configuring</b>: changing specifications</para>
        /// </description></item>
        /// <item><description><para><b>Attaching</b>: attaching</para>
        /// </description></item>
        /// <item><description><para><b>Detaching</b>: detaching</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Available</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The tags of the egress rule group.</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public List<GetEgressProxyRuleGroupAttributeResponseBodyTags> Tags { get; set; }
        public class GetEgressProxyRuleGroupAttributeResponseBodyTags : TeaModel {
            /// <summary>
            /// <para>The tag key. The key can be up to 128 characters in length and cannot start with <c>aliyun</c> or <c>acs:</c>. It cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testKey</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value. The value can be up to 256 characters in length and cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testValue</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
