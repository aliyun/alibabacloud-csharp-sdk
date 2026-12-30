// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EPG20260715.Models
{
    public class UpdateEgressProxyRulesAttributeRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request.</para>
        /// <para>You can use the client to generate the value, but you must ensure that it is unique among different requests. The ClientToken parameter can contain only ASCII characters.</para>
        /// <remarks>
        /// <para>Note If you do not specify this parameter, the system automatically uses the RequestId of the API request as the ClientToken. The RequestId of each API request is different.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>5A2CFF0E-5718-45B5-9D4D-70B******</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform only a dry run on the request. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: performs a dry run and does not update the rules. The system checks whether required parameters are specified, the request format is valid, and the service limits are met. If the request fails the dry run, an error message is returned. If the request passes the dry run, the DryRunOperation error code is returned.</para>
        /// </description></item>
        /// <item><description><para><b>false</b> (default): performs a normal request. If the request passes the dry run, an HTTP 2xx status code is returned and the operation is performed.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The ID of the egress rule group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eprg-gw80bb6a95380edb****</para>
        /// </summary>
        [NameInMap("EgressProxyRuleGroupId")]
        [Validation(Required=false)]
        public string EgressProxyRuleGroupId { get; set; }

        /// <summary>
        /// <para>The list of egress proxy rules.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("EgressProxyRules")]
        [Validation(Required=false)]
        public List<UpdateEgressProxyRulesAttributeRequestEgressProxyRules> EgressProxyRules { get; set; }
        public class UpdateEgressProxyRulesAttributeRequestEgressProxyRules : TeaModel {
            /// <summary>
            /// <para>The action to perform on the matched traffic after the rule is hit. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Allow</b>: allows the traffic that matches the rule.</para>
            /// </description></item>
            /// <item><description><para><b>Deny</b>: blocks the traffic that matches the rule.</para>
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
            /// <para>The list of match conditions added to the rule. Each condition consists of a condition key (ConditionKey), an operator (ConditionOperator), and condition values (ConditionValues).</para>
            /// </summary>
            [NameInMap("AddConditions")]
            [Validation(Required=false)]
            public List<UpdateEgressProxyRulesAttributeRequestEgressProxyRulesAddConditions> AddConditions { get; set; }
            public class UpdateEgressProxyRulesAttributeRequestEgressProxyRulesAddConditions : TeaModel {
                /// <summary>
                /// <para>The key of the match condition. The value must match the effective phase of the rule and be used with the corresponding category of operator. Valid values:</para>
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
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>request:DestinationDomain</para>
                /// </summary>
                [NameInMap("ConditionKey")]
                [Validation(Required=false)]
                public string ConditionKey { get; set; }

                /// <summary>
                /// <para>The operator of the match condition. Must be used with a condition key. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>StringEquals</b>: exact string match.</para>
                /// </description></item>
                /// <item><description><para><b>StringNotEquals</b>: string not equal.</para>
                /// </description></item>
                /// <item><description><para><b>StringEqualsIgnoreCase</b>: case-insensitive exact string match.</para>
                /// </description></item>
                /// <item><description><para><b>StringNotEqualsIgnoreCase</b>: case-insensitive string not equal.</para>
                /// </description></item>
                /// <item><description><para><b>StringPrefixMatch</b>: string prefix match.</para>
                /// </description></item>
                /// <item><description><para><b>StringPrefixMatchIgnoreCase</b>: case-insensitive string prefix match.</para>
                /// </description></item>
                /// <item><description><para><b>StringPrefixNotMatch</b>: string prefix not match.</para>
                /// </description></item>
                /// <item><description><para><b>StringPrefixNotMatchIgnoreCase</b>: case-insensitive string prefix not match.</para>
                /// </description></item>
                /// <item><description><para><b>StringSuffixMatch</b>: string suffix match.</para>
                /// </description></item>
                /// <item><description><para><b>StringSuffixMatchIgnoreCase</b>: case-insensitive string suffix match.</para>
                /// </description></item>
                /// <item><description><para><b>StringSuffixNotMatch</b>: string suffix not match.</para>
                /// </description></item>
                /// <item><description><para><b>StringSuffixNotMatchIgnoreCase</b>: case-insensitive string suffix not match.</para>
                /// </description></item>
                /// <item><description><para><b>StringRegexMatch</b>: string regular expression match.</para>
                /// </description></item>
                /// <item><description><para><b>StringRegexNotMatch</b>: string regular expression not match.</para>
                /// </description></item>
                /// <item><description><para><b>StringWildcardMatch</b>: string wildcard match.</para>
                /// </description></item>
                /// <item><description><para><b>StringWildcardMatchIgnoreCase</b>: case-insensitive string wildcard match.</para>
                /// </description></item>
                /// <item><description><para><b>StringWildcardNotMatch</b>: string wildcard not match.</para>
                /// </description></item>
                /// <item><description><para><b>StringWildcardNotMatchIgnoreCase</b>: case-insensitive string wildcard not match.</para>
                /// </description></item>
                /// <item><description><para><b>IpAddress</b>: the source IP address belongs to the specified IP address or CIDR block.</para>
                /// </description></item>
                /// <item><description><para><b>NotIpAddress</b>: the source IP address does not belong to the specified IP address or CIDR block.</para>
                /// </description></item>
                /// </list>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>StringEquals</para>
                /// </summary>
                [NameInMap("ConditionOperator")]
                [Validation(Required=false)]
                public string ConditionOperator { get; set; }

                /// <summary>
                /// <para>The list of condition values.</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("ConditionValues")]
                [Validation(Required=false)]
                public List<string> ConditionValues { get; set; }

            }

            /// <summary>
            /// <para>The description of the egress proxy rule.
            /// The description must be 2 to 256 characters in length. It can contain Chinese characters, letters, digits, hyphens (-), forward slashes (/), periods (.), and underscores (_).</para>
            /// 
            /// <b>Example:</b>
            /// <para>testEpg</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The ID of the egress proxy rule.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>epr-gw80bb6a91dbb775****</para>
            /// </summary>
            [NameInMap("EgressProxyRuleId")]
            [Validation(Required=false)]
            public string EgressProxyRuleId { get; set; }

            /// <summary>
            /// <para>The name of the egress proxy rule. The name must be 2 to 128 characters in length. It must start with a letter or a Chinese character and can contain digits, periods (.), underscores (_), and hyphens (-).</para>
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
            /// <para>10</para>
            /// </summary>
            [NameInMap("Priority")]
            [Validation(Required=false)]
            public int? Priority { get; set; }

            /// <summary>
            /// <para>The list of match conditions removed from the rule. Each condition consists of a condition key (ConditionKey), an operator (ConditionOperator), and condition values (ConditionValues).</para>
            /// </summary>
            [NameInMap("RemoveConditions")]
            [Validation(Required=false)]
            public List<UpdateEgressProxyRulesAttributeRequestEgressProxyRulesRemoveConditions> RemoveConditions { get; set; }
            public class UpdateEgressProxyRulesAttributeRequestEgressProxyRulesRemoveConditions : TeaModel {
                /// <summary>
                /// <para>The key of the match condition. The value must match the effective phase of the rule and be used with the corresponding category of operator. Valid values:</para>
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
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>request:DestinationDomain</para>
                /// </summary>
                [NameInMap("ConditionKey")]
                [Validation(Required=false)]
                public string ConditionKey { get; set; }

                /// <summary>
                /// <para>The operator of the match condition. Must be used with a condition key. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>StringEquals</b>: exact string match.</para>
                /// </description></item>
                /// <item><description><para><b>StringNotEquals</b>: string not equal.</para>
                /// </description></item>
                /// <item><description><para><b>StringEqualsIgnoreCase</b>: case-insensitive exact string match.</para>
                /// </description></item>
                /// <item><description><para><b>StringNotEqualsIgnoreCase</b>: case-insensitive string not equal.</para>
                /// </description></item>
                /// <item><description><para><b>StringPrefixMatch</b>: string prefix match.</para>
                /// </description></item>
                /// <item><description><para><b>StringPrefixMatchIgnoreCase</b>: case-insensitive string prefix match.</para>
                /// </description></item>
                /// <item><description><para><b>StringPrefixNotMatch</b>: string prefix not match.</para>
                /// </description></item>
                /// <item><description><para><b>StringPrefixNotMatchIgnoreCase</b>: case-insensitive string prefix not match.</para>
                /// </description></item>
                /// <item><description><para><b>StringSuffixMatch</b>: string suffix match.</para>
                /// </description></item>
                /// <item><description><para><b>StringSuffixMatchIgnoreCase</b>: case-insensitive string suffix match.</para>
                /// </description></item>
                /// <item><description><para><b>StringSuffixNotMatch</b>: string suffix not match.</para>
                /// </description></item>
                /// <item><description><para><b>StringSuffixNotMatchIgnoreCase</b>: case-insensitive string suffix not match.</para>
                /// </description></item>
                /// <item><description><para><b>StringRegexMatch</b>: string regular expression match.</para>
                /// </description></item>
                /// <item><description><para><b>StringRegexNotMatch</b>: string regular expression not match.</para>
                /// </description></item>
                /// <item><description><para><b>StringWildcardMatch</b>: string wildcard match.</para>
                /// </description></item>
                /// <item><description><para><b>StringWildcardMatchIgnoreCase</b>: case-insensitive string wildcard match.</para>
                /// </description></item>
                /// <item><description><para><b>StringWildcardNotMatch</b>: string wildcard not match.</para>
                /// </description></item>
                /// <item><description><para><b>StringWildcardNotMatchIgnoreCase</b>: case-insensitive string wildcard not match.</para>
                /// </description></item>
                /// <item><description><para><b>IpAddress</b>: the source IP address belongs to the specified IP address or CIDR block.</para>
                /// </description></item>
                /// <item><description><para><b>NotIpAddress</b>: the source IP address does not belong to the specified IP address or CIDR block.</para>
                /// </description></item>
                /// </list>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>StringEquals</para>
                /// </summary>
                [NameInMap("ConditionOperator")]
                [Validation(Required=false)]
                public string ConditionOperator { get; set; }

                /// <summary>
                /// <para>The list of condition values.</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("ConditionValues")]
                [Validation(Required=false)]
                public List<string> ConditionValues { get; set; }

            }

        }

    }

}
